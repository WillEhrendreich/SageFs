<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/UpdateCheckService.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/UpdateCheckService.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>.<span class="hljs-title">Http</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>
<a id="L8"></a><span class="ln">   8</span>  
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// The impure adapter for issue #136 (&quot;tell users and agents when they are</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// running a stale SageFs&quot;). Everything decidable is in `SageFs.UpdateCheck`</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// (pure, property-tested); this module supplies the three facts that</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// module can&#39;t know on its own — the clock, the on-disk cache, and one</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// bounded GET against NuGet&#39;s flat container — and nothing else. Any</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// failure here (offline, timeout, garbled JSON, an unwritable cache dir)</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// is swallowed into `UpdateOutcome.CheckFailed`; this module must never</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// throw into a caller, never block daemon startup, and never slow a</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// session.</span>
<a id="L18"></a><span class="ln">  18</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">UpdateCheckService</span> <span class="hljs-symbol">=</span>
<a id="L20"></a><span class="ln">  20</span>  
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> nugetIndexUrl <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;https://api.nuget.org/v3-flatcontainer/sagefs/index.json&quot;</span>
<a id="L22"></a><span class="ln">  22</span>  
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> httpClient <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">HttpClient</span>(<span class="hljs-title">Timeout</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.updateCheckFetch)
<a id="L24"></a><span class="ln">  24</span>  
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-comment">/// The file is indented, keys as written, like the JSON files people open by hand.</span>
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> cacheProfile <span class="hljs-symbol">=</span> <span class="hljs-title">Json</span>.indented <span class="hljs-title">Json</span>.standard
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-comment">/// On-disk shape of `&lt;SageFsDir&gt;/update-check.json`. Plain primitives only</span>
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-comment">/// (no `option`, no `DateTimeOffset`): `0L` / `&quot;&quot;` are the &quot;nothing yet&quot;</span>
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-comment">/// values, read back via `toLastChecked`/`toLatest` below. NOT `private`:</span>
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-comment">/// a `private` type&#39;s auto-generated constructor is private too, and the</span>
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-comment">/// reader would not find it, so `readCache` would fall back to &quot;no cache</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-comment">/// exists&quot; on every read, after every write (this file&#39;s own tests caught</span>
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-comment">/// that: dismissing a version appeared to work, but a follow-up read never</span>
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-comment">/// saw it).</span>
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CacheFile</span> <span class="hljs-symbol">=</span> {
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-title">LastCheckedUtcTicks</span><span class="hljs-symbol">:</span> int64
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-title">LastKnownLatest</span><span class="hljs-symbol">:</span> string
<a id="L39"></a><span class="ln">  39</span>      <span class="hljs-title">DismissedVersions</span><span class="hljs-symbol">:</span> string[]
<a id="L40"></a><span class="ln">  40</span>    }
<a id="L41"></a><span class="ln">  41</span>  
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> emptyCache <span class="hljs-symbol">:</span> <span class="hljs-title">CacheFile</span> <span class="hljs-symbol">=</span>
<a id="L43"></a><span class="ln">  43</span>      { <span class="hljs-title">LastCheckedUtcTicks</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0L</span>; <span class="hljs-title">LastKnownLatest</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>; <span class="hljs-title">DismissedVersions</span> <span class="hljs-symbol">=</span> [<span class="hljs-symbol">||</span>] }
<a id="L44"></a><span class="ln">  44</span>  
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> cachePath (sageFsDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(sageFsDir, <span class="hljs-string">&quot;update-check.json&quot;</span>)
<a id="L46"></a><span class="ln">  46</span>  
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-comment">/// Fail-safe: a missing or malformed cache file resolves to `emptyCache`,</span>
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-comment">/// never a throw — the same discipline `SettingsStore.readLayer` uses for</span>
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-comment">/// its own layer files.</span>
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> readCache (sageFsDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">CacheFile</span> <span class="hljs-symbol">=</span>
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-keyword">try</span>
<a id="L52"></a><span class="ln">  52</span>        <span class="hljs-keyword">let</span> path <span class="hljs-symbol">=</span> cachePath sageFsDir
<a id="L53"></a><span class="ln">  53</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> path <span class="hljs-keyword">with</span>
<a id="L54"></a><span class="ln">  54</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> emptyCache
<a id="L55"></a><span class="ln">  55</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L56"></a><span class="ln">  56</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Json</span>.deserialize<span class="hljs-symbol">&lt;</span><span class="hljs-title">CacheFile</span><span class="hljs-symbol">&gt;</span> cacheProfile (<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span> path) <span class="hljs-keyword">with</span>
<a id="L57"></a><span class="ln">  57</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> cache <span class="hljs-symbol">-&gt;</span> cache
<a id="L58"></a><span class="ln">  58</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> error <span class="hljs-symbol">-&gt;</span>
<a id="L59"></a><span class="ln">  59</span>            <span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[UpdateCheck] %s is not a readable cache, starting empty: %s&quot;</span> path (<span class="hljs-title">JsonError</span>.describe error)
<a id="L60"></a><span class="ln">  60</span>            emptyCache
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> emptyCache
<a id="L62"></a><span class="ln">  62</span>  
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-comment">/// Atomic (tmp + move) and best-effort: a failed write never blocks or</span>
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-comment">/// throws — worst case, the daemon simply re-checks NuGet again sooner</span>
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-comment">/// than `Timeouts.updateCheckInterval` intends.</span>
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> writeCache (sageFsDir<span class="hljs-symbol">:</span> string) (cache<span class="hljs-symbol">:</span> <span class="hljs-title">CacheFile</span>) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-keyword">try</span>
<a id="L68"></a><span class="ln">  68</span>        <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span> sageFsDir <span class="hljs-symbol">|&gt;</span> ignore
<a id="L69"></a><span class="ln">  69</span>        <span class="hljs-keyword">let</span> target <span class="hljs-symbol">=</span> cachePath sageFsDir
<a id="L70"></a><span class="ln">  70</span>        <span class="hljs-keyword">let</span> tmp <span class="hljs-symbol">=</span> target <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.tmp&quot;</span>
<a id="L71"></a><span class="ln">  71</span>        <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(tmp, <span class="hljs-title">Json</span>.serialize cacheProfile cache)
<a id="L72"></a><span class="ln">  72</span>        <span class="hljs-title">File</span>.<span class="hljs-title">Move</span>(tmp, target, <span class="hljs-literal">true</span>)
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L74"></a><span class="ln">  74</span>  
<a id="L75"></a><span class="ln">  75</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> toLastChecked (cache<span class="hljs-symbol">:</span> <span class="hljs-title">CacheFile</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span> option <span class="hljs-symbol">=</span>
<a id="L76"></a><span class="ln">  76</span>      <span class="hljs-keyword">match</span> cache.<span class="hljs-title">LastCheckedUtcTicks</span> <span class="hljs-keyword">with</span>
<a id="L77"></a><span class="ln">  77</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0L</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L78"></a><span class="ln">  78</span>      <span class="hljs-symbol">|</span> ticks <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(<span class="hljs-title">DateTimeOffset</span>(ticks, <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span>))
<a id="L79"></a><span class="ln">  79</span>  
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> toLatest (cache<span class="hljs-symbol">:</span> <span class="hljs-title">CacheFile</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Version</span> option <span class="hljs-symbol">=</span> <span class="hljs-title">UpdateCheck</span>.tryParseVersion cache.<span class="hljs-title">LastKnownLatest</span>
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-comment">/// `dotnet tool install -g` always lays its launcher here.</span>
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> dotnetToolsDir <span class="hljs-symbol">=</span>
<a id="L84"></a><span class="ln">  84</span>      <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(<span class="hljs-title">Environment</span>.<span class="hljs-title">GetFolderPath</span>(<span class="hljs-title">Environment</span>.<span class="hljs-title">SpecialFolder</span>.<span class="hljs-title">UserProfile</span>), <span class="hljs-string">&quot;.dotnet&quot;</span>, <span class="hljs-string">&quot;tools&quot;</span>)
<a id="L85"></a><span class="ln">  85</span>  
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-comment">/// Reads THIS process&#39;s own executable path. Correct for the daemon (it</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-comment">/// answers for itself); for the CLI&#39;s one-shot `evaluateForCli` below it</span>
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-comment">/// is an assumption — that the same `sagefs` launcher that ran this CLI</span>
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-comment">/// invocation is the one that would also run the daemon on this machine,</span>
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-comment">/// true for every install path this repo ships (the tool package and a</span>
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-comment">/// local build each produce exactly one `sagefs` entry point).</span>
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> installKind () <span class="hljs-symbol">:</span> <span class="hljs-title">InstallKind</span> <span class="hljs-symbol">=</span>
<a id="L93"></a><span class="ln">  93</span>      <span class="hljs-title">InstallKind</span>.classify (<span class="hljs-title">Environment</span>.<span class="hljs-title">ProcessPath</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.ofObj) dotnetToolsDir
<a id="L94"></a><span class="ln">  94</span>  
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> optOutEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_UPDATE_CHECK_DISABLED&quot;</span>
<a id="L96"></a><span class="ln">  96</span>  
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> optedOut () <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">SettingsInForce</span>.read optOutEnvVar <span class="hljs-keyword">with</span>
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-symbol">|</span> v <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> (v <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;0&quot;</span> <span class="hljs-symbol">||</span> v.<span class="hljs-title">Equals</span>(<span class="hljs-string">&quot;false&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>))
<a id="L101"></a><span class="ln"> 101</span>  
<a id="L102"></a><span class="ln"> 102</span>    <span class="hljs-comment">/// This daemon&#39;s own running version, read the same way the rest of the</span>
<a id="L103"></a><span class="ln"> 103</span>    <span class="hljs-comment">/// codebase already does (`SageFsVersion.current`, which prefers</span>
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-comment">/// `AssemblyInformationalVersion`), then parsed for comparison.</span>
<a id="L105"></a><span class="ln"> 105</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> ownVersion () <span class="hljs-symbol">:</span> <span class="hljs-title">Version</span> option <span class="hljs-symbol">=</span>
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionTelemetryTypes</span>.<span class="hljs-title">SageFsVersion</span>.current ()
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">UpdateCheck</span>.tryParseVersion
<a id="L108"></a><span class="ln"> 108</span>  
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-comment">/// One bounded GET against NuGet&#39;s flat container. Every failure mode —</span>
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-comment">/// offline, DNS, a timeout (`Timeouts.updateCheckFetch`), a non-JSON body,</span>
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-comment">/// a response with no parseable versions — becomes `Error`, never an</span>
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-comment">/// exception that escapes this function.</span>
<a id="L113"></a><span class="ln"> 113</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> fetchLatestVersion () <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Version</span>, string<span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L114"></a><span class="ln"> 114</span>      task {
<a id="L115"></a><span class="ln"> 115</span>        <span class="hljs-keyword">try</span>
<a id="L116"></a><span class="ln"> 116</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> json <span class="hljs-symbol">=</span> httpClient.<span class="hljs-title">GetStringAsync</span> nugetIndexUrl
<a id="L117"></a><span class="ln"> 117</span>          <span class="hljs-keyword">use</span> doc <span class="hljs-symbol">=</span> <span class="hljs-title">JsonDocument</span>.<span class="hljs-title">Parse</span> json
<a id="L118"></a><span class="ln"> 118</span>          <span class="hljs-keyword">match</span> doc.<span class="hljs-title">RootElement</span>.<span class="hljs-title">TryGetProperty</span> <span class="hljs-string">&quot;versions&quot;</span> <span class="hljs-keyword">with</span>
<a id="L119"></a><span class="ln"> 119</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, arr <span class="hljs-keyword">when</span> arr.<span class="hljs-title">ValueKind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">JsonValueKind</span>.<span class="hljs-title">Array</span> <span class="hljs-symbol">-&gt;</span>
<a id="L120"></a><span class="ln"> 120</span>            <span class="hljs-keyword">let</span> versions <span class="hljs-symbol">=</span>
<a id="L121"></a><span class="ln"> 121</span>              arr.<span class="hljs-title">EnumerateArray</span>()
<a id="L122"></a><span class="ln"> 122</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.choose (<span class="hljs-keyword">fun</span> el <span class="hljs-symbol">-&gt;</span>
<a id="L123"></a><span class="ln"> 123</span>                <span class="hljs-keyword">match</span> el.<span class="hljs-title">ValueKind</span> <span class="hljs-keyword">with</span>
<a id="L124"></a><span class="ln"> 124</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">JsonValueKind</span>.<span class="hljs-title">String</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UpdateCheck</span>.tryParseVersion (el.<span class="hljs-title">GetString</span>())
<a id="L125"></a><span class="ln"> 125</span>                <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L126"></a><span class="ln"> 126</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.toList
<a id="L127"></a><span class="ln"> 127</span>            <span class="hljs-keyword">match</span> versions <span class="hljs-keyword">with</span>
<a id="L128"></a><span class="ln"> 128</span>            <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;NuGet&#39;s flat container returned no parseable version&quot;</span>
<a id="L129"></a><span class="ln"> 129</span>            <span class="hljs-symbol">|</span> vs <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Ok</span>(vs <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.max)
<a id="L130"></a><span class="ln"> 130</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;NuGet&#39;s flat container response had no &#39;versions&#39; array&quot;</span>
<a id="L131"></a><span class="ln"> 131</span>        <span class="hljs-keyword">with</span>
<a id="L132"></a><span class="ln"> 132</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">TaskCanceledException</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;timed out contacting NuGet&quot;</span>
<a id="L133"></a><span class="ln"> 133</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">HttpRequestException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span>(sprintf <span class="hljs-string">&quot;could not reach NuGet: %s&quot;</span> ex.<span class="hljs-title">Message</span>)
<a id="L134"></a><span class="ln"> 134</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">JsonException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span>(sprintf <span class="hljs-string">&quot;NuGet&#39;s response was not valid JSON: %s&quot;</span> ex.<span class="hljs-title">Message</span>)
<a id="L135"></a><span class="ln"> 135</span>        <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span>(sprintf <span class="hljs-string">&quot;update check failed: %s&quot;</span> ex.<span class="hljs-title">Message</span>)
<a id="L136"></a><span class="ln"> 136</span>      }
<a id="L137"></a><span class="ln"> 137</span>  
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> lockObj <span class="hljs-symbol">=</span> obj ()
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> <span class="hljs-keyword">private</span> current <span class="hljs-symbol">:</span> <span class="hljs-title">UpdateOutcome</span> <span class="hljs-symbol">=</span> <span class="hljs-title">UpdateOutcome</span>.<span class="hljs-title">CheckSkipped</span> <span class="hljs-title">SkipReason</span>.<span class="hljs-title">TooSoonSinceLastCheck</span>
<a id="L140"></a><span class="ln"> 140</span>  
<a id="L141"></a><span class="ln"> 141</span>    <span class="hljs-comment">/// The last outcome `checkOnceAsync` computed, read with no IO — this is</span>
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-comment">/// what `get_fsi_status` and `/health` call on every single request, so it</span>
<a id="L143"></a><span class="ln"> 143</span>    <span class="hljs-comment">/// must stay a cheap in-memory read (agents call `get_fsi_status`</span>
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-comment">/// constantly; this must never itself become a reason a session is slow).</span>
<a id="L145"></a><span class="ln"> 145</span>    <span class="hljs-keyword">let</span> currentOutcome () <span class="hljs-symbol">:</span> <span class="hljs-title">UpdateOutcome</span> <span class="hljs-symbol">=</span> lock lockObj (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> current)
<a id="L146"></a><span class="ln"> 146</span>  
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> setCurrent (outcome<span class="hljs-symbol">:</span> <span class="hljs-title">UpdateOutcome</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">UpdateOutcome</span> <span class="hljs-symbol">=</span>
<a id="L148"></a><span class="ln"> 148</span>      lock lockObj (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> current <span class="hljs-symbol">&lt;-</span> outcome)
<a id="L149"></a><span class="ln"> 149</span>      outcome
<a id="L150"></a><span class="ln"> 150</span>  
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-comment">/// Runs one full check and updates `currentOutcome`. Reuses the on-disk</span>
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-comment">/// cache when it is still inside `Timeouts.updateCheckInterval`</span>
<a id="L153"></a><span class="ln"> 153</span>    <span class="hljs-comment">/// (`UpdateCheck.shouldCheck`); otherwise asks NuGet once, bounded by</span>
<a id="L154"></a><span class="ln"> 154</span>    <span class="hljs-comment">/// `Timeouts.updateCheckFetch`. A local build or an opted-out install</span>
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-comment">/// never touches the network or the cache at all — see</span>
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-comment">/// `InstallKind`/`SkipReason` on why those must never even attempt a</span>
<a id="L157"></a><span class="ln"> 157</span>    <span class="hljs-comment">/// check, let alone report one. Safe to call from daemon startup (fire</span>
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-comment">/// and forget) and from a periodic background loop; never throws.</span>
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-keyword">let</span> checkOnceAsync (sageFsDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">UpdateOutcome</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L160"></a><span class="ln"> 160</span>      task {
<a id="L161"></a><span class="ln"> 161</span>        <span class="hljs-keyword">match</span> ownVersion () <span class="hljs-keyword">with</span>
<a id="L162"></a><span class="ln"> 162</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L163"></a><span class="ln"> 163</span>          <span class="hljs-keyword">return</span> setCurrent (<span class="hljs-title">UpdateOutcome</span>.<span class="hljs-title">CheckFailed</span> <span class="hljs-string">&quot;could not parse this daemon&#39;s own running version&quot;</span>)
<a id="L164"></a><span class="ln"> 164</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> ver <span class="hljs-symbol">-&gt;</span>
<a id="L165"></a><span class="ln"> 165</span>          <span class="hljs-keyword">let</span> kind <span class="hljs-symbol">=</span> installKind ()
<a id="L166"></a><span class="ln"> 166</span>          <span class="hljs-keyword">let</span> optOut <span class="hljs-symbol">=</span> optedOut ()
<a id="L167"></a><span class="ln"> 167</span>          <span class="hljs-keyword">match</span> kind, optOut <span class="hljs-keyword">with</span>
<a id="L168"></a><span class="ln"> 168</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">InstallKind</span>.<span class="hljs-title">LocalBuild</span>, _ <span class="hljs-symbol">-&gt;</span>
<a id="L169"></a><span class="ln"> 169</span>            <span class="hljs-keyword">return</span> setCurrent (<span class="hljs-title">UpdateCheck</span>.decide kind optOut ver (<span class="hljs-title">Error</span> <span class="hljs-string">&quot;not checked: local build&quot;</span>))
<a id="L170"></a><span class="ln"> 170</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">InstallKind</span>.<span class="hljs-title">ToolInstall</span>, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L171"></a><span class="ln"> 171</span>            <span class="hljs-keyword">return</span> setCurrent (<span class="hljs-title">UpdateCheck</span>.decide kind optOut ver (<span class="hljs-title">Error</span> <span class="hljs-string">&quot;not checked: opted out&quot;</span>))
<a id="L172"></a><span class="ln"> 172</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">InstallKind</span>.<span class="hljs-title">ToolInstall</span>, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L173"></a><span class="ln"> 173</span>            <span class="hljs-keyword">let</span> cache <span class="hljs-symbol">=</span> readCache sageFsDir
<a id="L174"></a><span class="ln"> 174</span>            <span class="hljs-keyword">let</span> now <span class="hljs-symbol">=</span> <span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span>
<a id="L175"></a><span class="ln"> 175</span>            <span class="hljs-keyword">let</span> due <span class="hljs-symbol">=</span> <span class="hljs-title">UpdateCheck</span>.shouldCheck now (toLastChecked cache) <span class="hljs-title">Timeouts</span>.updateCheckInterval
<a id="L176"></a><span class="ln"> 176</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> fetchResult <span class="hljs-symbol">=</span>
<a id="L177"></a><span class="ln"> 177</span>              <span class="hljs-keyword">match</span> due <span class="hljs-keyword">with</span>
<a id="L178"></a><span class="ln"> 178</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L179"></a><span class="ln"> 179</span>                task {
<a id="L180"></a><span class="ln"> 180</span>                  <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> fetchLatestVersion ()
<a id="L181"></a><span class="ln"> 181</span>                  <span class="hljs-keyword">let</span> updated <span class="hljs-symbol">=</span>
<a id="L182"></a><span class="ln"> 182</span>                    <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L183"></a><span class="ln"> 183</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> latest <span class="hljs-symbol">-&gt;</span> { cache <span class="hljs-keyword">with</span> <span class="hljs-title">LastCheckedUtcTicks</span> <span class="hljs-symbol">=</span> now.<span class="hljs-title">UtcTicks</span>; <span class="hljs-title">LastKnownLatest</span> <span class="hljs-symbol">=</span> latest.<span class="hljs-title">ToString</span>() }
<a id="L184"></a><span class="ln"> 184</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> { cache <span class="hljs-keyword">with</span> <span class="hljs-title">LastCheckedUtcTicks</span> <span class="hljs-symbol">=</span> now.<span class="hljs-title">UtcTicks</span> }
<a id="L185"></a><span class="ln"> 185</span>                  writeCache sageFsDir updated
<a id="L186"></a><span class="ln"> 186</span>                  <span class="hljs-keyword">return</span> result
<a id="L187"></a><span class="ln"> 187</span>                }
<a id="L188"></a><span class="ln"> 188</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L189"></a><span class="ln"> 189</span>                <span class="hljs-title">Task</span>.<span class="hljs-title">FromResult</span>(
<a id="L190"></a><span class="ln"> 190</span>                  <span class="hljs-keyword">match</span> toLatest cache <span class="hljs-keyword">with</span>
<a id="L191"></a><span class="ln"> 191</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> latest <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> latest
<a id="L192"></a><span class="ln"> 192</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;no successful update check yet&quot;</span>)
<a id="L193"></a><span class="ln"> 193</span>            <span class="hljs-keyword">return</span> setCurrent (<span class="hljs-title">UpdateCheck</span>.decide kind optOut ver fetchResult)
<a id="L194"></a><span class="ln"> 194</span>      }
<a id="L195"></a><span class="ln"> 195</span>  
<a id="L196"></a><span class="ln"> 196</span>    <span class="hljs-comment">/// The CLI&#39;s one-shot equivalent: `sagefs status` runs as a separate</span>
<a id="L197"></a><span class="ln"> 197</span>    <span class="hljs-comment">/// process from the daemon it&#39;s reporting on, so it never hits the</span>
<a id="L198"></a><span class="ln"> 198</span>    <span class="hljs-comment">/// network itself — it just reads the cache the daemon&#39;s own periodic</span>
<a id="L199"></a><span class="ln"> 199</span>    <span class="hljs-comment">/// check already maintains and decides from that, given the version the</span>
<a id="L200"></a><span class="ln"> 200</span>    <span class="hljs-comment">/// daemon reported (over `/api/daemon-info`, already fetched by the</span>
<a id="L201"></a><span class="ln"> 201</span>    <span class="hljs-comment">/// caller). A cache that has never seen a successful check yet (e.g. the</span>
<a id="L202"></a><span class="ln"> 202</span>    <span class="hljs-comment">/// daemon started seconds ago) reports `CheckFailed`, never a fabricated</span>
<a id="L203"></a><span class="ln"> 203</span>    <span class="hljs-comment">/// &quot;up to date&quot;.</span>
<a id="L204"></a><span class="ln"> 204</span>    <span class="hljs-keyword">let</span> evaluateForCli (sageFsDir<span class="hljs-symbol">:</span> string) (daemonVersionText<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">UpdateOutcome</span> <span class="hljs-symbol">=</span>
<a id="L205"></a><span class="ln"> 205</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">UpdateCheck</span>.tryParseVersion daemonVersionText <span class="hljs-keyword">with</span>
<a id="L206"></a><span class="ln"> 206</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UpdateOutcome</span>.<span class="hljs-title">CheckFailed</span> <span class="hljs-string">&quot;could not parse the daemon&#39;s reported version&quot;</span>
<a id="L207"></a><span class="ln"> 207</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> ver <span class="hljs-symbol">-&gt;</span>
<a id="L208"></a><span class="ln"> 208</span>        <span class="hljs-keyword">let</span> kind <span class="hljs-symbol">=</span> installKind ()
<a id="L209"></a><span class="ln"> 209</span>        <span class="hljs-keyword">let</span> optOut <span class="hljs-symbol">=</span> optedOut ()
<a id="L210"></a><span class="ln"> 210</span>        <span class="hljs-keyword">match</span> kind, optOut <span class="hljs-keyword">with</span>
<a id="L211"></a><span class="ln"> 211</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">InstallKind</span>.<span class="hljs-title">LocalBuild</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UpdateCheck</span>.decide kind optOut ver (<span class="hljs-title">Error</span> <span class="hljs-string">&quot;not checked: local build&quot;</span>)
<a id="L212"></a><span class="ln"> 212</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">InstallKind</span>.<span class="hljs-title">ToolInstall</span>, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UpdateCheck</span>.decide kind optOut ver (<span class="hljs-title">Error</span> <span class="hljs-string">&quot;not checked: opted out&quot;</span>)
<a id="L213"></a><span class="ln"> 213</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">InstallKind</span>.<span class="hljs-title">ToolInstall</span>, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L214"></a><span class="ln"> 214</span>          <span class="hljs-keyword">match</span> toLatest (readCache sageFsDir) <span class="hljs-keyword">with</span>
<a id="L215"></a><span class="ln"> 215</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> latest <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UpdateCheck</span>.decide kind optOut ver (<span class="hljs-title">Ok</span> latest)
<a id="L216"></a><span class="ln"> 216</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UpdateCheck</span>.decide kind optOut ver (<span class="hljs-title">Error</span> <span class="hljs-string">&quot;no update check has completed yet&quot;</span>)
<a id="L217"></a><span class="ln"> 217</span>  
<a id="L218"></a><span class="ln"> 218</span>    <span class="hljs-comment">/// Per-version dismiss for the dashboard banner (issue #136: &quot;Dismissible</span>
<a id="L219"></a><span class="ln"> 219</span>    <span class="hljs-comment">/// per version, so dismissing 0.6.690 does not silence 0.6.750&quot;). Stored</span>
<a id="L220"></a><span class="ln"> 220</span>    <span class="hljs-comment">/// alongside the rest of the cache; best-effort like every other write</span>
<a id="L221"></a><span class="ln"> 221</span>    <span class="hljs-comment">/// here.</span>
<a id="L222"></a><span class="ln"> 222</span>    <span class="hljs-keyword">let</span> dismissVersion (sageFsDir<span class="hljs-symbol">:</span> string) (version<span class="hljs-symbol">:</span> <span class="hljs-title">Version</span>) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L223"></a><span class="ln"> 223</span>      <span class="hljs-keyword">let</span> text <span class="hljs-symbol">=</span> version.<span class="hljs-title">ToString</span>()
<a id="L224"></a><span class="ln"> 224</span>      <span class="hljs-keyword">let</span> cache <span class="hljs-symbol">=</span> readCache sageFsDir
<a id="L225"></a><span class="ln"> 225</span>      <span class="hljs-keyword">match</span> cache.<span class="hljs-title">DismissedVersions</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.contains text <span class="hljs-keyword">with</span>
<a id="L226"></a><span class="ln"> 226</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L227"></a><span class="ln"> 227</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> writeCache sageFsDir { cache <span class="hljs-keyword">with</span> <span class="hljs-title">DismissedVersions</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.append cache.<span class="hljs-title">DismissedVersions</span> [<span class="hljs-symbol">|</span> text <span class="hljs-symbol">|</span>] }
<a id="L228"></a><span class="ln"> 228</span>  
<a id="L229"></a><span class="ln"> 229</span>    <span class="hljs-keyword">let</span> isDismissed (sageFsDir<span class="hljs-symbol">:</span> string) (version<span class="hljs-symbol">:</span> <span class="hljs-title">Version</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L230"></a><span class="ln"> 230</span>      (readCache sageFsDir).<span class="hljs-title">DismissedVersions</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.contains (version.<span class="hljs-title">ToString</span>())
<a id="L231"></a><span class="ln"> 231</span>  
</pre></body></html>