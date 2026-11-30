<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/WorkerAuth.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/WorkerAuth.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Concurrent</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>.<span class="hljs-title">Http</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>.<span class="hljs-title">Http</span>.<span class="hljs-title">Headers</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Security</span>.<span class="hljs-title">Cryptography</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>
<a id="L11"></a><span class="ln">  11</span>  
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// The worker&#39;s own credential. A worker listens on `127.0.0.1:&lt;ephemeral&gt;` and runs F# for whoever sends `/eval`, so</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// before this any process that could reach loopback (a sandboxed agent with host networking, another user on the</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// machine) could run code as the user without ever touching the daemon. The daemon draws a random secret for each</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// worker it starts, hands it over in the worker&#39;s spawn environment (`secretEnvVar`) and sends it as</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// `Authorization: Bearer` on every call. The worker refuses a request without it on every route but the dev-reload</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// stream, which a browser page reads and cannot add a header to.</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">///</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// The secret never reaches the FSI host the user&#39;s code runs in: the worker takes it out of its own environment when</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// it reads it, and `ProcessEnvironment.poisonedVariables` strips it from every spawn.</span>
<a id="L21"></a><span class="ln">  21</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">WorkerAuth</span> <span class="hljs-symbol">=</span>
<a id="L23"></a><span class="ln">  23</span>  
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-comment">/// The variable the daemon puts the secret in, for the worker it starts and nothing else.</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-keyword">let</span> secretEnvVar <span class="hljs-symbol">=</span> <span class="hljs-title">ProcessEnvironment</span>.workerSecretEnvVar
<a id="L26"></a><span class="ln">  26</span>  
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-comment">/// 32 random bytes, base64url. Never logged, never shown to a client.</span>
<a id="L28"></a><span class="ln">  28</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Struct</span><span class="hljs-symbol">&gt;</span>]
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">WorkerSecret</span> <span class="hljs-symbol">=</span> <span class="hljs-title">WorkerSecret</span> <span class="hljs-keyword">of</span> string
<a id="L30"></a><span class="ln">  30</span>  
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-keyword">let</span> textOf (<span class="hljs-title">WorkerSecret</span> text) <span class="hljs-symbol">=</span> text
<a id="L32"></a><span class="ln">  32</span>  
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-comment">/// A fresh secret from the OS random source.</span>
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-keyword">let</span> generate () <span class="hljs-symbol">:</span> <span class="hljs-title">WorkerSecret</span> <span class="hljs-symbol">=</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-title">RandomNumberGenerator</span>.<span class="hljs-title">GetBytes</span> <span class="hljs-number">32</span>
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Convert</span>.<span class="hljs-title">ToBase64String</span>
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">fun</span> text <span class="hljs-symbol">-&gt;</span> text.<span class="hljs-title">TrimEnd</span>(&#39;<span class="hljs-symbol">=</span>&#39;).<span class="hljs-title">Replace</span>(&#39;<span class="hljs-symbol">+</span>&#39;, &#39;<span class="hljs-symbol">-</span>&#39;).<span class="hljs-title">Replace</span>(&#39;<span class="hljs-symbol">/</span>&#39;, &#39;_&#39;)
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">WorkerSecret</span>
<a id="L39"></a><span class="ln">  39</span>  
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-comment">/// What the worker was started with.</span>
<a id="L41"></a><span class="ln">  41</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Expected</span> <span class="hljs-symbol">=</span>
<a id="L43"></a><span class="ln">  43</span>      <span class="hljs-comment">/// The daemon started this worker and gave it a secret: every route but the browser stream needs it.</span>
<a id="L44"></a><span class="ln">  44</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Required</span> <span class="hljs-keyword">of</span> <span class="hljs-title">WorkerSecret</span>
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-comment">/// No secret in the environment: a worker started by hand or a test&#39;s in-process server. The daemon never starts</span>
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-comment">/// one like this, and a caller cannot take a secret away from a worker that has one.</span>
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotConfigured</span>
<a id="L48"></a><span class="ln">  48</span>  
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-comment">/// Who may call a route.</span>
<a id="L50"></a><span class="ln">  50</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">RouteCredential</span> <span class="hljs-symbol">=</span>
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-comment">/// Only the daemon calls it, so it carries the secret.</span>
<a id="L53"></a><span class="ln">  53</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonOnly</span>
<a id="L54"></a><span class="ln">  54</span>      <span class="hljs-comment">/// The dev-reload SSE stream: the script injected into the user&#39;s own app opens it with `EventSource`, which</span>
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-comment">/// cannot send a header. It stays behind the origin gate alone and only streams reload notices.</span>
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">BrowserStream</span>
<a id="L57"></a><span class="ln">  57</span>  
<a id="L58"></a><span class="ln">  58</span>    <span class="hljs-keyword">let</span> credentialOf (route<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerRoute</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">RouteCredential</span> <span class="hljs-symbol">=</span>
<a id="L59"></a><span class="ln">  59</span>      <span class="hljs-keyword">match</span> route <span class="hljs-keyword">with</span>
<a id="L60"></a><span class="ln">  60</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">DevReloadStream</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">RouteCredential</span>.<span class="hljs-title">BrowserStream</span>
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">DiagThreadpool</span>
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">Status</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">LiveValues</span>
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">LiveValuesEvaluate</span>
<a id="L65"></a><span class="ln">  65</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">LiveValuesMode</span>
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">Eval</span>
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">Check</span>
<a id="L68"></a><span class="ln">  68</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">TypecheckSymbols</span>
<a id="L69"></a><span class="ln">  69</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">Completions</span>
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">CompletionDescription</span>
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">References</span>
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">HostProcess</span>
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">Cancel</span>
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">CancelRequest</span>
<a id="L75"></a><span class="ln">  75</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">LoadScript</span>
<a id="L76"></a><span class="ln">  76</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">Reset</span>
<a id="L77"></a><span class="ln">  77</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">HardReset</span>
<a id="L78"></a><span class="ln">  78</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">LevelRepl</span>
<a id="L79"></a><span class="ln">  79</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">RunTests</span>
<a id="L80"></a><span class="ln">  80</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">RunTestsStream</span>
<a id="L81"></a><span class="ln">  81</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">TestDiscovery</span>
<a id="L82"></a><span class="ln">  82</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">EvalLiveTestFile</span>
<a id="L83"></a><span class="ln">  83</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">InstrumentationMaps</span>
<a id="L84"></a><span class="ln">  84</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">Shutdown</span>
<a id="L85"></a><span class="ln">  85</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">SessionWarmupContext</span>
<a id="L86"></a><span class="ln">  86</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">HotReload</span>
<a id="L87"></a><span class="ln">  87</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">HotReloadToggle</span>
<a id="L88"></a><span class="ln">  88</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">HotReloadResetState</span>
<a id="L89"></a><span class="ln">  89</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">HotReloadReflectionMode</span>
<a id="L90"></a><span class="ln">  90</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">HotReloadWatchAll</span>
<a id="L91"></a><span class="ln">  91</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">HotReloadUnwatchAll</span>
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">HotReloadWatchProject</span>
<a id="L93"></a><span class="ln">  93</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">HotReloadUnwatchProject</span>
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">HotReloadWatchDirectory</span>
<a id="L95"></a><span class="ln">  95</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">HotReloadUnwatchDirectory</span>
<a id="L96"></a><span class="ln">  96</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">RunApp</span>
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">StopApp</span>
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">AwaitAppChange</span>
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">DebugTest</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">DebugTestContinue</span>
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">SaveSource</span>
<a id="L102"></a><span class="ln"> 102</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">ApplySaves</span>
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerRoute</span>.<span class="hljs-title">HotReloadLastOutcome</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">RouteCredential</span>.<span class="hljs-title">DaemonOnly</span>
<a id="L104"></a><span class="ln"> 104</span>  
<a id="L105"></a><span class="ln"> 105</span>    <span class="hljs-comment">/// A request the route table does not know is judged as a daemon route: a 404 for the daemon, a 401 for anyone else.</span>
<a id="L106"></a><span class="ln"> 106</span>    <span class="hljs-keyword">let</span> credentialOfRequest (request<span class="hljs-symbol">:</span> <span class="hljs-title">RequestRoute</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">RouteCredential</span> <span class="hljs-symbol">=</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">WorkerRoute</span>.tryOfRequest request <span class="hljs-keyword">with</span>
<a id="L108"></a><span class="ln"> 108</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> route <span class="hljs-symbol">-&gt;</span> credentialOf route
<a id="L109"></a><span class="ln"> 109</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">RouteCredential</span>.<span class="hljs-title">DaemonOnly</span>
<a id="L110"></a><span class="ln"> 110</span>  
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-comment">/// Why a request was refused.</span>
<a id="L112"></a><span class="ln"> 112</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L113"></a><span class="ln"> 113</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Refusal</span> <span class="hljs-symbol">=</span>
<a id="L114"></a><span class="ln"> 114</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NoCredential</span>
<a id="L115"></a><span class="ln"> 115</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotBearer</span>
<a id="L116"></a><span class="ln"> 116</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WrongSecret</span>
<a id="L117"></a><span class="ln"> 117</span>  
<a id="L118"></a><span class="ln"> 118</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L119"></a><span class="ln"> 119</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Verdict</span> <span class="hljs-symbol">=</span>
<a id="L120"></a><span class="ln"> 120</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Admit</span>
<a id="L121"></a><span class="ln"> 121</span>      <span class="hljs-comment">/// The browser stream: the origin gate decides alone.</span>
<a id="L122"></a><span class="ln"> 122</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Exempt</span>
<a id="L123"></a><span class="ln"> 123</span>      <span class="hljs-comment">/// A worker with no secret configured admits what the origin gate admits.</span>
<a id="L124"></a><span class="ln"> 124</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unsecured</span>
<a id="L125"></a><span class="ln"> 125</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Refuse</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Refusal</span>
<a id="L126"></a><span class="ln"> 126</span>  
<a id="L127"></a><span class="ln"> 127</span>    <span class="hljs-keyword">let</span> bearerPrefix <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Bearer &quot;</span>
<a id="L128"></a><span class="ln"> 128</span>  
<a id="L129"></a><span class="ln"> 129</span>    <span class="hljs-keyword">let</span> sameSecret (expected<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerSecret</span>) (presented<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L130"></a><span class="ln"> 130</span>      <span class="hljs-title">CryptographicOperations</span>.<span class="hljs-title">FixedTimeEquals</span>(
<a id="L131"></a><span class="ln"> 131</span>        <span class="hljs-title">ReadOnlySpan</span>(<span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>.<span class="hljs-title">GetBytes</span>(textOf expected)),
<a id="L132"></a><span class="ln"> 132</span>        <span class="hljs-title">ReadOnlySpan</span>(<span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>.<span class="hljs-title">GetBytes</span> presented))
<a id="L133"></a><span class="ln"> 133</span>  
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-comment">/// Pure: whether one request may reach its route. `authorization` is the request&#39;s `Authorization` header, if any.</span>
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-keyword">let</span> decide (expected<span class="hljs-symbol">:</span> <span class="hljs-title">Expected</span>) (credential<span class="hljs-symbol">:</span> <span class="hljs-title">RouteCredential</span>) (authorization<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">:</span> <span class="hljs-title">Verdict</span> <span class="hljs-symbol">=</span>
<a id="L136"></a><span class="ln"> 136</span>      <span class="hljs-keyword">match</span> credential, expected <span class="hljs-keyword">with</span>
<a id="L137"></a><span class="ln"> 137</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RouteCredential</span>.<span class="hljs-title">BrowserStream</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Verdict</span>.<span class="hljs-title">Exempt</span>
<a id="L138"></a><span class="ln"> 138</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RouteCredential</span>.<span class="hljs-title">DaemonOnly</span>, <span class="hljs-title">Expected</span>.<span class="hljs-title">NotConfigured</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Verdict</span>.<span class="hljs-title">Unsecured</span>
<a id="L139"></a><span class="ln"> 139</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RouteCredential</span>.<span class="hljs-title">DaemonOnly</span>, <span class="hljs-title">Expected</span>.<span class="hljs-title">Required</span> secret <span class="hljs-symbol">-&gt;</span>
<a id="L140"></a><span class="ln"> 140</span>        <span class="hljs-keyword">match</span> authorization <span class="hljs-keyword">with</span>
<a id="L141"></a><span class="ln"> 141</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Verdict</span>.<span class="hljs-title">Refuse</span> <span class="hljs-title">Refusal</span>.<span class="hljs-title">NoCredential</span>
<a id="L142"></a><span class="ln"> 142</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> header <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> (header.<span class="hljs-title">StartsWith</span>(bearerPrefix, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>)) <span class="hljs-symbol">-&gt;</span>
<a id="L143"></a><span class="ln"> 143</span>          <span class="hljs-title">Verdict</span>.<span class="hljs-title">Refuse</span> <span class="hljs-title">Refusal</span>.<span class="hljs-title">NotBearer</span>
<a id="L144"></a><span class="ln"> 144</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> header <span class="hljs-symbol">-&gt;</span>
<a id="L145"></a><span class="ln"> 145</span>          <span class="hljs-keyword">match</span> sameSecret secret (header.<span class="hljs-title">Substring</span>(bearerPrefix.<span class="hljs-title">Length</span>).<span class="hljs-title">Trim</span>()) <span class="hljs-keyword">with</span>
<a id="L146"></a><span class="ln"> 146</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Verdict</span>.<span class="hljs-title">Admit</span>
<a id="L147"></a><span class="ln"> 147</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Verdict</span>.<span class="hljs-title">Refuse</span> <span class="hljs-title">Refusal</span>.<span class="hljs-title">WrongSecret</span>
<a id="L148"></a><span class="ln"> 148</span>  
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Refusal</span> <span class="hljs-symbol">=</span>
<a id="L150"></a><span class="ln"> 150</span>      <span class="hljs-comment">/// The status a refusal answers with.</span>
<a id="L151"></a><span class="ln"> 151</span>      <span class="hljs-keyword">let</span> statusCode (_<span class="hljs-symbol">:</span> <span class="hljs-title">Refusal</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span> <span class="hljs-number">401</span>
<a id="L152"></a><span class="ln"> 152</span>  
<a id="L153"></a><span class="ln"> 153</span>      <span class="hljs-comment">/// What the refused caller reads: what the route needs, and where to go instead.</span>
<a id="L154"></a><span class="ln"> 154</span>      <span class="hljs-keyword">let</span> describe (refusal<span class="hljs-symbol">:</span> <span class="hljs-title">Refusal</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L155"></a><span class="ln"> 155</span>        <span class="hljs-keyword">let</span> what <span class="hljs-symbol">=</span>
<a id="L156"></a><span class="ln"> 156</span>          <span class="hljs-keyword">match</span> refusal <span class="hljs-keyword">with</span>
<a id="L157"></a><span class="ln"> 157</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Refusal</span>.<span class="hljs-title">NoCredential</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;the request carried no Authorization header&quot;</span>
<a id="L158"></a><span class="ln"> 158</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Refusal</span>.<span class="hljs-title">NotBearer</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;the Authorization header is not a Bearer credential&quot;</span>
<a id="L159"></a><span class="ln"> 159</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Refusal</span>.<span class="hljs-title">WrongSecret</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;the Bearer credential is not this worker&#39;s&quot;</span>
<a id="L160"></a><span class="ln"> 160</span>        sprintf
<a id="L161"></a><span class="ln"> 161</span>          <span class="hljs-string">&quot;Unauthorized: %s. This worker answers only the SageFs daemon that started it, which sends `Authorization: Bearer &lt;secret&gt;`, the daemon&#39;s own per-worker credential that no client is given. Reach the session through the daemon instead: its MCP tools or its HTTP API.&quot;</span>
<a id="L162"></a><span class="ln"> 162</span>          what
<a id="L163"></a><span class="ln"> 163</span>  
<a id="L164"></a><span class="ln"> 164</span>    <span class="hljs-comment">/// The worker&#39;s side: the secret its environment holds, read once and then taken out of the process environment so</span>
<a id="L165"></a><span class="ln"> 165</span>    <span class="hljs-comment">/// nothing the worker runs or starts can read it. `run_app` runs the user&#39;s app inside the worker process, so the</span>
<a id="L166"></a><span class="ln"> 166</span>    <span class="hljs-comment">/// poison list alone (which covers what the worker starts) is not enough.</span>
<a id="L167"></a><span class="ln"> 167</span>    <span class="hljs-keyword">let</span> readExpectedOnce <span class="hljs-symbol">:</span> <span class="hljs-title">Lazy</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Expected</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L168"></a><span class="ln"> 168</span>      <span class="hljs-keyword">lazy</span> (
<a id="L169"></a><span class="ln"> 169</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> secretEnvVar <span class="hljs-keyword">with</span>
<a id="L170"></a><span class="ln"> 170</span>        <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Expected</span>.<span class="hljs-title">NotConfigured</span>
<a id="L171"></a><span class="ln"> 171</span>        <span class="hljs-symbol">|</span> text <span class="hljs-keyword">when</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> text <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Expected</span>.<span class="hljs-title">NotConfigured</span>
<a id="L172"></a><span class="ln"> 172</span>        <span class="hljs-symbol">|</span> text <span class="hljs-symbol">-&gt;</span>
<a id="L173"></a><span class="ln"> 173</span>          <span class="hljs-title">Environment</span>.<span class="hljs-title">SetEnvironmentVariable</span>(secretEnvVar, <span class="hljs-keyword">null</span>)
<a id="L174"></a><span class="ln"> 174</span>          <span class="hljs-title">Expected</span>.<span class="hljs-title">Required</span>(<span class="hljs-title">WorkerSecret</span>(text.<span class="hljs-title">Trim</span>())))
<a id="L175"></a><span class="ln"> 175</span>  
<a id="L176"></a><span class="ln"> 176</span>    <span class="hljs-comment">/// The daemon&#39;s side: which secret each running worker holds. A secret is known by the worker&#39;s process id from the</span>
<a id="L177"></a><span class="ln"> 177</span>    <span class="hljs-comment">/// moment it is spawned, and by its port once the worker reports it; `forget` drops both when the process exits.</span>
<a id="L178"></a><span class="ln"> 178</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Registry</span> <span class="hljs-symbol">=</span>
<a id="L179"></a><span class="ln"> 179</span>      <span class="hljs-keyword">let</span> byProcess <span class="hljs-symbol">=</span> <span class="hljs-title">ConcurrentDictionary</span><span class="hljs-symbol">&lt;</span>int, <span class="hljs-title">WorkerSecret</span><span class="hljs-symbol">&gt;</span>()
<a id="L180"></a><span class="ln"> 180</span>      <span class="hljs-keyword">let</span> byPort <span class="hljs-symbol">=</span> <span class="hljs-title">ConcurrentDictionary</span><span class="hljs-symbol">&lt;</span>int, <span class="hljs-title">WorkerSecret</span><span class="hljs-symbol">&gt;</span>()
<a id="L181"></a><span class="ln"> 181</span>  
<a id="L182"></a><span class="ln"> 182</span>      <span class="hljs-keyword">let</span> rememberProcess (processId<span class="hljs-symbol">:</span> int) (secret<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerSecret</span>) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span> byProcess[processId] <span class="hljs-symbol">&lt;-</span> secret
<a id="L183"></a><span class="ln"> 183</span>  
<a id="L184"></a><span class="ln"> 184</span>      <span class="hljs-comment">/// The worker reported `baseUrl`: requests to that port carry its secret from now on.</span>
<a id="L185"></a><span class="ln"> 185</span>      <span class="hljs-keyword">let</span> bindUrl (processId<span class="hljs-symbol">:</span> int) (baseUrl<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L186"></a><span class="ln"> 186</span>        <span class="hljs-keyword">match</span> byProcess.<span class="hljs-title">TryGetValue</span> processId, <span class="hljs-title">Uri</span>.<span class="hljs-title">TryCreate</span>(baseUrl, <span class="hljs-title">UriKind</span>.<span class="hljs-title">Absolute</span>) <span class="hljs-keyword">with</span>
<a id="L187"></a><span class="ln"> 187</span>        <span class="hljs-symbol">|</span> (<span class="hljs-literal">true</span>, secret), (<span class="hljs-literal">true</span>, uri) <span class="hljs-keyword">when</span> uri.<span class="hljs-title">IsLoopback</span> <span class="hljs-symbol">-&gt;</span> byPort[uri.<span class="hljs-title">Port</span>] <span class="hljs-symbol">&lt;-</span> secret
<a id="L188"></a><span class="ln"> 188</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L189"></a><span class="ln"> 189</span>  
<a id="L190"></a><span class="ln"> 190</span>      <span class="hljs-keyword">let</span> forget (processId<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L191"></a><span class="ln"> 191</span>        <span class="hljs-keyword">match</span> byProcess.<span class="hljs-title">TryRemove</span> processId <span class="hljs-keyword">with</span>
<a id="L192"></a><span class="ln"> 192</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, secret <span class="hljs-symbol">-&gt;</span>
<a id="L193"></a><span class="ln"> 193</span>          <span class="hljs-keyword">for</span> entry <span class="hljs-keyword">in</span> byPort <span class="hljs-keyword">do</span>
<a id="L194"></a><span class="ln"> 194</span>            <span class="hljs-keyword">match</span> entry.<span class="hljs-title">Value</span> <span class="hljs-symbol">=</span> secret <span class="hljs-keyword">with</span>
<a id="L195"></a><span class="ln"> 195</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> byPort.<span class="hljs-title">TryRemove</span>(<span class="hljs-title">KeyValuePair</span>(entry.<span class="hljs-title">Key</span>, entry.<span class="hljs-title">Value</span>)) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L196"></a><span class="ln"> 196</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L197"></a><span class="ln"> 197</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L198"></a><span class="ln"> 198</span>  
<a id="L199"></a><span class="ln"> 199</span>      <span class="hljs-comment">/// The secret for a request to `uri`, when it is a worker this daemon started.</span>
<a id="L200"></a><span class="ln"> 200</span>      <span class="hljs-keyword">let</span> tryFor (uri<span class="hljs-symbol">:</span> <span class="hljs-title">Uri</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">WorkerSecret</span> option <span class="hljs-symbol">=</span>
<a id="L201"></a><span class="ln"> 201</span>        <span class="hljs-keyword">match</span> uri <span class="hljs-keyword">with</span>
<a id="L202"></a><span class="ln"> 202</span>        <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L203"></a><span class="ln"> 203</span>        <span class="hljs-symbol">|</span> uri <span class="hljs-keyword">when</span> uri.<span class="hljs-title">IsAbsoluteUri</span> <span class="hljs-symbol">&amp;&amp;</span> uri.<span class="hljs-title">IsLoopback</span> <span class="hljs-symbol">-&gt;</span>
<a id="L204"></a><span class="ln"> 204</span>          <span class="hljs-keyword">match</span> byPort.<span class="hljs-title">TryGetValue</span> uri.<span class="hljs-title">Port</span> <span class="hljs-keyword">with</span>
<a id="L205"></a><span class="ln"> 205</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, secret <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> secret
<a id="L206"></a><span class="ln"> 206</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L207"></a><span class="ln"> 207</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L208"></a><span class="ln"> 208</span>  
<a id="L209"></a><span class="ln"> 209</span>    <span class="hljs-comment">/// Adds the worker&#39;s secret to every request this client sends to a worker the daemon started, and leaves every</span>
<a id="L210"></a><span class="ln"> 210</span>    <span class="hljs-comment">/// other request alone. Every daemon `HttpClient` that talks to a worker is built on `newHandler`.</span>
<a id="L211"></a><span class="ln"> 211</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Handler</span>(inner<span class="hljs-symbol">:</span> <span class="hljs-title">HttpMessageHandler</span>) <span class="hljs-symbol">=</span>
<a id="L212"></a><span class="ln"> 212</span>      <span class="hljs-keyword">inherit</span> <span class="hljs-title">DelegatingHandler</span>(inner)
<a id="L213"></a><span class="ln"> 213</span>      <span class="hljs-keyword">override</span> _.<span class="hljs-title">SendAsync</span>(request<span class="hljs-symbol">:</span> <span class="hljs-title">HttpRequestMessage</span>, cancellationToken) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">HttpResponseMessage</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L214"></a><span class="ln"> 214</span>        <span class="hljs-keyword">match</span> isNull request.<span class="hljs-title">Headers</span>.<span class="hljs-title">Authorization</span>, <span class="hljs-title">Registry</span>.tryFor request.<span class="hljs-title">RequestUri</span> <span class="hljs-keyword">with</span>
<a id="L215"></a><span class="ln"> 215</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, <span class="hljs-title">Some</span> secret <span class="hljs-symbol">-&gt;</span> request.<span class="hljs-title">Headers</span>.<span class="hljs-title">Authorization</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">AuthenticationHeaderValue</span>(<span class="hljs-string">&quot;Bearer&quot;</span>, textOf secret)
<a id="L216"></a><span class="ln"> 216</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L217"></a><span class="ln"> 217</span>        <span class="hljs-keyword">base</span>.<span class="hljs-title">SendAsync</span>(request, cancellationToken)
<a id="L218"></a><span class="ln"> 218</span>  
<a id="L219"></a><span class="ln"> 219</span>    <span class="hljs-comment">/// The handler a daemon client to workers is built on: decompression as before, plus the worker&#39;s secret.</span>
<a id="L220"></a><span class="ln"> 220</span>    <span class="hljs-keyword">let</span> newHandler () <span class="hljs-symbol">:</span> <span class="hljs-title">HttpMessageHandler</span> <span class="hljs-symbol">=</span>
<a id="L221"></a><span class="ln"> 221</span>      <span class="hljs-keyword">new</span> <span class="hljs-title">Handler</span>(<span class="hljs-keyword">new</span> <span class="hljs-title">HttpClientHandler</span>(<span class="hljs-title">AutomaticDecompression</span> <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>.<span class="hljs-title">DecompressionMethods</span>.<span class="hljs-title">All</span>))
<a id="L222"></a><span class="ln"> 222</span>  
</pre></body></html>