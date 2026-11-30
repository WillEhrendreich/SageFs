<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/FsiHostBuild.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/FsiHostBuild.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// Builds the isolated FSI host (SageFs.FsiHost/) with the PROJECT&#39;S OWN SDK and caches the result.</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">///</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// The host is compiled by that SDK&#39;s fsc against that SDK&#39;s FSharp.Compiler.Service and FSharp.Core, so the</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// FSI session that runs a user&#39;s code is exactly the SDK&#39;s FSI and shares no assembly with SageFs. A host is</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// built once per (SDK version, exact host sources) and cached under `&lt;cacheRoot&gt;/&lt;key&gt;/`; building took</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// 7 to 11 seconds on one development machine. The sources are embedded in this assembly, so there is no path to find or package.</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FsiHostBuild</span>
<a id="L8"></a><span class="ln">   8</span>  
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Reflection</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Security</span>.<span class="hljs-title">Cryptography</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ProcessEnvironment</span>
<a id="L17"></a><span class="ln">  17</span>  
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// The oldest SDK whose F# compiler can build the embedded host sources.</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// SageFs ships for net10 and net11; an older SDK left installed on a machine</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// is not a target, and its compiler cannot parse syntax the host uses (for</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// example `string | null`). Installing an old SDK must not turn a healthy</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// checkout into a failing build, so callers filter installed SDKs by this.</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-keyword">let</span> minimumHostSdkMajor <span class="hljs-symbol">=</span> <span class="hljs-number">10</span>
<a id="L24"></a><span class="ln">  24</span>  
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// Installed SDK versions the tool supports. An SDK whose version cannot be</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// read is kept: the build itself will say why it cannot be used, and a guess</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">/// here would hide that reason.</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-keyword">let</span> supportedSdkVersions (versions<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L29"></a><span class="ln">  29</span>    versions
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> version <span class="hljs-symbol">-&gt;</span>
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SdkChoice</span>.<span class="hljs-title">SdkVersion</span>.parse version <span class="hljs-keyword">with</span>
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> parsed <span class="hljs-symbol">-&gt;</span> parsed.<span class="hljs-title">Major</span> <span class="hljs-symbol">&gt;=</span> minimumHostSdkMajor
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>)
<a id="L34"></a><span class="ln">  34</span>  
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">/// The files that make up the host project, in the order they are written.</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-keyword">let</span> hostSourceNames <span class="hljs-symbol">=</span>
<a id="L37"></a><span class="ln">  37</span>    [ <span class="hljs-string">&quot;FsiHost.fsproj&quot;</span>
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-string">&quot;Measures.fs&quot;</span>
<a id="L39"></a><span class="ln">  39</span>      <span class="hljs-string">&quot;Utils.fs&quot;</span>
<a id="L40"></a><span class="ln">  40</span>      <span class="hljs-string">&quot;FsiNaming.fs&quot;</span>
<a id="L41"></a><span class="ln">  41</span>      <span class="hljs-string">&quot;SettingsSnapshot.fs&quot;</span>
<a id="L42"></a><span class="ln">  42</span>      <span class="hljs-string">&quot;MachineTier.fs&quot;</span>
<a id="L43"></a><span class="ln">  43</span>      <span class="hljs-string">&quot;Timeouts.fs&quot;</span>
<a id="L44"></a><span class="ln">  44</span>      <span class="hljs-string">&quot;EvalCost.fs&quot;</span>
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-string">&quot;PrintLimits.fs&quot;</span>
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-string">&quot;FsiPrintConfig.fs&quot;</span>
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-string">&quot;DevReloadMode.fs&quot;</span>
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-string">&quot;EditorLink.fs&quot;</span>
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-string">&quot;NativeResolution.fs&quot;</span>
<a id="L50"></a><span class="ln">  50</span>      <span class="hljs-string">&quot;Instrumentation.fs&quot;</span>
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-string">&quot;FSharpSpelling.fs&quot;</span>
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-string">&quot;LiveValueTree.fs&quot;</span>
<a id="L53"></a><span class="ln">  53</span>      <span class="hljs-string">&quot;DirectoryConfigTypes.fs&quot;</span>
<a id="L54"></a><span class="ln">  54</span>      <span class="hljs-string">&quot;ConfigDsl.fs&quot;</span>
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-string">&quot;ThreadSandbox.fs&quot;</span>
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-string">&quot;GuardCoverage.fs&quot;</span>
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-string">&quot;GuardRuntime.fs&quot;</span>
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-string">&quot;GuardIl.fs&quot;</span>
<a id="L59"></a><span class="ln">  59</span>      <span class="hljs-string">&quot;DetourLedger.fs&quot;</span>
<a id="L60"></a><span class="ln">  60</span>      <span class="hljs-string">&quot;GuardReachability.fs&quot;</span>
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-string">&quot;GuardPatcher.fs&quot;</span>
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-string">&quot;ClickLifecycle.fs&quot;</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-string">&quot;MemberEvaluation.fs&quot;</span>
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-string">&quot;TestProviderTypes.fs&quot;</span>
<a id="L65"></a><span class="ln">  65</span>      <span class="hljs-string">&quot;LiveTestingTypes.fs&quot;</span>
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-string">&quot;LiveTestingRequests.fs&quot;</span>
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-string">&quot;LiveTestingCategories.fs&quot;</span>
<a id="L68"></a><span class="ln">  68</span>      <span class="hljs-string">&quot;CoverageProbes.fs&quot;</span>
<a id="L69"></a><span class="ln">  69</span>      <span class="hljs-string">&quot;LiveTestingInstrumentation.fs&quot;</span>
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-string">&quot;ReflectionDiscovery.fs&quot;</span>
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-string">&quot;LiveTestingExecutors.fs&quot;</span>
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-string">&quot;DevReload.fs&quot;</span>
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-string">&quot;EntryProbes.fs&quot;</span>
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-string">&quot;ValueReads.fs&quot;</span>
<a id="L75"></a><span class="ln">  75</span>      <span class="hljs-string">&quot;GenericReload.fs&quot;</span>
<a id="L76"></a><span class="ln">  76</span>      <span class="hljs-string">&quot;ValueReadTracking.fs&quot;</span>
<a id="L77"></a><span class="ln">  77</span>      <span class="hljs-string">&quot;QualifiedNameMatch.fs&quot;</span>
<a id="L78"></a><span class="ln">  78</span>      <span class="hljs-string">&quot;HotReloadCore.fs&quot;</span>
<a id="L79"></a><span class="ln">  79</span>      <span class="hljs-string">&quot;DevReloadMiddleware.fs&quot;</span>
<a id="L80"></a><span class="ln">  80</span>      <span class="hljs-string">&quot;DevReloadInjector.fs&quot;</span>
<a id="L81"></a><span class="ln">  81</span>      <span class="hljs-string">&quot;devreload.js&quot;</span>
<a id="L82"></a><span class="ln">  82</span>      <span class="hljs-string">&quot;HostAgent.fs&quot;</span>
<a id="L83"></a><span class="ln">  83</span>      <span class="hljs-string">&quot;FsiProtocol.fs&quot;</span>
<a id="L84"></a><span class="ln">  84</span>      <span class="hljs-string">&quot;FcsQueries.fs&quot;</span>
<a id="L85"></a><span class="ln">  85</span>      <span class="hljs-string">&quot;Program.fs&quot;</span> ]
<a id="L86"></a><span class="ln">  86</span>  
<a id="L87"></a><span class="ln">  87</span>  <span class="hljs-comment">/// Whether a host had to be built now or was already in the cache. The path is the host&#39;s entry assembly.</span>
<a id="L88"></a><span class="ln">  88</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">HostBuild</span> <span class="hljs-symbol">=</span>
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Built</span> <span class="hljs-keyword">of</span> dll<span class="hljs-symbol">:</span> string
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Reused</span> <span class="hljs-keyword">of</span> dll<span class="hljs-symbol">:</span> string
<a id="L91"></a><span class="ln">  91</span>  
<a id="L92"></a><span class="ln">  92</span>  <span class="hljs-comment">/// Why running an external process failed.</span>
<a id="L93"></a><span class="ln">  93</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ProcessFailure</span> <span class="hljs-symbol">=</span>
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CouldNotStart</span> <span class="hljs-keyword">of</span> file<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> detail<span class="hljs-symbol">:</span> string
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TimedOut</span> <span class="hljs-keyword">of</span> command<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> timeoutMs<span class="hljs-symbol">:</span> int
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ExitedWith</span> <span class="hljs-keyword">of</span> command<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> exitCode<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> output<span class="hljs-symbol">:</span> string
<a id="L97"></a><span class="ln">  97</span>  
<a id="L98"></a><span class="ln">  98</span>  <span class="hljs-keyword">let</span> describeProcessFailure (failure<span class="hljs-symbol">:</span> <span class="hljs-title">ProcessFailure</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L99"></a><span class="ln">  99</span>    <span class="hljs-keyword">match</span> failure <span class="hljs-keyword">with</span>
<a id="L100"></a><span class="ln"> 100</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CouldNotStart</span>(file, detail) <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;could not run `%s`: %s&quot;</span> file detail
<a id="L101"></a><span class="ln"> 101</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TimedOut</span>(command, timeoutMs) <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;`%s` did not finish within %d ms&quot;</span> command timeoutMs
<a id="L102"></a><span class="ln"> 102</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ExitedWith</span>(command, exitCode, output) <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;`%s` exited with %d:\n%s&quot;</span> command exitCode output
<a id="L103"></a><span class="ln"> 103</span>  
<a id="L104"></a><span class="ln"> 104</span>  <span class="hljs-comment">/// Why a host could not be built or found.</span>
<a id="L105"></a><span class="ln"> 105</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">HostBuildError</span> <span class="hljs-symbol">=</span>
<a id="L106"></a><span class="ln"> 106</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">EmbeddedSourceMissing</span> <span class="hljs-keyword">of</span> name<span class="hljs-symbol">:</span> string
<a id="L107"></a><span class="ln"> 107</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SdkUnavailable</span> <span class="hljs-keyword">of</span> workingDir<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> failure<span class="hljs-symbol">:</span> <span class="hljs-title">ProcessFailure</span>
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">BuildLockUnavailable</span> <span class="hljs-keyword">of</span> path<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> detail<span class="hljs-symbol">:</span> string
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">BuildFailed</span> <span class="hljs-keyword">of</span> sdkVersion<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> failure<span class="hljs-symbol">:</span> <span class="hljs-title">ProcessFailure</span>
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">BuildOutputMissing</span> <span class="hljs-keyword">of</span> dll<span class="hljs-symbol">:</span> string
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HarmonyUnavailable</span> <span class="hljs-keyword">of</span> path<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> detail<span class="hljs-symbol">:</span> string
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FSharpCoreVariantUnavailable</span> <span class="hljs-keyword">of</span> fsharpCore<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> detail<span class="hljs-symbol">:</span> string
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>  <span class="hljs-comment">/// The one place a build error becomes text; every case says what to do about it where the user can act.</span>
<a id="L115"></a><span class="ln"> 115</span>  <span class="hljs-keyword">let</span> describeBuildError (error<span class="hljs-symbol">:</span> <span class="hljs-title">HostBuildError</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-keyword">match</span> error <span class="hljs-keyword">with</span>
<a id="L117"></a><span class="ln"> 117</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">EmbeddedSourceMissing</span> name <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;the FSI host source &#39;%s&#39; is not embedded in SageFs.Core (a broken SageFs build)&quot;</span> name
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SdkUnavailable</span>(workingDir, failure) <span class="hljs-symbol">-&gt;</span>
<a id="L119"></a><span class="ln"> 119</span>      sprintf
<a id="L120"></a><span class="ln"> 120</span>        <span class="hljs-string">&quot;Could not determine the .NET SDK for %s: %s\nInstall the .NET SDK from https://dotnet.microsoft.com/download or fix the SDK version in global.json.&quot;</span>
<a id="L121"></a><span class="ln"> 121</span>        workingDir
<a id="L122"></a><span class="ln"> 122</span>        (describeProcessFailure failure)
<a id="L123"></a><span class="ln"> 123</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">BuildLockUnavailable</span>(path, detail) <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;could not take the FSI host build lock %s: %s&quot;</span> path detail
<a id="L124"></a><span class="ln"> 124</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">BuildFailed</span>(sdkVersion, failure) <span class="hljs-symbol">-&gt;</span>
<a id="L125"></a><span class="ln"> 125</span>      sprintf <span class="hljs-string">&quot;Building the FSI host with .NET SDK %s failed. Make sure that SDK is installed.\n%s&quot;</span> sdkVersion (describeProcessFailure failure)
<a id="L126"></a><span class="ln"> 126</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">BuildOutputMissing</span> dll <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;the FSI host build succeeded but %s is missing&quot;</span> dll
<a id="L127"></a><span class="ln"> 127</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HarmonyUnavailable</span>(path, detail) <span class="hljs-symbol">-&gt;</span>
<a id="L128"></a><span class="ln"> 128</span>      sprintf <span class="hljs-string">&quot;the FSI host&#39;s agent needs SageFs&#39;s Harmony (%s), which could not be prepared: %s (a broken SageFs install: reinstall the tool)&quot;</span> path detail
<a id="L129"></a><span class="ln"> 129</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FSharpCoreVariantUnavailable</span>(fsharpCore, detail) <span class="hljs-symbol">-&gt;</span>
<a id="L130"></a><span class="ln"> 130</span>      sprintf
<a id="L131"></a><span class="ln"> 131</span>        <span class="hljs-string">&quot;this project pins a newer FSharp.Core (%s) than the host&#39;s, and the host could not be prepared to run on it: %s. Check that the SageFs host cache folder is writable and has room.&quot;</span>
<a id="L132"></a><span class="ln"> 132</span>        fsharpCore
<a id="L133"></a><span class="ln"> 133</span>        detail
<a id="L134"></a><span class="ln"> 134</span>  
<a id="L135"></a><span class="ln"> 135</span>  <span class="hljs-comment">/// Pure: the cache directory name for an SDK version and the exact host sources. Any change to either changes it.</span>
<a id="L136"></a><span class="ln"> 136</span>  <span class="hljs-keyword">let</span> cacheKey (sdkVersion<span class="hljs-symbol">:</span> string) (sources<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-keyword">let</span> material <span class="hljs-symbol">=</span>
<a id="L138"></a><span class="ln"> 138</span>      sources
<a id="L139"></a><span class="ln"> 139</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortBy fst
<a id="L140"></a><span class="ln"> 140</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (name, content) <span class="hljs-symbol">-&gt;</span> name <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;\n&quot;</span> <span class="hljs-symbol">+</span> content)
<a id="L141"></a><span class="ln"> 141</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;\u0000&quot;</span>
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-keyword">let</span> hash <span class="hljs-symbol">=</span> <span class="hljs-title">SHA256</span>.<span class="hljs-title">HashData</span>(<span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>.<span class="hljs-title">GetBytes</span>(sdkVersion <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;\u0001&quot;</span> <span class="hljs-symbol">+</span> material))
<a id="L143"></a><span class="ln"> 143</span>    sprintf <span class="hljs-string">&quot;sdk-%s-%s&quot;</span> sdkVersion (<span class="hljs-title">Convert</span>.<span class="hljs-title">ToHexString</span>(hash).<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, <span class="hljs-number">12</span>).<span class="hljs-title">ToLowerInvariant</span>())
<a id="L144"></a><span class="ln"> 144</span>  
<a id="L145"></a><span class="ln"> 145</span>  <span class="hljs-comment">/// Pure: the global.json that pins the build to exactly one SDK (no roll-forward, previews allowed).</span>
<a id="L146"></a><span class="ln"> 146</span>  <span class="hljs-keyword">let</span> globalJson (sdkVersion<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L147"></a><span class="ln"> 147</span>    sprintf <span class="hljs-string">&quot;&quot;&quot;{&quot;sdk&quot;:{&quot;version&quot;:&quot;%s&quot;,&quot;rollForward&quot;:&quot;disable&quot;,&quot;allowPrerelease&quot;:true}}&quot;&quot;&quot;</span> sdkVersion
<a id="L148"></a><span class="ln"> 148</span>  
<a id="L149"></a><span class="ln"> 149</span>  <span class="hljs-comment">/// Runtime tiering knobs for the build&#39;s own processes (MSBuild and fsc), on top of what they inherit. Tiered PGO instruments first-tier</span>
<a id="L150"></a><span class="ln"> 150</span>  <span class="hljs-comment">/// code and recompiles from the profile; a build that lives ten seconds never earns that back. Measured on a cold host build: 15% less CPU and</span>
<a id="L151"></a><span class="ln"> 151</span>  <span class="hljs-comment">/// 19% less wall time. These change how fast the compiler runs and never what it emits, so they are not part of the cache key.</span>
<a id="L152"></a><span class="ln"> 152</span>  <span class="hljs-keyword">let</span> hostBuildRuntimeEnvironment <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list <span class="hljs-symbol">=</span> [ <span class="hljs-string">&quot;DOTNET_TieredPGO&quot;</span>, <span class="hljs-string">&quot;0&quot;</span> ]
<a id="L153"></a><span class="ln"> 153</span>  
<a id="L154"></a><span class="ln"> 154</span>  <span class="hljs-comment">/// The assembly identity the host&#39;s Harmony carries. It is NOT `0Harmony`: a project that references Lib.Harmony must never</span>
<a id="L155"></a><span class="ln"> 155</span>  <span class="hljs-comment">/// collide with the agent&#39;s own copy, so the agent&#39;s is a differently-named assembly of the same build.</span>
<a id="L156"></a><span class="ln"> 156</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L157"></a><span class="ln"> 157</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">HostHarmonyName</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SageFs.HostHarmony&quot;</span>
<a id="L158"></a><span class="ln"> 158</span>  
<a id="L159"></a><span class="ln"> 159</span>  <span class="hljs-comment">/// Pure over bytes: the same assembly under another simple name. Types and namespaces are untouched (`HarmonyLib.*`), so</span>
<a id="L160"></a><span class="ln"> 160</span>  <span class="hljs-comment">/// source compiled against it is identical; only the identity the loader binds by changes.</span>
<a id="L161"></a><span class="ln"> 161</span>  <span class="hljs-keyword">let</span> renameAssembly (newName<span class="hljs-symbol">:</span> string) (source<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">:</span> byte[] <span class="hljs-symbol">=</span>
<a id="L162"></a><span class="ln"> 162</span>    <span class="hljs-keyword">use</span> input <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>(source)
<a id="L163"></a><span class="ln"> 163</span>    <span class="hljs-keyword">use</span> assembly <span class="hljs-symbol">=</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">AssemblyDefinition</span>.<span class="hljs-title">ReadAssembly</span> input
<a id="L164"></a><span class="ln"> 164</span>    assembly.<span class="hljs-title">Name</span>.<span class="hljs-title">Name</span> <span class="hljs-symbol">&lt;-</span> newName
<a id="L165"></a><span class="ln"> 165</span>    assembly.<span class="hljs-title">MainModule</span>.<span class="hljs-title">Name</span> <span class="hljs-symbol">&lt;-</span> newName <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.dll&quot;</span>
<a id="L166"></a><span class="ln"> 166</span>    <span class="hljs-keyword">use</span> output <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>()
<a id="L167"></a><span class="ln"> 167</span>    assembly.<span class="hljs-title">Write</span> output
<a id="L168"></a><span class="ln"> 168</span>    output.<span class="hljs-title">ToArray</span>()
<a id="L169"></a><span class="ln"> 169</span>  
<a id="L170"></a><span class="ln"> 170</span>  <span class="hljs-comment">/// SageFs&#39;s Harmony, renamed for the host: (its bytes, a hash that identifies them for the cache key).</span>
<a id="L171"></a><span class="ln"> 171</span>  <span class="hljs-keyword">let</span> hostHarmony () <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>byte[] <span class="hljs-symbol">*</span> string, <span class="hljs-title">HostBuildError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L172"></a><span class="ln"> 172</span>    <span class="hljs-keyword">let</span> path <span class="hljs-symbol">=</span> typeof<span class="hljs-symbol">&lt;</span><span class="hljs-title">HarmonyLib</span>.<span class="hljs-title">Harmony</span><span class="hljs-symbol">&gt;</span>.<span class="hljs-title">Assembly</span>.<span class="hljs-title">Location</span>
<a id="L173"></a><span class="ln"> 173</span>    <span class="hljs-keyword">try</span>
<a id="L174"></a><span class="ln"> 174</span>      <span class="hljs-keyword">let</span> renamed <span class="hljs-symbol">=</span> renameAssembly <span class="hljs-title">HostHarmonyName</span> (<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllBytes</span> path)
<a id="L175"></a><span class="ln"> 175</span>      <span class="hljs-title">Ok</span>(renamed, <span class="hljs-title">Convert</span>.<span class="hljs-title">ToHexString</span>(<span class="hljs-title">SHA256</span>.<span class="hljs-title">HashData</span> renamed).<span class="hljs-title">ToLowerInvariant</span>())
<a id="L176"></a><span class="ln"> 176</span>    <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L177"></a><span class="ln"> 177</span>      <span class="hljs-title">Error</span>(<span class="hljs-title">HarmonyUnavailable</span>(path, ex.<span class="hljs-title">Message</span>))
<a id="L178"></a><span class="ln"> 178</span>  
<a id="L179"></a><span class="ln"> 179</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> readEmbedded (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">HostBuildError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L180"></a><span class="ln"> 180</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">Assembly</span>.<span class="hljs-title">GetExecutingAssembly</span>().<span class="hljs-title">GetManifestResourceStream</span>(<span class="hljs-string">&quot;FsiHost/&quot;</span> <span class="hljs-symbol">+</span> name) <span class="hljs-keyword">with</span>
<a id="L181"></a><span class="ln"> 181</span>    <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">EmbeddedSourceMissing</span> name)
<a id="L182"></a><span class="ln"> 182</span>    <span class="hljs-symbol">|</span> stream <span class="hljs-symbol">-&gt;</span>
<a id="L183"></a><span class="ln"> 183</span>      <span class="hljs-keyword">use</span> stream <span class="hljs-symbol">=</span> stream
<a id="L184"></a><span class="ln"> 184</span>      <span class="hljs-keyword">use</span> reader <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">StreamReader</span>(stream, <span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>)
<a id="L185"></a><span class="ln"> 185</span>      <span class="hljs-title">Ok</span>(reader.<span class="hljs-title">ReadToEnd</span>())
<a id="L186"></a><span class="ln"> 186</span>  
<a id="L187"></a><span class="ln"> 187</span>  <span class="hljs-comment">/// The embedded host sources as (file name, content).</span>
<a id="L188"></a><span class="ln"> 188</span>  <span class="hljs-keyword">let</span> embeddedSources () <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>(string <span class="hljs-symbol">*</span> string) list, <span class="hljs-title">HostBuildError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L189"></a><span class="ln"> 189</span>    hostSourceNames
<a id="L190"></a><span class="ln"> 190</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold
<a id="L191"></a><span class="ln"> 191</span>         (<span class="hljs-keyword">fun</span> acc name <span class="hljs-symbol">-&gt;</span>
<a id="L192"></a><span class="ln"> 192</span>           acc <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.bind (<span class="hljs-keyword">fun</span> sources <span class="hljs-symbol">-&gt;</span> readEmbedded name <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.map (<span class="hljs-keyword">fun</span> content <span class="hljs-symbol">-&gt;</span> (name, content) <span class="hljs-symbol">::</span> sources)))
<a id="L193"></a><span class="ln"> 193</span>         (<span class="hljs-title">Ok</span> [])
<a id="L194"></a><span class="ln"> 194</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.map <span class="hljs-title">List</span>.rev
<a id="L195"></a><span class="ln"> 195</span>  
<a id="L196"></a><span class="ln"> 196</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> runCaptureWith
<a id="L197"></a><span class="ln"> 197</span>    (environment<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list)
<a id="L198"></a><span class="ln"> 198</span>    (file<span class="hljs-symbol">:</span> string)
<a id="L199"></a><span class="ln"> 199</span>    (arguments<span class="hljs-symbol">:</span> string list)
<a id="L200"></a><span class="ln"> 200</span>    (workingDir<span class="hljs-symbol">:</span> string)
<a id="L201"></a><span class="ln"> 201</span>    (timeoutMs<span class="hljs-symbol">:</span> int)
<a id="L202"></a><span class="ln"> 202</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">ProcessFailure</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L203"></a><span class="ln"> 203</span>    <span class="hljs-keyword">let</span> command <span class="hljs-symbol">=</span> file <span class="hljs-symbol">+</span> <span class="hljs-string">&quot; &quot;</span> <span class="hljs-symbol">+</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot; &quot;</span> arguments
<a id="L204"></a><span class="ln"> 204</span>    <span class="hljs-keyword">let</span> psi <span class="hljs-symbol">=</span> <span class="hljs-title">ProcessStartInfo</span>(file)
<a id="L205"></a><span class="ln"> 205</span>    <span class="hljs-keyword">for</span> argument <span class="hljs-keyword">in</span> arguments <span class="hljs-keyword">do</span>
<a id="L206"></a><span class="ln"> 206</span>      psi.<span class="hljs-title">ArgumentList</span>.<span class="hljs-title">Add</span> argument
<a id="L207"></a><span class="ln"> 207</span>    psi.<span class="hljs-title">WorkingDirectory</span> <span class="hljs-symbol">&lt;-</span> workingDir
<a id="L208"></a><span class="ln"> 208</span>    psi.<span class="hljs-title">RedirectStandardOutput</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L209"></a><span class="ln"> 209</span>    psi.<span class="hljs-title">RedirectStandardError</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L210"></a><span class="ln"> 210</span>    psi.<span class="hljs-title">UseShellExecute</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">false</span>
<a id="L211"></a><span class="ln"> 211</span>    psi.<span class="hljs-title">CreateNoWindow</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L212"></a><span class="ln"> 212</span>    <span class="hljs-comment">// See SageFs.ProcessEnvironment for why this scrub exists and what it strips</span>
<a id="L213"></a><span class="ln"> 213</span>    <span class="hljs-comment">// (Ionide.ProjInfo pins MSBuild&#39;s own resolution variables on this process;</span>
<a id="L214"></a><span class="ln"> 214</span>    <span class="hljs-comment">// every child would otherwise inherit them and load the wrong SDK&#39;s MSBuild).</span>
<a id="L215"></a><span class="ln"> 215</span>    applyTo psi ((<span class="hljs-string">&quot;DOTNET_NOLOGO&quot;</span>, <span class="hljs-string">&quot;1&quot;</span>) <span class="hljs-symbol">::</span> (<span class="hljs-string">&quot;DOTNET_CLI_TELEMETRY_OPTOUT&quot;</span>, <span class="hljs-string">&quot;1&quot;</span>) <span class="hljs-symbol">::</span> environment)
<a id="L216"></a><span class="ln"> 216</span>    <span class="hljs-keyword">try</span>
<a id="L217"></a><span class="ln"> 217</span>      <span class="hljs-keyword">use</span> proc <span class="hljs-symbol">=</span> <span class="hljs-title">Process</span>.<span class="hljs-title">Start</span> psi
<a id="L218"></a><span class="ln"> 218</span>      <span class="hljs-comment">// Drain both pipes concurrently or a chatty child deadlocks before it exits.</span>
<a id="L219"></a><span class="ln"> 219</span>      <span class="hljs-keyword">let</span> stdout&#39; <span class="hljs-symbol">=</span> proc.<span class="hljs-title">StandardOutput</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L220"></a><span class="ln"> 220</span>      <span class="hljs-keyword">let</span> stderr&#39; <span class="hljs-symbol">=</span> proc.<span class="hljs-title">StandardError</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L221"></a><span class="ln"> 221</span>      <span class="hljs-keyword">match</span> proc.<span class="hljs-title">WaitForExit</span> timeoutMs <span class="hljs-keyword">with</span>
<a id="L222"></a><span class="ln"> 222</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L223"></a><span class="ln"> 223</span>        (<span class="hljs-keyword">try</span> proc.<span class="hljs-title">Kill</span> <span class="hljs-literal">true</span> <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ())
<a id="L224"></a><span class="ln"> 224</span>        <span class="hljs-title">Error</span>(<span class="hljs-title">TimedOut</span>(command, timeoutMs))
<a id="L225"></a><span class="ln"> 225</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L226"></a><span class="ln"> 226</span>        <span class="hljs-keyword">let</span> output <span class="hljs-symbol">=</span> stdout&#39;.<span class="hljs-title">Result</span> <span class="hljs-symbol">+</span> stderr&#39;.<span class="hljs-title">Result</span>
<a id="L227"></a><span class="ln"> 227</span>        <span class="hljs-keyword">match</span> proc.<span class="hljs-title">ExitCode</span> <span class="hljs-keyword">with</span>
<a id="L228"></a><span class="ln"> 228</span>        <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> output
<a id="L229"></a><span class="ln"> 229</span>        <span class="hljs-symbol">|</span> code <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ExitedWith</span>(command, code, output))
<a id="L230"></a><span class="ln"> 230</span>    <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L231"></a><span class="ln"> 231</span>      <span class="hljs-title">Error</span>(<span class="hljs-title">CouldNotStart</span>(file, ex.<span class="hljs-title">Message</span>))
<a id="L232"></a><span class="ln"> 232</span>  
<a id="L233"></a><span class="ln"> 233</span>  <span class="hljs-comment">/// The same, with nothing added to the environment.</span>
<a id="L234"></a><span class="ln"> 234</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> runCapture (file<span class="hljs-symbol">:</span> string) (arguments<span class="hljs-symbol">:</span> string list) (workingDir<span class="hljs-symbol">:</span> string) (timeoutMs<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">ProcessFailure</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L235"></a><span class="ln"> 235</span>    runCaptureWith [] file arguments workingDir timeoutMs
<a id="L236"></a><span class="ln"> 236</span>  
<a id="L237"></a><span class="ln"> 237</span>  <span class="hljs-comment">/// Which SDK builds the host, and which dotnet owns it. They are not always the</span>
<a id="L238"></a><span class="ln"> 238</span>  <span class="hljs-comment">/// same install: an Arcade repo (dotnet/fsharp, dotnet/runtime, most of</span>
<a id="L239"></a><span class="ln"> 239</span>  <span class="hljs-comment">/// dotnet/*) ships its SDK inside the checkout and points global.json at it</span>
<a id="L240"></a><span class="ln"> 240</span>  <span class="hljs-comment">/// with `&quot;paths&quot;: [&quot;.dotnet&quot;, &quot;$host$&quot;]`. Resolving the version from the</span>
<a id="L241"></a><span class="ln"> 241</span>  <span class="hljs-comment">/// project&#39;s directory finds that SDK, but the host is built somewhere else,</span>
<a id="L242"></a><span class="ln"> 242</span>  <span class="hljs-comment">/// where the repo&#39;s .dotnet isn&#39;t on the search path. Carrying the root along</span>
<a id="L243"></a><span class="ln"> 243</span>  <span class="hljs-comment">/// is what makes the build use the SDK the project actually asked for.</span>
<a id="L244"></a><span class="ln"> 244</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SdkSelection</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Version</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">DotnetRoot</span><span class="hljs-symbol">:</span> string option }
<a id="L245"></a><span class="ln"> 245</span>  
<a id="L246"></a><span class="ln"> 246</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SdkSelection</span> <span class="hljs-symbol">=</span>
<a id="L247"></a><span class="ln"> 247</span>    <span class="hljs-comment">/// The muxer to build with: the SDK&#39;s own, when it lives outside the default</span>
<a id="L248"></a><span class="ln"> 248</span>    <span class="hljs-comment">/// install, and the one we already have otherwise.</span>
<a id="L249"></a><span class="ln"> 249</span>    <span class="hljs-keyword">let</span> muxer (fallback<span class="hljs-symbol">:</span> string) (selection<span class="hljs-symbol">:</span> <span class="hljs-title">SdkSelection</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L250"></a><span class="ln"> 250</span>      <span class="hljs-keyword">match</span> selection.<span class="hljs-title">DotnetRoot</span> <span class="hljs-keyword">with</span>
<a id="L251"></a><span class="ln"> 251</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> fallback
<a id="L252"></a><span class="ln"> 252</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> root <span class="hljs-symbol">-&gt;</span>
<a id="L253"></a><span class="ln"> 253</span>        <span class="hljs-keyword">let</span> candidates <span class="hljs-symbol">=</span> [ <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(root, <span class="hljs-string">&quot;dotnet.exe&quot;</span>); <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(root, <span class="hljs-string">&quot;dotnet&quot;</span>) ]
<a id="L254"></a><span class="ln"> 254</span>        <span class="hljs-keyword">match</span> candidates <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> <span class="hljs-keyword">with</span>
<a id="L255"></a><span class="ln"> 255</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> muxer <span class="hljs-symbol">-&gt;</span> muxer
<a id="L256"></a><span class="ln"> 256</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> fallback
<a id="L257"></a><span class="ln"> 257</span>  
<a id="L258"></a><span class="ln"> 258</span>  <span class="hljs-comment">/// Pure: the dotnet root that owns `version`, from `dotnet --list-sdks` output</span>
<a id="L259"></a><span class="ln"> 259</span>  <span class="hljs-comment">/// (&quot;11.0.100 [/path/to/.dotnet/sdk]&quot;). The root is the sdk directory&#39;s parent.</span>
<a id="L260"></a><span class="ln"> 260</span>  <span class="hljs-keyword">let</span> sdkRootOf (version<span class="hljs-symbol">:</span> string) (listSdksOutput<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L261"></a><span class="ln"> 261</span>    listSdksOutput.<span class="hljs-title">Split</span>([<span class="hljs-symbol">|</span> &#39;\n&#39;; &#39;\r&#39; <span class="hljs-symbol">|</span>], <span class="hljs-title">StringSplitOptions</span>.<span class="hljs-title">RemoveEmptyEntries</span>)
<a id="L262"></a><span class="ln"> 262</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.tryPick (<span class="hljs-keyword">fun</span> line <span class="hljs-symbol">-&gt;</span>
<a id="L263"></a><span class="ln"> 263</span>      <span class="hljs-keyword">let</span> line <span class="hljs-symbol">=</span> line.<span class="hljs-title">Trim</span>()
<a id="L264"></a><span class="ln"> 264</span>      <span class="hljs-keyword">let</span> openAt <span class="hljs-symbol">=</span> line.<span class="hljs-title">IndexOf</span> &#39;[&#39;
<a id="L265"></a><span class="ln"> 265</span>      <span class="hljs-keyword">let</span> closeAt <span class="hljs-symbol">=</span> line.<span class="hljs-title">LastIndexOf</span> &#39;]&#39;
<a id="L266"></a><span class="ln"> 266</span>      <span class="hljs-keyword">match</span> openAt <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> closeAt <span class="hljs-symbol">&gt;</span> openAt <span class="hljs-keyword">with</span>
<a id="L267"></a><span class="ln"> 267</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L268"></a><span class="ln"> 268</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L269"></a><span class="ln"> 269</span>        <span class="hljs-keyword">match</span> line.<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, openAt).<span class="hljs-title">Trim</span>() <span class="hljs-symbol">=</span> version <span class="hljs-keyword">with</span>
<a id="L270"></a><span class="ln"> 270</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L271"></a><span class="ln"> 271</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> line.<span class="hljs-title">Substring</span>(openAt <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>, closeAt <span class="hljs-symbol">-</span> openAt <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>).<span class="hljs-title">Trim</span>() <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.ofObj)
<a id="L272"></a><span class="ln"> 272</span>  
<a id="L273"></a><span class="ln"> 273</span>  <span class="hljs-comment">/// The SDK version `dotnet` would use in `workingDir` (honouring global.json).</span>
<a id="L274"></a><span class="ln"> 274</span>  <span class="hljs-keyword">let</span> resolveSdkVersion (dotnet<span class="hljs-symbol">:</span> string) (workingDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">HostBuildError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L275"></a><span class="ln"> 275</span>    runCapture dotnet [ <span class="hljs-string">&quot;--version&quot;</span> ] workingDir (int <span class="hljs-title">Timeouts</span>.dotnetSdkQuery.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L276"></a><span class="ln"> 276</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.map (<span class="hljs-keyword">fun</span> output <span class="hljs-symbol">-&gt;</span> output.<span class="hljs-title">Trim</span>())
<a id="L277"></a><span class="ln"> 277</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.mapError (<span class="hljs-keyword">fun</span> failure <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SdkUnavailable</span>(workingDir, failure))
<a id="L278"></a><span class="ln"> 278</span>  
<a id="L279"></a><span class="ln"> 279</span>  <span class="hljs-comment">/// The SDK for `workingDir`, and where it lives. Listing from the project&#39;s own</span>
<a id="L280"></a><span class="ln"> 280</span>  <span class="hljs-comment">/// directory is what makes a repo-local SDK visible at all.</span>
<a id="L281"></a><span class="ln"> 281</span>  <span class="hljs-keyword">let</span> resolveSdk (dotnet<span class="hljs-symbol">:</span> string) (workingDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">SdkSelection</span>, <span class="hljs-title">HostBuildError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L282"></a><span class="ln"> 282</span>    resolveSdkVersion dotnet workingDir
<a id="L283"></a><span class="ln"> 283</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.map (<span class="hljs-keyword">fun</span> version <span class="hljs-symbol">-&gt;</span>
<a id="L284"></a><span class="ln"> 284</span>      <span class="hljs-keyword">let</span> root <span class="hljs-symbol">=</span>
<a id="L285"></a><span class="ln"> 285</span>        runCapture dotnet [ <span class="hljs-string">&quot;--list-sdks&quot;</span> ] workingDir (int <span class="hljs-title">Timeouts</span>.dotnetSdkQuery.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L286"></a><span class="ln"> 286</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.toOption
<a id="L287"></a><span class="ln"> 287</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.bind (sdkRootOf version)
<a id="L288"></a><span class="ln"> 288</span>      { <span class="hljs-title">Version</span> <span class="hljs-symbol">=</span> version; <span class="hljs-title">DotnetRoot</span> <span class="hljs-symbol">=</span> root })
<a id="L289"></a><span class="ln"> 289</span>  
<a id="L290"></a><span class="ln"> 290</span>  <span class="hljs-comment">/// Pure: the SDK versions in `dotnet --list-sdks` output (&quot;10.0.401 [~/.dotnet/sdk]&quot; per line).</span>
<a id="L291"></a><span class="ln"> 291</span>  <span class="hljs-keyword">let</span> parseSdkList (output<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L292"></a><span class="ln"> 292</span>    output.<span class="hljs-title">Split</span>([<span class="hljs-symbol">|</span> &#39;\n&#39;; &#39;\r&#39; <span class="hljs-symbol">|</span>], <span class="hljs-title">StringSplitOptions</span>.<span class="hljs-title">RemoveEmptyEntries</span>)
<a id="L293"></a><span class="ln"> 293</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.choose (<span class="hljs-keyword">fun</span> line <span class="hljs-symbol">-&gt;</span>
<a id="L294"></a><span class="ln"> 294</span>      <span class="hljs-keyword">let</span> version <span class="hljs-symbol">=</span> line.<span class="hljs-title">Trim</span>().<span class="hljs-title">Split</span>(&#39; &#39;).[<span class="hljs-number">0</span>]
<a id="L295"></a><span class="ln"> 295</span>      <span class="hljs-keyword">match</span> version.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">Char</span>.<span class="hljs-title">IsDigit</span> version.[<span class="hljs-number">0</span>] <span class="hljs-keyword">with</span>
<a id="L296"></a><span class="ln"> 296</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> version
<a id="L297"></a><span class="ln"> 297</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L298"></a><span class="ln"> 298</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L299"></a><span class="ln"> 299</span>  
<a id="L300"></a><span class="ln"> 300</span>  <span class="hljs-comment">/// Every SDK installed on this machine. The host must build with each of them: FCS&#39;s API differs between SDKs.</span>
<a id="L301"></a><span class="ln"> 301</span>  <span class="hljs-keyword">let</span> installedSdkVersions (dotnet<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string list, <span class="hljs-title">HostBuildError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L302"></a><span class="ln"> 302</span>    runCapture dotnet [ <span class="hljs-string">&quot;--list-sdks&quot;</span> ] (<span class="hljs-title">Path</span>.<span class="hljs-title">GetTempPath</span>()) (int <span class="hljs-title">Timeouts</span>.dotnetSdkQuery.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L303"></a><span class="ln"> 303</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.map parseSdkList
<a id="L304"></a><span class="ln"> 304</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.mapError (<span class="hljs-keyword">fun</span> failure <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SdkUnavailable</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">GetTempPath</span>(), failure))
<a id="L305"></a><span class="ln"> 305</span>  
<a id="L306"></a><span class="ln"> 306</span>  <span class="hljs-comment">/// Cross-process lock so two sessions starting together build a given host once. Held for the whole build.</span>
<a id="L307"></a><span class="ln"> 307</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> withBuildLock (lockPath<span class="hljs-symbol">:</span> string) (timeoutMs<span class="hljs-symbol">:</span> int) (work<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>&#39;a, <span class="hljs-title">HostBuildError</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>&#39;a, <span class="hljs-title">HostBuildError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L308"></a><span class="ln"> 308</span>    <span class="hljs-keyword">let</span> deadline <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>.<span class="hljs-title">AddMilliseconds</span>(float timeoutMs)
<a id="L309"></a><span class="ln"> 309</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> acquire () <span class="hljs-symbol">=</span>
<a id="L310"></a><span class="ln"> 310</span>      <span class="hljs-keyword">try</span>
<a id="L311"></a><span class="ln"> 311</span>        <span class="hljs-title">Ok</span>(<span class="hljs-keyword">new</span> <span class="hljs-title">FileStream</span>(lockPath, <span class="hljs-title">FileMode</span>.<span class="hljs-title">OpenOrCreate</span>, <span class="hljs-title">FileAccess</span>.<span class="hljs-title">ReadWrite</span>, <span class="hljs-title">FileShare</span>.<span class="hljs-title">None</span>))
<a id="L312"></a><span class="ln"> 312</span>      <span class="hljs-keyword">with</span>
<a id="L313"></a><span class="ln"> 313</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">IOException</span> <span class="hljs-keyword">when</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span> <span class="hljs-symbol">&lt;</span> deadline <span class="hljs-symbol">-&gt;</span>
<a id="L314"></a><span class="ln"> 314</span>        <span class="hljs-comment">// `ensureBuiltWith` is a whole synchronous build that its async callers hand to `Task.Run`, so this poll parks the</span>
<a id="L315"></a><span class="ln"> 315</span>        <span class="hljs-comment">// thread that is already doing the build, and it gives up at `hostBuildLockWait`.</span>
<a id="L316"></a><span class="ln"> 316</span>        <span class="hljs-title">Thread</span>.<span class="hljs-title">Sleep</span> <span class="hljs-title">Timeouts</span>.hostBuildLockPoll
<a id="L317"></a><span class="ln"> 317</span>        acquire ()
<a id="L318"></a><span class="ln"> 318</span>      <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">BuildLockUnavailable</span>(lockPath, ex.<span class="hljs-title">Message</span>))
<a id="L319"></a><span class="ln"> 319</span>    <span class="hljs-keyword">match</span> acquire () <span class="hljs-keyword">with</span>
<a id="L320"></a><span class="ln"> 320</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> reason
<a id="L321"></a><span class="ln"> 321</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> handle <span class="hljs-symbol">-&gt;</span>
<a id="L322"></a><span class="ln"> 322</span>      <span class="hljs-keyword">use</span> _ <span class="hljs-symbol">=</span> handle
<a id="L323"></a><span class="ln"> 323</span>      work ()
<a id="L324"></a><span class="ln"> 324</span>  
<a id="L325"></a><span class="ln"> 325</span>  <span class="hljs-comment">/// Record that a session is about to run this host, so the cache can tell one in use from one nobody has used</span>
<a id="L326"></a><span class="ln"> 326</span>  <span class="hljs-comment">/// for a month (workspace hygiene prunes by that age). Best effort: a host that cannot be marked is only judged</span>
<a id="L327"></a><span class="ln"> 327</span>  <span class="hljs-comment">/// by its directory&#39;s own time, which is the safe direction for a host that was just built.</span>
<a id="L328"></a><span class="ln"> 328</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L329"></a><span class="ln"> 329</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">HostLastUsedMarker</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;.last-used&quot;</span>
<a id="L330"></a><span class="ln"> 330</span>  
<a id="L331"></a><span class="ln"> 331</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> markUsed (directory<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L332"></a><span class="ln"> 332</span>    <span class="hljs-keyword">try</span> <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(directory, <span class="hljs-title">HostLastUsedMarker</span>), <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>.<span class="hljs-title">ToString</span> <span class="hljs-string">&quot;o&quot;</span>)
<a id="L333"></a><span class="ln"> 333</span>    <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L334"></a><span class="ln"> 334</span>  
<a id="L335"></a><span class="ln"> 335</span>  <span class="hljs-comment">/// The environment the host&#39;s `dotnet build` runs in: what every SageFs build gets, the tiering knobs, and the</span>
<a id="L336"></a><span class="ln"> 336</span>  <span class="hljs-comment">/// SDK root when the project pinned a repo-local SDK. DOTNET_ROOT is inherited, and it points at whichever</span>
<a id="L337"></a><span class="ln"> 337</span>  <span class="hljs-comment">/// install started us. A repo-local SDK loses to it: the muxer runs, then MSBuild loads its targets from the</span>
<a id="L338"></a><span class="ln"> 338</span>  <span class="hljs-comment">/// inherited root instead. Point the whole build at the SDK the project asked for.</span>
<a id="L339"></a><span class="ln"> 339</span>  <span class="hljs-keyword">let</span> hostBuildEnvironment (dotnet<span class="hljs-symbol">:</span> string) (selection<span class="hljs-symbol">:</span> <span class="hljs-title">SdkSelection</span>) <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list <span class="hljs-symbol">=</span>
<a id="L340"></a><span class="ln"> 340</span>    <span class="hljs-title">ProcessEnvironment</span>.buildEnvironment
<a id="L341"></a><span class="ln"> 341</span>    <span class="hljs-symbol">@</span> hostBuildRuntimeEnvironment
<a id="L342"></a><span class="ln"> 342</span>    <span class="hljs-symbol">@</span> (<span class="hljs-keyword">match</span> selection.<span class="hljs-title">DotnetRoot</span> <span class="hljs-keyword">with</span>
<a id="L343"></a><span class="ln"> 343</span>       <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L344"></a><span class="ln"> 344</span>       <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> root <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-string">&quot;DOTNET_ROOT&quot;</span>, root; <span class="hljs-string">&quot;DOTNET_HOST_PATH&quot;</span>, <span class="hljs-title">SdkSelection</span>.muxer dotnet selection ])
<a id="L345"></a><span class="ln"> 345</span>  
<a id="L346"></a><span class="ln"> 346</span>  <span class="hljs-comment">/// Ensure a host built by `selection`&#39;s SDK exists under `cacheRoot`, building it if not.</span>
<a id="L347"></a><span class="ln"> 347</span>  <span class="hljs-keyword">let</span> ensureBuiltWith (dotnet<span class="hljs-symbol">:</span> string) (selection<span class="hljs-symbol">:</span> <span class="hljs-title">SdkSelection</span>) (cacheRoot<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">HostBuild</span>, <span class="hljs-title">HostBuildError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L348"></a><span class="ln"> 348</span>    <span class="hljs-keyword">let</span> sdkVersion <span class="hljs-symbol">=</span> selection.<span class="hljs-title">Version</span>
<a id="L349"></a><span class="ln"> 349</span>    <span class="hljs-keyword">let</span> dotnet <span class="hljs-symbol">=</span> <span class="hljs-title">SdkSelection</span>.muxer dotnet selection
<a id="L350"></a><span class="ln"> 350</span>    embeddedSources ()
<a id="L351"></a><span class="ln"> 351</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.bind (<span class="hljs-keyword">fun</span> sources <span class="hljs-symbol">-&gt;</span>
<a id="L352"></a><span class="ln"> 352</span>      hostHarmony ()
<a id="L353"></a><span class="ln"> 353</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.bind (<span class="hljs-keyword">fun</span> (harmonyBytes, harmonyHash) <span class="hljs-symbol">-&gt;</span>
<a id="L354"></a><span class="ln"> 354</span>      <span class="hljs-comment">// The renamed Harmony is part of what the host is built from, so it is part of the key.</span>
<a id="L355"></a><span class="ln"> 355</span>      <span class="hljs-keyword">let</span> directory <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(cacheRoot, cacheKey sdkVersion ((<span class="hljs-title">HostHarmonyName</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.dll&quot;</span>, harmonyHash) <span class="hljs-symbol">::</span> sources))
<a id="L356"></a><span class="ln"> 356</span>      <span class="hljs-keyword">let</span> dll <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(directory, <span class="hljs-string">&quot;bin&quot;</span>, <span class="hljs-string">&quot;FsiHost.dll&quot;</span>)
<a id="L357"></a><span class="ln"> 357</span>      <span class="hljs-keyword">let</span> stamp <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(directory, <span class="hljs-string">&quot;.built&quot;</span>)
<a id="L358"></a><span class="ln"> 358</span>      <span class="hljs-keyword">let</span> isBuilt () <span class="hljs-symbol">=</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> stamp <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> dll
<a id="L359"></a><span class="ln"> 359</span>      <span class="hljs-keyword">match</span> isBuilt () <span class="hljs-keyword">with</span>
<a id="L360"></a><span class="ln"> 360</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L361"></a><span class="ln"> 361</span>        markUsed directory
<a id="L362"></a><span class="ln"> 362</span>        <span class="hljs-title">Ok</span>(<span class="hljs-title">Reused</span> dll)
<a id="L363"></a><span class="ln"> 363</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L364"></a><span class="ln"> 364</span>        <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span> directory <span class="hljs-symbol">|&gt;</span> ignore
<a id="L365"></a><span class="ln"> 365</span>        withBuildLock (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(directory, <span class="hljs-string">&quot;.lock&quot;</span>)) (int <span class="hljs-title">Timeouts</span>.hostBuildLockWait.<span class="hljs-title">TotalMilliseconds</span>) (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L366"></a><span class="ln"> 366</span>          <span class="hljs-comment">// Another session may have finished the build while we waited for the lock.</span>
<a id="L367"></a><span class="ln"> 367</span>          <span class="hljs-keyword">match</span> isBuilt () <span class="hljs-keyword">with</span>
<a id="L368"></a><span class="ln"> 368</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L369"></a><span class="ln"> 369</span>            markUsed directory
<a id="L370"></a><span class="ln"> 370</span>            <span class="hljs-title">Ok</span>(<span class="hljs-title">Reused</span> dll)
<a id="L371"></a><span class="ln"> 371</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L372"></a><span class="ln"> 372</span>            <span class="hljs-keyword">let</span> source <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(directory, <span class="hljs-string">&quot;src&quot;</span>)
<a id="L373"></a><span class="ln"> 373</span>            <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span> source <span class="hljs-symbol">|&gt;</span> ignore
<a id="L374"></a><span class="ln"> 374</span>            <span class="hljs-keyword">for</span> name, content <span class="hljs-keyword">in</span> sources <span class="hljs-keyword">do</span>
<a id="L375"></a><span class="ln"> 375</span>              <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(source, name), content)
<a id="L376"></a><span class="ln"> 376</span>            <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllBytes</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(source, <span class="hljs-title">HostHarmonyName</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.dll&quot;</span>), harmonyBytes)
<a id="L377"></a><span class="ln"> 377</span>            <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(source, <span class="hljs-string">&quot;global.json&quot;</span>), globalJson sdkVersion)
<a id="L378"></a><span class="ln"> 378</span>            runCaptureWith
<a id="L379"></a><span class="ln"> 379</span>              (hostBuildEnvironment dotnet selection)
<a id="L380"></a><span class="ln"> 380</span>              dotnet
<a id="L381"></a><span class="ln"> 381</span>              [ <span class="hljs-string">&quot;build&quot;</span>; <span class="hljs-string">&quot;FsiHost.fsproj&quot;</span>; <span class="hljs-string">&quot;-c&quot;</span>; <span class="hljs-string">&quot;Release&quot;</span>; <span class="hljs-string">&quot;-o&quot;</span>; <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(directory, <span class="hljs-string">&quot;bin&quot;</span>); <span class="hljs-string">&quot;--nologo&quot;</span>; <span class="hljs-string">&quot;-v&quot;</span>; <span class="hljs-string">&quot;q&quot;</span> ]
<a id="L382"></a><span class="ln"> 382</span>              source
<a id="L383"></a><span class="ln"> 383</span>              (int <span class="hljs-title">Timeouts</span>.hostBuildRun.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L384"></a><span class="ln"> 384</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.mapError (<span class="hljs-keyword">fun</span> failure <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">BuildFailed</span>(sdkVersion, failure))
<a id="L385"></a><span class="ln"> 385</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.bind (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L386"></a><span class="ln"> 386</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> dll <span class="hljs-keyword">with</span>
<a id="L387"></a><span class="ln"> 387</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">BuildOutputMissing</span> dll)
<a id="L388"></a><span class="ln"> 388</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L389"></a><span class="ln"> 389</span>                <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(stamp, sdkVersion)
<a id="L390"></a><span class="ln"> 390</span>                markUsed directory
<a id="L391"></a><span class="ln"> 391</span>                <span class="hljs-title">Ok</span>(<span class="hljs-title">Built</span> dll)))))
<a id="L392"></a><span class="ln"> 392</span>  
<a id="L393"></a><span class="ln"> 393</span>  <span class="hljs-comment">/// The files of a built host that must be real copies in a variant. The runtime resolves the app&#39;s folder</span>
<a id="L394"></a><span class="ln"> 394</span>  <span class="hljs-comment">/// from the host dll&#39;s real path, so a symlinked FsiHost.dll would run beside the ORIGINAL FSharp.Core.</span>
<a id="L395"></a><span class="ln"> 395</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> variantCopies <span class="hljs-symbol">=</span> [ <span class="hljs-string">&quot;FsiHost.dll&quot;</span>; <span class="hljs-string">&quot;FsiHost.pdb&quot;</span>; <span class="hljs-string">&quot;FsiHost.deps.json&quot;</span>; <span class="hljs-string">&quot;FsiHost.runtimeconfig.json&quot;</span>; <span class="hljs-string">&quot;FsiHost&quot;</span>; <span class="hljs-string">&quot;FsiHost.exe&quot;</span> ]
<a id="L396"></a><span class="ln"> 396</span>  
<a id="L397"></a><span class="ln"> 397</span>  <span class="hljs-comment">/// What the variant&#39;s FSharp.Core replaces. Its xml docs and satellite resources belong to the host&#39;s build.</span>
<a id="L398"></a><span class="ln"> 398</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L399"></a><span class="ln"> 399</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> <span class="hljs-title">FSharpCoreFile</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;FSharp.Core.dll&quot;</span>
<a id="L400"></a><span class="ln"> 400</span>  
<a id="L401"></a><span class="ln"> 401</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> linkOrCopyFile (source<span class="hljs-symbol">:</span> string) (destination<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L402"></a><span class="ln"> 402</span>    <span class="hljs-keyword">try</span> <span class="hljs-title">File</span>.<span class="hljs-title">CreateSymbolicLink</span>(destination, source) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L403"></a><span class="ln"> 403</span>    <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">File</span>.<span class="hljs-title">Copy</span>(source, destination)
<a id="L404"></a><span class="ln"> 404</span>  
<a id="L405"></a><span class="ln"> 405</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> <span class="hljs-keyword">private</span> linkOrCopyDirectory (source<span class="hljs-symbol">:</span> string) (destination<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L406"></a><span class="ln"> 406</span>    <span class="hljs-keyword">try</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateSymbolicLink</span>(destination, source) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L407"></a><span class="ln"> 407</span>    <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L408"></a><span class="ln"> 408</span>      <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span> destination <span class="hljs-symbol">|&gt;</span> ignore
<a id="L409"></a><span class="ln"> 409</span>      <span class="hljs-keyword">for</span> file <span class="hljs-keyword">in</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">GetFiles</span> source <span class="hljs-keyword">do</span>
<a id="L410"></a><span class="ln"> 410</span>        <span class="hljs-title">File</span>.<span class="hljs-title">Copy</span>(file, <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(destination, <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span> file))
<a id="L411"></a><span class="ln"> 411</span>      <span class="hljs-keyword">for</span> directory <span class="hljs-keyword">in</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">GetDirectories</span> source <span class="hljs-keyword">do</span>
<a id="L412"></a><span class="ln"> 412</span>        linkOrCopyDirectory directory (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(destination, <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span> directory))
<a id="L413"></a><span class="ln"> 413</span>  
<a id="L414"></a><span class="ln"> 414</span>  <span class="hljs-comment">/// A copy of the built host at `hostDll` that runs on `fsharpCore` instead of the SDK&#39;s own FSharp.Core.</span>
<a id="L415"></a><span class="ln"> 415</span>  <span class="hljs-comment">///</span>
<a id="L416"></a><span class="ln"> 416</span>  <span class="hljs-comment">/// This is how a project that pins a NEWER FSharp.Core gets it in the host. The runtime will not take a</span>
<a id="L417"></a><span class="ln"> 417</span>  <span class="hljs-comment">/// newer copy of an app-local assembly from an extra dependency manifest (the host&#39;s own FSharp.Core is</span>
<a id="L418"></a><span class="ln"> 418</span>  <span class="hljs-comment">/// listed in its manifest, and the app wins), and a default-context load of a second FSharp.Core is</span>
<a id="L419"></a><span class="ln"> 419</span>  <span class="hljs-comment">/// refused. What does work is a host whose FSharp.Core IS the project&#39;s. FSharp.Core is backward</span>
<a id="L420"></a><span class="ln"> 420</span>  <span class="hljs-comment">/// compatible, so the host&#39;s compiler service, compiled against the SDK&#39;s, runs on the newer one.</span>
<a id="L421"></a><span class="ln"> 421</span>  <span class="hljs-comment">///</span>
<a id="L422"></a><span class="ln"> 422</span>  <span class="hljs-comment">/// The variant is content-addressed (host folder + the SHA-256 of the FSharp.Core), built once behind a</span>
<a id="L423"></a><span class="ln"> 423</span>  <span class="hljs-comment">/// cross-process lock, and cheap: only the files that must be real are copied; the rest are symbolic</span>
<a id="L424"></a><span class="ln"> 424</span>  <span class="hljs-comment">/// links to the original host (copies on a platform that refuses links).</span>
<a id="L425"></a><span class="ln"> 425</span>  <span class="hljs-keyword">let</span> ensureFSharpCoreVariant (hostDll<span class="hljs-symbol">:</span> string) (fsharpCore<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">HostBuildError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L426"></a><span class="ln"> 426</span>    <span class="hljs-keyword">let</span> fail (detail<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> <span class="hljs-title">Error</span>(<span class="hljs-title">FSharpCoreVariantUnavailable</span>(fsharpCore, detail))
<a id="L427"></a><span class="ln"> 427</span>    <span class="hljs-keyword">try</span>
<a id="L428"></a><span class="ln"> 428</span>      <span class="hljs-keyword">let</span> hostBin <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span>(hostDll<span class="hljs-symbol">:</span> string)
<a id="L429"></a><span class="ln"> 429</span>      <span class="hljs-keyword">let</span> hostRoot <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span>(hostBin<span class="hljs-symbol">:</span> string)
<a id="L430"></a><span class="ln"> 430</span>      <span class="hljs-keyword">let</span> hash <span class="hljs-symbol">=</span> <span class="hljs-title">Convert</span>.<span class="hljs-title">ToHexString</span>(<span class="hljs-title">SHA256</span>.<span class="hljs-title">HashData</span>(<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllBytes</span> fsharpCore)).<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, <span class="hljs-number">12</span>).<span class="hljs-title">ToLowerInvariant</span>()
<a id="L431"></a><span class="ln"> 431</span>      <span class="hljs-keyword">let</span> variantRoot <span class="hljs-symbol">=</span> hostRoot <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;+fsharp-core-&quot;</span> <span class="hljs-symbol">+</span> hash
<a id="L432"></a><span class="ln"> 432</span>      <span class="hljs-keyword">let</span> variantBin <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(variantRoot, <span class="hljs-string">&quot;bin&quot;</span>)
<a id="L433"></a><span class="ln"> 433</span>      <span class="hljs-keyword">let</span> variantDll <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(variantBin, <span class="hljs-string">&quot;FsiHost.dll&quot;</span>)
<a id="L434"></a><span class="ln"> 434</span>      <span class="hljs-keyword">let</span> stamp <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(variantRoot, <span class="hljs-string">&quot;.built&quot;</span>)
<a id="L435"></a><span class="ln"> 435</span>      <span class="hljs-keyword">let</span> isBuilt () <span class="hljs-symbol">=</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> stamp <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> variantDll
<a id="L436"></a><span class="ln"> 436</span>      <span class="hljs-keyword">match</span> isBuilt () <span class="hljs-keyword">with</span>
<a id="L437"></a><span class="ln"> 437</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> variantDll
<a id="L438"></a><span class="ln"> 438</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L439"></a><span class="ln"> 439</span>        <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span> variantRoot <span class="hljs-symbol">|&gt;</span> ignore
<a id="L440"></a><span class="ln"> 440</span>        withBuildLock (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(variantRoot, <span class="hljs-string">&quot;.lock&quot;</span>)) (int <span class="hljs-title">Timeouts</span>.hostBuildLockWait.<span class="hljs-title">TotalMilliseconds</span>) (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L441"></a><span class="ln"> 441</span>          <span class="hljs-keyword">match</span> isBuilt () <span class="hljs-keyword">with</span>
<a id="L442"></a><span class="ln"> 442</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> variantDll
<a id="L443"></a><span class="ln"> 443</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L444"></a><span class="ln"> 444</span>            <span class="hljs-comment">// A half-built folder from a crash is not a variant.</span>
<a id="L445"></a><span class="ln"> 445</span>            (<span class="hljs-keyword">match</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> variantBin <span class="hljs-keyword">with</span>
<a id="L446"></a><span class="ln"> 446</span>             <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Delete</span>(variantBin, <span class="hljs-literal">true</span>)
<a id="L447"></a><span class="ln"> 447</span>             <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ())
<a id="L448"></a><span class="ln"> 448</span>            <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span> variantBin <span class="hljs-symbol">|&gt;</span> ignore
<a id="L449"></a><span class="ln"> 449</span>            <span class="hljs-keyword">for</span> file <span class="hljs-keyword">in</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">GetFiles</span> hostBin <span class="hljs-keyword">do</span>
<a id="L450"></a><span class="ln"> 450</span>              <span class="hljs-keyword">let</span> name <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span> file
<a id="L451"></a><span class="ln"> 451</span>              <span class="hljs-keyword">let</span> destination <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(variantBin, name)
<a id="L452"></a><span class="ln"> 452</span>              <span class="hljs-keyword">match</span> name <span class="hljs-keyword">with</span>
<a id="L453"></a><span class="ln"> 453</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">FSharpCoreFile</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">File</span>.<span class="hljs-title">Copy</span>(fsharpCore, destination)
<a id="L454"></a><span class="ln"> 454</span>              <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;FSharp.Core.xml&quot;</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L455"></a><span class="ln"> 455</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-keyword">when</span> <span class="hljs-title">List</span>.contains name variantCopies <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">File</span>.<span class="hljs-title">Copy</span>(file, destination)
<a id="L456"></a><span class="ln"> 456</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> linkOrCopyFile file destination
<a id="L457"></a><span class="ln"> 457</span>            <span class="hljs-keyword">for</span> directory <span class="hljs-keyword">in</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">GetDirectories</span> hostBin <span class="hljs-keyword">do</span>
<a id="L458"></a><span class="ln"> 458</span>              linkOrCopyDirectory directory (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(variantBin, <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span> directory))
<a id="L459"></a><span class="ln"> 459</span>            <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(stamp, fsharpCore)
<a id="L460"></a><span class="ln"> 460</span>            <span class="hljs-title">Ok</span> variantDll)
<a id="L461"></a><span class="ln"> 461</span>    <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span> fail ex.<span class="hljs-title">Message</span>
<a id="L462"></a><span class="ln"> 462</span>  
<a id="L463"></a><span class="ln"> 463</span>  <span class="hljs-comment">/// Kept for callers that already know the version and nothing about where it lives.</span>
<a id="L464"></a><span class="ln"> 464</span>  <span class="hljs-keyword">let</span> ensureBuilt (dotnet<span class="hljs-symbol">:</span> string) (sdkVersion<span class="hljs-symbol">:</span> string) (cacheRoot<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">HostBuild</span>, <span class="hljs-title">HostBuildError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L465"></a><span class="ln"> 465</span>    ensureBuiltWith dotnet { <span class="hljs-title">Version</span> <span class="hljs-symbol">=</span> sdkVersion; <span class="hljs-title">DotnetRoot</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span> } cacheRoot
<a id="L466"></a><span class="ln"> 466</span>  
</pre></body></html>