<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/IsolatedFsiSession.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/IsolatedFsiSession.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// Starting an FSI session in an isolated host process, for the worker: build (or reuse) the host with the</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// project&#39;s own SDK, decide which runtime the host should run on, start it, and wrap it as an IFsiSession.</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">///</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// The worker itself stays on its own runtime; only the host — the process the user&#39;s code actually runs in —</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// is launched on the runtime the project needs, and it shares no assembly with SageFs.</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">IsolatedFsiSession</span>
<a id="L7"></a><span class="ln">   7</span>  
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FsiHostBuild</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FsiHostClient</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FsiSession</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">RemoteFsiSession</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>
<a id="L16"></a><span class="ln">  16</span>  
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// Why an isolated session could not be started.</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">IsolatedStartError</span> <span class="hljs-symbol">=</span>
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SdkUnresolved</span> <span class="hljs-keyword">of</span> <span class="hljs-title">HostBuildError</span>
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HostBuildFailed</span> <span class="hljs-keyword">of</span> <span class="hljs-title">HostBuildError</span>
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RuntimeNotInstalled</span> <span class="hljs-keyword">of</span> instructions<span class="hljs-symbol">:</span> string
<a id="L22"></a><span class="ln">  22</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HostStartFailed</span> <span class="hljs-keyword">of</span> <span class="hljs-title">StartError</span>
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AgentAttachFailed</span> <span class="hljs-keyword">of</span> <span class="hljs-title">AttachError</span>
<a id="L24"></a><span class="ln">  24</span>  
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// Every case says what happened and, where the user can act, what to do.</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-keyword">let</span> describeStartError (error<span class="hljs-symbol">:</span> <span class="hljs-title">IsolatedStartError</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-keyword">match</span> error <span class="hljs-keyword">with</span>
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SdkUnresolved</span> reason <span class="hljs-symbol">-&gt;</span> describeBuildError reason
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HostBuildFailed</span> reason <span class="hljs-symbol">-&gt;</span> describeBuildError reason
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RuntimeNotInstalled</span> instructions <span class="hljs-symbol">-&gt;</span> instructions
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HostStartFailed</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FsiHostClient</span>.describeStartError reason
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AgentAttachFailed</span> reason <span class="hljs-symbol">-&gt;</span> describeAttachError reason
<a id="L33"></a><span class="ln">  33</span>  
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-comment">/// The dotnet muxer: DOTNET_HOST_PATH, else the one next to the running runtime.</span>
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-keyword">let</span> dotnetPath () <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> <span class="hljs-string">&quot;DOTNET_HOST_PATH&quot;</span> <span class="hljs-keyword">with</span>
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span>
<a id="L38"></a><span class="ln">  38</span>    <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span>
<a id="L39"></a><span class="ln">  39</span>      <span class="hljs-title">Args</span>.muxerFromRuntimeDir
<a id="L40"></a><span class="ln">  40</span>        (<span class="hljs-title">System</span>.<span class="hljs-title">Runtime</span>.<span class="hljs-title">InteropServices</span>.<span class="hljs-title">RuntimeEnvironment</span>.<span class="hljs-title">GetRuntimeDirectory</span>())
<a id="L41"></a><span class="ln">  41</span>        (<span class="hljs-title">OperatingSystem</span>.<span class="hljs-title">IsWindows</span>())
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-symbol">|</span> path <span class="hljs-symbol">-&gt;</span> path
<a id="L43"></a><span class="ln">  43</span>  
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-comment">/// Overrides where built hosts are cached. A host is content-addressed (SDK version + exact sources + its Harmony), so</span>
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-comment">/// sharing one cache between daemons is safe; a test harness whose daemons each get a fresh data dir uses this to build the</span>
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-comment">/// host once instead of once per daemon.</span>
<a id="L47"></a><span class="ln">  47</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">HostCacheEnvironmentVariable</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_HOST_CACHE_DIR&quot;</span>
<a id="L49"></a><span class="ln">  49</span>  
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-comment">/// Where built hosts are cached: the override, else under the SageFs data dir.</span>
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-keyword">let</span> hostCacheRootWith (getEnv<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> string <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span>) (sageFsDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-keyword">match</span> getEnv <span class="hljs-title">HostCacheEnvironmentVariable</span> <span class="hljs-keyword">with</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(sageFsDir, <span class="hljs-string">&quot;hosts&quot;</span>)
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-symbol">|</span> value <span class="hljs-keyword">when</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> value <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(sageFsDir, <span class="hljs-string">&quot;hosts&quot;</span>)
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-symbol">|</span> value <span class="hljs-symbol">-&gt;</span> value
<a id="L56"></a><span class="ln">  56</span>  
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-keyword">let</span> hostCacheRoot () <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> hostCacheRootWith <span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> <span class="hljs-title">DaemonState</span>.<span class="hljs-title">SageFsDir</span>
<a id="L58"></a><span class="ln">  58</span>  
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-comment">/// The env var that carries the primary project&#39;s own build output directory into the isolated host process</span>
<a id="L60"></a><span class="ln">  60</span>  <span class="hljs-comment">/// (issue #142&#39;s own suggested name). `AppContext.BaseDirectory` and `Assembly.Location` inside a session</span>
<a id="L61"></a><span class="ln">  61</span>  <span class="hljs-comment">/// point at the HOST&#39;s own directory — or, for a referenced project&#39;s assembly, wherever FSI&#39;s runtime</span>
<a id="L62"></a><span class="ln">  62</span>  <span class="hljs-comment">/// loaded it from, which is not necessarily the project&#39;s build output either — never at the project&#39;s own</span>
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-comment">/// bin/&lt;config&gt;/&lt;tfm&gt;/, so any code that resolves config, fixtures or native libs relative to its own</span>
<a id="L64"></a><span class="ln">  64</span>  <span class="hljs-comment">/// assembly breaks. The host sets `AppContext.BaseDirectory` from this at startup (see FsiHost/Program.fs);</span>
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-comment">/// code that reads the env var directly gets the same answer without the AppContext indirection.</span>
<a id="L66"></a><span class="ln">  66</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">ProjectOutputEnvironmentVariable</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_PROJECT_OUTPUT&quot;</span>
<a id="L68"></a><span class="ln">  68</span>  
<a id="L69"></a><span class="ln">  69</span>  <span class="hljs-comment">/// Pure over injected filesystem primitives: the primary project&#39;s (the first of `projects` — the one</span>
<a id="L70"></a><span class="ln">  70</span>  <span class="hljs-comment">/// explicitly requested, not a transitive reference) own build output directory — the directory holding</span>
<a id="L71"></a><span class="ln">  71</span>  <span class="hljs-comment">/// the NEWEST (by write time) `&lt;ProjectName&gt;.dll` found anywhere under its `bin/`, mirroring</span>
<a id="L72"></a><span class="ln">  72</span>  <span class="hljs-comment">/// `RuntimeSelection.projectRuntimeRequirement`&#39;s identical &quot;newest match under bin/, by write time&quot; rule</span>
<a id="L73"></a><span class="ln">  73</span>  <span class="hljs-comment">/// so the two can never disagree about which build is &quot;the&quot; one.</span>
<a id="L74"></a><span class="ln">  74</span>  <span class="hljs-comment">///</span>
<a id="L75"></a><span class="ln">  75</span>  <span class="hljs-comment">/// Deliberately NOT derived from the `-r:` references `solutionToFsiArgs` builds: the worker shadow-copies</span>
<a id="L76"></a><span class="ln">  76</span>  <span class="hljs-comment">/// the whole solution to a `/tmp/sagefs-shadow-*` directory before FSI ever sees it, rewriting every `-r:`</span>
<a id="L77"></a><span class="ln">  77</span>  <span class="hljs-comment">/// path to point there — so reading a `-r:` entry would report the SAME shadow-copy temp directory #142</span>
<a id="L78"></a><span class="ln">  78</span>  <span class="hljs-comment">/// already complained about for `Assembly.Location`, not the project&#39;s real build output. Reading straight</span>
<a id="L79"></a><span class="ln">  79</span>  <span class="hljs-comment">/// from disk, independent of what FSI was told to load, is what makes this answer actually different from</span>
<a id="L80"></a><span class="ln">  80</span>  <span class="hljs-comment">/// the bug it&#39;s fixing.</span>
<a id="L81"></a><span class="ln">  81</span>  <span class="hljs-keyword">let</span> primaryProjectOutputDirWithin
<a id="L82"></a><span class="ln">  82</span>      (artifacts<span class="hljs-symbol">:</span> <span class="hljs-title">ArtifactsDir</span>)
<a id="L83"></a><span class="ln">  83</span>      (directoryExists<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> bool)
<a id="L84"></a><span class="ln">  84</span>      (matchingFiles<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> string <span class="hljs-symbol">-&gt;</span> string list)
<a id="L85"></a><span class="ln">  85</span>      (writeTimeUtc<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DateTime</span>)
<a id="L86"></a><span class="ln">  86</span>      (projects<span class="hljs-symbol">:</span> string list)
<a id="L87"></a><span class="ln">  87</span>      <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-keyword">match</span> projects <span class="hljs-keyword">with</span>
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-symbol">|</span> primary <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L91"></a><span class="ln">  91</span>      <span class="hljs-keyword">let</span> projectDir <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span>(primary<span class="hljs-symbol">:</span> string)
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-keyword">let</span> expectedName <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileNameWithoutExtension</span>(primary<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.dll&quot;</span>
<a id="L93"></a><span class="ln">  93</span>      <span class="hljs-comment">// A session built under an artifacts path writes `&lt;artifacts&gt;/bin/&lt;project&gt;/&lt;config&gt;/`, and nothing under the project.</span>
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-keyword">let</span> binDir <span class="hljs-symbol">=</span>
<a id="L95"></a><span class="ln">  95</span>        <span class="hljs-keyword">match</span> artifacts <span class="hljs-keyword">with</span>
<a id="L96"></a><span class="ln">  96</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ArtifactsIn</span> root <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(root, <span class="hljs-string">&quot;bin&quot;</span>, <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileNameWithoutExtension</span>(primary<span class="hljs-symbol">:</span> string))
<a id="L97"></a><span class="ln">  97</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ProjectChooses</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(projectDir, <span class="hljs-string">&quot;bin&quot;</span>)
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-keyword">match</span> directoryExists binDir <span class="hljs-keyword">with</span>
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L101"></a><span class="ln"> 101</span>        matchingFiles binDir expectedName
<a id="L102"></a><span class="ln"> 102</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortByDescending writeTimeUtc
<a id="L103"></a><span class="ln"> 103</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryHead
<a id="L104"></a><span class="ln"> 104</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.bind (<span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> <span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-title">Option</span>.ofObj)
<a id="L105"></a><span class="ln"> 105</span>  
<a id="L106"></a><span class="ln"> 106</span>  <span class="hljs-keyword">let</span> primaryProjectOutputDirWith
<a id="L107"></a><span class="ln"> 107</span>      (directoryExists<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> bool)
<a id="L108"></a><span class="ln"> 108</span>      (matchingFiles<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> string <span class="hljs-symbol">-&gt;</span> string list)
<a id="L109"></a><span class="ln"> 109</span>      (writeTimeUtc<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DateTime</span>)
<a id="L110"></a><span class="ln"> 110</span>      (projects<span class="hljs-symbol">:</span> string list)
<a id="L111"></a><span class="ln"> 111</span>      <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L112"></a><span class="ln"> 112</span>    primaryProjectOutputDirWithin <span class="hljs-title">ProjectChooses</span> directoryExists matchingFiles writeTimeUtc projects
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>  <span class="hljs-keyword">let</span> primaryProjectOutputDir (artifacts<span class="hljs-symbol">:</span> <span class="hljs-title">ArtifactsDir</span>) (projects<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L115"></a><span class="ln"> 115</span>    primaryProjectOutputDirWithin
<a id="L116"></a><span class="ln"> 116</span>      artifacts
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span>
<a id="L118"></a><span class="ln"> 118</span>      (<span class="hljs-keyword">fun</span> dir pattern <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">EnumerateFiles</span>(dir, pattern, <span class="hljs-title">SearchOption</span>.<span class="hljs-title">AllDirectories</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.toList)
<a id="L119"></a><span class="ln"> 119</span>      <span class="hljs-title">File</span>.<span class="hljs-title">GetLastWriteTimeUtc</span>
<a id="L120"></a><span class="ln"> 120</span>      projects
<a id="L121"></a><span class="ln"> 121</span>  
<a id="L122"></a><span class="ln"> 122</span>  <span class="hljs-comment">/// The `project.assets.json` of each project that has one: the restore&#39;s record of which packages the project</span>
<a id="L123"></a><span class="ln"> 123</span>  <span class="hljs-comment">/// uses, which is where a package&#39;s native libraries are found (see `NativeAssets`). The two layouts a restore</span>
<a id="L124"></a><span class="ln"> 124</span>  <span class="hljs-comment">/// writes it in are `obj/` beside the project and `artifacts/obj/&lt;name&gt;/`; a project built under a different</span>
<a id="L125"></a><span class="ln"> 125</span>  <span class="hljs-comment">/// intermediate path yields none, and its session then looks for native libraries only beside the assemblies that ask.</span>
<a id="L126"></a><span class="ln"> 126</span>  <span class="hljs-comment">///</span>
<a id="L127"></a><span class="ln"> 127</span>  <span class="hljs-comment">/// The two layouts are named in ONE place, `PackageRuntimeAssets.assetsFilesOf`, because the manual-parse</span>
<a id="L128"></a><span class="ln"> 128</span>  <span class="hljs-comment">/// fallback needs the same record and must not learn the layouts again.</span>
<a id="L129"></a><span class="ln"> 129</span>  <span class="hljs-keyword">let</span> projectAssetsFilesWithin (artifacts<span class="hljs-symbol">:</span> <span class="hljs-title">ArtifactsDir</span>) (fileExists<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> bool) (projects<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L130"></a><span class="ln"> 130</span>    projects
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect (<span class="hljs-keyword">fun</span> project <span class="hljs-symbol">-&gt;</span>
<a id="L132"></a><span class="ln"> 132</span>      <span class="hljs-keyword">let</span> underArtifacts <span class="hljs-symbol">=</span>
<a id="L133"></a><span class="ln"> 133</span>        <span class="hljs-keyword">match</span> artifacts <span class="hljs-keyword">with</span>
<a id="L134"></a><span class="ln"> 134</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ArtifactsIn</span> root <span class="hljs-symbol">-&gt;</span>
<a id="L135"></a><span class="ln"> 135</span>          [ <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(root, <span class="hljs-string">&quot;obj&quot;</span>, <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileNameWithoutExtension</span> project, <span class="hljs-string">&quot;project.assets.json&quot;</span>) ] <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter fileExists
<a id="L136"></a><span class="ln"> 136</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ProjectChooses</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L137"></a><span class="ln"> 137</span>      <span class="hljs-title">PackageRuntimeAssets</span>.assetsFilesOf project fileExists <span class="hljs-symbol">@</span> underArtifacts)
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.distinct
<a id="L139"></a><span class="ln"> 139</span>  
<a id="L140"></a><span class="ln"> 140</span>  <span class="hljs-keyword">let</span> projectAssetsFilesWith (fileExists<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> bool) (projects<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L141"></a><span class="ln"> 141</span>    projectAssetsFilesWithin <span class="hljs-title">ProjectChooses</span> fileExists projects
<a id="L142"></a><span class="ln"> 142</span>  
<a id="L143"></a><span class="ln"> 143</span>  <span class="hljs-comment">/// The isolated host&#39;s own FSharp.Core.dll (`typeof&lt;unit&gt;` lives there) — a sibling of the host&#39;s own entry</span>
<a id="L144"></a><span class="ln"> 144</span>  <span class="hljs-comment">/// assembly, since `ensureBuiltWith` copies the SDK toolset&#39;s FSharp.Core into the same build output</span>
<a id="L145"></a><span class="ln"> 145</span>  <span class="hljs-comment">/// directory as `FsiHost.dll`.</span>
<a id="L146"></a><span class="ln"> 146</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> hostFSharpCoreDll (hostDll<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span>(hostDll<span class="hljs-symbol">:</span> string), <span class="hljs-string">&quot;FSharp.Core.dll&quot;</span>)
<a id="L147"></a><span class="ln"> 147</span>  
<a id="L148"></a><span class="ln"> 148</span>  <span class="hljs-comment">/// The project&#39;s own resolved FSharp.Core.dll, if `-r:` references one — the same lookup as</span>
<a id="L149"></a><span class="ln"> 149</span>  <span class="hljs-comment">/// `primaryProjectOutputDir`, by file name rather than by owning project.</span>
<a id="L150"></a><span class="ln"> 150</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> projectFSharpCoreDll (fsiArgs<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L151"></a><span class="ln"> 151</span>    fsiArgs
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryPick (<span class="hljs-keyword">fun</span> (arg<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">-&gt;</span>
<a id="L153"></a><span class="ln"> 153</span>      <span class="hljs-keyword">match</span> arg.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;-r:&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-keyword">with</span>
<a id="L154"></a><span class="ln"> 154</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L155"></a><span class="ln"> 155</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L156"></a><span class="ln"> 156</span>        <span class="hljs-keyword">let</span> path <span class="hljs-symbol">=</span> arg.<span class="hljs-title">Substring</span> <span class="hljs-number">3</span>
<a id="L157"></a><span class="ln"> 157</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">Equals</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span> path, <span class="hljs-string">&quot;FSharp.Core.dll&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>) <span class="hljs-keyword">with</span>
<a id="L158"></a><span class="ln"> 158</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> path
<a id="L159"></a><span class="ln"> 159</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L160"></a><span class="ln"> 160</span>  
<a id="L161"></a><span class="ln"> 161</span>  <span class="hljs-comment">/// A project&#39;s FSharp.Core is a different BUILD from the host&#39;s own — see #141. Both file sizes are carried</span>
<a id="L162"></a><span class="ln"> 162</span>  <span class="hljs-comment">/// because the file VERSION and even the .NET AssemblyVersion are commonly identical between the SDK&#39;s own</span>
<a id="L163"></a><span class="ln"> 163</span>  <span class="hljs-comment">/// toolset copy and a project&#39;s NuGet-restored copy despite being different builds with different members</span>
<a id="L164"></a><span class="ln"> 164</span>  <span class="hljs-comment">/// (a `Using` overload present in one, missing in the other) — version strings cannot detect this. File size</span>
<a id="L165"></a><span class="ln"> 165</span>  <span class="hljs-comment">/// is the cheap, reliable signal the issue&#39;s own diagnosis used (SHA-256 would be stronger but costs a full</span>
<a id="L166"></a><span class="ln"> 166</span>  <span class="hljs-comment">/// read of a multi-MB file on every warmup for a mismatch that, once known, never needs re-proving down to</span>
<a id="L167"></a><span class="ln"> 167</span>  <span class="hljs-comment">/// the byte).</span>
<a id="L168"></a><span class="ln"> 168</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FSharpCoreMismatch</span> <span class="hljs-symbol">=</span>
<a id="L169"></a><span class="ln"> 169</span>    { <span class="hljs-title">HostCopy</span><span class="hljs-symbol">:</span> string
<a id="L170"></a><span class="ln"> 170</span>      <span class="hljs-title">HostSizeBytes</span><span class="hljs-symbol">:</span> int64
<a id="L171"></a><span class="ln"> 171</span>      <span class="hljs-title">ProjectCopy</span><span class="hljs-symbol">:</span> string
<a id="L172"></a><span class="ln"> 172</span>      <span class="hljs-title">ProjectSizeBytes</span><span class="hljs-symbol">:</span> int64 }
<a id="L173"></a><span class="ln"> 173</span>  
<a id="L174"></a><span class="ln"> 174</span>  <span class="hljs-keyword">let</span> describeFSharpCoreMismatch (m<span class="hljs-symbol">:</span> <span class="hljs-title">FSharpCoreMismatch</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L175"></a><span class="ln"> 175</span>    sprintf
<a id="L176"></a><span class="ln"> 176</span>      <span class="hljs-string">&quot;This session&#39;s code runs against the host&#39;s own FSharp.Core (%s, %d bytes), not the project&#39;s resolved copy (%s, %d bytes). FSI hosts everything in one process, and the first FSharp.Core loaded wins — even when a project references a different build under the same version number. Code compiled into the project that hits a member only the project&#39;s copy has (a known case: `use` inside `task { }`, see SageFs issue #141 — a DEBUG build calls `TaskBuilderBase.Using` as a real virtual method, which a mismatched FSharp.Core may not have; a RELEASE build inlines it away entirely, so building the project with `dotnet build -c Release` sidesteps this specific failure today) will fail with MissingMethodException; that failure is not a bug in your code.&quot;</span>
<a id="L177"></a><span class="ln"> 177</span>      m.<span class="hljs-title">HostCopy</span>
<a id="L178"></a><span class="ln"> 178</span>      m.<span class="hljs-title">HostSizeBytes</span>
<a id="L179"></a><span class="ln"> 179</span>      m.<span class="hljs-title">ProjectCopy</span>
<a id="L180"></a><span class="ln"> 180</span>      m.<span class="hljs-title">ProjectSizeBytes</span>
<a id="L181"></a><span class="ln"> 181</span>  
<a id="L182"></a><span class="ln"> 182</span>  <span class="hljs-comment">/// Pure over file lengths, so it&#39;s testable without real FSharp.Core.dll files on disk. `None` when either</span>
<a id="L183"></a><span class="ln"> 183</span>  <span class="hljs-comment">/// length can&#39;t be read (fine: it means &quot;not proven mismatched&quot;, never a false positive) or the lengths</span>
<a id="L184"></a><span class="ln"> 184</span>  <span class="hljs-comment">/// happen to agree.</span>
<a id="L185"></a><span class="ln"> 185</span>  <span class="hljs-keyword">let</span> detectFSharpCoreMismatchWith
<a id="L186"></a><span class="ln"> 186</span>      (fileLength<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> int64 option)
<a id="L187"></a><span class="ln"> 187</span>      (hostFSharpCore<span class="hljs-symbol">:</span> string)
<a id="L188"></a><span class="ln"> 188</span>      (projectFSharpCore<span class="hljs-symbol">:</span> string)
<a id="L189"></a><span class="ln"> 189</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">FSharpCoreMismatch</span> option <span class="hljs-symbol">=</span>
<a id="L190"></a><span class="ln"> 190</span>    <span class="hljs-keyword">match</span> fileLength hostFSharpCore, fileLength projectFSharpCore <span class="hljs-keyword">with</span>
<a id="L191"></a><span class="ln"> 191</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> hostLen, <span class="hljs-title">Some</span> projLen <span class="hljs-keyword">when</span> hostLen <span class="hljs-symbol">&lt;&gt;</span> projLen <span class="hljs-symbol">-&gt;</span>
<a id="L192"></a><span class="ln"> 192</span>      <span class="hljs-title">Some</span>
<a id="L193"></a><span class="ln"> 193</span>        { <span class="hljs-title">HostCopy</span> <span class="hljs-symbol">=</span> hostFSharpCore
<a id="L194"></a><span class="ln"> 194</span>          <span class="hljs-title">HostSizeBytes</span> <span class="hljs-symbol">=</span> hostLen
<a id="L195"></a><span class="ln"> 195</span>          <span class="hljs-title">ProjectCopy</span> <span class="hljs-symbol">=</span> projectFSharpCore
<a id="L196"></a><span class="ln"> 196</span>          <span class="hljs-title">ProjectSizeBytes</span> <span class="hljs-symbol">=</span> projLen }
<a id="L197"></a><span class="ln"> 197</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L198"></a><span class="ln"> 198</span>  
<a id="L199"></a><span class="ln"> 199</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> fileLengthOrNone (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> int64 option <span class="hljs-symbol">=</span>
<a id="L200"></a><span class="ln"> 200</span>    <span class="hljs-keyword">try</span> <span class="hljs-title">Some</span>(<span class="hljs-title">FileInfo</span>(path).<span class="hljs-title">Length</span>)
<a id="L201"></a><span class="ln"> 201</span>    <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L202"></a><span class="ln"> 202</span>  
<a id="L203"></a><span class="ln"> 203</span>  <span class="hljs-comment">/// #141 resolution: an IL-level identity rewrite so the PROJECT&#39;s own resolved FSharp.Core is what its</span>
<a id="L204"></a><span class="ln"> 204</span>  <span class="hljs-comment">/// compiled code actually runs against — the same technique `FsiHostBuild.renameAssembly` already uses to</span>
<a id="L205"></a><span class="ln"> 205</span>  <span class="hljs-comment">/// keep the agent&#39;s own Harmony from colliding with a user&#39;s Lib.Harmony, applied the other direction: not</span>
<a id="L206"></a><span class="ln"> 206</span>  <span class="hljs-comment">/// &quot;rename OUR dependency before WE compile against it&quot; (Harmony&#39;s case — the consumer is compiled fresh,</span>
<a id="L207"></a><span class="ln"> 207</span>  <span class="hljs-comment">/// so it never has a wrong-identity reference to begin with) but &quot;rename an ALREADY-COMPILED third party&#39;s</span>
<a id="L208"></a><span class="ln"> 208</span>  <span class="hljs-comment">/// dependency after the fact&quot; — the project&#39;s DLL exists before SageFs ever sees it, so there is no</span>
<a id="L209"></a><span class="ln"> 209</span>  <span class="hljs-comment">/// &quot;compile fresh against the renamed name&quot; option here.</span>
<a id="L210"></a><span class="ln"> 210</span>  <span class="hljs-comment">///</span>
<a id="L211"></a><span class="ln"> 211</span>  <span class="hljs-comment">/// Deliberately NOT a wholesale swap of the host&#39;s own FSharp.Core.dll: per #141&#39;s own diagnosis the two</span>
<a id="L212"></a><span class="ln"> 212</span>  <span class="hljs-comment">/// builds are not superset/subset (the host&#39;s copy has FEWER `Using` overloads than the project&#39;s), so</span>
<a id="L213"></a><span class="ln"> 213</span>  <span class="hljs-comment">/// swapping the file the host&#39;s OWN FsiHost.dll/FSharp.Compiler.Service depend on could just as easily</span>
<a id="L214"></a><span class="ln"> 214</span>  <span class="hljs-comment">/// break the host&#39;s eval machinery as fix the project&#39;s code. This rewrite instead gives the project&#39;s own</span>
<a id="L215"></a><span class="ln"> 215</span>  <span class="hljs-comment">/// FSharp.Core a NEW identity nothing else in the process uses, so it coexists with the host&#39;s untouched</span>
<a id="L216"></a><span class="ln"> 216</span>  <span class="hljs-comment">/// original copy in the same process: two different builds of &quot;the types named Microsoft.FSharp.Core.*&quot;,</span>
<a id="L217"></a><span class="ln"> 217</span>  <span class="hljs-comment">/// living under two different assembly names, at once. The host&#39;s own code never references the new name,</span>
<a id="L218"></a><span class="ln"> 218</span>  <span class="hljs-comment">/// so nothing about how it runs changes.</span>
<a id="L219"></a><span class="ln"> 219</span>  <span class="hljs-comment">///</span>
<a id="L220"></a><span class="ln"> 220</span>  <span class="hljs-comment">/// Renaming ONLY the shared `AssemblyNameReference` entry (not each TypeRef/MemberRef individually) is what</span>
<a id="L221"></a><span class="ln"> 221</span>  <span class="hljs-comment">/// makes this a one-line edit per assembly: Cecil resolves every TypeRef whose scope is &quot;FSharp.Core&quot;</span>
<a id="L222"></a><span class="ln"> 222</span>  <span class="hljs-comment">/// through that ONE reference object, so mutating its `.Name` retargets all of them transparently — the</span>
<a id="L223"></a><span class="ln"> 223</span>  <span class="hljs-comment">/// same reason `renameAssembly` only ever had to touch `AssemblyDefinition.Name`, never walk the type table.</span>
<a id="L224"></a><span class="ln"> 224</span>  <span class="hljs-comment">///</span>
<a id="L225"></a><span class="ln"> 225</span>  <span class="hljs-comment">/// WIRED IN, via `ActorCreation.createActorImmediate` calling `fixShadowCopiedFSharpCoreReferences` (below)</span>
<a id="L226"></a><span class="ln"> 226</span>  <span class="hljs-comment">/// immediately after `ShadowCopy.shadowCopySolution` — before namespace scanning, coverage instrumentation,</span>
<a id="L227"></a><span class="ln"> 227</span>  <span class="hljs-comment">/// or FSI&#39;s own `-r:` loading ever touch the shadow-copied file, so there is exactly one physical file for</span>
<a id="L228"></a><span class="ln"> 228</span>  <span class="hljs-comment">/// each project assembly and it is already correct before anything reads it. Two real findings from getting</span>
<a id="L229"></a><span class="ln"> 229</span>  <span class="hljs-comment">/// here, both live-verified:</span>
<a id="L230"></a><span class="ln"> 230</span>  <span class="hljs-comment">///</span>
<a id="L231"></a><span class="ln"> 231</span>  <span class="hljs-comment">/// 1. Exposing the renamed FSharp.Core as an explicit `-r:` reference corrupts session-wide type-checking</span>
<a id="L232"></a><span class="ln"> 232</span>  <span class="hljs-comment">///    (bare `Some 42;;` crashed FCS internally with `convMethodRef: could not bind to method`, and the</span>
<a id="L233"></a><span class="ln"> 233</span>  <span class="hljs-comment">///    project&#39;s own function calls failed FCS&#39;s unification of two different-identity `unit`s). `--lib:`</span>
<a id="L234"></a><span class="ln"> 234</span>  <span class="hljs-comment">///    (a search directory, not a compiler reference) avoids this — the CLR resolves the renamed assembly</span>
<a id="L235"></a><span class="ln"> 235</span>  <span class="hljs-comment">///    lazily, on demand, invisible to FCS&#39;s own type-checking until something actually needs it.</span>
<a id="L236"></a><span class="ln"> 236</span>  <span class="hljs-comment">///</span>
<a id="L237"></a><span class="ln"> 237</span>  <span class="hljs-comment">/// 2. A rewrite applied late, as a patch on the flattened `fsiArgs: string list` inside</span>
<a id="L238"></a><span class="ln"> 238</span>  <span class="hljs-comment">///    `IsolatedFsiSession.start`, is provably bypassed: `ShadowCopy.shadowCopySolution` re-derives every</span>
<a id="L239"></a><span class="ln"> 239</span>  <span class="hljs-comment">///    project&#39;s own assembly from its TRUE original `bin/` output for IL coverage instrumentation,</span>
<a id="L240"></a><span class="ln"> 240</span>  <span class="hljs-comment">///    operating on the rich `Solution` record — a step `start` cannot see because it only ever receives</span>
<a id="L241"></a><span class="ln"> 241</span>  <span class="hljs-comment">///    the already-flattened strings. Fixed by moving the rewrite to run ON the shadow copy itself, in</span>
<a id="L242"></a><span class="ln"> 242</span>  <span class="hljs-comment">///    `ActorCreation.fs`, before anything downstream can re-derive from the original.</span>
<a id="L243"></a><span class="ln"> 243</span>  <span class="hljs-comment">///</span>
<a id="L244"></a><span class="ln"> 244</span>  <span class="hljs-comment">/// A third, narrower finding surfaced once the rewrite actually took hold: F#&#39;s cross-module inlining.</span>
<a id="L245"></a><span class="ln"> 245</span>  <span class="hljs-comment">/// Every F# assembly embeds `FSharpOptimizationCompressedData(B)` — the data FCS reads to inline small,</span>
<a id="L246"></a><span class="ln"> 246</span>  <span class="hljs-comment">/// simple functions from a referenced assembly directly into the CALLING code. For a trivial one-liner</span>
<a id="L247"></a><span class="ln"> 247</span>  <span class="hljs-comment">/// (`let f () = typeof&lt;int option&gt;.Assembly.Location`), FCS inlines the body into the submission and</span>
<a id="L248"></a><span class="ln"> 248</span>  <span class="hljs-comment">/// RECOMPILES it there — against FSI&#39;s own ambient FSharp.Core, not the rewritten identity — even though</span>
<a id="L249"></a><span class="ln"> 249</span>  <span class="hljs-comment">/// the SAME function, invoked via plain reflection (`MethodInfo.Invoke`, bypassing FCS&#39;s compile-time</span>
<a id="L250"></a><span class="ln"> 250</span>  <span class="hljs-comment">/// inlining) or called from inside a larger, non-inlinable function (proven: `useInTask`&#39;s whole</span>
<a id="L251"></a><span class="ln"> 251</span>  <span class="hljs-comment">/// resumable-code state machine is far too large to inline), correctly uses the rewritten copy. Live,</span>
<a id="L252"></a><span class="ln"> 252</span>  <span class="hljs-comment">/// side-by-side, in the SAME submission: a direct call to `Repro.fsharpCoreLocation()` returned the host&#39;s</span>
<a id="L253"></a><span class="ln"> 253</span>  <span class="hljs-comment">/// path; `MethodInfo.Invoke` on the exact same `MethodInfo` returned the project&#39;s own rewritten path.</span>
<a id="L254"></a><span class="ln"> 254</span>  <span class="hljs-comment">/// `rewriteReferenceWith` strips `FSharpOptimizationCompressedData*` (inlining hints only) while leaving</span>
<a id="L255"></a><span class="ln"> 255</span>  <span class="hljs-comment">/// `FSharpSignatureCompressedData*` untouched (still needed for FCS to type-check calls into the assembly</span>
<a id="L256"></a><span class="ln"> 256</span>  <span class="hljs-comment">/// at all) — this forces every call into a rewritten assembly to be a real method call, never an inline.</span>
<a id="L257"></a><span class="ln"> 257</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">ProjectFSharpCoreIdentity</span> <span class="hljs-symbol">=</span>
<a id="L258"></a><span class="ln"> 258</span>  
<a id="L259"></a><span class="ln"> 259</span>    <span class="hljs-comment">/// The identity the project&#39;s own FSharp.Core is renamed to. Distinct from `FsiHostBuild.HostHarmonyName`</span>
<a id="L260"></a><span class="ln"> 260</span>    <span class="hljs-comment">/// in kind (that one is compiled fresh against; this one is rewritten after the fact) but the same idea:</span>
<a id="L261"></a><span class="ln"> 261</span>    <span class="hljs-comment">/// a name nothing else in the process could ever collide with.</span>
<a id="L262"></a><span class="ln"> 262</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L263"></a><span class="ln"> 263</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">RewrittenName</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SageFs.ProjectFSharpCore&quot;</span>
<a id="L264"></a><span class="ln"> 264</span>  
<a id="L265"></a><span class="ln"> 265</span>    <span class="hljs-comment">/// F#-compiler-embedded manifest resources that let FCS INLINE a referenced assembly&#39;s simple functions</span>
<a id="L266"></a><span class="ln"> 266</span>    <span class="hljs-comment">/// into the calling code, recompiled fresh against whatever FSharp.Core the CALLER (not the callee) is</span>
<a id="L267"></a><span class="ln"> 267</span>    <span class="hljs-comment">/// ambient in — see the module doc comment for the live, side-by-side proof this causes for a rewritten</span>
<a id="L268"></a><span class="ln"> 268</span>    <span class="hljs-comment">/// assembly. `FSharpSignatureCompressedData*` (the F# signature data FCS needs to type-check calls into</span>
<a id="L269"></a><span class="ln"> 269</span>    <span class="hljs-comment">/// the assembly at all) is a DIFFERENT resource and is never touched.</span>
<a id="L270"></a><span class="ln"> 270</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> optimizationResourcePrefixes <span class="hljs-symbol">=</span> [ <span class="hljs-string">&quot;FSharpOptimizationCompressedData.&quot;</span>; <span class="hljs-string">&quot;FSharpOptimizationCompressedDataB.&quot;</span> ]
<a id="L271"></a><span class="ln"> 271</span>  
<a id="L272"></a><span class="ln"> 272</span>    <span class="hljs-comment">/// Renders a `TypeReference` the same way regardless of WHERE it was read from — the one thing</span>
<a id="L273"></a><span class="ln"> 273</span>    <span class="hljs-comment">/// `.FullName` does NOT do for a generic type/method parameter. Live-verified divergence: reading</span>
<a id="L274"></a><span class="ln"> 274</span>    <span class="hljs-comment">/// `TaskBuilderBase.Using&lt;TResource,TOverall,T&gt;`&#39;s own `MethodDefinition` straight out of FSharp.Core.dll</span>
<a id="L275"></a><span class="ln"> 275</span>    <span class="hljs-comment">/// renders its method generic parameters by their DECLARED NAME (`TResource`); reading the exact same</span>
<a id="L276"></a><span class="ln"> 276</span>    <span class="hljs-comment">/// method through a `MethodReference` imported into a CALLING assembly (which is how every real call</span>
<a id="L277"></a><span class="ln"> 277</span>    <span class="hljs-comment">/// site is found below) renders them positionally (`!!0`) — Cecil does not carry a MethodReference&#39;s</span>
<a id="L278"></a><span class="ln"> 278</span>    <span class="hljs-comment">/// target method&#39;s own parameter names across the assembly boundary. Comparing `.FullName` strings from</span>
<a id="L279"></a><span class="ln"> 279</span>    <span class="hljs-comment">/// the two sources therefore never matches for any generic method, silently turning every candidate call</span>
<a id="L280"></a><span class="ln"> 280</span>    <span class="hljs-comment">/// site invisible to `missingFromHost` — that regressed #141 itself (a `task { use r = ... }` call to</span>
<a id="L281"></a><span class="ln"> 281</span>    <span class="hljs-comment">/// this exact method) the first time this module used raw `.FullName` for both sides. Normalizing every</span>
<a id="L282"></a><span class="ln"> 282</span>    <span class="hljs-comment">/// generic parameter to its POSITION (stable across both representations) instead of its name fixes it.</span>
<a id="L283"></a><span class="ln"> 283</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> <span class="hljs-keyword">private</span> normalizeTypeName (tr<span class="hljs-symbol">:</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">TypeReference</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L284"></a><span class="ln"> 284</span>      <span class="hljs-keyword">match</span> tr <span class="hljs-keyword">with</span>
<a id="L285"></a><span class="ln"> 285</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">GenericParameter</span> <span class="hljs-keyword">as</span> gp <span class="hljs-symbol">-&gt;</span>
<a id="L286"></a><span class="ln"> 286</span>        <span class="hljs-keyword">match</span> gp.<span class="hljs-title">Type</span> <span class="hljs-keyword">with</span>
<a id="L287"></a><span class="ln"> 287</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">GenericParameterType</span>.<span class="hljs-title">Method</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;!!%d&quot;</span> gp.<span class="hljs-title">Position</span>
<a id="L288"></a><span class="ln"> 288</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;!%d&quot;</span> gp.<span class="hljs-title">Position</span>
<a id="L289"></a><span class="ln"> 289</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">GenericInstanceType</span> <span class="hljs-keyword">as</span> git <span class="hljs-symbol">-&gt;</span>
<a id="L290"></a><span class="ln"> 290</span>        sprintf <span class="hljs-string">&quot;%s&lt;%s&gt;&quot;</span> (normalizeTypeName git.<span class="hljs-title">ElementType</span>) (git.<span class="hljs-title">GenericArguments</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map normalizeTypeName <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;,&quot;</span>)
<a id="L291"></a><span class="ln"> 291</span>      <span class="hljs-symbol">|</span> tr <span class="hljs-symbol">-&gt;</span> tr.<span class="hljs-title">FullName</span>
<a id="L292"></a><span class="ln"> 292</span>  
<a id="L293"></a><span class="ln"> 293</span>    <span class="hljs-comment">/// A signature key identifying one method, independent of WHICH assembly compiled it: declaring type&#39;s</span>
<a id="L294"></a><span class="ln"> 294</span>    <span class="hljs-comment">/// full name, method name, and each parameter&#39;s NORMALIZED type name (see `normalizeTypeName`) — the</span>
<a id="L295"></a><span class="ln"> 295</span>    <span class="hljs-comment">/// same shape for `TResource` (read from the method&#39;s own definition) and `!!0` (read from a call site</span>
<a id="L296"></a><span class="ln"> 296</span>    <span class="hljs-comment">/// in a different assembly), so this reliably answers &quot;does an overload with this exact shape exist</span>
<a id="L297"></a><span class="ln"> 297</span>    <span class="hljs-comment">/// here&quot; without caring which literal assembly compiled it, or from which side the signature was read.</span>
<a id="L298"></a><span class="ln"> 298</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> methodKey (declaringTypeFullName<span class="hljs-symbol">:</span> string) (name<span class="hljs-symbol">:</span> string) (parameterTypeNames<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L299"></a><span class="ln"> 299</span>      sprintf <span class="hljs-string">&quot;%s::%s(%s)&quot;</span> declaringTypeFullName name (<span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;,&quot;</span> parameterTypeNames)
<a id="L300"></a><span class="ln"> 300</span>  
<a id="L301"></a><span class="ln"> 301</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> publicMethodKeysOf (modul<span class="hljs-symbol">:</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">ModuleDefinition</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L302"></a><span class="ln"> 302</span>      modul.<span class="hljs-title">Types</span>
<a id="L303"></a><span class="ln"> 303</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.collect (<span class="hljs-keyword">fun</span> t <span class="hljs-symbol">-&gt;</span> t.<span class="hljs-title">Methods</span>)
<a id="L304"></a><span class="ln"> 304</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.filter (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">IsPublic</span> <span class="hljs-symbol">||</span> m.<span class="hljs-title">IsFamily</span>)
<a id="L305"></a><span class="ln"> 305</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span>
<a id="L306"></a><span class="ln"> 306</span>        methodKey
<a id="L307"></a><span class="ln"> 307</span>          m.<span class="hljs-title">DeclaringType</span>.<span class="hljs-title">FullName</span>
<a id="L308"></a><span class="ln"> 308</span>          m.<span class="hljs-title">Name</span>
<a id="L309"></a><span class="ln"> 309</span>          (m.<span class="hljs-title">Parameters</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> normalizeTypeName p.<span class="hljs-title">ParameterType</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.ofSeq))
<a id="L310"></a><span class="ln"> 310</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofSeq
<a id="L311"></a><span class="ln"> 311</span>  
<a id="L312"></a><span class="ln"> 312</span>    <span class="hljs-comment">/// The FSharp.Core members the project&#39;s build has that the host&#39;s build lacks — the ONLY members #141</span>
<a id="L313"></a><span class="ln"> 313</span>    <span class="hljs-comment">/// needs redirected to the project&#39;s own copy; on this box, 16 (ValueTask/ReadOnlySpan additions plus</span>
<a id="L314"></a><span class="ln"> 314</span>    <span class="hljs-comment">/// #141&#39;s own `TaskBuilderBase.Using` overload). Never throws: an unreadable file (bad image, IO error)</span>
<a id="L315"></a><span class="ln"> 315</span>    <span class="hljs-comment">/// answers &quot;nothing provably missing&quot; (empty set) — the same fail-closed-to-no-op posture as</span>
<a id="L316"></a><span class="ln"> 316</span>    <span class="hljs-comment">/// `detectFSharpCoreMismatchWith`.</span>
<a id="L317"></a><span class="ln"> 317</span>    <span class="hljs-keyword">let</span> missingMethodKeys (mismatch<span class="hljs-symbol">:</span> <span class="hljs-title">FSharpCoreMismatch</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L318"></a><span class="ln"> 318</span>      <span class="hljs-keyword">try</span>
<a id="L319"></a><span class="ln"> 319</span>        <span class="hljs-keyword">use</span> hostAsm <span class="hljs-symbol">=</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">AssemblyDefinition</span>.<span class="hljs-title">ReadAssembly</span>(mismatch.<span class="hljs-title">HostCopy</span>)
<a id="L320"></a><span class="ln"> 320</span>        <span class="hljs-keyword">use</span> projectAsm <span class="hljs-symbol">=</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">AssemblyDefinition</span>.<span class="hljs-title">ReadAssembly</span>(mismatch.<span class="hljs-title">ProjectCopy</span>)
<a id="L321"></a><span class="ln"> 321</span>        <span class="hljs-title">Set</span>.difference (publicMethodKeysOf projectAsm.<span class="hljs-title">MainModule</span>) (publicMethodKeysOf hostAsm.<span class="hljs-title">MainModule</span>)
<a id="L322"></a><span class="ln"> 322</span>      <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Set</span>.empty
<a id="L323"></a><span class="ln"> 323</span>  
<a id="L324"></a><span class="ln"> 324</span>    <span class="hljs-comment">/// Pure over injected bytes and the exact set of FSharp.Core members to redirect: rewrite ONLY the call</span>
<a id="L325"></a><span class="ln"> 325</span>    <span class="hljs-comment">/// sites (`call`/`callvirt`/`newobj`/generic-instantiated-call instructions) whose target method both</span>
<a id="L326"></a><span class="ln"> 326</span>    <span class="hljs-comment">/// (a) is declared on a type scoped to &quot;FSharp.Core&quot; and (b) matches one of `missingFromHost`&#39;s</span>
<a id="L327"></a><span class="ln"> 327</span>    <span class="hljs-comment">/// signatures — to `RewrittenName` instead, stripping cross-module inlining data for every touched</span>
<a id="L328"></a><span class="ln"> 328</span>    <span class="hljs-comment">/// assembly (see the module doc comment for why). `None` when the assembly has no FSharp.Core reference,</span>
<a id="L329"></a><span class="ln"> 329</span>    <span class="hljs-comment">/// or has one but no call site actually needs redirecting — most referenced assemblies in a typical -r:</span>
<a id="L330"></a><span class="ln"> 330</span>    <span class="hljs-comment">/// list are in one of those two buckets, and are left completely untouched.</span>
<a id="L331"></a><span class="ln"> 331</span>    <span class="hljs-comment">///</span>
<a id="L332"></a><span class="ln"> 332</span>    <span class="hljs-comment">/// Everything else — every OTHER FSharp.Core call (including ones a THIRD PARTY like Expecto also makes</span>
<a id="L333"></a><span class="ln"> 333</span>    <span class="hljs-comment">/// against its own FSharp.Core-typed parameters, and every closure/type the project&#39;s own code derives</span>
<a id="L334"></a><span class="ln"> 334</span>    <span class="hljs-comment">/// from FSharp.Core types) — is left byte-for-byte untouched, so it keeps resolving to whatever single</span>
<a id="L335"></a><span class="ln"> 335</span>    <span class="hljs-comment">/// ambient FSharp.Core the process already has loaded, exactly as it always has.</span>
<a id="L336"></a><span class="ln"> 336</span>    <span class="hljs-comment">///</span>
<a id="L337"></a><span class="ln"> 337</span>    <span class="hljs-comment">/// A blanket rewrite (retarget the WHOLE &quot;FSharp.Core&quot; `AssemblyNameReference`, unconditionally,</span>
<a id="L338"></a><span class="ln"> 338</span>    <span class="hljs-comment">/// regardless of which members are actually missing) was tried first and reverted: Cecil dedups</span>
<a id="L339"></a><span class="ln"> 339</span>    <span class="hljs-comment">/// `TypeReference`s by (namespace, name, scope), so ONE shared TypeRef row for e.g.</span>
<a id="L340"></a><span class="ln"> 340</span>    <span class="hljs-comment">/// `FSharpFunc\`2&lt;unit,unit&gt;` is used BOTH as the base type of a project-compiled closure AND as a</span>
<a id="L341"></a><span class="ln"> 341</span>    <span class="hljs-comment">/// parameter type in the signature Cecil emits for a CALL INTO A THIRD PARTY (e.g. Expecto&#39;s</span>
<a id="L342"></a><span class="ln"> 342</span>    <span class="hljs-comment">/// `TestCaseBuilder.Run(FSharpFunc&lt;unit,unit&gt;)`) that also happens to take that type. Renaming the shared</span>
<a id="L343"></a><span class="ln"> 343</span>    <span class="hljs-comment">/// reference retargets BOTH uses at once — fine for the project&#39;s own calls into FSharp.Core&#39;s own API</span>
<a id="L344"></a><span class="ln"> 344</span>    <span class="hljs-comment">/// (the whole point), but it also silently retargets the signature of every call into a completely</span>
<a id="L345"></a><span class="ln"> 345</span>    <span class="hljs-comment">/// unrelated third party, which still expects the unrenamed identity. Live-verified: rewriting</span>
<a id="L346"></a><span class="ln"> 346</span>    <span class="hljs-comment">/// everything turned `test &quot;...&quot; { ... }` calls in an Expecto-based project&#39;s compiled code into</span>
<a id="L347"></a><span class="ln"> 347</span>    <span class="hljs-comment">/// `MissingMethodException: TestCaseBuilder.Run(FSharpFunc&lt;Unit,Unit&gt;)` — the SAME failure class #141</span>
<a id="L348"></a><span class="ln"> 348</span>    <span class="hljs-comment">/// itself reports, just moved to a different boundary — and live-testing discovery, which must actually</span>
<a id="L349"></a><span class="ln"> 349</span>    <span class="hljs-comment">/// INVOKE a project&#39;s `[&lt;Tests&gt;]` value to enumerate it, reported the assembly as having zero tests</span>
<a id="L350"></a><span class="ln"> 350</span>    <span class="hljs-comment">/// instead of surfacing that exception. Scoping the rewrite to only the specific missing members makes</span>
<a id="L351"></a><span class="ln"> 351</span>    <span class="hljs-comment">/// every call into anything else, including any third party, provably untouched.</span>
<a id="L352"></a><span class="ln"> 352</span>    <span class="hljs-keyword">let</span> rewriteReferenceWith
<a id="L353"></a><span class="ln"> 353</span>        (readAssembly<span class="hljs-symbol">:</span> byte[] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">AssemblyDefinition</span>)
<a id="L354"></a><span class="ln"> 354</span>        (missingFromHost<span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span>)
<a id="L355"></a><span class="ln"> 355</span>        (dllBytes<span class="hljs-symbol">:</span> byte[])
<a id="L356"></a><span class="ln"> 356</span>        <span class="hljs-symbol">:</span> byte[] option <span class="hljs-symbol">=</span>
<a id="L357"></a><span class="ln"> 357</span>      <span class="hljs-keyword">use</span> assembly <span class="hljs-symbol">=</span> readAssembly dllBytes
<a id="L358"></a><span class="ln"> 358</span>      <span class="hljs-keyword">let</span> modul <span class="hljs-symbol">=</span> assembly.<span class="hljs-title">MainModule</span>
<a id="L359"></a><span class="ln"> 359</span>      <span class="hljs-keyword">let</span> original <span class="hljs-symbol">=</span>
<a id="L360"></a><span class="ln"> 360</span>        modul.<span class="hljs-title">AssemblyReferences</span>
<a id="L361"></a><span class="ln"> 361</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.tryFind (<span class="hljs-keyword">fun</span> r <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">String</span>.<span class="hljs-title">Equals</span>(r.<span class="hljs-title">Name</span>, <span class="hljs-string">&quot;FSharp.Core&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>))
<a id="L362"></a><span class="ln"> 362</span>      <span class="hljs-keyword">match</span> original <span class="hljs-keyword">with</span>
<a id="L363"></a><span class="ln"> 363</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L364"></a><span class="ln"> 364</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-keyword">when</span> <span class="hljs-title">Set</span>.isEmpty missingFromHost <span class="hljs-symbol">-&gt;</span>
<a id="L365"></a><span class="ln"> 365</span>        <span class="hljs-title">None</span> <span class="hljs-comment">// nothing the project has that the host lacks — no call site could possibly need redirecting</span>
<a id="L366"></a><span class="ln"> 366</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> original <span class="hljs-symbol">-&gt;</span>
<a id="L367"></a><span class="ln"> 367</span>        <span class="hljs-keyword">let</span> renamed <span class="hljs-symbol">=</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">AssemblyNameReference</span>(<span class="hljs-title">RewrittenName</span>, original.<span class="hljs-title">Version</span>)
<a id="L368"></a><span class="ln"> 368</span>        renamed.<span class="hljs-title">PublicKeyToken</span> <span class="hljs-symbol">&lt;-</span> original.<span class="hljs-title">PublicKeyToken</span>
<a id="L369"></a><span class="ln"> 369</span>        renamed.<span class="hljs-title">Culture</span> <span class="hljs-symbol">&lt;-</span> original.<span class="hljs-title">Culture</span>
<a id="L370"></a><span class="ln"> 370</span>  
<a id="L371"></a><span class="ln"> 371</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> retarget (tr<span class="hljs-symbol">:</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">TypeReference</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">TypeReference</span> <span class="hljs-symbol">=</span>
<a id="L372"></a><span class="ln"> 372</span>          <span class="hljs-keyword">match</span> tr <span class="hljs-keyword">with</span>
<a id="L373"></a><span class="ln"> 373</span>          <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">null</span>
<a id="L374"></a><span class="ln"> 374</span>          <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">GenericInstanceType</span> <span class="hljs-keyword">as</span> git <span class="hljs-symbol">-&gt;</span>
<a id="L375"></a><span class="ln"> 375</span>            <span class="hljs-keyword">let</span> git2 <span class="hljs-symbol">=</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">GenericInstanceType</span>(retarget git.<span class="hljs-title">ElementType</span>)
<a id="L376"></a><span class="ln"> 376</span>            <span class="hljs-keyword">for</span> a <span class="hljs-keyword">in</span> git.<span class="hljs-title">GenericArguments</span> <span class="hljs-keyword">do</span>
<a id="L377"></a><span class="ln"> 377</span>              git2.<span class="hljs-title">GenericArguments</span>.<span class="hljs-title">Add</span>(retarget a)
<a id="L378"></a><span class="ln"> 378</span>            git2 <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">TypeReference</span>
<a id="L379"></a><span class="ln"> 379</span>          <span class="hljs-symbol">|</span> tr <span class="hljs-keyword">when</span> obj.<span class="hljs-title">ReferenceEquals</span>(tr.<span class="hljs-title">Scope</span>, original <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">IMetadataScope</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L380"></a><span class="ln"> 380</span>            <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">TypeReference</span>(tr.<span class="hljs-title">Namespace</span>, tr.<span class="hljs-title">Name</span>, modul, renamed <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">IMetadataScope</span>, tr.<span class="hljs-title">IsValueType</span>)
<a id="L381"></a><span class="ln"> 381</span>          <span class="hljs-symbol">|</span> tr <span class="hljs-symbol">-&gt;</span> tr
<a id="L382"></a><span class="ln"> 382</span>  
<a id="L383"></a><span class="ln"> 383</span>        <span class="hljs-keyword">let</span> scopesToOriginal (tr<span class="hljs-symbol">:</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">TypeReference</span>) <span class="hljs-symbol">=</span>
<a id="L384"></a><span class="ln"> 384</span>          <span class="hljs-keyword">match</span> tr <span class="hljs-keyword">with</span>
<a id="L385"></a><span class="ln"> 385</span>          <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L386"></a><span class="ln"> 386</span>          <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">GenericInstanceType</span> <span class="hljs-keyword">as</span> git <span class="hljs-symbol">-&gt;</span>
<a id="L387"></a><span class="ln"> 387</span>            obj.<span class="hljs-title">ReferenceEquals</span>(git.<span class="hljs-title">ElementType</span>.<span class="hljs-title">Scope</span>, original <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">IMetadataScope</span>)
<a id="L388"></a><span class="ln"> 388</span>          <span class="hljs-symbol">|</span> tr <span class="hljs-symbol">-&gt;</span> obj.<span class="hljs-title">ReferenceEquals</span>(tr.<span class="hljs-title">Scope</span>, original <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">IMetadataScope</span>)
<a id="L389"></a><span class="ln"> 389</span>  
<a id="L390"></a><span class="ln"> 390</span>        <span class="hljs-keyword">let</span> keyOf (mr<span class="hljs-symbol">:</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">MethodReference</span>) <span class="hljs-symbol">=</span>
<a id="L391"></a><span class="ln"> 391</span>          methodKey
<a id="L392"></a><span class="ln"> 392</span>            mr.<span class="hljs-title">DeclaringType</span>.<span class="hljs-title">FullName</span>
<a id="L393"></a><span class="ln"> 393</span>            mr.<span class="hljs-title">Name</span>
<a id="L394"></a><span class="ln"> 394</span>            (mr.<span class="hljs-title">Parameters</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> normalizeTypeName p.<span class="hljs-title">ParameterType</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.ofSeq)
<a id="L395"></a><span class="ln"> 395</span>  
<a id="L396"></a><span class="ln"> 396</span>        <span class="hljs-comment">// Retargets an ordinary (non-generic-instantiated) MethodReference&#39;s declaring type + signature, IF</span>
<a id="L397"></a><span class="ln"> 397</span>        <span class="hljs-comment">// it both scopes to FSharp.Core and names one of the missing members. Returns whether it touched</span>
<a id="L398"></a><span class="ln"> 398</span>        <span class="hljs-comment">// anything so the GenericInstanceMethod case below can share the one rule — Cecil throws</span>
<a id="L399"></a><span class="ln"> 399</span>        <span class="hljs-comment">// InvalidOperationException if DeclaringType/ReturnType/Parameters are set directly on a</span>
<a id="L400"></a><span class="ln"> 400</span>        <span class="hljs-comment">// MethodSpecification, so a generic call&#39;s ElementMethod (an ordinary MethodReference) is what</span>
<a id="L401"></a><span class="ln"> 401</span>        <span class="hljs-comment">// actually needs retargeting.</span>
<a id="L402"></a><span class="ln"> 402</span>        <span class="hljs-keyword">let</span> retargetIfMissing (mr<span class="hljs-symbol">:</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">MethodReference</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L403"></a><span class="ln"> 403</span>          <span class="hljs-keyword">match</span> scopesToOriginal mr.<span class="hljs-title">DeclaringType</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">Set</span>.contains (keyOf mr) missingFromHost <span class="hljs-keyword">with</span>
<a id="L404"></a><span class="ln"> 404</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L405"></a><span class="ln"> 405</span>            mr.<span class="hljs-title">DeclaringType</span> <span class="hljs-symbol">&lt;-</span> retarget mr.<span class="hljs-title">DeclaringType</span>
<a id="L406"></a><span class="ln"> 406</span>            mr.<span class="hljs-title">ReturnType</span> <span class="hljs-symbol">&lt;-</span> retarget mr.<span class="hljs-title">ReturnType</span>
<a id="L407"></a><span class="ln"> 407</span>            <span class="hljs-keyword">for</span> p <span class="hljs-keyword">in</span> mr.<span class="hljs-title">Parameters</span> <span class="hljs-keyword">do</span>
<a id="L408"></a><span class="ln"> 408</span>              p.<span class="hljs-title">ParameterType</span> <span class="hljs-symbol">&lt;-</span> retarget p.<span class="hljs-title">ParameterType</span>
<a id="L409"></a><span class="ln"> 409</span>            <span class="hljs-literal">true</span>
<a id="L410"></a><span class="ln"> 410</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L411"></a><span class="ln"> 411</span>  
<a id="L412"></a><span class="ln"> 412</span>        <span class="hljs-comment">// `modul.Types` lists TOP-LEVEL types only — Cecil does not recurse into `NestedTypes` on its own.</span>
<a id="L413"></a><span class="ln"> 413</span>        <span class="hljs-comment">// Live-verified this is where the actual bug was: `task { use r = ... }`&#39;s `TaskBuilderBase.Using`</span>
<a id="L414"></a><span class="ln"> 414</span>        <span class="hljs-comment">// call does not live on `Repro`&#39;s own top-level methods at all — it lives on the `Invoke` method of</span>
<a id="L415"></a><span class="ln"> 415</span>        <span class="hljs-comment">// a compiler-generated closure class NESTED inside `Repro` (F#&#39;s resumable-code desugaring puts each</span>
<a id="L416"></a><span class="ln"> 416</span>        <span class="hljs-comment">// `Delay`/`Using`/continuation step in its own nested &quot;Pipe #N input at line L&quot; class). A walk over</span>
<a id="L417"></a><span class="ln"> 417</span>        <span class="hljs-comment">// `modul.Types` alone finds zero FSharp.Core call sites for this exact shape and silently returns</span>
<a id="L418"></a><span class="ln"> 418</span>        <span class="hljs-comment">// `None` — reproducing #141&#39;s own bug, which is exactly what the narrower rewrite regressed to</span>
<a id="L419"></a><span class="ln"> 419</span>        <span class="hljs-comment">// before this fix.</span>
<a id="L420"></a><span class="ln"> 420</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> allTypes (t<span class="hljs-symbol">:</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">TypeDefinition</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">TypeDefinition</span> seq <span class="hljs-symbol">=</span>
<a id="L421"></a><span class="ln"> 421</span>          seq {
<a id="L422"></a><span class="ln"> 422</span>            <span class="hljs-keyword">yield</span> t
<a id="L423"></a><span class="ln"> 423</span>            <span class="hljs-keyword">for</span> nested <span class="hljs-keyword">in</span> t.<span class="hljs-title">NestedTypes</span> <span class="hljs-keyword">do</span>
<a id="L424"></a><span class="ln"> 424</span>              <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> allTypes nested
<a id="L425"></a><span class="ln"> 425</span>          }
<a id="L426"></a><span class="ln"> 426</span>  
<a id="L427"></a><span class="ln"> 427</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> touchedAny <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L428"></a><span class="ln"> 428</span>        <span class="hljs-keyword">for</span> t <span class="hljs-keyword">in</span> modul.<span class="hljs-title">Types</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.collect allTypes <span class="hljs-keyword">do</span>
<a id="L429"></a><span class="ln"> 429</span>          <span class="hljs-keyword">for</span> m <span class="hljs-keyword">in</span> t.<span class="hljs-title">Methods</span> <span class="hljs-keyword">do</span>
<a id="L430"></a><span class="ln"> 430</span>            <span class="hljs-keyword">match</span> m.<span class="hljs-title">HasBody</span> <span class="hljs-keyword">with</span>
<a id="L431"></a><span class="ln"> 431</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L432"></a><span class="ln"> 432</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L433"></a><span class="ln"> 433</span>              <span class="hljs-keyword">for</span> instr <span class="hljs-keyword">in</span> m.<span class="hljs-title">Body</span>.<span class="hljs-title">Instructions</span> <span class="hljs-keyword">do</span>
<a id="L434"></a><span class="ln"> 434</span>                <span class="hljs-keyword">match</span> instr.<span class="hljs-title">Operand</span> <span class="hljs-keyword">with</span>
<a id="L435"></a><span class="ln"> 435</span>                <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">GenericInstanceMethod</span> <span class="hljs-keyword">as</span> gim <span class="hljs-symbol">-&gt;</span>
<a id="L436"></a><span class="ln"> 436</span>                  <span class="hljs-keyword">match</span> retargetIfMissing gim.<span class="hljs-title">ElementMethod</span> <span class="hljs-keyword">with</span>
<a id="L437"></a><span class="ln"> 437</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> touchedAny <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L438"></a><span class="ln"> 438</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L439"></a><span class="ln"> 439</span>                <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">MethodReference</span> <span class="hljs-keyword">as</span> mr <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> (mr <span class="hljs-symbol">:?</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">MethodDefinition</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L440"></a><span class="ln"> 440</span>                  <span class="hljs-keyword">match</span> retargetIfMissing mr <span class="hljs-keyword">with</span>
<a id="L441"></a><span class="ln"> 441</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> touchedAny <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L442"></a><span class="ln"> 442</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L443"></a><span class="ln"> 443</span>                <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L444"></a><span class="ln"> 444</span>  
<a id="L445"></a><span class="ln"> 445</span>        <span class="hljs-keyword">match</span> touchedAny <span class="hljs-keyword">with</span>
<a id="L446"></a><span class="ln"> 446</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span> <span class="hljs-comment">// every candidate call site already matches what the host has — nothing to rewrite</span>
<a id="L447"></a><span class="ln"> 447</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L448"></a><span class="ln"> 448</span>          modul.<span class="hljs-title">AssemblyReferences</span>.<span class="hljs-title">Add</span>(renamed)
<a id="L449"></a><span class="ln"> 449</span>          modul.<span class="hljs-title">Resources</span>
<a id="L450"></a><span class="ln"> 450</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.filter (<span class="hljs-keyword">fun</span> res <span class="hljs-symbol">-&gt;</span> optimizationResourcePrefixes <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">fun</span> prefix <span class="hljs-symbol">-&gt;</span> res.<span class="hljs-title">Name</span>.<span class="hljs-title">StartsWith</span>(prefix, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>)))
<a id="L451"></a><span class="ln"> 451</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.toList <span class="hljs-comment">// materialize before mutating the collection we&#39;re iterating</span>
<a id="L452"></a><span class="ln"> 452</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> res <span class="hljs-symbol">-&gt;</span> modul.<span class="hljs-title">Resources</span>.<span class="hljs-title">Remove</span> res <span class="hljs-symbol">|&gt;</span> ignore)
<a id="L453"></a><span class="ln"> 453</span>          <span class="hljs-keyword">use</span> output <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>()
<a id="L454"></a><span class="ln"> 454</span>          assembly.<span class="hljs-title">Write</span> output
<a id="L455"></a><span class="ln"> 455</span>          <span class="hljs-title">Some</span>(output.<span class="hljs-title">ToArray</span>())
<a id="L456"></a><span class="ln"> 456</span>  
<a id="L457"></a><span class="ln"> 457</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> readAssemblyFromBytes (bytes<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">:</span> <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">AssemblyDefinition</span> <span class="hljs-symbol">=</span>
<a id="L458"></a><span class="ln"> 458</span>      <span class="hljs-title">Mono</span>.<span class="hljs-title">Cecil</span>.<span class="hljs-title">AssemblyDefinition</span>.<span class="hljs-title">ReadAssembly</span>(<span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>(bytes))
<a id="L459"></a><span class="ln"> 459</span>  
<a id="L460"></a><span class="ln"> 460</span>    <span class="hljs-comment">/// What rewriting one assembly&#39;s FSharp.Core reference came to.</span>
<a id="L461"></a><span class="ln"> 461</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L462"></a><span class="ln"> 462</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">RewriteResult</span> <span class="hljs-symbol">=</span>
<a id="L463"></a><span class="ln"> 463</span>      <span class="hljs-comment">/// The bytes with the missing members&#39; call sites redirected.</span>
<a id="L464"></a><span class="ln"> 464</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Rewritten</span> <span class="hljs-keyword">of</span> bytes<span class="hljs-symbol">:</span> byte[]
<a id="L465"></a><span class="ln"> 465</span>      <span class="hljs-comment">/// No FSharp.Core reference, or nothing in `missingFromHost` is actually called: no file to write.</span>
<a id="L466"></a><span class="ln"> 466</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NothingToRewrite</span>
<a id="L467"></a><span class="ln"> 467</span>      <span class="hljs-comment">/// The rewrite threw. The assembly keeps resolving against the host&#39;s FSharp.Core, so a call to a</span>
<a id="L468"></a><span class="ln"> 468</span>      <span class="hljs-comment">/// member only the project&#39;s build has will throw MissingMethodException. The reader must be told.</span>
<a id="L469"></a><span class="ln"> 469</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Failed</span> <span class="hljs-keyword">of</span> detail<span class="hljs-symbol">:</span> string
<a id="L470"></a><span class="ln"> 470</span>  
<a id="L471"></a><span class="ln"> 471</span>    <span class="hljs-comment">/// Rewrite one on-disk assembly&#39;s FSharp.Core reference, IO and all. Never a session-killing exception;</span>
<a id="L472"></a><span class="ln"> 472</span>    <span class="hljs-comment">/// a failure is a value the caller reports (see ProjectLoading.HostConcern.FSharpCoreRewriteFailed).</span>
<a id="L473"></a><span class="ln"> 473</span>    <span class="hljs-keyword">let</span> rewriteFileReference (missingFromHost<span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span>) (dllPath<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">RewriteResult</span> <span class="hljs-symbol">=</span>
<a id="L474"></a><span class="ln"> 474</span>      <span class="hljs-keyword">try</span>
<a id="L475"></a><span class="ln"> 475</span>        <span class="hljs-keyword">match</span> rewriteReferenceWith readAssemblyFromBytes missingFromHost (<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllBytes</span> dllPath) <span class="hljs-keyword">with</span>
<a id="L476"></a><span class="ln"> 476</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> bytes <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">RewriteResult</span>.<span class="hljs-title">Rewritten</span> bytes
<a id="L477"></a><span class="ln"> 477</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">RewriteResult</span>.<span class="hljs-title">NothingToRewrite</span>
<a id="L478"></a><span class="ln"> 478</span>      <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">RewriteResult</span>.<span class="hljs-title">Failed</span> ex.<span class="hljs-title">Message</span>
<a id="L479"></a><span class="ln"> 479</span>  
<a id="L480"></a><span class="ln"> 480</span>  <span class="hljs-comment">/// #141, the REAL fix: rewrite a shadow-copied project assembly&#39;s FSharp.Core reference IN PLACE — the</span>
<a id="L481"></a><span class="ln"> 481</span>  <span class="hljs-comment">/// SAME file every downstream step (namespace scanning, IL coverage instrumentation, FSI&#39;s own `-r:`</span>
<a id="L482"></a><span class="ln"> 482</span>  <span class="hljs-comment">/// loading) already reads from, not a new copy at a new path. `ActorCreation.createActorImmediate` calls</span>
<a id="L483"></a><span class="ln"> 483</span>  <span class="hljs-comment">/// this immediately after `ShadowCopy.shadowCopySolution`, before anything else touches</span>
<a id="L484"></a><span class="ln"> 484</span>  <span class="hljs-comment">/// `sln.Projects[i].TargetPath` — earlier than `IsolatedFsiSession.start` even runs, let alone finishes,</span>
<a id="L485"></a><span class="ln"> 485</span>  <span class="hljs-comment">/// which is exactly why the `fsiArgs`-string-level rewrite this module used to attempt there never took:</span>
<a id="L486"></a><span class="ln"> 486</span>  <span class="hljs-comment">/// whatever reads `sln.Projects` first (proven live to be namespace scanning or coverage instrumentation,</span>
<a id="L487"></a><span class="ln"> 487</span>  <span class="hljs-comment">/// not FSI&#39;s own loader) always wins the race and re-derives the loaded bytes from the project&#39;s original,</span>
<a id="L488"></a><span class="ln"> 488</span>  <span class="hljs-comment">/// un-rewritten build output. There is only ever ONE physical file for each project assembly; making it</span>
<a id="L489"></a><span class="ln"> 489</span>  <span class="hljs-comment">/// correct before anything reads it removes the race instead of trying to out-run it.</span>
<a id="L490"></a><span class="ln"> 490</span>  <span class="hljs-comment">///</span>
<a id="L491"></a><span class="ln"> 491</span>  <span class="hljs-comment">/// `hostFSharpCore` is the FSharp.Core the host process will actually run on: its own copy, or the</span>
<a id="L492"></a><span class="ln"> 492</span>  <span class="hljs-comment">/// project&#39;s when a project pins a newer one and `HostAdaptation` loads it into the host at launch (then a</span>
<a id="L493"></a><span class="ln"> 493</span>  <span class="hljs-comment">/// project whose FSharp.Core IS that file has no mismatch, and nothing is rewritten for it).</span>
<a id="L494"></a><span class="ln"> 494</span>  <span class="hljs-comment">///</span>
<a id="L495"></a><span class="ln"> 495</span>  <span class="hljs-comment">/// Returns the shadow directory a `--lib:` entry must be added for (only when a rewrite actually happened</span>
<a id="L496"></a><span class="ln"> 496</span>  <span class="hljs-comment">/// — the renamed FSharp.Core needs to be on FSI&#39;s search path for the CLR to resolve it at runtime), so the</span>
<a id="L497"></a><span class="ln"> 497</span>  <span class="hljs-comment">/// caller can fold it into `sln.LibPaths` before `solutionToFsiArgs` ever runs, and every rewrite that did</span>
<a id="L498"></a><span class="ln"> 498</span>  <span class="hljs-comment">/// NOT work, as a concern on the project it is about: a rewrite that fails leaves the project running</span>
<a id="L499"></a><span class="ln"> 499</span>  <span class="hljs-comment">/// against the host&#39;s FSharp.Core, and the session has to say so.</span>
<a id="L500"></a><span class="ln"> 500</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FSharpCoreRewrites</span> <span class="hljs-symbol">=</span>
<a id="L501"></a><span class="ln"> 501</span>    { <span class="hljs-title">LibDir</span><span class="hljs-symbol">:</span> string option
<a id="L502"></a><span class="ln"> 502</span>      <span class="hljs-title">Concerns</span><span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> <span class="hljs-title">ProjectLoading</span>.<span class="hljs-title">HostConcern</span>) list }
<a id="L503"></a><span class="ln"> 503</span>  
<a id="L504"></a><span class="ln"> 504</span>  <span class="hljs-keyword">let</span> rewriteProjectFSharpCoreReferences
<a id="L505"></a><span class="ln"> 505</span>      (logger<span class="hljs-symbol">:</span> <span class="hljs-title">ILogger</span>)
<a id="L506"></a><span class="ln"> 506</span>      (hostFSharpCore<span class="hljs-symbol">:</span> string)
<a id="L507"></a><span class="ln"> 507</span>      (sln<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ProjectLoading</span>.<span class="hljs-title">Solution</span>)
<a id="L508"></a><span class="ln"> 508</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">FSharpCoreRewrites</span> <span class="hljs-symbol">=</span>
<a id="L509"></a><span class="ln"> 509</span>    <span class="hljs-keyword">let</span> projectFSharpCoreOf (po<span class="hljs-symbol">:</span> <span class="hljs-title">Ionide</span>.<span class="hljs-title">ProjInfo</span>.<span class="hljs-title">Types</span>.<span class="hljs-title">ProjectOptions</span>) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L510"></a><span class="ln"> 510</span>      po.<span class="hljs-title">PackageReferences</span>
<a id="L511"></a><span class="ln"> 511</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> pr <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">String</span>.<span class="hljs-title">Equals</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">GetFileNameWithoutExtension</span>(pr.<span class="hljs-title">FullPath</span><span class="hljs-symbol">:</span> string), <span class="hljs-string">&quot;FSharp.Core&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>))
<a id="L512"></a><span class="ln"> 512</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> pr <span class="hljs-symbol">-&gt;</span> pr.<span class="hljs-title">FullPath</span>)
<a id="L513"></a><span class="ln"> 513</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> fixedShadowDir <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L514"></a><span class="ln"> 514</span>    <span class="hljs-keyword">let</span> concerns <span class="hljs-symbol">=</span> <span class="hljs-title">ResizeArray</span><span class="hljs-symbol">&lt;</span>string <span class="hljs-symbol">*</span> <span class="hljs-title">ProjectLoading</span>.<span class="hljs-title">HostConcern</span><span class="hljs-symbol">&gt;</span>()
<a id="L515"></a><span class="ln"> 515</span>    <span class="hljs-keyword">let</span> failed (po<span class="hljs-symbol">:</span> <span class="hljs-title">Ionide</span>.<span class="hljs-title">ProjInfo</span>.<span class="hljs-title">Types</span>.<span class="hljs-title">ProjectOptions</span>) (detail<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L516"></a><span class="ln"> 516</span>      <span class="hljs-keyword">let</span> assembly <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span>(po.<span class="hljs-title">TargetPath</span><span class="hljs-symbol">:</span> string)
<a id="L517"></a><span class="ln"> 517</span>      logger.<span class="hljs-title">LogWarning</span>(
<a id="L518"></a><span class="ln"> 518</span>        sprintf <span class="hljs-string">&quot;  Could not rewrite %s&#39;s FSharp.Core reference (%s) — it runs against the host&#39;s FSharp.Core&quot;</span> assembly detail)
<a id="L519"></a><span class="ln"> 519</span>      concerns.<span class="hljs-title">Add</span>(po.<span class="hljs-title">ProjectFileName</span>, <span class="hljs-title">ProjectLoading</span>.<span class="hljs-title">HostConcern</span>.<span class="hljs-title">FSharpCoreRewriteFailed</span>(assembly, detail))
<a id="L520"></a><span class="ln"> 520</span>    <span class="hljs-keyword">for</span> po <span class="hljs-keyword">in</span> sln.<span class="hljs-title">Projects</span> <span class="hljs-keyword">do</span>
<a id="L521"></a><span class="ln"> 521</span>      <span class="hljs-keyword">match</span> projectFSharpCoreOf po <span class="hljs-keyword">with</span>
<a id="L522"></a><span class="ln"> 522</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L523"></a><span class="ln"> 523</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> projectFSharpCore <span class="hljs-symbol">-&gt;</span>
<a id="L524"></a><span class="ln"> 524</span>        <span class="hljs-keyword">match</span> detectFSharpCoreMismatchWith fileLengthOrNone hostFSharpCore projectFSharpCore <span class="hljs-keyword">with</span>
<a id="L525"></a><span class="ln"> 525</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L526"></a><span class="ln"> 526</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> mismatch <span class="hljs-symbol">-&gt;</span>
<a id="L527"></a><span class="ln"> 527</span>          <span class="hljs-keyword">try</span>
<a id="L528"></a><span class="ln"> 528</span>            <span class="hljs-comment">// A file-size difference is only PROOF that the two builds differ, not proof any of that</span>
<a id="L529"></a><span class="ln"> 529</span>            <span class="hljs-comment">// difference is a member the PROJECT&#39;S code actually calls — most differences between two</span>
<a id="L530"></a><span class="ln"> 530</span>            <span class="hljs-comment">// &quot;same version, different build&quot; FSharp.Core copies are irrelevant. Only the members the</span>
<a id="L531"></a><span class="ln"> 531</span>            <span class="hljs-comment">// project&#39;s build has that the host&#39;s LACKS are candidates for redirecting; see</span>
<a id="L532"></a><span class="ln"> 532</span>            <span class="hljs-comment">// `ProjectFSharpCoreIdentity.rewriteReferenceWith`&#39;s own doc comment for why redirecting</span>
<a id="L533"></a><span class="ln"> 533</span>            <span class="hljs-comment">// anything wider than that breaks calls into third parties (Expecto and friends).</span>
<a id="L534"></a><span class="ln"> 534</span>            <span class="hljs-keyword">let</span> missing <span class="hljs-symbol">=</span> <span class="hljs-title">ProjectFSharpCoreIdentity</span>.missingMethodKeys mismatch
<a id="L535"></a><span class="ln"> 535</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">ProjectFSharpCoreIdentity</span>.rewriteFileReference missing po.<span class="hljs-title">TargetPath</span> <span class="hljs-keyword">with</span>
<a id="L536"></a><span class="ln"> 536</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ProjectFSharpCoreIdentity</span>.<span class="hljs-title">RewriteResult</span>.<span class="hljs-title">NothingToRewrite</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L537"></a><span class="ln"> 537</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ProjectFSharpCoreIdentity</span>.<span class="hljs-title">RewriteResult</span>.<span class="hljs-title">Failed</span> detail <span class="hljs-symbol">-&gt;</span> failed po detail
<a id="L538"></a><span class="ln"> 538</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ProjectFSharpCoreIdentity</span>.<span class="hljs-title">RewriteResult</span>.<span class="hljs-title">Rewritten</span> rewrittenBytes <span class="hljs-symbol">-&gt;</span>
<a id="L539"></a><span class="ln"> 539</span>              <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllBytes</span>(po.<span class="hljs-title">TargetPath</span>, rewrittenBytes)
<a id="L540"></a><span class="ln"> 540</span>              <span class="hljs-keyword">let</span> shadowDir <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span>(po.<span class="hljs-title">TargetPath</span><span class="hljs-symbol">:</span> string)
<a id="L541"></a><span class="ln"> 541</span>              <span class="hljs-keyword">let</span> renamedPath <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(shadowDir, <span class="hljs-title">ProjectFSharpCoreIdentity</span>.<span class="hljs-title">RewrittenName</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.dll&quot;</span>)
<a id="L542"></a><span class="ln"> 542</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> renamedPath <span class="hljs-keyword">with</span>
<a id="L543"></a><span class="ln"> 543</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L544"></a><span class="ln"> 544</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L545"></a><span class="ln"> 545</span>                <span class="hljs-keyword">let</span> renamedBytes <span class="hljs-symbol">=</span> renameAssembly <span class="hljs-title">ProjectFSharpCoreIdentity</span>.<span class="hljs-title">RewrittenName</span> (<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllBytes</span> mismatch.<span class="hljs-title">ProjectCopy</span>)
<a id="L546"></a><span class="ln"> 546</span>                <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllBytes</span>(renamedPath, renamedBytes)
<a id="L547"></a><span class="ln"> 547</span>              fixedShadowDir <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Some</span> shadowDir
<a id="L548"></a><span class="ln"> 548</span>              logger.<span class="hljs-title">LogWarning</span>(
<a id="L549"></a><span class="ln"> 549</span>                sprintf
<a id="L550"></a><span class="ln"> 550</span>                  <span class="hljs-string">&quot;  Rewrote %s&#39;s FSharp.Core reference to its own identity in place for %d member(s) the host&#39;s build lacks (host: %s, %d bytes; project: %s, %d bytes)&quot;</span>
<a id="L551"></a><span class="ln"> 551</span>                  (<span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span>(po.<span class="hljs-title">TargetPath</span><span class="hljs-symbol">:</span> string))
<a id="L552"></a><span class="ln"> 552</span>                  (<span class="hljs-title">Set</span>.count missing)
<a id="L553"></a><span class="ln"> 553</span>                  mismatch.<span class="hljs-title">HostCopy</span>
<a id="L554"></a><span class="ln"> 554</span>                  mismatch.<span class="hljs-title">HostSizeBytes</span>
<a id="L555"></a><span class="ln"> 555</span>                  mismatch.<span class="hljs-title">ProjectCopy</span>
<a id="L556"></a><span class="ln"> 556</span>                  mismatch.<span class="hljs-title">ProjectSizeBytes</span>
<a id="L557"></a><span class="ln"> 557</span>              )
<a id="L558"></a><span class="ln"> 558</span>          <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span> failed po ex.<span class="hljs-title">Message</span>
<a id="L559"></a><span class="ln"> 559</span>    { <span class="hljs-title">LibDir</span> <span class="hljs-symbol">=</span> fixedShadowDir; <span class="hljs-title">Concerns</span> <span class="hljs-symbol">=</span> <span class="hljs-title">List</span>.ofSeq concerns }
<a id="L560"></a><span class="ln"> 560</span>  
<a id="L561"></a><span class="ln"> 561</span>  <span class="hljs-comment">/// Whether the host that will run a session could be resolved from the worker.</span>
<a id="L562"></a><span class="ln"> 562</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L563"></a><span class="ln"> 563</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">HostResolution</span> <span class="hljs-symbol">=</span>
<a id="L564"></a><span class="ln"> 564</span>    <span class="hljs-comment">/// The SDK or the host build failed. `start` reports why, in words; nothing here can be decided.</span>
<a id="L565"></a><span class="ln"> 565</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Unresolved</span>
<a id="L566"></a><span class="ln"> 566</span>    <span class="hljs-comment">/// The host is built; `fsharpCore` is the FSharp.Core it will run on: its own, or the project&#39;s when</span>
<a id="L567"></a><span class="ln"> 567</span>    <span class="hljs-comment">/// the plan loads that one in place of it.</span>
<a id="L568"></a><span class="ln"> 568</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Resolved</span> <span class="hljs-keyword">of</span> fsharpCore<span class="hljs-symbol">:</span> string
<a id="L569"></a><span class="ln"> 569</span>  
<a id="L570"></a><span class="ln"> 570</span>  <span class="hljs-comment">/// What the worker works out about the host from the evaluated projects and the host that will run</span>
<a id="L571"></a><span class="ln"> 571</span>  <span class="hljs-comment">/// them: which of the project&#39;s libraries go into the host in place of the host&#39;s, the reasons the</span>
<a id="L572"></a><span class="ln"> 572</span>  <span class="hljs-comment">/// session must not start, and what the session is told that does not stop it. Computed again at every</span>
<a id="L573"></a><span class="ln"> 573</span>  <span class="hljs-comment">/// (re)start from the projects as they are then, so a rebuild that changes a pin is seen.</span>
<a id="L574"></a><span class="ln"> 574</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">HostPlanning</span> <span class="hljs-symbol">=</span>
<a id="L575"></a><span class="ln"> 575</span>    { <span class="hljs-title">Plan</span><span class="hljs-symbol">:</span> <span class="hljs-title">HostAdaptation</span>.<span class="hljs-title">Plan</span>
<a id="L576"></a><span class="ln"> 576</span>      <span class="hljs-title">Refusals</span><span class="hljs-symbol">:</span> <span class="hljs-title">HostAdaptation</span>.<span class="hljs-title">Refusal</span> list
<a id="L577"></a><span class="ln"> 577</span>      <span class="hljs-title">Concerns</span><span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> <span class="hljs-title">ProjectLoading</span>.<span class="hljs-title">HostConcern</span>) list
<a id="L578"></a><span class="ln"> 578</span>      <span class="hljs-title">Host</span><span class="hljs-symbol">:</span> <span class="hljs-title">HostResolution</span> }
<a id="L579"></a><span class="ln"> 579</span>  
<a id="L580"></a><span class="ln"> 580</span>  <span class="hljs-comment">/// What happens to the project&#39;s files before the session reads them, and what that told the user.</span>
<a id="L581"></a><span class="ln"> 581</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">HostPreparation</span> <span class="hljs-symbol">=</span>
<a id="L582"></a><span class="ln"> 582</span>    { <span class="hljs-comment">/// Where the renamed FSharp.Core lives, when a rewrite happened (a `--lib:` entry).</span>
<a id="L583"></a><span class="ln"> 583</span>      <span class="hljs-title">ShadowLibDir</span><span class="hljs-symbol">:</span> string option
<a id="L584"></a><span class="ln"> 584</span>      <span class="hljs-title">Concerns</span><span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> <span class="hljs-title">ProjectLoading</span>.<span class="hljs-title">HostConcern</span>) list }
<a id="L585"></a><span class="ln"> 585</span>  
<a id="L586"></a><span class="ln"> 586</span>  <span class="hljs-comment">/// Nothing prepared: a bare session.</span>
<a id="L587"></a><span class="ln"> 587</span>  <span class="hljs-keyword">let</span> noPreparation <span class="hljs-symbol">:</span> <span class="hljs-title">HostPreparation</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">ShadowLibDir</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>; <span class="hljs-title">Concerns</span> <span class="hljs-symbol">=</span> [] }
<a id="L588"></a><span class="ln"> 588</span>  
<a id="L589"></a><span class="ln"> 589</span>  <span class="hljs-comment">/// `&lt;dotnet root&gt;/shared`, from the runtime this process runs on (the SDKs and runtimes live side by side).</span>
<a id="L590"></a><span class="ln"> 590</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> sharedFrameworksRoot () <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L591"></a><span class="ln"> 591</span>    <span class="hljs-keyword">let</span> runtimeDir <span class="hljs-symbol">=</span>
<a id="L592"></a><span class="ln"> 592</span>      <span class="hljs-title">System</span>.<span class="hljs-title">Runtime</span>.<span class="hljs-title">InteropServices</span>.<span class="hljs-title">RuntimeEnvironment</span>.<span class="hljs-title">GetRuntimeDirectory</span>().<span class="hljs-title">TrimEnd</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">DirectorySeparatorChar</span>)
<a id="L593"></a><span class="ln"> 593</span>    <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> runtimeDir)
<a id="L594"></a><span class="ln"> 594</span>  
<a id="L595"></a><span class="ln"> 595</span>  <span class="hljs-comment">/// The runtime major the host will actually run on: its SDK&#39;s, or the newest installed one when the</span>
<a id="L596"></a><span class="ln"> 596</span>  <span class="hljs-comment">/// project needs a newer runtime and the launch rolls forward.</span>
<a id="L597"></a><span class="ln"> 597</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> hostRuntimeMajor (hostMajor<span class="hljs-symbol">:</span> int) (choice<span class="hljs-symbol">:</span> <span class="hljs-title">RuntimeCompat</span>.<span class="hljs-title">RuntimeChoice</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L598"></a><span class="ln"> 598</span>    <span class="hljs-keyword">match</span> choice <span class="hljs-keyword">with</span>
<a id="L599"></a><span class="ln"> 599</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RuntimeCompat</span>.<span class="hljs-title">RollForward</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">RuntimeSelection</span>.installedRuntimeMajors () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold max hostMajor
<a id="L600"></a><span class="ln"> 600</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RuntimeCompat</span>.<span class="hljs-title">HostFits</span>
<a id="L601"></a><span class="ln"> 601</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RuntimeCompat</span>.<span class="hljs-title">RuntimeMissing</span> _
<a id="L602"></a><span class="ln"> 602</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RuntimeCompat</span>.<span class="hljs-title">Unknown</span> _ <span class="hljs-symbol">-&gt;</span> hostMajor
<a id="L603"></a><span class="ln"> 603</span>  
<a id="L604"></a><span class="ln"> 604</span>  <span class="hljs-comment">/// Resolves and builds the isolated host (the same `resolveSdk`/`ensureBuiltWith` calls `start` makes</span>
<a id="L605"></a><span class="ln"> 605</span>  <span class="hljs-comment">/// later; the host is content-addressed and cached, so this is cheap after the first session per SDK),</span>
<a id="L606"></a><span class="ln"> 606</span>  <span class="hljs-comment">/// then decides, for the projects of `sln`, what the host needs. Reads files, changes none.</span>
<a id="L607"></a><span class="ln"> 607</span>  <span class="hljs-keyword">let</span> planHost (workingDir<span class="hljs-symbol">:</span> string) (sln<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ProjectLoading</span>.<span class="hljs-title">Solution</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">HostPlanning</span> <span class="hljs-symbol">=</span>
<a id="L608"></a><span class="ln"> 608</span>    <span class="hljs-keyword">let</span> unplanned <span class="hljs-symbol">:</span> <span class="hljs-title">HostPlanning</span> <span class="hljs-symbol">=</span>
<a id="L609"></a><span class="ln"> 609</span>      { <span class="hljs-title">Plan</span> <span class="hljs-symbol">=</span> <span class="hljs-title">HostAdaptation</span>.emptyPlan; <span class="hljs-title">Refusals</span> <span class="hljs-symbol">=</span> []; <span class="hljs-title">Concerns</span> <span class="hljs-symbol">=</span> []; <span class="hljs-title">Host</span> <span class="hljs-symbol">=</span> <span class="hljs-title">HostResolution</span>.<span class="hljs-title">Unresolved</span> }
<a id="L610"></a><span class="ln"> 610</span>    <span class="hljs-keyword">match</span> sln.<span class="hljs-title">Projects</span> <span class="hljs-keyword">with</span>
<a id="L611"></a><span class="ln"> 611</span>    <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> unplanned
<a id="L612"></a><span class="ln"> 612</span>    <span class="hljs-symbol">|</span> projects <span class="hljs-symbol">-&gt;</span>
<a id="L613"></a><span class="ln"> 613</span>      <span class="hljs-keyword">let</span> tfmRefusals, tfmConcerns <span class="hljs-symbol">=</span>
<a id="L614"></a><span class="ln"> 614</span>        <span class="hljs-title">HostAdaptation</span>.targetFrameworkFindings (projects <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> po <span class="hljs-symbol">-&gt;</span> po.<span class="hljs-title">ProjectFileName</span>, po.<span class="hljs-title">TargetFramework</span>))
<a id="L615"></a><span class="ln"> 615</span>      <span class="hljs-keyword">let</span> dotnet <span class="hljs-symbol">=</span> dotnetPath ()
<a id="L616"></a><span class="ln"> 616</span>      <span class="hljs-keyword">match</span> resolveSdk dotnet workingDir <span class="hljs-keyword">with</span>
<a id="L617"></a><span class="ln"> 617</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> { unplanned <span class="hljs-keyword">with</span> <span class="hljs-title">Refusals</span> <span class="hljs-symbol">=</span> tfmRefusals; <span class="hljs-title">Concerns</span> <span class="hljs-symbol">=</span> tfmConcerns } <span class="hljs-comment">// `start` reports the SDK</span>
<a id="L618"></a><span class="ln"> 618</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> sdk <span class="hljs-symbol">-&gt;</span>
<a id="L619"></a><span class="ln"> 619</span>        <span class="hljs-keyword">match</span> ensureBuiltWith dotnet sdk (hostCacheRoot ()) <span class="hljs-keyword">with</span>
<a id="L620"></a><span class="ln"> 620</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> { unplanned <span class="hljs-keyword">with</span> <span class="hljs-title">Refusals</span> <span class="hljs-symbol">=</span> tfmRefusals; <span class="hljs-title">Concerns</span> <span class="hljs-symbol">=</span> tfmConcerns }
<a id="L621"></a><span class="ln"> 621</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> build <span class="hljs-symbol">-&gt;</span>
<a id="L622"></a><span class="ln"> 622</span>          <span class="hljs-keyword">let</span> hostDll <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> build <span class="hljs-keyword">with</span> <span class="hljs-title">Built</span> d <span class="hljs-symbol">-&gt;</span> d <span class="hljs-symbol">|</span> <span class="hljs-title">Reused</span> d <span class="hljs-symbol">-&gt;</span> d
<a id="L623"></a><span class="ln"> 623</span>          <span class="hljs-keyword">let</span> hostDir <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span>(hostDll<span class="hljs-symbol">:</span> string)
<a id="L624"></a><span class="ln"> 624</span>          <span class="hljs-keyword">let</span> hostFSharpCore <span class="hljs-symbol">=</span> hostFSharpCoreDll hostDll
<a id="L625"></a><span class="ln"> 625</span>          <span class="hljs-keyword">let</span> hostMajor <span class="hljs-symbol">=</span> int (sdk.<span class="hljs-title">Version</span>.<span class="hljs-title">Split</span>(&#39;.&#39;).[<span class="hljs-number">0</span>])
<a id="L626"></a><span class="ln"> 626</span>          <span class="hljs-keyword">let</span> projectFiles <span class="hljs-symbol">=</span> projects <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> po <span class="hljs-symbol">-&gt;</span> po.<span class="hljs-title">ProjectFileName</span>)
<a id="L627"></a><span class="ln"> 627</span>          <span class="hljs-keyword">let</span> choice <span class="hljs-symbol">=</span> <span class="hljs-title">RuntimeSelection</span>.resolveRuntimeChoiceFor hostMajor projectFiles
<a id="L628"></a><span class="ln"> 628</span>          <span class="hljs-keyword">let</span> framework <span class="hljs-symbol">=</span> <span class="hljs-title">HostAdaptation</span>.frameworkAssemblies (sharedFrameworksRoot ()) (hostRuntimeMajor hostMajor choice)
<a id="L629"></a><span class="ln"> 629</span>          <span class="hljs-keyword">let</span> referenced <span class="hljs-symbol">:</span> <span class="hljs-title">HostAdaptation</span>.<span class="hljs-title">ReferencedAssembly</span> list <span class="hljs-symbol">=</span>
<a id="L630"></a><span class="ln"> 630</span>            [ <span class="hljs-keyword">for</span> po <span class="hljs-keyword">in</span> projects <span class="hljs-keyword">do</span>
<a id="L631"></a><span class="ln"> 631</span>                <span class="hljs-keyword">for</span> pr <span class="hljs-keyword">in</span> po.<span class="hljs-title">PackageReferences</span> <span class="hljs-keyword">do</span>
<a id="L632"></a><span class="ln"> 632</span>                  <span class="hljs-keyword">match</span> <span class="hljs-title">HostAdaptation</span>.assemblyVersionOf pr.<span class="hljs-title">FullPath</span> <span class="hljs-keyword">with</span>
<a id="L633"></a><span class="ln"> 633</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L634"></a><span class="ln"> 634</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> version <span class="hljs-symbol">-&gt;</span>
<a id="L635"></a><span class="ln"> 635</span>                    <span class="hljs-keyword">yield</span>
<a id="L636"></a><span class="ln"> 636</span>                      { <span class="hljs-title">Name</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileNameWithoutExtension</span>(pr.<span class="hljs-title">FullPath</span><span class="hljs-symbol">:</span> string)
<a id="L637"></a><span class="ln"> 637</span>                        <span class="hljs-title">Version</span> <span class="hljs-symbol">=</span> version
<a id="L638"></a><span class="ln"> 638</span>                        <span class="hljs-title">Path</span> <span class="hljs-symbol">=</span> pr.<span class="hljs-title">FullPath</span>
<a id="L639"></a><span class="ln"> 639</span>                        <span class="hljs-title">Owner</span> <span class="hljs-symbol">=</span> po.<span class="hljs-title">ProjectFileName</span>
<a id="L640"></a><span class="ln"> 640</span>                        <span class="hljs-title">Source</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;%s %s&quot;</span> pr.<span class="hljs-title">Name</span> pr.<span class="hljs-title">Version</span> } ]
<a id="L641"></a><span class="ln"> 641</span>          <span class="hljs-keyword">let</span> hostFSharpCoreVersion <span class="hljs-symbol">=</span> <span class="hljs-title">HostAdaptation</span>.assemblyVersionOf hostFSharpCore
<a id="L642"></a><span class="ln"> 642</span>          <span class="hljs-keyword">let</span> hostVersionOf (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Version</span> option <span class="hljs-symbol">=</span>
<a id="L643"></a><span class="ln"> 643</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">Equals</span>(name, <span class="hljs-title">HostAdaptation</span>.<span class="hljs-title">FSharpCoreName</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>) <span class="hljs-keyword">with</span>
<a id="L644"></a><span class="ln"> 644</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> hostFSharpCoreVersion
<a id="L645"></a><span class="ln"> 645</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L646"></a><span class="ln"> 646</span>              <span class="hljs-keyword">match</span> framework.<span class="hljs-title">TryGetValue</span> name <span class="hljs-keyword">with</span>
<a id="L647"></a><span class="ln"> 647</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, version <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> version
<a id="L648"></a><span class="ln"> 648</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L649"></a><span class="ln"> 649</span>          <span class="hljs-keyword">let</span> newestWins (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L650"></a><span class="ln"> 650</span>            <span class="hljs-title">String</span>.<span class="hljs-title">Equals</span>(name, <span class="hljs-title">HostAdaptation</span>.<span class="hljs-title">FSharpCoreName</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>) <span class="hljs-symbol">||</span> framework.<span class="hljs-title">ContainsKey</span> name
<a id="L651"></a><span class="ln"> 651</span>          <span class="hljs-keyword">let</span> plan <span class="hljs-symbol">=</span> <span class="hljs-title">HostAdaptation</span>.plan newestWins hostVersionOf referenced
<a id="L652"></a><span class="ln"> 652</span>          <span class="hljs-comment">// The FSharp.Core the host will run on: the project&#39;s, when `plan` loads it in place of the host&#39;s.</span>
<a id="L653"></a><span class="ln"> 653</span>          <span class="hljs-keyword">let</span> effectiveFSharpCore <span class="hljs-symbol">=</span>
<a id="L654"></a><span class="ln"> 654</span>            plan.<span class="hljs-title">Overrides</span>
<a id="L655"></a><span class="ln"> 655</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> o <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">String</span>.<span class="hljs-title">Equals</span>(o.<span class="hljs-title">Name</span>, <span class="hljs-title">HostAdaptation</span>.<span class="hljs-title">FSharpCoreName</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>))
<a id="L656"></a><span class="ln"> 656</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> o <span class="hljs-symbol">-&gt;</span> o.<span class="hljs-title">Path</span>)
<a id="L657"></a><span class="ln"> 657</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue hostFSharpCore
<a id="L658"></a><span class="ln"> 658</span>          <span class="hljs-comment">// A project&#39;s own build of the compiler service (a compiler checkout) is not a package reference.</span>
<a id="L659"></a><span class="ln"> 659</span>          <span class="hljs-keyword">let</span> ownCompilerService <span class="hljs-symbol">:</span> <span class="hljs-title">HostAdaptation</span>.<span class="hljs-title">ReferencedAssembly</span> list <span class="hljs-symbol">=</span>
<a id="L660"></a><span class="ln"> 660</span>            [ <span class="hljs-keyword">for</span> po <span class="hljs-keyword">in</span> projects <span class="hljs-keyword">do</span>
<a id="L661"></a><span class="ln"> 661</span>                <span class="hljs-keyword">match</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileNameWithoutExtension</span>(po.<span class="hljs-title">TargetPath</span><span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> <span class="hljs-title">HostAdaptation</span>.<span class="hljs-title">CompilerServiceName</span> <span class="hljs-keyword">with</span>
<a id="L662"></a><span class="ln"> 662</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L663"></a><span class="ln"> 663</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L664"></a><span class="ln"> 664</span>                  <span class="hljs-keyword">match</span> <span class="hljs-title">HostAdaptation</span>.assemblyVersionOf po.<span class="hljs-title">TargetPath</span> <span class="hljs-keyword">with</span>
<a id="L665"></a><span class="ln"> 665</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L666"></a><span class="ln"> 666</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> version <span class="hljs-symbol">-&gt;</span>
<a id="L667"></a><span class="ln"> 667</span>                    <span class="hljs-keyword">yield</span>
<a id="L668"></a><span class="ln"> 668</span>                      { <span class="hljs-title">Name</span> <span class="hljs-symbol">=</span> <span class="hljs-title">HostAdaptation</span>.<span class="hljs-title">CompilerServiceName</span>
<a id="L669"></a><span class="ln"> 669</span>                        <span class="hljs-title">Version</span> <span class="hljs-symbol">=</span> version
<a id="L670"></a><span class="ln"> 670</span>                        <span class="hljs-title">Path</span> <span class="hljs-symbol">=</span> po.<span class="hljs-title">TargetPath</span>
<a id="L671"></a><span class="ln"> 671</span>                        <span class="hljs-title">Owner</span> <span class="hljs-symbol">=</span> po.<span class="hljs-title">ProjectFileName</span>
<a id="L672"></a><span class="ln"> 672</span>                        <span class="hljs-title">Source</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;the project&#39;s own build&quot;</span> } ]
<a id="L673"></a><span class="ln"> 673</span>          <span class="hljs-keyword">let</span> compilerServiceConcerns <span class="hljs-symbol">=</span>
<a id="L674"></a><span class="ln"> 674</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">HostAdaptation</span>.assemblyVersionOf (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(hostDir, <span class="hljs-title">HostAdaptation</span>.<span class="hljs-title">CompilerServiceName</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.dll&quot;</span>)) <span class="hljs-keyword">with</span>
<a id="L675"></a><span class="ln"> 675</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L676"></a><span class="ln"> 676</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> hostVersion <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostAdaptation</span>.compilerServiceConcerns hostVersion sdk.<span class="hljs-title">Version</span> (referenced <span class="hljs-symbol">@</span> ownCompilerService)
<a id="L677"></a><span class="ln"> 677</span>          <span class="hljs-keyword">let</span> requirements <span class="hljs-symbol">=</span>
<a id="L678"></a><span class="ln"> 678</span>            projects
<a id="L679"></a><span class="ln"> 679</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> po <span class="hljs-symbol">-&gt;</span>
<a id="L680"></a><span class="ln"> 680</span>              po.<span class="hljs-title">ProjectFileName</span>, <span class="hljs-title">RuntimeSelection</span>.projectRuntimeRequirement po.<span class="hljs-title">ProjectFileName</span>)
<a id="L681"></a><span class="ln"> 681</span>          <span class="hljs-keyword">let</span> refusals <span class="hljs-symbol">=</span>
<a id="L682"></a><span class="ln"> 682</span>            tfmRefusals
<a id="L683"></a><span class="ln"> 683</span>            <span class="hljs-symbol">@</span> (<span class="hljs-keyword">match</span> plan.<span class="hljs-title">Conflicts</span> <span class="hljs-keyword">with</span>
<a id="L684"></a><span class="ln"> 684</span>               <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> []
<a id="L685"></a><span class="ln"> 685</span>               <span class="hljs-symbol">|</span> conflicts <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">HostAdaptation</span>.<span class="hljs-title">Refusal</span>.<span class="hljs-title">AssemblyVersionConflicts</span> conflicts ])
<a id="L686"></a><span class="ln"> 686</span>          { <span class="hljs-title">Plan</span> <span class="hljs-symbol">=</span> plan
<a id="L687"></a><span class="ln"> 687</span>            <span class="hljs-title">Refusals</span> <span class="hljs-symbol">=</span> refusals
<a id="L688"></a><span class="ln"> 688</span>            <span class="hljs-title">Concerns</span> <span class="hljs-symbol">=</span> tfmConcerns <span class="hljs-symbol">@</span> compilerServiceConcerns <span class="hljs-symbol">@</span> <span class="hljs-title">HostAdaptation</span>.runtimeConcerns requirements
<a id="L689"></a><span class="ln"> 689</span>            <span class="hljs-title">Host</span> <span class="hljs-symbol">=</span> <span class="hljs-title">HostResolution</span>.<span class="hljs-title">Resolved</span> effectiveFSharpCore }
<a id="L690"></a><span class="ln"> 690</span>  
<a id="L691"></a><span class="ln"> 691</span>  <span class="hljs-comment">/// Plans the host for `sln` and rewrites what has to be rewritten before anything reads the project&#39;s</span>
<a id="L692"></a><span class="ln"> 692</span>  <span class="hljs-comment">/// assemblies. `ActorCreation` calls it right after the shadow copy, and the FSharp.Core rewrite happens</span>
<a id="L693"></a><span class="ln"> 693</span>  <span class="hljs-comment">/// here for the same reason (see `rewriteProjectFSharpCoreReferences`).</span>
<a id="L694"></a><span class="ln"> 694</span>  <span class="hljs-keyword">let</span> prepareHost (logger<span class="hljs-symbol">:</span> <span class="hljs-title">ILogger</span>) (workingDir<span class="hljs-symbol">:</span> string) (sln<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ProjectLoading</span>.<span class="hljs-title">Solution</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">HostPreparation</span> <span class="hljs-symbol">=</span>
<a id="L695"></a><span class="ln"> 695</span>    <span class="hljs-keyword">let</span> planning <span class="hljs-symbol">=</span> planHost workingDir sln
<a id="L696"></a><span class="ln"> 696</span>    <span class="hljs-keyword">match</span> planning.<span class="hljs-title">Host</span> <span class="hljs-keyword">with</span>
<a id="L697"></a><span class="ln"> 697</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HostResolution</span>.<span class="hljs-title">Unresolved</span> <span class="hljs-symbol">-&gt;</span> { <span class="hljs-title">ShadowLibDir</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>; <span class="hljs-title">Concerns</span> <span class="hljs-symbol">=</span> planning.<span class="hljs-title">Concerns</span> }
<a id="L698"></a><span class="ln"> 698</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HostResolution</span>.<span class="hljs-title">Resolved</span> fsharpCore <span class="hljs-symbol">-&gt;</span>
<a id="L699"></a><span class="ln"> 699</span>      <span class="hljs-keyword">let</span> rewrites <span class="hljs-symbol">=</span> rewriteProjectFSharpCoreReferences logger fsharpCore sln
<a id="L700"></a><span class="ln"> 700</span>      { <span class="hljs-title">ShadowLibDir</span> <span class="hljs-symbol">=</span> rewrites.<span class="hljs-title">LibDir</span>
<a id="L701"></a><span class="ln"> 701</span>        <span class="hljs-title">Concerns</span> <span class="hljs-symbol">=</span> planning.<span class="hljs-title">Concerns</span> <span class="hljs-symbol">@</span> rewrites.<span class="hljs-title">Concerns</span> }
<a id="L702"></a><span class="ln"> 702</span>  
<a id="L703"></a><span class="ln"> 703</span>  <span class="hljs-comment">/// Start an isolated FSI session for `projects`, run from `workingDir`. `recorder` receives everything the user&#39;s</span>
<a id="L704"></a><span class="ln"> 704</span>  <span class="hljs-comment">/// code and FSI write to stdout (so per-eval output capture works exactly as it does in-process).</span>
<a id="L705"></a><span class="ln"> 705</span>  <span class="hljs-keyword">let</span> start
<a id="L706"></a><span class="ln"> 706</span>    (logger<span class="hljs-symbol">:</span> <span class="hljs-title">ILogger</span>)
<a id="L707"></a><span class="ln"> 707</span>    (recorder<span class="hljs-symbol">:</span> <span class="hljs-title">TextWriter</span>)
<a id="L708"></a><span class="ln"> 708</span>    (fsiArgs<span class="hljs-symbol">:</span> string list)
<a id="L709"></a><span class="ln"> 709</span>    (workingDir<span class="hljs-symbol">:</span> string)
<a id="L710"></a><span class="ln"> 710</span>    (projects<span class="hljs-symbol">:</span> string list)
<a id="L711"></a><span class="ln"> 711</span>    (overrides<span class="hljs-symbol">:</span> <span class="hljs-title">HostAdaptation</span>.<span class="hljs-title">Override</span> list)
<a id="L712"></a><span class="ln"> 712</span>    (readSessionOptions<span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">SessionOptions</span>.<span class="hljs-title">Options</span><span class="hljs-symbol">&gt;</span>)
<a id="L713"></a><span class="ln"> 713</span>    (agent<span class="hljs-symbol">:</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentInit</span>)
<a id="L714"></a><span class="ln"> 714</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">IFsiSession</span>, <span class="hljs-title">IsolatedStartError</span><span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L715"></a><span class="ln"> 715</span>    async {
<a id="L716"></a><span class="ln"> 716</span>      <span class="hljs-keyword">let</span> dotnet <span class="hljs-symbol">=</span> dotnetPath ()
<a id="L717"></a><span class="ln"> 717</span>      <span class="hljs-keyword">match</span> resolveSdk dotnet workingDir <span class="hljs-keyword">with</span>
<a id="L718"></a><span class="ln"> 718</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span>(<span class="hljs-title">SdkUnresolved</span> reason)
<a id="L719"></a><span class="ln"> 719</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> sdk <span class="hljs-symbol">-&gt;</span>
<a id="L720"></a><span class="ln"> 720</span>        <span class="hljs-comment">// Building is a blocking process run; keep it off the caller&#39;s thread.</span>
<a id="L721"></a><span class="ln"> 721</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> built <span class="hljs-symbol">=</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>(<span class="hljs-title">Task</span>.<span class="hljs-title">Run</span>(<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> ensureBuiltWith dotnet sdk (hostCacheRoot ())))
<a id="L722"></a><span class="ln"> 722</span>        <span class="hljs-keyword">match</span> built <span class="hljs-keyword">with</span>
<a id="L723"></a><span class="ln"> 723</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span>(<span class="hljs-title">HostBuildFailed</span> reason)
<a id="L724"></a><span class="ln"> 724</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> build <span class="hljs-symbol">-&gt;</span>
<a id="L725"></a><span class="ln"> 725</span>          <span class="hljs-keyword">let</span> builtDll <span class="hljs-symbol">=</span>
<a id="L726"></a><span class="ln"> 726</span>            <span class="hljs-keyword">match</span> build <span class="hljs-keyword">with</span>
<a id="L727"></a><span class="ln"> 727</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Built</span> dll <span class="hljs-symbol">-&gt;</span> dll
<a id="L728"></a><span class="ln"> 728</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Reused</span> dll <span class="hljs-symbol">-&gt;</span> dll
<a id="L729"></a><span class="ln"> 729</span>          <span class="hljs-comment">// A project that pins a newer FSharp.Core runs on a host whose FSharp.Core IS that one (see</span>
<a id="L730"></a><span class="ln"> 730</span>          <span class="hljs-comment">// `ensureFSharpCoreVariant`); every other library the project pins newer goes in through the extra</span>
<a id="L731"></a><span class="ln"> 731</span>          <span class="hljs-comment">// dependency manifest at launch.</span>
<a id="L732"></a><span class="ln"> 732</span>          <span class="hljs-keyword">let</span> isFSharpCore (o<span class="hljs-symbol">:</span> <span class="hljs-title">HostAdaptation</span>.<span class="hljs-title">Override</span>) <span class="hljs-symbol">=</span>
<a id="L733"></a><span class="ln"> 733</span>            <span class="hljs-title">String</span>.<span class="hljs-title">Equals</span>(o.<span class="hljs-title">Name</span>, <span class="hljs-title">HostAdaptation</span>.<span class="hljs-title">FSharpCoreName</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>)
<a id="L734"></a><span class="ln"> 734</span>          <span class="hljs-keyword">let</span> fsharpCoreOverrides, libraryOverrides <span class="hljs-symbol">=</span> overrides <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.partition isFSharpCore
<a id="L735"></a><span class="ln"> 735</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> variant <span class="hljs-symbol">=</span>
<a id="L736"></a><span class="ln"> 736</span>            <span class="hljs-keyword">match</span> fsharpCoreOverrides <span class="hljs-keyword">with</span>
<a id="L737"></a><span class="ln"> 737</span>            <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> async { <span class="hljs-keyword">return</span> <span class="hljs-title">Ok</span> builtDll }
<a id="L738"></a><span class="ln"> 738</span>            <span class="hljs-symbol">|</span> newest <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>(<span class="hljs-title">Task</span>.<span class="hljs-title">Run</span>(<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> ensureFSharpCoreVariant builtDll newest.<span class="hljs-title">Path</span>))
<a id="L739"></a><span class="ln"> 739</span>          <span class="hljs-keyword">match</span> variant <span class="hljs-keyword">with</span>
<a id="L740"></a><span class="ln"> 740</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span>(<span class="hljs-title">HostBuildFailed</span> reason)
<a id="L741"></a><span class="ln"> 741</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> dll <span class="hljs-symbol">-&gt;</span>
<a id="L742"></a><span class="ln"> 742</span>          <span class="hljs-comment">// The host is built for its SDK&#39;s target framework, so that major is the runtime it runs on by default.</span>
<a id="L743"></a><span class="ln"> 743</span>          <span class="hljs-keyword">let</span> hostMajor <span class="hljs-symbol">=</span> int (sdk.<span class="hljs-title">Version</span>.<span class="hljs-title">Split</span>(&#39;.&#39;).[<span class="hljs-number">0</span>])
<a id="L744"></a><span class="ln"> 744</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">RuntimeSelection</span>.resolveRuntimeChoiceFor hostMajor projects <span class="hljs-keyword">with</span>
<a id="L745"></a><span class="ln"> 745</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">RuntimeCompat</span>.<span class="hljs-title">RuntimeMissing</span> _ <span class="hljs-keyword">as</span> choice <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span>(<span class="hljs-title">RuntimeNotInstalled</span>(<span class="hljs-title">RuntimeCompat</span>.describe choice))
<a id="L746"></a><span class="ln"> 746</span>          <span class="hljs-symbol">|</span> choice <span class="hljs-symbol">-&gt;</span>
<a id="L747"></a><span class="ln"> 747</span>            <span class="hljs-keyword">match</span> choice <span class="hljs-keyword">with</span>
<a id="L748"></a><span class="ln"> 748</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">RuntimeCompat</span>.<span class="hljs-title">RollForward</span> _ <span class="hljs-symbol">-&gt;</span> logger.<span class="hljs-title">LogInfo</span>(sprintf <span class="hljs-string">&quot;  Isolated FSI host: %s&quot;</span> (<span class="hljs-title">RuntimeCompat</span>.describe choice))
<a id="L749"></a><span class="ln"> 749</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L750"></a><span class="ln"> 750</span>            <span class="hljs-comment">// What the directory&#39;s config asked of the host (`SessionOptions`), read first: where the session&#39;s builds write</span>
<a id="L751"></a><span class="ln"> 751</span>            <span class="hljs-comment">// decides where its output and its restore records are looked for.</span>
<a id="L752"></a><span class="ln"> 752</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> sessionOptions <span class="hljs-symbol">=</span> readSessionOptions
<a id="L753"></a><span class="ln"> 753</span>            <span class="hljs-comment">// #142: give the project&#39;s own code a way back to its real build output directory — the host</span>
<a id="L754"></a><span class="ln"> 754</span>            <span class="hljs-comment">// process sets AppContext.BaseDirectory from this at startup (see FsiHost/Program.fs).</span>
<a id="L755"></a><span class="ln"> 755</span>            <span class="hljs-keyword">let</span> projectOutputEnv <span class="hljs-symbol">=</span>
<a id="L756"></a><span class="ln"> 756</span>              <span class="hljs-keyword">match</span> primaryProjectOutputDir sessionOptions.<span class="hljs-title">Artifacts</span> projects <span class="hljs-keyword">with</span>
<a id="L757"></a><span class="ln"> 757</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> dir <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">ProjectOutputEnvironmentVariable</span>, dir ]
<a id="L758"></a><span class="ln"> 758</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L759"></a><span class="ln"> 759</span>            <span class="hljs-comment">// A package&#39;s native library lives in the NuGet cache, where the loader never looks: name the projects&#39;</span>
<a id="L760"></a><span class="ln"> 760</span>            <span class="hljs-comment">// restore records so the host can say where, and warn now about a package that ships none for this machine.</span>
<a id="L761"></a><span class="ln"> 761</span>            <span class="hljs-keyword">let</span> assetsFiles <span class="hljs-symbol">=</span> projectAssetsFilesWithin sessionOptions.<span class="hljs-title">Artifacts</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> projects
<a id="L762"></a><span class="ln"> 762</span>            <span class="hljs-keyword">let</span> nativeEnv <span class="hljs-symbol">=</span>
<a id="L763"></a><span class="ln"> 763</span>              <span class="hljs-keyword">match</span> assetsFiles <span class="hljs-keyword">with</span>
<a id="L764"></a><span class="ln"> 764</span>              <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> []
<a id="L765"></a><span class="ln"> 765</span>              <span class="hljs-symbol">|</span> files <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">NativeAssets</span>.<span class="hljs-title">EnvironmentVariable</span>, <span class="hljs-title">String</span>.<span class="hljs-title">Join</span>(string <span class="hljs-title">Path</span>.<span class="hljs-title">PathSeparator</span>, files) ]
<a id="L766"></a><span class="ln"> 766</span>            <span class="hljs-keyword">let</span> nativeFacts, nativeProblems <span class="hljs-symbol">=</span> <span class="hljs-title">NativeAssets</span>.currentFacts assetsFiles
<a id="L767"></a><span class="ln"> 767</span>            <span class="hljs-keyword">for</span> problem <span class="hljs-keyword">in</span> nativeProblems <span class="hljs-keyword">do</span>
<a id="L768"></a><span class="ln"> 768</span>              logger.<span class="hljs-title">LogWarning</span>(sprintf <span class="hljs-string">&quot;  Native libraries: could not read %s&quot;</span> problem)
<a id="L769"></a><span class="ln"> 769</span>            <span class="hljs-keyword">for</span> gap <span class="hljs-keyword">in</span> <span class="hljs-title">NativeAssets</span>.gaps nativeFacts.<span class="hljs-title">Compatible</span> nativeFacts.<span class="hljs-title">Packages</span> <span class="hljs-keyword">do</span>
<a id="L770"></a><span class="ln"> 770</span>              logger.<span class="hljs-title">LogWarning</span>(<span class="hljs-string">&quot;  &quot;</span> <span class="hljs-symbol">+</span> <span class="hljs-title">NativeDiagnosis</span>.gapWarning nativeFacts gap)
<a id="L771"></a><span class="ln"> 771</span>            <span class="hljs-comment">// #141: the project&#39;s FSharp.Core, if it differs in build from the host&#39;s own (both commonly</span>
<a id="L772"></a><span class="ln"> 772</span>            <span class="hljs-comment">// report the same version), silently loses at runtime — warn now instead of waiting for the</span>
<a id="L773"></a><span class="ln"> 773</span>            <span class="hljs-comment">// MissingMethodException that only shows up when user code happens to hit a missing member. The</span>
<a id="L774"></a><span class="ln"> 774</span>            <span class="hljs-comment">// call-site rewrite that fixes the project&#39;s own assembly runs earlier (ActorCreation.fs); this</span>
<a id="L775"></a><span class="ln"> 775</span>            <span class="hljs-comment">// warning is for what it cannot reach: see ProjectFSharpCoreIdentity&#39;s doc comment.</span>
<a id="L776"></a><span class="ln"> 776</span>            <span class="hljs-keyword">let</span> hostFSharpCore <span class="hljs-symbol">=</span>
<a id="L777"></a><span class="ln"> 777</span>              overrides
<a id="L778"></a><span class="ln"> 778</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> o <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">String</span>.<span class="hljs-title">Equals</span>(o.<span class="hljs-title">Name</span>, <span class="hljs-title">HostAdaptation</span>.<span class="hljs-title">FSharpCoreName</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>))
<a id="L779"></a><span class="ln"> 779</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> o <span class="hljs-symbol">-&gt;</span> o.<span class="hljs-title">Path</span>)
<a id="L780"></a><span class="ln"> 780</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue (hostFSharpCoreDll dll)
<a id="L781"></a><span class="ln"> 781</span>            <span class="hljs-keyword">match</span> projectFSharpCoreDll fsiArgs <span class="hljs-keyword">with</span>
<a id="L782"></a><span class="ln"> 782</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L783"></a><span class="ln"> 783</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> projectFSharpCore <span class="hljs-symbol">-&gt;</span>
<a id="L784"></a><span class="ln"> 784</span>              <span class="hljs-keyword">match</span> detectFSharpCoreMismatchWith fileLengthOrNone hostFSharpCore projectFSharpCore <span class="hljs-keyword">with</span>
<a id="L785"></a><span class="ln"> 785</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> mismatch <span class="hljs-symbol">-&gt;</span> logger.<span class="hljs-title">LogWarning</span>(<span class="hljs-string">&quot;  &quot;</span> <span class="hljs-symbol">+</span> describeFSharpCoreMismatch mismatch)
<a id="L786"></a><span class="ln"> 786</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L787"></a><span class="ln"> 787</span>            <span class="hljs-keyword">let</span> libraries <span class="hljs-symbol">=</span>
<a id="L788"></a><span class="ln"> 788</span>              <span class="hljs-keyword">match</span> libraryOverrides <span class="hljs-keyword">with</span>
<a id="L789"></a><span class="ln"> 789</span>              <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostAdaptation</span>.<span class="hljs-title">HostLibraries</span>.<span class="hljs-title">AsBuilt</span>
<a id="L790"></a><span class="ln"> 790</span>              <span class="hljs-symbol">|</span> overrides <span class="hljs-symbol">-&gt;</span>
<a id="L791"></a><span class="ln"> 791</span>                logger.<span class="hljs-title">LogInfo</span>(
<a id="L792"></a><span class="ln"> 792</span>                  sprintf
<a id="L793"></a><span class="ln"> 793</span>                    <span class="hljs-string">&quot;  Isolated FSI host loads the project&#39;s own %s in place of its own&quot;</span>
<a id="L794"></a><span class="ln"> 794</span>                    (overrides <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> o <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s %O&quot;</span> o.<span class="hljs-title">Name</span> o.<span class="hljs-title">Version</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span>))
<a id="L795"></a><span class="ln"> 795</span>                <span class="hljs-title">HostAdaptation</span>.<span class="hljs-title">HostLibraries</span>.<span class="hljs-title">WithProjectCopies</span>(hostMajor, overrides)
<a id="L796"></a><span class="ln"> 796</span>            <span class="hljs-comment">// What the directory&#39;s config asked of the host (`SessionOptions`): its collector, its environment, its extra</span>
<a id="L797"></a><span class="ln"> 797</span>            <span class="hljs-comment">// arguments. A user variable that has the name of one SageFs sets loses, and the log says so.</span>
<a id="L798"></a><span class="ln"> 798</span>            <span class="hljs-keyword">let</span> hostEnvironment, clashes <span class="hljs-symbol">=</span>
<a id="L799"></a><span class="ln"> 799</span>              <span class="hljs-title">SessionOptions</span>.hostEnvironment
<a id="L800"></a><span class="ln"> 800</span>                (projectOutputEnv <span class="hljs-symbol">@</span> nativeEnv <span class="hljs-symbol">@</span> <span class="hljs-title">RuntimeCompat</span>.rollForwardEnv choice <span class="hljs-symbol">@</span> <span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReadTracking</span>.processEnvironment agent.<span class="hljs-title">ValueReads</span>)
<a id="L801"></a><span class="ln"> 801</span>                sessionOptions
<a id="L802"></a><span class="ln"> 802</span>            <span class="hljs-keyword">for</span> clash <span class="hljs-keyword">in</span> clashes <span class="hljs-keyword">do</span>
<a id="L803"></a><span class="ln"> 803</span>              logger.<span class="hljs-title">LogWarning</span>(<span class="hljs-string">&quot;  &quot;</span> <span class="hljs-symbol">+</span> <span class="hljs-title">SessionOptions</span>.describeClash clash)
<a id="L804"></a><span class="ln"> 804</span>            <span class="hljs-keyword">let</span> options <span class="hljs-symbol">=</span>
<a id="L805"></a><span class="ln"> 805</span>              { <span class="hljs-title">HostDll</span> <span class="hljs-symbol">=</span> dll
<a id="L806"></a><span class="ln"> 806</span>                <span class="hljs-title">Dotnet</span> <span class="hljs-symbol">=</span> dotnet
<a id="L807"></a><span class="ln"> 807</span>                <span class="hljs-title">FsiArgs</span> <span class="hljs-symbol">=</span> fsiArgs <span class="hljs-symbol">@</span> sessionOptions.<span class="hljs-title">FsiArgs</span>
<a id="L808"></a><span class="ln"> 808</span>                <span class="hljs-title">WorkingDir</span> <span class="hljs-symbol">=</span> workingDir
<a id="L809"></a><span class="ln"> 809</span>                <span class="hljs-title">Environment</span> <span class="hljs-symbol">=</span> hostEnvironment
<a id="L810"></a><span class="ln"> 810</span>                <span class="hljs-title">Libraries</span> <span class="hljs-symbol">=</span> libraries
<a id="L811"></a><span class="ln"> 811</span>                <span class="hljs-title">OnOutput</span> <span class="hljs-symbol">=</span>
<a id="L812"></a><span class="ln"> 812</span>                  <span class="hljs-keyword">fun</span> stream text <span class="hljs-symbol">-&gt;</span>
<a id="L813"></a><span class="ln"> 813</span>                    <span class="hljs-keyword">match</span> stream <span class="hljs-keyword">with</span>
<a id="L814"></a><span class="ln"> 814</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">FsiHost</span>.<span class="hljs-title">FsiProtocol</span>.<span class="hljs-title">StdOut</span> <span class="hljs-symbol">-&gt;</span> recorder.<span class="hljs-title">Write</span> text
<a id="L815"></a><span class="ln"> 815</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">FsiHost</span>.<span class="hljs-title">FsiProtocol</span>.<span class="hljs-title">StdErr</span> <span class="hljs-symbol">-&gt;</span> logger.<span class="hljs-title">LogDebug</span>(sprintf <span class="hljs-string">&quot;[fsihost stderr] %s&quot;</span> (text.<span class="hljs-title">TrimEnd</span>()))
<a id="L816"></a><span class="ln"> 816</span>                <span class="hljs-title">OnLog</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> line <span class="hljs-symbol">-&gt;</span> logger.<span class="hljs-title">LogDebug</span>(sprintf <span class="hljs-string">&quot;[fsihost] %s&quot;</span> line)
<a id="L817"></a><span class="ln"> 817</span>                <span class="hljs-title">StartupTimeoutMs</span> <span class="hljs-symbol">=</span> int <span class="hljs-title">Timeouts</span>.fsiHostStartup.<span class="hljs-title">TotalMilliseconds</span> }
<a id="L818"></a><span class="ln"> 818</span>            <span class="hljs-keyword">match</span><span class="hljs-symbol">!</span> start options <span class="hljs-keyword">with</span>
<a id="L819"></a><span class="ln"> 819</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> host <span class="hljs-symbol">-&gt;</span>
<a id="L820"></a><span class="ln"> 820</span>              logger.<span class="hljs-title">LogInfo</span>(sprintf <span class="hljs-string">&quot;  Isolated FSI host started: %s, FSharp.Core %s (pid %d)&quot;</span> host.<span class="hljs-title">Runtime</span> host.<span class="hljs-title">FSharpCoreVersion</span> host.<span class="hljs-title">ProcessId</span>)
<a id="L821"></a><span class="ln"> 821</span>              <span class="hljs-keyword">match</span><span class="hljs-symbol">!</span> attach host agent <span class="hljs-keyword">with</span>
<a id="L822"></a><span class="ln"> 822</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> session <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Ok</span>(session <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">IFsiSession</span>)
<a id="L823"></a><span class="ln"> 823</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span>(<span class="hljs-title">AgentAttachFailed</span> reason)
<a id="L824"></a><span class="ln"> 824</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Error</span>(<span class="hljs-title">HostStartFailed</span> reason)
<a id="L825"></a><span class="ln"> 825</span>    }
<a id="L826"></a><span class="ln"> 826</span>  
</pre></body></html>