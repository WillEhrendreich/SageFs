<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/DashboardConnection.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/DashboardConnection.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// What the dashboard page believes about the daemon, and what it says about it.</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">///</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// The rule this slice exists to keep: a LATE HEARTBEAT IS A SUSPICION, NEVER A VERDICT. The server patches a</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// heartbeat signal on a fixed cadence and the page timestamps its arrival with its OWN clock. When that</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// timestamp gets old the live stream is late, and a late stream has many causes: the daemon is gone, the</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// daemon is busy, the stream dropped and Datastar is retrying, or the PAGE was the thing that stopped (a</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// background tab whose timers are throttled, a laptop that slept). Only the first one is &quot;the daemon is not</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// running&quot;, and the page can tell it apart cheaply: the dashboard is served by the daemon, so a direct request</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// to it is an independent proof of life.</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">///</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// So the page tells four stories, never one:</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">///   - heartbeat fresh                          -&gt; connected, no banner</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">///   - heartbeat late, daemon ANSWERS           -&gt; connected, soft banner &quot;live updates paused, reconnecting&quot;</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">///   - heartbeat late, connection REFUSED       -&gt; down at once, the OS said nothing is listening</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">///   - heartbeat late, request TIMES OUT        -&gt; still connected until it has timed out</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">///                                                 `probeFailuresBeforeDown` times in a row (a busy daemon is</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">///                                                 slow, not gone)</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// and a check whose own timer was paused for much longer than its period (a suspended or throttled page)</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// gives the stream a fresh window to deliver, because the pause was the page&#39;s, not the daemon&#39;s.</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">///</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// Both sides of every time comparison are the BROWSER&#39;s own `Date.now()`. The server&#39;s heartbeat value is a</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// change token and is never compared with the client clock (comparing the two failed open under client clock</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// skew). The arrival stamp is written only when the token changes: an unconditional stamp was refreshed by</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">/// reconnect attempts against a dead daemon, so the page never went stale and the banner never appeared.</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">///</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// Why a server heartbeat and a client check, not a patched `window.fetch` or a `MutationObserver` on `#main`: a</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">/// daemon that dies MID-stream errors at the body level, which a check on the response headers never sees, and</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// `#main` legitimately stops mutating on a perfectly healthy connection (the no-change render guard), so</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">/// neither could tell a quiet page from a dead daemon. The heartbeat is patched on a fixed cadence whether or not</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">/// the rendered snapshot changed, and the page watches it through Datastar&#39;s own signal, effect and interval API.</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">///</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">/// Datastar splits an expression on top-level `;` and newlines, so each expression below is a list of</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-comment">/// top-level statements whose bodies use commas, ternaries and arrow functions, never blocks.</span>
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardConnection</span>
<a id="L35"></a><span class="ln">  35</span>  
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Falco</span>.<span class="hljs-title">Markup</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Falco</span>.<span class="hljs-title">Datastar</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardTypes</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardSinks</span>
<a id="L42"></a><span class="ln">  42</span>  
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">/// Server-patched, absolute-clock heartbeat: a CHANGE TOKEN, never compared with the browser&#39;s clock.</span>
<a id="L44"></a><span class="ln">  44</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">HeartbeatSignal</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;dsHeartbeatAt&quot;</span>
<a id="L46"></a><span class="ln">  46</span>  
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-comment">/// The browser&#39;s own `Date.now()` at the moment it last saw `HeartbeatSignal` change.</span>
<a id="L48"></a><span class="ln">  48</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">LastSeenSignal</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;dsLastSeenAt&quot;</span>
<a id="L50"></a><span class="ln">  50</span>  
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-comment">/// The last `HeartbeatSignal` VALUE this page observed, so stamping `LastSeenSignal` is idempotent.</span>
<a id="L52"></a><span class="ln">  52</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">LastBeatSignal</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;dsLastBeatAt&quot;</span>
<a id="L54"></a><span class="ln">  54</span>  
<a id="L55"></a><span class="ln">  55</span>  <span class="hljs-comment">/// The browser&#39;s `Date.now()` at the previous staleness check: how a page that was paused notices it was.</span>
<a id="L56"></a><span class="ln">  56</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">LastTickSignal</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;dsLastTickAt&quot;</span>
<a id="L58"></a><span class="ln">  58</span>  
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-comment">/// True while the heartbeat is late. With `Signals.Connected` still true it is the soft banner.</span>
<a id="L60"></a><span class="ln">  60</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L61"></a><span class="ln">  61</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">LateSignal</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;dsLate&quot;</span>
<a id="L62"></a><span class="ln">  62</span>  
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-comment">/// True for the one check that found its own timer had been paused much longer than its period.</span>
<a id="L64"></a><span class="ln">  64</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">PausedSignal</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;dsPaused&quot;</span>
<a id="L66"></a><span class="ln">  66</span>  
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-comment">/// How many consecutive requests to the daemon timed out (not refused: a refusal is down at once).</span>
<a id="L68"></a><span class="ln">  68</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L69"></a><span class="ln">  69</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">ProbeFailsSignal</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;dsProbeFails&quot;</span>
<a id="L70"></a><span class="ln">  70</span>  
<a id="L71"></a><span class="ln">  71</span>  <span class="hljs-comment">/// The daemon build this page was served by. Seeded by the shell and never patched.</span>
<a id="L72"></a><span class="ln">  72</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L73"></a><span class="ln">  73</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">ShellVersionSignal</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;dsShellVersion&quot;</span>
<a id="L74"></a><span class="ln">  74</span>  
<a id="L75"></a><span class="ln">  75</span>  <span class="hljs-comment">/// The daemon build that sent the latest heartbeat. Patched with every heartbeat.</span>
<a id="L76"></a><span class="ln">  76</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L77"></a><span class="ln">  77</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">DaemonVersionSignal</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;dsDaemonVersion&quot;</span>
<a id="L78"></a><span class="ln">  78</span>  
<a id="L79"></a><span class="ln">  79</span>  <span class="hljs-comment">/// Where a tab remembers the build it already reloaded for.</span>
<a id="L80"></a><span class="ln">  80</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L81"></a><span class="ln">  81</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">ReloadedForKey</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;sagefs.reloadedFor&quot;</span>
<a id="L82"></a><span class="ln">  82</span>  
<a id="L83"></a><span class="ln">  83</span>  <span class="hljs-comment">/// How many times Datastar retries the stream before it stops. Datastar&#39;s default is 10, which at its 1 s doubling</span>
<a id="L84"></a><span class="ln">  84</span>  <span class="hljs-comment">/// delay and 30 s ceiling gave up after about 181 s: a laptop that slept, or a daemon upgrade that took four minutes,</span>
<a id="L85"></a><span class="ln">  85</span>  <span class="hljs-comment">/// left the tab frozen under a banner that said it was reconnecting. A dashboard has nothing better to do than keep</span>
<a id="L86"></a><span class="ln">  86</span>  <span class="hljs-comment">/// asking, so it never gives up.</span>
<a id="L87"></a><span class="ln">  87</span>  <span class="hljs-keyword">let</span> streamRetryMaxCount <span class="hljs-symbol">=</span> <span class="hljs-title">Int32</span>.<span class="hljs-title">MaxValue</span>
<a id="L88"></a><span class="ln">  88</span>  
<a id="L89"></a><span class="ln">  89</span>  <span class="hljs-comment">/// The page&#39;s live stream: a typed `@get` whose only departure from Datastar&#39;s defaults is that it retries without end.</span>
<a id="L90"></a><span class="ln">  90</span>  <span class="hljs-keyword">let</span> streamGet (route<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-title">Ds</span>.get (route, { <span class="hljs-title">RequestOptions</span>.<span class="hljs-title">Defaults</span> <span class="hljs-keyword">with</span> <span class="hljs-title">RetryMaxCount</span> <span class="hljs-symbol">=</span> streamRetryMaxCount })
<a id="L92"></a><span class="ln">  92</span>  
<a id="L93"></a><span class="ln">  93</span>  <span class="hljs-comment">/// Reloads the page once when the daemon that is sending heartbeats is not the build that served the shell. An open</span>
<a id="L94"></a><span class="ln">  94</span>  <span class="hljs-comment">/// tab otherwise keeps the old shell, scripts and signal set after every install while morphs from the new daemon arrive</span>
<a id="L95"></a><span class="ln">  95</span>  <span class="hljs-comment">/// into it. The tab remembers the build it reloaded for, so a shell and a daemon that never agree (a shell served from</span>
<a id="L96"></a><span class="ln">  96</span>  <span class="hljs-comment">/// a cache, say) cost one reload and not a loop.</span>
<a id="L97"></a><span class="ln">  97</span>  <span class="hljs-keyword">let</span> versionChangeEffectExpr () <span class="hljs-symbol">=</span>
<a id="L98"></a><span class="ln">  98</span>    sprintf
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-string">&quot;$%s !== $%s &amp;&amp; sessionStorage.getItem(&#39;%s&#39;) !== $%s &amp;&amp; (sessionStorage.setItem(&#39;%s&#39;, $%s), location.reload())&quot;</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-title">DaemonVersionSignal</span> <span class="hljs-title">ShellVersionSignal</span>
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-title">ReloadedForKey</span> <span class="hljs-title">DaemonVersionSignal</span>
<a id="L102"></a><span class="ln"> 102</span>      <span class="hljs-title">ReloadedForKey</span> <span class="hljs-title">DaemonVersionSignal</span>
<a id="L103"></a><span class="ln"> 103</span>  
<a id="L104"></a><span class="ln"> 104</span>  <span class="hljs-comment">/// The route the page asks &quot;are you there?&quot;. The dashboard is served by the daemon, so any HTTP answer is</span>
<a id="L105"></a><span class="ln"> 105</span>  <span class="hljs-comment">/// proof of life, whatever its status.</span>
<a id="L106"></a><span class="ln"> 106</span>  <span class="hljs-keyword">let</span> probeRoute <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;/api/daemon-info&quot;</span>
<a id="L107"></a><span class="ln"> 107</span>  
<a id="L108"></a><span class="ln"> 108</span>  <span class="hljs-comment">/// Timeouts in a row before a busy-looking daemon is called down. A refused connection needs no repeat.</span>
<a id="L109"></a><span class="ln"> 109</span>  <span class="hljs-keyword">let</span> probeFailuresBeforeDown <span class="hljs-symbol">=</span> <span class="hljs-number">2</span>
<a id="L110"></a><span class="ln"> 110</span>  
<a id="L111"></a><span class="ln"> 111</span>  <span class="hljs-comment">/// A check that fires this many periods after the last one was paused, not the daemon.</span>
<a id="L112"></a><span class="ln"> 112</span>  <span class="hljs-keyword">let</span> pausedAfterPeriods <span class="hljs-symbol">=</span> <span class="hljs-number">2</span>
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> ms (t<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">=</span> int64 t.<span class="hljs-title">TotalMilliseconds</span>
<a id="L115"></a><span class="ln"> 115</span>  
<a id="L116"></a><span class="ln"> 116</span>  <span class="hljs-comment">/// Stamps `LastSeenSignal` with the BROWSER&#39;s own `Date.now()`, but only when `HeartbeatSignal` holds a value</span>
<a id="L117"></a><span class="ln"> 117</span>  <span class="hljs-comment">/// this page has not seen before.</span>
<a id="L118"></a><span class="ln"> 118</span>  <span class="hljs-keyword">let</span> heartbeatArrivalEffectExpr () <span class="hljs-symbol">=</span>
<a id="L119"></a><span class="ln"> 119</span>    sprintf
<a id="L120"></a><span class="ln"> 120</span>      <span class="hljs-string">&quot;$%s !== $%s &amp;&amp; ($%s = $%s, $%s = Date.now())&quot;</span>
<a id="L121"></a><span class="ln"> 121</span>      <span class="hljs-title">LastBeatSignal</span> <span class="hljs-title">HeartbeatSignal</span>
<a id="L122"></a><span class="ln"> 122</span>      <span class="hljs-title">LastBeatSignal</span> <span class="hljs-title">HeartbeatSignal</span>
<a id="L123"></a><span class="ln"> 123</span>      <span class="hljs-title">LastSeenSignal</span>
<a id="L124"></a><span class="ln"> 124</span>  
<a id="L125"></a><span class="ln"> 125</span>  <span class="hljs-comment">/// The check run on every heartbeat period. Reads like the stories in the module doc, one statement each.</span>
<a id="L126"></a><span class="ln"> 126</span>  <span class="hljs-keyword">let</span> connectionCheckExpr () <span class="hljs-symbol">=</span>
<a id="L127"></a><span class="ln"> 127</span>    <span class="hljs-keyword">let</span> period <span class="hljs-symbol">=</span> ms <span class="hljs-title">Timeouts</span>.dashboardHeartbeat
<a id="L128"></a><span class="ln"> 128</span>    <span class="hljs-keyword">let</span> staleAfter <span class="hljs-symbol">=</span> ms <span class="hljs-title">Timeouts</span>.dashboardStaleAfter
<a id="L129"></a><span class="ln"> 129</span>    <span class="hljs-keyword">let</span> probeBudget <span class="hljs-symbol">=</span> ms <span class="hljs-title">Timeouts</span>.dashboardProbe
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-keyword">let</span> connected <span class="hljs-symbol">=</span> <span class="hljs-title">Signals</span>.<span class="hljs-title">Connected</span>
<a id="L131"></a><span class="ln"> 131</span>    [ <span class="hljs-comment">// Was this timer itself paused? Then the pause was the page&#39;s: give the stream a fresh window.</span>
<a id="L132"></a><span class="ln"> 132</span>      sprintf <span class="hljs-string">&quot;$%s = Date.now() - $%s &gt; %d&quot;</span> <span class="hljs-title">PausedSignal</span> <span class="hljs-title">LastTickSignal</span> (period <span class="hljs-symbol">*</span> int64 pausedAfterPeriods)
<a id="L133"></a><span class="ln"> 133</span>      sprintf <span class="hljs-string">&quot;$%s = Date.now()&quot;</span> <span class="hljs-title">LastTickSignal</span>
<a id="L134"></a><span class="ln"> 134</span>      sprintf <span class="hljs-string">&quot;$%s &amp;&amp; ($%s = Date.now())&quot;</span> <span class="hljs-title">PausedSignal</span> <span class="hljs-title">LastSeenSignal</span>
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-comment">// Is the live stream late?</span>
<a id="L136"></a><span class="ln"> 136</span>      sprintf <span class="hljs-string">&quot;$%s = Date.now() - $%s &gt;= %d&quot;</span> <span class="hljs-title">LateSignal</span> <span class="hljs-title">LastSeenSignal</span> staleAfter
<a id="L137"></a><span class="ln"> 137</span>      <span class="hljs-comment">// Fresh: connected, nothing suspicious.</span>
<a id="L138"></a><span class="ln"> 138</span>      sprintf <span class="hljs-string">&quot;!$%s &amp;&amp; ($%s = true, $%s = 0)&quot;</span> <span class="hljs-title">LateSignal</span> connected <span class="hljs-title">ProbeFailsSignal</span>
<a id="L139"></a><span class="ln"> 139</span>      <span class="hljs-comment">// Late: ask the daemon directly. Any answer proves it is running. A refusal means nothing is listening.</span>
<a id="L140"></a><span class="ln"> 140</span>      <span class="hljs-comment">// A timeout is ambiguous, so it takes several in a row.</span>
<a id="L141"></a><span class="ln"> 141</span>      sprintf
<a id="L142"></a><span class="ln"> 142</span>        <span class="hljs-string">&quot;$%s &amp;&amp; fetch(&#39;%s&#39;, { cache: &#39;no-store&#39;, signal: AbortSignal.timeout(%d) }).then(() =&gt; ($%s = 0, $%s = true)).catch(e =&gt; e.name === &#39;TimeoutError&#39; ? ($%s = $%s + 1, $%s = $%s &lt; %d) : ($%s = false))&quot;</span>
<a id="L143"></a><span class="ln"> 143</span>        <span class="hljs-title">LateSignal</span> probeRoute probeBudget
<a id="L144"></a><span class="ln"> 144</span>        <span class="hljs-title">ProbeFailsSignal</span> connected
<a id="L145"></a><span class="ln"> 145</span>        <span class="hljs-title">ProbeFailsSignal</span> <span class="hljs-title">ProbeFailsSignal</span> connected <span class="hljs-title">ProbeFailsSignal</span> probeFailuresBeforeDown
<a id="L146"></a><span class="ln"> 146</span>        connected
<a id="L147"></a><span class="ln"> 147</span>      <span class="hljs-comment">// Mirror the belief onto the body for tests and scripts that read it.</span>
<a id="L148"></a><span class="ln"> 148</span>      sprintf <span class="hljs-string">&quot;document.body.setAttribute(&#39;data-connected&#39;, $%s ? &#39;true&#39; : &#39;false&#39;)&quot;</span> connected ]
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;; &quot;</span>
<a id="L150"></a><span class="ln"> 150</span>  
<a id="L151"></a><span class="ln"> 151</span>  <span class="hljs-comment">/// What the monitor element carries: the signals, the arrival effect and the periodic check.</span>
<a id="L152"></a><span class="ln"> 152</span>  <span class="hljs-comment">///</span>
<a id="L153"></a><span class="ln"> 153</span>  <span class="hljs-comment">/// Only the heartbeat token is seeded from the server&#39;s clock (a change token, never compared with the</span>
<a id="L154"></a><span class="ln"> 154</span>  <span class="hljs-comment">/// browser&#39;s). The two browser-clock stamps are seeded 0 on purpose: the arrival effect stamps `LastSeenSignal`</span>
<a id="L155"></a><span class="ln"> 155</span>  <span class="hljs-comment">/// when the page loads, and a first check that finds `LastTickSignal` at 0 reads as &quot;my timer was paused&quot; and</span>
<a id="L156"></a><span class="ln"> 156</span>  <span class="hljs-comment">/// gives the stream a fresh window, so the very first check never reads as late. A seed from the clock here</span>
<a id="L157"></a><span class="ln"> 157</span>  <span class="hljs-comment">/// would also make the shell&#39;s snapshot differ on every render.</span>
<a id="L158"></a><span class="ln"> 158</span>  <span class="hljs-comment">///</span>
<a id="L159"></a><span class="ln"> 159</span>  <span class="hljs-comment">/// `version` is the daemon build that is serving this shell. It seeds both version signals: the shell&#39;s own, which</span>
<a id="L160"></a><span class="ln"> 160</span>  <span class="hljs-comment">/// nothing patches, and the daemon&#39;s, which every heartbeat patches, so the two differ only once the daemon is another</span>
<a id="L161"></a><span class="ln"> 161</span>  <span class="hljs-comment">/// build.</span>
<a id="L162"></a><span class="ln"> 162</span>  <span class="hljs-keyword">let</span> monitorAttributes (version<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlAttribute</span> list <span class="hljs-symbol">=</span>
<a id="L163"></a><span class="ln"> 163</span>    [ <span class="hljs-title">Sink</span>.signalNumber <span class="hljs-title">HeartbeatSignal</span> (<span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span>.<span class="hljs-title">ToUnixTimeMilliseconds</span>())
<a id="L164"></a><span class="ln"> 164</span>      <span class="hljs-title">Sink</span>.signal <span class="hljs-title">ShellVersionSignal</span> (<span class="hljs-title">UserText</span>.ofString version)
<a id="L165"></a><span class="ln"> 165</span>      <span class="hljs-title">Sink</span>.signal <span class="hljs-title">DaemonVersionSignal</span> (<span class="hljs-title">UserText</span>.ofString version)
<a id="L166"></a><span class="ln"> 166</span>      <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">LastSeenSignal</span>, <span class="hljs-number">0L</span>)
<a id="L167"></a><span class="ln"> 167</span>      <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">LastBeatSignal</span>, <span class="hljs-number">0L</span>)
<a id="L168"></a><span class="ln"> 168</span>      <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">LastTickSignal</span>, <span class="hljs-number">0L</span>)
<a id="L169"></a><span class="ln"> 169</span>      <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">LateSignal</span>, <span class="hljs-literal">false</span>)
<a id="L170"></a><span class="ln"> 170</span>      <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">ProbeFailsSignal</span>, <span class="hljs-number">0</span>)
<a id="L171"></a><span class="ln"> 171</span>      <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">PausedSignal</span>, <span class="hljs-literal">false</span>)
<a id="L172"></a><span class="ln"> 172</span>      <span class="hljs-comment">// One effect attribute (an element carries one); Datastar runs its top-level statements in order.</span>
<a id="L173"></a><span class="ln"> 173</span>      <span class="hljs-title">Ds</span>.effect (sprintf <span class="hljs-string">&quot;%s; %s&quot;</span> (heartbeatArrivalEffectExpr ()) (versionChangeEffectExpr ()))
<a id="L174"></a><span class="ln"> 174</span>      <span class="hljs-title">Ds</span>.onInterval (connectionCheckExpr (), int (ms <span class="hljs-title">Timeouts</span>.dashboardHeartbeat)) ]
<a id="L175"></a><span class="ln"> 175</span>  
<a id="L176"></a><span class="ln"> 176</span>  <span class="hljs-comment">/// The daemon cannot be reached: nothing is listening, or it has stopped answering for several tries in a row.</span>
<a id="L177"></a><span class="ln"> 177</span>  <span class="hljs-keyword">let</span> hardBanner () <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L178"></a><span class="ln"> 178</span>    <span class="hljs-title">Elem</span>.div
<a id="L179"></a><span class="ln"> 179</span>      [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">ServerStatus</span>
<a id="L180"></a><span class="ln"> 180</span>        <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;conn-banner conn-disconnected&quot;</span>
<a id="L181"></a><span class="ln"> 181</span>        <span class="hljs-comment">// Assertive: the daemon went away, and a screen reader is otherwise never told.</span>
<a id="L182"></a><span class="ln"> 182</span>        <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;role&quot;</span> <span class="hljs-string">&quot;alert&quot;</span>
<a id="L183"></a><span class="ln"> 183</span>        <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display:none&quot;</span>
<a id="L184"></a><span class="ln"> 184</span>        <span class="hljs-title">Sink</span>.show (sprintf <span class="hljs-string">&quot;!$%s&quot;</span> <span class="hljs-title">Signals</span>.<span class="hljs-title">Connected</span>) ]
<a id="L185"></a><span class="ln"> 185</span>      [ <span class="hljs-title">Text</span>.enc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Fail</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;Daemon not running — start SageFs to continue&quot;</span>) ]
<a id="L186"></a><span class="ln"> 186</span>  
<a id="L187"></a><span class="ln"> 187</span>  <span class="hljs-comment">/// The daemon answers, and the live stream is catching up. Says what is known, and claims nothing more.</span>
<a id="L188"></a><span class="ln"> 188</span>  <span class="hljs-keyword">let</span> softBanner () <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L189"></a><span class="ln"> 189</span>    <span class="hljs-title">Elem</span>.div
<a id="L190"></a><span class="ln"> 190</span>      [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">ServerStale</span>
<a id="L191"></a><span class="ln"> 191</span>        <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;conn-banner conn-reconnecting&quot;</span>
<a id="L192"></a><span class="ln"> 192</span>        <span class="hljs-comment">// Polite: updates are paused but the daemon answers, which is worth saying and not worth interrupting for.</span>
<a id="L193"></a><span class="ln"> 193</span>        <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;role&quot;</span> <span class="hljs-string">&quot;status&quot;</span>
<a id="L194"></a><span class="ln"> 194</span>        <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display:none&quot;</span>
<a id="L195"></a><span class="ln"> 195</span>        <span class="hljs-title">Sink</span>.show (sprintf <span class="hljs-string">&quot;$%s &amp;&amp; $%s&quot;</span> <span class="hljs-title">LateSignal</span> <span class="hljs-title">Signals</span>.<span class="hljs-title">Connected</span>) ]
<a id="L196"></a><span class="ln"> 196</span>      [ <span class="hljs-title">Text</span>.enc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;Live updates paused — the daemon answers, this page is reconnecting&quot;</span>) ]
<a id="L197"></a><span class="ln"> 197</span>  
</pre></body></html>