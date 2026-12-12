<!doctype html><html lang="en" data-theme="day"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/McpStdioBridge.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'night' ? 'night' : 'day'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/McpStdioBridge.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">McpStdioBridge</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>.<span class="hljs-title">Http</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">McpBridge</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>
<a id="L13"></a><span class="ln">  13</span>  
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// `sagefs mcp` — bridges a client&#39;s stdio to the daemon&#39;s streamable-HTTP</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// MCP endpoint, so the client never has to win the race of starting after</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// the daemon does. Every DECISION here is `SageFs.McpBridge.decide`</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// (SageFs.Core/McpBridge.fs); everything in this file is the IO edge that</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// decision drives: probing, spawning the daemon, POSTing/GETting the wire</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// protocol, and reading/writing stdio.</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">///</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// stdout is the protocol. Nothing in this file calls `printfn`/</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// `Console.Out` — those go through `Program.fs`&#39;s `NewlineNormalizingWriter`</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// (CRLF on Windows), which would corrupt LF-delimited JSON-RPC framing.</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">/// `StdoutWriter` below opens the RAW stdout stream instead, once, and is</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// the only thing in the process allowed to write to it. Diagnostics always</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// go to stderr via `eprintfn`/`SageFs.Utils.Log`.</span>
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// Writes exactly what stdio MCP framing requires: one JSON-RPC message per</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">/// line, LF-terminated, nothing else. Takes its own lock because stdout is</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">/// written from several concurrent sources — a forwarded response, a pushed</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">/// server notification, a rejection — that must never interleave mid-line.</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">StdoutWriter</span>(stream<span class="hljs-symbol">:</span> <span class="hljs-title">Stream</span>) <span class="hljs-symbol">=</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-keyword">let</span> writer <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">StreamWriter</span>(stream, <span class="hljs-title">UTF8Encoding</span>(<span class="hljs-literal">false</span>), <span class="hljs-title">NewLine</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;\n&quot;</span>, <span class="hljs-title">AutoFlush</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>)
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-keyword">let</span> gate <span class="hljs-symbol">=</span> obj ()
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">WriteLine</span>(line<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L36"></a><span class="ln">  36</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L37"></a><span class="ln">  37</span>        writer.<span class="hljs-title">Write</span>(line)
<a id="L38"></a><span class="ln">  38</span>        writer.<span class="hljs-title">Write</span>(&#39;\n&#39;)
<a id="L39"></a><span class="ln">  39</span>        writer.<span class="hljs-title">Flush</span>())
<a id="L40"></a><span class="ln">  40</span>  
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-comment">/// The raw stdout handle — bypasses `Console.Out` and any wrapper installed</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-comment">/// on it.</span>
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-keyword">let</span> openStdout () <span class="hljs-symbol">:</span> <span class="hljs-title">StdoutWriter</span> <span class="hljs-symbol">=</span> <span class="hljs-title">StdoutWriter</span>(<span class="hljs-title">Console</span>.<span class="hljs-title">OpenStandardOutput</span>())
<a id="L44"></a><span class="ln">  44</span>  
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-comment">/// The two ways forwarding one message to the daemon can fail — kept apart</span>
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-comment">/// on purpose (issue #138): a `Rejected` message means the daemon is alive</span>
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-comment">/// and reachable and said &quot;no&quot; to THIS request; an `Unreachable` message</span>
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-comment">/// means no usable response came back at all. Conflating them used to turn</span>
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-comment">/// an ordinary protocol error (e.g. a missing session header) into &quot;the</span>
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-comment">/// daemon is gone,&quot; which killed the bridge over a single bad request.</span>
<a id="L51"></a><span class="ln">  51</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ForwardError</span> <span class="hljs-symbol">=</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-comment">/// The daemon answered with a client/protocol-level error (HTTP 4xx) for</span>
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-comment">/// this one request. Stays connected; only this request gets an error.</span>
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Rejected</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L56"></a><span class="ln">  56</span>    <span class="hljs-comment">/// The daemon answered &quot;I have never heard of that `Mcp-Session-Id`&quot; —</span>
<a id="L57"></a><span class="ln">  57</span>    <span class="hljs-comment">/// HTTP 404 carrying JSON-RPC error `-32001 &quot;Session not found&quot;`, which is</span>
<a id="L58"></a><span class="ln">  58</span>    <span class="hljs-comment">/// what the streamable-HTTP transport answers after a daemon restart has</span>
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-comment">/// destroyed the in-memory session (`install-local --force` restarts the</span>
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-comment">/// daemon on purpose; measured 200 before, 404 after). The held session id</span>
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-comment">/// is STALE, not the request: nothing about this request is wrong, so it is</span>
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-comment">/// the ONE rejection that is recoverable by re-running the handshake and</span>
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-comment">/// re-sending. Distinct from `Rejected`, which is the daemon&#39;s real answer</span>
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-comment">/// about THIS request and must reach the client untouched.</span>
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInvalid</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-comment">/// No usable response — connection refused, the stream tore down mid-read.</span>
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-comment">/// This is &quot;the daemon is gone.&quot;</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Unreachable</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-comment">/// The client&#39;s own deadline (`Timeouts.workerHttpRequest`) passed while the daemon had not answered yet. A</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-comment">/// slow answer is not an outage: nothing says the daemon is gone or that the session id is stale, so the</span>
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-comment">/// request alone is answered with an error and the bridge stays where it is.</span>
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TimedOut</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L73"></a><span class="ln">  73</span>  
<a id="L74"></a><span class="ln">  74</span>  <span class="hljs-comment">/// The exact daemon answer that means &quot;the session id you are holding is one</span>
<a id="L75"></a><span class="ln">  75</span>  <span class="hljs-comment">/// I have never minted&quot;, and therefore the only rejection this bridge heals.</span>
<a id="L76"></a><span class="ln">  76</span>  <span class="hljs-comment">///</span>
<a id="L77"></a><span class="ln">  77</span>  <span class="hljs-comment">/// Both halves must hold, and neither alone would do. The status is 404 with</span>
<a id="L78"></a><span class="ln">  78</span>  <span class="hljs-comment">/// no `Mcp-Session-Id` on the response (nothing was minted), and the body is</span>
<a id="L79"></a><span class="ln">  79</span>  <span class="hljs-comment">/// the JSON-RPC error `-32001 &quot;Session not found&quot;` that</span>
<a id="L80"></a><span class="ln">  80</span>  <span class="hljs-comment">/// `StreamableHttpHandler.GetSessionAsync` writes on exactly that path</span>
<a id="L81"></a><span class="ln">  81</span>  <span class="hljs-comment">/// (mcp-sdk/src/ModelContextProtocol.AspNetCore/StreamableHttpHandler.cs).</span>
<a id="L82"></a><span class="ln">  82</span>  <span class="hljs-comment">/// Matching on the status alone would misread any other 404, and matching on</span>
<a id="L83"></a><span class="ln">  83</span>  <span class="hljs-comment">/// the phrase alone would misread a tool error that merely mentions it — so</span>
<a id="L84"></a><span class="ln">  84</span>  <span class="hljs-comment">/// this is deliberately narrow, and everything else stays a `Rejected` that</span>
<a id="L85"></a><span class="ln">  85</span>  <span class="hljs-comment">/// reaches the client.</span>
<a id="L86"></a><span class="ln">  86</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">internal</span> isSessionInvalid (statusCode<span class="hljs-symbol">:</span> int) (body<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L87"></a><span class="ln">  87</span>    statusCode <span class="hljs-symbol">=</span> <span class="hljs-number">404</span> <span class="hljs-symbol">&amp;&amp;</span> body.<span class="hljs-title">Contains</span>(<span class="hljs-string">&quot;-32001&quot;</span>) <span class="hljs-symbol">&amp;&amp;</span> body.<span class="hljs-title">Contains</span>(<span class="hljs-string">&quot;Session not found&quot;</span>)
<a id="L88"></a><span class="ln">  88</span>  
<a id="L89"></a><span class="ln">  89</span>  <span class="hljs-comment">/// The daemon&#39;s answer when a request arrived with no session id at all: HTTP 400 naming the header it</span>
<a id="L90"></a><span class="ln">  90</span>  <span class="hljs-comment">/// requires. That is the CLIENT&#39;s ordering — it asked before it declared itself — so the next step is its own</span>
<a id="L91"></a><span class="ln">  91</span>  <span class="hljs-comment">/// `initialize`; pointing at the daemon would send the reader to inspect something that is working.</span>
<a id="L92"></a><span class="ln">  92</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">internal</span> isMissingSessionHeader (statusCode<span class="hljs-symbol">:</span> int) (body<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L93"></a><span class="ln">  93</span>    statusCode <span class="hljs-symbol">=</span> <span class="hljs-number">400</span> <span class="hljs-symbol">&amp;&amp;</span> body.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;Mcp-Session-Id header is required&quot;</span>
<a id="L94"></a><span class="ln">  94</span>  
<a id="L95"></a><span class="ln">  95</span>  <span class="hljs-comment">/// Which daemon process a session id belongs to. A restart is a new incarnation even when the port and version</span>
<a id="L96"></a><span class="ln">  96</span>  <span class="hljs-comment">/// stay the same, and an id minted by the old process is not valid on the new one.</span>
<a id="L97"></a><span class="ln">  97</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L98"></a><span class="ln">  98</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DaemonIncarnation</span> <span class="hljs-symbol">=</span>
<a id="L99"></a><span class="ln">  99</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Unobserved</span>
<a id="L100"></a><span class="ln"> 100</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Observed</span> <span class="hljs-keyword">of</span> pid<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> startedAtUtcTicks<span class="hljs-symbol">:</span> int64
<a id="L101"></a><span class="ln"> 101</span>  
<a id="L102"></a><span class="ln"> 102</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DaemonIncarnation</span> <span class="hljs-symbol">=</span>
<a id="L103"></a><span class="ln"> 103</span>    <span class="hljs-comment">/// An identity only when the daemon actually reported one. `Unobserved` stays equal to itself, so ids noted</span>
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-comment">/// under it remain reusable (the rule before incarnation scoping); a synthesized &quot;now&quot; would instead make</span>
<a id="L105"></a><span class="ln"> 105</span>    <span class="hljs-comment">/// every probe look like a new daemon and invalidate every id on every probe.</span>
<a id="L106"></a><span class="ln"> 106</span>    <span class="hljs-keyword">let</span> ofInfo (info<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonInfo</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">DaemonIncarnation</span> <span class="hljs-symbol">=</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-keyword">match</span> info.<span class="hljs-title">Pid</span>, info.<span class="hljs-title">StartedAt</span> <span class="hljs-keyword">with</span>
<a id="L108"></a><span class="ln"> 108</span>      <span class="hljs-symbol">|</span> pid, <span class="hljs-title">DaemonStart</span>.<span class="hljs-title">Reported</span> startedAt <span class="hljs-keyword">when</span> pid <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span>
<a id="L109"></a><span class="ln"> 109</span>        <span class="hljs-title">DaemonIncarnation</span>.<span class="hljs-title">Observed</span>(pid, startedAt.<span class="hljs-title">ToUniversalTime</span>().<span class="hljs-title">Ticks</span>)
<a id="L110"></a><span class="ln"> 110</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DaemonIncarnation</span>.<span class="hljs-title">Unobserved</span>
<a id="L111"></a><span class="ln"> 111</span>  
<a id="L112"></a><span class="ln"> 112</span>  <span class="hljs-comment">/// Lets one request at a time mint a replacement for a session id the daemon refused, and lets the others reuse</span>
<a id="L113"></a><span class="ln"> 113</span>  <span class="hljs-comment">/// what it minted.</span>
<a id="L114"></a><span class="ln"> 114</span>  <span class="hljs-comment">///</span>
<a id="L115"></a><span class="ln"> 115</span>  <span class="hljs-comment">/// A daemon that restarted refuses EVERY request under the id the bridge holds. Two requests in flight at that</span>
<a id="L116"></a><span class="ln"> 116</span>  <span class="hljs-comment">/// moment would each mint a session, and the bridge would end up with two: two captures, two push streams, and</span>
<a id="L117"></a><span class="ln"> 117</span>  <span class="hljs-comment">/// an idle session on the daemon nobody ends. The gate remembers the id the bridge most recently got (from any</span>
<a id="L118"></a><span class="ln"> 118</span>  <span class="hljs-comment">/// capture: the client&#39;s own handshake, a heal, a re-handshake). A request that was refused under an id older</span>
<a id="L119"></a><span class="ln"> 119</span>  <span class="hljs-comment">/// than that one takes it instead of minting.</span>
<a id="L120"></a><span class="ln"> 120</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">HealGate</span>() <span class="hljs-symbol">=</span>
<a id="L121"></a><span class="ln"> 121</span>    <span class="hljs-keyword">let</span> turn <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">SemaphoreSlim</span>(<span class="hljs-number">1</span>, <span class="hljs-number">1</span>)
<a id="L122"></a><span class="ln"> 122</span>    <span class="hljs-keyword">let</span> sync <span class="hljs-symbol">=</span> obj ()
<a id="L123"></a><span class="ln"> 123</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> incarnation <span class="hljs-symbol">=</span> <span class="hljs-title">DaemonIncarnation</span>.<span class="hljs-title">Unobserved</span>
<a id="L124"></a><span class="ln"> 124</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> newest<span class="hljs-symbol">:</span> (<span class="hljs-title">DaemonIncarnation</span> <span class="hljs-symbol">*</span> string) option <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L125"></a><span class="ln"> 125</span>  
<a id="L126"></a><span class="ln"> 126</span>    <span class="hljs-comment">/// The daemon incarnation a probe just observed. Session ids are only reusable within the incarnation that</span>
<a id="L127"></a><span class="ln"> 127</span>    <span class="hljs-comment">/// minted them; a later observation makes every earlier id stale by construction.</span>
<a id="L128"></a><span class="ln"> 128</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Observe</span>(observed<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonIncarnation</span>) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L129"></a><span class="ln"> 129</span>      lock sync (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> incarnation <span class="hljs-symbol">&lt;-</span> observed)
<a id="L130"></a><span class="ln"> 130</span>  
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">CurrentIncarnation</span> <span class="hljs-symbol">:</span> <span class="hljs-title">DaemonIncarnation</span> <span class="hljs-symbol">=</span> lock sync (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> incarnation)
<a id="L132"></a><span class="ln"> 132</span>  
<a id="L133"></a><span class="ln"> 133</span>    <span class="hljs-comment">/// Record an id only if it came from the incarnation that is still current. A response that was already in</span>
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-comment">/// flight when a probe observed a new daemon must not make its old id look reusable on the new one. The</span>
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-comment">/// bridge&#39;s only recording path: an id is stamped with the incarnation its own operation started under.</span>
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">NoteFrom</span>(observed<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonIncarnation</span>, sessionId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L137"></a><span class="ln"> 137</span>      lock sync (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L138"></a><span class="ln"> 138</span>        <span class="hljs-keyword">match</span> incarnation <span class="hljs-symbol">=</span> observed <span class="hljs-keyword">with</span>
<a id="L139"></a><span class="ln"> 139</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> newest <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Some</span>(observed, sessionId)
<a id="L140"></a><span class="ln"> 140</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ())
<a id="L141"></a><span class="ln"> 141</span>  
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-comment">/// The id to retry a request under that was refused under `stale`: a newer one the bridge already holds, or</span>
<a id="L143"></a><span class="ln"> 143</span>    <span class="hljs-comment">/// the one `mint` makes. `None` when `mint` made none. `stale = None` is a bridge that had no session id at</span>
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-comment">/// all (it lost the daemon before the client&#39;s handshake produced one): there is nothing to compare the</span>
<a id="L145"></a><span class="ln"> 145</span>    <span class="hljs-comment">/// newest id against, so it mints one.</span>
<a id="L146"></a><span class="ln"> 146</span>    <span class="hljs-keyword">member</span> this.<span class="hljs-title">Heal</span>(stale<span class="hljs-symbol">:</span> string option, mint<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string option<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string option<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L147"></a><span class="ln"> 147</span>      this.<span class="hljs-title">Rescue</span>
<a id="L148"></a><span class="ln"> 148</span>        (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L149"></a><span class="ln"> 149</span>          <span class="hljs-keyword">match</span> stale, newest <span class="hljs-keyword">with</span>
<a id="L150"></a><span class="ln"> 150</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> refused, <span class="hljs-title">Some</span>(incarnation&#39;, sessionId) <span class="hljs-keyword">when</span> incarnation&#39; <span class="hljs-symbol">=</span> incarnation <span class="hljs-symbol">&amp;&amp;</span> sessionId <span class="hljs-symbol">&lt;&gt;</span> refused <span class="hljs-symbol">-&gt;</span>
<a id="L151"></a><span class="ln"> 151</span>            <span class="hljs-title">Some</span> sessionId, incarnation
<a id="L152"></a><span class="ln"> 152</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>, incarnation)
<a id="L153"></a><span class="ln"> 153</span>        mint
<a id="L154"></a><span class="ln"> 154</span>  
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-comment">/// The body `Heal` and `Reconnect` share, so the one-lock discipline exists in one place: one turn at a</span>
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-comment">/// time, the reuse decision and the value it returns made under the SAME lock (a probe that observes a new</span>
<a id="L157"></a><span class="ln"> 157</span>    <span class="hljs-comment">/// daemon between them would otherwise hand back an id from the dead one), and a mint stamped with the</span>
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-comment">/// incarnation the decision was made under. `decide` is the whole difference between the two callers: which</span>
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-comment">/// id may come back, and under what positive identification.</span>
<a id="L160"></a><span class="ln"> 160</span>    <span class="hljs-keyword">member</span> <span class="hljs-keyword">private</span> this.<span class="hljs-title">Rescue</span> (decide<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> string option <span class="hljs-symbol">*</span> <span class="hljs-title">DaemonIncarnation</span>) (mint<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string option<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string option<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L161"></a><span class="ln"> 161</span>      task {
<a id="L162"></a><span class="ln"> 162</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> turn.<span class="hljs-title">WaitAsync</span>()
<a id="L163"></a><span class="ln"> 163</span>        <span class="hljs-keyword">try</span>
<a id="L164"></a><span class="ln"> 164</span>          <span class="hljs-keyword">let</span> reusable, observed <span class="hljs-symbol">=</span> lock sync decide
<a id="L165"></a><span class="ln"> 165</span>          <span class="hljs-keyword">match</span> reusable <span class="hljs-keyword">with</span>
<a id="L166"></a><span class="ln"> 166</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> held <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Some</span> held
<a id="L167"></a><span class="ln"> 167</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L168"></a><span class="ln"> 168</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> minted <span class="hljs-symbol">=</span> mint ()
<a id="L169"></a><span class="ln"> 169</span>            <span class="hljs-keyword">match</span> minted <span class="hljs-keyword">with</span>
<a id="L170"></a><span class="ln"> 170</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> fresh <span class="hljs-symbol">-&gt;</span>
<a id="L171"></a><span class="ln"> 171</span>              lock sync (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L172"></a><span class="ln"> 172</span>                <span class="hljs-comment">// The probe may have observed a new daemon while the mint was on the wire. That answer belongs</span>
<a id="L173"></a><span class="ln"> 173</span>                <span class="hljs-comment">// to the incarnation it was requested under, so it must not become reusable on a newer one.</span>
<a id="L174"></a><span class="ln"> 174</span>                <span class="hljs-comment">// The cost of the conservative choice is one session possibly orphaned on the daemon that is</span>
<a id="L175"></a><span class="ln"> 175</span>                <span class="hljs-comment">// now gone (its replacement will mint again); recording it instead would hand a dead process&#39;s</span>
<a id="L176"></a><span class="ln"> 176</span>                <span class="hljs-comment">// id to the new one, which is the failure this scoping exists to prevent.</span>
<a id="L177"></a><span class="ln"> 177</span>                <span class="hljs-keyword">match</span> incarnation <span class="hljs-symbol">=</span> observed <span class="hljs-keyword">with</span>
<a id="L178"></a><span class="ln"> 178</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> newest <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Some</span>(observed, fresh)
<a id="L179"></a><span class="ln"> 179</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ())
<a id="L180"></a><span class="ln"> 180</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L181"></a><span class="ln"> 181</span>            <span class="hljs-keyword">return</span> minted
<a id="L182"></a><span class="ln"> 182</span>        <span class="hljs-keyword">finally</span>
<a id="L183"></a><span class="ln"> 183</span>          turn.<span class="hljs-title">Release</span>() <span class="hljs-symbol">|&gt;</span> ignore
<a id="L184"></a><span class="ln"> 184</span>      }
<a id="L185"></a><span class="ln"> 185</span>  
<a id="L186"></a><span class="ln"> 186</span>    <span class="hljs-comment">/// The id to REOPEN when the daemon answered healthy again. Unlike `Heal`, the held id itself may come</span>
<a id="L187"></a><span class="ln"> 187</span>    <span class="hljs-comment">/// back: nothing has refused it, and when the incarnation that minted it is still the one answering, the</span>
<a id="L188"></a><span class="ln"> 188</span>    <span class="hljs-comment">/// daemon never restarted — a transient failure dropped the connection, not the process. Minting there</span>
<a id="L189"></a><span class="ln"> 189</span>    <span class="hljs-comment">/// would orphan a live session behind a second one and tell the client its lists changed when they did not.</span>
<a id="L190"></a><span class="ln"> 190</span>    <span class="hljs-comment">/// Reuse demands a POSITIVE identification: the gate&#39;s newest id is `Observed` and that incarnation is the</span>
<a id="L191"></a><span class="ln"> 191</span>    <span class="hljs-comment">/// current one. The NEWEST id is what comes back, even when it is not the one this caller held: a</span>
<a id="L192"></a><span class="ln"> 192</span>    <span class="hljs-comment">/// concurrent heal may already have minted a replacement on this same daemon, and minting a third session</span>
<a id="L193"></a><span class="ln"> 193</span>    <span class="hljs-comment">/// beside it would orphan two. An `Unobserved` identity is the absence of a name, not a match — two</span>
<a id="L194"></a><span class="ln"> 194</span>    <span class="hljs-comment">/// different daemons that report no start time look alike under it, so an unobserved reconnect mints</span>
<a id="L195"></a><span class="ln"> 195</span>    <span class="hljs-comment">/// exactly as before the incarnation existed. If a reused id is in fact gone, the next request&#39;s 404 is</span>
<a id="L196"></a><span class="ln"> 196</span>    <span class="hljs-comment">/// the `Heal` path, which mints and re-sends exactly once. `None` only when a mint was needed and gave no id.</span>
<a id="L197"></a><span class="ln"> 197</span>    <span class="hljs-keyword">member</span> this.<span class="hljs-title">Reconnect</span>(mint<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string option<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string option<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L198"></a><span class="ln"> 198</span>      this.<span class="hljs-title">Rescue</span>
<a id="L199"></a><span class="ln"> 199</span>        (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L200"></a><span class="ln"> 200</span>          <span class="hljs-keyword">match</span> newest <span class="hljs-keyword">with</span>
<a id="L201"></a><span class="ln"> 201</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(<span class="hljs-title">DaemonIncarnation</span>.<span class="hljs-title">Observed</span> _ <span class="hljs-keyword">as</span> current, sessionId) <span class="hljs-keyword">when</span> current <span class="hljs-symbol">=</span> incarnation <span class="hljs-symbol">-&gt;</span>
<a id="L202"></a><span class="ln"> 202</span>            <span class="hljs-title">Some</span> sessionId, incarnation
<a id="L203"></a><span class="ln"> 203</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>, incarnation)
<a id="L204"></a><span class="ln"> 204</span>        mint
<a id="L205"></a><span class="ln"> 205</span>  
<a id="L206"></a><span class="ln"> 206</span>  <span class="hljs-comment">/// The real-world effects the bridge performs, injected so the pure</span>
<a id="L207"></a><span class="ln"> 207</span>  <span class="hljs-comment">/// orchestration loop (`run`, below) can be driven by fakes in tests without</span>
<a id="L208"></a><span class="ln"> 208</span>  <span class="hljs-comment">/// a real process or a real daemon. Each field maps to exactly one</span>
<a id="L209"></a><span class="ln"> 209</span>  <span class="hljs-comment">/// `McpBridge.Action`.</span>
<a id="L210"></a><span class="ln"> 210</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Io</span> <span class="hljs-symbol">=</span>
<a id="L211"></a><span class="ln"> 211</span>    { <span class="hljs-comment">/// A daemon health probe (SageFs.DaemonState.probeDaemonHttpAsync).</span>
<a id="L212"></a><span class="ln"> 212</span>      <span class="hljs-title">Probe</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>bool<span class="hljs-symbol">&gt;</span>
<a id="L213"></a><span class="ln"> 213</span>      <span class="hljs-comment">/// Start the daemon the way `sagefs` normally does: detached, not tied</span>
<a id="L214"></a><span class="ln"> 214</span>      <span class="hljs-comment">/// to this process&#39;s lifetime, since other clients share it.</span>
<a id="L215"></a><span class="ln"> 215</span>      <span class="hljs-title">StartDaemon</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, string<span class="hljs-symbol">&gt;&gt;</span>
<a id="L216"></a><span class="ln"> 216</span>      <span class="hljs-comment">/// POST `msg` to the daemon (with the current session id header, if</span>
<a id="L217"></a><span class="ln"> 217</span>      <span class="hljs-comment">/// any), and write every JSON-RPC message the daemon answers with —</span>
<a id="L218"></a><span class="ln"> 218</span>      <span class="hljs-comment">/// single JSON or SSE, one message or several — to stdout. Forwarding</span>
<a id="L219"></a><span class="ln"> 219</span>      <span class="hljs-comment">/// IS the write: they are not two actions that could be reordered</span>
<a id="L220"></a><span class="ln"> 220</span>      <span class="hljs-comment">/// against each other.</span>
<a id="L221"></a><span class="ln"> 221</span>      <span class="hljs-comment">///</span>
<a id="L222"></a><span class="ln"> 222</span>      <span class="hljs-comment">/// Takes an explicit capture callback instead of returning the new</span>
<a id="L223"></a><span class="ln"> 223</span>      <span class="hljs-comment">/// session id, and the implementation MUST call it the instant the</span>
<a id="L224"></a><span class="ln"> 224</span>      <span class="hljs-comment">/// `Mcp-Session-Id` response header is read — strictly BEFORE writing</span>
<a id="L225"></a><span class="ln"> 225</span>      <span class="hljs-comment">/// anything to stdout (issue #138). That ordering is the entire fix: the</span>
<a id="L226"></a><span class="ln"> 226</span>      <span class="hljs-comment">/// client physically cannot send its next request until it has read the</span>
<a id="L227"></a><span class="ln"> 227</span>      <span class="hljs-comment">/// stdout write, so a capture posted ahead of that write is guaranteed</span>
<a id="L228"></a><span class="ln"> 228</span>      <span class="hljs-comment">/// to reach the bridge&#39;s mailbox ahead of the `StdinLine` it provokes,</span>
<a id="L229"></a><span class="ln"> 229</span>      <span class="hljs-comment">/// no matter how fast the client turns around. Returning the id instead</span>
<a id="L230"></a><span class="ln"> 230</span>      <span class="hljs-comment">/// and posting it only after this Task completes (as a prior version of</span>
<a id="L231"></a><span class="ln"> 231</span>      <span class="hljs-comment">/// this bridge did) reopens exactly that race — see</span>
<a id="L232"></a><span class="ln"> 232</span>      <span class="hljs-comment">/// SageFs.Simulation/McpStdioBridgeSim.fs&#39;s capture-ordering-race</span>
<a id="L233"></a><span class="ln"> 233</span>      <span class="hljs-comment">/// section for the DST that proves it.</span>
<a id="L234"></a><span class="ln"> 234</span>      <span class="hljs-comment">///</span>
<a id="L235"></a><span class="ln"> 235</span>      <span class="hljs-comment">/// A `SessionInvalid` answer is the ONE case this heals in place rather</span>
<a id="L236"></a><span class="ln"> 236</span>      <span class="hljs-comment">/// than reporting: the held session id is stale, not the request, so the</span>
<a id="L237"></a><span class="ln"> 237</span>      <span class="hljs-comment">/// implementation must re-run the handshake to mint a fresh id and then</span>
<a id="L238"></a><span class="ln"> 238</span>      <span class="hljs-comment">/// RE-SEND this same message under it, and report `SessionInvalid` only</span>
<a id="L239"></a><span class="ln"> 239</span>      <span class="hljs-comment">/// when that second attempt also fails. The client asked one question</span>
<a id="L240"></a><span class="ln"> 240</span>      <span class="hljs-comment">/// and is owed one answer; clearing the id without re-sending would leave</span>
<a id="L241"></a><span class="ln"> 241</span>      <span class="hljs-comment">/// that question unanswered until the client thought to ask again, which</span>
<a id="L242"></a><span class="ln"> 242</span>      <span class="hljs-comment">/// is exactly the &quot;a human has to reload&quot; failure this replaces.</span>
<a id="L243"></a><span class="ln"> 243</span>      <span class="hljs-title">Forward</span><span class="hljs-symbol">:</span> (string <span class="hljs-symbol">-&gt;</span> unit) <span class="hljs-symbol">-&gt;</span> string option <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">RpcMessage</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">ForwardError</span><span class="hljs-symbol">&gt;&gt;</span>
<a id="L244"></a><span class="ln"> 244</span>      <span class="hljs-comment">/// Open the server-push SSE stream (GET) once a session id exists, and</span>
<a id="L245"></a><span class="ln"> 245</span>      <span class="hljs-comment">/// write every message it carries to stdout until it closes, errors, or the token is cancelled (the bridge</span>
<a id="L246"></a><span class="ln"> 246</span>      <span class="hljs-comment">/// cancels it when a new session takes this one&#39;s place, so only one stream ever writes to stdout).</span>
<a id="L247"></a><span class="ln"> 247</span>      <span class="hljs-title">OpenServerStream</span><span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CancellationToken</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, string<span class="hljs-symbol">&gt;&gt;</span>
<a id="L248"></a><span class="ln"> 248</span>      <span class="hljs-comment">/// Mint a session on the daemon that is back (`Action.Rehandshake`), calling the capture callback with its</span>
<a id="L249"></a><span class="ln"> 249</span>      <span class="hljs-comment">/// id; the bridge then opens the push stream on it and tells the client its lists may have changed. The first</span>
<a id="L250"></a><span class="ln"> 250</span>      <span class="hljs-comment">/// argument is `Id stale` for the id the daemon refused, or `Never` when the bridge lost the daemon before</span>
<a id="L251"></a><span class="ln"> 251</span>      <span class="hljs-comment">/// it captured one. The mint goes through the same heal gate as a refused request&#39;s heal, so a request that</span>
<a id="L252"></a><span class="ln"> 252</span>      <span class="hljs-comment">/// was already in flight when the daemon came back and the re-handshake share ONE session instead of minting</span>
<a id="L253"></a><span class="ln"> 253</span>      <span class="hljs-comment">/// one each.</span>
<a id="L254"></a><span class="ln"> 254</span>      <span class="hljs-title">Rehandshake</span><span class="hljs-symbol">:</span> <span class="hljs-title">HeldSession</span> <span class="hljs-symbol">-&gt;</span> (string <span class="hljs-symbol">-&gt;</span> unit) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, string<span class="hljs-symbol">&gt;&gt;</span>
<a id="L255"></a><span class="ln"> 255</span>      <span class="hljs-title">TerminateSession</span><span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span>
<a id="L256"></a><span class="ln"> 256</span>      <span class="hljs-comment">/// Read stdin until EOF, calling `post` with each `Event.StdinLine` and</span>
<a id="L257"></a><span class="ln"> 257</span>      <span class="hljs-comment">/// finally `Event.StdinClosed`. Takes the poster as a parameter instead</span>
<a id="L258"></a><span class="ln"> 258</span>      <span class="hljs-comment">/// of `run` exposing its mailbox, so stdin is just one more event</span>
<a id="L259"></a><span class="ln"> 259</span>      <span class="hljs-comment">/// source feeding the same queue as probes and HTTP results — exactly</span>
<a id="L260"></a><span class="ln"> 260</span>      <span class="hljs-comment">/// how SageFs.Simulation models it.</span>
<a id="L261"></a><span class="ln"> 261</span>      <span class="hljs-title">PumpStdin</span><span class="hljs-symbol">:</span> (<span class="hljs-title">Event</span> <span class="hljs-symbol">-&gt;</span> unit) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span>
<a id="L262"></a><span class="ln"> 262</span>      <span class="hljs-title">ProbeInterval</span><span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> }
<a id="L263"></a><span class="ln"> 263</span>  
<a id="L264"></a><span class="ln"> 264</span>  <span class="hljs-comment">/// Write one JSON-RPC error response for a rejected `Request` to stdout —</span>
<a id="L265"></a><span class="ln"> 265</span>  <span class="hljs-comment">/// the client sent it and is owed an answer, even though the bridge can&#39;t</span>
<a id="L266"></a><span class="ln"> 266</span>  <span class="hljs-comment">/// forward it. A `Notification`/`Response`/`Unparseable` has no id to</span>
<a id="L267"></a><span class="ln"> 267</span>  <span class="hljs-comment">/// answer against, so it&#39;s only logged to stderr — never silently dropped.</span>
<a id="L268"></a><span class="ln"> 268</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">internal</span> writeRejection (stdout<span class="hljs-symbol">:</span> <span class="hljs-title">StdoutWriter</span>) (msg<span class="hljs-symbol">:</span> <span class="hljs-title">RpcMessage</span>) (reason<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L269"></a><span class="ln"> 269</span>    <span class="hljs-keyword">match</span> msg <span class="hljs-keyword">with</span>
<a id="L270"></a><span class="ln"> 270</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RpcMessage</span>.<span class="hljs-title">Request</span>(id, _, _) <span class="hljs-symbol">-&gt;</span>
<a id="L271"></a><span class="ln"> 271</span>      <span class="hljs-keyword">let</span> idJson <span class="hljs-symbol">=</span>
<a id="L272"></a><span class="ln"> 272</span>        <span class="hljs-keyword">match</span> id <span class="hljs-keyword">with</span>
<a id="L273"></a><span class="ln"> 273</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RpcId</span>.<span class="hljs-title">S</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Json</span>.serialize <span class="hljs-title">Json</span>.standard s
<a id="L274"></a><span class="ln"> 274</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RpcId</span>.<span class="hljs-title">N</span> n <span class="hljs-symbol">-&gt;</span> string n
<a id="L275"></a><span class="ln"> 275</span>      <span class="hljs-keyword">let</span> errMsg <span class="hljs-symbol">=</span> <span class="hljs-title">Json</span>.serialize <span class="hljs-title">Json</span>.standard reason
<a id="L276"></a><span class="ln"> 276</span>      stdout.<span class="hljs-title">WriteLine</span>(sprintf <span class="hljs-string">&quot;&quot;&quot;{&quot;jsonrpc&quot;:&quot;2.0&quot;,&quot;id&quot;:%s,&quot;error&quot;:{&quot;code&quot;:-32000,&quot;message&quot;:%s}}&quot;&quot;&quot;</span> idJson errMsg)
<a id="L277"></a><span class="ln"> 277</span>      <span class="hljs-comment">// Loud on both channels: the client gets a proper JSON-RPC error, and</span>
<a id="L278"></a><span class="ln"> 278</span>      <span class="hljs-comment">// stderr gets the same reason so a human watching the process (or its</span>
<a id="L279"></a><span class="ln"> 279</span>      <span class="hljs-comment">// log) never has to infer a rejection from a missing tool alone.</span>
<a id="L280"></a><span class="ln"> 280</span>      <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[mcp-stdio] rejected a request (%s): %s&quot;</span> reason (rawOf msg)
<a id="L281"></a><span class="ln"> 281</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RpcMessage</span>.<span class="hljs-title">Notification</span> _
<a id="L282"></a><span class="ln"> 282</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RpcMessage</span>.<span class="hljs-title">Response</span> _
<a id="L283"></a><span class="ln"> 283</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RpcMessage</span>.<span class="hljs-title">Unparseable</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[mcp-stdio] dropped an unanswerable message (%s): %s&quot;</span> reason (rawOf msg)
<a id="L284"></a><span class="ln"> 284</span>  
<a id="L285"></a><span class="ln"> 285</span>  <span class="hljs-comment">/// What the bridge tells the client when the daemon behind it became a new MCP session. The daemon declares</span>
<a id="L286"></a><span class="ln"> 286</span>  <span class="hljs-comment">/// `listChanged` for all three lists in its `initialize` result, and a new build can have different ones.</span>
<a id="L287"></a><span class="ln"> 287</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">internal</span> listChangedNotices <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L288"></a><span class="ln"> 288</span>    [ <span class="hljs-string">&quot;&quot;&quot;{&quot;jsonrpc&quot;:&quot;2.0&quot;,&quot;method&quot;:&quot;notifications/tools/list_changed&quot;}&quot;&quot;&quot;</span>
<a id="L289"></a><span class="ln"> 289</span>      <span class="hljs-string">&quot;&quot;&quot;{&quot;jsonrpc&quot;:&quot;2.0&quot;,&quot;method&quot;:&quot;notifications/prompts/list_changed&quot;}&quot;&quot;&quot;</span>
<a id="L290"></a><span class="ln"> 290</span>      <span class="hljs-string">&quot;&quot;&quot;{&quot;jsonrpc&quot;:&quot;2.0&quot;,&quot;method&quot;:&quot;notifications/resources/list_changed&quot;}&quot;&quot;&quot;</span> ]
<a id="L291"></a><span class="ln"> 291</span>  
<a id="L292"></a><span class="ln"> 292</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L293"></a><span class="ln"> 293</span>  <span class="hljs-keyword">type</span> <span class="hljs-keyword">private</span> <span class="hljs-title">Cmd</span> <span class="hljs-symbol">=</span>
<a id="L294"></a><span class="ln"> 294</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ev</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Event</span>
<a id="L295"></a><span class="ln"> 295</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Stop</span>
<a id="L296"></a><span class="ln"> 296</span>  
<a id="L297"></a><span class="ln"> 297</span>  <span class="hljs-comment">/// Remove `sessionId`&#39;s entry only while it still holds `source`, and say whether it did. The check and the</span>
<a id="L298"></a><span class="ln"> 298</span>  <span class="hljs-comment">/// removal have to be ONE operation: a reference-checked read followed by a key-blind remove leaves a window</span>
<a id="L299"></a><span class="ln"> 299</span>  <span class="hljs-comment">/// where a same-id reopen installs its stream in between, and this dying stream&#39;s removal then deletes the</span>
<a id="L300"></a><span class="ln"> 300</span>  <span class="hljs-comment">/// NEW stream&#39;s entry — an orphan no later `stopPushStream` can find or cancel, so a third stream would be</span>
<a id="L301"></a><span class="ln"> 301</span>  <span class="hljs-comment">/// added beside it and two would write to stdout at once.</span>
<a id="L302"></a><span class="ln"> 302</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">internal</span> clearOwnPushStream
<a id="L303"></a><span class="ln"> 303</span>    (streams<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Concurrent</span>.<span class="hljs-title">ConcurrentDictionary</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">CancellationTokenSource</span><span class="hljs-symbol">&gt;</span>)
<a id="L304"></a><span class="ln"> 304</span>    (sessionId<span class="hljs-symbol">:</span> string)
<a id="L305"></a><span class="ln"> 305</span>    (source<span class="hljs-symbol">:</span> <span class="hljs-title">CancellationTokenSource</span>)
<a id="L306"></a><span class="ln"> 306</span>    <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L307"></a><span class="ln"> 307</span>    streams.<span class="hljs-title">TryRemove</span>(<span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">KeyValuePair</span>(sessionId, source))
<a id="L308"></a><span class="ln"> 308</span>  
<a id="L309"></a><span class="ln"> 309</span>  <span class="hljs-comment">/// Drive `McpBridge.decide` from a mailbox that serializes every event onto</span>
<a id="L310"></a><span class="ln"> 310</span>  <span class="hljs-comment">/// one thread — the pure fold never has to worry about concurrent callers,</span>
<a id="L311"></a><span class="ln"> 311</span>  <span class="hljs-comment">/// and every async IO result comes back in through the SAME queue as a new</span>
<a id="L312"></a><span class="ln"> 312</span>  <span class="hljs-comment">/// `Event`, never by mutating shared state from another thread. Returns the</span>
<a id="L313"></a><span class="ln"> 313</span>  <span class="hljs-comment">/// process exit code: 0 once connected and cleanly shut down, 1 if the</span>
<a id="L314"></a><span class="ln"> 314</span>  <span class="hljs-comment">/// bridge ended Fatal.</span>
<a id="L315"></a><span class="ln"> 315</span>  <span class="hljs-keyword">let</span> run (policy<span class="hljs-symbol">:</span> <span class="hljs-title">Policy</span>) (io<span class="hljs-symbol">:</span> <span class="hljs-title">Io</span>) (stdout<span class="hljs-symbol">:</span> <span class="hljs-title">StdoutWriter</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>int<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L316"></a><span class="ln"> 316</span>    <span class="hljs-keyword">let</span> exitCode <span class="hljs-symbol">=</span> <span class="hljs-title">TaskCompletionSource</span><span class="hljs-symbol">&lt;</span>int<span class="hljs-symbol">&gt;</span>()
<a id="L317"></a><span class="ln"> 317</span>  
<a id="L318"></a><span class="ln"> 318</span>    <span class="hljs-keyword">let</span> post (mailbox<span class="hljs-symbol">:</span> <span class="hljs-title">MailboxProcessor</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Cmd</span><span class="hljs-symbol">&gt;</span>) (ev<span class="hljs-symbol">:</span> <span class="hljs-title">Event</span>) <span class="hljs-symbol">=</span> mailbox.<span class="hljs-title">Post</span>(<span class="hljs-title">Cmd</span>.<span class="hljs-title">Ev</span> ev)
<a id="L319"></a><span class="ln"> 319</span>  
<a id="L320"></a><span class="ln"> 320</span>    <span class="hljs-comment">// The server-push stream each session id has open, by id. A new session cancels the one it replaces, so the bridge</span>
<a id="L321"></a><span class="ln"> 321</span>    <span class="hljs-comment">// never holds two streams and the client never reads a notification twice.</span>
<a id="L322"></a><span class="ln"> 322</span>    <span class="hljs-keyword">let</span> pushStreams <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Concurrent</span>.<span class="hljs-title">ConcurrentDictionary</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">CancellationTokenSource</span><span class="hljs-symbol">&gt;</span>()
<a id="L323"></a><span class="ln"> 323</span>  
<a id="L324"></a><span class="ln"> 324</span>    <span class="hljs-keyword">let</span> stopPushStream (sessionId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L325"></a><span class="ln"> 325</span>      <span class="hljs-keyword">match</span> pushStreams.<span class="hljs-title">TryRemove</span> sessionId <span class="hljs-keyword">with</span>
<a id="L326"></a><span class="ln"> 326</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, source <span class="hljs-symbol">-&gt;</span>
<a id="L327"></a><span class="ln"> 327</span>        source.<span class="hljs-title">Cancel</span>()
<a id="L328"></a><span class="ln"> 328</span>        source.<span class="hljs-title">Dispose</span>()
<a id="L329"></a><span class="ln"> 329</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L330"></a><span class="ln"> 330</span>  
<a id="L331"></a><span class="ln"> 331</span>    <span class="hljs-comment">// `onSessionId` is a SEPARATE parameter from &quot;post to the mailbox&quot; (rather</span>
<a id="L332"></a><span class="ln"> 332</span>    <span class="hljs-comment">// than performAsync hardcoding that) so a batch of `ForwardToDaemon`</span>
<a id="L333"></a><span class="ln"> 333</span>    <span class="hljs-comment">// actions produced by ONE `decide` call — e.g. `drain`, when several</span>
<a id="L334"></a><span class="ln"> 334</span>    <span class="hljs-comment">// messages queued up before the daemon was even reachable and are</span>
<a id="L335"></a><span class="ln"> 335</span>    <span class="hljs-comment">// released together — can update a LOCAL running session id that the</span>
<a id="L336"></a><span class="ln"> 336</span>    <span class="hljs-comment">// REST of that same batch uses immediately, not just the mailbox&#39;s own</span>
<a id="L337"></a><span class="ln"> 337</span>    <span class="hljs-comment">// state (which a later event would see, but which this synchronous batch</span>
<a id="L338"></a><span class="ln"> 338</span>    <span class="hljs-comment">// can&#39;t wait around for). See the dispatch loop below for why this</span>
<a id="L339"></a><span class="ln"> 339</span>    <span class="hljs-comment">// matters: it&#39;s issue #138&#39;s race again, just one level up — several</span>
<a id="L340"></a><span class="ln"> 340</span>    <span class="hljs-comment">// requests queued together instead of one client reacting to a response.</span>
<a id="L341"></a><span class="ln"> 341</span>    <span class="hljs-keyword">let</span> performAsync (mailbox<span class="hljs-symbol">:</span> <span class="hljs-title">MailboxProcessor</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Cmd</span><span class="hljs-symbol">&gt;</span>) (sessionId<span class="hljs-symbol">:</span> string option) (onSessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit) (action<span class="hljs-symbol">:</span> <span class="hljs-title">Action</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L342"></a><span class="ln"> 342</span>      task {
<a id="L343"></a><span class="ln"> 343</span>        <span class="hljs-comment">// Every one of these runs from a batch that&#39;s awaited SEQUENTIALLY</span>
<a id="L344"></a><span class="ln"> 344</span>        <span class="hljs-comment">// but never blocks the mailbox&#39;s own receive loop (the whole batch is</span>
<a id="L345"></a><span class="ln"> 345</span>        <span class="hljs-comment">// one fire-and-forget `Task.Run`, see below) — so an exception that</span>
<a id="L346"></a><span class="ln"> 346</span>        <span class="hljs-comment">// escaped here would vanish silently — exactly the kind of hang this</span>
<a id="L347"></a><span class="ln"> 347</span>        <span class="hljs-comment">// bridge exists to never produce. Catch and report instead: a</span>
<a id="L348"></a><span class="ln"> 348</span>        <span class="hljs-comment">// probe/forward that throws becomes an HttpFailed/DaemonStartFailed</span>
<a id="L349"></a><span class="ln"> 349</span>        <span class="hljs-comment">// event, same as an IO function that returns `Error` cleanly.</span>
<a id="L350"></a><span class="ln"> 350</span>        <span class="hljs-keyword">try</span>
<a id="L351"></a><span class="ln"> 351</span>          <span class="hljs-keyword">match</span> action <span class="hljs-keyword">with</span>
<a id="L352"></a><span class="ln"> 352</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">Probe</span> <span class="hljs-symbol">-&gt;</span>
<a id="L353"></a><span class="ln"> 353</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> healthy <span class="hljs-symbol">=</span> io.<span class="hljs-title">Probe</span>()
<a id="L354"></a><span class="ln"> 354</span>            post mailbox (<span class="hljs-title">Event</span>.<span class="hljs-title">ProbeResult</span> healthy)
<a id="L355"></a><span class="ln"> 355</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">StartDaemon</span> <span class="hljs-symbol">-&gt;</span>
<a id="L356"></a><span class="ln"> 356</span>            <span class="hljs-keyword">match</span><span class="hljs-symbol">!</span> io.<span class="hljs-title">StartDaemon</span>() <span class="hljs-keyword">with</span>
<a id="L357"></a><span class="ln"> 357</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>() <span class="hljs-symbol">-&gt;</span> () <span class="hljs-comment">// readiness is observed through later probes, not this call</span>
<a id="L358"></a><span class="ln"> 358</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span> post mailbox (<span class="hljs-title">Event</span>.<span class="hljs-title">DaemonStartFailed</span> reason)
<a id="L359"></a><span class="ln"> 359</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">ForwardToDaemon</span> msg <span class="hljs-symbol">-&gt;</span>
<a id="L360"></a><span class="ln"> 360</span>            <span class="hljs-comment">// The capture callback runs BEFORE `io.Forward` writes anything to</span>
<a id="L361"></a><span class="ln"> 361</span>            <span class="hljs-comment">// stdout — see `Io.Forward`&#39;s doc comment for why that ordering is</span>
<a id="L362"></a><span class="ln"> 362</span>            <span class="hljs-comment">// the whole fix.</span>
<a id="L363"></a><span class="ln"> 363</span>            <span class="hljs-keyword">match</span><span class="hljs-symbol">!</span> io.<span class="hljs-title">Forward</span> onSessionId sessionId msg <span class="hljs-keyword">with</span>
<a id="L364"></a><span class="ln"> 364</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>() <span class="hljs-symbol">-&gt;</span> ()
<a id="L365"></a><span class="ln"> 365</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ForwardError</span>.<span class="hljs-title">Rejected</span> reason) <span class="hljs-symbol">-&gt;</span> post mailbox (<span class="hljs-title">Event</span>.<span class="hljs-title">RequestRejected</span>(msg, reason))
<a id="L366"></a><span class="ln"> 366</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ForwardError</span>.<span class="hljs-title">SessionInvalid</span> reason) <span class="hljs-symbol">-&gt;</span> post mailbox (<span class="hljs-title">Event</span>.<span class="hljs-title">RequestRejected</span>(msg, reason))
<a id="L367"></a><span class="ln"> 367</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ForwardError</span>.<span class="hljs-title">Unreachable</span> reason) <span class="hljs-symbol">-&gt;</span>
<a id="L368"></a><span class="ln"> 368</span>              <span class="hljs-comment">// The daemon went away with this request in flight, and the client is owed an answer to it: the</span>
<a id="L369"></a><span class="ln"> 369</span>              <span class="hljs-comment">// bridge no longer ends, so nothing else tells the client. The rejection is posted BEFORE the</span>
<a id="L370"></a><span class="ln"> 370</span>              <span class="hljs-comment">// failure, because the failure moves the bridge to Reconnecting, where a rejection is a no-op.</span>
<a id="L371"></a><span class="ln"> 371</span>              post mailbox (<span class="hljs-title">Event</span>.<span class="hljs-title">RequestRejected</span>(msg, sprintf <span class="hljs-string">&quot;the daemon became unreachable while this request was in flight (%s); the bridge is waiting for it, ask again in a few seconds&quot;</span> reason))
<a id="L372"></a><span class="ln"> 372</span>              post mailbox (<span class="hljs-title">Event</span>.<span class="hljs-title">HttpFailed</span> reason)
<a id="L373"></a><span class="ln"> 373</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ForwardError</span>.<span class="hljs-title">TimedOut</span> reason) <span class="hljs-symbol">-&gt;</span>
<a id="L374"></a><span class="ln"> 374</span>              post mailbox (<span class="hljs-title">Event</span>.<span class="hljs-title">RequestRejected</span>(msg, sprintf <span class="hljs-string">&quot;the daemon did not answer this request in time (%s); it may still be working on it — ask again in a few seconds&quot;</span> reason))
<a id="L375"></a><span class="ln"> 375</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">OpenPushStream</span>(sid, succession) <span class="hljs-symbol">-&gt;</span>
<a id="L376"></a><span class="ln"> 376</span>            <span class="hljs-comment">// The push stream is scoped to a session, so it opens when the id is captured, never on bare &quot;daemon</span>
<a id="L377"></a><span class="ln"> 377</span>            <span class="hljs-comment">// reachable&quot;. The stream the new session replaces is cancelled first, and when it replaced one the client</span>
<a id="L378"></a><span class="ln"> 378</span>            <span class="hljs-comment">// is told that the daemon behind it is a new session, whose tools, prompts and resources may differ from</span>
<a id="L379"></a><span class="ln"> 379</span>            <span class="hljs-comment">// the last build&#39;s.</span>
<a id="L380"></a><span class="ln"> 380</span>            <span class="hljs-keyword">match</span> succession <span class="hljs-keyword">with</span>
<a id="L381"></a><span class="ln"> 381</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">StreamSuccession</span>.<span class="hljs-title">Replaces</span> stale <span class="hljs-symbol">-&gt;</span> stopPushStream stale
<a id="L382"></a><span class="ln"> 382</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">StreamSuccession</span>.<span class="hljs-title">First</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L383"></a><span class="ln"> 383</span>            <span class="hljs-keyword">let</span> source <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">CancellationTokenSource</span>()
<a id="L384"></a><span class="ln"> 384</span>            pushStreams.[sid] <span class="hljs-symbol">&lt;-</span> source
<a id="L385"></a><span class="ln"> 385</span>            <span class="hljs-title">Task</span>.<span class="hljs-title">Run</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span>(<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L386"></a><span class="ln"> 386</span>              task {
<a id="L387"></a><span class="ln"> 387</span>                <span class="hljs-keyword">match</span><span class="hljs-symbol">!</span> io.<span class="hljs-title">OpenServerStream</span> sid source.<span class="hljs-title">Token</span> <span class="hljs-keyword">with</span>
<a id="L388"></a><span class="ln"> 388</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>() <span class="hljs-symbol">-&gt;</span>
<a id="L389"></a><span class="ln"> 389</span>                  <span class="hljs-comment">// The stream ended on its own: drop our entry while it is still ours, and release the source.</span>
<a id="L390"></a><span class="ln"> 390</span>                  clearOwnPushStream pushStreams sid source <span class="hljs-symbol">|&gt;</span> ignore
<a id="L391"></a><span class="ln"> 391</span>                  source.<span class="hljs-title">Dispose</span>()
<a id="L392"></a><span class="ln"> 392</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span>
<a id="L393"></a><span class="ln"> 393</span>                  <span class="hljs-comment">// An error the REPLACEMENT caused — this stream was cancelled on purpose (and its source</span>
<a id="L394"></a><span class="ln"> 394</span>                  <span class="hljs-comment">// disposed by the replacement) — reports nothing: a same-id reopen would otherwise read as the</span>
<a id="L395"></a><span class="ln"> 395</span>                  <span class="hljs-comment">// daemon dying and start a reconnect loop.</span>
<a id="L396"></a><span class="ln"> 396</span>                  <span class="hljs-keyword">match</span> source.<span class="hljs-title">IsCancellationRequested</span> <span class="hljs-keyword">with</span>
<a id="L397"></a><span class="ln"> 397</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L398"></a><span class="ln"> 398</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L399"></a><span class="ln"> 399</span>                    <span class="hljs-comment">// Clear-and-report only while this stream still OWNS the id: a same-id reopen may have</span>
<a id="L400"></a><span class="ln"> 400</span>                    <span class="hljs-comment">// installed its stream in between, and reporting our death would tear down a live session&#39;s</span>
<a id="L401"></a><span class="ln"> 401</span>                    <span class="hljs-comment">// stream for a death it did not have (the removal is value-conditional for the same reason —</span>
<a id="L402"></a><span class="ln"> 402</span>                    <span class="hljs-comment">// see `clearOwnPushStream`). Disposing this source is right either way: the stream is over,</span>
<a id="L403"></a><span class="ln"> 403</span>                    <span class="hljs-comment">// and only the dictionary ENTRY must stay when a newer stream owns it.</span>
<a id="L404"></a><span class="ln"> 404</span>                    <span class="hljs-keyword">let</span> stillOurs <span class="hljs-symbol">=</span> clearOwnPushStream pushStreams sid source
<a id="L405"></a><span class="ln"> 405</span>                    <span class="hljs-keyword">if</span> stillOurs <span class="hljs-keyword">then</span>
<a id="L406"></a><span class="ln"> 406</span>                      source.<span class="hljs-title">Cancel</span>()
<a id="L407"></a><span class="ln"> 407</span>                      post mailbox (<span class="hljs-title">Event</span>.<span class="hljs-title">ServerStreamClosed</span>(sid, reason))
<a id="L408"></a><span class="ln"> 408</span>                    source.<span class="hljs-title">Dispose</span>()
<a id="L409"></a><span class="ln"> 409</span>              })
<a id="L410"></a><span class="ln"> 410</span>            <span class="hljs-symbol">|&gt;</span> ignore
<a id="L411"></a><span class="ln"> 411</span>            <span class="hljs-keyword">match</span> succession <span class="hljs-keyword">with</span>
<a id="L412"></a><span class="ln"> 412</span>            <span class="hljs-comment">// The same id coming back reopens its own stream: nothing about the daemon behind it changed, so the</span>
<a id="L413"></a><span class="ln"> 413</span>            <span class="hljs-comment">// client is not told its lists may have changed.</span>
<a id="L414"></a><span class="ln"> 414</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">StreamSuccession</span>.<span class="hljs-title">Replaces</span> stale <span class="hljs-keyword">when</span> stale <span class="hljs-symbol">&lt;&gt;</span> sid <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">for</span> notice <span class="hljs-keyword">in</span> listChangedNotices <span class="hljs-keyword">do</span> stdout.<span class="hljs-title">WriteLine</span> notice
<a id="L415"></a><span class="ln"> 415</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">StreamSuccession</span>.<span class="hljs-title">Replaces</span> _
<a id="L416"></a><span class="ln"> 416</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">StreamSuccession</span>.<span class="hljs-title">First</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L417"></a><span class="ln"> 417</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">Rehandshake</span> held <span class="hljs-symbol">-&gt;</span>
<a id="L418"></a><span class="ln"> 418</span>            <span class="hljs-comment">// Success is the capture callback, which the mailbox turns into the new session id. A failure is its own</span>
<a id="L419"></a><span class="ln"> 419</span>            <span class="hljs-comment">// event: the requests that waited for the session are answered with the reason.</span>
<a id="L420"></a><span class="ln"> 420</span>            <span class="hljs-keyword">match</span><span class="hljs-symbol">!</span> io.<span class="hljs-title">Rehandshake</span> held onSessionId <span class="hljs-keyword">with</span>
<a id="L421"></a><span class="ln"> 421</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>() <span class="hljs-symbol">-&gt;</span> ()
<a id="L422"></a><span class="ln"> 422</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span>
<a id="L423"></a><span class="ln"> 423</span>              <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[mcp-stdio] re-handshake after the daemon came back failed: %s&quot;</span> reason
<a id="L424"></a><span class="ln"> 424</span>              post mailbox (<span class="hljs-title">Event</span>.<span class="hljs-title">RehandshakeFailed</span> reason)
<a id="L425"></a><span class="ln"> 425</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">RejectMessage</span>(msg, reason) <span class="hljs-symbol">-&gt;</span> writeRejection stdout msg reason
<a id="L426"></a><span class="ln"> 426</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">ReportFatal</span> reason <span class="hljs-symbol">-&gt;</span> eprintfn <span class="hljs-string">&quot;sagefs mcp: %s&quot;</span> reason
<a id="L427"></a><span class="ln"> 427</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">TerminateSession</span> sid <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> io.<span class="hljs-title">TerminateSession</span> sid
<a id="L428"></a><span class="ln"> 428</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">Shutdown</span> <span class="hljs-symbol">-&gt;</span> mailbox.<span class="hljs-title">Post</span> <span class="hljs-title">Cmd</span>.<span class="hljs-title">Stop</span>
<a id="L429"></a><span class="ln"> 429</span>        <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L430"></a><span class="ln"> 430</span>          <span class="hljs-keyword">match</span> action <span class="hljs-keyword">with</span>
<a id="L431"></a><span class="ln"> 431</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">StartDaemon</span> <span class="hljs-symbol">-&gt;</span> post mailbox (<span class="hljs-title">Event</span>.<span class="hljs-title">DaemonStartFailed</span> ex.<span class="hljs-title">Message</span>)
<a id="L432"></a><span class="ln"> 432</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">Probe</span>
<a id="L433"></a><span class="ln"> 433</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">ForwardToDaemon</span> _ <span class="hljs-symbol">-&gt;</span> post mailbox (<span class="hljs-title">Event</span>.<span class="hljs-title">HttpFailed</span> ex.<span class="hljs-title">Message</span>)
<a id="L434"></a><span class="ln"> 434</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">Rehandshake</span> _ <span class="hljs-symbol">-&gt;</span> post mailbox (<span class="hljs-title">Event</span>.<span class="hljs-title">RehandshakeFailed</span> ex.<span class="hljs-title">Message</span>)
<a id="L435"></a><span class="ln"> 435</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">OpenPushStream</span> _
<a id="L436"></a><span class="ln"> 436</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">RejectMessage</span> _
<a id="L437"></a><span class="ln"> 437</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">ReportFatal</span> _
<a id="L438"></a><span class="ln"> 438</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">TerminateSession</span> _
<a id="L439"></a><span class="ln"> 439</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Action</span>.<span class="hljs-title">Shutdown</span> <span class="hljs-symbol">-&gt;</span> eprintfn <span class="hljs-string">&quot;sagefs mcp: internal error: %s&quot;</span> ex.<span class="hljs-title">Message</span>
<a id="L440"></a><span class="ln"> 440</span>      }
<a id="L441"></a><span class="ln"> 441</span>  
<a id="L442"></a><span class="ln"> 442</span>    <span class="hljs-keyword">let</span> mailbox <span class="hljs-symbol">=</span>
<a id="L443"></a><span class="ln"> 443</span>      <span class="hljs-title">MailboxProcessor</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Cmd</span><span class="hljs-symbol">&gt;</span>.<span class="hljs-title">Start</span>(<span class="hljs-keyword">fun</span> inbox <span class="hljs-symbol">-&gt;</span>
<a id="L444"></a><span class="ln"> 444</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> loop (state<span class="hljs-symbol">:</span> <span class="hljs-title">State</span>) <span class="hljs-symbol">=</span> async {
<a id="L445"></a><span class="ln"> 445</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> cmd <span class="hljs-symbol">=</span> inbox.<span class="hljs-title">Receive</span>()
<a id="L446"></a><span class="ln"> 446</span>          <span class="hljs-keyword">match</span> cmd <span class="hljs-keyword">with</span>
<a id="L447"></a><span class="ln"> 447</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Cmd</span>.<span class="hljs-title">Stop</span> <span class="hljs-symbol">-&gt;</span>
<a id="L448"></a><span class="ln"> 448</span>            <span class="hljs-keyword">let</span> code <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> state.<span class="hljs-title">Transport</span> <span class="hljs-keyword">with</span> <span class="hljs-title">TransportState</span>.<span class="hljs-title">Fatal</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span>
<a id="L449"></a><span class="ln"> 449</span>            exitCode.<span class="hljs-title">TrySetResult</span>(code) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L450"></a><span class="ln"> 450</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Cmd</span>.<span class="hljs-title">Ev</span> ev <span class="hljs-symbol">-&gt;</span>
<a id="L451"></a><span class="ln"> 451</span>            <span class="hljs-keyword">let</span> state&#39;, actions <span class="hljs-symbol">=</span> decide policy state ev
<a id="L452"></a><span class="ln"> 452</span>            <span class="hljs-comment">// `decide` deliberately answers a &quot;still waiting, nothing to do</span>
<a id="L453"></a><span class="ln"> 453</span>            <span class="hljs-comment">// yet&quot; probe result with an EMPTY action list — it&#39;s the IO</span>
<a id="L454"></a><span class="ln"> 454</span>            <span class="hljs-comment">// edge&#39;s job to keep the clock ticking. Schedule the next probe</span>
<a id="L455"></a><span class="ln"> 455</span>            <span class="hljs-comment">// ourselves, exactly once per unhealthy result, only while still</span>
<a id="L456"></a><span class="ln"> 456</span>            <span class="hljs-comment">// in the race.</span>
<a id="L457"></a><span class="ln"> 457</span>            <span class="hljs-keyword">match</span> ev, state&#39;.<span class="hljs-title">Transport</span> <span class="hljs-keyword">with</span>
<a id="L458"></a><span class="ln"> 458</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Event</span>.<span class="hljs-title">ProbeResult</span> <span class="hljs-literal">false</span>, <span class="hljs-title">TransportState</span>.<span class="hljs-title">AwaitingDaemon</span> _
<a id="L459"></a><span class="ln"> 459</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Event</span>.<span class="hljs-title">RehandshakeFailed</span> _, <span class="hljs-title">TransportState</span>.<span class="hljs-title">AwaitingDaemon</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L460"></a><span class="ln"> 460</span>              <span class="hljs-comment">// A failed handshake is retried like an unhealthy probe: one interval later, never in a tight loop.</span>
<a id="L461"></a><span class="ln"> 461</span>              <span class="hljs-title">Task</span>.<span class="hljs-title">Run</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span>(<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L462"></a><span class="ln"> 462</span>                task {
<a id="L463"></a><span class="ln"> 463</span>                  <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Task</span>.<span class="hljs-title">Delay</span>(io.<span class="hljs-title">ProbeInterval</span>)
<a id="L464"></a><span class="ln"> 464</span>                  post inbox <span class="hljs-title">Event</span>.<span class="hljs-title">Probe</span>
<a id="L465"></a><span class="ln"> 465</span>                })
<a id="L466"></a><span class="ln"> 466</span>              <span class="hljs-symbol">|&gt;</span> ignore
<a id="L467"></a><span class="ln"> 467</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L468"></a><span class="ln"> 468</span>            <span class="hljs-keyword">let</span> sessionId <span class="hljs-symbol">=</span>
<a id="L469"></a><span class="ln"> 469</span>              <span class="hljs-keyword">match</span> state&#39;.<span class="hljs-title">Transport</span> <span class="hljs-keyword">with</span>
<a id="L470"></a><span class="ln"> 470</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">TransportState</span>.<span class="hljs-title">Ready</span> sid <span class="hljs-symbol">-&gt;</span> sid
<a id="L471"></a><span class="ln"> 471</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">TransportState</span>.<span class="hljs-title">AwaitingDaemon</span> _
<a id="L472"></a><span class="ln"> 472</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">TransportState</span>.<span class="hljs-title">Rehandshaking</span> _
<a id="L473"></a><span class="ln"> 473</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">TransportState</span>.<span class="hljs-title">Closed</span>
<a id="L474"></a><span class="ln"> 474</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">TransportState</span>.<span class="hljs-title">Fatal</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L475"></a><span class="ln"> 475</span>            <span class="hljs-comment">// One `Task.Run` for the WHOLE batch, actions awaited in order —</span>
<a id="L476"></a><span class="ln"> 476</span>            <span class="hljs-comment">// never blocks the mailbox&#39;s own `inbox.Receive()` loop (this</span>
<a id="L477"></a><span class="ln"> 477</span>            <span class="hljs-comment">// Task.Run isn&#39;t awaited here), but WITHIN the batch, action N+1</span>
<a id="L478"></a><span class="ln"> 478</span>            <span class="hljs-comment">// now starts only once action N has actually finished, threading</span>
<a id="L479"></a><span class="ln"> 479</span>            <span class="hljs-comment">// a live-updated `currentSessionId` through every</span>
<a id="L480"></a><span class="ln"> 480</span>            <span class="hljs-comment">// `ForwardToDaemon` in it. Without this, `drain` releasing several</span>
<a id="L481"></a><span class="ln"> 481</span>            <span class="hljs-comment">// queued messages at once (initialize + notifications/initialized</span>
<a id="L482"></a><span class="ln"> 482</span>            <span class="hljs-comment">// + tools/list, all queued before the daemon answered — exactly</span>
<a id="L483"></a><span class="ln"> 483</span>            <span class="hljs-comment">// what Will&#39;s own pipe-everything-in-at-once repro produces) fired</span>
<a id="L484"></a><span class="ln"> 484</span>            <span class="hljs-comment">// them via independent, unordered `Task.Run` calls that ALL</span>
<a id="L485"></a><span class="ln"> 485</span>            <span class="hljs-comment">// captured the SAME stale (None) sessionId snapshot from this one</span>
<a id="L486"></a><span class="ln"> 486</span>            <span class="hljs-comment">// `decide` call, so every request after `initialize` still went</span>
<a id="L487"></a><span class="ln"> 487</span>            <span class="hljs-comment">// out with no session header — the session-id race one level up</span>
<a id="L488"></a><span class="ln"> 488</span>            <span class="hljs-comment">// from the single-message case `Io.Forward`&#39;s doc comment covers.</span>
<a id="L489"></a><span class="ln"> 489</span>            <span class="hljs-keyword">match</span> actions <span class="hljs-keyword">with</span>
<a id="L490"></a><span class="ln"> 490</span>            <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> ()
<a id="L491"></a><span class="ln"> 491</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L492"></a><span class="ln"> 492</span>              <span class="hljs-title">Task</span>.<span class="hljs-title">Run</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span>(<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L493"></a><span class="ln"> 493</span>                task {
<a id="L494"></a><span class="ln"> 494</span>                  <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> currentSessionId <span class="hljs-symbol">=</span> sessionId
<a id="L495"></a><span class="ln"> 495</span>                  <span class="hljs-keyword">for</span> action <span class="hljs-keyword">in</span> actions <span class="hljs-keyword">do</span>
<a id="L496"></a><span class="ln"> 496</span>                    <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> performAsync inbox currentSessionId (<span class="hljs-keyword">fun</span> sid <span class="hljs-symbol">-&gt;</span> currentSessionId <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Some</span> sid; post inbox (<span class="hljs-title">Event</span>.<span class="hljs-title">SessionIdCaptured</span> sid)) action
<a id="L497"></a><span class="ln"> 497</span>                })
<a id="L498"></a><span class="ln"> 498</span>              <span class="hljs-symbol">|&gt;</span> ignore
<a id="L499"></a><span class="ln"> 499</span>            <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> loop state&#39;
<a id="L500"></a><span class="ln"> 500</span>        }
<a id="L501"></a><span class="ln"> 501</span>        loop <span class="hljs-title">McpBridge</span>.initial)
<a id="L502"></a><span class="ln"> 502</span>  
<a id="L503"></a><span class="ln"> 503</span>    <span class="hljs-title">Task</span>.<span class="hljs-title">Run</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span>(<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> io.<span class="hljs-title">PumpStdin</span>(post mailbox)) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L504"></a><span class="ln"> 504</span>    post mailbox <span class="hljs-title">Event</span>.<span class="hljs-title">Probe</span>
<a id="L505"></a><span class="ln"> 505</span>    exitCode.<span class="hljs-title">Task</span>
<a id="L506"></a><span class="ln"> 506</span>  
<a id="L507"></a><span class="ln"> 507</span>  <span class="hljs-comment">/// The arguments that make a bridge the owner of the daemon it starts. The</span>
<a id="L508"></a><span class="ln"> 508</span>  <span class="hljs-comment">/// daemon&#39;s home port is shared: other agents connect to the same daemon, so</span>
<a id="L509"></a><span class="ln"> 509</span>  <span class="hljs-comment">/// its life must not hang on whichever client happened to start it. A daemon on</span>
<a id="L510"></a><span class="ln"> 510</span>  <span class="hljs-comment">/// any other port is refused unless it names an owner (or a ttl), so there the</span>
<a id="L511"></a><span class="ln"> 511</span>  <span class="hljs-comment">/// bridge is the owner and the daemon goes when its client does. This is the</span>
<a id="L512"></a><span class="ln"> 512</span>  <span class="hljs-comment">/// same split `decideCustomPortOwnership` makes on the daemon&#39;s side, and</span>
<a id="L513"></a><span class="ln"> 513</span>  <span class="hljs-comment">/// `homePort` is that same baseline — the configured port, so a port the user</span>
<a id="L514"></a><span class="ln"> 514</span>  <span class="hljs-comment">/// set in the Settings panel is home rather than somebody&#39;s temporary daemon.</span>
<a id="L515"></a><span class="ln"> 515</span>  <span class="hljs-keyword">let</span> ownerArguments (homePort<span class="hljs-symbol">:</span> int) (mcpPort<span class="hljs-symbol">:</span> int) (bridgePid<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L516"></a><span class="ln"> 516</span>    <span class="hljs-keyword">match</span> mcpPort <span class="hljs-symbol">=</span> homePort <span class="hljs-keyword">with</span>
<a id="L517"></a><span class="ln"> 517</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L518"></a><span class="ln"> 518</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-string">&quot;--owner-pid&quot;</span>; string bridgePid ]
<a id="L519"></a><span class="ln"> 519</span>  
<a id="L520"></a><span class="ln"> 520</span>  <span class="hljs-comment">/// The daemon-spawn IO edge: start it exactly the way plain `sagefs` does —</span>
<a id="L521"></a><span class="ln"> 521</span>  <span class="hljs-comment">/// same executable (or `dotnet SageFs.dll` under the muxer), same args, detached. We never wait on it and never tie</span>
<a id="L522"></a><span class="ln"> 522</span>  <span class="hljs-comment">/// its lifetime to ours unless we were asked for a port of our own (see</span>
<a id="L523"></a><span class="ln"> 523</span>  <span class="hljs-comment">/// `ownerArguments`). Its own stdout/stderr are redirected and drained to OUR</span>
<a id="L524"></a><span class="ln"> 524</span>  <span class="hljs-comment">/// stderr so nothing from it ever reaches our stdout, which is the protocol</span>
<a id="L525"></a><span class="ln"> 525</span>  <span class="hljs-comment">/// stream.</span>
<a id="L526"></a><span class="ln"> 526</span>  <span class="hljs-keyword">let</span> startDaemonProcess (mcpPort<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, string<span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L527"></a><span class="ln"> 527</span>    task {
<a id="L528"></a><span class="ln"> 528</span>      <span class="hljs-keyword">try</span>
<a id="L529"></a><span class="ln"> 529</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">McpBridge</span>.daemonSpawnCommand (<span class="hljs-title">McpBridge</span>.currentSpawnFacts ()) <span class="hljs-keyword">with</span>
<a id="L530"></a><span class="ln"> 530</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">McpBridge</span>.<span class="hljs-title">DaemonSpawn</span>.<span class="hljs-title">MuxerWithoutEntry</span> _ <span class="hljs-keyword">as</span> refused <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span> (<span class="hljs-title">McpBridge</span>.<span class="hljs-title">DaemonSpawn</span>.describe refused)
<a id="L531"></a><span class="ln"> 531</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">McpBridge</span>.<span class="hljs-title">DaemonSpawn</span>.<span class="hljs-title">Run</span> (exePath, leadingArgs) <span class="hljs-symbol">-&gt;</span>
<a id="L532"></a><span class="ln"> 532</span>        <span class="hljs-keyword">let</span> psi <span class="hljs-symbol">=</span>
<a id="L533"></a><span class="ln"> 533</span>          <span class="hljs-title">ProcessStartInfo</span>(
<a id="L534"></a><span class="ln"> 534</span>            exePath,
<a id="L535"></a><span class="ln"> 535</span>            <span class="hljs-title">WorkingDirectory</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">CurrentDirectory</span>,
<a id="L536"></a><span class="ln"> 536</span>            <span class="hljs-title">UseShellExecute</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>,
<a id="L537"></a><span class="ln"> 537</span>            <span class="hljs-title">RedirectStandardOutput</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>,
<a id="L538"></a><span class="ln"> 538</span>            <span class="hljs-title">RedirectStandardError</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>
<a id="L539"></a><span class="ln"> 539</span>          )
<a id="L540"></a><span class="ln"> 540</span>        <span class="hljs-comment">// The daemon inherits this process&#39;s environment, which holds only what a person set: it works out its own</span>
<a id="L541"></a><span class="ln"> 541</span>        <span class="hljs-comment">// settings snapshot and tier, from the same files. The credentials this bridge sends are the exception: the</span>
<a id="L542"></a><span class="ln"> 542</span>        <span class="hljs-comment">// daemon needs neither, and everything it starts would inherit them, down to the FSI host an eval runs in.</span>
<a id="L543"></a><span class="ln"> 543</span>        <span class="hljs-title">SageFs</span>.<span class="hljs-title">ProcessEnvironment</span>.removeCredentials psi
<a id="L544"></a><span class="ln"> 544</span>        <span class="hljs-comment">// Under the dotnet muxer the first argument is SageFs.dll (`McpBridge.daemonSpawnCommand`).</span>
<a id="L545"></a><span class="ln"> 545</span>        leadingArgs <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter psi.<span class="hljs-title">ArgumentList</span>.<span class="hljs-title">Add</span>
<a id="L546"></a><span class="ln"> 546</span>        psi.<span class="hljs-title">ArgumentList</span>.<span class="hljs-title">Add</span>(<span class="hljs-string">&quot;--mcp-port&quot;</span>)
<a id="L547"></a><span class="ln"> 547</span>        psi.<span class="hljs-title">ArgumentList</span>.<span class="hljs-title">Add</span>(string mcpPort)
<a id="L548"></a><span class="ln"> 548</span>        ownerArguments (<span class="hljs-title">DaemonPort</span>.configured ()) mcpPort (<span class="hljs-title">Process</span>.<span class="hljs-title">GetCurrentProcess</span>().<span class="hljs-title">Id</span>)
<a id="L549"></a><span class="ln"> 549</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter psi.<span class="hljs-title">ArgumentList</span>.<span class="hljs-title">Add</span>
<a id="L550"></a><span class="ln"> 550</span>        <span class="hljs-keyword">let</span> proc <span class="hljs-symbol">=</span> <span class="hljs-title">Process</span>.<span class="hljs-title">Start</span>(psi)
<a id="L551"></a><span class="ln"> 551</span>        proc.<span class="hljs-title">OutputDataReceived</span>.<span class="hljs-title">Add</span>(<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L552"></a><span class="ln"> 552</span>          <span class="hljs-keyword">match</span> e.<span class="hljs-title">Data</span> <span class="hljs-keyword">with</span>
<a id="L553"></a><span class="ln"> 553</span>          <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L554"></a><span class="ln"> 554</span>          <span class="hljs-symbol">|</span> line <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Log</span>.info <span class="hljs-string">&quot;[daemon] %s&quot;</span> line)
<a id="L555"></a><span class="ln"> 555</span>        proc.<span class="hljs-title">ErrorDataReceived</span>.<span class="hljs-title">Add</span>(<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L556"></a><span class="ln"> 556</span>          <span class="hljs-keyword">match</span> e.<span class="hljs-title">Data</span> <span class="hljs-keyword">with</span>
<a id="L557"></a><span class="ln"> 557</span>          <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L558"></a><span class="ln"> 558</span>          <span class="hljs-symbol">|</span> line <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[daemon] %s&quot;</span> line)
<a id="L559"></a><span class="ln"> 559</span>        proc.<span class="hljs-title">BeginOutputReadLine</span>()
<a id="L560"></a><span class="ln"> 560</span>        proc.<span class="hljs-title">BeginErrorReadLine</span>()
<a id="L561"></a><span class="ln"> 561</span>        <span class="hljs-keyword">return</span> <span class="hljs-title">Ok</span>()
<a id="L562"></a><span class="ln"> 562</span>      <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L563"></a><span class="ln"> 563</span>        <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span> ex.<span class="hljs-title">Message</span>
<a id="L564"></a><span class="ln"> 564</span>    }
<a id="L565"></a><span class="ln"> 565</span>  
<a id="L566"></a><span class="ln"> 566</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> mcpAccept <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;application/json, text/event-stream&quot;</span>
<a id="L567"></a><span class="ln"> 567</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> sessionIdHeader <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Mcp-Session-Id&quot;</span>
<a id="L568"></a><span class="ln"> 568</span>  
<a id="L569"></a><span class="ln"> 569</span>  <span class="hljs-comment">/// Split an SSE byte stream into the JSON payload of each event (&quot;data:&quot;</span>
<a id="L570"></a><span class="ln"> 570</span>  <span class="hljs-comment">/// lines joined by &quot;\n&quot;, per the SSE spec, flushed on the blank line that</span>
<a id="L571"></a><span class="ln"> 571</span>  <span class="hljs-comment">/// terminates an event) and hand each one to `onMessage`.</span>
<a id="L572"></a><span class="ln"> 572</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> <span class="hljs-keyword">private</span> drainSse (reader<span class="hljs-symbol">:</span> <span class="hljs-title">StreamReader</span>) (onMessage<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L573"></a><span class="ln"> 573</span>    task {
<a id="L574"></a><span class="ln"> 574</span>      <span class="hljs-keyword">let</span> dataLines <span class="hljs-symbol">=</span> <span class="hljs-title">ResizeArray</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span>()
<a id="L575"></a><span class="ln"> 575</span>      <span class="hljs-keyword">let</span> flush () <span class="hljs-symbol">=</span>
<a id="L576"></a><span class="ln"> 576</span>        <span class="hljs-keyword">match</span> dataLines.<span class="hljs-title">Count</span> <span class="hljs-keyword">with</span>
<a id="L577"></a><span class="ln"> 577</span>        <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L578"></a><span class="ln"> 578</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L579"></a><span class="ln"> 579</span>          onMessage (<span class="hljs-title">String</span>.<span class="hljs-title">Join</span>(<span class="hljs-string">&quot;\n&quot;</span>, dataLines))
<a id="L580"></a><span class="ln"> 580</span>          dataLines.<span class="hljs-title">Clear</span>()
<a id="L581"></a><span class="ln"> 581</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> finished <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L582"></a><span class="ln"> 582</span>      <span class="hljs-keyword">while</span> <span class="hljs-keyword">not</span> finished <span class="hljs-keyword">do</span>
<a id="L583"></a><span class="ln"> 583</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> line <span class="hljs-symbol">=</span> reader.<span class="hljs-title">ReadLineAsync</span>()
<a id="L584"></a><span class="ln"> 584</span>        <span class="hljs-keyword">match</span> line <span class="hljs-keyword">with</span>
<a id="L585"></a><span class="ln"> 585</span>        <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span>
<a id="L586"></a><span class="ln"> 586</span>          flush ()
<a id="L587"></a><span class="ln"> 587</span>          finished <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L588"></a><span class="ln"> 588</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> flush ()
<a id="L589"></a><span class="ln"> 589</span>        <span class="hljs-symbol">|</span> l <span class="hljs-keyword">when</span> l.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;data:&quot;</span>) <span class="hljs-symbol">-&gt;</span> dataLines.<span class="hljs-title">Add</span>(l.<span class="hljs-title">Substring</span>(<span class="hljs-number">5</span>).<span class="hljs-title">TrimStart</span>(&#39; &#39;))
<a id="L590"></a><span class="ln"> 590</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> () <span class="hljs-comment">// event:/id:/retry:/comment lines carry nothing this bridge needs</span>
<a id="L591"></a><span class="ln"> 591</span>    }
<a id="L592"></a><span class="ln"> 592</span>  
<a id="L593"></a><span class="ln"> 593</span>  <span class="hljs-comment">/// One POST&#39;s worth of work, without the healing policy: the raw text the</span>
<a id="L594"></a><span class="ln"> 594</span>  <span class="hljs-comment">/// daemon answered with, whether it was a success, and (on a success) whether</span>
<a id="L595"></a><span class="ln"> 595</span>  <span class="hljs-comment">/// it was already written to stdout. Kept separate from `forward` so the</span>
<a id="L596"></a><span class="ln"> 596</span>  <span class="hljs-comment">/// re-handshake retry below re-enters the IDENTICAL wire path rather than a</span>
<a id="L597"></a><span class="ln"> 597</span>  <span class="hljs-comment">/// hand-rolled second copy of it that could drift.</span>
<a id="L598"></a><span class="ln"> 598</span>  <span class="hljs-keyword">type</span> <span class="hljs-keyword">private</span> <span class="hljs-title">PostOutcome</span> <span class="hljs-symbol">=</span>
<a id="L599"></a><span class="ln"> 599</span>    <span class="hljs-comment">/// The daemon answered 2xx; the response has already been written to stdout.</span>
<a id="L600"></a><span class="ln"> 600</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Written</span>
<a id="L601"></a><span class="ln"> 601</span>    <span class="hljs-comment">/// The daemon answered non-2xx with this status and body, nothing written.</span>
<a id="L602"></a><span class="ln"> 602</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> <span class="hljs-keyword">of</span> statusCode<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> body<span class="hljs-symbol">:</span> string
<a id="L603"></a><span class="ln"> 603</span>  
<a id="L604"></a><span class="ln"> 604</span>  <span class="hljs-comment">/// POST one JSON-RPC message to the daemon&#39;s streamable-HTTP endpoint and</span>
<a id="L605"></a><span class="ln"> 605</span>  <span class="hljs-comment">/// write whatever it answers with to stdout — a single JSON object, or an</span>
<a id="L606"></a><span class="ln"> 606</span>  <span class="hljs-comment">/// SSE stream carrying one message or several before the daemon closes it.</span>
<a id="L607"></a><span class="ln"> 607</span>  <span class="hljs-comment">///</span>
<a id="L608"></a><span class="ln"> 608</span>  <span class="hljs-comment">/// `captureSessionId` is called the instant a new `Mcp-Session-Id` response</span>
<a id="L609"></a><span class="ln"> 609</span>  <span class="hljs-comment">/// header is read — BEFORE anything is written to stdout. That ordering is</span>
<a id="L610"></a><span class="ln"> 610</span>  <span class="hljs-comment">/// load-bearing (issue #138): the caller posts it straight to the bridge&#39;s</span>
<a id="L611"></a><span class="ln"> 611</span>  <span class="hljs-comment">/// mailbox, and the client cannot possibly produce its next stdin line</span>
<a id="L612"></a><span class="ln"> 612</span>  <span class="hljs-comment">/// before it has read the write that follows, so capturing first guarantees</span>
<a id="L613"></a><span class="ln"> 613</span>  <span class="hljs-comment">/// the mailbox sees the session id ahead of the request it provokes. Capture</span>
<a id="L614"></a><span class="ln"> 614</span>  <span class="hljs-comment">/// after the write (a prior version of this function) makes that ordering a</span>
<a id="L615"></a><span class="ln"> 615</span>  <span class="hljs-comment">/// coin flip instead of a guarantee.</span>
<a id="L616"></a><span class="ln"> 616</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> postOnce
<a id="L617"></a><span class="ln"> 617</span>    (client<span class="hljs-symbol">:</span> <span class="hljs-title">HttpClient</span>)
<a id="L618"></a><span class="ln"> 618</span>    (port<span class="hljs-symbol">:</span> int)
<a id="L619"></a><span class="ln"> 619</span>    (emit<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit)
<a id="L620"></a><span class="ln"> 620</span>    (captureSessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit)
<a id="L621"></a><span class="ln"> 621</span>    (sessionId<span class="hljs-symbol">:</span> string option)
<a id="L622"></a><span class="ln"> 622</span>    (msg<span class="hljs-symbol">:</span> <span class="hljs-title">RpcMessage</span>)
<a id="L623"></a><span class="ln"> 623</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">PostOutcome</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L624"></a><span class="ln"> 624</span>    task {
<a id="L625"></a><span class="ln"> 625</span>      <span class="hljs-keyword">use</span> content <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">StringContent</span>(rawOf msg, <span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>, <span class="hljs-string">&quot;application/json&quot;</span>)
<a id="L626"></a><span class="ln"> 626</span>      <span class="hljs-keyword">use</span> req <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">HttpRequestMessage</span>(<span class="hljs-title">HttpMethod</span>.<span class="hljs-title">Post</span>, sprintf <span class="hljs-string">&quot;http://localhost:%d/&quot;</span> port, <span class="hljs-title">Content</span> <span class="hljs-symbol">=</span> content)
<a id="L627"></a><span class="ln"> 627</span>      req.<span class="hljs-title">Headers</span>.<span class="hljs-title">Accept</span>.<span class="hljs-title">ParseAdd</span>(<span class="hljs-string">&quot;application/json&quot;</span>)
<a id="L628"></a><span class="ln"> 628</span>      req.<span class="hljs-title">Headers</span>.<span class="hljs-title">Accept</span>.<span class="hljs-title">ParseAdd</span>(<span class="hljs-string">&quot;text/event-stream&quot;</span>)
<a id="L629"></a><span class="ln"> 629</span>      <span class="hljs-keyword">match</span> sessionId <span class="hljs-keyword">with</span>
<a id="L630"></a><span class="ln"> 630</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span> req.<span class="hljs-title">Headers</span>.<span class="hljs-title">Add</span>(sessionIdHeader, sid)
<a id="L631"></a><span class="ln"> 631</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L632"></a><span class="ln"> 632</span>      <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> resp <span class="hljs-symbol">=</span> client.<span class="hljs-title">SendAsync</span>(req, <span class="hljs-title">HttpCompletionOption</span>.<span class="hljs-title">ResponseHeadersRead</span>)
<a id="L633"></a><span class="ln"> 633</span>      <span class="hljs-comment">// Capture BEFORE any stdout write below — see this function&#39;s doc</span>
<a id="L634"></a><span class="ln"> 634</span>      <span class="hljs-comment">// comment and `Io.Forward`&#39;s.</span>
<a id="L635"></a><span class="ln"> 635</span>      <span class="hljs-keyword">match</span> resp.<span class="hljs-title">Headers</span>.<span class="hljs-title">TryGetValues</span>(sessionIdHeader) <span class="hljs-keyword">with</span>
<a id="L636"></a><span class="ln"> 636</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, values <span class="hljs-symbol">-&gt;</span>
<a id="L637"></a><span class="ln"> 637</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Seq</span>.tryHead values <span class="hljs-keyword">with</span>
<a id="L638"></a><span class="ln"> 638</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-keyword">when</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">&lt;&gt;</span> sessionId <span class="hljs-symbol">-&gt;</span> captureSessionId sid
<a id="L639"></a><span class="ln"> 639</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L640"></a><span class="ln"> 640</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L641"></a><span class="ln"> 641</span>      <span class="hljs-keyword">match</span> resp.<span class="hljs-title">IsSuccessStatusCode</span> <span class="hljs-keyword">with</span>
<a id="L642"></a><span class="ln"> 642</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L643"></a><span class="ln"> 643</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> body <span class="hljs-symbol">=</span> resp.<span class="hljs-title">Content</span>.<span class="hljs-title">ReadAsStringAsync</span>()
<a id="L644"></a><span class="ln"> 644</span>        <span class="hljs-keyword">return</span> <span class="hljs-title">Answered</span>(int resp.<span class="hljs-title">StatusCode</span>, body)
<a id="L645"></a><span class="ln"> 645</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L646"></a><span class="ln"> 646</span>        <span class="hljs-keyword">let</span> mediaType <span class="hljs-symbol">=</span> resp.<span class="hljs-title">Content</span>.<span class="hljs-title">Headers</span>.<span class="hljs-title">ContentType</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.ofObj <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> ct <span class="hljs-symbol">-&gt;</span> ct.<span class="hljs-title">MediaType</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span>
<a id="L647"></a><span class="ln"> 647</span>        <span class="hljs-keyword">match</span> mediaType <span class="hljs-keyword">with</span>
<a id="L648"></a><span class="ln"> 648</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;text/event-stream&quot;</span> <span class="hljs-symbol">-&gt;</span>
<a id="L649"></a><span class="ln"> 649</span>          <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> stream <span class="hljs-symbol">=</span> resp.<span class="hljs-title">Content</span>.<span class="hljs-title">ReadAsStreamAsync</span>()
<a id="L650"></a><span class="ln"> 650</span>          <span class="hljs-keyword">use</span> reader <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">StreamReader</span>(stream)
<a id="L651"></a><span class="ln"> 651</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> drainSse reader emit
<a id="L652"></a><span class="ln"> 652</span>          <span class="hljs-keyword">return</span> <span class="hljs-title">Written</span>
<a id="L653"></a><span class="ln"> 653</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L654"></a><span class="ln"> 654</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> body <span class="hljs-symbol">=</span> resp.<span class="hljs-title">Content</span>.<span class="hljs-title">ReadAsStringAsync</span>()
<a id="L655"></a><span class="ln"> 655</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> body <span class="hljs-keyword">with</span>
<a id="L656"></a><span class="ln"> 656</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> () <span class="hljs-comment">// 202 Accepted for a notification/response the client sent — nothing to write</span>
<a id="L657"></a><span class="ln"> 657</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> emit (body.<span class="hljs-title">Trim</span>())
<a id="L658"></a><span class="ln"> 658</span>          <span class="hljs-keyword">return</span> <span class="hljs-title">Written</span>
<a id="L659"></a><span class="ln"> 659</span>    }
<a id="L660"></a><span class="ln"> 660</span>  
<a id="L661"></a><span class="ln"> 661</span>  <span class="hljs-comment">/// Run the bridge&#39;s own handshake against the daemon: the client&#39;s `initialize` parameters (or the empty</span>
<a id="L662"></a><span class="ln"> 662</span>  <span class="hljs-comment">/// declaration when none was seen), nothing written to stdout, and the id the daemon minted for it, if it</span>
<a id="L663"></a><span class="ln"> 663</span>  <span class="hljs-comment">/// answered with one. Shared by the heal inside `forward` and by the re-handshake after a daemon upgrade, so</span>
<a id="L664"></a><span class="ln"> 664</span>  <span class="hljs-comment">/// both mint a session the same way.</span>
<a id="L665"></a><span class="ln"> 665</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> mintSession (client<span class="hljs-symbol">:</span> <span class="hljs-title">HttpClient</span>) (port<span class="hljs-symbol">:</span> int) (heldInitializeParams<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string option<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L666"></a><span class="ln"> 666</span>    task {
<a id="L667"></a><span class="ln"> 667</span>      <span class="hljs-keyword">use</span> content <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">StringContent</span>(reHandshakeBodyFor heldInitializeParams, <span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>, <span class="hljs-string">&quot;application/json&quot;</span>)
<a id="L668"></a><span class="ln"> 668</span>      <span class="hljs-keyword">use</span> req <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">HttpRequestMessage</span>(<span class="hljs-title">HttpMethod</span>.<span class="hljs-title">Post</span>, sprintf <span class="hljs-string">&quot;http://localhost:%d/&quot;</span> port, <span class="hljs-title">Content</span> <span class="hljs-symbol">=</span> content)
<a id="L669"></a><span class="ln"> 669</span>      req.<span class="hljs-title">Headers</span>.<span class="hljs-title">Accept</span>.<span class="hljs-title">ParseAdd</span>(<span class="hljs-string">&quot;application/json&quot;</span>)
<a id="L670"></a><span class="ln"> 670</span>      req.<span class="hljs-title">Headers</span>.<span class="hljs-title">Accept</span>.<span class="hljs-title">ParseAdd</span>(<span class="hljs-string">&quot;text/event-stream&quot;</span>)
<a id="L671"></a><span class="ln"> 671</span>      <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> resp <span class="hljs-symbol">=</span> client.<span class="hljs-title">SendAsync</span>(req, <span class="hljs-title">HttpCompletionOption</span>.<span class="hljs-title">ResponseHeadersRead</span>)
<a id="L672"></a><span class="ln"> 672</span>      <span class="hljs-keyword">return</span>
<a id="L673"></a><span class="ln"> 673</span>        <span class="hljs-keyword">match</span> resp.<span class="hljs-title">IsSuccessStatusCode</span>, resp.<span class="hljs-title">Headers</span>.<span class="hljs-title">TryGetValues</span>(sessionIdHeader) <span class="hljs-keyword">with</span>
<a id="L674"></a><span class="ln"> 674</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, (<span class="hljs-literal">true</span>, values) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Seq</span>.tryHead values
<a id="L675"></a><span class="ln"> 675</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L676"></a><span class="ln"> 676</span>    }
<a id="L677"></a><span class="ln"> 677</span>  
<a id="L678"></a><span class="ln"> 678</span>  <span class="hljs-comment">/// The daemon behind this bridge is back: reopen the session it already holds when the SAME process is</span>
<a id="L679"></a><span class="ln"> 679</span>  <span class="hljs-comment">/// answering (a transient failure dropped the connection, not the daemon), or mint one when the process is</span>
<a id="L680"></a><span class="ln"> 680</span>  <span class="hljs-comment">/// new (an upgrade stopped it, installed, and started again). Either way the id goes to `captureSessionId`</span>
<a id="L681"></a><span class="ln"> 681</span>  <span class="hljs-comment">/// with the client&#39;s own declaration behind it. An `Error` says what the daemon answered</span>
<a id="L682"></a><span class="ln"> 682</span>  <span class="hljs-comment">/// instead, and `run` turns it into `Event.RehandshakeFailed`, which answers the messages that waited for the</span>
<a id="L683"></a><span class="ln"> 683</span>  <span class="hljs-comment">/// session. A thrown exception reaches `run`&#39;s own handler and ends the same way.</span>
<a id="L684"></a><span class="ln"> 684</span>  <span class="hljs-keyword">let</span> rehandshake
<a id="L685"></a><span class="ln"> 685</span>    (gate<span class="hljs-symbol">:</span> <span class="hljs-title">HealGate</span>)
<a id="L686"></a><span class="ln"> 686</span>    (client<span class="hljs-symbol">:</span> <span class="hljs-title">HttpClient</span>)
<a id="L687"></a><span class="ln"> 687</span>    (port<span class="hljs-symbol">:</span> int)
<a id="L688"></a><span class="ln"> 688</span>    (held<span class="hljs-symbol">:</span> <span class="hljs-title">HeldSession</span>)
<a id="L689"></a><span class="ln"> 689</span>    (captureSessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit)
<a id="L690"></a><span class="ln"> 690</span>    (heldInitializeParams<span class="hljs-symbol">:</span> string option)
<a id="L691"></a><span class="ln"> 691</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, string<span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L692"></a><span class="ln"> 692</span>    task {
<a id="L693"></a><span class="ln"> 693</span>      <span class="hljs-keyword">let</span> answer <span class="hljs-symbol">=</span>
<a id="L694"></a><span class="ln"> 694</span>        <span class="hljs-comment">// The gate, not this id, decides what may be reused: `Reconnect` hands back its newest id under a</span>
<a id="L695"></a><span class="ln"> 695</span>        <span class="hljs-comment">// positively identified incarnation (the bridge may already hold a newer one than this caller did),</span>
<a id="L696"></a><span class="ln"> 696</span>        <span class="hljs-comment">// and `Heal` mints when the bridge never held one. `held` only picks between the two rules.</span>
<a id="L697"></a><span class="ln"> 697</span>        <span class="hljs-keyword">match</span> held <span class="hljs-keyword">with</span>
<a id="L698"></a><span class="ln"> 698</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HeldSession</span>.<span class="hljs-title">Id</span> _ <span class="hljs-symbol">-&gt;</span> gate.<span class="hljs-title">Reconnect</span>(<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> mintSession client port heldInitializeParams)
<a id="L699"></a><span class="ln"> 699</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HeldSession</span>.<span class="hljs-title">Never</span> <span class="hljs-symbol">-&gt;</span> gate.<span class="hljs-title">Heal</span>(<span class="hljs-title">None</span>, <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> mintSession client port heldInitializeParams)
<a id="L700"></a><span class="ln"> 700</span>      <span class="hljs-keyword">match</span><span class="hljs-symbol">!</span> answer <span class="hljs-keyword">with</span>
<a id="L701"></a><span class="ln"> 701</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> fresh <span class="hljs-symbol">-&gt;</span>
<a id="L702"></a><span class="ln"> 702</span>        captureSessionId fresh
<a id="L703"></a><span class="ln"> 703</span>        <span class="hljs-keyword">return</span> <span class="hljs-title">Ok</span>()
<a id="L704"></a><span class="ln"> 704</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;the daemon did not answer the re-handshake with a session id&quot;</span>
<a id="L705"></a><span class="ln"> 705</span>    }
<a id="L706"></a><span class="ln"> 706</span>  
<a id="L707"></a><span class="ln"> 707</span>  <span class="hljs-comment">/// POST one JSON-RPC message to the daemon&#39;s streamable-HTTP endpoint and</span>
<a id="L708"></a><span class="ln"> 708</span>  <span class="hljs-comment">/// write whatever it answers with to stdout — a single JSON object, or an</span>
<a id="L709"></a><span class="ln"> 709</span>  <span class="hljs-comment">/// SSE stream carrying one message or several before the daemon closes it.</span>
<a id="L710"></a><span class="ln"> 710</span>  <span class="hljs-comment">///</span>
<a id="L711"></a><span class="ln"> 711</span>  <span class="hljs-comment">/// `captureSessionId` is called the instant a new `Mcp-Session-Id` response</span>
<a id="L712"></a><span class="ln"> 712</span>  <span class="hljs-comment">/// header is read — BEFORE anything is written to stdout. That ordering is</span>
<a id="L713"></a><span class="ln"> 713</span>  <span class="hljs-comment">/// load-bearing (issue #138): the caller posts it straight to the bridge&#39;s</span>
<a id="L714"></a><span class="ln"> 714</span>  <span class="hljs-comment">/// mailbox, and the client cannot possibly produce its next stdin line</span>
<a id="L715"></a><span class="ln"> 715</span>  <span class="hljs-comment">/// before it has read the write that follows, so capturing first guarantees</span>
<a id="L716"></a><span class="ln"> 716</span>  <span class="hljs-comment">/// the mailbox sees the session id ahead of the request it provokes. Capture</span>
<a id="L717"></a><span class="ln"> 717</span>  <span class="hljs-comment">/// after the write (a prior version of this function) makes that ordering a</span>
<a id="L718"></a><span class="ln"> 718</span>  <span class="hljs-comment">/// coin flip instead of a guarantee.</span>
<a id="L719"></a><span class="ln"> 719</span>  <span class="hljs-comment">///</span>
<a id="L720"></a><span class="ln"> 720</span>  <span class="hljs-comment">/// SELF-HEAL. The MCP session lives in the DAEMON&#39;S MEMORY, so any daemon</span>
<a id="L721"></a><span class="ln"> 721</span>  <span class="hljs-comment">/// restart (`install-local --force` does it on purpose) destroys it and turns</span>
<a id="L722"></a><span class="ln"> 722</span>  <span class="hljs-comment">/// the id the client is still holding into a 404 &quot;Session not found&quot;. Before</span>
<a id="L723"></a><span class="ln"> 723</span>  <span class="hljs-comment">/// this, that 404 became a `Rejected` and the held id was NEVER cleared, so</span>
<a id="L724"></a><span class="ln"> 724</span>  <span class="hljs-comment">/// every later request failed identically for the life of the client process</span>
<a id="L725"></a><span class="ln"> 725</span>  <span class="hljs-comment">/// and only a human reloading the MCP server could fix it. Here, exactly that</span>
<a id="L726"></a><span class="ln"> 726</span>  <span class="hljs-comment">/// one answer clears the id, re-mints it with a handshake the daemon accepts</span>
<a id="L727"></a><span class="ln"> 727</span>  <span class="hljs-comment">/// (never surfaced to the client — it has already handshook), and RE-SENDS</span>
<a id="L728"></a><span class="ln"> 728</span>  <span class="hljs-comment">/// this same message under the new id. The client asked one question and is</span>
<a id="L729"></a><span class="ln"> 729</span>  <span class="hljs-comment">/// owed one answer, so the re-send is what makes this &quot;one call pays the</span>
<a id="L730"></a><span class="ln"> 730</span>  <span class="hljs-comment">/// cost&quot; rather than &quot;the next call, if the client is feeling lucky&quot;.</span>
<a id="L731"></a><span class="ln"> 731</span>  <span class="hljs-comment">///</span>
<a id="L732"></a><span class="ln"> 732</span>  <span class="hljs-comment">/// Nothing else retries. A 400 is the daemon&#39;s real answer about THIS request</span>
<a id="L733"></a><span class="ln"> 733</span>  <span class="hljs-comment">/// and reaches the client verbatim; a transport failure is not this</span>
<a id="L734"></a><span class="ln"> 734</span>  <span class="hljs-comment">/// function&#39;s business at all (it is `Unreachable`, which `decide` turns into</span>
<a id="L735"></a><span class="ln"> 735</span>  <span class="hljs-comment">/// a probe/`StartDaemon` cycle — see `Io.StartDaemon`). Only the narrow</span>
<a id="L736"></a><span class="ln"> 736</span>  <span class="hljs-comment">/// `isSessionInvalid` answer is healed, and only once.</span>
<a id="L737"></a><span class="ln"> 737</span>  <span class="hljs-comment">///</span>
<a id="L738"></a><span class="ln"> 738</span>  <span class="hljs-comment">/// `emit` is handed each JSON-RPC message the daemon answers with, one call per message. The stdio bridge passes</span>
<a id="L739"></a><span class="ln"> 739</span>  <span class="hljs-comment">/// its stdout writer, so the client reads them as they come; `sagefs call` passes a collector and reads the</span>
<a id="L740"></a><span class="ln"> 740</span>  <span class="hljs-comment">/// answer to the request it sent. Both get the capture-before-emit ordering and the heal, because both are this</span>
<a id="L741"></a><span class="ln"> 741</span>  <span class="hljs-comment">/// function.</span>
<a id="L742"></a><span class="ln"> 742</span>  <span class="hljs-keyword">let</span> forwardWith
<a id="L743"></a><span class="ln"> 743</span>    (gate<span class="hljs-symbol">:</span> <span class="hljs-title">HealGate</span>)
<a id="L744"></a><span class="ln"> 744</span>    (client<span class="hljs-symbol">:</span> <span class="hljs-title">HttpClient</span>)
<a id="L745"></a><span class="ln"> 745</span>    (port<span class="hljs-symbol">:</span> int)
<a id="L746"></a><span class="ln"> 746</span>    (emit<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit)
<a id="L747"></a><span class="ln"> 747</span>    (captureSessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit)
<a id="L748"></a><span class="ln"> 748</span>    (sessionId<span class="hljs-symbol">:</span> string option)
<a id="L749"></a><span class="ln"> 749</span>    (heldInitializeParams<span class="hljs-symbol">:</span> string option)
<a id="L750"></a><span class="ln"> 750</span>    (msg<span class="hljs-symbol">:</span> <span class="hljs-title">RpcMessage</span>)
<a id="L751"></a><span class="ln"> 751</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">ForwardError</span><span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L752"></a><span class="ln"> 752</span>    <span class="hljs-comment">// Whichever path mints an id (the client&#39;s own handshake, a heal, a re-handshake), the gate hears of it, so a heal</span>
<a id="L753"></a><span class="ln"> 753</span>    <span class="hljs-comment">// that finds a newer id than the one it was refused under takes that instead of minting another. The</span>
<a id="L754"></a><span class="ln"> 754</span>    <span class="hljs-comment">// incarnation is captured when the request starts: a response that arrives after a probe has observed a new</span>
<a id="L755"></a><span class="ln"> 755</span>    <span class="hljs-comment">// daemon belongs to the old one and must not become reusable there.</span>
<a id="L756"></a><span class="ln"> 756</span>    <span class="hljs-keyword">let</span> operationIncarnation <span class="hljs-symbol">=</span> gate.<span class="hljs-title">CurrentIncarnation</span>
<a id="L757"></a><span class="ln"> 757</span>    <span class="hljs-keyword">let</span> captureSessionId (sessionId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L758"></a><span class="ln"> 758</span>      gate.<span class="hljs-title">NoteFrom</span>(operationIncarnation, sessionId)
<a id="L759"></a><span class="ln"> 759</span>      captureSessionId sessionId
<a id="L760"></a><span class="ln"> 760</span>    task {
<a id="L761"></a><span class="ln"> 761</span>      <span class="hljs-keyword">try</span>
<a id="L762"></a><span class="ln"> 762</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> outcome <span class="hljs-symbol">=</span> postOnce client port emit captureSessionId sessionId msg
<a id="L763"></a><span class="ln"> 763</span>        <span class="hljs-keyword">match</span> outcome <span class="hljs-keyword">with</span>
<a id="L764"></a><span class="ln"> 764</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Written</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Ok</span>()
<a id="L765"></a><span class="ln"> 765</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span>(statusCode, body) <span class="hljs-symbol">-&gt;</span>
<a id="L766"></a><span class="ln"> 766</span>          <span class="hljs-keyword">match</span> sessionId, isSessionInvalid statusCode body <span class="hljs-keyword">with</span>
<a id="L767"></a><span class="ln"> 767</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> stale, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L768"></a><span class="ln"> 768</span>            <span class="hljs-comment">// The held id is stale. Clear it, mint a replacement, and re-send.</span>
<a id="L769"></a><span class="ln"> 769</span>            <span class="hljs-comment">// The handshake is the BRIDGE&#39;s own: it is never written to stdout,</span>
<a id="L770"></a><span class="ln"> 770</span>            <span class="hljs-comment">// because the client already completed one and must not be handed a</span>
<a id="L771"></a><span class="ln"> 771</span>            <span class="hljs-comment">// second `initialize` result it did not ask for. Its params are the</span>
<a id="L772"></a><span class="ln"> 772</span>            <span class="hljs-comment">// client&#39;s, though, or the new session starts with fewer rights than</span>
<a id="L773"></a><span class="ln"> 773</span>            <span class="hljs-comment">// the client declared and nothing says so.</span>
<a id="L774"></a><span class="ln"> 774</span>            <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[mcp-stdio] daemon no longer knows session %A (it restarted); re-running the handshake and re-sending this request&quot;</span> sessionId
<a id="L775"></a><span class="ln"> 775</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> freshSid <span class="hljs-symbol">=</span> gate.<span class="hljs-title">Heal</span>(<span class="hljs-title">Some</span> stale, <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> mintSession client port heldInitializeParams)
<a id="L776"></a><span class="ln"> 776</span>            <span class="hljs-keyword">match</span> freshSid <span class="hljs-keyword">with</span>
<a id="L777"></a><span class="ln"> 777</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> fresh <span class="hljs-symbol">-&gt;</span>
<a id="L778"></a><span class="ln"> 778</span>              <span class="hljs-comment">// Captured before the re-send below, and before anything that</span>
<a id="L779"></a><span class="ln"> 779</span>              <span class="hljs-comment">// could write to stdout — the same #138 ordering, unchanged.</span>
<a id="L780"></a><span class="ln"> 780</span>              captureSessionId fresh
<a id="L781"></a><span class="ln"> 781</span>              <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> retry <span class="hljs-symbol">=</span> postOnce client port emit captureSessionId (<span class="hljs-title">Some</span> fresh) msg
<a id="L782"></a><span class="ln"> 782</span>              <span class="hljs-keyword">match</span> retry <span class="hljs-keyword">with</span>
<a id="L783"></a><span class="ln"> 783</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Written</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Ok</span>()
<a id="L784"></a><span class="ln"> 784</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span>(code, retryBody) <span class="hljs-symbol">-&gt;</span>
<a id="L785"></a><span class="ln"> 785</span>                <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ForwardError</span>.<span class="hljs-title">Rejected</span>(sprintf <span class="hljs-string">&quot;the daemon still rejected this request (HTTP %d) after the session was replaced: %s — run &#39;sagefs check&#39; and quote this answer if it keeps happening&quot;</span> code retryBody))
<a id="L786"></a><span class="ln"> 786</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L787"></a><span class="ln"> 787</span>              <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ForwardError</span>.<span class="hljs-title">SessionInvalid</span> <span class="hljs-string">&quot;the daemon did not answer the re-handshake with a fresh session id; run &#39;sagefs check&#39; to see what the daemon is doing&quot;</span>)
<a id="L788"></a><span class="ln"> 788</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L789"></a><span class="ln"> 789</span>            <span class="hljs-keyword">let</span> nextStep <span class="hljs-symbol">=</span>
<a id="L790"></a><span class="ln"> 790</span>              <span class="hljs-keyword">if</span> isMissingSessionHeader statusCode body <span class="hljs-keyword">then</span>
<a id="L791"></a><span class="ln"> 791</span>                <span class="hljs-string">&quot;send your own `initialize` first — the daemon accepts no request before a session exists&quot;</span>
<a id="L792"></a><span class="ln"> 792</span>              <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;run &#39;sagefs check&#39; if the daemon itself looks unhealthy&quot;</span>
<a id="L793"></a><span class="ln"> 793</span>            <span class="hljs-keyword">return</span>
<a id="L794"></a><span class="ln"> 794</span>              <span class="hljs-title">Error</span>(
<a id="L795"></a><span class="ln"> 795</span>                <span class="hljs-title">ForwardError</span>.<span class="hljs-title">Rejected</span>(
<a id="L796"></a><span class="ln"> 796</span>                  sprintf <span class="hljs-string">&quot;the daemon rejected this request (HTTP %d): %s — it reached the daemon and came back refused; %s&quot;</span> statusCode body nextStep
<a id="L797"></a><span class="ln"> 797</span>                )
<a id="L798"></a><span class="ln"> 798</span>              )
<a id="L799"></a><span class="ln"> 799</span>      <span class="hljs-keyword">with</span>
<a id="L800"></a><span class="ln"> 800</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">TaskCanceledException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-keyword">when</span> (ex.<span class="hljs-title">InnerException</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">TimeoutException</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L801"></a><span class="ln"> 801</span>        <span class="hljs-comment">// `HttpClient.Timeout` ran out: the daemon did not answer within this client&#39;s own deadline. Nothing says</span>
<a id="L802"></a><span class="ln"> 802</span>        <span class="hljs-comment">// it is gone.</span>
<a id="L803"></a><span class="ln"> 803</span>        <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ForwardError</span>.<span class="hljs-title">TimedOut</span>(sprintf <span class="hljs-string">&quot;no answer within %gs; the daemon may still be working on it — ask again, and run &#39;sagefs check&#39; if it never answers&quot;</span> client.<span class="hljs-title">Timeout</span>.<span class="hljs-title">TotalSeconds</span>))
<a id="L804"></a><span class="ln"> 804</span>      <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ForwardError</span>.<span class="hljs-title">Unreachable</span> ex.<span class="hljs-title">Message</span>)
<a id="L805"></a><span class="ln"> 805</span>    }
<a id="L806"></a><span class="ln"> 806</span>  
<a id="L807"></a><span class="ln"> 807</span>  <span class="hljs-comment">/// `forwardWith` for a caller that has no other request in flight to share a heal with (`sagefs call`).</span>
<a id="L808"></a><span class="ln"> 808</span>  <span class="hljs-keyword">let</span> forward
<a id="L809"></a><span class="ln"> 809</span>    (client<span class="hljs-symbol">:</span> <span class="hljs-title">HttpClient</span>)
<a id="L810"></a><span class="ln"> 810</span>    (port<span class="hljs-symbol">:</span> int)
<a id="L811"></a><span class="ln"> 811</span>    (emit<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit)
<a id="L812"></a><span class="ln"> 812</span>    (captureSessionId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit)
<a id="L813"></a><span class="ln"> 813</span>    (sessionId<span class="hljs-symbol">:</span> string option)
<a id="L814"></a><span class="ln"> 814</span>    (heldInitializeParams<span class="hljs-symbol">:</span> string option)
<a id="L815"></a><span class="ln"> 815</span>    (msg<span class="hljs-symbol">:</span> <span class="hljs-title">RpcMessage</span>)
<a id="L816"></a><span class="ln"> 816</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">ForwardError</span><span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L817"></a><span class="ln"> 817</span>    forwardWith (<span class="hljs-title">HealGate</span>()) client port emit captureSessionId sessionId heldInitializeParams msg
<a id="L818"></a><span class="ln"> 818</span>  
<a id="L819"></a><span class="ln"> 819</span>  <span class="hljs-comment">/// The long-lived GET stream for server-initiated messages (notifications,</span>
<a id="L820"></a><span class="ln"> 820</span>  <span class="hljs-comment">/// server-to-client requests) not tied to any one POST. Runs until it</span>
<a id="L821"></a><span class="ln"> 821</span>  <span class="hljs-comment">/// errors or the process exits; an error here means the daemon died or</span>
<a id="L822"></a><span class="ln"> 822</span>  <span class="hljs-comment">/// dropped the connection mid-session, so the caller feeds it back as</span>
<a id="L823"></a><span class="ln"> 823</span>  <span class="hljs-comment">/// `Event.HttpFailed`.</span>
<a id="L824"></a><span class="ln"> 824</span>  <span class="hljs-keyword">let</span> openServerStream
<a id="L825"></a><span class="ln"> 825</span>    (client<span class="hljs-symbol">:</span> <span class="hljs-title">HttpClient</span>)
<a id="L826"></a><span class="ln"> 826</span>    (port<span class="hljs-symbol">:</span> int)
<a id="L827"></a><span class="ln"> 827</span>    (stdout<span class="hljs-symbol">:</span> <span class="hljs-title">StdoutWriter</span>)
<a id="L828"></a><span class="ln"> 828</span>    (sessionId<span class="hljs-symbol">:</span> string)
<a id="L829"></a><span class="ln"> 829</span>    (cancel<span class="hljs-symbol">:</span> <span class="hljs-title">CancellationToken</span>)
<a id="L830"></a><span class="ln"> 830</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, string<span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L831"></a><span class="ln"> 831</span>    task {
<a id="L832"></a><span class="ln"> 832</span>      <span class="hljs-keyword">try</span>
<a id="L833"></a><span class="ln"> 833</span>        <span class="hljs-keyword">use</span> req <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">HttpRequestMessage</span>(<span class="hljs-title">HttpMethod</span>.<span class="hljs-title">Get</span>, sprintf <span class="hljs-string">&quot;http://localhost:%d/&quot;</span> port)
<a id="L834"></a><span class="ln"> 834</span>        req.<span class="hljs-title">Headers</span>.<span class="hljs-title">Accept</span>.<span class="hljs-title">ParseAdd</span>(<span class="hljs-string">&quot;text/event-stream&quot;</span>)
<a id="L835"></a><span class="ln"> 835</span>        req.<span class="hljs-title">Headers</span>.<span class="hljs-title">Add</span>(sessionIdHeader, sessionId)
<a id="L836"></a><span class="ln"> 836</span>        <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> resp <span class="hljs-symbol">=</span> client.<span class="hljs-title">SendAsync</span>(req, <span class="hljs-title">HttpCompletionOption</span>.<span class="hljs-title">ResponseHeadersRead</span>, cancel)
<a id="L837"></a><span class="ln"> 837</span>        <span class="hljs-comment">// A read parked on a quiet stream does not see the token, so the response is closed when it is cancelled.</span>
<a id="L838"></a><span class="ln"> 838</span>        <span class="hljs-keyword">use</span> _closeOnCancel <span class="hljs-symbol">=</span> cancel.<span class="hljs-title">Register</span>(<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> resp.<span class="hljs-title">Dispose</span>())
<a id="L839"></a><span class="ln"> 839</span>        <span class="hljs-keyword">match</span> resp.<span class="hljs-title">IsSuccessStatusCode</span> <span class="hljs-keyword">with</span>
<a id="L840"></a><span class="ln"> 840</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L841"></a><span class="ln"> 841</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> body <span class="hljs-symbol">=</span> resp.<span class="hljs-title">Content</span>.<span class="hljs-title">ReadAsStringAsync</span>()
<a id="L842"></a><span class="ln"> 842</span>          <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span>(sprintf <span class="hljs-string">&quot;server stream answered %d: %s&quot;</span> (int resp.<span class="hljs-title">StatusCode</span>) body)
<a id="L843"></a><span class="ln"> 843</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L844"></a><span class="ln"> 844</span>          <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> stream <span class="hljs-symbol">=</span> resp.<span class="hljs-title">Content</span>.<span class="hljs-title">ReadAsStreamAsync</span>()
<a id="L845"></a><span class="ln"> 845</span>          <span class="hljs-keyword">use</span> reader <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">StreamReader</span>(stream)
<a id="L846"></a><span class="ln"> 846</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> drainSse reader stdout.<span class="hljs-title">WriteLine</span>
<a id="L847"></a><span class="ln"> 847</span>          <span class="hljs-comment">// A normal close of a supposedly-forever stream, mid-session, is</span>
<a id="L848"></a><span class="ln"> 848</span>          <span class="hljs-comment">// exactly the &quot;daemon died&quot; scenario.</span>
<a id="L849"></a><span class="ln"> 849</span>          <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;server stream closed&quot;</span>
<a id="L850"></a><span class="ln"> 850</span>      <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L851"></a><span class="ln"> 851</span>        <span class="hljs-keyword">match</span> cancel.<span class="hljs-title">IsCancellationRequested</span> <span class="hljs-keyword">with</span>
<a id="L852"></a><span class="ln"> 852</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;the stream was replaced by a newer session&#39;s&quot;</span>
<a id="L853"></a><span class="ln"> 853</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span> ex.<span class="hljs-title">Message</span>
<a id="L854"></a><span class="ln"> 854</span>    }
<a id="L855"></a><span class="ln"> 855</span>  
<a id="L856"></a><span class="ln"> 856</span>  <span class="hljs-keyword">let</span> terminateSession (client<span class="hljs-symbol">:</span> <span class="hljs-title">HttpClient</span>) (port<span class="hljs-symbol">:</span> int) (sessionId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L857"></a><span class="ln"> 857</span>    task {
<a id="L858"></a><span class="ln"> 858</span>      <span class="hljs-keyword">try</span>
<a id="L859"></a><span class="ln"> 859</span>        <span class="hljs-keyword">use</span> req <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">HttpRequestMessage</span>(<span class="hljs-title">HttpMethod</span>.<span class="hljs-title">Delete</span>, sprintf <span class="hljs-string">&quot;http://localhost:%d/&quot;</span> port)
<a id="L860"></a><span class="ln"> 860</span>        req.<span class="hljs-title">Headers</span>.<span class="hljs-title">Add</span>(sessionIdHeader, sessionId)
<a id="L861"></a><span class="ln"> 861</span>        <span class="hljs-keyword">use</span><span class="hljs-symbol">!</span> _resp <span class="hljs-symbol">=</span> client.<span class="hljs-title">SendAsync</span>(req)
<a id="L862"></a><span class="ln"> 862</span>        ()
<a id="L863"></a><span class="ln"> 863</span>      <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L864"></a><span class="ln"> 864</span>        <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[mcp-stdio] session termination request failed: %s&quot;</span> ex.<span class="hljs-title">Message</span>
<a id="L865"></a><span class="ln"> 865</span>    }
<a id="L866"></a><span class="ln"> 866</span>  
<a id="L867"></a><span class="ln"> 867</span>  <span class="hljs-comment">/// Read stdin line by line and post each message as an `Event.StdinLine`, then</span>
<a id="L868"></a><span class="ln"> 868</span>  <span class="hljs-comment">/// `Event.StdinClosed` on EOF. A blank line is not a message (JSON-RPC over</span>
<a id="L869"></a><span class="ln"> 869</span>  <span class="hljs-comment">/// stdio never sends one), so alone it is skipped; inside an unfinished line it is</span>
<a id="L870"></a><span class="ln"> 870</span>  <span class="hljs-comment">/// kept, because a string that carries a literal newline may carry a blank one.</span>
<a id="L871"></a><span class="ln"> 871</span>  <span class="hljs-comment">/// `McpBridge.acceptLine` decides what each line completed (issue #164).</span>
<a id="L872"></a><span class="ln"> 872</span>  <span class="hljs-keyword">let</span> pumpStdin (post<span class="hljs-symbol">:</span> <span class="hljs-title">Event</span> <span class="hljs-symbol">-&gt;</span> unit) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L873"></a><span class="ln"> 873</span>    task {
<a id="L874"></a><span class="ln"> 874</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> finished <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L875"></a><span class="ln"> 875</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> state <span class="hljs-symbol">=</span> <span class="hljs-title">LineState</span>.<span class="hljs-title">Idle</span>
<a id="L876"></a><span class="ln"> 876</span>      <span class="hljs-keyword">while</span> <span class="hljs-keyword">not</span> finished <span class="hljs-keyword">do</span>
<a id="L877"></a><span class="ln"> 877</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> line <span class="hljs-symbol">=</span> <span class="hljs-title">Console</span>.<span class="hljs-title">In</span>.<span class="hljs-title">ReadLineAsync</span>()
<a id="L878"></a><span class="ln"> 878</span>        <span class="hljs-keyword">match</span> line <span class="hljs-keyword">with</span>
<a id="L879"></a><span class="ln"> 879</span>        <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span>
<a id="L880"></a><span class="ln"> 880</span>          <span class="hljs-keyword">for</span> message <span class="hljs-keyword">in</span> closeInput state <span class="hljs-keyword">do</span> post (<span class="hljs-title">Event</span>.<span class="hljs-title">StdinLine</span> message)
<a id="L881"></a><span class="ln"> 881</span>          post <span class="hljs-title">Event</span>.<span class="hljs-title">StdinClosed</span>
<a id="L882"></a><span class="ln"> 882</span>          finished <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L883"></a><span class="ln"> 883</span>        <span class="hljs-symbol">|</span> raw <span class="hljs-symbol">-&gt;</span>
<a id="L884"></a><span class="ln"> 884</span>          <span class="hljs-keyword">let</span> next, messages <span class="hljs-symbol">=</span> acceptLine state raw
<a id="L885"></a><span class="ln"> 885</span>          state <span class="hljs-symbol">&lt;-</span> next
<a id="L886"></a><span class="ln"> 886</span>          <span class="hljs-keyword">for</span> message <span class="hljs-keyword">in</span> messages <span class="hljs-keyword">do</span> post (<span class="hljs-title">Event</span>.<span class="hljs-title">StdinLine</span> message)
<a id="L887"></a><span class="ln"> 887</span>    }
<a id="L888"></a><span class="ln"> 888</span>  
<a id="L889"></a><span class="ln"> 889</span>  <span class="hljs-comment">/// Entry point for `sagefs mcp`. Blocks until stdin closes (or the bridge</span>
<a id="L890"></a><span class="ln"> 890</span>  <span class="hljs-comment">/// gives up), returns the process exit code.</span>
<a id="L891"></a><span class="ln"> 891</span>  <span class="hljs-keyword">let</span> runMcpStdio (mcpPort<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>int<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L892"></a><span class="ln"> 892</span>    task {
<a id="L893"></a><span class="ln"> 893</span>      <span class="hljs-keyword">let</span> stdout <span class="hljs-symbol">=</span> openStdout ()
<a id="L894"></a><span class="ln"> 894</span>      <span class="hljs-keyword">use</span> client <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">HttpClient</span>(<span class="hljs-title">Timeout</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.workerHttpRequest)
<a id="L895"></a><span class="ln"> 895</span>      <span class="hljs-comment">// A member token for this run (`mint_member`), when the process that started `sagefs mcp` set one. It</span>
<a id="L896"></a><span class="ln"> 896</span>      <span class="hljs-comment">// goes in the HTTP header of every request the bridge makes, so it never appears in a JSON-RPC</span>
<a id="L897"></a><span class="ln"> 897</span>      <span class="hljs-comment">// message, in the bridge&#39;s rejection log, or in anything the model reads. One bridge is one run, so</span>
<a id="L898"></a><span class="ln"> 898</span>      <span class="hljs-comment">// one connection-wide header is the right grain here.</span>
<a id="L899"></a><span class="ln"> 899</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Capability</span>.<span class="hljs-title">CapabilityTransport</span>.headerFromEnvironment <span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> <span class="hljs-keyword">with</span>
<a id="L900"></a><span class="ln"> 900</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(name, value) <span class="hljs-symbol">-&gt;</span> client.<span class="hljs-title">DefaultRequestHeaders</span>.<span class="hljs-title">Add</span>(name, value)
<a id="L901"></a><span class="ln"> 901</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L902"></a><span class="ln"> 902</span>      <span class="hljs-comment">// This bridge&#39;s client key: 256 random bits made once, here, and sent on every request the bridge makes for as long as the</span>
<a id="L903"></a><span class="ln"> 903</span>      <span class="hljs-comment">// process lives, including the ones after it re-initializes against a daemon that came back. The daemon names the member</span>
<a id="L904"></a><span class="ln"> 904</span>      <span class="hljs-comment">// after the key, so a reconnect or a daemon upgrade leaves the same client the same member, and a second bridge (another</span>
<a id="L905"></a><span class="ln"> 905</span>      <span class="hljs-comment">// client) has a key of its own and is its own member. Like the token, it travels in a header and never in a message.</span>
<a id="L906"></a><span class="ln"> 906</span>      client.<span class="hljs-title">DefaultRequestHeaders</span>.<span class="hljs-title">Add</span>(<span class="hljs-title">MemberTable</span>.<span class="hljs-title">ClientKey</span>.headerName, <span class="hljs-title">MemberTable</span>.<span class="hljs-title">ClientKey</span>.generate ())
<a id="L907"></a><span class="ln"> 907</span>      <span class="hljs-comment">// The daemon&#39;s operator credential, when the process that started `sagefs mcp` set one (#181). It goes in the standard</span>
<a id="L908"></a><span class="ln"> 908</span>      <span class="hljs-comment">// Authorization header the same way, so a conductor that holds it is listed the full tool list under TokenRequired.</span>
<a id="L909"></a><span class="ln"> 909</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Capability</span>.<span class="hljs-title">CapabilityTransport</span>.operatorHeaderFromEnvironment <span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> <span class="hljs-keyword">with</span>
<a id="L910"></a><span class="ln"> 910</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(name, value) <span class="hljs-symbol">-&gt;</span> client.<span class="hljs-title">DefaultRequestHeaders</span>.<span class="hljs-title">Add</span>(name, value)
<a id="L911"></a><span class="ln"> 911</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L912"></a><span class="ln"> 912</span>      <span class="hljs-comment">// What the CLIENT declared in its own `initialize`. The bridge forwards</span>
<a id="L913"></a><span class="ln"> 913</span>      <span class="hljs-comment">// that message once; every later heal re-declares it, because the daemon</span>
<a id="L914"></a><span class="ln"> 914</span>      <span class="hljs-comment">// reads capabilities out of `initialize`, and a fresh session that omitted</span>
<a id="L915"></a><span class="ln"> 915</span>      <span class="hljs-comment">// them would silently hold fewer rights than the client asked for while</span>
<a id="L916"></a><span class="ln"> 916</span>      <span class="hljs-comment">// nothing said anything had changed. Held per bridge rather than at module</span>
<a id="L917"></a><span class="ln"> 917</span>      <span class="hljs-comment">// scope: two bridges in one process, which is exactly what the tests run,</span>
<a id="L918"></a><span class="ln"> 918</span>      <span class="hljs-comment">// must not share a declaration.</span>
<a id="L919"></a><span class="ln"> 919</span>      <span class="hljs-keyword">let</span> heldInitializeParams <span class="hljs-symbol">=</span> ref (<span class="hljs-title">None</span><span class="hljs-symbol">:</span> string option)
<a id="L920"></a><span class="ln"> 920</span>      <span class="hljs-comment">// One gate for the life of this bridge: every request that is refused under a stale id shares one heal.</span>
<a id="L921"></a><span class="ln"> 921</span>      <span class="hljs-keyword">let</span> healGate <span class="hljs-symbol">=</span> <span class="hljs-title">HealGate</span>()
<a id="L922"></a><span class="ln"> 922</span>      <span class="hljs-keyword">let</span> io<span class="hljs-symbol">:</span> <span class="hljs-title">Io</span> <span class="hljs-symbol">=</span>
<a id="L923"></a><span class="ln"> 923</span>        { <span class="hljs-title">Probe</span> <span class="hljs-symbol">=</span>
<a id="L924"></a><span class="ln"> 924</span>            <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L925"></a><span class="ln"> 925</span>              task {
<a id="L926"></a><span class="ln"> 926</span>                <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> info <span class="hljs-symbol">=</span> <span class="hljs-title">DaemonState</span>.probeDaemonHttpAsync mcpPort
<a id="L927"></a><span class="ln"> 927</span>                <span class="hljs-keyword">match</span> info <span class="hljs-keyword">with</span>
<a id="L928"></a><span class="ln"> 928</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> daemon <span class="hljs-symbol">-&gt;</span> healGate.<span class="hljs-title">Observe</span>(<span class="hljs-title">DaemonIncarnation</span>.ofInfo daemon)
<a id="L929"></a><span class="ln"> 929</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L930"></a><span class="ln"> 930</span>                <span class="hljs-keyword">return</span> info.<span class="hljs-title">IsSome</span>
<a id="L931"></a><span class="ln"> 931</span>              }
<a id="L932"></a><span class="ln"> 932</span>          <span class="hljs-title">StartDaemon</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> startDaemonProcess mcpPort
<a id="L933"></a><span class="ln"> 933</span>          <span class="hljs-title">Forward</span> <span class="hljs-symbol">=</span>
<a id="L934"></a><span class="ln"> 934</span>            <span class="hljs-keyword">fun</span> captureSessionId sessionId msg <span class="hljs-symbol">-&gt;</span>
<a id="L935"></a><span class="ln"> 935</span>              <span class="hljs-keyword">match</span> initializeParamsOf msg <span class="hljs-keyword">with</span>
<a id="L936"></a><span class="ln"> 936</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> declared <span class="hljs-symbol">-&gt;</span> heldInitializeParams.<span class="hljs-title">Value</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Some</span> declared
<a id="L937"></a><span class="ln"> 937</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L938"></a><span class="ln"> 938</span>              forwardWith healGate client mcpPort stdout.<span class="hljs-title">WriteLine</span> captureSessionId sessionId heldInitializeParams.<span class="hljs-title">Value</span> msg
<a id="L939"></a><span class="ln"> 939</span>          <span class="hljs-title">OpenServerStream</span> <span class="hljs-symbol">=</span> openServerStream client mcpPort stdout
<a id="L940"></a><span class="ln"> 940</span>          <span class="hljs-title">Rehandshake</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> stale captureSessionId <span class="hljs-symbol">-&gt;</span> rehandshake healGate client mcpPort stale captureSessionId heldInitializeParams.<span class="hljs-title">Value</span>
<a id="L941"></a><span class="ln"> 941</span>          <span class="hljs-title">TerminateSession</span> <span class="hljs-symbol">=</span> terminateSession client mcpPort
<a id="L942"></a><span class="ln"> 942</span>          <span class="hljs-title">PumpStdin</span> <span class="hljs-symbol">=</span> pumpStdin
<a id="L943"></a><span class="ln"> 943</span>          <span class="hljs-title">ProbeInterval</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.stdioBridgeProbeInterval }
<a id="L944"></a><span class="ln"> 944</span>      <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> run defaultPolicy io stdout
<a id="L945"></a><span class="ln"> 945</span>    }
<a id="L946"></a><span class="ln"> 946</span>  
</pre></body></html>