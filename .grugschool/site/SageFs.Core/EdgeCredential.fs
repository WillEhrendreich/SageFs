<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/EdgeCredential.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/EdgeCredential.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Capability</span>
<a id="L5"></a><span class="ln">   5</span>  
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// What the daemon&#39;s HTTP edge makes of the `Authorization` header, and whether a route accepts it.</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">///</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// Slice 0 of docs/plans/a-token-for-every-daemon-call.md. Two kinds of credential exist: the operator&#39;s</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// (the person and their launcher: `sfo_` plus 43 base64url characters, kept in `operator.token`) and a</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// member token (`sfm_`, what `mint_member` hands out). A route is either `Open`, as every route is today,</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// or `OperatorOnly`. The decision is pure: the edge hands it the header and the hash it holds, and turns</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// the answer into a status and a body.</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">///</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// A refusal for a credential that was PRESENTED and cannot be used is a 403, the same status #182 uses for</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// a token the daemon cannot resolve, because it is the one that makes a client&#39;s header helper run again.</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// A refusal for no credential at all is a 401.</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">EdgeCredential</span> <span class="hljs-symbol">=</span>
<a id="L18"></a><span class="ln">  18</span>  
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-comment">/// The operator credential&#39;s text: shape, and the one place a candidate is judged well formed.</span>
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">OperatorCredential</span> <span class="hljs-symbol">=</span>
<a id="L21"></a><span class="ln">  21</span>      <span class="hljs-comment">/// Every operator credential starts with this, so a leaked one is recognizable in a log or a scanner.</span>
<a id="L22"></a><span class="ln">  22</span>      <span class="hljs-keyword">let</span> prefix <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;sfo_&quot;</span>
<a id="L23"></a><span class="ln">  23</span>  
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-comment">/// How many random bytes a credential is made of.</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-keyword">let</span> entropyBytes <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span> <span class="hljs-number">32</span>
<a id="L26"></a><span class="ln">  26</span>  
<a id="L27"></a><span class="ln">  27</span>      <span class="hljs-comment">/// 32 bytes in base64url without padding.</span>
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-keyword">let</span> encodedLength <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span> <span class="hljs-number">43</span>
<a id="L29"></a><span class="ln">  29</span>  
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-comment">/// The credential text for `entropy`. Pure: the edge draws the bytes from a cryptographic source.</span>
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-keyword">let</span> ofEntropy (entropy<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L32"></a><span class="ln">  32</span>        prefix <span class="hljs-symbol">+</span> <span class="hljs-title">Convert</span>.<span class="hljs-title">ToBase64String</span>(entropy).<span class="hljs-title">TrimEnd</span>(&#39;<span class="hljs-symbol">=</span>&#39;).<span class="hljs-title">Replace</span>(&#39;<span class="hljs-symbol">+</span>&#39;, &#39;<span class="hljs-symbol">-</span>&#39;).<span class="hljs-title">Replace</span>(&#39;<span class="hljs-symbol">/</span>&#39;, &#39;_&#39;)
<a id="L33"></a><span class="ln">  33</span>  
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-keyword">let</span> isBase64Url (c<span class="hljs-symbol">:</span> char) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L35"></a><span class="ln">  35</span>        <span class="hljs-title">Char</span>.<span class="hljs-title">IsAsciiLetterOrDigit</span> c <span class="hljs-symbol">||</span> c <span class="hljs-symbol">=</span> &#39;<span class="hljs-symbol">-</span>&#39; <span class="hljs-symbol">||</span> c <span class="hljs-symbol">=</span> &#39;_&#39;
<a id="L36"></a><span class="ln">  36</span>  
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-comment">/// Whether `raw` is exactly the prefix and `encodedLength` base64url characters.</span>
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-keyword">let</span> isWellFormed (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L39"></a><span class="ln">  39</span>        <span class="hljs-keyword">match</span> isNull raw <span class="hljs-keyword">with</span>
<a id="L40"></a><span class="ln">  40</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L41"></a><span class="ln">  41</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L42"></a><span class="ln">  42</span>          raw.<span class="hljs-title">StartsWith</span>(prefix, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>)
<a id="L43"></a><span class="ln">  43</span>          <span class="hljs-symbol">&amp;&amp;</span> raw.<span class="hljs-title">Length</span> <span class="hljs-symbol">=</span> prefix.<span class="hljs-title">Length</span> <span class="hljs-symbol">+</span> encodedLength
<a id="L44"></a><span class="ln">  44</span>          <span class="hljs-symbol">&amp;&amp;</span> raw.<span class="hljs-title">Substring</span>(prefix.<span class="hljs-title">Length</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.forall isBase64Url
<a id="L45"></a><span class="ln">  45</span>  
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-comment">/// SHA-256 of an operator credential, lowercase hex. The only form of the credential the daemon keeps in</span>
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-comment">/// memory. Opaque: only `ofCredential` and `tryOfHex` make one.</span>
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">OperatorHash</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> <span class="hljs-title">OperatorHash</span> <span class="hljs-keyword">of</span> string
<a id="L49"></a><span class="ln">  49</span>  
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">OperatorHash</span> <span class="hljs-symbol">=</span>
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-keyword">let</span> ofCredential (credential<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">OperatorHash</span> <span class="hljs-symbol">=</span>
<a id="L52"></a><span class="ln">  52</span>        <span class="hljs-keyword">let</span> digest <span class="hljs-symbol">=</span> <span class="hljs-title">Security</span>.<span class="hljs-title">Cryptography</span>.<span class="hljs-title">SHA256</span>.<span class="hljs-title">HashData</span>(<span class="hljs-title">Text</span>.<span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>.<span class="hljs-title">GetBytes</span> credential)
<a id="L53"></a><span class="ln">  53</span>        <span class="hljs-title">OperatorHash</span>(digest <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> b <span class="hljs-symbol">-&gt;</span> b.<span class="hljs-title">ToString</span> <span class="hljs-string">&quot;x2&quot;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;&quot;</span>)
<a id="L54"></a><span class="ln">  54</span>  
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-keyword">let</span> value (<span class="hljs-title">OperatorHash</span> hex) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> hex
<a id="L56"></a><span class="ln">  56</span>  
<a id="L57"></a><span class="ln">  57</span>    <span class="hljs-comment">/// Why an `Authorization` header could not be read as a credential.</span>
<a id="L58"></a><span class="ln">  58</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Unreadability</span> <span class="hljs-symbol">=</span>
<a id="L60"></a><span class="ln">  60</span>      <span class="hljs-comment">/// The scheme is not `Bearer`.</span>
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotBearer</span>
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-comment">/// `Bearer` with nothing after it.</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EmptyCredential</span>
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-comment">/// The credential starts with neither `sfo_` nor `sfm_`, or is far longer than any credential.</span>
<a id="L65"></a><span class="ln">  65</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">UnknownPrefix</span>
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-comment">/// It starts with `sfo_` and is not exactly the shape of an operator credential.</span>
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">MalformedOperator</span>
<a id="L68"></a><span class="ln">  68</span>  
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-comment">/// What a request presented. There is no case that carries a raw credential.</span>
<a id="L70"></a><span class="ln">  70</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Presented</span> <span class="hljs-symbol">=</span>
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Nothing</span>
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Operator</span> <span class="hljs-keyword">of</span> <span class="hljs-title">OperatorHash</span>
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Member</span> <span class="hljs-keyword">of</span> <span class="hljs-title">TokenHash</span>
<a id="L75"></a><span class="ln">  75</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unreadable</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Unreadability</span>
<a id="L76"></a><span class="ln">  76</span>  
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Presented</span> <span class="hljs-symbol">=</span>
<a id="L78"></a><span class="ln">  78</span>      <span class="hljs-keyword">let</span> bearerScheme <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Bearer&quot;</span>
<a id="L79"></a><span class="ln">  79</span>  
<a id="L80"></a><span class="ln">  80</span>      <span class="hljs-comment">/// What the `Authorization` header value presents. A header that is there and cannot be read is</span>
<a id="L81"></a><span class="ln">  81</span>      <span class="hljs-comment">/// `Unreadable` with the reason, never `Nothing`: a malformed credential must be refused, not ignored.</span>
<a id="L82"></a><span class="ln">  82</span>      <span class="hljs-keyword">let</span> ofAuthorization (header<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">:</span> <span class="hljs-title">Presented</span> <span class="hljs-symbol">=</span>
<a id="L83"></a><span class="ln">  83</span>        <span class="hljs-keyword">match</span> header <span class="hljs-keyword">with</span>
<a id="L84"></a><span class="ln">  84</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Nothing</span>
<a id="L85"></a><span class="ln">  85</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> value <span class="hljs-symbol">-&gt;</span>
<a id="L86"></a><span class="ln">  86</span>          <span class="hljs-keyword">match</span> value.<span class="hljs-title">Trim</span>() <span class="hljs-keyword">with</span>
<a id="L87"></a><span class="ln">  87</span>          <span class="hljs-symbol">|</span> trimmed <span class="hljs-keyword">when</span> trimmed.<span class="hljs-title">Length</span> <span class="hljs-symbol">&lt;</span> bearerScheme.<span class="hljs-title">Length</span> <span class="hljs-symbol">||</span> <span class="hljs-keyword">not</span> (trimmed.<span class="hljs-title">StartsWith</span>(bearerScheme, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>)) <span class="hljs-symbol">-&gt;</span>
<a id="L88"></a><span class="ln">  88</span>            <span class="hljs-title">Presented</span>.<span class="hljs-title">Unreadable</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">NotBearer</span>
<a id="L89"></a><span class="ln">  89</span>          <span class="hljs-symbol">|</span> trimmed <span class="hljs-keyword">when</span> trimmed.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> bearerScheme.<span class="hljs-title">Length</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">Char</span>.<span class="hljs-title">IsWhiteSpace</span> trimmed.[bearerScheme.<span class="hljs-title">Length</span>]) <span class="hljs-symbol">-&gt;</span>
<a id="L90"></a><span class="ln">  90</span>            <span class="hljs-title">Presented</span>.<span class="hljs-title">Unreadable</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">NotBearer</span>
<a id="L91"></a><span class="ln">  91</span>          <span class="hljs-symbol">|</span> trimmed <span class="hljs-symbol">-&gt;</span>
<a id="L92"></a><span class="ln">  92</span>            <span class="hljs-keyword">let</span> credential <span class="hljs-symbol">=</span> trimmed.<span class="hljs-title">Substring</span>(bearerScheme.<span class="hljs-title">Length</span>).<span class="hljs-title">Trim</span>()
<a id="L93"></a><span class="ln">  93</span>            <span class="hljs-keyword">match</span> credential <span class="hljs-keyword">with</span>
<a id="L94"></a><span class="ln">  94</span>            <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Unreadable</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">EmptyCredential</span>
<a id="L95"></a><span class="ln">  95</span>            <span class="hljs-symbol">|</span> raw <span class="hljs-keyword">when</span> raw.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-title">CapabilityTransport</span>.maxTokenLength <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Unreadable</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">UnknownPrefix</span>
<a id="L96"></a><span class="ln">  96</span>            <span class="hljs-symbol">|</span> raw <span class="hljs-keyword">when</span> raw.<span class="hljs-title">StartsWith</span>(<span class="hljs-title">OperatorCredential</span>.prefix, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L97"></a><span class="ln">  97</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">OperatorCredential</span>.isWellFormed raw <span class="hljs-keyword">with</span>
<a id="L98"></a><span class="ln">  98</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Operator</span>(<span class="hljs-title">OperatorHash</span>.ofCredential raw)
<a id="L99"></a><span class="ln">  99</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Unreadable</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">MalformedOperator</span>
<a id="L100"></a><span class="ln"> 100</span>            <span class="hljs-symbol">|</span> raw <span class="hljs-keyword">when</span> raw.<span class="hljs-title">StartsWith</span>(<span class="hljs-title">Token</span>.prefix, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Member</span>(<span class="hljs-title">TokenHash</span>.ofToken raw)
<a id="L101"></a><span class="ln"> 101</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Unreadable</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">UnknownPrefix</span>
<a id="L102"></a><span class="ln"> 102</span>  
<a id="L103"></a><span class="ln"> 103</span>    <span class="hljs-comment">/// What a route needs. Every route is `Open` today; a route is moved to `OperatorOnly` one at a time,</span>
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-comment">/// and a ratchet counts the `Open` ones.</span>
<a id="L105"></a><span class="ln"> 105</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L106"></a><span class="ln"> 106</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">EdgeAccess</span> <span class="hljs-symbol">=</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Open</span>
<a id="L108"></a><span class="ln"> 108</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OperatorOnly</span>
<a id="L109"></a><span class="ln"> 109</span>  
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-comment">/// Who the edge recognized the caller as.</span>
<a id="L111"></a><span class="ln"> 111</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Principal</span> <span class="hljs-symbol">=</span>
<a id="L113"></a><span class="ln"> 113</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Anonymous</span>
<a id="L114"></a><span class="ln"> 114</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Operator</span>
<a id="L115"></a><span class="ln"> 115</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Member</span> <span class="hljs-keyword">of</span> <span class="hljs-title">TokenHash</span>
<a id="L116"></a><span class="ln"> 116</span>  
<a id="L117"></a><span class="ln"> 117</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">EdgeRefusal</span> <span class="hljs-symbol">=</span>
<a id="L119"></a><span class="ln"> 119</span>      <span class="hljs-comment">/// The route needs the operator and the request carried no credential.</span>
<a id="L120"></a><span class="ln"> 120</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NoCredential</span>
<a id="L121"></a><span class="ln"> 121</span>      <span class="hljs-comment">/// A member token reached an operator-only route. A member token is never an operator.</span>
<a id="L122"></a><span class="ln"> 122</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">MemberNotAllowed</span>
<a id="L123"></a><span class="ln"> 123</span>      <span class="hljs-comment">/// An operator-shaped credential that is not the daemon&#39;s own (an old one, or another daemon&#39;s).</span>
<a id="L124"></a><span class="ln"> 124</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OperatorNotRecognized</span>
<a id="L125"></a><span class="ln"> 125</span>      <span class="hljs-comment">/// A header was present and could not be read.</span>
<a id="L126"></a><span class="ln"> 126</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">UnreadableCredential</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Unreadability</span>
<a id="L127"></a><span class="ln"> 127</span>  
<a id="L128"></a><span class="ln"> 128</span>    <span class="hljs-comment">/// Whether `presented` may use a route that needs `access`, given the hash of the daemon&#39;s own operator</span>
<a id="L129"></a><span class="ln"> 129</span>    <span class="hljs-comment">/// credential. Total: every presentation and every access has an answer. An `Open` route admits</span>
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-comment">/// everything and says who the caller was recognized as; an `OperatorOnly` route admits exactly the</span>
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-comment">/// daemon&#39;s own hash.</span>
<a id="L132"></a><span class="ln"> 132</span>    <span class="hljs-keyword">let</span> decide (expected<span class="hljs-symbol">:</span> <span class="hljs-title">OperatorHash</span>) (presented<span class="hljs-symbol">:</span> <span class="hljs-title">Presented</span>) (access<span class="hljs-symbol">:</span> <span class="hljs-title">EdgeAccess</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Principal</span>, <span class="hljs-title">EdgeRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L133"></a><span class="ln"> 133</span>      <span class="hljs-keyword">match</span> access <span class="hljs-keyword">with</span>
<a id="L134"></a><span class="ln"> 134</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeAccess</span>.<span class="hljs-title">Open</span> <span class="hljs-symbol">-&gt;</span>
<a id="L135"></a><span class="ln"> 135</span>        <span class="hljs-keyword">match</span> presented <span class="hljs-keyword">with</span>
<a id="L136"></a><span class="ln"> 136</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Operator</span> hash <span class="hljs-keyword">when</span> hash <span class="hljs-symbol">=</span> expected <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> <span class="hljs-title">Principal</span>.<span class="hljs-title">Operator</span>
<a id="L137"></a><span class="ln"> 137</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Member</span> hash <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(<span class="hljs-title">Principal</span>.<span class="hljs-title">Member</span> hash)
<a id="L138"></a><span class="ln"> 138</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Operator</span> _
<a id="L139"></a><span class="ln"> 139</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Nothing</span>
<a id="L140"></a><span class="ln"> 140</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Unreadable</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> <span class="hljs-title">Principal</span>.<span class="hljs-title">Anonymous</span>
<a id="L141"></a><span class="ln"> 141</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeAccess</span>.<span class="hljs-title">OperatorOnly</span> <span class="hljs-symbol">-&gt;</span>
<a id="L142"></a><span class="ln"> 142</span>        <span class="hljs-keyword">match</span> presented <span class="hljs-keyword">with</span>
<a id="L143"></a><span class="ln"> 143</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Operator</span> hash <span class="hljs-keyword">when</span> hash <span class="hljs-symbol">=</span> expected <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> <span class="hljs-title">Principal</span>.<span class="hljs-title">Operator</span>
<a id="L144"></a><span class="ln"> 144</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Operator</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">OperatorNotRecognized</span>
<a id="L145"></a><span class="ln"> 145</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Member</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">MemberNotAllowed</span>
<a id="L146"></a><span class="ln"> 146</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Nothing</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">NoCredential</span>
<a id="L147"></a><span class="ln"> 147</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Unreadable</span> why <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">UnreadableCredential</span> why)
<a id="L148"></a><span class="ln"> 148</span>  
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-comment">/// The two statuses a refusal takes. The edge turns each into its number.</span>
<a id="L150"></a><span class="ln"> 150</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">EdgeStatus</span> <span class="hljs-symbol">=</span>
<a id="L152"></a><span class="ln"> 152</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unauthorized</span>
<a id="L153"></a><span class="ln"> 153</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Forbidden</span>
<a id="L154"></a><span class="ln"> 154</span>  
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">EdgeRefusal</span> <span class="hljs-symbol">=</span>
<a id="L156"></a><span class="ln"> 156</span>      <span class="hljs-comment">/// No credential is a 401: nothing was presented, so there is nothing to refresh. A credential that was</span>
<a id="L157"></a><span class="ln"> 157</span>      <span class="hljs-comment">/// presented and cannot be used is a 403, as for a member token the daemon cannot resolve (#182).</span>
<a id="L158"></a><span class="ln"> 158</span>      <span class="hljs-keyword">let</span> statusOf (refusal<span class="hljs-symbol">:</span> <span class="hljs-title">EdgeRefusal</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">EdgeStatus</span> <span class="hljs-symbol">=</span>
<a id="L159"></a><span class="ln"> 159</span>        <span class="hljs-keyword">match</span> refusal <span class="hljs-keyword">with</span>
<a id="L160"></a><span class="ln"> 160</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">NoCredential</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">EdgeStatus</span>.<span class="hljs-title">Unauthorized</span>
<a id="L161"></a><span class="ln"> 161</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">MemberNotAllowed</span>
<a id="L162"></a><span class="ln"> 162</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">OperatorNotRecognized</span>
<a id="L163"></a><span class="ln"> 163</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">UnreadableCredential</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">EdgeStatus</span>.<span class="hljs-title">Forbidden</span>
<a id="L164"></a><span class="ln"> 164</span>  
<a id="L165"></a><span class="ln"> 165</span>      <span class="hljs-comment">/// The `error` field of a refusal body: OAuth&#39;s own names where they fit (RFC 6750), so a client that reads the</span>
<a id="L166"></a><span class="ln"> 166</span>      <span class="hljs-comment">/// vocabulary reads it here.</span>
<a id="L167"></a><span class="ln"> 167</span>      <span class="hljs-keyword">let</span> errorCode (refusal<span class="hljs-symbol">:</span> <span class="hljs-title">EdgeRefusal</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L168"></a><span class="ln"> 168</span>        <span class="hljs-keyword">match</span> refusal <span class="hljs-keyword">with</span>
<a id="L169"></a><span class="ln"> 169</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">NoCredential</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;unauthorized&quot;</span>
<a id="L170"></a><span class="ln"> 170</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">MemberNotAllowed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;insufficient_scope&quot;</span>
<a id="L171"></a><span class="ln"> 171</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">OperatorNotRecognized</span>
<a id="L172"></a><span class="ln"> 172</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">UnreadableCredential</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;invalid_token&quot;</span>
<a id="L173"></a><span class="ln"> 173</span>  
<a id="L174"></a><span class="ln"> 174</span>      <span class="hljs-keyword">let</span> unreadableName (why<span class="hljs-symbol">:</span> <span class="hljs-title">Unreadability</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L175"></a><span class="ln"> 175</span>        <span class="hljs-keyword">match</span> why <span class="hljs-keyword">with</span>
<a id="L176"></a><span class="ln"> 176</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">NotBearer</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;not_bearer&quot;</span>
<a id="L177"></a><span class="ln"> 177</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">EmptyCredential</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;empty_credential&quot;</span>
<a id="L178"></a><span class="ln"> 178</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">UnknownPrefix</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;unknown_prefix&quot;</span>
<a id="L179"></a><span class="ln"> 179</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">MalformedOperator</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;malformed_operator&quot;</span>
<a id="L180"></a><span class="ln"> 180</span>  
<a id="L181"></a><span class="ln"> 181</span>      <span class="hljs-comment">/// The `case` field of the refusal body, one name per refusal.</span>
<a id="L182"></a><span class="ln"> 182</span>      <span class="hljs-keyword">let</span> caseName (refusal<span class="hljs-symbol">:</span> <span class="hljs-title">EdgeRefusal</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L183"></a><span class="ln"> 183</span>        <span class="hljs-keyword">match</span> refusal <span class="hljs-keyword">with</span>
<a id="L184"></a><span class="ln"> 184</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">NoCredential</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;no_credential&quot;</span>
<a id="L185"></a><span class="ln"> 185</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">MemberNotAllowed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;member_not_allowed&quot;</span>
<a id="L186"></a><span class="ln"> 186</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">OperatorNotRecognized</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;operator_not_recognized&quot;</span>
<a id="L187"></a><span class="ln"> 187</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">UnreadableCredential</span> why <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;unreadable_%s&quot;</span> (unreadableName why)
<a id="L188"></a><span class="ln"> 188</span>  
<a id="L189"></a><span class="ln"> 189</span>      <span class="hljs-comment">/// What happened, in a sentence that names no credential.</span>
<a id="L190"></a><span class="ln"> 190</span>      <span class="hljs-keyword">let</span> message (refusal<span class="hljs-symbol">:</span> <span class="hljs-title">EdgeRefusal</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L191"></a><span class="ln"> 191</span>        <span class="hljs-keyword">match</span> refusal <span class="hljs-keyword">with</span>
<a id="L192"></a><span class="ln"> 192</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">NoCredential</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;This route needs the operator credential and the request carried none.&quot;</span>
<a id="L193"></a><span class="ln"> 193</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">MemberNotAllowed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;This route is for the operator. A member token cannot use it, whatever its role.&quot;</span>
<a id="L194"></a><span class="ln"> 194</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">OperatorNotRecognized</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;The operator credential in the request is not this daemon&#39;s. It may be from before operator.token was replaced, or from another daemon.&quot;</span>
<a id="L195"></a><span class="ln"> 195</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">UnreadableCredential</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">NotBearer</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;The Authorization header is not a Bearer credential.&quot;</span>
<a id="L196"></a><span class="ln"> 196</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">UnreadableCredential</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">EmptyCredential</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;The Authorization header says Bearer and carries no credential. An environment variable that was never set is the usual cause.&quot;</span>
<a id="L197"></a><span class="ln"> 197</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">UnreadableCredential</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">UnknownPrefix</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;The credential in the Authorization header starts with neither sfo_ nor sfm_, or is far longer than any credential.&quot;</span>
<a id="L198"></a><span class="ln"> 198</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">UnreadableCredential</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">MalformedOperator</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;The credential starts with sfo_ and is not the shape of an operator credential. It is probably cut short.&quot;</span>
<a id="L199"></a><span class="ln"> 199</span>  
<a id="L200"></a><span class="ln"> 200</span>      <span class="hljs-comment">/// What the caller should do next.</span>
<a id="L201"></a><span class="ln"> 201</span>      <span class="hljs-keyword">let</span> suggestedAction (refusal<span class="hljs-symbol">:</span> <span class="hljs-title">EdgeRefusal</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L202"></a><span class="ln"> 202</span>        <span class="hljs-keyword">match</span> refusal <span class="hljs-keyword">with</span>
<a id="L203"></a><span class="ln"> 203</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">NoCredential</span>
<a id="L204"></a><span class="ln"> 204</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">UnreadableCredential</span> _
<a id="L205"></a><span class="ln"> 205</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">OperatorNotRecognized</span> <span class="hljs-symbol">-&gt;</span>
<a id="L206"></a><span class="ln"> 206</span>          <span class="hljs-string">&quot;Send the contents of operator.token from the daemon&#39;s data directory as &#39;Authorization: Bearer &lt;credential&gt;&#39;, or run &#39;sagefs member mint&#39; on the machine the daemon runs on.&quot;</span>
<a id="L207"></a><span class="ln"> 207</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">MemberNotAllowed</span> <span class="hljs-symbol">-&gt;</span>
<a id="L208"></a><span class="ln"> 208</span>          <span class="hljs-string">&quot;Ask the person running the daemon to mint the token with &#39;sagefs member mint&#39;, which reads operator.token.&quot;</span>
<a id="L209"></a><span class="ln"> 209</span>  
<a id="L210"></a><span class="ln"> 210</span>    <span class="hljs-comment">/// What the edge writes on a request&#39;s principal about the operator credential, for the MCP request filters to</span>
<a id="L211"></a><span class="ln"> 211</span>    <span class="hljs-comment">/// read. A request that presented none carries no claim.</span>
<a id="L212"></a><span class="ln"> 212</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L213"></a><span class="ln"> 213</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">OperatorClaim</span> <span class="hljs-symbol">=</span>
<a id="L214"></a><span class="ln"> 214</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Recognized</span>
<a id="L215"></a><span class="ln"> 215</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Refused</span>
<a id="L216"></a><span class="ln"> 216</span>  
<a id="L217"></a><span class="ln"> 217</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">OperatorClaim</span> <span class="hljs-symbol">=</span>
<a id="L218"></a><span class="ln"> 218</span>      <span class="hljs-comment">/// The claim that holds the kind. The credential itself goes no further than the edge.</span>
<a id="L219"></a><span class="ln"> 219</span>      <span class="hljs-keyword">let</span> claimType <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;urn:sagefs:operator-credential&quot;</span>
<a id="L220"></a><span class="ln"> 220</span>  
<a id="L221"></a><span class="ln"> 221</span>      <span class="hljs-comment">/// The claim that holds the sentence naming why a credential was refused, for the one tool a refused caller is shown.</span>
<a id="L222"></a><span class="ln"> 222</span>      <span class="hljs-keyword">let</span> refusalClaimType <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;urn:sagefs:operator-credential-refusal&quot;</span>
<a id="L223"></a><span class="ln"> 223</span>  
<a id="L224"></a><span class="ln"> 224</span>      <span class="hljs-keyword">let</span> all <span class="hljs-symbol">:</span> <span class="hljs-title">OperatorClaim</span> list <span class="hljs-symbol">=</span> [ <span class="hljs-title">OperatorClaim</span>.<span class="hljs-title">Recognized</span>; <span class="hljs-title">OperatorClaim</span>.<span class="hljs-title">Refused</span> ]
<a id="L225"></a><span class="ln"> 225</span>  
<a id="L226"></a><span class="ln"> 226</span>      <span class="hljs-keyword">let</span> toValue (claim<span class="hljs-symbol">:</span> <span class="hljs-title">OperatorClaim</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L227"></a><span class="ln"> 227</span>        <span class="hljs-keyword">match</span> claim <span class="hljs-keyword">with</span>
<a id="L228"></a><span class="ln"> 228</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">OperatorClaim</span>.<span class="hljs-title">Recognized</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;recognized&quot;</span>
<a id="L229"></a><span class="ln"> 229</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">OperatorClaim</span>.<span class="hljs-title">Refused</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;refused&quot;</span>
<a id="L230"></a><span class="ln"> 230</span>  
<a id="L231"></a><span class="ln"> 231</span>      <span class="hljs-keyword">let</span> tryOfValue (value<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">OperatorClaim</span> option <span class="hljs-symbol">=</span>
<a id="L232"></a><span class="ln"> 232</span>        all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> claim <span class="hljs-symbol">-&gt;</span> toValue claim <span class="hljs-symbol">=</span> value)
<a id="L233"></a><span class="ln"> 233</span>  
<a id="L234"></a><span class="ln"> 234</span>    <span class="hljs-comment">/// What a request&#39;s `Authorization` header says about the operator door. Only a credential that is shaped like an</span>
<a id="L235"></a><span class="ln"> 235</span>    <span class="hljs-comment">/// operator&#39;s can be refused here: a header that is another scheme, another system&#39;s bearer token or a member token</span>
<a id="L236"></a><span class="ln"> 236</span>    <span class="hljs-comment">/// belongs to someone else, and a refusal would break a client that sends it for its own reasons.</span>
<a id="L237"></a><span class="ln"> 237</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L238"></a><span class="ln"> 238</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">OperatorPresentation</span> <span class="hljs-symbol">=</span>
<a id="L239"></a><span class="ln"> 239</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotPresented</span>
<a id="L240"></a><span class="ln"> 240</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Recognized</span>
<a id="L241"></a><span class="ln"> 241</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Refused</span> <span class="hljs-keyword">of</span> <span class="hljs-title">EdgeRefusal</span>
<a id="L242"></a><span class="ln"> 242</span>  
<a id="L243"></a><span class="ln"> 243</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">OperatorPresentation</span> <span class="hljs-symbol">=</span>
<a id="L244"></a><span class="ln"> 244</span>      <span class="hljs-keyword">let</span> ofAuthorization (expected<span class="hljs-symbol">:</span> <span class="hljs-title">OperatorHash</span>) (header<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">:</span> <span class="hljs-title">OperatorPresentation</span> <span class="hljs-symbol">=</span>
<a id="L245"></a><span class="ln"> 245</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Presented</span>.ofAuthorization header <span class="hljs-keyword">with</span>
<a id="L246"></a><span class="ln"> 246</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Operator</span> hash <span class="hljs-keyword">when</span> hash <span class="hljs-symbol">=</span> expected <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">OperatorPresentation</span>.<span class="hljs-title">Recognized</span>
<a id="L247"></a><span class="ln"> 247</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Operator</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">OperatorPresentation</span>.<span class="hljs-title">Refused</span> <span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">OperatorNotRecognized</span>
<a id="L248"></a><span class="ln"> 248</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Unreadable</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">MalformedOperator</span> <span class="hljs-symbol">-&gt;</span>
<a id="L249"></a><span class="ln"> 249</span>          <span class="hljs-title">OperatorPresentation</span>.<span class="hljs-title">Refused</span>(<span class="hljs-title">EdgeRefusal</span>.<span class="hljs-title">UnreadableCredential</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">MalformedOperator</span>)
<a id="L250"></a><span class="ln"> 250</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Nothing</span>
<a id="L251"></a><span class="ln"> 251</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Member</span> _
<a id="L252"></a><span class="ln"> 252</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Unreadable</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">NotBearer</span>
<a id="L253"></a><span class="ln"> 253</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Unreadable</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">EmptyCredential</span>
<a id="L254"></a><span class="ln"> 254</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Presented</span>.<span class="hljs-title">Unreadable</span> <span class="hljs-title">Unreadability</span>.<span class="hljs-title">UnknownPrefix</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">OperatorPresentation</span>.<span class="hljs-title">NotPresented</span>
<a id="L255"></a><span class="ln"> 255</span>  
<a id="L256"></a><span class="ln"> 256</span>      <span class="hljs-keyword">let</span> claimOf (presentation<span class="hljs-symbol">:</span> <span class="hljs-title">OperatorPresentation</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">OperatorClaim</span> option <span class="hljs-symbol">=</span>
<a id="L257"></a><span class="ln"> 257</span>        <span class="hljs-keyword">match</span> presentation <span class="hljs-keyword">with</span>
<a id="L258"></a><span class="ln"> 258</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">OperatorPresentation</span>.<span class="hljs-title">NotPresented</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L259"></a><span class="ln"> 259</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">OperatorPresentation</span>.<span class="hljs-title">Recognized</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">OperatorClaim</span>.<span class="hljs-title">Recognized</span>
<a id="L260"></a><span class="ln"> 260</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">OperatorPresentation</span>.<span class="hljs-title">Refused</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">OperatorClaim</span>.<span class="hljs-title">Refused</span>
<a id="L261"></a><span class="ln"> 261</span>  
</pre></body></html>