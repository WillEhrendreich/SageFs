<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/HttpOriginGuard.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/HttpOriginGuard.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>
<a id="L5"></a><span class="ln">   5</span>  
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// Origin/CSRF gate for the daemon&#39;s HTTP surfaces (MCP :37749, dashboard</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// :37750) and — through WorkerHttpTransport — the worker&#39;s.</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">///</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// THREAT MODEL</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// Anything that makes the daemon or a worker evaluate F# runs code as the</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// logged-in user. The listeners bind loopback only (SageFsConfig.BindHost has</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// no non-loopback case), so the network cannot connect at all. Two kinds of</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// caller can:</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">///   1. Local processes — editors, the CLI, MCP agents, curl. They already run</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">///      as the user, so they are inside the trust boundary. They send no</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">///      browser signals (no Origin, no Sec-Fetch-*) and pass the origin checks.</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">///   2. Browser pages. The browser connects to loopback on behalf of ANY page</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">///      the user has open: a remote site, a DNS-rebinding page whose hostname</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">///      resolves to 127.0.0.1, or — the case a loopback-prefix gate misses — a</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">///      page served from ANOTHER localhost port: an npm dev server running a</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">///      compromised dependency, a Jupyter notebook, the user&#39;s own HotReload app.</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">///      Every localhost port is the SAME SITE, so `Sec-Fetch-Site: same-site`</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">///      and a loopback Origin prove nothing about who is asking.</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">///</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// POLICY (fail closed on every browser signal)</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">///   - Host must name the loopback interface (localhost, 127.0.0.0/8, ::1),</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">///     parsed as a URI authority (IPv6 brackets, no userinfo, no path). Any</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">///     other Host is DNS rebinding or a proxy: reject.</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">///   - An Origin, when present, must EXACTLY equal one of the daemon&#39;s own</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">///     origins — http://{localhost|127.0.0.1|[::1]}:{each listener port} —</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">///     compared as parsed scheme + host + port, never by prefix. `null` and</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">///     unparseable origins are foreign.</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-comment">///   - Sec-Fetch-Site same-site / cross-site with no Origin of our own: an</span>
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-comment">///     unsafe method is rejected; a safe method (GET/HEAD/OPTIONS) is allowed</span>
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">///     for same-site (the browser&#39;s same-origin policy keeps a foreign page</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">///     from reading the response) and rejected for cross-site. Unknown values</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">///     are rejected. (The dashboard page POSTing to the MCP port is same-site</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">///     AND carries an own Origin, so it passes.)</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-comment">///   - An unsafe method that carries a body must be Content-Type:</span>
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-comment">///     application/json. text/plain, form-urlencoded and multipart are the</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-comment">///     CORS &quot;simple&quot; types a page may send cross-origin WITHOUT a preflight;</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-comment">///     requiring JSON forces a preflight, whose foreign Origin this gate</span>
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">///     rejects, so the real request is never sent. This also covers browsers</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-comment">///     that omit Origin / Sec-Fetch-* entirely — and it applies to every</span>
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-comment">///     caller, so non-browser clients must label JSON bodies as JSON.</span>
<a id="L46"></a><span class="ln">  46</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">HttpOriginGuard</span> <span class="hljs-symbol">=</span>
<a id="L48"></a><span class="ln">  48</span>  
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-comment">/// A parsed web origin. Host is lower-case and keeps IPv6 brackets (&quot;[::1]&quot;).</span>
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Origin</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Scheme</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">Host</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">Port</span><span class="hljs-symbol">:</span> int }
<a id="L51"></a><span class="ln">  51</span>  
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-comment">/// Parse an Origin header value. Only &quot;scheme://host[:port]&quot; is an origin —</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-comment">/// no userinfo, path, query or fragment; &quot;null&quot; is not an origin.</span>
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-keyword">let</span> parseOrigin (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Origin</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-keyword">let</span> trimmed <span class="hljs-symbol">=</span> raw.<span class="hljs-title">Trim</span>()
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Uri</span>.<span class="hljs-title">TryCreate</span>(trimmed, <span class="hljs-title">UriKind</span>.<span class="hljs-title">Absolute</span>) <span class="hljs-keyword">with</span>
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, uri <span class="hljs-symbol">-&gt;</span>
<a id="L58"></a><span class="ln">  58</span>        <span class="hljs-keyword">match</span> uri.<span class="hljs-title">Scheme</span> <span class="hljs-keyword">with</span>
<a id="L59"></a><span class="ln">  59</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;http&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;https&quot;</span>
<a id="L60"></a><span class="ln">  60</span>            <span class="hljs-keyword">when</span> uri.<span class="hljs-title">UserInfo</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">&amp;&amp;</span> uri.<span class="hljs-title">PathAndQuery</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;/&quot;</span> <span class="hljs-symbol">&amp;&amp;</span> uri.<span class="hljs-title">Fragment</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L61"></a><span class="ln">  61</span>                 <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> (trimmed.<span class="hljs-title">EndsWith</span> <span class="hljs-string">&quot;/&quot;</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L62"></a><span class="ln">  62</span>          <span class="hljs-title">Ok</span> { <span class="hljs-title">Scheme</span> <span class="hljs-symbol">=</span> uri.<span class="hljs-title">Scheme</span>; <span class="hljs-title">Host</span> <span class="hljs-symbol">=</span> uri.<span class="hljs-title">Host</span>.<span class="hljs-title">ToLowerInvariant</span>(); <span class="hljs-title">Port</span> <span class="hljs-symbol">=</span> uri.<span class="hljs-title">Port</span> }
<a id="L63"></a><span class="ln">  63</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;not a web origin: %s&quot;</span> raw)
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;not a web origin: %s&quot;</span> raw)
<a id="L65"></a><span class="ln">  65</span>  
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-comment">/// The host part of a Host header value, parsed as a URI authority:</span>
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-comment">/// &quot;[::1]:37749&quot; -&gt; &quot;[::1]&quot;, &quot;LOCALHOST:37749&quot; -&gt; &quot;localhost&quot;.</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> hostOfAuthority (authority<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L69"></a><span class="ln">  69</span>      <span class="hljs-keyword">let</span> a <span class="hljs-symbol">=</span> authority.<span class="hljs-title">Trim</span>()
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-keyword">match</span> a <span class="hljs-keyword">with</span>
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;empty Host&quot;</span>
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L73"></a><span class="ln">  73</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Uri</span>.<span class="hljs-title">TryCreate</span>(<span class="hljs-string">&quot;http://&quot;</span> <span class="hljs-symbol">+</span> a <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;/&quot;</span>, <span class="hljs-title">UriKind</span>.<span class="hljs-title">Absolute</span>) <span class="hljs-keyword">with</span>
<a id="L74"></a><span class="ln">  74</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, uri <span class="hljs-keyword">when</span> uri.<span class="hljs-title">UserInfo</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">&amp;&amp;</span> uri.<span class="hljs-title">PathAndQuery</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;/&quot;</span> <span class="hljs-symbol">&amp;&amp;</span> uri.<span class="hljs-title">Fragment</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span>
<a id="L75"></a><span class="ln">  75</span>          <span class="hljs-title">Ok</span> (uri.<span class="hljs-title">Host</span>.<span class="hljs-title">ToLowerInvariant</span>())
<a id="L76"></a><span class="ln">  76</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L77"></a><span class="ln">  77</span>          <span class="hljs-comment">// An unbracketed IPv6 literal (&quot;::1&quot;) is not a URI authority.</span>
<a id="L78"></a><span class="ln">  78</span>          <span class="hljs-keyword">match</span> a.<span class="hljs-title">Contains</span> &#39;<span class="hljs-symbol">:</span>&#39;, a.<span class="hljs-title">Contains</span> &#39;[&#39;, <span class="hljs-title">IPAddress</span>.<span class="hljs-title">TryParse</span> a <span class="hljs-keyword">with</span>
<a id="L79"></a><span class="ln">  79</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, <span class="hljs-literal">false</span>, (<span class="hljs-literal">true</span>, ip) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> (sprintf <span class="hljs-string">&quot;[%s]&quot;</span> (ip.<span class="hljs-title">ToString</span>()))
<a id="L80"></a><span class="ln">  80</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;unparseable Host %s&quot;</span> authority)
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-comment">/// A URI host names the loopback interface: &quot;localhost&quot; exactly, or a</span>
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-comment">/// loopback IP literal. &quot;localhost.evil.com&quot; is a DNS name, not loopback.</span>
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> isLoopbackName (host<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L85"></a><span class="ln">  85</span>      <span class="hljs-keyword">match</span> host <span class="hljs-keyword">with</span>
<a id="L86"></a><span class="ln">  86</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;localhost&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L87"></a><span class="ln">  87</span>      <span class="hljs-symbol">|</span> h <span class="hljs-symbol">-&gt;</span>
<a id="L88"></a><span class="ln">  88</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">IPAddress</span>.<span class="hljs-title">TryParse</span>(h.<span class="hljs-title">Trim</span>(&#39;[&#39;, &#39;]&#39;)) <span class="hljs-keyword">with</span>
<a id="L89"></a><span class="ln">  89</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, ip <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">IPAddress</span>.<span class="hljs-title">IsLoopback</span> ip
<a id="L90"></a><span class="ln">  90</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L91"></a><span class="ln">  91</span>  
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-comment">/// True when a Host header value (with or without port) names loopback.</span>
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-keyword">let</span> isLoopbackHost (hostHeader<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-keyword">match</span> hostOfAuthority hostHeader <span class="hljs-keyword">with</span>
<a id="L95"></a><span class="ln">  95</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> host <span class="hljs-symbol">-&gt;</span> isLoopbackName host
<a id="L96"></a><span class="ln">  96</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L97"></a><span class="ln">  97</span>  
<a id="L98"></a><span class="ln">  98</span>    <span class="hljs-comment">/// True when an Origin header value is an origin on the loopback interface</span>
<a id="L99"></a><span class="ln">  99</span>    <span class="hljs-comment">/// (any port). Only the worker&#39;s DevReload stream accepts such an origin —</span>
<a id="L100"></a><span class="ln"> 100</span>    <span class="hljs-comment">/// it is not a sufficient credential for anything that executes code.</span>
<a id="L101"></a><span class="ln"> 101</span>    <span class="hljs-keyword">let</span> isLoopbackOrigin (origin<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L102"></a><span class="ln"> 102</span>      <span class="hljs-keyword">match</span> parseOrigin origin <span class="hljs-keyword">with</span>
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> o <span class="hljs-symbol">-&gt;</span> isLoopbackName o.<span class="hljs-title">Host</span>
<a id="L104"></a><span class="ln"> 104</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L105"></a><span class="ln"> 105</span>  
<a id="L106"></a><span class="ln"> 106</span>    <span class="hljs-comment">/// The exact origins a server&#39;s own pages are served from.</span>
<a id="L107"></a><span class="ln"> 107</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">OwnOrigins</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> { <span class="hljs-title">Origins</span><span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Origin</span><span class="hljs-symbol">&gt;</span> }
<a id="L108"></a><span class="ln"> 108</span>  
<a id="L109"></a><span class="ln"> 109</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">OwnOrigins</span> <span class="hljs-symbol">=</span>
<a id="L111"></a><span class="ln"> 111</span>  
<a id="L112"></a><span class="ln"> 112</span>      <span class="hljs-comment">/// The loopback host forms a browser can use to reach a loopback listener.</span>
<a id="L113"></a><span class="ln"> 113</span>      <span class="hljs-keyword">let</span> loopbackHostForms <span class="hljs-symbol">=</span> [ <span class="hljs-string">&quot;localhost&quot;</span>; <span class="hljs-string">&quot;127.0.0.1&quot;</span>; <span class="hljs-string">&quot;[::1]&quot;</span> ]
<a id="L114"></a><span class="ln"> 114</span>  
<a id="L115"></a><span class="ln"> 115</span>      <span class="hljs-comment">/// Every loopback origin of the given listener ports.</span>
<a id="L116"></a><span class="ln"> 116</span>      <span class="hljs-keyword">let</span> ofPorts (ports<span class="hljs-symbol">:</span> int list) <span class="hljs-symbol">:</span> <span class="hljs-title">OwnOrigins</span> <span class="hljs-symbol">=</span>
<a id="L117"></a><span class="ln"> 117</span>        { <span class="hljs-title">Origins</span> <span class="hljs-symbol">=</span>
<a id="L118"></a><span class="ln"> 118</span>            set [ <span class="hljs-keyword">for</span> port <span class="hljs-keyword">in</span> ports <span class="hljs-keyword">do</span>
<a id="L119"></a><span class="ln"> 119</span>                    <span class="hljs-keyword">for</span> host <span class="hljs-keyword">in</span> loopbackHostForms <span class="hljs-symbol">-&gt;</span>
<a id="L120"></a><span class="ln"> 120</span>                      { <span class="hljs-title">Scheme</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;http&quot;</span>; <span class="hljs-title">Host</span> <span class="hljs-symbol">=</span> host; <span class="hljs-title">Port</span> <span class="hljs-symbol">=</span> port } ] }
<a id="L121"></a><span class="ln"> 121</span>  
<a id="L122"></a><span class="ln"> 122</span>      <span class="hljs-keyword">let</span> contains (own<span class="hljs-symbol">:</span> <span class="hljs-title">OwnOrigins</span>) (origin<span class="hljs-symbol">:</span> <span class="hljs-title">Origin</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L123"></a><span class="ln"> 123</span>        own.<span class="hljs-title">Origins</span>.<span class="hljs-title">Contains</span> origin
<a id="L124"></a><span class="ln"> 124</span>  
<a id="L125"></a><span class="ln"> 125</span>      <span class="hljs-keyword">let</span> toList (own<span class="hljs-symbol">:</span> <span class="hljs-title">OwnOrigins</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Origin</span> list <span class="hljs-symbol">=</span>
<a id="L126"></a><span class="ln"> 126</span>        own.<span class="hljs-title">Origins</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.toList
<a id="L127"></a><span class="ln"> 127</span>  
<a id="L128"></a><span class="ln"> 128</span>    <span class="hljs-comment">/// Whether the request carries a body.</span>
<a id="L129"></a><span class="ln"> 129</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Body</span> <span class="hljs-symbol">=</span>
<a id="L131"></a><span class="ln"> 131</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Empty</span>
<a id="L132"></a><span class="ln"> 132</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Present</span>
<a id="L133"></a><span class="ln"> 133</span>  
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-comment">/// The parts of a request the gate decides on. Header options are None when</span>
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-comment">/// the header is absent.</span>
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Request</span> <span class="hljs-symbol">=</span> {
<a id="L137"></a><span class="ln"> 137</span>      <span class="hljs-title">Method</span><span class="hljs-symbol">:</span> string
<a id="L138"></a><span class="ln"> 138</span>      <span class="hljs-title">Host</span><span class="hljs-symbol">:</span> string option
<a id="L139"></a><span class="ln"> 139</span>      <span class="hljs-title">SecFetchSite</span><span class="hljs-symbol">:</span> string option
<a id="L140"></a><span class="ln"> 140</span>      <span class="hljs-title">Origin</span><span class="hljs-symbol">:</span> string option
<a id="L141"></a><span class="ln"> 141</span>      <span class="hljs-title">ContentType</span><span class="hljs-symbol">:</span> string option
<a id="L142"></a><span class="ln"> 142</span>      <span class="hljs-title">Body</span><span class="hljs-symbol">:</span> <span class="hljs-title">Body</span>
<a id="L143"></a><span class="ln"> 143</span>    }
<a id="L144"></a><span class="ln"> 144</span>  
<a id="L145"></a><span class="ln"> 145</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L146"></a><span class="ln"> 146</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Rejection</span> <span class="hljs-symbol">=</span>
<a id="L147"></a><span class="ln"> 147</span>      <span class="hljs-comment">/// Host is not the loopback interface — DNS rebinding or a proxy.</span>
<a id="L148"></a><span class="ln"> 148</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ForeignHost</span> <span class="hljs-keyword">of</span> host<span class="hljs-symbol">:</span> string
<a id="L149"></a><span class="ln"> 149</span>      <span class="hljs-comment">/// Origin is not one of this server&#39;s own origins.</span>
<a id="L150"></a><span class="ln"> 150</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ForeignOrigin</span> <span class="hljs-keyword">of</span> origin<span class="hljs-symbol">:</span> string
<a id="L151"></a><span class="ln"> 151</span>      <span class="hljs-comment">/// The browser flagged the request same-site / cross-site and it carries</span>
<a id="L152"></a><span class="ln"> 152</span>      <span class="hljs-comment">/// no origin of our own.</span>
<a id="L153"></a><span class="ln"> 153</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CrossSite</span> <span class="hljs-keyword">of</span> fetchSite<span class="hljs-symbol">:</span> string
<a id="L154"></a><span class="ln"> 154</span>      <span class="hljs-comment">/// A Sec-Fetch-Site value this gate does not know.</span>
<a id="L155"></a><span class="ln"> 155</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">UnknownFetchSite</span> <span class="hljs-keyword">of</span> fetchSite<span class="hljs-symbol">:</span> string
<a id="L156"></a><span class="ln"> 156</span>      <span class="hljs-comment">/// An unsafe request whose body is not labelled application/json.</span>
<a id="L157"></a><span class="ln"> 157</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NonJsonBody</span> <span class="hljs-keyword">of</span> contentType<span class="hljs-symbol">:</span> string
<a id="L158"></a><span class="ln"> 158</span>  
<a id="L159"></a><span class="ln"> 159</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L160"></a><span class="ln"> 160</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Rejection</span> <span class="hljs-symbol">=</span>
<a id="L161"></a><span class="ln"> 161</span>  
<a id="L162"></a><span class="ln"> 162</span>      <span class="hljs-keyword">let</span> describe (rejection<span class="hljs-symbol">:</span> <span class="hljs-title">Rejection</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L163"></a><span class="ln"> 163</span>        <span class="hljs-keyword">match</span> rejection <span class="hljs-keyword">with</span>
<a id="L164"></a><span class="ln"> 164</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Rejection</span>.<span class="hljs-title">ForeignHost</span> h <span class="hljs-symbol">-&gt;</span>
<a id="L165"></a><span class="ln"> 165</span>          sprintf <span class="hljs-string">&quot;Host %s is not the loopback interface&quot;</span> h
<a id="L166"></a><span class="ln"> 166</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Rejection</span>.<span class="hljs-title">ForeignOrigin</span> o <span class="hljs-symbol">-&gt;</span>
<a id="L167"></a><span class="ln"> 167</span>          sprintf <span class="hljs-string">&quot;Origin %s is not one of this server&#39;s own origins&quot;</span> o
<a id="L168"></a><span class="ln"> 168</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Rejection</span>.<span class="hljs-title">CrossSite</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L169"></a><span class="ln"> 169</span>          sprintf <span class="hljs-string">&quot;Sec-Fetch-Site %s without an origin of this server&quot;</span> s
<a id="L170"></a><span class="ln"> 170</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Rejection</span>.<span class="hljs-title">UnknownFetchSite</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L171"></a><span class="ln"> 171</span>          sprintf <span class="hljs-string">&quot;unrecognized Sec-Fetch-Site %s&quot;</span> s
<a id="L172"></a><span class="ln"> 172</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Rejection</span>.<span class="hljs-title">NonJsonBody</span> ct <span class="hljs-symbol">-&gt;</span>
<a id="L173"></a><span class="ln"> 173</span>          sprintf <span class="hljs-string">&quot;request body Content-Type %s is not application/json — send JSON with Content-Type: application/json&quot;</span> ct
<a id="L174"></a><span class="ln"> 174</span>  
<a id="L175"></a><span class="ln"> 175</span>      <span class="hljs-comment">/// 415 for a wrongly labelled body; 403 for everything browser-shaped.</span>
<a id="L176"></a><span class="ln"> 176</span>      <span class="hljs-keyword">let</span> statusCode (rejection<span class="hljs-symbol">:</span> <span class="hljs-title">Rejection</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L177"></a><span class="ln"> 177</span>        <span class="hljs-keyword">match</span> rejection <span class="hljs-keyword">with</span>
<a id="L178"></a><span class="ln"> 178</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Rejection</span>.<span class="hljs-title">NonJsonBody</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">415</span>
<a id="L179"></a><span class="ln"> 179</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Rejection</span>.<span class="hljs-title">ForeignHost</span> _
<a id="L180"></a><span class="ln"> 180</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Rejection</span>.<span class="hljs-title">ForeignOrigin</span> _
<a id="L181"></a><span class="ln"> 181</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Rejection</span>.<span class="hljs-title">CrossSite</span> _
<a id="L182"></a><span class="ln"> 182</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Rejection</span>.<span class="hljs-title">UnknownFetchSite</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">403</span>
<a id="L183"></a><span class="ln"> 183</span>  
<a id="L184"></a><span class="ln"> 184</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Verdict</span> <span class="hljs-symbol">=</span>
<a id="L185"></a><span class="ln"> 185</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Allow</span>
<a id="L186"></a><span class="ln"> 186</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Reject</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Rejection</span>
<a id="L187"></a><span class="ln"> 187</span>  
<a id="L188"></a><span class="ln"> 188</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L189"></a><span class="ln"> 189</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">MethodKind</span> <span class="hljs-symbol">=</span>
<a id="L190"></a><span class="ln"> 190</span>      <span class="hljs-comment">/// GET/HEAD/OPTIONS — no side effects by HTTP contract.</span>
<a id="L191"></a><span class="ln"> 191</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Safe</span>
<a id="L192"></a><span class="ln"> 192</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unsafe</span>
<a id="L193"></a><span class="ln"> 193</span>  
<a id="L194"></a><span class="ln"> 194</span>    <span class="hljs-keyword">let</span> methodKind (httpMethod<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">MethodKind</span> <span class="hljs-symbol">=</span>
<a id="L195"></a><span class="ln"> 195</span>      <span class="hljs-keyword">match</span> httpMethod.<span class="hljs-title">Trim</span>().<span class="hljs-title">ToUpperInvariant</span>() <span class="hljs-keyword">with</span>
<a id="L196"></a><span class="ln"> 196</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;GET&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;HEAD&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;OPTIONS&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">MethodKind</span>.<span class="hljs-title">Safe</span>
<a id="L197"></a><span class="ln"> 197</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">MethodKind</span>.<span class="hljs-title">Unsafe</span>
<a id="L198"></a><span class="ln"> 198</span>  
<a id="L199"></a><span class="ln"> 199</span>    <span class="hljs-comment">/// Media type application/json (parameters such as charset allowed).</span>
<a id="L200"></a><span class="ln"> 200</span>    <span class="hljs-keyword">let</span> isJsonContentType (contentType<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L201"></a><span class="ln"> 201</span>      contentType.<span class="hljs-title">Split</span>(&#39;;&#39;).[<span class="hljs-number">0</span>].<span class="hljs-title">Trim</span>().<span class="hljs-title">ToLowerInvariant</span>() <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;application/json&quot;</span>
<a id="L202"></a><span class="ln"> 202</span>  
<a id="L203"></a><span class="ln"> 203</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L204"></a><span class="ln"> 204</span>    <span class="hljs-keyword">type</span> <span class="hljs-keyword">private</span> <span class="hljs-title">OriginClaim</span> <span class="hljs-symbol">=</span>
<a id="L205"></a><span class="ln"> 205</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Absent</span>
<a id="L206"></a><span class="ln"> 206</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Own</span>
<a id="L207"></a><span class="ln"> 207</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Foreign</span> <span class="hljs-keyword">of</span> raw<span class="hljs-symbol">:</span> string
<a id="L208"></a><span class="ln"> 208</span>  
<a id="L209"></a><span class="ln"> 209</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L210"></a><span class="ln"> 210</span>    <span class="hljs-keyword">type</span> <span class="hljs-keyword">private</span> <span class="hljs-title">FetchSite</span> <span class="hljs-symbol">=</span>
<a id="L211"></a><span class="ln"> 211</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Absent</span>
<a id="L212"></a><span class="ln"> 212</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SameOrigin</span>
<a id="L213"></a><span class="ln"> 213</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">UserInitiated</span>
<a id="L214"></a><span class="ln"> 214</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SameSite</span> <span class="hljs-keyword">of</span> raw<span class="hljs-symbol">:</span> string
<a id="L215"></a><span class="ln"> 215</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CrossSite</span> <span class="hljs-keyword">of</span> raw<span class="hljs-symbol">:</span> string
<a id="L216"></a><span class="ln"> 216</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unknown</span> <span class="hljs-keyword">of</span> raw<span class="hljs-symbol">:</span> string
<a id="L217"></a><span class="ln"> 217</span>  
<a id="L218"></a><span class="ln"> 218</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> fetchSiteOf (value<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">:</span> <span class="hljs-title">FetchSite</span> <span class="hljs-symbol">=</span>
<a id="L219"></a><span class="ln"> 219</span>      <span class="hljs-keyword">match</span> value <span class="hljs-keyword">with</span>
<a id="L220"></a><span class="ln"> 220</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FetchSite</span>.<span class="hljs-title">Absent</span>
<a id="L221"></a><span class="ln"> 221</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> raw <span class="hljs-symbol">-&gt;</span>
<a id="L222"></a><span class="ln"> 222</span>        <span class="hljs-keyword">match</span> raw.<span class="hljs-title">Trim</span>().<span class="hljs-title">ToLowerInvariant</span>() <span class="hljs-keyword">with</span>
<a id="L223"></a><span class="ln"> 223</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;same-origin&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FetchSite</span>.<span class="hljs-title">SameOrigin</span>
<a id="L224"></a><span class="ln"> 224</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;none&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FetchSite</span>.<span class="hljs-title">UserInitiated</span>
<a id="L225"></a><span class="ln"> 225</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;same-site&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FetchSite</span>.<span class="hljs-title">SameSite</span> raw
<a id="L226"></a><span class="ln"> 226</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;cross-site&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FetchSite</span>.<span class="hljs-title">CrossSite</span> raw
<a id="L227"></a><span class="ln"> 227</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FetchSite</span>.<span class="hljs-title">Unknown</span> raw
<a id="L228"></a><span class="ln"> 228</span>  
<a id="L229"></a><span class="ln"> 229</span>    <span class="hljs-comment">/// The gate decision for one request against the server&#39;s own origins.</span>
<a id="L230"></a><span class="ln"> 230</span>    <span class="hljs-keyword">let</span> decide (own<span class="hljs-symbol">:</span> <span class="hljs-title">OwnOrigins</span>) (request<span class="hljs-symbol">:</span> <span class="hljs-title">Request</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Verdict</span> <span class="hljs-symbol">=</span>
<a id="L231"></a><span class="ln"> 231</span>      <span class="hljs-keyword">match</span> request.<span class="hljs-title">Host</span> <span class="hljs-keyword">with</span>
<a id="L232"></a><span class="ln"> 232</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> h <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> (isLoopbackHost h) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Reject</span> (<span class="hljs-title">Rejection</span>.<span class="hljs-title">ForeignHost</span> h)
<a id="L233"></a><span class="ln"> 233</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L234"></a><span class="ln"> 234</span>      <span class="hljs-keyword">let</span> claim <span class="hljs-symbol">=</span>
<a id="L235"></a><span class="ln"> 235</span>        <span class="hljs-keyword">match</span> request.<span class="hljs-title">Origin</span> <span class="hljs-keyword">with</span>
<a id="L236"></a><span class="ln"> 236</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">OriginClaim</span>.<span class="hljs-title">Absent</span>
<a id="L237"></a><span class="ln"> 237</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> raw <span class="hljs-symbol">-&gt;</span>
<a id="L238"></a><span class="ln"> 238</span>          <span class="hljs-keyword">match</span> parseOrigin raw <span class="hljs-keyword">with</span>
<a id="L239"></a><span class="ln"> 239</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> o <span class="hljs-keyword">when</span> <span class="hljs-title">OwnOrigins</span>.contains own o <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">OriginClaim</span>.<span class="hljs-title">Own</span>
<a id="L240"></a><span class="ln"> 240</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">OriginClaim</span>.<span class="hljs-title">Foreign</span> raw
<a id="L241"></a><span class="ln"> 241</span>      <span class="hljs-keyword">let</span> kind <span class="hljs-symbol">=</span> methodKind request.<span class="hljs-title">Method</span>
<a id="L242"></a><span class="ln"> 242</span>      <span class="hljs-keyword">let</span> browserVerdict <span class="hljs-symbol">=</span>
<a id="L243"></a><span class="ln"> 243</span>        <span class="hljs-keyword">match</span> claim, fetchSiteOf request.<span class="hljs-title">SecFetchSite</span>, kind <span class="hljs-keyword">with</span>
<a id="L244"></a><span class="ln"> 244</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">OriginClaim</span>.<span class="hljs-title">Foreign</span> raw, _, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Reject</span> (<span class="hljs-title">Rejection</span>.<span class="hljs-title">ForeignOrigin</span> raw)
<a id="L245"></a><span class="ln"> 245</span>        <span class="hljs-symbol">|</span> _, <span class="hljs-title">FetchSite</span>.<span class="hljs-title">Unknown</span> raw, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Reject</span> (<span class="hljs-title">Rejection</span>.<span class="hljs-title">UnknownFetchSite</span> raw)
<a id="L246"></a><span class="ln"> 246</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">OriginClaim</span>.<span class="hljs-title">Absent</span>, <span class="hljs-title">FetchSite</span>.<span class="hljs-title">SameSite</span> raw, <span class="hljs-title">MethodKind</span>.<span class="hljs-title">Unsafe</span>
<a id="L247"></a><span class="ln"> 247</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">OriginClaim</span>.<span class="hljs-title">Absent</span>, <span class="hljs-title">FetchSite</span>.<span class="hljs-title">CrossSite</span> raw, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Reject</span> (<span class="hljs-title">Rejection</span>.<span class="hljs-title">CrossSite</span> raw)
<a id="L248"></a><span class="ln"> 248</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">OriginClaim</span>.<span class="hljs-title">Absent</span>, <span class="hljs-title">FetchSite</span>.<span class="hljs-title">SameSite</span> _, <span class="hljs-title">MethodKind</span>.<span class="hljs-title">Safe</span>
<a id="L249"></a><span class="ln"> 249</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">OriginClaim</span>.<span class="hljs-title">Absent</span>, (<span class="hljs-title">FetchSite</span>.<span class="hljs-title">Absent</span> <span class="hljs-symbol">|</span> <span class="hljs-title">FetchSite</span>.<span class="hljs-title">SameOrigin</span> <span class="hljs-symbol">|</span> <span class="hljs-title">FetchSite</span>.<span class="hljs-title">UserInitiated</span>), _
<a id="L250"></a><span class="ln"> 250</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">OriginClaim</span>.<span class="hljs-title">Own</span>, _, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Allow</span>
<a id="L251"></a><span class="ln"> 251</span>      <span class="hljs-keyword">match</span> browserVerdict, kind, request.<span class="hljs-title">Body</span> <span class="hljs-keyword">with</span>
<a id="L252"></a><span class="ln"> 252</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Reject</span> r, _, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Reject</span> r
<a id="L253"></a><span class="ln"> 253</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Allow</span>, <span class="hljs-title">MethodKind</span>.<span class="hljs-title">Unsafe</span>, <span class="hljs-title">Body</span>.<span class="hljs-title">Present</span> <span class="hljs-symbol">-&gt;</span>
<a id="L254"></a><span class="ln"> 254</span>        <span class="hljs-keyword">match</span> request.<span class="hljs-title">ContentType</span> <span class="hljs-keyword">with</span>
<a id="L255"></a><span class="ln"> 255</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> ct <span class="hljs-keyword">when</span> isJsonContentType ct <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Allow</span>
<a id="L256"></a><span class="ln"> 256</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> ct <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Reject</span> (<span class="hljs-title">Rejection</span>.<span class="hljs-title">NonJsonBody</span> ct)
<a id="L257"></a><span class="ln"> 257</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Reject</span> (<span class="hljs-title">Rejection</span>.<span class="hljs-title">NonJsonBody</span> <span class="hljs-string">&quot;(none)&quot;</span>)
<a id="L258"></a><span class="ln"> 258</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Allow</span>, _, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Allow</span>
<a id="L259"></a><span class="ln"> 259</span>  
</pre></body></html>