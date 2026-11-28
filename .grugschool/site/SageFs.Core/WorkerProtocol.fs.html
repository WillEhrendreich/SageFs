<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/WorkerProtocol.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/WorkerProtocol.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ProjectLoading</span>
<a id="L6"></a><span class="ln">   6</span>  
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// Cross-boundary protocol types shared between daemon and worker processes.</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// This module defines the wire contract — changes here affect all editor integrations.</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">WorkerProtocol</span> <span class="hljs-symbol">=</span>
<a id="L10"></a><span class="ln">  10</span>  
<a id="L11"></a><span class="ln">  11</span>    <span class="hljs-comment">/// Session identifier — opaque single-case DU enforcing validated 8-char hex format.</span>
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-comment">/// Construct via SessionId.newId() or SessionId.validate; extract via SessionId.value.</span>
<a id="L13"></a><span class="ln">  13</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Struct</span>; <span class="hljs-title">CustomComparison</span>; <span class="hljs-title">CustomEquality</span><span class="hljs-symbol">&gt;</span>]
<a id="L14"></a><span class="ln">  14</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> <span class="hljs-title">SessionId</span> <span class="hljs-keyword">of</span> string
<a id="L15"></a><span class="ln">  15</span>      <span class="hljs-keyword">with</span>
<a id="L16"></a><span class="ln">  16</span>      <span class="hljs-keyword">override</span> x.<span class="hljs-title">ToString</span>() <span class="hljs-symbol">=</span> <span class="hljs-keyword">let</span> (<span class="hljs-title">SessionId</span> s) <span class="hljs-symbol">=</span> x <span class="hljs-keyword">in</span> s
<a id="L17"></a><span class="ln">  17</span>      <span class="hljs-keyword">override</span> x.<span class="hljs-title">GetHashCode</span>() <span class="hljs-symbol">=</span> <span class="hljs-keyword">let</span> (<span class="hljs-title">SessionId</span> s) <span class="hljs-symbol">=</span> x <span class="hljs-keyword">in</span> s.<span class="hljs-title">GetHashCode</span>()
<a id="L18"></a><span class="ln">  18</span>      <span class="hljs-keyword">override</span> x.<span class="hljs-title">Equals</span>(obj) <span class="hljs-symbol">=</span>
<a id="L19"></a><span class="ln">  19</span>        <span class="hljs-keyword">match</span> obj <span class="hljs-keyword">with</span>
<a id="L20"></a><span class="ln">  20</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">SessionId</span> <span class="hljs-keyword">as</span> other <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">let</span> (<span class="hljs-title">SessionId</span> a) <span class="hljs-symbol">=</span> x <span class="hljs-keyword">in</span> <span class="hljs-keyword">let</span> (<span class="hljs-title">SessionId</span> b) <span class="hljs-symbol">=</span> other <span class="hljs-keyword">in</span> a <span class="hljs-symbol">=</span> b
<a id="L21"></a><span class="ln">  21</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L22"></a><span class="ln">  22</span>      <span class="hljs-keyword">interface</span> <span class="hljs-title">IComparable</span> <span class="hljs-keyword">with</span>
<a id="L23"></a><span class="ln">  23</span>        <span class="hljs-keyword">member</span> x.<span class="hljs-title">CompareTo</span>(obj) <span class="hljs-symbol">=</span>
<a id="L24"></a><span class="ln">  24</span>          <span class="hljs-keyword">match</span> obj <span class="hljs-keyword">with</span>
<a id="L25"></a><span class="ln">  25</span>          <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">SessionId</span> <span class="hljs-keyword">as</span> other <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">let</span> (<span class="hljs-title">SessionId</span> a) <span class="hljs-symbol">=</span> x <span class="hljs-keyword">in</span> <span class="hljs-keyword">let</span> (<span class="hljs-title">SessionId</span> b) <span class="hljs-symbol">=</span> other <span class="hljs-keyword">in</span> <span class="hljs-title">String</span>.<span class="hljs-title">Compare</span>(a, b, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>)
<a id="L26"></a><span class="ln">  26</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> invalidArg <span class="hljs-string">&quot;obj&quot;</span> <span class="hljs-string">&quot;not a SessionId&quot;</span>
<a id="L27"></a><span class="ln">  27</span>      <span class="hljs-keyword">interface</span> <span class="hljs-title">IComparable</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">SessionId</span><span class="hljs-symbol">&gt;</span> <span class="hljs-keyword">with</span>
<a id="L28"></a><span class="ln">  28</span>        <span class="hljs-keyword">member</span> x.<span class="hljs-title">CompareTo</span>(other) <span class="hljs-symbol">=</span> <span class="hljs-keyword">let</span> (<span class="hljs-title">SessionId</span> a) <span class="hljs-symbol">=</span> x <span class="hljs-keyword">in</span> <span class="hljs-keyword">let</span> (<span class="hljs-title">SessionId</span> b) <span class="hljs-symbol">=</span> other <span class="hljs-keyword">in</span> <span class="hljs-title">String</span>.<span class="hljs-title">Compare</span>(a, b, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>)
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-keyword">interface</span> <span class="hljs-title">IEquatable</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">SessionId</span><span class="hljs-symbol">&gt;</span> <span class="hljs-keyword">with</span>
<a id="L30"></a><span class="ln">  30</span>        <span class="hljs-keyword">member</span> x.<span class="hljs-title">Equals</span>(other) <span class="hljs-symbol">=</span> <span class="hljs-keyword">let</span> (<span class="hljs-title">SessionId</span> a) <span class="hljs-symbol">=</span> x <span class="hljs-keyword">in</span> <span class="hljs-keyword">let</span> (<span class="hljs-title">SessionId</span> b) <span class="hljs-symbol">=</span> other <span class="hljs-keyword">in</span> a <span class="hljs-symbol">=</span> b
<a id="L31"></a><span class="ln">  31</span>  
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-comment">/// Operations on SessionId values.</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span>
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-comment">/// Compiled regex pattern matching valid session IDs: exactly 8 lowercase hex chars.</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-keyword">let</span> validPattern <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>.<span class="hljs-title">Regex</span>(<span class="hljs-string">@&quot;^[0-9a-f]{8}$&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>.<span class="hljs-title">RegexOptions</span>.<span class="hljs-title">Compiled</span>)
<a id="L36"></a><span class="ln">  36</span>  
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-comment">/// Extract the raw string value from a SessionId.</span>
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-keyword">let</span> value (<span class="hljs-title">SessionId</span> s) <span class="hljs-symbol">=</span> s
<a id="L39"></a><span class="ln">  39</span>  
<a id="L40"></a><span class="ln">  40</span>      <span class="hljs-comment">/// Generate a new random SessionId (8-char lowercase hex).</span>
<a id="L41"></a><span class="ln">  41</span>      <span class="hljs-keyword">let</span> newId () <span class="hljs-symbol">=</span> <span class="hljs-title">SessionId</span> (<span class="hljs-title">Guid</span>.<span class="hljs-title">NewGuid</span>().<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;N&quot;</span>).[..<span class="hljs-number">7</span>])
<a id="L42"></a><span class="ln">  42</span>  
<a id="L43"></a><span class="ln">  43</span>      <span class="hljs-comment">/// Validate a session ID from an untrusted source (HTTP, MCP).</span>
<a id="L44"></a><span class="ln">  44</span>      <span class="hljs-comment">/// Session IDs are 8-char lowercase hex strings (truncated GUID).</span>
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-keyword">let</span> validate (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">SessionId</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L46"></a><span class="ln">  46</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span>(raw) <span class="hljs-keyword">with</span>
<a id="L47"></a><span class="ln">  47</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;session ID is empty&quot;</span>
<a id="L48"></a><span class="ln">  48</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L49"></a><span class="ln">  49</span>          <span class="hljs-keyword">match</span> validPattern.<span class="hljs-title">IsMatch</span>(raw) <span class="hljs-keyword">with</span>
<a id="L50"></a><span class="ln">  50</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> (<span class="hljs-title">SessionId</span> raw)
<a id="L51"></a><span class="ln">  51</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;invalid session ID format: &#39;%s&#39;&quot;</span> raw)
<a id="L52"></a><span class="ln">  52</span>  
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-comment">/// Lifecycle state of a managed session — no stringly-typed matching.</span>
<a id="L54"></a><span class="ln">  54</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">SessionStatus</span> <span class="hljs-symbol">=</span>
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Starting</span>
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ready</span>
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Evaluating</span>
<a id="L59"></a><span class="ln">  59</span>      <span class="hljs-comment">/// Worker is running a dotnet build or similar multi-second compilation step.</span>
<a id="L60"></a><span class="ln">  60</span>      <span class="hljs-comment">/// Sets &quot;Building…&quot; status in the UI so the tool doesn&#39;t appear hung.</span>
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Building</span> <span class="hljs-keyword">of</span> buildReason<span class="hljs-symbol">:</span> string
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Faulted</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-comment">/// The worker is alive but the FSI host process it drives died on its own. The session&#39;s state was in</span>
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-comment">/// that host and is gone; a reset starts a fresh one.</span>
<a id="L65"></a><span class="ln">  65</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HostCrashed</span> <span class="hljs-keyword">of</span> crash<span class="hljs-symbol">:</span> <span class="hljs-title">HostCrash</span>
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Restarting</span>
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Stopped</span>
<a id="L68"></a><span class="ln">  68</span>  
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-comment">/// Conversion and parsing utilities for SessionStatus.</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">SessionStatus</span> <span class="hljs-symbol">=</span>
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-comment">/// Convert a SessionStatus to its human-readable label string.</span>
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-keyword">let</span> label <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L73"></a><span class="ln">  73</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Starting</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Starting&quot;</span>
<a id="L74"></a><span class="ln">  74</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Ready</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Ready&quot;</span>
<a id="L75"></a><span class="ln">  75</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Evaluating</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Evaluating&quot;</span>
<a id="L76"></a><span class="ln">  76</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Building</span> reason <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;Building (%s)&quot;</span> reason
<a id="L77"></a><span class="ln">  77</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Faulted</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Faulted&quot;</span>
<a id="L78"></a><span class="ln">  78</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">HostCrashed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;HostCrashed&quot;</span>
<a id="L79"></a><span class="ln">  79</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Restarting</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Restarting&quot;</span>
<a id="L80"></a><span class="ln">  80</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Stopped&quot;</span>
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>      <span class="hljs-comment">/// Convert to SessionState for affordance checking.</span>
<a id="L83"></a><span class="ln">  83</span>      <span class="hljs-comment">/// Building counts as Evaluating — the session is busy but accepting status queries.</span>
<a id="L84"></a><span class="ln">  84</span>      <span class="hljs-keyword">let</span> toSessionState <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L85"></a><span class="ln">  85</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Starting</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">WarmingUp</span>
<a id="L86"></a><span class="ln">  86</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Ready</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Ready</span>
<a id="L87"></a><span class="ln">  87</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Evaluating</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Evaluating</span>
<a id="L88"></a><span class="ln">  88</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Building</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Evaluating</span>
<a id="L89"></a><span class="ln">  89</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Faulted</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Faulted</span>
<a id="L90"></a><span class="ln">  90</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">HostCrashed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Faulted</span>
<a id="L91"></a><span class="ln">  91</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Restarting</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">WarmingUp</span>
<a id="L92"></a><span class="ln">  92</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Faulted</span>
<a id="L93"></a><span class="ln">  93</span>  
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-comment">/// Parse a status label back into a SessionStatus. Handles &quot;Building (reason)&quot; format.</span>
<a id="L95"></a><span class="ln">  95</span>      <span class="hljs-keyword">let</span> parse <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L96"></a><span class="ln">  96</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Starting&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Starting</span>
<a id="L97"></a><span class="ln">  97</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Ready&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Ready</span>
<a id="L98"></a><span class="ln">  98</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Evaluating&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Evaluating</span>
<a id="L99"></a><span class="ln">  99</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Faulted&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Faulted</span>
<a id="L100"></a><span class="ln"> 100</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Restarting&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Restarting</span>
<a id="L101"></a><span class="ln"> 101</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Stopped&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Stopped</span>
<a id="L102"></a><span class="ln"> 102</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;HostCrashed&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> <span class="hljs-string">&quot;HostCrashed carries the crash, which its label does not, so it cannot be parsed back&quot;</span>
<a id="L103"></a><span class="ln"> 103</span>        <span class="hljs-symbol">|</span> s <span class="hljs-keyword">when</span> s.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;Building (&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L104"></a><span class="ln"> 104</span>          <span class="hljs-keyword">let</span> reason <span class="hljs-symbol">=</span> s.[<span class="hljs-number">10</span> .. s.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-number">2</span>]
<a id="L105"></a><span class="ln"> 105</span>          <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> (<span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Building</span> reason)
<a id="L106"></a><span class="ln"> 106</span>        <span class="hljs-symbol">|</span> unknown <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;Unknown session status: &#39;%s&#39;&quot;</span> unknown)
<a id="L107"></a><span class="ln"> 107</span>  
<a id="L108"></a><span class="ln"> 108</span>      <span class="hljs-comment">/// Can accept new work?</span>
<a id="L109"></a><span class="ln"> 109</span>      <span class="hljs-keyword">let</span> isOperational <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L110"></a><span class="ln"> 110</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Ready</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L111"></a><span class="ln"> 111</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L112"></a><span class="ln"> 112</span>  
<a id="L113"></a><span class="ln"> 113</span>      <span class="hljs-comment">/// Alive (not stopped or faulted)?</span>
<a id="L114"></a><span class="ln"> 114</span>      <span class="hljs-keyword">let</span> isAlive <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L115"></a><span class="ln"> 115</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Starting</span> <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Ready</span>
<a id="L116"></a><span class="ln"> 116</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Evaluating</span> <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Building</span> _
<a id="L117"></a><span class="ln"> 117</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Restarting</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L118"></a><span class="ln"> 118</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Faulted</span> <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">HostCrashed</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L119"></a><span class="ln"> 119</span>  
<a id="L120"></a><span class="ln"> 120</span>    <span class="hljs-comment">/// A daemon-tracked worker process&#39;s id and, once it reports one, its HTTP port.</span>
<a id="L121"></a><span class="ln"> 121</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">WorkerHandle</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Pid</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">Port</span><span class="hljs-symbol">:</span> int option }
<a id="L122"></a><span class="ln"> 122</span>  
<a id="L123"></a><span class="ln"> 123</span>    <span class="hljs-comment">/// What a restart is replacing. `ColdStart` is a real case with its own name:</span>
<a id="L124"></a><span class="ln"> 124</span>    <span class="hljs-comment">/// a Faulted or Stopped session has no worker to replace, so nothing can</span>
<a id="L125"></a><span class="ln"> 125</span>    <span class="hljs-comment">/// arrive late from one.</span>
<a id="L126"></a><span class="ln"> 126</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L127"></a><span class="ln"> 127</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">PreviousWorker</span> <span class="hljs-symbol">=</span>
<a id="L128"></a><span class="ln"> 128</span>      <span class="hljs-comment">/// The old worker&#39;s pid, kept ONLY so a late exit/ready event from that</span>
<a id="L129"></a><span class="ln"> 129</span>      <span class="hljs-comment">/// dying process can be recognized as stale and ignored (see the stale-pid</span>
<a id="L130"></a><span class="ln"> 130</span>      <span class="hljs-comment">/// guards in SessionManager). It is not a live worker.</span>
<a id="L131"></a><span class="ln"> 131</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Was</span> <span class="hljs-keyword">of</span> pid<span class="hljs-symbol">:</span> int
<a id="L132"></a><span class="ln"> 132</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ColdStart</span>
<a id="L133"></a><span class="ln"> 133</span>  
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">PreviousWorker</span> <span class="hljs-symbol">=</span>
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-keyword">let</span> ofPid (pid<span class="hljs-symbol">:</span> int option) <span class="hljs-symbol">:</span> <span class="hljs-title">PreviousWorker</span> <span class="hljs-symbol">=</span>
<a id="L136"></a><span class="ln"> 136</span>        <span class="hljs-keyword">match</span> pid <span class="hljs-keyword">with</span>
<a id="L137"></a><span class="ln"> 137</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> p <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PreviousWorker</span>.<span class="hljs-title">Was</span> p
<a id="L138"></a><span class="ln"> 138</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PreviousWorker</span>.<span class="hljs-title">ColdStart</span>
<a id="L139"></a><span class="ln"> 139</span>  
<a id="L140"></a><span class="ln"> 140</span>      <span class="hljs-keyword">let</span> pid (previous<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousWorker</span>) <span class="hljs-symbol">:</span> int option <span class="hljs-symbol">=</span>
<a id="L141"></a><span class="ln"> 141</span>        <span class="hljs-keyword">match</span> previous <span class="hljs-keyword">with</span>
<a id="L142"></a><span class="ln"> 142</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">PreviousWorker</span>.<span class="hljs-title">Was</span> p <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> p
<a id="L143"></a><span class="ln"> 143</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">PreviousWorker</span>.<span class="hljs-title">ColdStart</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L144"></a><span class="ln"> 144</span>  
<a id="L145"></a><span class="ln"> 145</span>    <span class="hljs-comment">/// Who faulted a session without saying why. Named, so a reader can tell</span>
<a id="L146"></a><span class="ln"> 146</span>    <span class="hljs-comment">/// &quot;the worker told us it faulted&quot; from &quot;nothing was recorded&quot; instead of</span>
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-comment">/// each surface inventing its own sentence for a missing reason.</span>
<a id="L148"></a><span class="ln"> 148</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">FaultOrigin</span> <span class="hljs-symbol">=</span>
<a id="L150"></a><span class="ln"> 150</span>      <span class="hljs-comment">/// The worker&#39;s own status report said Faulted and carried no text.</span>
<a id="L151"></a><span class="ln"> 151</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerSelfReported</span>
<a id="L152"></a><span class="ln"> 152</span>      <span class="hljs-comment">/// The fault reached the registry with no reason and no earlier one to keep.</span>
<a id="L153"></a><span class="ln"> 153</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotRecorded</span>
<a id="L154"></a><span class="ln"> 154</span>  
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-comment">/// Why a session is faulted: what was reported, or who faulted it silently.</span>
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-comment">/// Build a `Reported` with `FaultReason.report`, which turns blank text into</span>
<a id="L157"></a><span class="ln"> 157</span>    <span class="hljs-comment">/// an `Unexplained`, so a reader is never handed an empty reason.</span>
<a id="L158"></a><span class="ln"> 158</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">FaultReason</span> <span class="hljs-symbol">=</span>
<a id="L160"></a><span class="ln"> 160</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Reported</span> <span class="hljs-keyword">of</span> message<span class="hljs-symbol">:</span> string
<a id="L161"></a><span class="ln"> 161</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unexplained</span> <span class="hljs-keyword">of</span> origin<span class="hljs-symbol">:</span> <span class="hljs-title">FaultOrigin</span>
<a id="L162"></a><span class="ln"> 162</span>      <span class="hljs-comment">/// A start that ran out of patience on every attempt it was given, with the whole story: what it</span>
<a id="L163"></a><span class="ln"> 163</span>      <span class="hljs-comment">/// waited for, how long, how many times, on what tier, and what the machine usually does.</span>
<a id="L164"></a><span class="ln"> 164</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StartTimedOut</span> <span class="hljs-keyword">of</span> failure<span class="hljs-symbol">:</span> <span class="hljs-title">StartFailure</span>
<a id="L165"></a><span class="ln"> 165</span>  
<a id="L166"></a><span class="ln"> 166</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">FaultReason</span> <span class="hljs-symbol">=</span>
<a id="L167"></a><span class="ln"> 167</span>      <span class="hljs-comment">/// The reason for `message`; blank text is no reason at all.</span>
<a id="L168"></a><span class="ln"> 168</span>      <span class="hljs-keyword">let</span> report (message<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">FaultReason</span> <span class="hljs-symbol">=</span>
<a id="L169"></a><span class="ln"> 169</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> message <span class="hljs-keyword">with</span>
<a id="L170"></a><span class="ln"> 170</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FaultReason</span>.<span class="hljs-title">Unexplained</span> <span class="hljs-title">FaultOrigin</span>.<span class="hljs-title">NotRecorded</span>
<a id="L171"></a><span class="ln"> 171</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FaultReason</span>.<span class="hljs-title">Reported</span> message
<a id="L172"></a><span class="ln"> 172</span>  
<a id="L173"></a><span class="ln"> 173</span>      <span class="hljs-comment">/// The reason in words an agent or a person can act on. Never blank.</span>
<a id="L174"></a><span class="ln"> 174</span>      <span class="hljs-keyword">let</span> describe (reason<span class="hljs-symbol">:</span> <span class="hljs-title">FaultReason</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L175"></a><span class="ln"> 175</span>        <span class="hljs-keyword">match</span> reason <span class="hljs-keyword">with</span>
<a id="L176"></a><span class="ln"> 176</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">FaultReason</span>.<span class="hljs-title">StartTimedOut</span> failure <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">StartEscalation</span>.describe failure
<a id="L177"></a><span class="ln"> 177</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">FaultReason</span>.<span class="hljs-title">Reported</span> message <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> message) <span class="hljs-symbol">-&gt;</span> message
<a id="L178"></a><span class="ln"> 178</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">FaultReason</span>.<span class="hljs-title">Reported</span> _
<a id="L179"></a><span class="ln"> 179</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">FaultReason</span>.<span class="hljs-title">Unexplained</span> <span class="hljs-title">FaultOrigin</span>.<span class="hljs-title">NotRecorded</span> <span class="hljs-symbol">-&gt;</span>
<a id="L180"></a><span class="ln"> 180</span>          <span class="hljs-string">&quot;No reason was recorded for this fault. The daemon log has the details.&quot;</span>
<a id="L181"></a><span class="ln"> 181</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">FaultReason</span>.<span class="hljs-title">Unexplained</span> <span class="hljs-title">FaultOrigin</span>.<span class="hljs-title">WorkerSelfReported</span> <span class="hljs-symbol">-&gt;</span>
<a id="L182"></a><span class="ln"> 182</span>          <span class="hljs-string">&quot;The worker reported a fault without saying why. The daemon log has the details.&quot;</span>
<a id="L183"></a><span class="ln"> 183</span>  
<a id="L184"></a><span class="ln"> 184</span>    <span class="hljs-comment">/// The daemon&#39;s own live status for one managed session (SessionInfo.Status).</span>
<a id="L185"></a><span class="ln"> 185</span>    <span class="hljs-comment">/// Distinct from the worker&#39;s simpler self-reported SessionStatus (used in</span>
<a id="L186"></a><span class="ln"> 186</span>    <span class="hljs-comment">/// WorkerStatusSnapshot) — a worker process has no notion of &quot;my own pid as</span>
<a id="L187"></a><span class="ln"> 187</span>    <span class="hljs-comment">/// tracked by my supervisor&quot; or &quot;the fault reason the daemon chose to record</span>
<a id="L188"></a><span class="ln"> 188</span>    <span class="hljs-comment">/// for me,&quot; so folding those into the wire type would force a worker to</span>
<a id="L189"></a><span class="ln"> 189</span>    <span class="hljs-comment">/// fabricate data it doesn&#39;t own. This type instead folds what used to be</span>
<a id="L190"></a><span class="ln"> 190</span>    <span class="hljs-comment">/// three independent optional fields on SessionInfo (FaultReason/WorkerPid/</span>
<a id="L191"></a><span class="ln"> 191</span>    <span class="hljs-comment">/// WorkerPort) into the status itself, so illegal combinations — Ready with</span>
<a id="L192"></a><span class="ln"> 192</span>    <span class="hljs-comment">/// no pid, a stale fault reason surviving into Ready, a stale port</span>
<a id="L193"></a><span class="ln"> 193</span>    <span class="hljs-comment">/// surviving into Faulted — become unrepresentable.</span>
<a id="L194"></a><span class="ln"> 194</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L195"></a><span class="ln"> 195</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">SessionLifecycleStatus</span> <span class="hljs-symbol">=</span>
<a id="L196"></a><span class="ln"> 196</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Starting</span> <span class="hljs-keyword">of</span> <span class="hljs-title">WorkerHandle</span>
<a id="L197"></a><span class="ln"> 197</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ready</span> <span class="hljs-keyword">of</span> <span class="hljs-title">WorkerHandle</span>
<a id="L198"></a><span class="ln"> 198</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Evaluating</span> <span class="hljs-keyword">of</span> <span class="hljs-title">WorkerHandle</span>
<a id="L199"></a><span class="ln"> 199</span>      <span class="hljs-comment">/// Worker is running a dotnet build or similar multi-second compilation step.</span>
<a id="L200"></a><span class="ln"> 200</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Building</span> <span class="hljs-keyword">of</span> buildReason<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> worker<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerHandle</span>
<a id="L201"></a><span class="ln"> 201</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Faulted</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> <span class="hljs-title">FaultReason</span>
<a id="L202"></a><span class="ln"> 202</span>      <span class="hljs-comment">/// The worker process is alive and still has its handle, but its FSI host died on its own. Not dead: a</span>
<a id="L203"></a><span class="ln"> 203</span>      <span class="hljs-comment">/// reset through that worker is how the session comes back.</span>
<a id="L204"></a><span class="ln"> 204</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HostCrashed</span> <span class="hljs-keyword">of</span> worker<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerHandle</span> <span class="hljs-symbol">*</span> crash<span class="hljs-symbol">:</span> <span class="hljs-title">HostCrash</span>
<a id="L205"></a><span class="ln"> 205</span>      <span class="hljs-comment">/// A restart in flight, and what it is replacing (see `PreviousWorker`).</span>
<a id="L206"></a><span class="ln"> 206</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Restarting</span> <span class="hljs-keyword">of</span> previous<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousWorker</span>
<a id="L207"></a><span class="ln"> 207</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Stopped</span>
<a id="L208"></a><span class="ln"> 208</span>  
<a id="L209"></a><span class="ln"> 209</span>    <span class="hljs-comment">/// Conversion and query utilities for SessionLifecycleStatus.</span>
<a id="L210"></a><span class="ln"> 210</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">SessionLifecycleStatus</span> <span class="hljs-symbol">=</span>
<a id="L211"></a><span class="ln"> 211</span>      <span class="hljs-keyword">let</span> workerPid <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L212"></a><span class="ln"> 212</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Starting</span> w
<a id="L213"></a><span class="ln"> 213</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Ready</span> w
<a id="L214"></a><span class="ln"> 214</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Evaluating</span> w <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> w.<span class="hljs-title">Pid</span>
<a id="L215"></a><span class="ln"> 215</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Building</span>(_, w) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> w.<span class="hljs-title">Pid</span>
<a id="L216"></a><span class="ln"> 216</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">HostCrashed</span>(w, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> w.<span class="hljs-title">Pid</span>
<a id="L217"></a><span class="ln"> 217</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Restarting</span> previous <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PreviousWorker</span>.pid previous
<a id="L218"></a><span class="ln"> 218</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Faulted</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L219"></a><span class="ln"> 219</span>  
<a id="L220"></a><span class="ln"> 220</span>      <span class="hljs-keyword">let</span> workerPort <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L221"></a><span class="ln"> 221</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Starting</span> w
<a id="L222"></a><span class="ln"> 222</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Ready</span> w
<a id="L223"></a><span class="ln"> 223</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Evaluating</span> w <span class="hljs-symbol">-&gt;</span> w.<span class="hljs-title">Port</span>
<a id="L224"></a><span class="ln"> 224</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Building</span>(_, w) <span class="hljs-symbol">-&gt;</span> w.<span class="hljs-title">Port</span>
<a id="L225"></a><span class="ln"> 225</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">HostCrashed</span>(w, _) <span class="hljs-symbol">-&gt;</span> w.<span class="hljs-title">Port</span>
<a id="L226"></a><span class="ln"> 226</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Faulted</span> _
<a id="L227"></a><span class="ln"> 227</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Restarting</span> _
<a id="L228"></a><span class="ln"> 228</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L229"></a><span class="ln"> 229</span>  
<a id="L230"></a><span class="ln"> 230</span>      <span class="hljs-keyword">let</span> faultReason <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L231"></a><span class="ln"> 231</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Faulted</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> reason
<a id="L232"></a><span class="ln"> 232</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L233"></a><span class="ln"> 233</span>  
<a id="L234"></a><span class="ln"> 234</span>      <span class="hljs-comment">/// True for a status with no live worker and nothing coming back on its</span>
<a id="L235"></a><span class="ln"> 235</span>      <span class="hljs-comment">/// own — safe to release retained per-session state (recent output,</span>
<a id="L236"></a><span class="ln"> 236</span>      <span class="hljs-comment">/// adaptive live bindings) even though the session RECORD itself may</span>
<a id="L237"></a><span class="ln"> 237</span>      <span class="hljs-comment">/// still be kept around so the user can see why it died. `Restarting`</span>
<a id="L238"></a><span class="ln"> 238</span>      <span class="hljs-comment">/// is deliberately NOT dead: a replacement worker is already spawning,</span>
<a id="L239"></a><span class="ln"> 239</span>      <span class="hljs-comment">/// and the session is expected back shortly — reaping its state mid-swap</span>
<a id="L240"></a><span class="ln"> 240</span>      <span class="hljs-comment">/// would just make the dashboard flash empty for no reason. See</span>
<a id="L241"></a><span class="ln"> 241</span>      <span class="hljs-comment">/// `MemorySupervisor.SessionMemoryStatus.Dead`, which this maps onto.</span>
<a id="L242"></a><span class="ln"> 242</span>      <span class="hljs-keyword">let</span> isDead <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L243"></a><span class="ln"> 243</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Faulted</span> _
<a id="L244"></a><span class="ln"> 244</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L245"></a><span class="ln"> 245</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Starting</span> _
<a id="L246"></a><span class="ln"> 246</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Ready</span> _
<a id="L247"></a><span class="ln"> 247</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Evaluating</span> _
<a id="L248"></a><span class="ln"> 248</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Building</span> _
<a id="L249"></a><span class="ln"> 249</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">HostCrashed</span> _
<a id="L250"></a><span class="ln"> 250</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Restarting</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L251"></a><span class="ln"> 251</span>  
<a id="L252"></a><span class="ln"> 252</span>      <span class="hljs-comment">/// Update the port on a status that carries a worker handle; a no-op on</span>
<a id="L253"></a><span class="ln"> 253</span>      <span class="hljs-comment">/// any status that doesn&#39;t (Faulted/Restarting/Stopped never do).</span>
<a id="L254"></a><span class="ln"> 254</span>      <span class="hljs-keyword">let</span> withWorkerPort (port<span class="hljs-symbol">:</span> int option) <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L255"></a><span class="ln"> 255</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Starting</span> w <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Starting</span> { w <span class="hljs-keyword">with</span> <span class="hljs-title">Port</span> <span class="hljs-symbol">=</span> port }
<a id="L256"></a><span class="ln"> 256</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Ready</span> w <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Ready</span> { w <span class="hljs-keyword">with</span> <span class="hljs-title">Port</span> <span class="hljs-symbol">=</span> port }
<a id="L257"></a><span class="ln"> 257</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Evaluating</span> w <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Evaluating</span> { w <span class="hljs-keyword">with</span> <span class="hljs-title">Port</span> <span class="hljs-symbol">=</span> port }
<a id="L258"></a><span class="ln"> 258</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Building</span>(reason, w) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Building</span>(reason, { w <span class="hljs-keyword">with</span> <span class="hljs-title">Port</span> <span class="hljs-symbol">=</span> port })
<a id="L259"></a><span class="ln"> 259</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">HostCrashed</span>(w, crash) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">HostCrashed</span>({ w <span class="hljs-keyword">with</span> <span class="hljs-title">Port</span> <span class="hljs-symbol">=</span> port }, crash)
<a id="L260"></a><span class="ln"> 260</span>        <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> other
<a id="L261"></a><span class="ln"> 261</span>  
<a id="L262"></a><span class="ln"> 262</span>      <span class="hljs-keyword">let</span> label <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L263"></a><span class="ln"> 263</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Starting</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Starting&quot;</span>
<a id="L264"></a><span class="ln"> 264</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Ready</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Ready&quot;</span>
<a id="L265"></a><span class="ln"> 265</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Evaluating</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Evaluating&quot;</span>
<a id="L266"></a><span class="ln"> 266</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Building</span>(reason, _) <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;Building (%s)&quot;</span> reason
<a id="L267"></a><span class="ln"> 267</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Faulted</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Faulted&quot;</span>
<a id="L268"></a><span class="ln"> 268</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">HostCrashed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;HostCrashed&quot;</span>
<a id="L269"></a><span class="ln"> 269</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Restarting</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Restarting&quot;</span>
<a id="L270"></a><span class="ln"> 270</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Stopped&quot;</span>
<a id="L271"></a><span class="ln"> 271</span>  
<a id="L272"></a><span class="ln"> 272</span>      <span class="hljs-comment">/// Convert to SessionState for affordance checking.</span>
<a id="L273"></a><span class="ln"> 273</span>      <span class="hljs-keyword">let</span> toSessionState <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L274"></a><span class="ln"> 274</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Starting</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">WarmingUp</span>
<a id="L275"></a><span class="ln"> 275</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Ready</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Ready</span>
<a id="L276"></a><span class="ln"> 276</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Evaluating</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Evaluating</span>
<a id="L277"></a><span class="ln"> 277</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Building</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Evaluating</span>
<a id="L278"></a><span class="ln"> 278</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Faulted</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Faulted</span>
<a id="L279"></a><span class="ln"> 279</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">HostCrashed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Faulted</span>
<a id="L280"></a><span class="ln"> 280</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Restarting</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">WarmingUp</span>
<a id="L281"></a><span class="ln"> 281</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Faulted</span>
<a id="L282"></a><span class="ln"> 282</span>  
<a id="L283"></a><span class="ln"> 283</span>      <span class="hljs-comment">/// Can accept new work?</span>
<a id="L284"></a><span class="ln"> 284</span>      <span class="hljs-keyword">let</span> isOperational <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L285"></a><span class="ln"> 285</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Ready</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L286"></a><span class="ln"> 286</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L287"></a><span class="ln"> 287</span>  
<a id="L288"></a><span class="ln"> 288</span>      <span class="hljs-comment">/// Alive (not stopped or faulted)?</span>
<a id="L289"></a><span class="ln"> 289</span>      <span class="hljs-keyword">let</span> isAlive <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L290"></a><span class="ln"> 290</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Starting</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Ready</span> _
<a id="L291"></a><span class="ln"> 291</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Evaluating</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Building</span> _
<a id="L292"></a><span class="ln"> 292</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Restarting</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L293"></a><span class="ln"> 293</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Faulted</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">HostCrashed</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L294"></a><span class="ln"> 294</span>  
<a id="L295"></a><span class="ln"> 295</span>      <span class="hljs-comment">/// Reconcile the daemon&#39;s own lifecycle status with what the worker</span>
<a id="L296"></a><span class="ln"> 296</span>      <span class="hljs-comment">/// itself just self-reported (WorkerStatusSnapshot.Status, the simpler</span>
<a id="L297"></a><span class="ln"> 297</span>      <span class="hljs-comment">/// wire-protocol SessionStatus). The worker&#39;s report carries no pid/port</span>
<a id="L298"></a><span class="ln"> 298</span>      <span class="hljs-comment">/// — it has no notion of how the daemon is tracking it — so those are</span>
<a id="L299"></a><span class="ln"> 299</span>      <span class="hljs-comment">/// carried over from whatever the daemon currently has recorded.</span>
<a id="L300"></a><span class="ln"> 300</span>      <span class="hljs-comment">///</span>
<a id="L301"></a><span class="ln"> 301</span>      <span class="hljs-comment">/// Faulted and Stopped are TERMINAL: once the daemon has recorded one, a</span>
<a id="L302"></a><span class="ln"> 302</span>      <span class="hljs-comment">/// live worker report can never undo it, no matter what it says. A `Get</span>
<a id="L303"></a><span class="ln"> 303</span>      <span class="hljs-comment">/// Status` reply can legitimately arrive from a worker that has not</span>
<a id="L304"></a><span class="ln"> 304</span>      <span class="hljs-comment">/// caught up to its own death yet — a hung process the parent-death</span>
<a id="L305"></a><span class="ln"> 305</span>      <span class="hljs-comment">/// watchdog hasn&#39;t reaped, a reply that raced the fault the daemon</span>
<a id="L306"></a><span class="ln"> 306</span>      <span class="hljs-comment">/// already learned about through another channel (WorkerExited, a spawn</span>
<a id="L307"></a><span class="ln"> 307</span>      <span class="hljs-comment">/// failure) — and taking that reply at face value flips the registry</span>
<a id="L308"></a><span class="ln"> 308</span>      <span class="hljs-comment">/// right back to &quot;Starting&quot;/&quot;Ready&quot;. That is exactly how `/health` and</span>
<a id="L309"></a><span class="ln"> 309</span>      <span class="hljs-comment">/// `get_fsi_status` could disagree with a session&#39;s own registry entry:</span>
<a id="L310"></a><span class="ln"> 310</span>      <span class="hljs-comment">/// the caller of this function (`get_fsi_status`, Mcp.fs) writes</span>
<a id="L311"></a><span class="ln"> 311</span>      <span class="hljs-comment">/// `reconciled` straight back into the registry whenever it differs, so</span>
<a id="L312"></a><span class="ln"> 312</span>      <span class="hljs-comment">/// the old, un-sticky version did not just MISREPORT a faulted session —</span>
<a id="L313"></a><span class="ln"> 313</span>      <span class="hljs-comment">/// polling it could resurrect it. A genuine restart never goes through</span>
<a id="L314"></a><span class="ln"> 314</span>      <span class="hljs-comment">/// this function: it replaces the registry entry outright with a fresh</span>
<a id="L315"></a><span class="ln"> 315</span>      <span class="hljs-comment">/// status, so making the terminal cases sticky here closes only the</span>
<a id="L316"></a><span class="ln"> 316</span>      <span class="hljs-comment">/// stale-poll hole, not restart.</span>
<a id="L317"></a><span class="ln"> 317</span>      <span class="hljs-keyword">let</span> ofWorkerReport (current<span class="hljs-symbol">:</span> <span class="hljs-title">SessionLifecycleStatus</span>) (reported<span class="hljs-symbol">:</span> <span class="hljs-title">SessionStatus</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SessionLifecycleStatus</span> <span class="hljs-symbol">=</span>
<a id="L318"></a><span class="ln"> 318</span>        <span class="hljs-keyword">match</span> current <span class="hljs-keyword">with</span>
<a id="L319"></a><span class="ln"> 319</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Faulted</span> _
<a id="L320"></a><span class="ln"> 320</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> current
<a id="L321"></a><span class="ln"> 321</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L322"></a><span class="ln"> 322</span>        <span class="hljs-comment">// A report that says a worker is alive needs a worker to attach it to. With</span>
<a id="L323"></a><span class="ln"> 323</span>        <span class="hljs-comment">// no known pid (a cold restart) it cannot say whose it is, and a pid of 0</span>
<a id="L324"></a><span class="ln"> 324</span>        <span class="hljs-comment">// would be a worker that never existed, so the status stands.</span>
<a id="L325"></a><span class="ln"> 325</span>        <span class="hljs-keyword">let</span> attributed (build<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerHandle</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionLifecycleStatus</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SessionLifecycleStatus</span> <span class="hljs-symbol">=</span>
<a id="L326"></a><span class="ln"> 326</span>          <span class="hljs-keyword">match</span> workerPid current <span class="hljs-keyword">with</span>
<a id="L327"></a><span class="ln"> 327</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> pid <span class="hljs-symbol">-&gt;</span> build { <span class="hljs-title">Pid</span> <span class="hljs-symbol">=</span> pid; <span class="hljs-title">Port</span> <span class="hljs-symbol">=</span> workerPort current }
<a id="L328"></a><span class="ln"> 328</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> current
<a id="L329"></a><span class="ln"> 329</span>        <span class="hljs-keyword">match</span> reported <span class="hljs-keyword">with</span>
<a id="L330"></a><span class="ln"> 330</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Starting</span> <span class="hljs-symbol">-&gt;</span> attributed <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Starting</span>
<a id="L331"></a><span class="ln"> 331</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Ready</span> <span class="hljs-symbol">-&gt;</span> attributed <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Ready</span>
<a id="L332"></a><span class="ln"> 332</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Evaluating</span> <span class="hljs-symbol">-&gt;</span> attributed <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Evaluating</span>
<a id="L333"></a><span class="ln"> 333</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Building</span> reason <span class="hljs-symbol">-&gt;</span> attributed (<span class="hljs-keyword">fun</span> handle <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Building</span> (reason, handle))
<a id="L334"></a><span class="ln"> 334</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Faulted</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Faulted</span> (<span class="hljs-title">FaultReason</span>.<span class="hljs-title">Unexplained</span> <span class="hljs-title">FaultOrigin</span>.<span class="hljs-title">WorkerSelfReported</span>)
<a id="L335"></a><span class="ln"> 335</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">HostCrashed</span> crash <span class="hljs-symbol">-&gt;</span> attributed (<span class="hljs-keyword">fun</span> handle <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">HostCrashed</span> (handle, crash))
<a id="L336"></a><span class="ln"> 336</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Restarting</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Restarting</span> (<span class="hljs-title">PreviousWorker</span>.ofPid (workerPid current))
<a id="L337"></a><span class="ln"> 337</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Stopped</span>
<a id="L338"></a><span class="ln"> 338</span>  
<a id="L339"></a><span class="ln"> 339</span>    <span class="hljs-comment">/// All messages the daemon can send to a worker process.</span>
<a id="L340"></a><span class="ln"> 340</span>    <span class="hljs-comment">/// Where the session&#39;s code runs, as far as a profiler is concerned: the process to attach to.</span>
<a id="L341"></a><span class="ln"> 341</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L342"></a><span class="ln"> 342</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">HostProcess</span> <span class="hljs-symbol">=</span>
<a id="L343"></a><span class="ln"> 343</span>      <span class="hljs-comment">/// In a host process of its own, with this process id.</span>
<a id="L344"></a><span class="ln"> 344</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Isolated</span> <span class="hljs-keyword">of</span> pid<span class="hljs-symbol">:</span> int
<a id="L345"></a><span class="ln"> 345</span>      <span class="hljs-comment">/// Inside the worker process itself, so there is no process that holds only the user&#39;s code.</span>
<a id="L346"></a><span class="ln"> 346</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">InWorker</span>
<a id="L347"></a><span class="ln"> 347</span>      <span class="hljs-comment">/// The session has no running FSI (it is starting, faulted or stopped).</span>
<a id="L348"></a><span class="ln"> 348</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotRunning</span>
<a id="L349"></a><span class="ln"> 349</span>  
<a id="L350"></a><span class="ln"> 350</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L351"></a><span class="ln"> 351</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">WorkerMessage</span> <span class="hljs-symbol">=</span>
<a id="L352"></a><span class="ln"> 352</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EvalCode</span> <span class="hljs-keyword">of</span> code<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L353"></a><span class="ln"> 353</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CheckCode</span> <span class="hljs-keyword">of</span> code<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L354"></a><span class="ln"> 354</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TypeCheckWithSymbols</span> <span class="hljs-keyword">of</span> code<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> filePath<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L355"></a><span class="ln"> 355</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">GetCompletions</span> <span class="hljs-keyword">of</span> code<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> cursorPos<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> limit<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionLimit</span> <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L356"></a><span class="ln"> 356</span>      <span class="hljs-comment">/// The FCS tooltip for the named candidate at a caret. CompletionEntry carries no description across the worker</span>
<a id="L357"></a><span class="ln"> 357</span>      <span class="hljs-comment">/// wire (a closure cannot be serialized), so the signature tool asks the one process holding FCS for just the one</span>
<a id="L358"></a><span class="ln"> 358</span>      <span class="hljs-comment">/// tooltip it needs — one extra completion query instead of a description for every candidate in the set.</span>
<a id="L359"></a><span class="ln"> 359</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DescribeCompletion</span> <span class="hljs-keyword">of</span> code<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> cursorPos<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> name<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L360"></a><span class="ln"> 360</span>      <span class="hljs-comment">/// Every definition and use of a qualified name in the session&#39;s projects, each checked by the compiler under one</span>
<a id="L361"></a><span class="ln"> 361</span>      <span class="hljs-comment">/// budget (`Timeouts.referencesCheck`). The answer says which projects it covers.</span>
<a id="L362"></a><span class="ln"> 362</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">GetReferences</span> <span class="hljs-keyword">of</span> qualifiedName<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L363"></a><span class="ln"> 363</span>      <span class="hljs-comment">/// The process id of the host the session&#39;s FSI runs in, for the profile tool to record.</span>
<a id="L364"></a><span class="ln"> 364</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">GetHostProcess</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string
<a id="L365"></a><span class="ln"> 365</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CancelEval</span>
<a id="L366"></a><span class="ln"> 366</span>      <span class="hljs-comment">/// Cancel the eval of ONE request, named by the `replyId` its `EvalCode` carried: a timeout&#39;s cancel, which must never touch another</span>
<a id="L367"></a><span class="ln"> 367</span>      <span class="hljs-comment">/// caller&#39;s eval. If that eval is running it is interrupted, if it is queued it never runs, if it has answered nothing happens.</span>
<a id="L368"></a><span class="ln"> 368</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CancelEvalRequest</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string
<a id="L369"></a><span class="ln"> 369</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LoadScript</span> <span class="hljs-keyword">of</span> filePath<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L370"></a><span class="ln"> 370</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ResetSession</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string
<a id="L371"></a><span class="ln"> 371</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HardResetSession</span> <span class="hljs-keyword">of</span> rebuild<span class="hljs-symbol">:</span> bool <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L372"></a><span class="ln"> 372</span>      <span class="hljs-comment">/// Bring the FSI host up to the build on disk, by a reset without a rebuild, if that loses nothing the user has in it (no</span>
<a id="L373"></a><span class="ln"> 373</span>      <span class="hljs-comment">/// eval running, no definitions, no init script values, no buffer&#39;s tests, no test run: one in flight finishes first). The</span>
<a id="L374"></a><span class="ln"> 374</span>      <span class="hljs-comment">/// answer says which.</span>
<a id="L375"></a><span class="ln"> 375</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LevelRepl</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string
<a id="L376"></a><span class="ln"> 376</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">GetStatus</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string
<a id="L377"></a><span class="ln"> 377</span>      <span class="hljs-comment">/// Pulled by the daemon on demand, AFTER an eval reply — never attached</span>
<a id="L378"></a><span class="ln"> 378</span>      <span class="hljs-comment">/// to one. Building the live-value snapshot (reflection walk + JSON) used</span>
<a id="L379"></a><span class="ln"> 379</span>      <span class="hljs-comment">/// to sit between the eval finishing and the caller getting its result;</span>
<a id="L380"></a><span class="ln"> 380</span>      <span class="hljs-comment">/// this request lets the daemon ask for it separately (roast-4 #2).</span>
<a id="L381"></a><span class="ln"> 381</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">GetLiveValues</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string
<a id="L382"></a><span class="ln"> 382</span>      <span class="hljs-comment">/// A click on a &quot;not evaluated&quot; row of the live-bindings pane: run that one getter under containment and answer with the</span>
<a id="L383"></a><span class="ln"> 383</span>      <span class="hljs-comment">/// binding walked again. `path` is the labels from the binding down to the member.</span>
<a id="L384"></a><span class="ln"> 384</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EvaluateLiveMember</span> <span class="hljs-keyword">of</span> binding<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> path<span class="hljs-symbol">:</span> string list <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L385"></a><span class="ln"> 385</span>      <span class="hljs-comment">/// Choose how much of a class the live-values walk may run, for this session from now on. Answered with a fresh reading.</span>
<a id="L386"></a><span class="ln"> 386</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SetValueWalk</span> <span class="hljs-keyword">of</span> mode<span class="hljs-symbol">:</span> <span class="hljs-title">ValueWalk</span> <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L387"></a><span class="ln"> 387</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RunTests</span> <span class="hljs-keyword">of</span> tests<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCase</span> array <span class="hljs-symbol">*</span> maxParallelism<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L388"></a><span class="ln"> 388</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">GetTestDiscovery</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string
<a id="L389"></a><span class="ln"> 389</span>      <span class="hljs-comment">/// Identity-preserving whole-file eval of a (possibly unsaved) editor</span>
<a id="L390"></a><span class="ln"> 390</span>      <span class="hljs-comment">/// buffer for as-you-type live testing (live-testing-asyoutype-plan.md</span>
<a id="L391"></a><span class="ln"> 391</span>      <span class="hljs-comment">/// Brief 3): `content` is evaluated through the same `EvalMode.File`</span>
<a id="L392"></a><span class="ln"> 392</span>      <span class="hljs-comment">/// CompilationContext transform the file-watcher&#39;s on-disk reload uses,</span>
<a id="L393"></a><span class="ln"> 393</span>      <span class="hljs-comment">/// with eval-time test discovery FORCED (Brief 2&#39;s `liveTestRediscover`</span>
<a id="L394"></a><span class="ln"> 394</span>      <span class="hljs-comment">/// flag) so a brand-new or edited `[&lt;Tests&gt;]` value is scanned even when</span>
<a id="L395"></a><span class="ln"> 395</span>      <span class="hljs-comment">/// it detours no existing method. `filePath` is used only for parsing/</span>
<a id="L396"></a><span class="ln"> 396</span>      <span class="hljs-comment">/// identity (module-path derivation, diagnostics); the file on disk is</span>
<a id="L397"></a><span class="ln"> 397</span>      <span class="hljs-comment">/// never read or written by this message.</span>
<a id="L398"></a><span class="ln"> 398</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EvalLiveTestFile</span> <span class="hljs-keyword">of</span> filePath<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> content<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L399"></a><span class="ln"> 399</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">GetInstrumentationMaps</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string
<a id="L400"></a><span class="ln"> 400</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RunApp</span> <span class="hljs-keyword">of</span> project<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> previous<span class="hljs-symbol">:</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">PreviousAddress</span> <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L401"></a><span class="ln"> 401</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StopApp</span> <span class="hljs-keyword">of</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">StopScope</span> <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L402"></a><span class="ln"> 402</span>      <span class="hljs-comment">/// Long poll: answered when the app is no longer Running with this run id.</span>
<a id="L403"></a><span class="ln"> 403</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AwaitAppChange</span> <span class="hljs-keyword">of</span> runId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L404"></a><span class="ln"> 404</span>      <span class="hljs-comment">/// Hold one test for a debugger. Answered at once with the process to attach to and the ticket that releases it.</span>
<a id="L405"></a><span class="ln"> 405</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugTestBegin</span> <span class="hljs-keyword">of</span> test<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCase</span> <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L406"></a><span class="ln"> 406</span>      <span class="hljs-comment">/// Release the held test (the editor&#39;s debugger is attached) and wait up to `park` for it to finish. Safe to repeat.</span>
<a id="L407"></a><span class="ln"> 407</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugTestContinue</span> <span class="hljs-keyword">of</span> ticket<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> park<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L408"></a><span class="ln"> 408</span>      <span class="hljs-comment">/// Choose where this worker&#39;s save pipeline takes its saves from. A trunk session takes them from landings only.</span>
<a id="L409"></a><span class="ln"> 409</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SetSaveSource</span> <span class="hljs-keyword">of</span> source<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">TrunkFollow</span>.<span class="hljs-title">SaveSource</span> <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L410"></a><span class="ln"> 410</span>      <span class="hljs-comment">/// A landing moved these files under the worker. Run the save pipeline over each, the same one a person&#39;s save takes, and</span>
<a id="L411"></a><span class="ln"> 411</span>      <span class="hljs-comment">/// answer with what it said about every file.</span>
<a id="L412"></a><span class="ln"> 412</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ApplySaves</span> <span class="hljs-keyword">of</span> files<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">TrunkFollow</span>.<span class="hljs-title">SavedFile</span> list <span class="hljs-symbol">*</span> replyId<span class="hljs-symbol">:</span> string
<a id="L413"></a><span class="ln"> 413</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Shutdown</span>
<a id="L414"></a><span class="ln"> 414</span>  
<a id="L415"></a><span class="ln"> 415</span>    <span class="hljs-comment">/// F# compiler diagnostic serialized for worker→daemon transport.</span>
<a id="L416"></a><span class="ln"> 416</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">WorkerDiagnostic</span> <span class="hljs-symbol">=</span> {
<a id="L417"></a><span class="ln"> 417</span>      <span class="hljs-title">Severity</span><span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">DiagnosticSeverity</span>
<a id="L418"></a><span class="ln"> 418</span>      <span class="hljs-title">Message</span><span class="hljs-symbol">:</span> string
<a id="L419"></a><span class="ln"> 419</span>      <span class="hljs-title">StartLine</span><span class="hljs-symbol">:</span> int
<a id="L420"></a><span class="ln"> 420</span>      <span class="hljs-title">StartColumn</span><span class="hljs-symbol">:</span> int
<a id="L421"></a><span class="ln"> 421</span>      <span class="hljs-title">EndLine</span><span class="hljs-symbol">:</span> int
<a id="L422"></a><span class="ln"> 422</span>      <span class="hljs-title">EndColumn</span><span class="hljs-symbol">:</span> int
<a id="L423"></a><span class="ln"> 423</span>      <span class="hljs-comment">/// The FCS diagnostic&#39;s stable `ErrorNumber` (the &quot;39&quot; in &quot;FS0039&quot;), or 0</span>
<a id="L424"></a><span class="ln"> 424</span>      <span class="hljs-comment">/// when not derived from a compiler diagnostic. See roast-5 item #10.</span>
<a id="L425"></a><span class="ln"> 425</span>      <span class="hljs-title">ErrorNumber</span><span class="hljs-symbol">:</span> int
<a id="L426"></a><span class="ln"> 426</span>    }
<a id="L427"></a><span class="ln"> 427</span>  
<a id="L428"></a><span class="ln"> 428</span>    <span class="hljs-comment">/// Conversion from wire-format WorkerDiagnostic to domain Diagnostic.</span>
<a id="L429"></a><span class="ln"> 429</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">WorkerDiagnostic</span> <span class="hljs-symbol">=</span>
<a id="L430"></a><span class="ln"> 430</span>      <span class="hljs-comment">/// Convert a WorkerDiagnostic to the rich Features.Diagnostics.Diagnostic type.</span>
<a id="L431"></a><span class="ln"> 431</span>      <span class="hljs-keyword">let</span> toDiagnostic (wd<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerDiagnostic</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Diagnostic</span> <span class="hljs-symbol">=</span>
<a id="L432"></a><span class="ln"> 432</span>        { <span class="hljs-title">Message</span> <span class="hljs-symbol">=</span> wd.<span class="hljs-title">Message</span>
<a id="L433"></a><span class="ln"> 433</span>          <span class="hljs-title">Subcategory</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L434"></a><span class="ln"> 434</span>          <span class="hljs-title">Range</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">StartLine</span> <span class="hljs-symbol">=</span> wd.<span class="hljs-title">StartLine</span>; <span class="hljs-title">StartColumn</span> <span class="hljs-symbol">=</span> wd.<span class="hljs-title">StartColumn</span>
<a id="L435"></a><span class="ln"> 435</span>                    <span class="hljs-title">EndLine</span> <span class="hljs-symbol">=</span> wd.<span class="hljs-title">EndLine</span>; <span class="hljs-title">EndColumn</span> <span class="hljs-symbol">=</span> wd.<span class="hljs-title">EndColumn</span> }
<a id="L436"></a><span class="ln"> 436</span>          <span class="hljs-title">Severity</span> <span class="hljs-symbol">=</span> wd.<span class="hljs-title">Severity</span>
<a id="L437"></a><span class="ln"> 437</span>          <span class="hljs-title">ErrorNumber</span> <span class="hljs-symbol">=</span> wd.<span class="hljs-title">ErrorNumber</span> }
<a id="L438"></a><span class="ln"> 438</span>  
<a id="L439"></a><span class="ln"> 439</span>    <span class="hljs-comment">/// Point-in-time snapshot of worker session health and performance metrics.</span>
<a id="L440"></a><span class="ln"> 440</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">WorkerStatusSnapshot</span> <span class="hljs-symbol">=</span> {
<a id="L441"></a><span class="ln"> 441</span>      <span class="hljs-title">Status</span><span class="hljs-symbol">:</span> <span class="hljs-title">SessionStatus</span>
<a id="L442"></a><span class="ln"> 442</span>      <span class="hljs-title">StatusMessage</span><span class="hljs-symbol">:</span> string option
<a id="L443"></a><span class="ln"> 443</span>      <span class="hljs-title">EvalCount</span><span class="hljs-symbol">:</span> int
<a id="L444"></a><span class="ln"> 444</span>      <span class="hljs-title">AvgDurationMs</span><span class="hljs-symbol">:</span> int64
<a id="L445"></a><span class="ln"> 445</span>      <span class="hljs-title">MinDurationMs</span><span class="hljs-symbol">:</span> int64
<a id="L446"></a><span class="ln"> 446</span>      <span class="hljs-title">MaxDurationMs</span><span class="hljs-symbol">:</span> int64
<a id="L447"></a><span class="ln"> 447</span>      <span class="hljs-comment">/// The loaded projects as the worker classified them (only it has the MSBuild properties).</span>
<a id="L448"></a><span class="ln"> 448</span>      <span class="hljs-title">Projects</span><span class="hljs-symbol">:</span> <span class="hljs-title">ClassifiedProject</span> list
<a id="L449"></a><span class="ln"> 449</span>      <span class="hljs-comment">/// The version of SageFs.Core the WORKER PROCESS actually has loaded —</span>
<a id="L450"></a><span class="ln"> 450</span>      <span class="hljs-comment">/// reflected inside the worker itself (SageFs.Host/WorkerMain.fs), not</span>
<a id="L451"></a><span class="ln"> 451</span>      <span class="hljs-comment">/// re-derived by the daemon. The daemon&#39;s own SageFs.Core.dll is a</span>
<a id="L452"></a><span class="ln"> 452</span>      <span class="hljs-comment">/// SEPARATE process&#39;s assembly and can be older than what a freshly</span>
<a id="L453"></a><span class="ln"> 453</span>      <span class="hljs-comment">/// rebuilt session&#39;s worker just loaded (the daemon isn&#39;t redeployed on</span>
<a id="L454"></a><span class="ln"> 454</span>      <span class="hljs-comment">/// every `hard_reset_fsi_session rebuild=true` — only the worker is) —</span>
<a id="L455"></a><span class="ln"> 455</span>      <span class="hljs-comment">/// get_fsi_status used to report the daemon&#39;s own version labeled as</span>
<a id="L456"></a><span class="ln"> 456</span>      <span class="hljs-comment">/// &quot;the session&#39;s&quot; (Mcp.fs&#39;s old loadedCoreVersion(), reflecting</span>
<a id="L457"></a><span class="ln"> 457</span>      <span class="hljs-comment">/// typeof&lt;SageFsError&gt;.Assembly from INSIDE the daemon process), which</span>
<a id="L458"></a><span class="ln"> 458</span>      <span class="hljs-comment">/// told an agent to trust a number that was never the worker&#39;s.</span>
<a id="L459"></a><span class="ln"> 459</span>      <span class="hljs-title">CoreVersion</span><span class="hljs-symbol">:</span> string
<a id="L460"></a><span class="ln"> 460</span>    }
<a id="L461"></a><span class="ln"> 461</span>  
<a id="L462"></a><span class="ln"> 462</span>    <span class="hljs-comment">/// Wire-friendly symbol reference for TypeCheckWithSymbols response</span>
<a id="L463"></a><span class="ln"> 463</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">WorkerSymbolRef</span> <span class="hljs-symbol">=</span> {
<a id="L464"></a><span class="ln"> 464</span>      <span class="hljs-title">SymbolFullName</span><span class="hljs-symbol">:</span> string
<a id="L465"></a><span class="ln"> 465</span>      <span class="hljs-title">IsFromDefinition</span><span class="hljs-symbol">:</span> bool
<a id="L466"></a><span class="ln"> 466</span>      <span class="hljs-title">FilePath</span><span class="hljs-symbol">:</span> string
<a id="L467"></a><span class="ln"> 467</span>      <span class="hljs-title">Line</span><span class="hljs-symbol">:</span> int
<a id="L468"></a><span class="ln"> 468</span>    }
<a id="L469"></a><span class="ln"> 469</span>  
<a id="L470"></a><span class="ln"> 470</span>    <span class="hljs-comment">/// Conversion between wire-format WorkerSymbolRef and domain SymbolReference.</span>
<a id="L471"></a><span class="ln"> 471</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">WorkerSymbolRef</span> <span class="hljs-symbol">=</span>
<a id="L472"></a><span class="ln"> 472</span>      <span class="hljs-comment">/// Convert a domain SymbolReference to the wire-friendly WorkerSymbolRef format.</span>
<a id="L473"></a><span class="ln"> 473</span>      <span class="hljs-keyword">let</span> fromDomain (sr<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">SymbolReference</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">WorkerSymbolRef</span> <span class="hljs-symbol">=</span>
<a id="L474"></a><span class="ln"> 474</span>        { <span class="hljs-title">SymbolFullName</span> <span class="hljs-symbol">=</span> sr.<span class="hljs-title">SymbolFullName</span>
<a id="L475"></a><span class="ln"> 475</span>          <span class="hljs-title">IsFromDefinition</span> <span class="hljs-symbol">=</span> sr.<span class="hljs-title">UseKind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">SymbolUseKind</span>.<span class="hljs-title">Definition</span>
<a id="L476"></a><span class="ln"> 476</span>          <span class="hljs-title">FilePath</span> <span class="hljs-symbol">=</span> sr.<span class="hljs-title">FilePath</span>
<a id="L477"></a><span class="ln"> 477</span>          <span class="hljs-title">Line</span> <span class="hljs-symbol">=</span> sr.<span class="hljs-title">Line</span> }
<a id="L478"></a><span class="ln"> 478</span>  
<a id="L479"></a><span class="ln"> 479</span>      <span class="hljs-comment">/// Convert a wire-friendly WorkerSymbolRef back to the domain SymbolReference.</span>
<a id="L480"></a><span class="ln"> 480</span>      <span class="hljs-comment">/// Definition/Reference distinction is encoded as a bool on the wire.</span>
<a id="L481"></a><span class="ln"> 481</span>      <span class="hljs-keyword">let</span> toDomain (ws<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerSymbolRef</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">SymbolReference</span> <span class="hljs-symbol">=</span>
<a id="L482"></a><span class="ln"> 482</span>        { <span class="hljs-title">SymbolFullName</span> <span class="hljs-symbol">=</span> ws.<span class="hljs-title">SymbolFullName</span>
<a id="L483"></a><span class="ln"> 483</span>          <span class="hljs-title">UseKind</span> <span class="hljs-symbol">=</span>
<a id="L484"></a><span class="ln"> 484</span>            <span class="hljs-keyword">match</span> ws.<span class="hljs-title">IsFromDefinition</span> <span class="hljs-keyword">with</span>
<a id="L485"></a><span class="ln"> 485</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">SymbolUseKind</span>.<span class="hljs-title">Definition</span>
<a id="L486"></a><span class="ln"> 486</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">SymbolUseKind</span>.<span class="hljs-title">Reference</span>
<a id="L487"></a><span class="ln"> 487</span>          <span class="hljs-title">UsedInTestId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L488"></a><span class="ln"> 488</span>          <span class="hljs-title">FilePath</span> <span class="hljs-symbol">=</span> ws.<span class="hljs-title">FilePath</span>
<a id="L489"></a><span class="ln"> 489</span>          <span class="hljs-title">Line</span> <span class="hljs-symbol">=</span> ws.<span class="hljs-title">Line</span> }
<a id="L490"></a><span class="ln"> 490</span>  
<a id="L491"></a><span class="ln"> 491</span>    <span class="hljs-comment">/// All responses a worker process can send back to the daemon.</span>
<a id="L492"></a><span class="ln"> 492</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L493"></a><span class="ln"> 493</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">WorkerResponse</span> <span class="hljs-symbol">=</span>
<a id="L494"></a><span class="ln"> 494</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EvalResult</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> result<span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">SageFsError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">*</span> diagnostics<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerDiagnostic</span> list <span class="hljs-symbol">*</span> metadata<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span>
<a id="L495"></a><span class="ln"> 495</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CheckResult</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> diagnostics<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerDiagnostic</span> list
<a id="L496"></a><span class="ln"> 496</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TypeCheckWithSymbolsResult</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> diagnostics<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerDiagnostic</span> list <span class="hljs-symbol">*</span> symbolRefs<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerSymbolRef</span> list
<a id="L497"></a><span class="ln"> 497</span>      <span class="hljs-comment">/// The candidates with the kind FCS gave each and the size of the set they came from, or why none could be listed.</span>
<a id="L498"></a><span class="ln"> 498</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CompletionResult</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> answer<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionAnswer</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Features</span>.<span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionEntry</span><span class="hljs-symbol">&gt;</span>
<a id="L499"></a><span class="ln"> 499</span>      <span class="hljs-comment">/// Reply to DescribeCompletion: the candidate&#39;s tooltip text, empty when the name is not in the set or FCS</span>
<a id="L500"></a><span class="ln"> 500</span>      <span class="hljs-comment">/// offered no description. An empty tooltip is an answer, not a failure to reach the worker.</span>
<a id="L501"></a><span class="ln"> 501</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DescriptionResult</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> description<span class="hljs-symbol">:</span> string
<a id="L502"></a><span class="ln"> 502</span>      <span class="hljs-comment">/// Reply to GetReferences: what each project of the session said. The scope a reader may claim is derived from it</span>
<a id="L503"></a><span class="ln"> 503</span>      <span class="hljs-comment">/// (`ReferenceReply.ofAnswer`), never carried beside it.</span>
<a id="L504"></a><span class="ln"> 504</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReferencesResult</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> answer<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">ReferencesAnswer</span>
<a id="L505"></a><span class="ln"> 505</span>      <span class="hljs-comment">/// Reply to GetHostProcess.</span>
<a id="L506"></a><span class="ln"> 506</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HostProcessResult</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> host<span class="hljs-symbol">:</span> <span class="hljs-title">HostProcess</span>
<a id="L507"></a><span class="ln"> 507</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StatusResult</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> status<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerStatusSnapshot</span>
<a id="L508"></a><span class="ln"> 508</span>      <span class="hljs-comment">/// Reply to GetLiveValues: the same JSON a Features.LiveValueTree.LiveValueSnapshot</span>
<a id="L509"></a><span class="ln"> 509</span>      <span class="hljs-comment">/// serializes to today (the daemon already deserializes that type).</span>
<a id="L510"></a><span class="ln"> 510</span>      <span class="hljs-comment">/// The JSON is a LiveBindingsPane.LiveValuesReading: the snapshot, the mode it was walked in and who chose the mode.</span>
<a id="L511"></a><span class="ln"> 511</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LiveValuesResult</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> readingJson<span class="hljs-symbol">:</span> string
<a id="L512"></a><span class="ln"> 512</span>      <span class="hljs-comment">/// Reply to EvaluateLiveMember: the JSON of a FsiProtocol.MemberOutcome.</span>
<a id="L513"></a><span class="ln"> 513</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LiveMemberResult</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> outcomeJson<span class="hljs-symbol">:</span> string
<a id="L514"></a><span class="ln"> 514</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EvalCancelled</span> <span class="hljs-keyword">of</span> wasRunning<span class="hljs-symbol">:</span> bool
<a id="L515"></a><span class="ln"> 515</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ResetResult</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> result<span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">SageFsError</span><span class="hljs-symbol">&gt;</span>
<a id="L516"></a><span class="ln"> 516</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HardResetResult</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> result<span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">SageFsError</span><span class="hljs-symbol">&gt;</span>
<a id="L517"></a><span class="ln"> 517</span>      <span class="hljs-comment">/// Reply to LevelRepl.</span>
<a id="L518"></a><span class="ln"> 518</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LevelResult</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> answer<span class="hljs-symbol">:</span> <span class="hljs-title">LevelAnswer</span>
<a id="L519"></a><span class="ln"> 519</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ScriptLoaded</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> result<span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">SageFsError</span><span class="hljs-symbol">&gt;</span>
<a id="L520"></a><span class="ln"> 520</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestRunResults</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> results<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestRunResult</span> array
<a id="L521"></a><span class="ln"> 521</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">InitialTestDiscovery</span> <span class="hljs-keyword">of</span> tests<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCase</span> array <span class="hljs-symbol">*</span> providers<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ProviderDescription</span> list
<a id="L522"></a><span class="ln"> 522</span>      <span class="hljs-comment">/// Reply to EvalLiveTestFile. Mirrors InitialTestDiscovery&#39;s `(tests,</span>
<a id="L523"></a><span class="ln"> 523</span>      <span class="hljs-comment">/// providers)` shape — same wire vocabulary, not a forked one — but</span>
<a id="L524"></a><span class="ln"> 524</span>      <span class="hljs-comment">/// wrapped in a Result so a parse/eval failure is a first-class DU case</span>
<a id="L525"></a><span class="ln"> 525</span>      <span class="hljs-comment">/// (fail-closed, Invariant 4 of live-testing-asyoutype-plan.md &#167;2)</span>
<a id="L526"></a><span class="ln"> 526</span>      <span class="hljs-comment">/// instead of an exception: on Error, the worker&#39;s dynamic discovery and</span>
<a id="L527"></a><span class="ln"> 527</span>      <span class="hljs-comment">/// run-test slots are left untouched and the caller must retain its</span>
<a id="L528"></a><span class="ln"> 528</span>      <span class="hljs-comment">/// last-good state rather than wipe to a false-empty or false-green view.</span>
<a id="L529"></a><span class="ln"> 529</span>      <span class="hljs-comment">/// On Ok, `tests` is already the LIVE MERGE (TestDiscoveryMerge.merge) of</span>
<a id="L530"></a><span class="ln"> 530</span>      <span class="hljs-comment">/// the compiled baseline with the freshly eval&#39;d dynamic discovery.</span>
<a id="L531"></a><span class="ln"> 531</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EvalLiveTestFileResult</span> <span class="hljs-keyword">of</span>
<a id="L532"></a><span class="ln"> 532</span>          replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span>
<a id="L533"></a><span class="ln"> 533</span>          result<span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCase</span> array <span class="hljs-symbol">*</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">ProviderDescription</span> list, <span class="hljs-title">SageFsError</span><span class="hljs-symbol">&gt;</span>
<a id="L534"></a><span class="ln"> 534</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">InstrumentationMapsResult</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> maps<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">InstrumentationMap</span> array
<a id="L535"></a><span class="ln"> 535</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AppRunResult</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> result<span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>, <span class="hljs-title">SageFsError</span><span class="hljs-symbol">&gt;</span>
<a id="L536"></a><span class="ln"> 536</span>      <span class="hljs-comment">/// Reply to DebugTestBegin and DebugTestContinue: the host agent&#39;s `TestDebug.DebugBegin` or `TestDebug.DebugProgress`</span>
<a id="L537"></a><span class="ln"> 537</span>      <span class="hljs-comment">/// as wire JSON (those types live in the host&#39;s own sources, which this file precedes, so they cannot be named here;</span>
<a id="L538"></a><span class="ln"> 538</span>      <span class="hljs-comment">/// the daemon read what it asked for back with `Serialization.tryDeserialize`).</span>
<a id="L539"></a><span class="ln"> 539</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugTestAnswer</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> answerJson<span class="hljs-symbol">:</span> string
<a id="L540"></a><span class="ln"> 540</span>      <span class="hljs-comment">/// Reply to SetSaveSource: the source the worker now takes its saves from.</span>
<a id="L541"></a><span class="ln"> 541</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SaveSourceSet</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> source<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">TrunkFollow</span>.<span class="hljs-title">SaveSource</span>
<a id="L542"></a><span class="ln"> 542</span>      <span class="hljs-comment">/// Reply to ApplySaves: what the save pipeline said about every file (`Delivered`), or that this worker has no hot reload</span>
<a id="L543"></a><span class="ln"> 543</span>      <span class="hljs-comment">/// pipeline to ask (`NoPipeline`).</span>
<a id="L544"></a><span class="ln"> 544</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SavesApplied</span> <span class="hljs-keyword">of</span> replyId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> outcome<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">TrunkFollow</span>.<span class="hljs-title">SessionOutcome</span>
<a id="L545"></a><span class="ln"> 545</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerReady</span>
<a id="L546"></a><span class="ln"> 546</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerShuttingDown</span>
<a id="L547"></a><span class="ln"> 547</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerError</span> <span class="hljs-keyword">of</span> <span class="hljs-title">SageFsError</span>
<a id="L548"></a><span class="ln"> 548</span>  
<a id="L549"></a><span class="ln"> 549</span>    <span class="hljs-comment">/// Transport abstraction — a function, not an interface.</span>
<a id="L550"></a><span class="ln"> 550</span>    <span class="hljs-comment">/// Same signature works for named pipes, HTTP, or in-process.</span>
<a id="L551"></a><span class="ln"> 551</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">SessionProxy</span> <span class="hljs-symbol">=</span> <span class="hljs-title">WorkerMessage</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">WorkerResponse</span><span class="hljs-symbol">&gt;</span>
<a id="L552"></a><span class="ln"> 552</span>  
<a id="L553"></a><span class="ln"> 553</span>    <span class="hljs-comment">/// Which messages count as the session actually being USED, as opposed to</span>
<a id="L554"></a><span class="ln"> 554</span>    <span class="hljs-comment">/// merely being checked on. `SessionInfo.LastActivity` (and therefore the</span>
<a id="L555"></a><span class="ln"> 555</span>    <span class="hljs-comment">/// dashboard&#39;s idle detection, `SessionDisplay.displayStatus`) is only ever</span>
<a id="L556"></a><span class="ln"> 556</span>    <span class="hljs-comment">/// as honest as this classification — a `GetStatus` poll must never count,</span>
<a id="L557"></a><span class="ln"> 557</span>    <span class="hljs-comment">/// or a genuinely idle session could never show idle again.</span>
<a id="L558"></a><span class="ln"> 558</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L559"></a><span class="ln"> 559</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">WorkerMessage</span> <span class="hljs-symbol">=</span>
<a id="L560"></a><span class="ln"> 560</span>      <span class="hljs-keyword">let</span> isActivity <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L561"></a><span class="ln"> 561</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">EvalCode</span> _
<a id="L562"></a><span class="ln"> 562</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">CheckCode</span> _
<a id="L563"></a><span class="ln"> 563</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">TypeCheckWithSymbols</span> _
<a id="L564"></a><span class="ln"> 564</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">GetCompletions</span> _
<a id="L565"></a><span class="ln"> 565</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">DescribeCompletion</span> _
<a id="L566"></a><span class="ln"> 566</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">GetReferences</span> _
<a id="L567"></a><span class="ln"> 567</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">LoadScript</span> _
<a id="L568"></a><span class="ln"> 568</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">RunTests</span> _
<a id="L569"></a><span class="ln"> 569</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">EvaluateLiveMember</span> _
<a id="L570"></a><span class="ln"> 570</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">EvalLiveTestFile</span> _
<a id="L571"></a><span class="ln"> 571</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">RunApp</span> _
<a id="L572"></a><span class="ln"> 572</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">StopApp</span> _
<a id="L573"></a><span class="ln"> 573</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">ApplySaves</span> _
<a id="L574"></a><span class="ln"> 574</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">DebugTestBegin</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L575"></a><span class="ln"> 575</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">CancelEval</span>
<a id="L576"></a><span class="ln"> 576</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">CancelEvalRequest</span> _
<a id="L577"></a><span class="ln"> 577</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">GetHostProcess</span> _
<a id="L578"></a><span class="ln"> 578</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">ResetSession</span> _
<a id="L579"></a><span class="ln"> 579</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">HardResetSession</span> _
<a id="L580"></a><span class="ln"> 580</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">LevelRepl</span> _
<a id="L581"></a><span class="ln"> 581</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">GetStatus</span> _
<a id="L582"></a><span class="ln"> 582</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">GetLiveValues</span> _
<a id="L583"></a><span class="ln"> 583</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">SetValueWalk</span> _
<a id="L584"></a><span class="ln"> 584</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">GetTestDiscovery</span> _
<a id="L585"></a><span class="ln"> 585</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">GetInstrumentationMaps</span> _
<a id="L586"></a><span class="ln"> 586</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">AwaitAppChange</span> _
<a id="L587"></a><span class="ln"> 587</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">DebugTestContinue</span> _
<a id="L588"></a><span class="ln"> 588</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">SetSaveSource</span> _
<a id="L589"></a><span class="ln"> 589</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">Shutdown</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L590"></a><span class="ln"> 590</span>  
<a id="L591"></a><span class="ln"> 591</span>    <span class="hljs-comment">/// What a message the daemon sends puts into (or takes out of) the worker&#39;s FSI session, as far as a confirming build</span>
<a id="L592"></a><span class="ln"> 592</span>    <span class="hljs-comment">/// needs to know: a swap of the worker drops all of it.</span>
<a id="L593"></a><span class="ln"> 593</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L594"></a><span class="ln"> 594</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">WorkPut</span> <span class="hljs-symbol">=</span>
<a id="L595"></a><span class="ln"> 595</span>      <span class="hljs-comment">/// Evaluated by hand: a REPL eval, or a script loaded.</span>
<a id="L596"></a><span class="ln"> 596</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HandEval</span>
<a id="L597"></a><span class="ln"> 597</span>      <span class="hljs-comment">/// The live loop evaluated this file&#39;s editor buffer.</span>
<a id="L598"></a><span class="ln"> 598</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Buffer</span> <span class="hljs-keyword">of</span> file<span class="hljs-symbol">:</span> string
<a id="L599"></a><span class="ln"> 599</span>      <span class="hljs-comment">/// A reset emptied the session.</span>
<a id="L600"></a><span class="ln"> 600</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Cleared</span>
<a id="L601"></a><span class="ln"> 601</span>      <span class="hljs-comment">/// A test is held in the worker&#39;s host for a debugger. A swap of the worker would take the host, and the hold with it.</span>
<a id="L602"></a><span class="ln"> 602</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugHold</span>
<a id="L603"></a><span class="ln"> 603</span>      <span class="hljs-comment">/// The held test ended or was never held. No message says so: the daemon&#39;s route reads the host&#39;s answer and notes it.</span>
<a id="L604"></a><span class="ln"> 604</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebugReleased</span>
<a id="L605"></a><span class="ln"> 605</span>      <span class="hljs-comment">/// Nothing the session would miss.</span>
<a id="L606"></a><span class="ln"> 606</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Nothing</span>
<a id="L607"></a><span class="ln"> 607</span>  
<a id="L608"></a><span class="ln"> 608</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L609"></a><span class="ln"> 609</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">WorkPut</span> <span class="hljs-symbol">=</span>
<a id="L610"></a><span class="ln"> 610</span>      <span class="hljs-comment">/// What this message puts into the session. Only the messages that define things, or empty the session, say</span>
<a id="L611"></a><span class="ln"> 611</span>      <span class="hljs-comment">/// anything; the rest is `Nothing`.</span>
<a id="L612"></a><span class="ln"> 612</span>      <span class="hljs-keyword">let</span> ofMessage (message<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerMessage</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">WorkPut</span> <span class="hljs-symbol">=</span>
<a id="L613"></a><span class="ln"> 613</span>        <span class="hljs-keyword">match</span> message <span class="hljs-keyword">with</span>
<a id="L614"></a><span class="ln"> 614</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">EvalCode</span> _
<a id="L615"></a><span class="ln"> 615</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">LoadScript</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkPut</span>.<span class="hljs-title">HandEval</span>
<a id="L616"></a><span class="ln"> 616</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">EvalLiveTestFile</span> (file, _, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkPut</span>.<span class="hljs-title">Buffer</span> file
<a id="L617"></a><span class="ln"> 617</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">ResetSession</span> _
<a id="L618"></a><span class="ln"> 618</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">HardResetSession</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkPut</span>.<span class="hljs-title">Cleared</span>
<a id="L619"></a><span class="ln"> 619</span>        <span class="hljs-comment">// A release is still the hold: it renews the daemon&#39;s note of it, so a test stopped at a breakpoint stays counted for as</span>
<a id="L620"></a><span class="ln"> 620</span>        <span class="hljs-comment">// long as its editor keeps asking.</span>
<a id="L621"></a><span class="ln"> 621</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">DebugTestBegin</span> _
<a id="L622"></a><span class="ln"> 622</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">DebugTestContinue</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkPut</span>.<span class="hljs-title">DebugHold</span>
<a id="L623"></a><span class="ln"> 623</span>        <span class="hljs-comment">// Every other message reads or runs what the session already holds. Each is listed, so a new message cannot slip</span>
<a id="L624"></a><span class="ln"> 624</span>        <span class="hljs-comment">// by unconsidered.</span>
<a id="L625"></a><span class="ln"> 625</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">CheckCode</span> _
<a id="L626"></a><span class="ln"> 626</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">TypeCheckWithSymbols</span> _
<a id="L627"></a><span class="ln"> 627</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">GetCompletions</span> _
<a id="L628"></a><span class="ln"> 628</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">DescribeCompletion</span> _
<a id="L629"></a><span class="ln"> 629</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">GetReferences</span> _
<a id="L630"></a><span class="ln"> 630</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">CancelEval</span>
<a id="L631"></a><span class="ln"> 631</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">CancelEvalRequest</span> _
<a id="L632"></a><span class="ln"> 632</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">LevelRepl</span> _
<a id="L633"></a><span class="ln"> 633</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">GetStatus</span> _
<a id="L634"></a><span class="ln"> 634</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">GetLiveValues</span> _
<a id="L635"></a><span class="ln"> 635</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">EvaluateLiveMember</span> _
<a id="L636"></a><span class="ln"> 636</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">SetValueWalk</span> _
<a id="L637"></a><span class="ln"> 637</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">RunTests</span> _
<a id="L638"></a><span class="ln"> 638</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">GetTestDiscovery</span> _
<a id="L639"></a><span class="ln"> 639</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">GetInstrumentationMaps</span> _
<a id="L640"></a><span class="ln"> 640</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">GetHostProcess</span> _
<a id="L641"></a><span class="ln"> 641</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">RunApp</span> _
<a id="L642"></a><span class="ln"> 642</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">StopApp</span> _
<a id="L643"></a><span class="ln"> 643</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">AwaitAppChange</span> _
<a id="L644"></a><span class="ln"> 644</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">SetSaveSource</span> _
<a id="L645"></a><span class="ln"> 645</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">ApplySaves</span> _
<a id="L646"></a><span class="ln"> 646</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerMessage</span>.<span class="hljs-title">Shutdown</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkPut</span>.<span class="hljs-title">Nothing</span>
<a id="L647"></a><span class="ln"> 647</span>  
<a id="L648"></a><span class="ln"> 648</span>    <span class="hljs-comment">/// What a reply says happened to the worker&#39;s FSI host.</span>
<a id="L649"></a><span class="ln"> 649</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L650"></a><span class="ln"> 650</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">HostChange</span> <span class="hljs-symbol">=</span>
<a id="L651"></a><span class="ln"> 651</span>      <span class="hljs-comment">/// Replaced by a host built from the build on disk, by a hard reset: the manager takes it as a rebuilt host.</span>
<a id="L652"></a><span class="ln"> 652</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HostRebuilt</span>
<a id="L653"></a><span class="ln"> 653</span>      <span class="hljs-comment">/// The same, by a level the manager asked for: the manager judges that answer itself (a save that landed meanwhile reopens the gap).</span>
<a id="L654"></a><span class="ln"> 654</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HostLeveled</span>
<a id="L655"></a><span class="ln"> 655</span>      <span class="hljs-comment">/// Replaced by a host warmed on the build the old one ran (a soft reset).</span>
<a id="L656"></a><span class="ln"> 656</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HostRewarmed</span>
<a id="L657"></a><span class="ln"> 657</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HostUntouched</span>
<a id="L658"></a><span class="ln"> 658</span>  
<a id="L659"></a><span class="ln"> 659</span>    <span class="hljs-comment">/// What a reply says about the worker&#39;s FSI host. Every case is listed, so a new reply cannot slip by unconsidered.</span>
<a id="L660"></a><span class="ln"> 660</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L661"></a><span class="ln"> 661</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">WorkerResponse</span> <span class="hljs-symbol">=</span>
<a id="L662"></a><span class="ln"> 662</span>      <span class="hljs-comment">/// What a reply says happened to the host: a hard reset that resolved Ok, or a level that answered Leveled, built it from the</span>
<a id="L663"></a><span class="ln"> 663</span>      <span class="hljs-comment">/// build on disk; a soft reset that resolved Ok warmed a new one on the build it had.</span>
<a id="L664"></a><span class="ln"> 664</span>      <span class="hljs-keyword">let</span> hostChange (response<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerResponse</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">HostChange</span> <span class="hljs-symbol">=</span>
<a id="L665"></a><span class="ln"> 665</span>        <span class="hljs-keyword">match</span> response <span class="hljs-keyword">with</span>
<a id="L666"></a><span class="ln"> 666</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">HardResetResult</span>(_, <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostChange</span>.<span class="hljs-title">HostRebuilt</span>
<a id="L667"></a><span class="ln"> 667</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">LevelResult</span>(_, <span class="hljs-title">LevelAnswer</span>.<span class="hljs-title">Leveled</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostChange</span>.<span class="hljs-title">HostLeveled</span>
<a id="L668"></a><span class="ln"> 668</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">ResetResult</span>(_, <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostChange</span>.<span class="hljs-title">HostRewarmed</span>
<a id="L669"></a><span class="ln"> 669</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">HardResetResult</span>(_, <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> _)
<a id="L670"></a><span class="ln"> 670</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">ResetResult</span>(_, <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> _)
<a id="L671"></a><span class="ln"> 671</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">LevelResult</span>(_, <span class="hljs-title">LevelAnswer</span>.<span class="hljs-title">LevelDeferred</span> _)
<a id="L672"></a><span class="ln"> 672</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">LevelResult</span>(_, <span class="hljs-title">LevelAnswer</span>.<span class="hljs-title">LevelFailed</span> _)
<a id="L673"></a><span class="ln"> 673</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">EvalResult</span> _
<a id="L674"></a><span class="ln"> 674</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">CheckResult</span> _
<a id="L675"></a><span class="ln"> 675</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">TypeCheckWithSymbolsResult</span> _
<a id="L676"></a><span class="ln"> 676</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">CompletionResult</span> _
<a id="L677"></a><span class="ln"> 677</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">DescriptionResult</span> _
<a id="L678"></a><span class="ln"> 678</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">ReferencesResult</span> _
<a id="L679"></a><span class="ln"> 679</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">HostProcessResult</span> _
<a id="L680"></a><span class="ln"> 680</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">StatusResult</span> _
<a id="L681"></a><span class="ln"> 681</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">LiveValuesResult</span> _
<a id="L682"></a><span class="ln"> 682</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">LiveMemberResult</span> _
<a id="L683"></a><span class="ln"> 683</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">EvalCancelled</span> _
<a id="L684"></a><span class="ln"> 684</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">ScriptLoaded</span> _
<a id="L685"></a><span class="ln"> 685</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">TestRunResults</span> _
<a id="L686"></a><span class="ln"> 686</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">InitialTestDiscovery</span> _
<a id="L687"></a><span class="ln"> 687</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">EvalLiveTestFileResult</span> _
<a id="L688"></a><span class="ln"> 688</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">InstrumentationMapsResult</span> _
<a id="L689"></a><span class="ln"> 689</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">AppRunResult</span> _
<a id="L690"></a><span class="ln"> 690</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">DebugTestAnswer</span> _
<a id="L691"></a><span class="ln"> 691</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">SaveSourceSet</span> _
<a id="L692"></a><span class="ln"> 692</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">SavesApplied</span> _
<a id="L693"></a><span class="ln"> 693</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">WorkerReady</span>
<a id="L694"></a><span class="ln"> 694</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">WorkerShuttingDown</span>
<a id="L695"></a><span class="ln"> 695</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerResponse</span>.<span class="hljs-title">WorkerError</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostChange</span>.<span class="hljs-title">HostUntouched</span>
<a id="L696"></a><span class="ln"> 696</span>  
<a id="L697"></a><span class="ln"> 697</span>    <span class="hljs-comment">/// Wrapping helpers for `SessionProxy` — kept next to the type so every</span>
<a id="L698"></a><span class="ln"> 698</span>    <span class="hljs-comment">/// place that resolves a proxy from worker URLs (`SessionManagementOps.GetProxy`,</span>
<a id="L699"></a><span class="ln"> 699</span>    <span class="hljs-comment">/// `EffectDeps.GetProxy`) can apply the SAME behavior instead of hand-rolling it.</span>
<a id="L700"></a><span class="ln"> 700</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">SessionProxy</span> <span class="hljs-symbol">=</span>
<a id="L701"></a><span class="ln"> 701</span>      <span class="hljs-comment">/// Wrap a proxy so every activity-bearing message (see `WorkerMessage.isActivity`)</span>
<a id="L702"></a><span class="ln"> 702</span>      <span class="hljs-comment">/// calls `touch` before being sent. This is the one place `TouchSession`</span>
<a id="L703"></a><span class="ln"> 703</span>      <span class="hljs-comment">/// gets posted — no route into a worker can forget it, because none of</span>
<a id="L704"></a><span class="ln"> 704</span>      <span class="hljs-comment">/// them call the worker any other way than through a `SessionProxy`.</span>
<a id="L705"></a><span class="ln"> 705</span>      <span class="hljs-keyword">let</span> touching (touch<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> unit) (proxy<span class="hljs-symbol">:</span> <span class="hljs-title">SessionProxy</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SessionProxy</span> <span class="hljs-symbol">=</span>
<a id="L706"></a><span class="ln"> 706</span>        <span class="hljs-keyword">fun</span> msg <span class="hljs-symbol">-&gt;</span>
<a id="L707"></a><span class="ln"> 707</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">WorkerMessage</span>.isActivity msg <span class="hljs-keyword">with</span>
<a id="L708"></a><span class="ln"> 708</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> touch ()
<a id="L709"></a><span class="ln"> 709</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L710"></a><span class="ln"> 710</span>          proxy msg
<a id="L711"></a><span class="ln"> 711</span>  
<a id="L712"></a><span class="ln"> 712</span>      <span class="hljs-comment">/// Wrap a proxy so every message that defines something in the worker&#39;s session, or empties it, calls `put` before it</span>
<a id="L713"></a><span class="ln"> 713</span>      <span class="hljs-comment">/// is sent. A confirming build asks what a swap of the worker would lose, and this is where that is counted: every</span>
<a id="L714"></a><span class="ln"> 714</span>      <span class="hljs-comment">/// route into a worker goes through a proxy, so none can forget to say it.</span>
<a id="L715"></a><span class="ln"> 715</span>      <span class="hljs-keyword">let</span> notingWork (put<span class="hljs-symbol">:</span> <span class="hljs-title">WorkPut</span> <span class="hljs-symbol">-&gt;</span> unit) (proxy<span class="hljs-symbol">:</span> <span class="hljs-title">SessionProxy</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SessionProxy</span> <span class="hljs-symbol">=</span>
<a id="L716"></a><span class="ln"> 716</span>        <span class="hljs-keyword">fun</span> msg <span class="hljs-symbol">-&gt;</span>
<a id="L717"></a><span class="ln"> 717</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">WorkPut</span>.ofMessage msg <span class="hljs-keyword">with</span>
<a id="L718"></a><span class="ln"> 718</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">WorkPut</span>.<span class="hljs-title">Nothing</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L719"></a><span class="ln"> 719</span>          <span class="hljs-symbol">|</span> work <span class="hljs-symbol">-&gt;</span> put work
<a id="L720"></a><span class="ln"> 720</span>          proxy msg
<a id="L721"></a><span class="ln"> 721</span>  
<a id="L722"></a><span class="ln"> 722</span>      <span class="hljs-comment">/// Wrap a proxy so a hard reset of the worker&#39;s own FSI host that resolves Ok calls `rebuilt` before the caller hears the</span>
<a id="L723"></a><span class="ln"> 723</span>      <span class="hljs-comment">/// answer. The host is then built from the build on disk, so a session that was behind its app is being brought level,</span>
<a id="L724"></a><span class="ln"> 724</span>      <span class="hljs-comment">/// whoever asked for the reset (an editor, the dashboard, a level). Nothing else the worker says is touched.</span>
<a id="L725"></a><span class="ln"> 725</span>      <span class="hljs-keyword">let</span> observingHostRebuilds (rebuilt<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> unit) (proxy<span class="hljs-symbol">:</span> <span class="hljs-title">SessionProxy</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SessionProxy</span> <span class="hljs-symbol">=</span>
<a id="L726"></a><span class="ln"> 726</span>        <span class="hljs-keyword">fun</span> msg <span class="hljs-symbol">-&gt;</span>
<a id="L727"></a><span class="ln"> 727</span>          async {
<a id="L728"></a><span class="ln"> 728</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> response <span class="hljs-symbol">=</span> proxy msg
<a id="L729"></a><span class="ln"> 729</span>            <span class="hljs-comment">// Only a hard reset is answered with a resolved `HardResetResult`, so the reply alone says it.</span>
<a id="L730"></a><span class="ln"> 730</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">WorkerResponse</span>.hostChange response <span class="hljs-keyword">with</span>
<a id="L731"></a><span class="ln"> 731</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">HostChange</span>.<span class="hljs-title">HostRebuilt</span> <span class="hljs-symbol">-&gt;</span> rebuilt ()
<a id="L732"></a><span class="ln"> 732</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">HostChange</span>.<span class="hljs-title">HostLeveled</span>
<a id="L733"></a><span class="ln"> 733</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">HostChange</span>.<span class="hljs-title">HostRewarmed</span>
<a id="L734"></a><span class="ln"> 734</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">HostChange</span>.<span class="hljs-title">HostUntouched</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L735"></a><span class="ln"> 735</span>            <span class="hljs-keyword">return</span> response
<a id="L736"></a><span class="ln"> 736</span>          }
<a id="L737"></a><span class="ln"> 737</span>  
<a id="L738"></a><span class="ln"> 738</span>    <span class="hljs-comment">/// Metadata for a managed session — displayed in dashboard, stored in persistence.</span>
<a id="L739"></a><span class="ln"> 739</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">SessionInfo</span> <span class="hljs-symbol">=</span> {
<a id="L740"></a><span class="ln"> 740</span>      <span class="hljs-title">Id</span><span class="hljs-symbol">:</span> <span class="hljs-title">SessionId</span>
<a id="L741"></a><span class="ln"> 741</span>      <span class="hljs-title">Name</span><span class="hljs-symbol">:</span> string option
<a id="L742"></a><span class="ln"> 742</span>      <span class="hljs-title">Projects</span><span class="hljs-symbol">:</span> string list
<a id="L743"></a><span class="ln"> 743</span>      <span class="hljs-title">WorkingDirectory</span><span class="hljs-symbol">:</span> string
<a id="L744"></a><span class="ln"> 744</span>      <span class="hljs-title">SolutionRoot</span><span class="hljs-symbol">:</span> string option
<a id="L745"></a><span class="ln"> 745</span>      <span class="hljs-title">CreatedAt</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L746"></a><span class="ln"> 746</span>      <span class="hljs-title">LastActivity</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L747"></a><span class="ln"> 747</span>      <span class="hljs-title">Status</span><span class="hljs-symbol">:</span> <span class="hljs-title">SessionLifecycleStatus</span>
<a id="L748"></a><span class="ln"> 748</span>      <span class="hljs-title">Workflow</span><span class="hljs-symbol">:</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>
<a id="L749"></a><span class="ln"> 749</span>      <span class="hljs-comment">/// The project currently in focus for &quot;Run App&quot; operations.</span>
<a id="L750"></a><span class="ln"> 750</span>      <span class="hljs-title">ActiveProject</span><span class="hljs-symbol">:</span> string option
<a id="L751"></a><span class="ln"> 751</span>      <span class="hljs-comment">/// Classification of all projects loaded in this session.</span>
<a id="L752"></a><span class="ln"> 752</span>      <span class="hljs-title">ProjectRoles</span><span class="hljs-symbol">:</span> <span class="hljs-title">ClassifiedProject</span> list
<a id="L753"></a><span class="ln"> 753</span>      <span class="hljs-comment">/// The app this session runs (&quot;Run App&quot;), as the user should see it.</span>
<a id="L754"></a><span class="ln"> 754</span>      <span class="hljs-title">App</span><span class="hljs-symbol">:</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>
<a id="L755"></a><span class="ln"> 755</span>      <span class="hljs-comment">/// What the last rebuild of this session did, recorded by SessionManager</span>
<a id="L756"></a><span class="ln"> 756</span>      <span class="hljs-comment">/// for every caller (MCP, dashboard, live testing, app run).</span>
<a id="L757"></a><span class="ln"> 757</span>      <span class="hljs-title">Rebuild</span><span class="hljs-symbol">:</span> <span class="hljs-title">LastRebuild</span>
<a id="L758"></a><span class="ln"> 758</span>      <span class="hljs-comment">/// What the worker last said a save did to the running process, recorded</span>
<a id="L759"></a><span class="ln"> 759</span>      <span class="hljs-comment">/// by SessionManager from the worker&#39;s reload stream.</span>
<a id="L760"></a><span class="ln"> 760</span>      <span class="hljs-title">Reload</span><span class="hljs-symbol">:</span> <span class="hljs-title">SessionReload</span>
<a id="L761"></a><span class="ln"> 761</span>      <span class="hljs-comment">/// Whether the REPL and live tests run the same build as the app. Folded by SessionManager from the worker&#39;s reload stream,</span>
<a id="L762"></a><span class="ln"> 762</span>      <span class="hljs-comment">/// and cleared when the worker is replaced.</span>
<a id="L763"></a><span class="ln"> 763</span>      <span class="hljs-title">Freshness</span><span class="hljs-symbol">:</span> <span class="hljs-title">ReplFreshness</span>
<a id="L764"></a><span class="ln"> 764</span>    }
<a id="L765"></a><span class="ln"> 765</span>  
<a id="L766"></a><span class="ln"> 766</span>    <span class="hljs-comment">/// Utilities for deriving display-friendly paths from session metadata.</span>
<a id="L767"></a><span class="ln"> 767</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">SessionInfo</span> <span class="hljs-symbol">=</span>
<a id="L768"></a><span class="ln"> 768</span>      <span class="hljs-comment">/// Walk up from `startDir` looking for the checkout root — a directory</span>
<a id="L769"></a><span class="ln"> 769</span>      <span class="hljs-comment">/// carrying a checkout marker (`.git`, directory OR file — a worktree&#39;s</span>
<a id="L770"></a><span class="ln"> 770</span>      <span class="hljs-comment">/// `.git` is a file). Delegates to `Checkout.classify`/`Checkout.root`;</span>
<a id="L771"></a><span class="ln"> 771</span>      <span class="hljs-comment">/// kept as its own function (same name/signature as before) because</span>
<a id="L772"></a><span class="ln"> 772</span>      <span class="hljs-comment">/// every existing caller resolves a plain `string option` root and does</span>
<a id="L773"></a><span class="ln"> 773</span>      <span class="hljs-comment">/// not need the fuller `Checkout` classification (worktree branch, &quot;not</span>
<a id="L774"></a><span class="ln"> 774</span>      <span class="hljs-comment">/// a git checkout&quot; vs &quot;no marker found&quot;) — see `SessionInfo.checkout`</span>
<a id="L775"></a><span class="ln"> 775</span>      <span class="hljs-comment">/// below for that. FIXED: this used to check `Directory.Exists &quot;.git&quot;`</span>
<a id="L776"></a><span class="ln"> 776</span>      <span class="hljs-comment">/// only, so from inside a git worktree it walked past the worktree&#39;s</span>
<a id="L777"></a><span class="ln"> 777</span>      <span class="hljs-comment">/// `.git` FILE straight to the main checkout&#39;s `.git` DIRECTORY further</span>
<a id="L778"></a><span class="ln"> 778</span>      <span class="hljs-comment">/// up and returned the WRONG (main checkout&#39;s) root — see</span>
<a id="L779"></a><span class="ln"> 779</span>      <span class="hljs-comment">/// sagefs-multiagent-vision.md &#167;1.6 #2.</span>
<a id="L780"></a><span class="ln"> 780</span>      <span class="hljs-keyword">let</span> findGitRoot (startDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L781"></a><span class="ln"> 781</span>        <span class="hljs-title">Checkout</span>.root (<span class="hljs-title">Checkout</span>.classify startDir)
<a id="L782"></a><span class="ln"> 782</span>  
<a id="L783"></a><span class="ln"> 783</span>      <span class="hljs-comment">/// The checkout a session&#39;s working directory sits in — a MAIN checkout,</span>
<a id="L784"></a><span class="ln"> 784</span>      <span class="hljs-comment">/// a git WORKTREE (with its own branch), or no git checkout at all.</span>
<a id="L785"></a><span class="ln"> 785</span>      <span class="hljs-comment">/// Computed on demand from `WorkingDirectory` rather than stored on</span>
<a id="L786"></a><span class="ln"> 786</span>      <span class="hljs-comment">/// `SessionInfo`: `SessionInfo` is constructed as a full record literal</span>
<a id="L787"></a><span class="ln"> 787</span>      <span class="hljs-comment">/// at ~50 call sites across the daemon and test suite, and `Checkout`</span>
<a id="L788"></a><span class="ln"> 788</span>      <span class="hljs-comment">/// classification is a few cheap filesystem stats, so storing it would</span>
<a id="L789"></a><span class="ln"> 789</span>      <span class="hljs-comment">/// only risk staleness for zero benefit over computing it where needed</span>
<a id="L790"></a><span class="ln"> 790</span>      <span class="hljs-comment">/// (routing, list_sessions, the sidebar).</span>
<a id="L791"></a><span class="ln"> 791</span>      <span class="hljs-keyword">let</span> checkout (info<span class="hljs-symbol">:</span> <span class="hljs-title">SessionInfo</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Checkout</span>.<span class="hljs-title">Checkout</span> <span class="hljs-symbol">=</span>
<a id="L792"></a><span class="ln"> 792</span>        <span class="hljs-title">Checkout</span>.classify info.<span class="hljs-title">WorkingDirectory</span>
<a id="L793"></a><span class="ln"> 793</span>  
<a id="L794"></a><span class="ln"> 794</span>      <span class="hljs-comment">/// Walk up from workingDir to find the nearest directory containing .sln or .slnx.</span>
<a id="L795"></a><span class="ln"> 795</span>      <span class="hljs-comment">/// Skips directories that do not exist (graceful for tests and missing paths).</span>
<a id="L796"></a><span class="ln"> 796</span>      <span class="hljs-keyword">let</span> findSolutionRoot (workingDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L797"></a><span class="ln"> 797</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> walk (dir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L798"></a><span class="ln"> 798</span>          <span class="hljs-keyword">let</span> parent <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> dir
<a id="L799"></a><span class="ln"> 799</span>          <span class="hljs-keyword">match</span> isNull parent <span class="hljs-symbol">||</span> parent <span class="hljs-symbol">=</span> dir <span class="hljs-keyword">with</span>
<a id="L800"></a><span class="ln"> 800</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L801"></a><span class="ln"> 801</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L802"></a><span class="ln"> 802</span>            <span class="hljs-keyword">let</span> hasSln <span class="hljs-symbol">=</span>
<a id="L803"></a><span class="ln"> 803</span>              <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> dir <span class="hljs-symbol">&amp;&amp;</span>
<a id="L804"></a><span class="ln"> 804</span>              (<span class="hljs-title">Directory</span>.<span class="hljs-title">GetFiles</span>(dir, <span class="hljs-string">&quot;*.sln&quot;</span>)
<a id="L805"></a><span class="ln"> 805</span>               <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.append (<span class="hljs-title">Directory</span>.<span class="hljs-title">GetFiles</span>(dir, <span class="hljs-string">&quot;*.slnx&quot;</span>))
<a id="L806"></a><span class="ln"> 806</span>               <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.isEmpty
<a id="L807"></a><span class="ln"> 807</span>               <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">not</span>)
<a id="L808"></a><span class="ln"> 808</span>            <span class="hljs-keyword">match</span> hasSln <span class="hljs-keyword">with</span>
<a id="L809"></a><span class="ln"> 809</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> dir
<a id="L810"></a><span class="ln"> 810</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> walk parent
<a id="L811"></a><span class="ln"> 811</span>        walk workingDir
<a id="L812"></a><span class="ln"> 812</span>  
<a id="L813"></a><span class="ln"> 813</span>      <span class="hljs-comment">/// Extract a short display name: last path segment of solution root or working dir.</span>
<a id="L814"></a><span class="ln"> 814</span>      <span class="hljs-keyword">let</span> displayName (info<span class="hljs-symbol">:</span> <span class="hljs-title">SessionInfo</span>) <span class="hljs-symbol">=</span>
<a id="L815"></a><span class="ln"> 815</span>        <span class="hljs-keyword">let</span> getLastSegment (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L816"></a><span class="ln"> 816</span>          <span class="hljs-keyword">let</span> normalized <span class="hljs-symbol">=</span> path.<span class="hljs-title">TrimEnd</span>(&#39;<span class="hljs-symbol">/</span>&#39;, &#39;\\&#39;).<span class="hljs-title">Replace</span>(&#39;\\&#39;, &#39;<span class="hljs-symbol">/</span>&#39;)
<a id="L817"></a><span class="ln"> 817</span>          <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span> normalized
<a id="L818"></a><span class="ln"> 818</span>        <span class="hljs-keyword">match</span> info.<span class="hljs-title">SolutionRoot</span> <span class="hljs-keyword">with</span>
<a id="L819"></a><span class="ln"> 819</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> root <span class="hljs-symbol">-&gt;</span> getLastSegment root
<a id="L820"></a><span class="ln"> 820</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> getLastSegment info.<span class="hljs-title">WorkingDirectory</span>
<a id="L821"></a><span class="ln"> 821</span>  
<a id="L822"></a><span class="ln"> 822</span>    <span class="hljs-comment">/// The daemon-to-worker wire: `Json.workerWire` (camelCase keys, F# unions as adjacent tags).</span>
<a id="L823"></a><span class="ln"> 823</span>    <span class="hljs-comment">/// This module is the wire&#39;s name inside the protocol; `SageFs.Json` owns how it is written.</span>
<a id="L824"></a><span class="ln"> 824</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Serialization</span> <span class="hljs-symbol">=</span>
<a id="L825"></a><span class="ln"> 825</span>      <span class="hljs-comment">/// The wire&#39;s options object, for the rare caller that needs one.</span>
<a id="L826"></a><span class="ln"> 826</span>      <span class="hljs-keyword">let</span> jsonOptions <span class="hljs-symbol">=</span> <span class="hljs-title">Json</span>.optionsOf <span class="hljs-title">Json</span>.workerWire
<a id="L827"></a><span class="ln"> 827</span>  
<a id="L828"></a><span class="ln"> 828</span>      <span class="hljs-comment">/// Serialize a value to the wire&#39;s JSON text.</span>
<a id="L829"></a><span class="ln"> 829</span>      <span class="hljs-keyword">let</span> serialize<span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">T</span><span class="hljs-symbol">&gt;</span> (value<span class="hljs-symbol">:</span> &#39;<span class="hljs-title">T</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L830"></a><span class="ln"> 830</span>        <span class="hljs-title">Json</span>.serialize <span class="hljs-title">Json</span>.workerWire value
<a id="L831"></a><span class="ln"> 831</span>  
<a id="L832"></a><span class="ln"> 832</span>      <span class="hljs-comment">/// Read wire JSON back into a value. A payload that does not parse, or does not have the</span>
<a id="L833"></a><span class="ln"> 833</span>      <span class="hljs-comment">/// shape of `&#39;T`, is an `Error` carrying why.</span>
<a id="L834"></a><span class="ln"> 834</span>      <span class="hljs-keyword">let</span> tryDeserialize<span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">T</span><span class="hljs-symbol">&gt;</span> (json<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">T</span>, <span class="hljs-title">SageFsError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L835"></a><span class="ln"> 835</span>        <span class="hljs-title">Json</span>.deserialize<span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">T</span><span class="hljs-symbol">&gt;</span> <span class="hljs-title">Json</span>.workerWire json
<a id="L836"></a><span class="ln"> 836</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.mapError (<span class="hljs-keyword">fun</span> error <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SageFsError</span>.<span class="hljs-title">JsonParseError</span>(<span class="hljs-string">&quot;the worker wire&quot;</span>, <span class="hljs-title">JsonError</span>.describe error))
<a id="L837"></a><span class="ln"> 837</span>  
<a id="L838"></a><span class="ln"> 838</span>      <span class="hljs-comment">/// `tryDeserialize` that raises a `JsonException` carrying the reason. It stays for the callers</span>
<a id="L839"></a><span class="ln"> 839</span>      <span class="hljs-comment">/// in SageFs/ that still expect a value back; new code uses `tryDeserialize` and handles the</span>
<a id="L840"></a><span class="ln"> 840</span>      <span class="hljs-comment">/// Error.</span>
<a id="L841"></a><span class="ln"> 841</span>      <span class="hljs-keyword">let</span> deserialize<span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">T</span><span class="hljs-symbol">&gt;</span> (json<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> &#39;<span class="hljs-title">T</span> <span class="hljs-symbol">=</span>
<a id="L842"></a><span class="ln"> 842</span>        <span class="hljs-keyword">match</span> tryDeserialize<span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">T</span><span class="hljs-symbol">&gt;</span> json <span class="hljs-keyword">with</span>
<a id="L843"></a><span class="ln"> 843</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> value <span class="hljs-symbol">-&gt;</span> value
<a id="L844"></a><span class="ln"> 844</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> error <span class="hljs-symbol">-&gt;</span> raise (<span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>.<span class="hljs-title">JsonException</span>(<span class="hljs-title">SageFsError</span>.describe error))
<a id="L845"></a><span class="ln"> 845</span>  
</pre></body></html>