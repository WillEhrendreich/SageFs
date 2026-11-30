<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/ExpensiveWorkLease.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/ExpensiveWorkLease.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L5"></a><span class="ln">   5</span>  
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// The daemon&#39;s coordination point for expensive, memory-costly work:</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// session create/warmup, a hard-reset rebuild, a full `dotnet build`, a</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// test-suite run, starting an app. One night, five agents each did one of</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// these against a single daemon, all at once — nobody was misbehaving,</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// nothing coordinated, and the daemon had no way to know five were</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// happening until its RSS was already at 55GB. This module is that missing</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// coordination point: ask before you spend the memory, and get back</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// Granted / Queued / Refused instead of finding out the hard way.</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">///</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// WHY A LEASE BEATS A PRESSURE SIGNAL: a plain &quot;here is the current</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// pressure&quot; reading is something a caller can silently ignore — which is</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// exactly what happened. A LEASE covers work the daemon does NOT run</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// itself: an agent shelling out to its own `dotnet build` for a final gate</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// still has to ask for a lease first, so the daemon&#39;s accounting includes</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// memory it never spent a single byte of itself. That is the gap a</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// pressure signal alone cannot close.</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">///</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// `MemoryPressure` (shared with `MemorySupervisor`, job 4&#39;s session</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">/// shedding) drives the pool&#39;s admission ceiling: MORE concurrent expensive</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// work is allowed at `Normal`, only one at a time at `Tight`, and none at</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// all admitted fresh at `Critical` — existing work still runs to</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">/// completion or expiry, but nothing new starts until pressure eases.</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">///</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">/// WHO HOLDS A LEASE: a lease is attributable to a `Holder`, the triple</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">/// (connection, agent name, working directory). Claude sub-agents of one</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">/// session share ONE MCP connection id, so a lease keyed by the connection</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">/// alone made every sibling look like the same holder: three agents were</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-comment">/// refused for 17 to 35 minutes with &quot;you already hold 1/1 leases&quot; while a</span>
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-comment">/// sibling held it, and nothing said which one. A refusal now names the</span>
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">/// leases that really hold the pool (who, what kind of work, when granted,</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">/// when it lapses), the caller&#39;s place in line, and what to do. Connection</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">/// identity itself is a larger design (the cohort member identity); this</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// module only makes the refusal truthful and the holder visible.</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-comment">///</span>
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-comment">/// FAIRNESS: requests queue by arrival (a monotonic sequence number, not</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-comment">/// wall-clock, so replay is exact). An ask is granted exactly when</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-comment">/// `active + liveAhead &lt; cap`: every earlier ask that is still coming back</span>
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">/// has its slot reserved, so nobody who asked first is jumped by somebody who</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-comment">/// asked later, and an earlier ask whose caller has not come back (see</span>
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-comment">/// `waiterIsLive`) reserves nothing, so it does not hold up the asks behind it</span>
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-comment">/// while it keeps its place in line. Spare room beyond the earlier asks is</span>
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-comment">/// never withheld. `maxPerHolder` caps how many leases any ONE holder may hold</span>
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-comment">/// at once, regardless of pressure, so a single busy agent cannot monopolize</span>
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-comment">/// an otherwise-quiet machine. An agent that never releases loses its lease</span>
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-comment">/// at `ExpiresAt` — reclaimed on the very next `request` call, not on a</span>
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-comment">/// timer of its own, so a crashed agent can never hold a slot forever. A</span>
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-comment">/// waiter that stops asking loses its place the same way, so a crashed agent</span>
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-comment">/// at the front of the line cannot hold up everyone behind it.</span>
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">ExpensiveWorkLease</span> <span class="hljs-symbol">=</span>
<a id="L55"></a><span class="ln">  55</span>  
<a id="L56"></a><span class="ln">  56</span>    <span class="hljs-comment">/// The kinds of work worth leasing: the ones that actually cost real</span>
<a id="L57"></a><span class="ln">  57</span>    <span class="hljs-comment">/// memory. Deliberately NOT `StopSession`/list/read operations — refusing</span>
<a id="L58"></a><span class="ln">  58</span>    <span class="hljs-comment">/// those would block the very things that relieve pressure.</span>
<a id="L59"></a><span class="ln">  59</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span>
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionCreateOrWarmup</span>
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Rebuild</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FullBuild</span>
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestSuiteRun</span>
<a id="L65"></a><span class="ln">  65</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RunApp</span>
<a id="L66"></a><span class="ln">  66</span>  
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span>
<a id="L68"></a><span class="ln">  68</span>      <span class="hljs-keyword">let</span> all <span class="hljs-symbol">=</span> [ <span class="hljs-title">Kind</span>.<span class="hljs-title">SessionCreateOrWarmup</span>; <span class="hljs-title">Kind</span>.<span class="hljs-title">Rebuild</span>; <span class="hljs-title">Kind</span>.<span class="hljs-title">FullBuild</span>; <span class="hljs-title">Kind</span>.<span class="hljs-title">TestSuiteRun</span>; <span class="hljs-title">Kind</span>.<span class="hljs-title">RunApp</span> ]
<a id="L69"></a><span class="ln">  69</span>  
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-comment">/// The exhaustive wire token for each kind — the one place a `Kind`</span>
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-comment">/// becomes/comes from text (the HTTP lease endpoints, the guard hook).</span>
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-keyword">let</span> toToken <span class="hljs-symbol">=</span>
<a id="L73"></a><span class="ln">  73</span>        <span class="hljs-keyword">function</span>
<a id="L74"></a><span class="ln">  74</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Kind</span>.<span class="hljs-title">SessionCreateOrWarmup</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;session_create_or_warmup&quot;</span>
<a id="L75"></a><span class="ln">  75</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Kind</span>.<span class="hljs-title">Rebuild</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;rebuild&quot;</span>
<a id="L76"></a><span class="ln">  76</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Kind</span>.<span class="hljs-title">FullBuild</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;full_build&quot;</span>
<a id="L77"></a><span class="ln">  77</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Kind</span>.<span class="hljs-title">TestSuiteRun</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;test_suite_run&quot;</span>
<a id="L78"></a><span class="ln">  78</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Kind</span>.<span class="hljs-title">RunApp</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;run_app&quot;</span>
<a id="L79"></a><span class="ln">  79</span>  
<a id="L80"></a><span class="ln">  80</span>      <span class="hljs-keyword">let</span> tryParse (token<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Kind</span> option <span class="hljs-symbol">=</span> all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> k <span class="hljs-symbol">-&gt;</span> toToken k <span class="hljs-symbol">=</span> token)
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>      <span class="hljs-keyword">let</span> describe <span class="hljs-symbol">=</span>
<a id="L83"></a><span class="ln">  83</span>        <span class="hljs-keyword">function</span>
<a id="L84"></a><span class="ln">  84</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Kind</span>.<span class="hljs-title">SessionCreateOrWarmup</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;session create/warmup&quot;</span>
<a id="L85"></a><span class="ln">  85</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Kind</span>.<span class="hljs-title">Rebuild</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;hard-reset rebuild&quot;</span>
<a id="L86"></a><span class="ln">  86</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Kind</span>.<span class="hljs-title">FullBuild</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;full dotnet build&quot;</span>
<a id="L87"></a><span class="ln">  87</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Kind</span>.<span class="hljs-title">TestSuiteRun</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;test-suite run&quot;</span>
<a id="L88"></a><span class="ln">  88</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Kind</span>.<span class="hljs-title">RunApp</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;run app&quot;</span>
<a id="L89"></a><span class="ln">  89</span>  
<a id="L90"></a><span class="ln">  90</span>      <span class="hljs-comment">/// How long a granted lease is good for before it is reclaimed as</span>
<a id="L91"></a><span class="ln">  91</span>      <span class="hljs-comment">/// abandoned. Real durations for a large repo, not a guess —</span>
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-comment">/// `Rebuild`/`FullBuild` are `Timeouts.buildCompletion`, the build kill</span>
<a id="L93"></a><span class="ln">  93</span>      <span class="hljs-comment">/// timer; `RunApp` is long-running by nature.</span>
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-keyword">let</span> defaultTtl <span class="hljs-symbol">=</span>
<a id="L95"></a><span class="ln">  95</span>        <span class="hljs-keyword">function</span>
<a id="L96"></a><span class="ln">  96</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Kind</span>.<span class="hljs-title">SessionCreateOrWarmup</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Timeouts</span>.leaseTtlSessionCreate
<a id="L97"></a><span class="ln">  97</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Kind</span>.<span class="hljs-title">Rebuild</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Timeouts</span>.leaseTtlRebuild
<a id="L98"></a><span class="ln">  98</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Kind</span>.<span class="hljs-title">FullBuild</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Timeouts</span>.leaseTtlFullBuild
<a id="L99"></a><span class="ln">  99</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Kind</span>.<span class="hljs-title">TestSuiteRun</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Timeouts</span>.leaseTtlTestSuite
<a id="L100"></a><span class="ln"> 100</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Kind</span>.<span class="hljs-title">RunApp</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Timeouts</span>.leaseTtlRunApp
<a id="L101"></a><span class="ln"> 101</span>  
<a id="L102"></a><span class="ln"> 102</span>    <span class="hljs-comment">/// Opaque lease identity — a caller can compare/release by it, never</span>
<a id="L103"></a><span class="ln"> 103</span>    <span class="hljs-comment">/// construct one, so &quot;I made up my own lease id&quot; cannot happen.</span>
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">LeaseId</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> <span class="hljs-title">LeaseId</span> <span class="hljs-keyword">of</span> string
<a id="L105"></a><span class="ln"> 105</span>  
<a id="L106"></a><span class="ln"> 106</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">LeaseId</span> <span class="hljs-symbol">=</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-keyword">let</span> create () <span class="hljs-symbol">:</span> <span class="hljs-title">LeaseId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LeaseId</span>(<span class="hljs-title">Guid</span>.<span class="hljs-title">NewGuid</span>().<span class="hljs-title">ToString</span> <span class="hljs-string">&quot;N&quot;</span>)
<a id="L108"></a><span class="ln"> 108</span>      <span class="hljs-keyword">let</span> value (<span class="hljs-title">LeaseId</span> s) <span class="hljs-symbol">=</span> s
<a id="L109"></a><span class="ln"> 109</span>  
<a id="L110"></a><span class="ln"> 110</span>      <span class="hljs-comment">/// Reconstruct a `LeaseId` from its wire form — the ONE legitimate use</span>
<a id="L111"></a><span class="ln"> 111</span>      <span class="hljs-comment">/// of the private constructor from outside this module: a `release`</span>
<a id="L112"></a><span class="ln"> 112</span>      <span class="hljs-comment">/// call arrives over HTTP carrying only the string a `Granted` decision</span>
<a id="L113"></a><span class="ln"> 113</span>      <span class="hljs-comment">/// handed out earlier, never a freshly-invented one. `release` itself</span>
<a id="L114"></a><span class="ln"> 114</span>      <span class="hljs-comment">/// is the actual safety net — a string that doesn&#39;t match any active</span>
<a id="L115"></a><span class="ln"> 115</span>      <span class="hljs-comment">/// lease (fabricated, stale, or someone else&#39;s) resolves to</span>
<a id="L116"></a><span class="ln"> 116</span>      <span class="hljs-comment">/// `ReleaseOutcome.AlreadyGone`, never to releasing the wrong lease.</span>
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-keyword">let</span> ofWire (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">LeaseId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">LeaseId</span> raw
<a id="L118"></a><span class="ln"> 118</span>  
<a id="L119"></a><span class="ln"> 119</span>    <span class="hljs-comment">/// The name an agent gave itself. Self-declared and spoofable, which is</span>
<a id="L120"></a><span class="ln"> 120</span>    <span class="hljs-comment">/// fine here: it labels a lease and separates siblings, it grants nothing.</span>
<a id="L121"></a><span class="ln"> 121</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L122"></a><span class="ln"> 122</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">AgentName</span> <span class="hljs-symbol">=</span>
<a id="L123"></a><span class="ln"> 123</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Named</span> <span class="hljs-keyword">of</span> string
<a id="L124"></a><span class="ln"> 124</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Anonymous</span>
<a id="L125"></a><span class="ln"> 125</span>  
<a id="L126"></a><span class="ln"> 126</span>    <span class="hljs-comment">/// Where the holder says it is working. Part of the identity so two</span>
<a id="L127"></a><span class="ln"> 127</span>    <span class="hljs-comment">/// sub-agents in two worktrees are two holders even before they name</span>
<a id="L128"></a><span class="ln"> 128</span>    <span class="hljs-comment">/// themselves.</span>
<a id="L129"></a><span class="ln"> 129</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">WorkingDirectory</span> <span class="hljs-symbol">=</span>
<a id="L131"></a><span class="ln"> 131</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">In</span> <span class="hljs-keyword">of</span> string
<a id="L132"></a><span class="ln"> 132</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unspecified</span>
<a id="L133"></a><span class="ln"> 133</span>  
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-comment">/// Who a lease is attributable to. Equality is the identity: the same</span>
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-comment">/// connection with a different agent name, or the same agent name in</span>
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-comment">/// another working directory, is a DIFFERENT holder.</span>
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Holder</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Connection</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">Agent</span><span class="hljs-symbol">:</span> <span class="hljs-title">AgentName</span>; <span class="hljs-title">Directory</span><span class="hljs-symbol">:</span> <span class="hljs-title">WorkingDirectory</span> }
<a id="L138"></a><span class="ln"> 138</span>  
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Holder</span> <span class="hljs-symbol">=</span>
<a id="L140"></a><span class="ln"> 140</span>      <span class="hljs-comment">/// Build a holder from the raw strings an MCP tool or HTTP caller gave.</span>
<a id="L141"></a><span class="ln"> 141</span>      <span class="hljs-comment">/// A blank name or directory is the absence of one, never a name.</span>
<a id="L142"></a><span class="ln"> 142</span>      <span class="hljs-keyword">let</span> make (connection<span class="hljs-symbol">:</span> string) (agentName<span class="hljs-symbol">:</span> string) (workingDirectory<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Holder</span> <span class="hljs-symbol">=</span>
<a id="L143"></a><span class="ln"> 143</span>        { <span class="hljs-title">Connection</span> <span class="hljs-symbol">=</span> connection
<a id="L144"></a><span class="ln"> 144</span>          <span class="hljs-title">Agent</span> <span class="hljs-symbol">=</span>
<a id="L145"></a><span class="ln"> 145</span>            (<span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> agentName <span class="hljs-keyword">with</span>
<a id="L146"></a><span class="ln"> 146</span>             <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AgentName</span>.<span class="hljs-title">Anonymous</span>
<a id="L147"></a><span class="ln"> 147</span>             <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AgentName</span>.<span class="hljs-title">Named</span>(agentName.<span class="hljs-title">Trim</span>()))
<a id="L148"></a><span class="ln"> 148</span>          <span class="hljs-title">Directory</span> <span class="hljs-symbol">=</span>
<a id="L149"></a><span class="ln"> 149</span>            (<span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> workingDirectory <span class="hljs-keyword">with</span>
<a id="L150"></a><span class="ln"> 150</span>             <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkingDirectory</span>.<span class="hljs-title">Unspecified</span>
<a id="L151"></a><span class="ln"> 151</span>             <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkingDirectory</span>.<span class="hljs-title">In</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">TrimEndingDirectorySeparator</span>(workingDirectory.<span class="hljs-title">Trim</span>()))) }
<a id="L152"></a><span class="ln"> 152</span>  
<a id="L153"></a><span class="ln"> 153</span>      <span class="hljs-comment">/// A caller that knows only one name for itself (the HTTP lease</span>
<a id="L154"></a><span class="ln"> 154</span>      <span class="hljs-comment">/// endpoint, the guard hook, the daemon&#39;s own create/rebuild asks).</span>
<a id="L155"></a><span class="ln"> 155</span>      <span class="hljs-keyword">let</span> ofConnection (connection<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Holder</span> <span class="hljs-symbol">=</span> make connection <span class="hljs-string">&quot;&quot;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L156"></a><span class="ln"> 156</span>  
<a id="L157"></a><span class="ln"> 157</span>      <span class="hljs-keyword">let</span> agentLabel (holder<span class="hljs-symbol">:</span> <span class="hljs-title">Holder</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L158"></a><span class="ln"> 158</span>        <span class="hljs-keyword">match</span> holder.<span class="hljs-title">Agent</span> <span class="hljs-keyword">with</span>
<a id="L159"></a><span class="ln"> 159</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">AgentName</span>.<span class="hljs-title">Named</span> name <span class="hljs-symbol">-&gt;</span> name
<a id="L160"></a><span class="ln"> 160</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">AgentName</span>.<span class="hljs-title">Anonymous</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;(unnamed)&quot;</span>
<a id="L161"></a><span class="ln"> 161</span>  
<a id="L162"></a><span class="ln"> 162</span>      <span class="hljs-keyword">let</span> directoryLabel (holder<span class="hljs-symbol">:</span> <span class="hljs-title">Holder</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L163"></a><span class="ln"> 163</span>        <span class="hljs-keyword">match</span> holder.<span class="hljs-title">Directory</span> <span class="hljs-keyword">with</span>
<a id="L164"></a><span class="ln"> 164</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkingDirectory</span>.<span class="hljs-title">In</span> directory <span class="hljs-symbol">-&gt;</span> directory
<a id="L165"></a><span class="ln"> 165</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkingDirectory</span>.<span class="hljs-title">Unspecified</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;(unspecified)&quot;</span>
<a id="L166"></a><span class="ln"> 166</span>  
<a id="L167"></a><span class="ln"> 167</span>      <span class="hljs-comment">/// One phrase for a refusal or a log line.</span>
<a id="L168"></a><span class="ln"> 168</span>      <span class="hljs-keyword">let</span> describe (holder<span class="hljs-symbol">:</span> <span class="hljs-title">Holder</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L169"></a><span class="ln"> 169</span>        <span class="hljs-keyword">let</span> agent <span class="hljs-symbol">=</span>
<a id="L170"></a><span class="ln"> 170</span>          <span class="hljs-keyword">match</span> holder.<span class="hljs-title">Agent</span> <span class="hljs-keyword">with</span>
<a id="L171"></a><span class="ln"> 171</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">AgentName</span>.<span class="hljs-title">Named</span> name <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;agent &#39;%s&#39;&quot;</span> name
<a id="L172"></a><span class="ln"> 172</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">AgentName</span>.<span class="hljs-title">Anonymous</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;an unnamed agent&quot;</span>
<a id="L173"></a><span class="ln"> 173</span>        <span class="hljs-keyword">match</span> holder.<span class="hljs-title">Directory</span> <span class="hljs-keyword">with</span>
<a id="L174"></a><span class="ln"> 174</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkingDirectory</span>.<span class="hljs-title">In</span> directory <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s on connection %s in %s&quot;</span> agent holder.<span class="hljs-title">Connection</span> directory
<a id="L175"></a><span class="ln"> 175</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkingDirectory</span>.<span class="hljs-title">Unspecified</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s on connection %s&quot;</span> agent holder.<span class="hljs-title">Connection</span>
<a id="L176"></a><span class="ln"> 176</span>  
<a id="L177"></a><span class="ln"> 177</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ActiveLease</span> <span class="hljs-symbol">=</span> {
<a id="L178"></a><span class="ln"> 178</span>      <span class="hljs-title">Id</span><span class="hljs-symbol">:</span> <span class="hljs-title">LeaseId</span>
<a id="L179"></a><span class="ln"> 179</span>      <span class="hljs-title">Kind</span><span class="hljs-symbol">:</span> <span class="hljs-title">Kind</span>
<a id="L180"></a><span class="ln"> 180</span>      <span class="hljs-title">Holder</span><span class="hljs-symbol">:</span> <span class="hljs-title">Holder</span>
<a id="L181"></a><span class="ln"> 181</span>      <span class="hljs-title">GrantedAt</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>
<a id="L182"></a><span class="ln"> 182</span>      <span class="hljs-title">ExpiresAt</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>
<a id="L183"></a><span class="ln"> 183</span>    }
<a id="L184"></a><span class="ln"> 184</span>  
<a id="L185"></a><span class="ln"> 185</span>    <span class="hljs-comment">/// One pending ask, keyed by (Holder, Kind) — a caller that calls</span>
<a id="L186"></a><span class="ln"> 186</span>    <span class="hljs-comment">/// `request` again for the SAME (holder, kind) before getting `Granted`</span>
<a id="L187"></a><span class="ln"> 187</span>    <span class="hljs-comment">/// is treated as a retry of the SAME queued ask, not a second one, so</span>
<a id="L188"></a><span class="ln"> 188</span>    <span class="hljs-comment">/// polling never creates duplicate queue entries or lets one holder cut</span>
<a id="L189"></a><span class="ln"> 189</span>    <span class="hljs-comment">/// the line by asking twice.</span>
<a id="L190"></a><span class="ln"> 190</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">QueuedRequest</span> <span class="hljs-symbol">=</span> {
<a id="L191"></a><span class="ln"> 191</span>      <span class="hljs-title">Holder</span><span class="hljs-symbol">:</span> <span class="hljs-title">Holder</span>
<a id="L192"></a><span class="ln"> 192</span>      <span class="hljs-title">Kind</span><span class="hljs-symbol">:</span> <span class="hljs-title">Kind</span>
<a id="L193"></a><span class="ln"> 193</span>      <span class="hljs-comment">/// Monotonic arrival order — FIFO by this, not by wall-clock, so replay</span>
<a id="L194"></a><span class="ln"> 194</span>      <span class="hljs-comment">/// from a seed is exact regardless of clock resolution.</span>
<a id="L195"></a><span class="ln"> 195</span>      <span class="hljs-title">Seq</span><span class="hljs-symbol">:</span> int64
<a id="L196"></a><span class="ln"> 196</span>      <span class="hljs-title">FirstAskedAt</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>
<a id="L197"></a><span class="ln"> 197</span>      <span class="hljs-comment">/// The last time the holder asked. An ask that is not repeated within</span>
<a id="L198"></a><span class="ln"> 198</span>      <span class="hljs-comment">/// `Timeouts.leaseAskStaleAfter` is abandoned and loses its place.</span>
<a id="L199"></a><span class="ln"> 199</span>      <span class="hljs-title">LastAskedAt</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>
<a id="L200"></a><span class="ln"> 200</span>      <span class="hljs-comment">/// When the holder was told to ask again (its last ask plus the retry-after it was handed). An ask that is</span>
<a id="L201"></a><span class="ln"> 201</span>      <span class="hljs-comment">/// more than `askGrace` past this has not come back when it said it would: the pool stops holding a slot for</span>
<a id="L202"></a><span class="ln"> 202</span>      <span class="hljs-comment">/// it, though it keeps its place in line (see `waiterIsLive`).</span>
<a id="L203"></a><span class="ln"> 203</span>      <span class="hljs-title">AskAgainBy</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>
<a id="L204"></a><span class="ln"> 204</span>    }
<a id="L205"></a><span class="ln"> 205</span>  
<a id="L206"></a><span class="ln"> 206</span>    <span class="hljs-comment">/// Why a queued caller is not running yet.</span>
<a id="L207"></a><span class="ln"> 207</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L208"></a><span class="ln"> 208</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">WaitReason</span> <span class="hljs-symbol">=</span>
<a id="L209"></a><span class="ln"> 209</span>      <span class="hljs-comment">/// The pool is at its cap for the current pressure (a cap of 0 at Critical).</span>
<a id="L210"></a><span class="ln"> 210</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AtCapacity</span>
<a id="L211"></a><span class="ln"> 211</span>      <span class="hljs-comment">/// There is room, but earlier asks are served first.</span>
<a id="L212"></a><span class="ln"> 212</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotYourTurn</span>
<a id="L213"></a><span class="ln"> 213</span>  
<a id="L214"></a><span class="ln"> 214</span>    <span class="hljs-comment">/// Everything a queued caller needs to know, as data. `Holding` is the</span>
<a id="L215"></a><span class="ln"> 215</span>    <span class="hljs-comment">/// set of leases that really occupy the pool at the moment of the answer.</span>
<a id="L216"></a><span class="ln"> 216</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Waiting</span> <span class="hljs-symbol">=</span> {
<a id="L217"></a><span class="ln"> 217</span>      <span class="hljs-title">Position</span><span class="hljs-symbol">:</span> int
<a id="L218"></a><span class="ln"> 218</span>      <span class="hljs-title">Kind</span><span class="hljs-symbol">:</span> <span class="hljs-title">Kind</span>
<a id="L219"></a><span class="ln"> 219</span>      <span class="hljs-title">Ahead</span><span class="hljs-symbol">:</span> <span class="hljs-title">QueuedRequest</span> list
<a id="L220"></a><span class="ln"> 220</span>      <span class="hljs-title">Holding</span><span class="hljs-symbol">:</span> <span class="hljs-title">ActiveLease</span> list
<a id="L221"></a><span class="ln"> 221</span>      <span class="hljs-title">Cap</span><span class="hljs-symbol">:</span> int
<a id="L222"></a><span class="ln"> 222</span>      <span class="hljs-title">Pressure</span><span class="hljs-symbol">:</span> <span class="hljs-title">MemoryPressure</span>
<a id="L223"></a><span class="ln"> 223</span>      <span class="hljs-title">Why</span><span class="hljs-symbol">:</span> <span class="hljs-title">WaitReason</span>
<a id="L224"></a><span class="ln"> 224</span>      <span class="hljs-title">RetryAfter</span><span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L225"></a><span class="ln"> 225</span>    }
<a id="L226"></a><span class="ln"> 226</span>  
<a id="L227"></a><span class="ln"> 227</span>    <span class="hljs-comment">/// Why a request will not be queued: waiting does not help, something the</span>
<a id="L228"></a><span class="ln"> 228</span>    <span class="hljs-comment">/// caller itself holds or has asked for is in the way.</span>
<a id="L229"></a><span class="ln"> 229</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L230"></a><span class="ln"> 230</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Refusal</span> <span class="hljs-symbol">=</span>
<a id="L231"></a><span class="ln"> 231</span>      <span class="hljs-comment">/// The holder already holds a lease of ANOTHER kind. Releasing it is what</span>
<a id="L232"></a><span class="ln"> 232</span>      <span class="hljs-comment">/// unblocks this, not time.</span>
<a id="L233"></a><span class="ln"> 233</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HoldsOtherKind</span> <span class="hljs-keyword">of</span> held<span class="hljs-symbol">:</span> <span class="hljs-title">ActiveLease</span> <span class="hljs-symbol">*</span> asked<span class="hljs-symbol">:</span> <span class="hljs-title">Kind</span>
<a id="L234"></a><span class="ln"> 234</span>      <span class="hljs-comment">/// The holder already has an ask queued for another kind.</span>
<a id="L235"></a><span class="ln"> 235</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OtherKindQueued</span> <span class="hljs-keyword">of</span> queued<span class="hljs-symbol">:</span> <span class="hljs-title">Kind</span> <span class="hljs-symbol">*</span> asked<span class="hljs-symbol">:</span> <span class="hljs-title">Kind</span>
<a id="L236"></a><span class="ln"> 236</span>  
<a id="L237"></a><span class="ln"> 237</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L238"></a><span class="ln"> 238</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Decision</span> <span class="hljs-symbol">=</span>
<a id="L239"></a><span class="ln"> 239</span>      <span class="hljs-comment">/// The work may proceed now. `expiresAt` is when the lease is reclaimed</span>
<a id="L240"></a><span class="ln"> 240</span>      <span class="hljs-comment">/// if `release` is never called.</span>
<a id="L241"></a><span class="ln"> 241</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Granted</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LeaseId</span> <span class="hljs-symbol">*</span> expiresAt<span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>
<a id="L242"></a><span class="ln"> 242</span>      <span class="hljs-comment">/// This holder already holds a lease of this kind: here it is, unchanged.</span>
<a id="L243"></a><span class="ln"> 243</span>      <span class="hljs-comment">/// Asking again never renews it and never takes a second one.</span>
<a id="L244"></a><span class="ln"> 244</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AlreadyHeld</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ActiveLease</span>
<a id="L245"></a><span class="ln"> 245</span>      <span class="hljs-comment">/// Not now. See `Waiting` for the place in line and who holds the pool.</span>
<a id="L246"></a><span class="ln"> 246</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Queued</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Waiting</span>
<a id="L247"></a><span class="ln"> 247</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Refused</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Refusal</span>
<a id="L248"></a><span class="ln"> 248</span>  
<a id="L249"></a><span class="ln"> 249</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">PoolState</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Active</span><span class="hljs-symbol">:</span> <span class="hljs-title">ActiveLease</span> list; <span class="hljs-title">Queue</span><span class="hljs-symbol">:</span> <span class="hljs-title">QueuedRequest</span> list; <span class="hljs-title">NextSeq</span><span class="hljs-symbol">:</span> int64 }
<a id="L250"></a><span class="ln"> 250</span>  
<a id="L251"></a><span class="ln"> 251</span>    <span class="hljs-keyword">let</span> empty <span class="hljs-symbol">:</span> <span class="hljs-title">PoolState</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Active</span> <span class="hljs-symbol">=</span> []; <span class="hljs-title">Queue</span> <span class="hljs-symbol">=</span> []; <span class="hljs-title">NextSeq</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0L</span> }
<a id="L252"></a><span class="ln"> 252</span>  
<a id="L253"></a><span class="ln"> 253</span>    <span class="hljs-comment">/// Max concurrently-GRANTED leases, by pressure — escalates DOWN as</span>
<a id="L254"></a><span class="ln"> 254</span>    <span class="hljs-comment">/// pressure rises. Zero at `Critical`: nothing new starts, but everything</span>
<a id="L255"></a><span class="ln"> 255</span>    <span class="hljs-comment">/// already granted keeps running to completion or expiry.</span>
<a id="L256"></a><span class="ln"> 256</span>    <span class="hljs-keyword">let</span> maxConcurrentFor <span class="hljs-symbol">=</span>
<a id="L257"></a><span class="ln"> 257</span>      <span class="hljs-keyword">function</span>
<a id="L258"></a><span class="ln"> 258</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">MemoryPressure</span>.<span class="hljs-title">Normal</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">4</span>
<a id="L259"></a><span class="ln"> 259</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">MemoryPressure</span>.<span class="hljs-title">Tight</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1</span>
<a id="L260"></a><span class="ln"> 260</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">MemoryPressure</span>.<span class="hljs-title">Critical</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span>
<a id="L261"></a><span class="ln"> 261</span>  
<a id="L262"></a><span class="ln"> 262</span>    <span class="hljs-comment">/// Max leases any ONE holder may hold at once, at ANY pressure. Fixed at</span>
<a id="L263"></a><span class="ln"> 263</span>    <span class="hljs-comment">/// 1, deliberately: a holder that already holds a lease and asks for a</span>
<a id="L264"></a><span class="ln"> 264</span>    <span class="hljs-comment">/// SECOND one is refused outright rather than queued — hold-and-wait is</span>
<a id="L265"></a><span class="ln"> 265</span>    <span class="hljs-comment">/// exactly how a wait-for graph gets a cycle (a classic deadlock</span>
<a id="L266"></a><span class="ln"> 266</span>    <span class="hljs-comment">/// precondition, Coffman et al. 1971). One lease per member at a time</span>
<a id="L267"></a><span class="ln"> 267</span>    <span class="hljs-comment">/// makes that structurally impossible, the same &quot;make illegal states</span>
<a id="L268"></a><span class="ln"> 268</span>    <span class="hljs-comment">/// unrepresentable&quot; instinct this codebase already applies to domain</span>
<a id="L269"></a><span class="ln"> 269</span>    <span class="hljs-comment">/// types, applied here to a concurrency resource instead.</span>
<a id="L270"></a><span class="ln"> 270</span>    <span class="hljs-keyword">let</span> maxPerHolder <span class="hljs-symbol">=</span> <span class="hljs-number">1</span>
<a id="L271"></a><span class="ln"> 271</span>  
<a id="L272"></a><span class="ln"> 272</span>    <span class="hljs-comment">/// Retry-after base by pressure, before queue-position scaling and</span>
<a id="L273"></a><span class="ln"> 273</span>    <span class="hljs-comment">/// jitter. Jitter matters here specifically: several agents refused at</span>
<a id="L274"></a><span class="ln"> 274</span>    <span class="hljs-comment">/// the same instant (the exact shape of the incident this module exists</span>
<a id="L275"></a><span class="ln"> 275</span>    <span class="hljs-comment">/// for) would otherwise all wake up and retry in the same instant too —</span>
<a id="L276"></a><span class="ln"> 276</span>    <span class="hljs-comment">/// a synchronized retry stampede is what capped exponential backoff</span>
<a id="L277"></a><span class="ln"> 277</span>    <span class="hljs-comment">/// WITHOUT jitter is well known to produce (see AWS&#39;s &quot;Exponential</span>
<a id="L278"></a><span class="ln"> 278</span>    <span class="hljs-comment">/// Backoff and Jitter&quot;). `jitterFrac` spreads retries over a window</span>
<a id="L279"></a><span class="ln"> 279</span>    <span class="hljs-comment">/// instead of a single point in time.</span>
<a id="L280"></a><span class="ln"> 280</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> baseBackoff <span class="hljs-symbol">=</span>
<a id="L281"></a><span class="ln"> 281</span>      <span class="hljs-keyword">function</span>
<a id="L282"></a><span class="ln"> 282</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">MemoryPressure</span>.<span class="hljs-title">Normal</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Timeouts</span>.leaseRetryAfterNormal
<a id="L283"></a><span class="ln"> 283</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">MemoryPressure</span>.<span class="hljs-title">Tight</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Timeouts</span>.leaseRetryAfterTight
<a id="L284"></a><span class="ln"> 284</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">MemoryPressure</span>.<span class="hljs-title">Critical</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Timeouts</span>.leaseRetryAfterCritical
<a id="L285"></a><span class="ln"> 285</span>  
<a id="L286"></a><span class="ln"> 286</span>    <span class="hljs-comment">/// Full jitter, derived from the request&#39;s own identity so two different</span>
<a id="L287"></a><span class="ln"> 287</span>    <span class="hljs-comment">/// requesters land at two different points in the window — a fleet</span>
<a id="L288"></a><span class="ln"> 288</span>    <span class="hljs-comment">/// refused at the same instant fans out across it instead of every one of</span>
<a id="L289"></a><span class="ln"> 289</span>    <span class="hljs-comment">/// them retrying on the identical tick (the classic thundering-herd</span>
<a id="L290"></a><span class="ln"> 290</span>    <span class="hljs-comment">/// failure of backoff without jitter; see AWS&#39;s &quot;Exponential Backoff and</span>
<a id="L291"></a><span class="ln"> 291</span>    <span class="hljs-comment">/// Jitter&quot;). The draw depends only on `holder`/`kind`/`seq`, never on a</span>
<a id="L292"></a><span class="ln"> 292</span>    <span class="hljs-comment">/// random source, so one request always draws the same point.</span>
<a id="L293"></a><span class="ln"> 293</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> minRetryAfter <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.leaseMinRetryAfter
<a id="L294"></a><span class="ln"> 294</span>  
<a id="L295"></a><span class="ln"> 295</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> withJitter (holder<span class="hljs-symbol">:</span> <span class="hljs-title">Holder</span>) (kind<span class="hljs-symbol">:</span> <span class="hljs-title">Kind</span>) (seq<span class="hljs-symbol">:</span> int64) (computed<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">=</span>
<a id="L296"></a><span class="ln"> 296</span>      <span class="hljs-keyword">let</span> h <span class="hljs-symbol">=</span> <span class="hljs-title">HashCode</span>.<span class="hljs-title">Combine</span>(holder, kind, seq)
<a id="L297"></a><span class="ln"> 297</span>      <span class="hljs-keyword">let</span> frac <span class="hljs-symbol">=</span> float (uint32 h) <span class="hljs-symbol">/</span> float <span class="hljs-title">UInt32</span>.<span class="hljs-title">MaxValue</span>
<a id="L298"></a><span class="ln"> 298</span>      <span class="hljs-comment">// Floored so &quot;jittered down to (near) zero&quot; can never read as &quot;retry</span>
<a id="L299"></a><span class="ln"> 299</span>      <span class="hljs-comment">// immediately&quot; — a Wait always costs the caller at least a beat.</span>
<a id="L300"></a><span class="ln"> 300</span>      <span class="hljs-title">List</span>.max [ minRetryAfter; <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromTicks</span>(int64 (frac <span class="hljs-symbol">*</span> float computed.<span class="hljs-title">Ticks</span>)) ]
<a id="L301"></a><span class="ln"> 301</span>  
<a id="L302"></a><span class="ln"> 302</span>    <span class="hljs-comment">/// How many of the longest retry windows (`Timeouts.leaseRetryAfterCritical`) a queued ask may miss before the</span>
<a id="L303"></a><span class="ln"> 303</span>    <span class="hljs-comment">/// pool stops holding a slot for it.</span>
<a id="L304"></a><span class="ln"> 304</span>    <span class="hljs-keyword">let</span> graceInRetryWindows <span class="hljs-symbol">=</span> <span class="hljs-number">2.0</span>
<a id="L305"></a><span class="ln"> 305</span>  
<a id="L306"></a><span class="ln"> 306</span>    <span class="hljs-comment">/// How far past the retry-after it was handed a queued ask may be before the pool stops holding a slot for it.</span>
<a id="L307"></a><span class="ln"> 307</span>    <span class="hljs-comment">/// A caller that has not come back this long after it was told to is treated as gone for the purpose of</span>
<a id="L308"></a><span class="ln"> 308</span>    <span class="hljs-comment">/// granting: the asker behind it is served, and the ask keeps its place in line until it ages out at</span>
<a id="L309"></a><span class="ln"> 309</span>    <span class="hljs-comment">/// `Timeouts.leaseAskStaleAfter`, so a caller that was only slow is served first when it returns. Derived from</span>
<a id="L310"></a><span class="ln"> 310</span>    <span class="hljs-comment">/// the longest retry-after the pool hands out, not a new duration: an agent that spends a turn thinking between</span>
<a id="L311"></a><span class="ln"> 311</span>    <span class="hljs-comment">/// two asks is not skipped, and a ghost costs this much instead of the 5 minutes it used to.</span>
<a id="L312"></a><span class="ln"> 312</span>    <span class="hljs-keyword">let</span> askGrace <span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.leaseRetryAfterCritical <span class="hljs-symbol">*</span> graceInRetryWindows
<a id="L313"></a><span class="ln"> 313</span>  
<a id="L314"></a><span class="ln"> 314</span>    <span class="hljs-comment">/// Whether the pool still holds a slot for a queued ask at `now`: it came back when it was told to, give or take</span>
<a id="L315"></a><span class="ln"> 315</span>    <span class="hljs-comment">/// `askGrace`. A waiter that is not live is SKIPPED when the pool decides who is served, never removed: it keeps</span>
<a id="L316"></a><span class="ln"> 316</span>    <span class="hljs-comment">/// its place in line (its `Seq`) until `Timeouts.leaseAskStaleAfter` drops it, and the next time it asks it is</span>
<a id="L317"></a><span class="ln"> 317</span>    <span class="hljs-comment">/// live again and ahead of everyone who arrived after it.</span>
<a id="L318"></a><span class="ln"> 318</span>    <span class="hljs-keyword">let</span> waiterIsLive (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>) (waiter<span class="hljs-symbol">:</span> <span class="hljs-title">QueuedRequest</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span> now <span class="hljs-symbol">&lt;=</span> waiter.<span class="hljs-title">AskAgainBy</span> <span class="hljs-symbol">+</span> askGrace
<a id="L319"></a><span class="ln"> 319</span>  
<a id="L320"></a><span class="ln"> 320</span>    <span class="hljs-comment">/// The real reclaim: drop every lease whose `ExpiresAt` has passed, and</span>
<a id="L321"></a><span class="ln"> 321</span>    <span class="hljs-comment">/// every queued ask that has not been repeated within</span>
<a id="L322"></a><span class="ln"> 322</span>    <span class="hljs-comment">/// `Timeouts.leaseAskStaleAfter`.</span>
<a id="L323"></a><span class="ln"> 323</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> reapExpired (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>) (state<span class="hljs-symbol">:</span> <span class="hljs-title">PoolState</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">PoolState</span> <span class="hljs-symbol">=</span>
<a id="L324"></a><span class="ln"> 324</span>      { state <span class="hljs-keyword">with</span>
<a id="L325"></a><span class="ln"> 325</span>          <span class="hljs-title">Active</span> <span class="hljs-symbol">=</span> state.<span class="hljs-title">Active</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> l <span class="hljs-symbol">-&gt;</span> l.<span class="hljs-title">ExpiresAt</span> <span class="hljs-symbol">&gt;</span> now)
<a id="L326"></a><span class="ln"> 326</span>          <span class="hljs-title">Queue</span> <span class="hljs-symbol">=</span> state.<span class="hljs-title">Queue</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> q <span class="hljs-symbol">-&gt;</span> q.<span class="hljs-title">LastAskedAt</span> <span class="hljs-symbol">+</span> <span class="hljs-title">Timeouts</span>.leaseAskStaleAfter <span class="hljs-symbol">&gt;</span> now) }
<a id="L327"></a><span class="ln"> 327</span>  
<a id="L328"></a><span class="ln"> 328</span>    <span class="hljs-comment">/// What a repeat ask for a kind the holder already holds does.</span>
<a id="L329"></a><span class="ln"> 329</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L330"></a><span class="ln"> 330</span>    <span class="hljs-keyword">type</span> <span class="hljs-keyword">private</span> <span class="hljs-title">ReAsk</span> <span class="hljs-symbol">=</span>
<a id="L331"></a><span class="ln"> 331</span>      <span class="hljs-comment">/// Hand back the lease it already has.</span>
<a id="L332"></a><span class="ln"> 332</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReturnExisting</span>
<a id="L333"></a><span class="ln"> 333</span>      <span class="hljs-comment">/// Take another one (the twin that breaks idempotence).</span>
<a id="L334"></a><span class="ln"> 334</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">GrantAnother</span>
<a id="L335"></a><span class="ln"> 335</span>  
<a id="L336"></a><span class="ln"> 336</span>    <span class="hljs-comment">/// Who may be granted when the pool has room. The INVARIANT the real rule enforces: an ask is granted exactly</span>
<a id="L337"></a><span class="ln"> 337</span>    <span class="hljs-comment">/// when the room left after every LIVE earlier ask has its slot is still positive, that is</span>
<a id="L338"></a><span class="ln"> 338</span>    <span class="hljs-comment">/// `active + liveAhead &lt; cap`. So a grantable earlier ask is never jumped (its slot is reserved), and an earlier</span>
<a id="L339"></a><span class="ln"> 339</span>    <span class="hljs-comment">/// ask that cannot go (its caller has not come back, see `waiterIsLive`) reserves nothing, so it does not hold</span>
<a id="L340"></a><span class="ln"> 340</span>    <span class="hljs-comment">/// up the ask behind it.</span>
<a id="L341"></a><span class="ln"> 341</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L342"></a><span class="ln"> 342</span>    <span class="hljs-keyword">type</span> <span class="hljs-keyword">private</span> <span class="hljs-title">Admit</span> <span class="hljs-symbol">=</span>
<a id="L343"></a><span class="ln"> 343</span>      <span class="hljs-comment">/// `active + liveAhead &lt; cap`.</span>
<a id="L344"></a><span class="ln"> 344</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReserveForLiveAhead</span>
<a id="L345"></a><span class="ln"> 345</span>      <span class="hljs-comment">/// Only the front of the queue, whether or not it is asking and whatever room there is (the pool before this</span>
<a id="L346"></a><span class="ln"> 346</span>      <span class="hljs-comment">/// rule): room no earlier ask needs is withheld, and a head whose caller is gone blocks the line.</span>
<a id="L347"></a><span class="ln"> 347</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FrontOnly</span>
<a id="L348"></a><span class="ln"> 348</span>      <span class="hljs-comment">/// Anyone with room, whoever is ahead (the twin that breaks fairness).</span>
<a id="L349"></a><span class="ln"> 349</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AnyoneWithRoom</span>
<a id="L350"></a><span class="ln"> 350</span>  
<a id="L351"></a><span class="ln"> 351</span>    <span class="hljs-comment">/// The places the real pool and its twins differ, injected so every</span>
<a id="L352"></a><span class="ln"> 352</span>    <span class="hljs-comment">/// twin shares every other line of the real decision logic.</span>
<a id="L353"></a><span class="ln"> 353</span>    <span class="hljs-keyword">type</span> <span class="hljs-keyword">private</span> <span class="hljs-title">Policy</span> <span class="hljs-symbol">=</span> {
<a id="L354"></a><span class="ln"> 354</span>      <span class="hljs-comment">/// Who may be granted when there is room.</span>
<a id="L355"></a><span class="ln"> 355</span>      <span class="hljs-title">Admit</span><span class="hljs-symbol">:</span> <span class="hljs-title">Admit</span>
<a id="L356"></a><span class="ln"> 356</span>      <span class="hljs-comment">/// Whether leases and stale asks are reclaimed. Without it a crashed</span>
<a id="L357"></a><span class="ln"> 357</span>      <span class="hljs-comment">/// agent deadlocks the pool forever.</span>
<a id="L358"></a><span class="ln"> 358</span>      <span class="hljs-title">Reap</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PoolState</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PoolState</span>
<a id="L359"></a><span class="ln"> 359</span>      <span class="hljs-comment">/// How a caller is identified. The real pool uses the holder as given;</span>
<a id="L360"></a><span class="ln"> 360</span>      <span class="hljs-comment">/// the collapsed twin keeps only the connection, as the pool did before.</span>
<a id="L361"></a><span class="ln"> 361</span>      <span class="hljs-title">Identify</span><span class="hljs-symbol">:</span> <span class="hljs-title">Holder</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Holder</span>
<a id="L362"></a><span class="ln"> 362</span>      <span class="hljs-title">ReAsk</span><span class="hljs-symbol">:</span> <span class="hljs-title">ReAsk</span>
<a id="L363"></a><span class="ln"> 363</span>    }
<a id="L364"></a><span class="ln"> 364</span>  
<a id="L365"></a><span class="ln"> 365</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> realPolicy <span class="hljs-symbol">:</span> <span class="hljs-title">Policy</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Admit</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Admit</span>.<span class="hljs-title">ReserveForLiveAhead</span>; <span class="hljs-title">Reap</span> <span class="hljs-symbol">=</span> reapExpired; <span class="hljs-title">Identify</span> <span class="hljs-symbol">=</span> id; <span class="hljs-title">ReAsk</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ReAsk</span>.<span class="hljs-title">ReturnExisting</span> }
<a id="L366"></a><span class="ln"> 366</span>  
<a id="L367"></a><span class="ln"> 367</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> requestCore (policy<span class="hljs-symbol">:</span> <span class="hljs-title">Policy</span>) (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>) (pressure<span class="hljs-symbol">:</span> <span class="hljs-title">MemoryPressure</span>) (state<span class="hljs-symbol">:</span> <span class="hljs-title">PoolState</span>) (asker<span class="hljs-symbol">:</span> <span class="hljs-title">Holder</span>) (kind<span class="hljs-symbol">:</span> <span class="hljs-title">Kind</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">PoolState</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Decision</span> <span class="hljs-symbol">=</span>
<a id="L368"></a><span class="ln"> 368</span>      <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span> policy.<span class="hljs-title">Reap</span> now state
<a id="L369"></a><span class="ln"> 369</span>      <span class="hljs-keyword">let</span> holder <span class="hljs-symbol">=</span> policy.<span class="hljs-title">Identify</span> asker
<a id="L370"></a><span class="ln"> 370</span>      <span class="hljs-keyword">let</span> mine <span class="hljs-symbol">=</span> state.<span class="hljs-title">Active</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> l <span class="hljs-symbol">-&gt;</span> l.<span class="hljs-title">Holder</span> <span class="hljs-symbol">=</span> holder)
<a id="L371"></a><span class="ln"> 371</span>      <span class="hljs-keyword">let</span> holdsThisKind <span class="hljs-symbol">=</span> mine <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> l <span class="hljs-symbol">-&gt;</span> l.<span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> kind)
<a id="L372"></a><span class="ln"> 372</span>      <span class="hljs-keyword">match</span> holdsThisKind, policy.<span class="hljs-title">ReAsk</span> <span class="hljs-keyword">with</span>
<a id="L373"></a><span class="ln"> 373</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> lease, <span class="hljs-title">ReAsk</span>.<span class="hljs-title">ReturnExisting</span> <span class="hljs-symbol">-&gt;</span> state, <span class="hljs-title">Decision</span>.<span class="hljs-title">AlreadyHeld</span> lease
<a id="L374"></a><span class="ln"> 374</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L375"></a><span class="ln"> 375</span>        <span class="hljs-comment">// A holder may have AT MOST ONE outstanding claim on the pool at a</span>
<a id="L376"></a><span class="ln"> 376</span>        <span class="hljs-comment">// time — active OR queued, and for ANY kind. Counting only active</span>
<a id="L377"></a><span class="ln"> 377</span>        <span class="hljs-comment">// leases here would let a holder queue several DIFFERENT kinds at</span>
<a id="L378"></a><span class="ln"> 378</span>        <span class="hljs-comment">// once (ask for a build, then — before that resolves — ask for a test</span>
<a id="L379"></a><span class="ln"> 379</span>        <span class="hljs-comment">// run too): each ask alone looks fine, but the holder now has two</span>
<a id="L380"></a><span class="ln"> 380</span>        <span class="hljs-comment">// outstanding claims, which is hold-and-wait in every way that</span>
<a id="L381"></a><span class="ln"> 381</span>        <span class="hljs-comment">// matters even though neither claim is &quot;active&quot; yet. One claim per</span>
<a id="L382"></a><span class="ln"> 382</span>        <span class="hljs-comment">// holder, full stop, is what actually keeps &quot;one lease per member at a</span>
<a id="L383"></a><span class="ln"> 383</span>        <span class="hljs-comment">// time&quot; true.</span>
<a id="L384"></a><span class="ln"> 384</span>        <span class="hljs-keyword">let</span> otherKindHeld <span class="hljs-symbol">=</span>
<a id="L385"></a><span class="ln"> 385</span>          <span class="hljs-keyword">match</span> policy.<span class="hljs-title">ReAsk</span> <span class="hljs-keyword">with</span>
<a id="L386"></a><span class="ln"> 386</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ReAsk</span>.<span class="hljs-title">ReturnExisting</span> <span class="hljs-symbol">-&gt;</span> mine
<a id="L387"></a><span class="ln"> 387</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ReAsk</span>.<span class="hljs-title">GrantAnother</span> <span class="hljs-symbol">-&gt;</span> mine <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> l <span class="hljs-symbol">-&gt;</span> l.<span class="hljs-title">Kind</span> <span class="hljs-symbol">&lt;&gt;</span> kind)
<a id="L388"></a><span class="ln"> 388</span>        <span class="hljs-keyword">let</span> otherKindQueued <span class="hljs-symbol">=</span> state.<span class="hljs-title">Queue</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> q <span class="hljs-symbol">-&gt;</span> q.<span class="hljs-title">Holder</span> <span class="hljs-symbol">=</span> holder <span class="hljs-symbol">&amp;&amp;</span> q.<span class="hljs-title">Kind</span> <span class="hljs-symbol">&lt;&gt;</span> kind)
<a id="L389"></a><span class="ln"> 389</span>        <span class="hljs-comment">// Refused, not queued: what unblocks this is THIS holder releasing its</span>
<a id="L390"></a><span class="ln"> 390</span>        <span class="hljs-comment">// active lease or resolving its other outstanding ask, not time</span>
<a id="L391"></a><span class="ln"> 391</span>        <span class="hljs-comment">// passing or pressure easing — so drop any stale queue entry of</span>
<a id="L392"></a><span class="ln"> 392</span>        <span class="hljs-comment">// theirs for THIS kind rather than let it linger (their other</span>
<a id="L393"></a><span class="ln"> 393</span>        <span class="hljs-comment">// pending kind, if any, is untouched: that is the ask actually still</span>
<a id="L394"></a><span class="ln"> 394</span>        <span class="hljs-comment">// outstanding).</span>
<a id="L395"></a><span class="ln"> 395</span>        <span class="hljs-keyword">let</span> withoutMyEntry <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Queue</span> <span class="hljs-symbol">=</span> state.<span class="hljs-title">Queue</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> q <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> (q.<span class="hljs-title">Holder</span> <span class="hljs-symbol">=</span> holder <span class="hljs-symbol">&amp;&amp;</span> q.<span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> kind)) }
<a id="L396"></a><span class="ln"> 396</span>        <span class="hljs-keyword">match</span> otherKindHeld, otherKindQueued <span class="hljs-keyword">with</span>
<a id="L397"></a><span class="ln"> 397</span>        <span class="hljs-symbol">|</span> lease <span class="hljs-symbol">::</span> _, _ <span class="hljs-keyword">when</span> <span class="hljs-title">List</span>.length otherKindHeld <span class="hljs-symbol">&gt;=</span> maxPerHolder <span class="hljs-symbol">-&gt;</span>
<a id="L398"></a><span class="ln"> 398</span>          withoutMyEntry, <span class="hljs-title">Decision</span>.<span class="hljs-title">Refused</span>(<span class="hljs-title">Refusal</span>.<span class="hljs-title">HoldsOtherKind</span>(lease, kind))
<a id="L399"></a><span class="ln"> 399</span>        <span class="hljs-symbol">|</span> _, <span class="hljs-title">Some</span> other <span class="hljs-symbol">-&gt;</span> withoutMyEntry, <span class="hljs-title">Decision</span>.<span class="hljs-title">Refused</span>(<span class="hljs-title">Refusal</span>.<span class="hljs-title">OtherKindQueued</span>(other.<span class="hljs-title">Kind</span>, kind))
<a id="L400"></a><span class="ln"> 400</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L401"></a><span class="ln"> 401</span>          <span class="hljs-keyword">let</span> existing <span class="hljs-symbol">=</span> state.<span class="hljs-title">Queue</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> q <span class="hljs-symbol">-&gt;</span> q.<span class="hljs-title">Holder</span> <span class="hljs-symbol">=</span> holder <span class="hljs-symbol">&amp;&amp;</span> q.<span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> kind)
<a id="L402"></a><span class="ln"> 402</span>          <span class="hljs-keyword">let</span> mySeq, queueWithMine, nextSeq <span class="hljs-symbol">=</span>
<a id="L403"></a><span class="ln"> 403</span>            <span class="hljs-keyword">match</span> existing <span class="hljs-keyword">with</span>
<a id="L404"></a><span class="ln"> 404</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> q <span class="hljs-symbol">-&gt;</span>
<a id="L405"></a><span class="ln"> 405</span>              q.<span class="hljs-title">Seq</span>,
<a id="L406"></a><span class="ln"> 406</span>              state.<span class="hljs-title">Queue</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">if</span> e.<span class="hljs-title">Seq</span> <span class="hljs-symbol">=</span> q.<span class="hljs-title">Seq</span> <span class="hljs-keyword">then</span> { e <span class="hljs-keyword">with</span> <span class="hljs-title">LastAskedAt</span> <span class="hljs-symbol">=</span> now } <span class="hljs-keyword">else</span> e),
<a id="L407"></a><span class="ln"> 407</span>              state.<span class="hljs-title">NextSeq</span>
<a id="L408"></a><span class="ln"> 408</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L409"></a><span class="ln"> 409</span>              <span class="hljs-keyword">let</span> seq <span class="hljs-symbol">=</span> state.<span class="hljs-title">NextSeq</span>
<a id="L410"></a><span class="ln"> 410</span>              seq,
<a id="L411"></a><span class="ln"> 411</span>              state.<span class="hljs-title">Queue</span> <span class="hljs-symbol">@</span> [ { <span class="hljs-title">Holder</span> <span class="hljs-symbol">=</span> holder; <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> kind; <span class="hljs-title">Seq</span> <span class="hljs-symbol">=</span> seq; <span class="hljs-title">FirstAskedAt</span> <span class="hljs-symbol">=</span> now; <span class="hljs-title">LastAskedAt</span> <span class="hljs-symbol">=</span> now; <span class="hljs-title">AskAgainBy</span> <span class="hljs-symbol">=</span> now } ],
<a id="L412"></a><span class="ln"> 412</span>              state.<span class="hljs-title">NextSeq</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span>
<a id="L413"></a><span class="ln"> 413</span>          <span class="hljs-keyword">let</span> sortedQueue <span class="hljs-symbol">=</span> queueWithMine <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortBy (<span class="hljs-keyword">fun</span> q <span class="hljs-symbol">-&gt;</span> q.<span class="hljs-title">Seq</span>)
<a id="L414"></a><span class="ln"> 414</span>          <span class="hljs-keyword">let</span> cap <span class="hljs-symbol">=</span> maxConcurrentFor pressure
<a id="L415"></a><span class="ln"> 415</span>          <span class="hljs-keyword">let</span> activeCount <span class="hljs-symbol">=</span> <span class="hljs-title">List</span>.length state.<span class="hljs-title">Active</span>
<a id="L416"></a><span class="ln"> 416</span>          <span class="hljs-keyword">let</span> roomForOne <span class="hljs-symbol">=</span> activeCount <span class="hljs-symbol">&lt;</span> cap
<a id="L417"></a><span class="ln"> 417</span>          <span class="hljs-keyword">let</span> earlier <span class="hljs-symbol">=</span> sortedQueue <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.takeWhile (<span class="hljs-keyword">fun</span> q <span class="hljs-symbol">-&gt;</span> q.<span class="hljs-title">Seq</span> <span class="hljs-symbol">&lt;&gt;</span> mySeq)
<a id="L418"></a><span class="ln"> 418</span>          <span class="hljs-keyword">let</span> admitted <span class="hljs-symbol">=</span>
<a id="L419"></a><span class="ln"> 419</span>            <span class="hljs-keyword">match</span> policy.<span class="hljs-title">Admit</span> <span class="hljs-keyword">with</span>
<a id="L420"></a><span class="ln"> 420</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Admit</span>.<span class="hljs-title">ReserveForLiveAhead</span> <span class="hljs-symbol">-&gt;</span> activeCount <span class="hljs-symbol">+</span> <span class="hljs-title">List</span>.length (earlier <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (waiterIsLive now)) <span class="hljs-symbol">&lt;</span> cap
<a id="L421"></a><span class="ln"> 421</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Admit</span>.<span class="hljs-title">FrontOnly</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">List</span>.isEmpty earlier
<a id="L422"></a><span class="ln"> 422</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Admit</span>.<span class="hljs-title">AnyoneWithRoom</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L423"></a><span class="ln"> 423</span>          <span class="hljs-keyword">match</span> roomForOne <span class="hljs-symbol">&amp;&amp;</span> admitted <span class="hljs-keyword">with</span>
<a id="L424"></a><span class="ln"> 424</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L425"></a><span class="ln"> 425</span>            <span class="hljs-keyword">let</span> leaseId <span class="hljs-symbol">=</span> <span class="hljs-title">LeaseId</span>.create ()
<a id="L426"></a><span class="ln"> 426</span>            <span class="hljs-keyword">let</span> expiresAt <span class="hljs-symbol">=</span> now <span class="hljs-symbol">+</span> <span class="hljs-title">Kind</span>.defaultTtl kind
<a id="L427"></a><span class="ln"> 427</span>            <span class="hljs-keyword">let</span> lease <span class="hljs-symbol">=</span> { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> leaseId; <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> kind; <span class="hljs-title">Holder</span> <span class="hljs-symbol">=</span> holder; <span class="hljs-title">GrantedAt</span> <span class="hljs-symbol">=</span> now; <span class="hljs-title">ExpiresAt</span> <span class="hljs-symbol">=</span> expiresAt }
<a id="L428"></a><span class="ln"> 428</span>            <span class="hljs-keyword">let</span> queue&#39; <span class="hljs-symbol">=</span> sortedQueue <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> q <span class="hljs-symbol">-&gt;</span> q.<span class="hljs-title">Seq</span> <span class="hljs-symbol">&lt;&gt;</span> mySeq)
<a id="L429"></a><span class="ln"> 429</span>            { state <span class="hljs-keyword">with</span> <span class="hljs-title">Active</span> <span class="hljs-symbol">=</span> lease <span class="hljs-symbol">::</span> state.<span class="hljs-title">Active</span>; <span class="hljs-title">Queue</span> <span class="hljs-symbol">=</span> queue&#39;; <span class="hljs-title">NextSeq</span> <span class="hljs-symbol">=</span> nextSeq }, <span class="hljs-title">Decision</span>.<span class="hljs-title">Granted</span>(leaseId, expiresAt)
<a id="L430"></a><span class="ln"> 430</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L431"></a><span class="ln"> 431</span>            <span class="hljs-keyword">let</span> position <span class="hljs-symbol">=</span> sortedQueue <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.findIndex (<span class="hljs-keyword">fun</span> q <span class="hljs-symbol">-&gt;</span> q.<span class="hljs-title">Seq</span> <span class="hljs-symbol">=</span> mySeq)
<a id="L432"></a><span class="ln"> 432</span>            <span class="hljs-keyword">let</span> computed <span class="hljs-symbol">=</span> baseBackoff pressure <span class="hljs-symbol">+</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(float position <span class="hljs-symbol">*</span> <span class="hljs-number">3.0</span>)
<a id="L433"></a><span class="ln"> 433</span>            <span class="hljs-keyword">let</span> why <span class="hljs-symbol">=</span>
<a id="L434"></a><span class="ln"> 434</span>              <span class="hljs-keyword">match</span> roomForOne <span class="hljs-keyword">with</span>
<a id="L435"></a><span class="ln"> 435</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WaitReason</span>.<span class="hljs-title">NotYourTurn</span>
<a id="L436"></a><span class="ln"> 436</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WaitReason</span>.<span class="hljs-title">AtCapacity</span>
<a id="L437"></a><span class="ln"> 437</span>            <span class="hljs-keyword">let</span> retryAfter <span class="hljs-symbol">=</span> withJitter holder kind mySeq computed
<a id="L438"></a><span class="ln"> 438</span>            <span class="hljs-keyword">let</span> waiting <span class="hljs-symbol">:</span> <span class="hljs-title">Waiting</span> <span class="hljs-symbol">=</span>
<a id="L439"></a><span class="ln"> 439</span>              { <span class="hljs-title">Position</span> <span class="hljs-symbol">=</span> position <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L440"></a><span class="ln"> 440</span>                <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> kind
<a id="L441"></a><span class="ln"> 441</span>                <span class="hljs-title">Ahead</span> <span class="hljs-symbol">=</span> earlier
<a id="L442"></a><span class="ln"> 442</span>                <span class="hljs-title">Holding</span> <span class="hljs-symbol">=</span> state.<span class="hljs-title">Active</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortBy (<span class="hljs-keyword">fun</span> l <span class="hljs-symbol">-&gt;</span> l.<span class="hljs-title">GrantedAt</span>, l.<span class="hljs-title">ExpiresAt</span>)
<a id="L443"></a><span class="ln"> 443</span>                <span class="hljs-title">Cap</span> <span class="hljs-symbol">=</span> cap
<a id="L444"></a><span class="ln"> 444</span>                <span class="hljs-title">Pressure</span> <span class="hljs-symbol">=</span> pressure
<a id="L445"></a><span class="ln"> 445</span>                <span class="hljs-title">Why</span> <span class="hljs-symbol">=</span> why
<a id="L446"></a><span class="ln"> 446</span>                <span class="hljs-title">RetryAfter</span> <span class="hljs-symbol">=</span> retryAfter }
<a id="L447"></a><span class="ln"> 447</span>            <span class="hljs-comment">// The ask is told when to come back; that moment is what `waiterIsLive` measures it against.</span>
<a id="L448"></a><span class="ln"> 448</span>            <span class="hljs-keyword">let</span> told <span class="hljs-symbol">=</span> sortedQueue <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> q <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">if</span> q.<span class="hljs-title">Seq</span> <span class="hljs-symbol">=</span> mySeq <span class="hljs-keyword">then</span> { q <span class="hljs-keyword">with</span> <span class="hljs-title">AskAgainBy</span> <span class="hljs-symbol">=</span> now <span class="hljs-symbol">+</span> retryAfter } <span class="hljs-keyword">else</span> q)
<a id="L449"></a><span class="ln"> 449</span>            { state <span class="hljs-keyword">with</span> <span class="hljs-title">Queue</span> <span class="hljs-symbol">=</span> told; <span class="hljs-title">NextSeq</span> <span class="hljs-symbol">=</span> nextSeq }, <span class="hljs-title">Decision</span>.<span class="hljs-title">Queued</span> waiting
<a id="L450"></a><span class="ln"> 450</span>  
<a id="L451"></a><span class="ln"> 451</span>    <span class="hljs-comment">/// The one decision function. Pure: same `now`/`pressure`/`state`/</span>
<a id="L452"></a><span class="ln"> 452</span>    <span class="hljs-comment">/// `holder`/`kind` in, same `(state&#39;, Decision)` out, every time (a granted</span>
<a id="L453"></a><span class="ln"> 453</span>    <span class="hljs-comment">/// lease&#39;s id is the one fresh GUID) — replayable and DST-able exactly</span>
<a id="L454"></a><span class="ln"> 454</span>    <span class="hljs-comment">/// like `HealthAnomaly.step`/`MemorySupervisor.step`. `holder` identifies</span>
<a id="L455"></a><span class="ln"> 455</span>    <span class="hljs-comment">/// the AGENT (not a fresh id per call), so a queued-then-retry sequence is</span>
<a id="L456"></a><span class="ln"> 456</span>    <span class="hljs-comment">/// recognized as the SAME ask.</span>
<a id="L457"></a><span class="ln"> 457</span>    <span class="hljs-keyword">let</span> request <span class="hljs-symbol">=</span> requestCore realPolicy
<a id="L458"></a><span class="ln"> 458</span>  
<a id="L459"></a><span class="ln"> 459</span>    <span class="hljs-comment">/// TWIN: identical decision logic, but NEVER reclaims an expired lease or a</span>
<a id="L460"></a><span class="ln"> 460</span>    <span class="hljs-comment">/// stale ask. An agent that crashes without releasing holds its slot</span>
<a id="L461"></a><span class="ln"> 461</span>    <span class="hljs-comment">/// FOREVER under this twin — which is exactly the failure `request`&#39;s</span>
<a id="L462"></a><span class="ln"> 462</span>    <span class="hljs-comment">/// reaping step exists to prevent. Exists so &quot;every lease expires&quot; can be</span>
<a id="L463"></a><span class="ln"> 463</span>    <span class="hljs-comment">/// shown to have teeth: it must FAIL against this.</span>
<a id="L464"></a><span class="ln"> 464</span>    <span class="hljs-keyword">let</span> requestNeverExpiresTwin <span class="hljs-symbol">=</span> requestCore { realPolicy <span class="hljs-keyword">with</span> <span class="hljs-title">Reap</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> _ state <span class="hljs-symbol">-&gt;</span> state }
<a id="L465"></a><span class="ln"> 465</span>  
<a id="L466"></a><span class="ln"> 466</span>    <span class="hljs-comment">/// TWIN: identifies a caller by its connection alone, as the pool did</span>
<a id="L467"></a><span class="ln"> 467</span>    <span class="hljs-comment">/// before. Two sub-agents on one connection become one holder, so one is</span>
<a id="L468"></a><span class="ln"> 468</span>    <span class="hljs-comment">/// told it holds the other&#39;s lease. Exists so &quot;a refusal names the real</span>
<a id="L469"></a><span class="ln"> 469</span>    <span class="hljs-comment">/// holder&quot; can be shown to have teeth.</span>
<a id="L470"></a><span class="ln"> 470</span>    <span class="hljs-keyword">let</span> requestCollapsedIdentityTwin <span class="hljs-symbol">=</span>
<a id="L471"></a><span class="ln"> 471</span>      requestCore { realPolicy <span class="hljs-keyword">with</span> <span class="hljs-title">Identify</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> h <span class="hljs-symbol">-&gt;</span> { h <span class="hljs-keyword">with</span> <span class="hljs-title">Agent</span> <span class="hljs-symbol">=</span> <span class="hljs-title">AgentName</span>.<span class="hljs-title">Anonymous</span>; <span class="hljs-title">Directory</span> <span class="hljs-symbol">=</span> <span class="hljs-title">WorkingDirectory</span>.<span class="hljs-title">Unspecified</span> } }
<a id="L472"></a><span class="ln"> 472</span>  
<a id="L473"></a><span class="ln"> 473</span>    <span class="hljs-comment">/// TWIN: a repeat ask for a kind the holder already holds takes a second</span>
<a id="L474"></a><span class="ln"> 474</span>    <span class="hljs-comment">/// lease instead of returning the first. Exists so &quot;the same holder asking</span>
<a id="L475"></a><span class="ln"> 475</span>    <span class="hljs-comment">/// again is idempotent&quot; and &quot;one holder never holds two&quot; can be shown to</span>
<a id="L476"></a><span class="ln"> 476</span>    <span class="hljs-comment">/// have teeth.</span>
<a id="L477"></a><span class="ln"> 477</span>    <span class="hljs-keyword">let</span> requestDuplicatesOnReAskTwin <span class="hljs-symbol">=</span> requestCore { realPolicy <span class="hljs-keyword">with</span> <span class="hljs-title">ReAsk</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ReAsk</span>.<span class="hljs-title">GrantAnother</span> }
<a id="L478"></a><span class="ln"> 478</span>  
<a id="L479"></a><span class="ln"> 479</span>    <span class="hljs-comment">/// TWIN: only the front of the queue may be granted, as the pool did before</span>
<a id="L480"></a><span class="ln"> 480</span>    <span class="hljs-comment">/// `Admit.ReserveForLiveAhead`. Room no earlier ask needs is withheld from the</span>
<a id="L481"></a><span class="ln"> 481</span>    <span class="hljs-comment">/// asker behind the head, and a head whose caller is gone blocks the line</span>
<a id="L482"></a><span class="ln"> 482</span>    <span class="hljs-comment">/// until its ask ages out. Exists so &quot;a waiter that cannot go does not hold up</span>
<a id="L483"></a><span class="ln"> 483</span>    <span class="hljs-comment">/// one that can&quot; can be shown to have teeth.</span>
<a id="L484"></a><span class="ln"> 484</span>    <span class="hljs-keyword">let</span> requestFrontOnlyTwin <span class="hljs-symbol">=</span> requestCore { realPolicy <span class="hljs-keyword">with</span> <span class="hljs-title">Admit</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Admit</span>.<span class="hljs-title">FrontOnly</span> }
<a id="L485"></a><span class="ln"> 485</span>  
<a id="L486"></a><span class="ln"> 486</span>    <span class="hljs-comment">/// TWIN: anyone with room is granted, whoever is ahead. A later ask takes the</span>
<a id="L487"></a><span class="ln"> 487</span>    <span class="hljs-comment">/// slot a live earlier ask was waiting for. Exists so &quot;a grantable earlier ask</span>
<a id="L488"></a><span class="ln"> 488</span>    <span class="hljs-comment">/// is never jumped&quot; can be shown to have teeth.</span>
<a id="L489"></a><span class="ln"> 489</span>    <span class="hljs-keyword">let</span> requestJumpsTheQueueTwin <span class="hljs-symbol">=</span> requestCore { realPolicy <span class="hljs-keyword">with</span> <span class="hljs-title">Admit</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Admit</span>.<span class="hljs-title">AnyoneWithRoom</span> }
<a id="L490"></a><span class="ln"> 490</span>  
<a id="L491"></a><span class="ln"> 491</span>    <span class="hljs-comment">/// Whether a release found a still-live lease. `AlreadyGone` is the</span>
<a id="L492"></a><span class="ln"> 492</span>    <span class="hljs-comment">/// fencing signal a pure coordination pool CAN actually give (it cannot</span>
<a id="L493"></a><span class="ln"> 493</span>    <span class="hljs-comment">/// stop a process mid-build the way a real fencing token can, per</span>
<a id="L494"></a><span class="ln"> 494</span>    <span class="hljs-comment">/// Kleppmann&#39;s &quot;How to do distributed locking&quot;): a caller that gets</span>
<a id="L495"></a><span class="ln"> 495</span>    <span class="hljs-comment">/// `AlreadyGone` back knows its lease had already expired and been</span>
<a id="L496"></a><span class="ln"> 496</span>    <span class="hljs-comment">/// reclaimed BEFORE it finished, which is grounds to treat whatever it</span>
<a id="L497"></a><span class="ln"> 497</span>    <span class="hljs-comment">/// just did as suspect rather than trustingly assuming it still held</span>
<a id="L498"></a><span class="ln"> 498</span>    <span class="hljs-comment">/// exclusive rights to do it.</span>
<a id="L499"></a><span class="ln"> 499</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L500"></a><span class="ln"> 500</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ReleaseOutcome</span> <span class="hljs-symbol">=</span>
<a id="L501"></a><span class="ln"> 501</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Released</span>
<a id="L502"></a><span class="ln"> 502</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AlreadyGone</span>
<a id="L503"></a><span class="ln"> 503</span>  
<a id="L504"></a><span class="ln"> 504</span>    <span class="hljs-comment">/// Release a held lease early — the normal path once the work finishes.</span>
<a id="L505"></a><span class="ln"> 505</span>    <span class="hljs-comment">/// `AlreadyGone` is not an error: the lease may simply have expired and</span>
<a id="L506"></a><span class="ln"> 506</span>    <span class="hljs-comment">/// been reclaimed already (see `ReleaseOutcome`&#39;s own doc comment for why</span>
<a id="L507"></a><span class="ln"> 507</span>    <span class="hljs-comment">/// a caller should still pay attention to which one it got back).</span>
<a id="L508"></a><span class="ln"> 508</span>    <span class="hljs-keyword">let</span> release (leaseId<span class="hljs-symbol">:</span> <span class="hljs-title">LeaseId</span>) (state<span class="hljs-symbol">:</span> <span class="hljs-title">PoolState</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">PoolState</span> <span class="hljs-symbol">*</span> <span class="hljs-title">ReleaseOutcome</span> <span class="hljs-symbol">=</span>
<a id="L509"></a><span class="ln"> 509</span>      <span class="hljs-keyword">match</span> state.<span class="hljs-title">Active</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">fun</span> l <span class="hljs-symbol">-&gt;</span> l.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> leaseId) <span class="hljs-keyword">with</span>
<a id="L510"></a><span class="ln"> 510</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> state, <span class="hljs-title">ReleaseOutcome</span>.<span class="hljs-title">AlreadyGone</span>
<a id="L511"></a><span class="ln"> 511</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Active</span> <span class="hljs-symbol">=</span> state.<span class="hljs-title">Active</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> l <span class="hljs-symbol">-&gt;</span> l.<span class="hljs-title">Id</span> <span class="hljs-symbol">&lt;&gt;</span> leaseId) }, <span class="hljs-title">ReleaseOutcome</span>.<span class="hljs-title">Released</span>
<a id="L512"></a><span class="ln"> 512</span>  
<a id="L513"></a><span class="ln"> 513</span>    <span class="hljs-comment">/// Release only when the lease belongs to the supplied CONNECTION. The</span>
<a id="L514"></a><span class="ln"> 514</span>    <span class="hljs-comment">/// connection is the ownership boundary for MCP callers: a guessed or</span>
<a id="L515"></a><span class="ln"> 515</span>    <span class="hljs-comment">/// stolen lease id must not let one connection release another</span>
<a id="L516"></a><span class="ln"> 516</span>    <span class="hljs-comment">/// connection&#39;s work. Sub-agents that share a connection can release each</span>
<a id="L517"></a><span class="ln"> 517</span>    <span class="hljs-comment">/// other&#39;s leases by id, because from the daemon they are one caller; the</span>
<a id="L518"></a><span class="ln"> 518</span>    <span class="hljs-comment">/// id is the capability, and only the holder is told it.</span>
<a id="L519"></a><span class="ln"> 519</span>    <span class="hljs-keyword">let</span> releaseOwned (connection<span class="hljs-symbol">:</span> string) (leaseId<span class="hljs-symbol">:</span> <span class="hljs-title">LeaseId</span>) (state<span class="hljs-symbol">:</span> <span class="hljs-title">PoolState</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">PoolState</span> <span class="hljs-symbol">*</span> <span class="hljs-title">ReleaseOutcome</span> <span class="hljs-symbol">=</span>
<a id="L520"></a><span class="ln"> 520</span>      <span class="hljs-keyword">match</span> state.<span class="hljs-title">Active</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> l <span class="hljs-symbol">-&gt;</span> l.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> leaseId) <span class="hljs-keyword">with</span>
<a id="L521"></a><span class="ln"> 521</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> lease <span class="hljs-keyword">when</span> lease.<span class="hljs-title">Holder</span>.<span class="hljs-title">Connection</span> <span class="hljs-symbol">=</span> connection <span class="hljs-symbol">-&gt;</span> release leaseId state
<a id="L522"></a><span class="ln"> 522</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> state, <span class="hljs-title">ReleaseOutcome</span>.<span class="hljs-title">AlreadyGone</span>
<a id="L523"></a><span class="ln"> 523</span>  
<a id="L524"></a><span class="ln"> 524</span>    <span class="hljs-comment">/// Take a holder&#39;s own queued ask for `kind` out of the line: the caller asked, was told to wait, and is not</span>
<a id="L525"></a><span class="ln"> 525</span>    <span class="hljs-comment">/// going to ask again (the daemon&#39;s create-time build gives up on a Queued answer and returns an error). Left in</span>
<a id="L526"></a><span class="ln"> 526</span>    <span class="hljs-comment">/// the line it would sit at the head, a ghost, until it aged out. It never touches a lease, another kind&#39;s ask, or</span>
<a id="L527"></a><span class="ln"> 527</span>    <span class="hljs-comment">/// anyone else&#39;s ask, and withdrawing an ask that is not queued changes nothing.</span>
<a id="L528"></a><span class="ln"> 528</span>    <span class="hljs-keyword">let</span> withdraw (holder<span class="hljs-symbol">:</span> <span class="hljs-title">Holder</span>) (kind<span class="hljs-symbol">:</span> <span class="hljs-title">Kind</span>) (state<span class="hljs-symbol">:</span> <span class="hljs-title">PoolState</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">PoolState</span> <span class="hljs-symbol">=</span>
<a id="L529"></a><span class="ln"> 529</span>      { state <span class="hljs-keyword">with</span> <span class="hljs-title">Queue</span> <span class="hljs-symbol">=</span> state.<span class="hljs-title">Queue</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> q <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> (q.<span class="hljs-title">Holder</span> <span class="hljs-symbol">=</span> holder <span class="hljs-symbol">&amp;&amp;</span> q.<span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> kind)) }
<a id="L530"></a><span class="ln"> 530</span>  
<a id="L531"></a><span class="ln"> 531</span>    <span class="hljs-comment">// ---------------------------------------------------------------------</span>
<a id="L532"></a><span class="ln"> 532</span>    <span class="hljs-comment">// Words. One place turns a decision into what an agent reads.</span>
<a id="L533"></a><span class="ln"> 533</span>    <span class="hljs-comment">// ---------------------------------------------------------------------</span>
<a id="L534"></a><span class="ln"> 534</span>  
<a id="L535"></a><span class="ln"> 535</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> clock (at<span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> at.<span class="hljs-title">ToUniversalTime</span>().<span class="hljs-title">ToString</span> <span class="hljs-string">&quot;HH:mm:ss&#39;Z&#39;&quot;</span>
<a id="L536"></a><span class="ln"> 536</span>  
<a id="L537"></a><span class="ln"> 537</span>    <span class="hljs-comment">/// How long until `at`, in the two largest units that matter.</span>
<a id="L538"></a><span class="ln"> 538</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> span (remaining<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L539"></a><span class="ln"> 539</span>      <span class="hljs-keyword">match</span> remaining <span class="hljs-symbol">&lt;=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span> <span class="hljs-keyword">with</span>
<a id="L540"></a><span class="ln"> 540</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;now&quot;</span>
<a id="L541"></a><span class="ln"> 541</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L542"></a><span class="ln"> 542</span>        <span class="hljs-keyword">match</span> int remaining.<span class="hljs-title">TotalHours</span>, remaining.<span class="hljs-title">Minutes</span>, remaining.<span class="hljs-title">Seconds</span> <span class="hljs-keyword">with</span>
<a id="L543"></a><span class="ln"> 543</span>        <span class="hljs-symbol">|</span> <span class="hljs-number">0</span>, <span class="hljs-number">0</span>, seconds <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%ds&quot;</span> seconds
<a id="L544"></a><span class="ln"> 544</span>        <span class="hljs-symbol">|</span> <span class="hljs-number">0</span>, minutes, seconds <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%dm %ds&quot;</span> minutes seconds
<a id="L545"></a><span class="ln"> 545</span>        <span class="hljs-symbol">|</span> hours, minutes, _ <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%dh %dm&quot;</span> hours minutes
<a id="L546"></a><span class="ln"> 546</span>  
<a id="L547"></a><span class="ln"> 547</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> describeLease (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>) (lease<span class="hljs-symbol">:</span> <span class="hljs-title">ActiveLease</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L548"></a><span class="ln"> 548</span>      sprintf
<a id="L549"></a><span class="ln"> 549</span>        <span class="hljs-string">&quot;%s held by %s, granted %s, expires %s (in %s)&quot;</span>
<a id="L550"></a><span class="ln"> 550</span>        (<span class="hljs-title">Kind</span>.describe lease.<span class="hljs-title">Kind</span>)
<a id="L551"></a><span class="ln"> 551</span>        (<span class="hljs-title">Holder</span>.describe lease.<span class="hljs-title">Holder</span>)
<a id="L552"></a><span class="ln"> 552</span>        (clock lease.<span class="hljs-title">GrantedAt</span>)
<a id="L553"></a><span class="ln"> 553</span>        (clock lease.<span class="hljs-title">ExpiresAt</span>)
<a id="L554"></a><span class="ln"> 554</span>        (span (lease.<span class="hljs-title">ExpiresAt</span> <span class="hljs-symbol">-</span> now))
<a id="L555"></a><span class="ln"> 555</span>  
<a id="L556"></a><span class="ln"> 556</span>    <span class="hljs-comment">/// A lease described to the one who holds it: no need to name the holder.</span>
<a id="L557"></a><span class="ln"> 557</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> describeOwn (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>) (lease<span class="hljs-symbol">:</span> <span class="hljs-title">ActiveLease</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L558"></a><span class="ln"> 558</span>      sprintf
<a id="L559"></a><span class="ln"> 559</span>        <span class="hljs-string">&quot;%s lease %s, granted %s, expires %s (in %s)&quot;</span>
<a id="L560"></a><span class="ln"> 560</span>        (<span class="hljs-title">Kind</span>.describe lease.<span class="hljs-title">Kind</span>)
<a id="L561"></a><span class="ln"> 561</span>        (<span class="hljs-title">LeaseId</span>.value lease.<span class="hljs-title">Id</span>)
<a id="L562"></a><span class="ln"> 562</span>        (clock lease.<span class="hljs-title">GrantedAt</span>)
<a id="L563"></a><span class="ln"> 563</span>        (clock lease.<span class="hljs-title">ExpiresAt</span>)
<a id="L564"></a><span class="ln"> 564</span>        (span (lease.<span class="hljs-title">ExpiresAt</span> <span class="hljs-symbol">-</span> now))
<a id="L565"></a><span class="ln"> 565</span>  
<a id="L566"></a><span class="ln"> 566</span>    <span class="hljs-comment">/// What an agent reads for a decision, at `now`. Names the holder, the</span>
<a id="L567"></a><span class="ln"> 567</span>    <span class="hljs-comment">/// kind of work, when it was granted and when it lapses, the caller&#39;s</span>
<a id="L568"></a><span class="ln"> 568</span>    <span class="hljs-comment">/// place in line, and what to do about it.</span>
<a id="L569"></a><span class="ln"> 569</span>    <span class="hljs-keyword">let</span> explain (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>) (decision<span class="hljs-symbol">:</span> <span class="hljs-title">Decision</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L570"></a><span class="ln"> 570</span>      <span class="hljs-keyword">match</span> decision <span class="hljs-keyword">with</span>
<a id="L571"></a><span class="ln"> 571</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">Granted</span>(leaseId, expiresAt) <span class="hljs-symbol">-&gt;</span>
<a id="L572"></a><span class="ln"> 572</span>        sprintf
<a id="L573"></a><span class="ln"> 573</span>          <span class="hljs-string">&quot;Granted: lease %s, expires %s (in %s). Release it with release_work_lease when the work finishes.&quot;</span>
<a id="L574"></a><span class="ln"> 574</span>          (<span class="hljs-title">LeaseId</span>.value leaseId)
<a id="L575"></a><span class="ln"> 575</span>          (clock expiresAt)
<a id="L576"></a><span class="ln"> 576</span>          (span (expiresAt <span class="hljs-symbol">-</span> now))
<a id="L577"></a><span class="ln"> 577</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">AlreadyHeld</span> lease <span class="hljs-symbol">-&gt;</span>
<a id="L578"></a><span class="ln"> 578</span>        sprintf
<a id="L579"></a><span class="ln"> 579</span>          <span class="hljs-string">&quot;You already hold this lease: %s. Asking again does not renew it, and you were handed the same id. It is held as %s: if another agent shares that connection, agent_name and working_directory, it shares this lease, so pass a distinct agent_name to get your own.&quot;</span>
<a id="L580"></a><span class="ln"> 580</span>          (describeOwn now lease)
<a id="L581"></a><span class="ln"> 581</span>          (<span class="hljs-title">Holder</span>.describe lease.<span class="hljs-title">Holder</span>)
<a id="L582"></a><span class="ln"> 582</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">Queued</span> waiting <span class="hljs-symbol">-&gt;</span>
<a id="L583"></a><span class="ln"> 583</span>        <span class="hljs-keyword">let</span> holding <span class="hljs-symbol">=</span>
<a id="L584"></a><span class="ln"> 584</span>          <span class="hljs-keyword">match</span> waiting.<span class="hljs-title">Holding</span>, waiting.<span class="hljs-title">Why</span> <span class="hljs-keyword">with</span>
<a id="L585"></a><span class="ln"> 585</span>          <span class="hljs-symbol">|</span> [], _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;No lease is out: the wait is the memory pressure alone.&quot;</span>
<a id="L586"></a><span class="ln"> 586</span>          <span class="hljs-symbol">|</span> held, <span class="hljs-title">WaitReason</span>.<span class="hljs-title">AtCapacity</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;Held by: %s.&quot;</span> (held <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (describeLease now) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;; &quot;</span>)
<a id="L587"></a><span class="ln"> 587</span>          <span class="hljs-symbol">|</span> held, <span class="hljs-title">WaitReason</span>.<span class="hljs-title">NotYourTurn</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;Running now: %s.&quot;</span> (held <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (describeLease now) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;; &quot;</span>)
<a id="L588"></a><span class="ln"> 588</span>        <span class="hljs-keyword">let</span> ahead <span class="hljs-symbol">=</span>
<a id="L589"></a><span class="ln"> 589</span>          <span class="hljs-keyword">match</span> waiting.<span class="hljs-title">Ahead</span> <span class="hljs-keyword">with</span>
<a id="L590"></a><span class="ln"> 590</span>          <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L591"></a><span class="ln"> 591</span>          <span class="hljs-symbol">|</span> asks <span class="hljs-symbol">-&gt;</span>
<a id="L592"></a><span class="ln"> 592</span>            sprintf <span class="hljs-string">&quot; %d ask(s) are queued before yours: %s.&quot;</span> (<span class="hljs-title">List</span>.length asks) (asks <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> q <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Holder</span>.describe q.<span class="hljs-title">Holder</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span>)
<a id="L593"></a><span class="ln"> 593</span>        sprintf
<a id="L594"></a><span class="ln"> 594</span>          <span class="hljs-string">&quot;Queued: %d lease(s) active (cap %d at %s pressure: %s). You are #%d in line for %s.%s %s Ask again in about %.0fs; asking again keeps your place. You cannot release another agent&#39;s lease: wait for it to finish or expire. If one of these is yours, release it with release_work_lease and its lease id.&quot;</span>
<a id="L595"></a><span class="ln"> 595</span>          (<span class="hljs-title">List</span>.length waiting.<span class="hljs-title">Holding</span>)
<a id="L596"></a><span class="ln"> 596</span>          waiting.<span class="hljs-title">Cap</span>
<a id="L597"></a><span class="ln"> 597</span>          (<span class="hljs-title">MemoryPressure</span>.describe waiting.<span class="hljs-title">Pressure</span>)
<a id="L598"></a><span class="ln"> 598</span>          (<span class="hljs-title">MemoryPressure</span>.explain waiting.<span class="hljs-title">Pressure</span>)
<a id="L599"></a><span class="ln"> 599</span>          waiting.<span class="hljs-title">Position</span>
<a id="L600"></a><span class="ln"> 600</span>          (<span class="hljs-title">Kind</span>.describe waiting.<span class="hljs-title">Kind</span>)
<a id="L601"></a><span class="ln"> 601</span>          ahead
<a id="L602"></a><span class="ln"> 602</span>          holding
<a id="L603"></a><span class="ln"> 603</span>          (<span class="hljs-title">Math</span>.<span class="hljs-title">Ceiling</span> waiting.<span class="hljs-title">RetryAfter</span>.<span class="hljs-title">TotalSeconds</span>)
<a id="L604"></a><span class="ln"> 604</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">Refused</span>(<span class="hljs-title">Refusal</span>.<span class="hljs-title">HoldsOtherKind</span>(held, asked)) <span class="hljs-symbol">-&gt;</span>
<a id="L605"></a><span class="ln"> 605</span>        sprintf
<a id="L606"></a><span class="ln"> 606</span>          <span class="hljs-string">&quot;Refused: you are %s, and that holder already holds a %s, so you cannot also take a %s lease. One lease per holder at a time: release it with release_work_lease (lease_id=%s) first. If you never took it, another agent sharing your connection, agent_name and working_directory did: pass a distinct agent_name (and your working_directory) so each of you is its own holder.&quot;</span>
<a id="L607"></a><span class="ln"> 607</span>          (<span class="hljs-title">Holder</span>.describe held.<span class="hljs-title">Holder</span>)
<a id="L608"></a><span class="ln"> 608</span>          (describeOwn now held)
<a id="L609"></a><span class="ln"> 609</span>          (<span class="hljs-title">Kind</span>.describe asked)
<a id="L610"></a><span class="ln"> 610</span>          (<span class="hljs-title">LeaseId</span>.value held.<span class="hljs-title">Id</span>)
<a id="L611"></a><span class="ln"> 611</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">Refused</span>(<span class="hljs-title">Refusal</span>.<span class="hljs-title">OtherKindQueued</span>(queued, asked)) <span class="hljs-symbol">-&gt;</span>
<a id="L612"></a><span class="ln"> 612</span>        sprintf
<a id="L613"></a><span class="ln"> 613</span>          <span class="hljs-string">&quot;Refused: you already have a queued ask for %s, so you cannot also ask for %s. One outstanding ask per holder at a time: keep asking for the queued one, or stop asking and it lapses after %.0f minutes.&quot;</span>
<a id="L614"></a><span class="ln"> 614</span>          (<span class="hljs-title">Kind</span>.describe queued)
<a id="L615"></a><span class="ln"> 615</span>          (<span class="hljs-title">Kind</span>.describe asked)
<a id="L616"></a><span class="ln"> 616</span>          <span class="hljs-title">Timeouts</span>.leaseAskStaleAfter.<span class="hljs-title">TotalMinutes</span>
<a id="L617"></a><span class="ln"> 617</span>  
<a id="L618"></a><span class="ln"> 618</span>    <span class="hljs-comment">/// For observability — `get_daemon_status`&#39;s view of the pool: how many</span>
<a id="L619"></a><span class="ln"> 619</span>    <span class="hljs-comment">/// leases are out and how deep the queue is, after reclaiming anything</span>
<a id="L620"></a><span class="ln"> 620</span>    <span class="hljs-comment">/// expired. One row per holder, so two sub-agents on one connection are two</span>
<a id="L621"></a><span class="ln"> 621</span>    <span class="hljs-comment">/// rows, each with its agent, directory, kind and how long it has left.</span>
<a id="L622"></a><span class="ln"> 622</span>    <span class="hljs-keyword">let</span> snapshot (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>) (state<span class="hljs-symbol">:</span> <span class="hljs-title">PoolState</span>) <span class="hljs-symbol">=</span>
<a id="L623"></a><span class="ln"> 623</span>      <span class="hljs-keyword">let</span> live <span class="hljs-symbol">=</span> reapExpired now state
<a id="L624"></a><span class="ln"> 624</span>      {<span class="hljs-symbol">|</span>
<a id="L625"></a><span class="ln"> 625</span>        <span class="hljs-title">ActiveCount</span> <span class="hljs-symbol">=</span> <span class="hljs-title">List</span>.length live.<span class="hljs-title">Active</span>
<a id="L626"></a><span class="ln"> 626</span>        <span class="hljs-title">QueueDepth</span> <span class="hljs-symbol">=</span> <span class="hljs-title">List</span>.length live.<span class="hljs-title">Queue</span>
<a id="L627"></a><span class="ln"> 627</span>        <span class="hljs-title">Active</span> <span class="hljs-symbol">=</span>
<a id="L628"></a><span class="ln"> 628</span>          live.<span class="hljs-title">Active</span>
<a id="L629"></a><span class="ln"> 629</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortBy (<span class="hljs-keyword">fun</span> lease <span class="hljs-symbol">-&gt;</span> lease.<span class="hljs-title">GrantedAt</span>, lease.<span class="hljs-title">Holder</span>.<span class="hljs-title">Connection</span>, <span class="hljs-title">Kind</span>.toToken lease.<span class="hljs-title">Kind</span>)
<a id="L630"></a><span class="ln"> 630</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> lease <span class="hljs-symbol">-&gt;</span>
<a id="L631"></a><span class="ln"> 631</span>            {<span class="hljs-symbol">|</span>
<a id="L632"></a><span class="ln"> 632</span>              <span class="hljs-title">Connection</span> <span class="hljs-symbol">=</span> lease.<span class="hljs-title">Holder</span>.<span class="hljs-title">Connection</span>
<a id="L633"></a><span class="ln"> 633</span>              <span class="hljs-title">AgentName</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Holder</span>.agentLabel lease.<span class="hljs-title">Holder</span>
<a id="L634"></a><span class="ln"> 634</span>              <span class="hljs-title">WorkingDirectory</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Holder</span>.directoryLabel lease.<span class="hljs-title">Holder</span>
<a id="L635"></a><span class="ln"> 635</span>              <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Kind</span>.toToken lease.<span class="hljs-title">Kind</span>
<a id="L636"></a><span class="ln"> 636</span>              <span class="hljs-title">GrantedAt</span> <span class="hljs-symbol">=</span> lease.<span class="hljs-title">GrantedAt</span>
<a id="L637"></a><span class="ln"> 637</span>              <span class="hljs-title">ExpiresAt</span> <span class="hljs-symbol">=</span> lease.<span class="hljs-title">ExpiresAt</span>
<a id="L638"></a><span class="ln"> 638</span>              <span class="hljs-title">ExpiresInSeconds</span> <span class="hljs-symbol">=</span> int (<span class="hljs-title">Math</span>.<span class="hljs-title">Ceiling</span> (lease.<span class="hljs-title">ExpiresAt</span> <span class="hljs-symbol">-</span> now).<span class="hljs-title">TotalSeconds</span>)
<a id="L639"></a><span class="ln"> 639</span>            <span class="hljs-symbol">|</span>})
<a id="L640"></a><span class="ln"> 640</span>        <span class="hljs-title">Queue</span> <span class="hljs-symbol">=</span>
<a id="L641"></a><span class="ln"> 641</span>          live.<span class="hljs-title">Queue</span>
<a id="L642"></a><span class="ln"> 642</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortBy (<span class="hljs-keyword">fun</span> request <span class="hljs-symbol">-&gt;</span> request.<span class="hljs-title">Seq</span>)
<a id="L643"></a><span class="ln"> 643</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.mapi (<span class="hljs-keyword">fun</span> index request <span class="hljs-symbol">-&gt;</span>
<a id="L644"></a><span class="ln"> 644</span>            {<span class="hljs-symbol">|</span>
<a id="L645"></a><span class="ln"> 645</span>              <span class="hljs-title">Position</span> <span class="hljs-symbol">=</span> index <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L646"></a><span class="ln"> 646</span>              <span class="hljs-title">Connection</span> <span class="hljs-symbol">=</span> request.<span class="hljs-title">Holder</span>.<span class="hljs-title">Connection</span>
<a id="L647"></a><span class="ln"> 647</span>              <span class="hljs-title">AgentName</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Holder</span>.agentLabel request.<span class="hljs-title">Holder</span>
<a id="L648"></a><span class="ln"> 648</span>              <span class="hljs-title">WorkingDirectory</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Holder</span>.directoryLabel request.<span class="hljs-title">Holder</span>
<a id="L649"></a><span class="ln"> 649</span>              <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Kind</span>.toToken request.<span class="hljs-title">Kind</span>
<a id="L650"></a><span class="ln"> 650</span>              <span class="hljs-title">RequestedAt</span> <span class="hljs-symbol">=</span> request.<span class="hljs-title">FirstAskedAt</span>
<a id="L651"></a><span class="ln"> 651</span>              <span class="hljs-title">LastAskedAt</span> <span class="hljs-symbol">=</span> request.<span class="hljs-title">LastAskedAt</span>
<a id="L652"></a><span class="ln"> 652</span>            <span class="hljs-symbol">|</span>})
<a id="L653"></a><span class="ln"> 653</span>      <span class="hljs-symbol">|</span>}
<a id="L654"></a><span class="ln"> 654</span>  
</pre></body></html>