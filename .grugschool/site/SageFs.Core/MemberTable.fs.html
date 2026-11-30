<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/MemberTable.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/MemberTable.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// Bound connection identity — Phase 0 item 4 of sagefs-multiagent-vision.md</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// &#167;4.1: &quot;identity is bound to the connection, not declared.&quot; Today an MCP</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// tool call&#39;s only identity is a caller-supplied `agentName` string</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// (McpTools.fs&#39;s `send_fsharp_code` etc.), so two sub-agents that both</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// forget to name themselves are one agent, and one agent that names itself</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// as another *is* that agent. `MemberId` is the correction: it names the</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// CONNECTION the call arrived on, which a caller cannot choose or forge.</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">MemberTable</span> <span class="hljs-symbol">=</span>
<a id="L11"></a><span class="ln">  11</span>  
<a id="L12"></a><span class="ln">  12</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L13"></a><span class="ln">  13</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">MemberId</span> <span class="hljs-symbol">=</span>
<a id="L14"></a><span class="ln">  14</span>      <span class="hljs-comment">/// A dashboard tab&#39;s SSE stream `clientId` (Dashboard.fs registers one</span>
<a id="L15"></a><span class="ln">  15</span>      <span class="hljs-comment">/// per connection today via ConnectionTracker; this is the same id).</span>
<a id="L16"></a><span class="ln">  16</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Browser</span> <span class="hljs-keyword">of</span> clientId<span class="hljs-symbol">:</span> string
<a id="L17"></a><span class="ln">  17</span>      <span class="hljs-comment">/// One MCP connection, named by a fingerprint of its transport session id</span>
<a id="L18"></a><span class="ln">  18</span>      <span class="hljs-comment">/// (`MemberId.ofConnectionHandle`), never by the handle itself: the handle</span>
<a id="L19"></a><span class="ln">  19</span>      <span class="hljs-comment">/// is the SDK&#39;s bearer credential and must not appear in any output. Bound</span>
<a id="L20"></a><span class="ln">  20</span>      <span class="hljs-comment">/// by the request filter before a tool body runs, never supplied by the</span>
<a id="L21"></a><span class="ln">  21</span>      <span class="hljs-comment">/// tool call&#39;s arguments. `display` fingerprints a raw handle that was</span>
<a id="L22"></a><span class="ln">  22</span>      <span class="hljs-comment">/// wrapped by hand, so a legacy ledger row cannot print one either.</span>
<a id="L23"></a><span class="ln">  23</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Mcp</span> <span class="hljs-keyword">of</span> connection<span class="hljs-symbol">:</span> string
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-comment">/// No bound connection was available: a direct in-process call (most</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-comment">/// unit tests, a stdio bridge, `curl`). Keyed on the caller-supplied</span>
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-comment">/// name itself — the same identity a name-keyed lookup used before this</span>
<a id="L27"></a><span class="ln">  27</span>      <span class="hljs-comment">/// module existed, so unbound callers are unaffected by binding MCP/</span>
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-comment">/// Browser identity to their connection.</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Minted</span> <span class="hljs-keyword">of</span> id<span class="hljs-symbol">:</span> string
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-comment">/// A run the conductor minted a capability token for (Capability.fs). The</span>
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-comment">/// payload is the token&#39;s public fingerprint, a prefix of the SHA-256 of</span>
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-comment">/// the token, never the token. It outranks the connection the call arrived</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-comment">/// on: sub-agents sharing one connection are one `Mcp` member but as many</span>
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-comment">/// `Capability` members as there are tokens.</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Capability</span> <span class="hljs-keyword">of</span> fingerprint<span class="hljs-symbol">:</span> string
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-comment">/// The person who runs the daemon, acting through the operator credential (EdgeCredential.fs). There is</span>
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-comment">/// one per daemon, so the case has no payload. It names who minted a token when no agent did.</span>
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Operator</span>
<a id="L39"></a><span class="ln">  39</span>  
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">MemberId</span> <span class="hljs-symbol">=</span>
<a id="L41"></a><span class="ln">  41</span>      <span class="hljs-comment">/// A connection&#39;s public id is a one-way fingerprint of its bearer handle,</span>
<a id="L42"></a><span class="ln">  42</span>      <span class="hljs-comment">/// never the handle. The MCP SDK binds a request to a session by looking up</span>
<a id="L43"></a><span class="ln">  43</span>      <span class="hljs-comment">/// `Mcp-Session-Id`, and no authentication is configured, so the handle IS</span>
<a id="L44"></a><span class="ln">  44</span>      <span class="hljs-comment">/// the credential: whoever reads it can act as that connection. Every cohort</span>
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-comment">/// output prints member ids (status, frame, SSE rows, ledger, leases), so the</span>
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-comment">/// id must not be the handle. SHA-256 of a 128-bit handle is not invertible,</span>
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-comment">/// and a prefix of it is plenty to tell two connections apart.</span>
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> fingerprintMarker <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;m-&quot;</span>
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> fingerprintBytes <span class="hljs-symbol">=</span> <span class="hljs-number">8</span>
<a id="L50"></a><span class="ln">  50</span>  
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> isFingerprint (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L52"></a><span class="ln">  52</span>        text.<span class="hljs-title">Length</span> <span class="hljs-symbol">=</span> fingerprintMarker.<span class="hljs-title">Length</span> <span class="hljs-symbol">+</span> <span class="hljs-number">2</span> <span class="hljs-symbol">*</span> fingerprintBytes
<a id="L53"></a><span class="ln">  53</span>        <span class="hljs-symbol">&amp;&amp;</span> text.<span class="hljs-title">StartsWith</span>(fingerprintMarker, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>)
<a id="L54"></a><span class="ln">  54</span>        <span class="hljs-symbol">&amp;&amp;</span> text.<span class="hljs-title">Substring</span>(fingerprintMarker.<span class="hljs-title">Length</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.forall (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Uri</span>.<span class="hljs-title">IsHexDigit</span> c <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">System</span>.<span class="hljs-title">Char</span>.<span class="hljs-title">IsUpper</span> c))
<a id="L55"></a><span class="ln">  55</span>  
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> fingerprintOfHandle (handle<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L57"></a><span class="ln">  57</span>        <span class="hljs-keyword">let</span> digest <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Security</span>.<span class="hljs-title">Cryptography</span>.<span class="hljs-title">SHA256</span>.<span class="hljs-title">HashData</span>(<span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>.<span class="hljs-title">GetBytes</span> handle)
<a id="L58"></a><span class="ln">  58</span>        fingerprintMarker <span class="hljs-symbol">+</span> (digest <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.take fingerprintBytes <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> b <span class="hljs-symbol">-&gt;</span> b.<span class="hljs-title">ToString</span> <span class="hljs-string">&quot;x2&quot;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;&quot;</span>)
<a id="L59"></a><span class="ln">  59</span>  
<a id="L60"></a><span class="ln">  60</span>      <span class="hljs-comment">/// What a connection id prints as: a fingerprint, whatever it holds. A raw</span>
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-comment">/// handle wrapped by hand (ledger rows written before the fingerprint</span>
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-comment">/// existed replay as `Mcp &lt;handle&gt;`) is fingerprinted on the way out.</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> publicConnectionId (held<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L64"></a><span class="ln">  64</span>        <span class="hljs-keyword">match</span> isFingerprint held <span class="hljs-keyword">with</span>
<a id="L65"></a><span class="ln">  65</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> held
<a id="L66"></a><span class="ln">  66</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> fingerprintOfHandle held
<a id="L67"></a><span class="ln">  67</span>  
<a id="L68"></a><span class="ln">  68</span>      <span class="hljs-comment">/// The member id of the connection that holds `handle`. The handle stays</span>
<a id="L69"></a><span class="ln">  69</span>      <span class="hljs-comment">/// inside the connection; the id is what the cohort, the ledger and every</span>
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-comment">/// listing carry.</span>
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-keyword">let</span> ofConnectionHandle (handle<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">MemberId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Mcp</span> (fingerprintOfHandle handle)
<a id="L72"></a><span class="ln">  72</span>  
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-comment">/// What the key is hashed under, so a key and a session id that happen to be the same text still name two members.</span>
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> clientKeyDomain <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;sagefs-client-key:&quot;</span>
<a id="L75"></a><span class="ln">  75</span>  
<a id="L76"></a><span class="ln">  76</span>      <span class="hljs-comment">/// The member id of the client that holds `key` (a stdio bridge&#39;s `ClientKey`): the same one-way fingerprint shape</span>
<a id="L77"></a><span class="ln">  77</span>      <span class="hljs-comment">/// as a connection&#39;s, taken over the key under its own domain. The key stays with the bridge and the HTTP edge.</span>
<a id="L78"></a><span class="ln">  78</span>      <span class="hljs-keyword">let</span> ofClientKey (key<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">MemberId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Mcp</span> (fingerprintOfHandle (clientKeyDomain <span class="hljs-symbol">+</span> key))
<a id="L79"></a><span class="ln">  79</span>  
<a id="L80"></a><span class="ln">  80</span>      <span class="hljs-comment">/// What the operator prints as. The colon makes it the prefix form of the other kinds, with nothing after it.</span>
<a id="L81"></a><span class="ln">  81</span>      <span class="hljs-keyword">let</span> operatorDisplay <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;operator:&quot;</span>
<a id="L82"></a><span class="ln">  82</span>  
<a id="L83"></a><span class="ln">  83</span>      <span class="hljs-comment">/// Canonical string form used as the routing/presence key. `Minted`</span>
<a id="L84"></a><span class="ln">  84</span>      <span class="hljs-comment">/// renders VERBATIM (no prefix) so an unbound caller&#39;s resolved key is</span>
<a id="L85"></a><span class="ln">  85</span>      <span class="hljs-comment">/// byte-identical to its plain name — every existing name-keyed</span>
<a id="L86"></a><span class="ln">  86</span>      <span class="hljs-comment">/// dictionary entry (tests included) keeps working unchanged. `Mcp` and</span>
<a id="L87"></a><span class="ln">  87</span>      <span class="hljs-comment">/// `Browser` get distinguishing prefixes so two different connections</span>
<a id="L88"></a><span class="ln">  88</span>      <span class="hljs-comment">/// can never collide with each other OR with a Minted name, even when</span>
<a id="L89"></a><span class="ln">  89</span>      <span class="hljs-comment">/// their self-declared display names are identical.</span>
<a id="L90"></a><span class="ln">  90</span>      <span class="hljs-keyword">let</span> display <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L91"></a><span class="ln">  91</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Browser</span> clientId <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;browser:%s&quot;</span> clientId
<a id="L92"></a><span class="ln">  92</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Mcp</span> connection <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;mcp:%s&quot;</span> (publicConnectionId connection)
<a id="L93"></a><span class="ln">  93</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Capability</span> fingerprint <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;cap:%s&quot;</span> fingerprint
<a id="L94"></a><span class="ln">  94</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Operator</span> <span class="hljs-symbol">-&gt;</span> operatorDisplay
<a id="L95"></a><span class="ln">  95</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Minted</span> id <span class="hljs-symbol">-&gt;</span> id
<a id="L96"></a><span class="ln">  96</span>  
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-comment">/// The exact inverse of `display`. `Minted` renders verbatim, so anything without a recognized prefix</span>
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-comment">/// reads back as `Minted`: total, no parse failure. The operator is the whole text `operator:` and</span>
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-comment">/// nothing after it, so a name that merely starts with it is a name.</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-keyword">let</span> ofDisplay (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">MemberId</span> <span class="hljs-symbol">=</span>
<a id="L101"></a><span class="ln"> 101</span>        <span class="hljs-keyword">let</span> after (prefix<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> raw.<span class="hljs-title">Substring</span> prefix.<span class="hljs-title">Length</span>
<a id="L102"></a><span class="ln"> 102</span>        <span class="hljs-keyword">match</span> raw <span class="hljs-keyword">with</span>
<a id="L103"></a><span class="ln"> 103</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-keyword">when</span> raw <span class="hljs-symbol">=</span> operatorDisplay <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Operator</span>
<a id="L104"></a><span class="ln"> 104</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-keyword">when</span> raw.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;browser:&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Browser</span>(after <span class="hljs-string">&quot;browser:&quot;</span>)
<a id="L105"></a><span class="ln"> 105</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-keyword">when</span> raw.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;mcp:&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Mcp</span>(after <span class="hljs-string">&quot;mcp:&quot;</span>)
<a id="L106"></a><span class="ln"> 106</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-keyword">when</span> raw.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;cap:&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Capability</span>(after <span class="hljs-string">&quot;cap:&quot;</span>)
<a id="L107"></a><span class="ln"> 107</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Minted</span> raw
<a id="L108"></a><span class="ln"> 108</span>  
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-comment">/// Why a client key the edge was given cannot be one.</span>
<a id="L110"></a><span class="ln"> 110</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ClientKeyRefusal</span> <span class="hljs-symbol">=</span>
<a id="L112"></a><span class="ln"> 112</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Blank</span>
<a id="L113"></a><span class="ln"> 113</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WrongLength</span> <span class="hljs-keyword">of</span> actual<span class="hljs-symbol">:</span> int
<a id="L114"></a><span class="ln"> 114</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotBase64Url</span>
<a id="L115"></a><span class="ln"> 115</span>  
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-comment">/// The key a stdio bridge holds for the life of its process and presents on every request it forwards, so the</span>
<a id="L117"></a><span class="ln"> 117</span>    <span class="hljs-comment">/// daemon can tell that the same client came back after a reconnect or a daemon restart. The MCP session id cannot</span>
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-comment">/// say so: the daemon mints a new one each time the bridge re-initializes, and the member id used to be a</span>
<a id="L119"></a><span class="ln"> 119</span>    <span class="hljs-comment">/// fingerprint of that id, so a restart made the conductor a stranger to its own seat.</span>
<a id="L120"></a><span class="ln"> 120</span>    <span class="hljs-comment">///</span>
<a id="L121"></a><span class="ln"> 121</span>    <span class="hljs-comment">/// The key is a bearer secret held by the bridge process, as the session id was. The daemon turns it into a member</span>
<a id="L122"></a><span class="ln"> 122</span>    <span class="hljs-comment">/// id at its HTTP edge and carries only the id from there on, so the key itself is in no claim, status text,</span>
<a id="L123"></a><span class="ln"> 123</span>    <span class="hljs-comment">/// ledger row or log line.</span>
<a id="L124"></a><span class="ln"> 124</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">ClientKey</span> <span class="hljs-symbol">=</span>
<a id="L125"></a><span class="ln"> 125</span>      <span class="hljs-comment">/// The HTTP header the bridge sends it in, on every request, including the ones after it re-initializes.</span>
<a id="L126"></a><span class="ln"> 126</span>      <span class="hljs-keyword">let</span> headerName <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;X-SageFs-Client-Key&quot;</span>
<a id="L127"></a><span class="ln"> 127</span>      <span class="hljs-comment">/// The claim the daemon&#39;s edge puts the derived member id in, for the MCP request filter to read.</span>
<a id="L128"></a><span class="ln"> 128</span>      <span class="hljs-keyword">let</span> claimType <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;urn:sagefs:client-key-member&quot;</span>
<a id="L129"></a><span class="ln"> 129</span>      <span class="hljs-comment">/// 256 bits.</span>
<a id="L130"></a><span class="ln"> 130</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> randomBytes <span class="hljs-symbol">=</span> <span class="hljs-number">32</span>
<a id="L131"></a><span class="ln"> 131</span>      <span class="hljs-comment">/// 32 bytes in base64url without padding.</span>
<a id="L132"></a><span class="ln"> 132</span>      <span class="hljs-keyword">let</span> length <span class="hljs-symbol">=</span> <span class="hljs-number">43</span>
<a id="L133"></a><span class="ln"> 133</span>  
<a id="L134"></a><span class="ln"> 134</span>      <span class="hljs-keyword">let</span> generate () <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L135"></a><span class="ln"> 135</span>        <span class="hljs-title">System</span>.<span class="hljs-title">Security</span>.<span class="hljs-title">Cryptography</span>.<span class="hljs-title">RandomNumberGenerator</span>.<span class="hljs-title">GetBytes</span> randomBytes
<a id="L136"></a><span class="ln"> 136</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Convert</span>.<span class="hljs-title">ToBase64String</span>
<a id="L137"></a><span class="ln"> 137</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">fun</span> text <span class="hljs-symbol">-&gt;</span> text.<span class="hljs-title">TrimEnd</span>(&#39;<span class="hljs-symbol">=</span>&#39;).<span class="hljs-title">Replace</span>(&#39;<span class="hljs-symbol">+</span>&#39;, &#39;<span class="hljs-symbol">-</span>&#39;).<span class="hljs-title">Replace</span>(&#39;<span class="hljs-symbol">/</span>&#39;, &#39;_&#39;)
<a id="L138"></a><span class="ln"> 138</span>  
<a id="L139"></a><span class="ln"> 139</span>      <span class="hljs-comment">/// The member a key names, or why it names none. A key that is present and wrong is refused at the edge: the</span>
<a id="L140"></a><span class="ln"> 140</span>      <span class="hljs-comment">/// request is not quietly treated as the session&#39;s own member, because that would split one client in two.</span>
<a id="L141"></a><span class="ln"> 141</span>      <span class="hljs-keyword">let</span> toMemberId (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberId</span>, <span class="hljs-title">ClientKeyRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L142"></a><span class="ln"> 142</span>        <span class="hljs-keyword">match</span> raw <span class="hljs-keyword">with</span>
<a id="L143"></a><span class="ln"> 143</span>        <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> <span class="hljs-title">ClientKeyRefusal</span>.<span class="hljs-title">Blank</span>
<a id="L144"></a><span class="ln"> 144</span>        <span class="hljs-symbol">|</span> text <span class="hljs-keyword">when</span> <span class="hljs-title">System</span>.<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> text <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> <span class="hljs-title">ClientKeyRefusal</span>.<span class="hljs-title">Blank</span>
<a id="L145"></a><span class="ln"> 145</span>        <span class="hljs-symbol">|</span> text <span class="hljs-keyword">when</span> text.<span class="hljs-title">Length</span> <span class="hljs-symbol">&lt;&gt;</span> length <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span>(<span class="hljs-title">ClientKeyRefusal</span>.<span class="hljs-title">WrongLength</span> text.<span class="hljs-title">Length</span>)
<a id="L146"></a><span class="ln"> 146</span>        <span class="hljs-symbol">|</span> text <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> (text <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.forall (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Char</span>.<span class="hljs-title">IsAsciiLetterOrDigit</span> c <span class="hljs-symbol">||</span> c <span class="hljs-symbol">=</span> &#39;<span class="hljs-symbol">-</span>&#39; <span class="hljs-symbol">||</span> c <span class="hljs-symbol">=</span> &#39;_&#39;)) <span class="hljs-symbol">-&gt;</span>
<a id="L147"></a><span class="ln"> 147</span>          <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> <span class="hljs-title">ClientKeyRefusal</span>.<span class="hljs-title">NotBase64Url</span>
<a id="L148"></a><span class="ln"> 148</span>        <span class="hljs-symbol">|</span> text <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span>(<span class="hljs-title">MemberId</span>.ofClientKey text)
<a id="L149"></a><span class="ln"> 149</span>  
<a id="L150"></a><span class="ln"> 150</span>      <span class="hljs-keyword">let</span> describe (refusal<span class="hljs-symbol">:</span> <span class="hljs-title">ClientKeyRefusal</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L151"></a><span class="ln"> 151</span>        <span class="hljs-keyword">match</span> refusal <span class="hljs-keyword">with</span>
<a id="L152"></a><span class="ln"> 152</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClientKeyRefusal</span>.<span class="hljs-title">Blank</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;the client key is blank&quot;</span>
<a id="L153"></a><span class="ln"> 153</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClientKeyRefusal</span>.<span class="hljs-title">WrongLength</span> actual <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;the client key is %d characters, not the %d a bridge generates&quot;</span> actual length
<a id="L154"></a><span class="ln"> 154</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ClientKeyRefusal</span>.<span class="hljs-title">NotBase64Url</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;the client key holds a character outside A-Z, a-z, 0-9, &#39;-&#39; and &#39;_&#39;&quot;</span>
<a id="L155"></a><span class="ln"> 155</span>  
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-comment">/// Which name a call&#39;s member id comes from, strongest first. A member token IS the member, so sub-agents sharing</span>
<a id="L157"></a><span class="ln"> 157</span>    <span class="hljs-comment">/// one connection are as many members as they have tokens. Without one, a bridge&#39;s client key names the client</span>
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-comment">/// across reconnects. Without that, the connection&#39;s own session id does, as it did before the key existed (HTTP</span>
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-comment">/// clients, `sagefs call`). With none of them the caller-supplied name is all there is.</span>
<a id="L160"></a><span class="ln"> 160</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">ConnectionIdentity</span> <span class="hljs-symbol">=</span>
<a id="L161"></a><span class="ln"> 161</span>      <span class="hljs-keyword">let</span> resolve (capability<span class="hljs-symbol">:</span> <span class="hljs-title">MemberId</span> option) (clientKey<span class="hljs-symbol">:</span> <span class="hljs-title">MemberId</span> option) (transportHandle<span class="hljs-symbol">:</span> string option) (agentName<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">MemberId</span> <span class="hljs-symbol">=</span>
<a id="L162"></a><span class="ln"> 162</span>        <span class="hljs-keyword">match</span> capability, clientKey, transportHandle <span class="hljs-keyword">with</span>
<a id="L163"></a><span class="ln"> 163</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> who, _, _ <span class="hljs-symbol">-&gt;</span> who
<a id="L164"></a><span class="ln"> 164</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">Some</span> who, _ <span class="hljs-symbol">-&gt;</span> who
<a id="L165"></a><span class="ln"> 165</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">None</span>, <span class="hljs-title">Some</span> handle <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">System</span>.<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> handle) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">MemberId</span>.ofConnectionHandle handle
<a id="L166"></a><span class="ln"> 166</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">None</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">MemberId</span>.<span class="hljs-title">Minted</span> agentName
<a id="L167"></a><span class="ln"> 167</span>  
</pre></body></html>