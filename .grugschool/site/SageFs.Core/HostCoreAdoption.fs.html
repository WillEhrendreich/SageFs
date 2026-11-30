<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/HostCoreAdoption.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/HostCoreAdoption.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Reflection</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Security</span>.<span class="hljs-title">Cryptography</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>
<a id="L8"></a><span class="ln">   8</span>  
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// roast-4 #0(a): adopt a session project&#39;s own build of SageFs.Core into</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// the worker process the daemon is about to spawn.</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">///</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// SageFs.Host statically links SageFs.Core, and SageFs.Core.dll is listed</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// in SageFs.Host.deps.json — a Trusted-Platform-Assembly (TPA) for the host</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// process. TPA-listed dependencies of the ENTRY assembly are resolved by</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// the native hostfxr/hostpolicy binder, which the CLR consults BEFORE any</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// managed AssemblyLoadContext&#39;s &quot;is this identity already loaded&quot; check</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// ever runs. This was verified empirically, not assumed: pre-loading the</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// session project&#39;s own SageFs.Core.dll via</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// AssemblyLoadContext.Default.LoadFromAssemblyPath as the very first</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// action in SageFs.Host&#39;s `main` — before any other Core-typed code in the</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// process was JIT-compiled (confirmed via</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// AppDomain.CurrentDomain.GetAssemblies() returning empty at that point) —</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// still lost: a live `/eval` of a running host resolved</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">/// `typeof&lt;SageFs.SageFsError&gt;.Assembly.Location` to the host&#39;s own TPA</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// path, and the &quot;adopted&quot; assembly never even appeared in</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// AppDomain.CurrentDomain.GetAssemblies() afterward. No in-process trick</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">/// inside the SPAWNED host process — including a module-level `do`, since</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// F# does not run every compiled file&#39;s top-level bindings before</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">/// `[&lt;EntryPoint&gt;] main`, only whichever module the call graph actually</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">/// touches — can win that race.</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">///</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">/// The fix has to happen BEFORE the process exists: give the launched</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-comment">/// process a directory whose SageFs.Core.dll already IS the session</span>
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-comment">/// project&#39;s own build, so the native binder resolves to it as a matter of</span>
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">/// course. Concurrent sessions all launch from the SAME shared host/</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">/// directory (the daemon&#39;s own, or the installed tool&#39;s) — mutating that</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">/// directory in place would race any other session&#39;s spawn or the running</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// worker&#39;s own file handles. So when adoption applies, a fresh PER-SESSION</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-comment">/// private copy of the host directory is materialized instead; the shared</span>
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-comment">/// directory is never touched.</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">HostCoreAdoption</span> <span class="hljs-symbol">=</span>
<a id="L42"></a><span class="ln">  42</span>  
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-keyword">let</span> assemblyName <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SageFs.Core&quot;</span>
<a id="L44"></a><span class="ln">  44</span>  
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-comment">/// Every private launch root `resolveLaunchRoot` materializes is named</span>
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-comment">/// with this prefix (see below) — used both to build a fresh root&#39;s name</span>
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-comment">/// and, at sweep time, to recognize candidates under the OS temp root.</span>
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-keyword">let</span> adoptedRootPrefix <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;sagefs-host-adopt-&quot;</span>
<a id="L49"></a><span class="ln">  49</span>  
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-comment">/// The marker file `sweepStaleAdoptedRoots` proves liveness against — see</span>
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-comment">/// `markAdoptedRootOwner` and `SageFs.OrphanTempDirSweep`.</span>
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-keyword">let</span> adoptedRootOwnerMarkerFileName <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;owner.pid&quot;</span>
<a id="L53"></a><span class="ln">  53</span>  
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-comment">/// Why the daemon did or did not adopt a session project&#39;s own build of</span>
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-comment">/// SageFs.Core for the worker it is about to spawn.</span>
<a id="L56"></a><span class="ln">  56</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L57"></a><span class="ln">  57</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Adoption</span> <span class="hljs-symbol">=</span>
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-comment">/// A same-version candidate was found at this (pre-materialization)</span>
<a id="L59"></a><span class="ln">  59</span>      <span class="hljs-comment">/// path — adopt it into a fresh private host root.</span>
<a id="L60"></a><span class="ln">  60</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Adopted</span> <span class="hljs-keyword">of</span> path<span class="hljs-symbol">:</span> string
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-comment">/// A candidate exists but its version differs from the running</span>
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-comment">/// daemon&#39;s own SageFs.Core — fail closed rather than spawn a worker</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-comment">/// whose Core build cannot possibly match the daemon supervising it.</span>
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Refused</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L65"></a><span class="ln">  65</span>  
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-comment">/// Every build of `SageFs.Core.dll` found under a session project&#39;s `bin`</span>
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-comment">/// tree, newest `LastWriteTimeUtc` first — the same &quot;newest copy wins&quot;</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-comment">/// convention `ProjectLoading.ManualProjectParse.collectBinReferences`</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-comment">/// uses when it references project DLLs into FSI. Excludes the host&#39;s own</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-comment">/// output (`/host/`) and reference-assembly folders (`/ref/`) — neither</span>
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-comment">/// is ever a session project&#39;s real build.</span>
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-comment">/// The distinct directories that own the given project files — the roots</span>
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-comment">/// whose `bin` trees hold their built SageFs.Core, if any. Unreadable</span>
<a id="L74"></a><span class="ln">  74</span>    <span class="hljs-comment">/// paths are dropped rather than throwing.</span>
<a id="L75"></a><span class="ln">  75</span>    <span class="hljs-keyword">let</span> projectDirsOf (projects<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L76"></a><span class="ln">  76</span>      projects
<a id="L77"></a><span class="ln">  77</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span>
<a id="L78"></a><span class="ln">  78</span>        <span class="hljs-keyword">try</span> <span class="hljs-title">Some</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> p))
<a id="L79"></a><span class="ln">  79</span>        <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L80"></a><span class="ln">  80</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.distinct
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-keyword">let</span> findCandidates (projectDirs<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L83"></a><span class="ln">  83</span>      <span class="hljs-keyword">let</span> dllFileName <span class="hljs-symbol">=</span> assemblyName <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.dll&quot;</span>
<a id="L84"></a><span class="ln">  84</span>      projectDirs
<a id="L85"></a><span class="ln">  85</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect (<span class="hljs-keyword">fun</span> projectDir <span class="hljs-symbol">-&gt;</span>
<a id="L86"></a><span class="ln">  86</span>        <span class="hljs-keyword">let</span> binDir <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(projectDir, <span class="hljs-string">&quot;bin&quot;</span>)
<a id="L87"></a><span class="ln">  87</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> binDir <span class="hljs-keyword">with</span>
<a id="L88"></a><span class="ln">  88</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L89"></a><span class="ln">  89</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L90"></a><span class="ln">  90</span>          <span class="hljs-keyword">try</span>
<a id="L91"></a><span class="ln">  91</span>            <span class="hljs-title">Directory</span>.<span class="hljs-title">GetFiles</span>(binDir, dllFileName, <span class="hljs-title">SearchOption</span>.<span class="hljs-title">AllDirectories</span>)
<a id="L92"></a><span class="ln">  92</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L93"></a><span class="ln">  93</span>          <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> [])
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> path <span class="hljs-symbol">-&gt;</span>
<a id="L95"></a><span class="ln">  95</span>        <span class="hljs-keyword">let</span> normalized <span class="hljs-symbol">=</span> path.<span class="hljs-title">Replace</span>(&#39;\\&#39;, &#39;<span class="hljs-symbol">/</span>&#39;)
<a id="L96"></a><span class="ln">  96</span>        <span class="hljs-keyword">not</span> (normalized.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;/host/&quot;</span>) <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> (normalized.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;/ref/&quot;</span>))
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.distinct
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortByDescending (<span class="hljs-keyword">fun</span> path <span class="hljs-symbol">-&gt;</span>
<a id="L99"></a><span class="ln">  99</span>        <span class="hljs-keyword">try</span> <span class="hljs-title">File</span>.<span class="hljs-title">GetLastWriteTimeUtc</span> path
<a id="L100"></a><span class="ln"> 100</span>        <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">MinValue</span>)
<a id="L101"></a><span class="ln"> 101</span>  
<a id="L102"></a><span class="ln"> 102</span>    <span class="hljs-comment">/// What is known about one build of SageFs.Core, or why it could not be read.</span>
<a id="L103"></a><span class="ln"> 103</span>    <span class="hljs-comment">///</span>
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-comment">/// A union rather than a record with a catch-all, because &quot;the file could not be read&quot; is a</span>
<a id="L105"></a><span class="ln"> 105</span>    <span class="hljs-comment">/// case the caller has to answer, not a value to swallow.</span>
<a id="L106"></a><span class="ln"> 106</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">BuildFacts</span> <span class="hljs-symbol">=</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-comment">/// The assembly version, the identity of the build&#39;s bytes (the SHA-256 of the file, hex),</span>
<a id="L108"></a><span class="ln"> 108</span>      <span class="hljs-comment">/// and when the build was written.</span>
<a id="L109"></a><span class="ln"> 109</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Known</span> <span class="hljs-keyword">of</span> version<span class="hljs-symbol">:</span> <span class="hljs-title">Version</span> <span class="hljs-symbol">*</span> buildId<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> builtAt<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L110"></a><span class="ln"> 110</span>      <span class="hljs-comment">/// The file could not be read: it is missing, unreadable, or not a file.</span>
<a id="L111"></a><span class="ln"> 111</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unreadable</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L112"></a><span class="ln"> 112</span>  
<a id="L113"></a><span class="ln"> 113</span>    <span class="hljs-comment">/// The identity of a build&#39;s bytes: the SHA-256 of the file, hex. A file copy keeps these</span>
<a id="L114"></a><span class="ln"> 114</span>    <span class="hljs-comment">/// bytes, so a project that references the Core carries the daemon&#39;s own build and the two</span>
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-comment">/// ids match.</span>
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-keyword">let</span> buildIdOf (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-title">File</span>.<span class="hljs-title">ReadAllBytes</span> path
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">SHA256</span>.<span class="hljs-title">HashData</span>
<a id="L119"></a><span class="ln"> 119</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Convert</span>.<span class="hljs-title">ToHexString</span>
<a id="L120"></a><span class="ln"> 120</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">fun</span> hex <span class="hljs-symbol">-&gt;</span> hex.<span class="hljs-title">ToLowerInvariant</span>()
<a id="L121"></a><span class="ln"> 121</span>  
<a id="L122"></a><span class="ln"> 122</span>    <span class="hljs-comment">/// What is known about the build at `path`, or why it could not be read.</span>
<a id="L123"></a><span class="ln"> 123</span>    <span class="hljs-keyword">let</span> factsOf (path<span class="hljs-symbol">:</span> string) (version<span class="hljs-symbol">:</span> <span class="hljs-title">Version</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">BuildFacts</span> <span class="hljs-symbol">=</span>
<a id="L124"></a><span class="ln"> 124</span>      <span class="hljs-keyword">try</span>
<a id="L125"></a><span class="ln"> 125</span>        <span class="hljs-title">Known</span>(version, buildIdOf path, <span class="hljs-title">File</span>.<span class="hljs-title">GetLastWriteTimeUtc</span> path)
<a id="L126"></a><span class="ln"> 126</span>      <span class="hljs-keyword">with</span>
<a id="L127"></a><span class="ln"> 127</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Unreadable</span> ex.<span class="hljs-title">Message</span>
<a id="L128"></a><span class="ln"> 128</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">UnauthorizedAccessException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Unreadable</span> ex.<span class="hljs-title">Message</span>
<a id="L129"></a><span class="ln"> 129</span>  
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-comment">/// Decide whether to adopt a candidate build of SageFs.Core against the running daemon&#39;s own.</span>
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-comment">///</span>
<a id="L132"></a><span class="ln"> 132</span>    <span class="hljs-comment">/// Three answers, each answering a different question, and a candidate has to satisfy all of</span>
<a id="L133"></a><span class="ln"> 133</span>    <span class="hljs-comment">/// them.</span>
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-comment">///</span>
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-comment">/// The VERSION is what the API contract is checked against, and an EQUAL version is the</span>
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-comment">/// dogfooding case, not a coincidence to be suspicious of: the user edited SageFs.Core,</span>
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-comment">/// `dotnet build` on the session project rebuilt Core (and, via ProjectReference, the daemon&#39;s</span>
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-comment">/// own binaries too) — within that window both builds are one build, and the project&#39;s copy is</span>
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-comment">/// exactly the code the user wants running. Only a genuinely DIFFERENT version is refused.</span>
<a id="L140"></a><span class="ln"> 140</span>    <span class="hljs-comment">///</span>
<a id="L141"></a><span class="ln"> 141</span>    <span class="hljs-comment">/// The BYTES say whether the two are the same build. A project that simply references the</span>
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-comment">/// Core carries a copy of the daemon&#39;s own build, and the copy is the same code whatever the</span>
<a id="L143"></a><span class="ln"> 143</span>    <span class="hljs-comment">/// clock says about when it was written.</span>
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-comment">///</span>
<a id="L145"></a><span class="ln"> 145</span>    <span class="hljs-comment">/// The CLOCK says which of two different builds is newer, and it is what catches a stale copy.</span>
<a id="L146"></a><span class="ln"> 146</span>    <span class="hljs-comment">/// A project whose `bin` still holds the Core from before the daemon was built has the SAME</span>
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-comment">/// version and OLDER code, and the version check waves it through; the worker then loads that</span>
<a id="L148"></a><span class="ln"> 148</span>    <span class="hljs-comment">/// older Core and dies inside the product, not at the boundary, with a MissingMethodException</span>
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-comment">/// for a method the daemon&#39;s own code calls. Measured: such a session never reaches Ready, and</span>
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-comment">/// the failure is a stack trace in a worker log rather than a refusal the user can read.</span>
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-comment">///</span>
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-comment">/// So: the same bytes are adopted whatever the clock says (a copy of the daemon&#39;s own build);</span>
<a id="L153"></a><span class="ln"> 153</span>    <span class="hljs-comment">/// a different, NEWER build is adopted (the rebuild the user just made); a different, OLDER</span>
<a id="L154"></a><span class="ln"> 154</span>    <span class="hljs-comment">/// build is refused (a stale copy). Comparing the bytes alone would refuse the dogfooding</span>
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-comment">/// case, and the clock alone would refuse a project that merely references the Core.</span>
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-keyword">let</span> decide (host<span class="hljs-symbol">:</span> <span class="hljs-title">BuildFacts</span>) (candidatePath<span class="hljs-symbol">:</span> string) (candidate<span class="hljs-symbol">:</span> <span class="hljs-title">BuildFacts</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Adoption</span> <span class="hljs-symbol">=</span>
<a id="L157"></a><span class="ln"> 157</span>      <span class="hljs-keyword">match</span> host, candidate <span class="hljs-keyword">with</span>
<a id="L158"></a><span class="ln"> 158</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Known</span>(hostVersion, hostBuildId, hostBuiltAt), <span class="hljs-title">Known</span>(candidateVersion, candidateBuildId, candidateBuiltAt) <span class="hljs-symbol">-&gt;</span>
<a id="L159"></a><span class="ln"> 159</span>        <span class="hljs-keyword">let</span> sameBytes <span class="hljs-symbol">=</span> hostBuildId <span class="hljs-symbol">=</span> candidateBuildId
<a id="L160"></a><span class="ln"> 160</span>        <span class="hljs-keyword">let</span> newer <span class="hljs-symbol">=</span> candidateBuiltAt <span class="hljs-symbol">&gt;=</span> hostBuiltAt
<a id="L161"></a><span class="ln"> 161</span>        <span class="hljs-keyword">match</span> candidateVersion <span class="hljs-symbol">=</span> hostVersion, sameBytes, newer <span class="hljs-keyword">with</span>
<a id="L162"></a><span class="ln"> 162</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Adoption</span>.<span class="hljs-title">Adopted</span> candidatePath
<a id="L163"></a><span class="ln"> 163</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, <span class="hljs-literal">false</span>, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Adoption</span>.<span class="hljs-title">Adopted</span> candidatePath
<a id="L164"></a><span class="ln"> 164</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _, _ <span class="hljs-symbol">-&gt;</span>
<a id="L165"></a><span class="ln"> 165</span>          <span class="hljs-title">Adoption</span>.<span class="hljs-title">Refused</span>(
<a id="L166"></a><span class="ln"> 166</span>            sprintf
<a id="L167"></a><span class="ln"> 167</span>              <span class="hljs-string">&quot;The running SageFs daemon (SageFs.Core %s) and the session project&#39;s own build (SageFs.Core %s, read from %s) come from different builds, so rebuild one to match the other, then retry. When the project uses the SageFs package, update the package to the daemon&#39;s version and run `dotnet build` on the project, or update the daemon with `sagefs stop` and `dotnet tool update --global SageFs`. On a checkout of SageFs itself, install the checkout as the daemon: `dotnet fsi scripts/install-local.fsx -- --build --force`. If that path is not the checkout you meant, the project path was resolved somewhere else: pass an absolute path.&quot;</span>
<a id="L168"></a><span class="ln"> 168</span>              (hostVersion.<span class="hljs-title">ToString</span>())
<a id="L169"></a><span class="ln"> 169</span>              (candidateVersion.<span class="hljs-title">ToString</span>())
<a id="L170"></a><span class="ln"> 170</span>              (<span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> candidatePath))
<a id="L171"></a><span class="ln"> 171</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, <span class="hljs-literal">false</span>, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L172"></a><span class="ln"> 172</span>          <span class="hljs-title">Adoption</span>.<span class="hljs-title">Refused</span>(
<a id="L173"></a><span class="ln"> 173</span>            sprintf
<a id="L174"></a><span class="ln"> 174</span>              <span class="hljs-string">&quot;The session project&#39;s own build of SageFs.Core (read from %s) carries the same version as the running daemon&#39;s (SageFs.Core %s) but it is an OLDER build, so a worker that loaded it would fail on a method the daemon&#39;s own code calls. Rebuild the project so its SageFs.Core.dll is the one the daemon was built from, then retry.&quot;</span>
<a id="L175"></a><span class="ln"> 175</span>              (<span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> candidatePath)
<a id="L176"></a><span class="ln"> 176</span>              (hostVersion.<span class="hljs-title">ToString</span>()))
<a id="L177"></a><span class="ln"> 177</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unreadable</span> reason, _ <span class="hljs-symbol">-&gt;</span>
<a id="L178"></a><span class="ln"> 178</span>        <span class="hljs-title">Adoption</span>.<span class="hljs-title">Refused</span>(
<a id="L179"></a><span class="ln"> 179</span>          sprintf
<a id="L180"></a><span class="ln"> 180</span>            <span class="hljs-string">&quot;The running daemon&#39;s own SageFs.Core could not be read, so it cannot say whether the session project&#39;s build is the same one: %s&quot;</span>
<a id="L181"></a><span class="ln"> 181</span>            reason)
<a id="L182"></a><span class="ln"> 182</span>      <span class="hljs-symbol">|</span> _, <span class="hljs-title">Unreadable</span> reason <span class="hljs-symbol">-&gt;</span>
<a id="L183"></a><span class="ln"> 183</span>        <span class="hljs-title">Adoption</span>.<span class="hljs-title">Refused</span>(
<a id="L184"></a><span class="ln"> 184</span>          sprintf
<a id="L185"></a><span class="ln"> 185</span>            <span class="hljs-string">&quot;The session project&#39;s own build of SageFs.Core (read from %s) could not be read, so the daemon cannot say whether it is the same build the daemon was made from: %s&quot;</span>
<a id="L186"></a><span class="ln"> 186</span>            (<span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> candidatePath)
<a id="L187"></a><span class="ln"> 187</span>            reason)
<a id="L188"></a><span class="ln"> 188</span>  
<a id="L189"></a><span class="ln"> 189</span>    <span class="hljs-comment">/// Whether a project&#39;s copy of the Core is a STALE one: the same version as the daemon&#39;s, different bytes, written before the</span>
<a id="L190"></a><span class="ln"> 190</span>    <span class="hljs-comment">/// daemon&#39;s build. It is the case `decide` refuses as an &quot;OLDER build&quot; (a property test holds the two together), named here so the</span>
<a id="L191"></a><span class="ln"> 191</span>    <span class="hljs-comment">/// daemon can act on it before it comes to a refusal. An unreadable build is not stale: the refusal for that says why, and a</span>
<a id="L192"></a><span class="ln"> 192</span>    <span class="hljs-comment">/// rebuild would not help.</span>
<a id="L193"></a><span class="ln"> 193</span>    <span class="hljs-keyword">let</span> isStaleCopy (host<span class="hljs-symbol">:</span> <span class="hljs-title">BuildFacts</span>) (candidate<span class="hljs-symbol">:</span> <span class="hljs-title">BuildFacts</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L194"></a><span class="ln"> 194</span>      <span class="hljs-keyword">match</span> host, candidate <span class="hljs-keyword">with</span>
<a id="L195"></a><span class="ln"> 195</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Known</span>(hostVersion, hostBuildId, hostBuiltAt), <span class="hljs-title">Known</span>(candidateVersion, candidateBuildId, candidateBuiltAt) <span class="hljs-symbol">-&gt;</span>
<a id="L196"></a><span class="ln"> 196</span>        candidateVersion <span class="hljs-symbol">=</span> hostVersion <span class="hljs-symbol">&amp;&amp;</span> candidateBuildId <span class="hljs-symbol">&lt;&gt;</span> hostBuildId <span class="hljs-symbol">&amp;&amp;</span> candidateBuiltAt <span class="hljs-symbol">&lt;</span> hostBuiltAt
<a id="L197"></a><span class="ln"> 197</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Known</span> _, <span class="hljs-title">Unreadable</span> _
<a id="L198"></a><span class="ln"> 198</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unreadable</span> _, <span class="hljs-title">Known</span> _
<a id="L199"></a><span class="ln"> 199</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unreadable</span> _, <span class="hljs-title">Unreadable</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L200"></a><span class="ln"> 200</span>  
<a id="L201"></a><span class="ln"> 201</span>    <span class="hljs-comment">/// The files among `candidates` that are stale copies. `versionOf` reads a file&#39;s assembly version, and a file whose version</span>
<a id="L202"></a><span class="ln"> 202</span>    <span class="hljs-comment">/// cannot be read is left out, because removing it would be a guess.</span>
<a id="L203"></a><span class="ln"> 203</span>    <span class="hljs-keyword">let</span> staleCopies (versionOf<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Version</span> option) (host<span class="hljs-symbol">:</span> <span class="hljs-title">BuildFacts</span>) (candidates<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L204"></a><span class="ln"> 204</span>      candidates
<a id="L205"></a><span class="ln"> 205</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> path <span class="hljs-symbol">-&gt;</span>
<a id="L206"></a><span class="ln"> 206</span>        <span class="hljs-keyword">match</span> versionOf path <span class="hljs-keyword">with</span>
<a id="L207"></a><span class="ln"> 207</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> version <span class="hljs-symbol">-&gt;</span> isStaleCopy host (factsOf path version)
<a id="L208"></a><span class="ln"> 208</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>)
<a id="L209"></a><span class="ln"> 209</span>  
<a id="L210"></a><span class="ln"> 210</span>    <span class="hljs-comment">/// The stale copies among `candidates` (newest first), but only when the NEWEST one is stale, because that is the copy a spawn</span>
<a id="L211"></a><span class="ln"> 211</span>    <span class="hljs-comment">/// judges. An older stale copy beside a good newest one is left where it is: a build that regenerates it would make every create</span>
<a id="L212"></a><span class="ln"> 212</span>    <span class="hljs-comment">/// remove it and rebuild the project for nothing.</span>
<a id="L213"></a><span class="ln"> 213</span>    <span class="hljs-keyword">let</span> staleCopiesWhenNewestIs (versionOf<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Version</span> option) (host<span class="hljs-symbol">:</span> <span class="hljs-title">BuildFacts</span>) (candidates<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L214"></a><span class="ln"> 214</span>      <span class="hljs-keyword">match</span> candidates <span class="hljs-keyword">with</span>
<a id="L215"></a><span class="ln"> 215</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> []
<a id="L216"></a><span class="ln"> 216</span>      <span class="hljs-symbol">|</span> newest <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L217"></a><span class="ln"> 217</span>        <span class="hljs-keyword">match</span> staleCopies versionOf host [ newest ] <span class="hljs-keyword">with</span>
<a id="L218"></a><span class="ln"> 218</span>        <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> []
<a id="L219"></a><span class="ln"> 219</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span> staleCopies versionOf host candidates
<a id="L220"></a><span class="ln"> 220</span>  
<a id="L221"></a><span class="ln"> 221</span>    <span class="hljs-comment">/// What happened to one stale copy.</span>
<a id="L222"></a><span class="ln"> 222</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L223"></a><span class="ln"> 223</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Removal</span> <span class="hljs-symbol">=</span>
<a id="L224"></a><span class="ln"> 224</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Removed</span>
<a id="L225"></a><span class="ln"> 225</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotRemoved</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L226"></a><span class="ln"> 226</span>  
<a id="L227"></a><span class="ln"> 227</span>    <span class="hljs-comment">/// Removes the given files, each reported with whether it went. A file that is already gone counts as removed. A copy that</span>
<a id="L228"></a><span class="ln"> 228</span>    <span class="hljs-comment">/// cannot be removed (a lock, a permission) is reported with its reason and left, and the session&#39;s own refusal then names it.</span>
<a id="L229"></a><span class="ln"> 229</span>    <span class="hljs-keyword">let</span> removeCopies (paths<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> <span class="hljs-title">Removal</span>) list <span class="hljs-symbol">=</span>
<a id="L230"></a><span class="ln"> 230</span>      paths
<a id="L231"></a><span class="ln"> 231</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> path <span class="hljs-symbol">-&gt;</span>
<a id="L232"></a><span class="ln"> 232</span>        <span class="hljs-keyword">try</span>
<a id="L233"></a><span class="ln"> 233</span>          <span class="hljs-title">File</span>.<span class="hljs-title">Delete</span> path
<a id="L234"></a><span class="ln"> 234</span>          path, <span class="hljs-title">Removal</span>.<span class="hljs-title">Removed</span>
<a id="L235"></a><span class="ln"> 235</span>        <span class="hljs-keyword">with</span>
<a id="L236"></a><span class="ln"> 236</span>        <span class="hljs-comment">// File.Delete is silent about a missing file but throws when the whole directory is gone; both mean &quot;nothing left to remove&quot;.</span>
<a id="L237"></a><span class="ln"> 237</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">DirectoryNotFoundException</span> <span class="hljs-symbol">-&gt;</span> path, <span class="hljs-title">Removal</span>.<span class="hljs-title">Removed</span>
<a id="L238"></a><span class="ln"> 238</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">IOException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> path, <span class="hljs-title">Removal</span>.<span class="hljs-title">NotRemoved</span> ex.<span class="hljs-title">Message</span>
<a id="L239"></a><span class="ln"> 239</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">UnauthorizedAccessException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> path, <span class="hljs-title">Removal</span>.<span class="hljs-title">NotRemoved</span> ex.<span class="hljs-title">Message</span>)
<a id="L240"></a><span class="ln"> 240</span>  
<a id="L241"></a><span class="ln"> 241</span>    <span class="hljs-comment">/// The stale copies of the Core under these projects&#39; `bin` trees, measured against the running daemon&#39;s own build.</span>
<a id="L242"></a><span class="ln"> 242</span>    <span class="hljs-keyword">let</span> daemonStaleCopies (sharedDaemonBaseDir<span class="hljs-symbol">:</span> string) (hostVersion<span class="hljs-symbol">:</span> <span class="hljs-title">Version</span>) (projects<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L243"></a><span class="ln"> 243</span>      <span class="hljs-keyword">let</span> host <span class="hljs-symbol">=</span> factsOf (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(sharedDaemonBaseDir, assemblyName <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.dll&quot;</span>)) hostVersion
<a id="L244"></a><span class="ln"> 244</span>      <span class="hljs-comment">// A file that is not a readable assembly has no version to compare, and is left alone.</span>
<a id="L245"></a><span class="ln"> 245</span>      <span class="hljs-keyword">let</span> versionOf (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Version</span> option <span class="hljs-symbol">=</span>
<a id="L246"></a><span class="ln"> 246</span>        <span class="hljs-keyword">try</span> <span class="hljs-title">Some</span>(<span class="hljs-title">AssemblyName</span>.<span class="hljs-title">GetAssemblyName</span>(path).<span class="hljs-title">Version</span>)
<a id="L247"></a><span class="ln"> 247</span>        <span class="hljs-keyword">with</span>
<a id="L248"></a><span class="ln"> 248</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">BadImageFormatException</span>
<a id="L249"></a><span class="ln"> 249</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">IOException</span>
<a id="L250"></a><span class="ln"> 250</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">UnauthorizedAccessException</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L251"></a><span class="ln"> 251</span>      staleCopiesWhenNewestIs versionOf host (findCandidates (projectDirsOf projects))
<a id="L252"></a><span class="ln"> 252</span>  
<a id="L253"></a><span class="ln"> 253</span>    <span class="hljs-comment">/// Before a session is created: remove the stale copies of the Core under its projects and return the paths removed, so the</span>
<a id="L254"></a><span class="ln"> 254</span>    <span class="hljs-comment">/// caller rebuilds those projects (the build writes back a copy that matches the daemon). The daemon&#39;s own build and version are</span>
<a id="L255"></a><span class="ln"> 255</span>    <span class="hljs-comment">/// the ones this assembly is running as, the same pair the worker spawn measures against. A copy that could not be removed is</span>
<a id="L256"></a><span class="ln"> 256</span>    <span class="hljs-comment">/// logged and left, and the spawn&#39;s refusal then names it.</span>
<a id="L257"></a><span class="ln"> 257</span>    <span class="hljs-keyword">let</span> removeStaleCopiesFor (projects<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L258"></a><span class="ln"> 258</span>      <span class="hljs-keyword">let</span> hostVersion <span class="hljs-symbol">=</span> <span class="hljs-title">Assembly</span>.<span class="hljs-title">GetExecutingAssembly</span>().<span class="hljs-title">GetName</span>().<span class="hljs-title">Version</span>
<a id="L259"></a><span class="ln"> 259</span>      <span class="hljs-keyword">let</span> stale <span class="hljs-symbol">=</span> daemonStaleCopies <span class="hljs-title">AppContext</span>.<span class="hljs-title">BaseDirectory</span> hostVersion projects
<a id="L260"></a><span class="ln"> 260</span>      removeCopies stale
<a id="L261"></a><span class="ln"> 261</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> (path, outcome) <span class="hljs-symbol">-&gt;</span>
<a id="L262"></a><span class="ln"> 262</span>        <span class="hljs-keyword">match</span> outcome <span class="hljs-keyword">with</span>
<a id="L263"></a><span class="ln"> 263</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Removal</span>.<span class="hljs-title">Removed</span> <span class="hljs-symbol">-&gt;</span>
<a id="L264"></a><span class="ln"> 264</span>          <span class="hljs-title">Log</span>.info <span class="hljs-string">&quot;[HostCoreAdoption] removed %s, an older build of this daemon&#39;s SageFs.Core; the project is rebuilt so it carries the daemon&#39;s&quot;</span> path
<a id="L265"></a><span class="ln"> 265</span>          <span class="hljs-title">Some</span> path
<a id="L266"></a><span class="ln"> 266</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Removal</span>.<span class="hljs-title">NotRemoved</span> why <span class="hljs-symbol">-&gt;</span>
<a id="L267"></a><span class="ln"> 267</span>          <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[HostCoreAdoption] %s is an older build of this daemon&#39;s SageFs.Core and could not be removed: %s&quot;</span> path why
<a id="L268"></a><span class="ln"> 268</span>          <span class="hljs-title">None</span>)
<a id="L269"></a><span class="ln"> 269</span>  
<a id="L270"></a><span class="ln"> 270</span>    <span class="hljs-comment">/// Copies `sharedHostDir` into a fresh `&lt;privateRoot&gt;/host/` directory and</span>
<a id="L271"></a><span class="ln"> 271</span>    <span class="hljs-comment">/// substitutes `SageFs.Core.dll` (+ `.pdb`, if either side has one) with</span>
<a id="L272"></a><span class="ln"> 272</span>    <span class="hljs-comment">/// `candidatePath`. Every other file (including `host-manifest.json`, so</span>
<a id="L273"></a><span class="ln"> 273</span>    <span class="hljs-comment">/// the host&#39;s own fail-closed startup check still passes) is copied</span>
<a id="L274"></a><span class="ln"> 274</span>    <span class="hljs-comment">/// through unchanged. Never mutates `sharedHostDir` itself.</span>
<a id="L275"></a><span class="ln"> 275</span>    <span class="hljs-keyword">let</span> materialize (sharedHostDir<span class="hljs-symbol">:</span> string) (privateRoot<span class="hljs-symbol">:</span> string) (candidatePath<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L276"></a><span class="ln"> 276</span>      <span class="hljs-keyword">let</span> privateHostDir <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(privateRoot, <span class="hljs-string">&quot;host&quot;</span>)
<a id="L277"></a><span class="ln"> 277</span>      <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span> privateHostDir <span class="hljs-symbol">|&gt;</span> ignore
<a id="L278"></a><span class="ln"> 278</span>      <span class="hljs-keyword">for</span> file <span class="hljs-keyword">in</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">GetFiles</span>(sharedHostDir, <span class="hljs-string">&quot;*&quot;</span>, <span class="hljs-title">SearchOption</span>.<span class="hljs-title">AllDirectories</span>) <span class="hljs-keyword">do</span>
<a id="L279"></a><span class="ln"> 279</span>        <span class="hljs-keyword">let</span> relative <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetRelativePath</span>(sharedHostDir, file)
<a id="L280"></a><span class="ln"> 280</span>        <span class="hljs-keyword">let</span> dest <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(privateHostDir, relative)
<a id="L281"></a><span class="ln"> 281</span>        <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> dest) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L282"></a><span class="ln"> 282</span>        <span class="hljs-title">File</span>.<span class="hljs-title">Copy</span>(file, dest, <span class="hljs-literal">true</span>)
<a id="L283"></a><span class="ln"> 283</span>      <span class="hljs-keyword">let</span> destDll <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(privateHostDir, assemblyName <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.dll&quot;</span>)
<a id="L284"></a><span class="ln"> 284</span>      <span class="hljs-title">File</span>.<span class="hljs-title">Copy</span>(candidatePath, destDll, <span class="hljs-literal">true</span>)
<a id="L285"></a><span class="ln"> 285</span>      <span class="hljs-keyword">let</span> destPdb <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">ChangeExtension</span>(destDll, <span class="hljs-string">&quot;.pdb&quot;</span>)
<a id="L286"></a><span class="ln"> 286</span>      <span class="hljs-keyword">let</span> candidatePdb <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">ChangeExtension</span>(candidatePath, <span class="hljs-string">&quot;.pdb&quot;</span>)
<a id="L287"></a><span class="ln"> 287</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> candidatePdb <span class="hljs-keyword">with</span>
<a id="L288"></a><span class="ln"> 288</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">File</span>.<span class="hljs-title">Copy</span>(candidatePdb, destPdb, <span class="hljs-literal">true</span>)
<a id="L289"></a><span class="ln"> 289</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L290"></a><span class="ln"> 290</span>        <span class="hljs-comment">// The shared host&#39;s own .pdb (just copied through above) would</span>
<a id="L291"></a><span class="ln"> 291</span>        <span class="hljs-comment">// otherwise describe the WRONG dll&#39;s symbols — remove it rather than</span>
<a id="L292"></a><span class="ln"> 292</span>        <span class="hljs-comment">// leave a mismatched pdb next to the substituted dll.</span>
<a id="L293"></a><span class="ln"> 293</span>        <span class="hljs-keyword">try</span> <span class="hljs-title">File</span>.<span class="hljs-title">Delete</span> destPdb <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L294"></a><span class="ln"> 294</span>  
<a id="L295"></a><span class="ln"> 295</span>    <span class="hljs-comment">/// Best-effort recursive delete of a private launch root, once the worker</span>
<a id="L296"></a><span class="ln"> 296</span>    <span class="hljs-comment">/// process using it has exited. Idempotent: a root that is already gone</span>
<a id="L297"></a><span class="ln"> 297</span>    <span class="hljs-comment">/// (or was never created) is not an error.</span>
<a id="L298"></a><span class="ln"> 298</span>    <span class="hljs-keyword">let</span> cleanup (privateRoot<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L299"></a><span class="ln"> 299</span>      <span class="hljs-keyword">try</span>
<a id="L300"></a><span class="ln"> 300</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> privateRoot <span class="hljs-keyword">with</span>
<a id="L301"></a><span class="ln"> 301</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Delete</span>(privateRoot, <span class="hljs-literal">true</span>)
<a id="L302"></a><span class="ln"> 302</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L303"></a><span class="ln"> 303</span>      <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L304"></a><span class="ln"> 304</span>  
<a id="L305"></a><span class="ln"> 305</span>    <span class="hljs-comment">/// What a launch plan says about a project&#39;s own SageFs.Core beyond the plan itself.</span>
<a id="L306"></a><span class="ln"> 306</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L307"></a><span class="ln"> 307</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">AdoptionNote</span> <span class="hljs-symbol">=</span>
<a id="L308"></a><span class="ln"> 308</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NothingToSay</span>
<a id="L309"></a><span class="ln"> 309</span>      <span class="hljs-comment">/// A project&#39;s SageFs.Core was found and NOT adopted: the worker runs the daemon&#39;s own build instead, for this reason.</span>
<a id="L310"></a><span class="ln"> 310</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotAdopted</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L311"></a><span class="ln"> 311</span>  
<a id="L312"></a><span class="ln"> 312</span>    <span class="hljs-comment">/// The outcome of resolving where a worker should launch from: the</span>
<a id="L313"></a><span class="ln"> 313</span>    <span class="hljs-comment">/// directory to pass to `Args.resolveHostLaunch`, an optional cleanup</span>
<a id="L314"></a><span class="ln"> 314</span>    <span class="hljs-comment">/// action the caller must run once the spawned process exits, and — when a</span>
<a id="L315"></a><span class="ln"> 315</span>    <span class="hljs-comment">/// session project&#39;s own SageFs.Core was adopted — the identity</span>
<a id="L316"></a><span class="ln"> 316</span>    <span class="hljs-comment">/// `(assemblyVersion, originalBuildWriteTimeUtc)` of that adopted build.</span>
<a id="L317"></a><span class="ln"> 317</span>    <span class="hljs-comment">/// `AdoptedCore` is the ground truth for the self-host staleness signal:</span>
<a id="L318"></a><span class="ln"> 318</span>    <span class="hljs-comment">/// it is exactly what the worker loaded, captured before the process</span>
<a id="L319"></a><span class="ln"> 319</span>    <span class="hljs-comment">/// existed, so a later rebuild on disk can be compared against it.</span>
<a id="L320"></a><span class="ln"> 320</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">LaunchPlan</span> <span class="hljs-symbol">=</span> {
<a id="L321"></a><span class="ln"> 321</span>      <span class="hljs-title">LaunchRoot</span><span class="hljs-symbol">:</span> string
<a id="L322"></a><span class="ln"> 322</span>      <span class="hljs-title">Cleanup</span><span class="hljs-symbol">:</span> (unit <span class="hljs-symbol">-&gt;</span> unit) option
<a id="L323"></a><span class="ln"> 323</span>      <span class="hljs-title">AdoptedCore</span><span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> <span class="hljs-title">DateTime</span>) option
<a id="L324"></a><span class="ln"> 324</span>      <span class="hljs-comment">/// Whether a project&#39;s own SageFs.Core was found and left out, and why.</span>
<a id="L325"></a><span class="ln"> 325</span>      <span class="hljs-title">Note</span><span class="hljs-symbol">:</span> <span class="hljs-title">AdoptionNote</span>
<a id="L326"></a><span class="ln"> 326</span>    }
<a id="L327"></a><span class="ln"> 327</span>  
<a id="L328"></a><span class="ln"> 328</span>    <span class="hljs-comment">/// Whether a project&#39;s own build of the Core can stand in the daemon&#39;s host directory.</span>
<a id="L329"></a><span class="ln"> 329</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L330"></a><span class="ln"> 330</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">SurfaceVerdict</span> <span class="hljs-symbol">=</span>
<a id="L331"></a><span class="ln"> 331</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Compatible</span>
<a id="L332"></a><span class="ln"> 332</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Incompatible</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L333"></a><span class="ln"> 333</span>  
<a id="L334"></a><span class="ln"> 334</span>    <span class="hljs-comment">/// The path of a project&#39;s own build of the Core that is up for adoption, as against the daemon&#39;s own copy it is</span>
<a id="L335"></a><span class="ln"> 335</span>    <span class="hljs-comment">/// compared with.</span>
<a id="L336"></a><span class="ln"> 336</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CandidateCore</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CandidateCore</span> <span class="hljs-keyword">of</span> path<span class="hljs-symbol">:</span> string
<a id="L337"></a><span class="ln"> 337</span>  
<a id="L338"></a><span class="ln"> 338</span>    <span class="hljs-comment">/// The daemon&#39;s host directory holds a SageFs.Host.dll that was compiled against the SageFs.Core beside it. A Core of</span>
<a id="L339"></a><span class="ln"> 339</span>    <span class="hljs-comment">/// another public shape is not a drop-in for it, whatever its version says: the version moves on a release push and a</span>
<a id="L340"></a><span class="ln"> 340</span>    <span class="hljs-comment">/// worktree&#39;s Core, edited since, carries the same one. A union whose cases moved has new tags, the host&#39;s `match` on the</span>
<a id="L341"></a><span class="ln"> 341</span>    <span class="hljs-comment">/// old tags casts a message to the wrong case, and every route of the worker answers 500 (reproduced 2026-11-07 with two</span>
<a id="L342"></a><span class="ln"> 342</span>    <span class="hljs-comment">/// `WorkerMessage` cases swapped). So the two surfaces are compared, and a Core that differs, or whose shape cannot be</span>
<a id="L343"></a><span class="ln"> 343</span>    <span class="hljs-comment">/// read, is left out: the worker runs the daemon&#39;s own Core and the REPL still loads the project&#39;s.</span>
<a id="L344"></a><span class="ln"> 344</span>    <span class="hljs-keyword">let</span> surfaceVerdict (hostCorePath<span class="hljs-symbol">:</span> string) (candidate<span class="hljs-symbol">:</span> <span class="hljs-title">CandidateCore</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SurfaceVerdict</span> <span class="hljs-symbol">=</span>
<a id="L345"></a><span class="ln"> 345</span>      <span class="hljs-keyword">let</span> (<span class="hljs-title">CandidateCore</span> candidatePath) <span class="hljs-symbol">=</span> candidate
<a id="L346"></a><span class="ln"> 346</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">CoreSurface</span>.surfaceOfFileCached hostCorePath, <span class="hljs-title">CoreSurface</span>.surfaceOfFileCached candidatePath <span class="hljs-keyword">with</span>
<a id="L347"></a><span class="ln"> 347</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CoreSurface</span>.<span class="hljs-title">SurfaceReading</span>.<span class="hljs-title">Read</span> host, <span class="hljs-title">CoreSurface</span>.<span class="hljs-title">SurfaceReading</span>.<span class="hljs-title">Read</span> candidate <span class="hljs-symbol">-&gt;</span>
<a id="L348"></a><span class="ln"> 348</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">CoreSurface</span>.compareSurfaces host candidate <span class="hljs-keyword">with</span>
<a id="L349"></a><span class="ln"> 349</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CoreSurface</span>.<span class="hljs-title">SurfaceChange</span>.<span class="hljs-title">Unchanged</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SurfaceVerdict</span>.<span class="hljs-title">Compatible</span>
<a id="L350"></a><span class="ln"> 350</span>        <span class="hljs-symbol">|</span> change <span class="hljs-symbol">-&gt;</span>
<a id="L351"></a><span class="ln"> 351</span>          <span class="hljs-title">SurfaceVerdict</span>.<span class="hljs-title">Incompatible</span>(
<a id="L352"></a><span class="ln"> 352</span>            sprintf
<a id="L353"></a><span class="ln"> 353</span>              <span class="hljs-string">&quot;The session project&#39;s SageFs.Core (read from %s) has a different public shape from the SageFs.Core the daemon&#39;s worker host was built against (%s), so the worker runs the daemon&#39;s own SageFs.Core and the REPL loads the project&#39;s. To run the worker on this build as well, install it as the daemon: dotnet fsi scripts/install-local.fsx -- --build --force&quot;</span>
<a id="L354"></a><span class="ln"> 354</span>              (<span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> candidatePath)
<a id="L355"></a><span class="ln"> 355</span>              (<span class="hljs-title">CoreSurface</span>.describeChange change))
<a id="L356"></a><span class="ln"> 356</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CoreSurface</span>.<span class="hljs-title">SurfaceReading</span>.<span class="hljs-title">Unreadable</span> why, _ <span class="hljs-symbol">-&gt;</span>
<a id="L357"></a><span class="ln"> 357</span>        <span class="hljs-title">SurfaceVerdict</span>.<span class="hljs-title">Incompatible</span>(
<a id="L358"></a><span class="ln"> 358</span>          sprintf
<a id="L359"></a><span class="ln"> 359</span>            <span class="hljs-string">&quot;The shape of the daemon&#39;s own SageFs.Core (%s) could not be read (%s), so the session project&#39;s build (read from %s) was not adopted and the worker runs the daemon&#39;s own SageFs.Core.&quot;</span>
<a id="L360"></a><span class="ln"> 360</span>            hostCorePath why (<span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> candidatePath))
<a id="L361"></a><span class="ln"> 361</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CoreSurface</span>.<span class="hljs-title">SurfaceReading</span>.<span class="hljs-title">Read</span> _, <span class="hljs-title">CoreSurface</span>.<span class="hljs-title">SurfaceReading</span>.<span class="hljs-title">Unreadable</span> why <span class="hljs-symbol">-&gt;</span>
<a id="L362"></a><span class="ln"> 362</span>        <span class="hljs-title">SurfaceVerdict</span>.<span class="hljs-title">Incompatible</span>(
<a id="L363"></a><span class="ln"> 363</span>          sprintf
<a id="L364"></a><span class="ln"> 364</span>            <span class="hljs-string">&quot;The shape of the session project&#39;s SageFs.Core (read from %s) could not be read (%s), so it was not adopted and the worker runs the daemon&#39;s own SageFs.Core.&quot;</span>
<a id="L365"></a><span class="ln"> 365</span>            (<span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> candidatePath) why)
<a id="L366"></a><span class="ln"> 366</span>  
<a id="L367"></a><span class="ln"> 367</span>    <span class="hljs-comment">/// What each live session&#39;s last spawn said about its project&#39;s SageFs.Core, with a token for the spawn that said it. A</span>
<a id="L368"></a><span class="ln"> 368</span>    <span class="hljs-comment">/// session that adopted its Core, or has none of its own, has no entry. The spawn&#39;s own exit removes its entry</span>
<a id="L369"></a><span class="ln"> 369</span>    <span class="hljs-comment">/// (`forgetNoteOf`), so the book holds one line per live worker with something to say.</span>
<a id="L370"></a><span class="ln"> 370</span>    <span class="hljs-keyword">let</span> notes <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Concurrent</span>.<span class="hljs-title">ConcurrentDictionary</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">Guid</span> <span class="hljs-symbol">*</span> string<span class="hljs-symbol">&gt;</span>()
<a id="L371"></a><span class="ln"> 371</span>  
<a id="L372"></a><span class="ln"> 372</span>    <span class="hljs-comment">/// Records what a spawn said, replacing the session&#39;s earlier entry; `NothingToSay` clears it. The token identifies the spawn.</span>
<a id="L373"></a><span class="ln"> 373</span>    <span class="hljs-keyword">let</span> recordNoteForSpawn (sessionId<span class="hljs-symbol">:</span> string) (note<span class="hljs-symbol">:</span> <span class="hljs-title">AdoptionNote</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Guid</span> <span class="hljs-symbol">=</span>
<a id="L374"></a><span class="ln"> 374</span>      <span class="hljs-keyword">let</span> token <span class="hljs-symbol">=</span> <span class="hljs-title">Guid</span>.<span class="hljs-title">NewGuid</span>()
<a id="L375"></a><span class="ln"> 375</span>      <span class="hljs-keyword">match</span> note <span class="hljs-keyword">with</span>
<a id="L376"></a><span class="ln"> 376</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AdoptionNote</span>.<span class="hljs-title">NotAdopted</span> reason <span class="hljs-symbol">-&gt;</span> notes[sessionId] <span class="hljs-symbol">&lt;-</span> (token, reason)
<a id="L377"></a><span class="ln"> 377</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AdoptionNote</span>.<span class="hljs-title">NothingToSay</span> <span class="hljs-symbol">-&gt;</span> notes.<span class="hljs-title">TryRemove</span> sessionId <span class="hljs-symbol">|&gt;</span> ignore
<a id="L378"></a><span class="ln"> 378</span>      token
<a id="L379"></a><span class="ln"> 379</span>  
<a id="L380"></a><span class="ln"> 380</span>    <span class="hljs-keyword">let</span> recordNote (sessionId<span class="hljs-symbol">:</span> string) (note<span class="hljs-symbol">:</span> <span class="hljs-title">AdoptionNote</span>) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span> recordNoteForSpawn sessionId note <span class="hljs-symbol">|&gt;</span> ignore
<a id="L381"></a><span class="ln"> 381</span>  
<a id="L382"></a><span class="ln"> 382</span>    <span class="hljs-comment">/// What the session&#39;s last spawn said, as a status payload and a create reply tell it.</span>
<a id="L383"></a><span class="ln"> 383</span>    <span class="hljs-keyword">let</span> noteFor (sessionId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">AdoptionNote</span> <span class="hljs-symbol">=</span>
<a id="L384"></a><span class="ln"> 384</span>      <span class="hljs-keyword">match</span> notes.<span class="hljs-title">TryGetValue</span> sessionId <span class="hljs-keyword">with</span>
<a id="L385"></a><span class="ln"> 385</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, (_, reason) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AdoptionNote</span>.<span class="hljs-title">NotAdopted</span> reason
<a id="L386"></a><span class="ln"> 386</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AdoptionNote</span>.<span class="hljs-title">NothingToSay</span>
<a id="L387"></a><span class="ln"> 387</span>  
<a id="L388"></a><span class="ln"> 388</span>    <span class="hljs-keyword">let</span> forgetNote (sessionId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span> notes.<span class="hljs-title">TryRemove</span> sessionId <span class="hljs-symbol">|&gt;</span> ignore
<a id="L389"></a><span class="ln"> 389</span>  
<a id="L390"></a><span class="ln"> 390</span>    <span class="hljs-comment">/// Removes the entry only when it is still the one this spawn wrote: a restart records a newer spawn before the old</span>
<a id="L391"></a><span class="ln"> 391</span>    <span class="hljs-comment">/// worker&#39;s exit is seen, and that exit must not erase the newer entry.</span>
<a id="L392"></a><span class="ln"> 392</span>    <span class="hljs-keyword">let</span> forgetNoteOf (sessionId<span class="hljs-symbol">:</span> string) (token<span class="hljs-symbol">:</span> <span class="hljs-title">Guid</span>) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L393"></a><span class="ln"> 393</span>      <span class="hljs-keyword">match</span> notes.<span class="hljs-title">TryGetValue</span> sessionId <span class="hljs-keyword">with</span>
<a id="L394"></a><span class="ln"> 394</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, (current, _) <span class="hljs-keyword">when</span> current <span class="hljs-symbol">=</span> token <span class="hljs-symbol">-&gt;</span> notes.<span class="hljs-title">TryRemove</span> sessionId <span class="hljs-symbol">|&gt;</span> ignore
<a id="L395"></a><span class="ln"> 395</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L396"></a><span class="ln"> 396</span>  
<a id="L397"></a><span class="ln"> 397</span>    <span class="hljs-comment">/// What the daemon decides for a spawn, before anything is materialized. One rule for the spawn and for the preview.</span>
<a id="L398"></a><span class="ln"> 398</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L399"></a><span class="ln"> 399</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Judgement</span> <span class="hljs-symbol">=</span>
<a id="L400"></a><span class="ln"> 400</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NoProjectCore</span>
<a id="L401"></a><span class="ln"> 401</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Refused</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L402"></a><span class="ln"> 402</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Adopt</span> <span class="hljs-keyword">of</span> path<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> version<span class="hljs-symbol">:</span> <span class="hljs-title">Version</span>
<a id="L403"></a><span class="ln"> 403</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LeaveOut</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L404"></a><span class="ln"> 404</span>  
<a id="L405"></a><span class="ln"> 405</span>    <span class="hljs-comment">/// The daemon&#39;s decision for these projects. Raises what reading an assembly raises: a caller names it.</span>
<a id="L406"></a><span class="ln"> 406</span>    <span class="hljs-keyword">let</span> judge (sharedDaemonBaseDir<span class="hljs-symbol">:</span> string) (projects<span class="hljs-symbol">:</span> string list) (hostVersion<span class="hljs-symbol">:</span> <span class="hljs-title">Version</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Judgement</span> <span class="hljs-symbol">=</span>
<a id="L407"></a><span class="ln"> 407</span>      <span class="hljs-keyword">match</span> findCandidates (projectDirsOf projects) <span class="hljs-keyword">with</span>
<a id="L408"></a><span class="ln"> 408</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Judgement</span>.<span class="hljs-title">NoProjectCore</span>
<a id="L409"></a><span class="ln"> 409</span>      <span class="hljs-symbol">|</span> best <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L410"></a><span class="ln"> 410</span>        <span class="hljs-keyword">let</span> candidateVersion <span class="hljs-symbol">=</span> <span class="hljs-title">AssemblyName</span>.<span class="hljs-title">GetAssemblyName</span>(best).<span class="hljs-title">Version</span>
<a id="L411"></a><span class="ln"> 411</span>        <span class="hljs-comment">// The daemon&#39;s OWN copy of the Core, the one it loaded and the one its own code was</span>
<a id="L412"></a><span class="ln"> 412</span>        <span class="hljs-comment">// built against. The host directory holds a second copy, taken when the tool was</span>
<a id="L413"></a><span class="ln"> 413</span>        <span class="hljs-comment">// installed, and comparing against that one would date every project by the install</span>
<a id="L414"></a><span class="ln"> 414</span>        <span class="hljs-comment">// rather than by the build.</span>
<a id="L415"></a><span class="ln"> 415</span>        <span class="hljs-keyword">let</span> hostCorePath <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(sharedDaemonBaseDir, assemblyName <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.dll&quot;</span>)
<a id="L416"></a><span class="ln"> 416</span>        <span class="hljs-keyword">match</span> decide (factsOf hostCorePath hostVersion) best (factsOf best candidateVersion) <span class="hljs-keyword">with</span>
<a id="L417"></a><span class="ln"> 417</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Adoption</span>.<span class="hljs-title">Refused</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Judgement</span>.<span class="hljs-title">Refused</span> reason
<a id="L418"></a><span class="ln"> 418</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Adoption</span>.<span class="hljs-title">Adopted</span> path <span class="hljs-symbol">-&gt;</span>
<a id="L419"></a><span class="ln"> 419</span>          <span class="hljs-keyword">match</span> surfaceVerdict (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(sharedDaemonBaseDir, <span class="hljs-string">&quot;host&quot;</span>, assemblyName <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.dll&quot;</span>)) (<span class="hljs-title">CandidateCore</span> path) <span class="hljs-keyword">with</span>
<a id="L420"></a><span class="ln"> 420</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SurfaceVerdict</span>.<span class="hljs-title">Incompatible</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Judgement</span>.<span class="hljs-title">LeaveOut</span> reason
<a id="L421"></a><span class="ln"> 421</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SurfaceVerdict</span>.<span class="hljs-title">Compatible</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Judgement</span>.<span class="hljs-title">Adopt</span>(path, candidateVersion)
<a id="L422"></a><span class="ln"> 422</span>  
<a id="L423"></a><span class="ln"> 423</span>    <span class="hljs-comment">/// What a spawn for these projects would say about the project&#39;s own Core, without spawning: the create reply&#39;s line. A</span>
<a id="L424"></a><span class="ln"> 424</span>    <span class="hljs-comment">/// build that cannot be read is the spawn&#39;s refusal to report, not the preview&#39;s.</span>
<a id="L425"></a><span class="ln"> 425</span>    <span class="hljs-keyword">let</span> previewNote (sharedDaemonBaseDir<span class="hljs-symbol">:</span> string) (projects<span class="hljs-symbol">:</span> string list) (hostVersion<span class="hljs-symbol">:</span> <span class="hljs-title">Version</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">AdoptionNote</span> <span class="hljs-symbol">=</span>
<a id="L426"></a><span class="ln"> 426</span>      <span class="hljs-keyword">try</span>
<a id="L427"></a><span class="ln"> 427</span>        <span class="hljs-keyword">match</span> judge sharedDaemonBaseDir projects hostVersion <span class="hljs-keyword">with</span>
<a id="L428"></a><span class="ln"> 428</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Judgement</span>.<span class="hljs-title">LeaveOut</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AdoptionNote</span>.<span class="hljs-title">NotAdopted</span> reason
<a id="L429"></a><span class="ln"> 429</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Judgement</span>.<span class="hljs-title">NoProjectCore</span>
<a id="L430"></a><span class="ln"> 430</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Judgement</span>.<span class="hljs-title">Refused</span> _
<a id="L431"></a><span class="ln"> 431</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Judgement</span>.<span class="hljs-title">Adopt</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AdoptionNote</span>.<span class="hljs-title">NothingToSay</span>
<a id="L432"></a><span class="ln"> 432</span>      <span class="hljs-keyword">with</span>
<a id="L433"></a><span class="ln"> 433</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">IOException</span>
<a id="L434"></a><span class="ln"> 434</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">BadImageFormatException</span>
<a id="L435"></a><span class="ln"> 435</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">UnauthorizedAccessException</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AdoptionNote</span>.<span class="hljs-title">NothingToSay</span>
<a id="L436"></a><span class="ln"> 436</span>  
<a id="L437"></a><span class="ln"> 437</span>    <span class="hljs-comment">/// `previewNote` for the daemon this code runs in.</span>
<a id="L438"></a><span class="ln"> 438</span>    <span class="hljs-keyword">let</span> previewNoteForDaemon (projects<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> <span class="hljs-title">AdoptionNote</span> <span class="hljs-symbol">=</span>
<a id="L439"></a><span class="ln"> 439</span>      previewNote <span class="hljs-title">AppContext</span>.<span class="hljs-title">BaseDirectory</span> projects (<span class="hljs-title">Assembly</span>.<span class="hljs-title">GetExecutingAssembly</span>().<span class="hljs-title">GetName</span>().<span class="hljs-title">Version</span>)
<a id="L440"></a><span class="ln"> 440</span>  
<a id="L441"></a><span class="ln"> 441</span>    <span class="hljs-comment">/// The full decision for one worker spawn: given the shared daemon-base</span>
<a id="L442"></a><span class="ln"> 442</span>    <span class="hljs-comment">/// directory (the same one `Args.resolveHostLaunch` would otherwise use</span>
<a id="L443"></a><span class="ln"> 443</span>    <span class="hljs-comment">/// directly), the session&#39;s id and project paths, and the running</span>
<a id="L444"></a><span class="ln"> 444</span>    <span class="hljs-comment">/// daemon&#39;s own SageFs.Core version — returns a `LaunchPlan` whose</span>
<a id="L445"></a><span class="ln"> 445</span>    <span class="hljs-comment">/// `LaunchRoot` is the shared directory unchanged when no project ships its</span>
<a id="L446"></a><span class="ln"> 446</span>    <span class="hljs-comment">/// own SageFs.Core, or a fresh private root (with a `Cleanup` and an</span>
<a id="L447"></a><span class="ln"> 447</span>    <span class="hljs-comment">/// `AdoptedCore` identity) when one does.</span>
<a id="L448"></a><span class="ln"> 448</span>    <span class="hljs-comment">///</span>
<a id="L449"></a><span class="ln"> 449</span>    <span class="hljs-comment">/// Fail-closed: a candidate that cannot be inspected (unreadable, not a</span>
<a id="L450"></a><span class="ln"> 450</span>    <span class="hljs-comment">/// valid assembly) is an `Error`, never silently treated as absent.</span>
<a id="L451"></a><span class="ln"> 451</span>    <span class="hljs-keyword">let</span> resolveLaunchRoot
<a id="L452"></a><span class="ln"> 452</span>      (sharedDaemonBaseDir<span class="hljs-symbol">:</span> string)
<a id="L453"></a><span class="ln"> 453</span>      (sessionId<span class="hljs-symbol">:</span> string)
<a id="L454"></a><span class="ln"> 454</span>      (projects<span class="hljs-symbol">:</span> string list)
<a id="L455"></a><span class="ln"> 455</span>      (hostVersion<span class="hljs-symbol">:</span> <span class="hljs-title">Version</span>)
<a id="L456"></a><span class="ln"> 456</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">LaunchPlan</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L457"></a><span class="ln"> 457</span>      <span class="hljs-keyword">let</span> leaveShared (note<span class="hljs-symbol">:</span> <span class="hljs-title">AdoptionNote</span>) <span class="hljs-symbol">=</span>
<a id="L458"></a><span class="ln"> 458</span>        <span class="hljs-title">Ok</span> { <span class="hljs-title">LaunchRoot</span> <span class="hljs-symbol">=</span> sharedDaemonBaseDir; <span class="hljs-title">Cleanup</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>; <span class="hljs-title">AdoptedCore</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>; <span class="hljs-title">Note</span> <span class="hljs-symbol">=</span> note }
<a id="L459"></a><span class="ln"> 459</span>      <span class="hljs-keyword">try</span>
<a id="L460"></a><span class="ln"> 460</span>        <span class="hljs-keyword">match</span> judge sharedDaemonBaseDir projects hostVersion <span class="hljs-keyword">with</span>
<a id="L461"></a><span class="ln"> 461</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Judgement</span>.<span class="hljs-title">NoProjectCore</span> <span class="hljs-symbol">-&gt;</span> leaveShared <span class="hljs-title">AdoptionNote</span>.<span class="hljs-title">NothingToSay</span>
<a id="L462"></a><span class="ln"> 462</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Judgement</span>.<span class="hljs-title">Refused</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> reason
<a id="L463"></a><span class="ln"> 463</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Judgement</span>.<span class="hljs-title">LeaveOut</span> reason <span class="hljs-symbol">-&gt;</span> leaveShared (<span class="hljs-title">AdoptionNote</span>.<span class="hljs-title">NotAdopted</span> reason)
<a id="L464"></a><span class="ln"> 464</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Judgement</span>.<span class="hljs-title">Adopt</span>(path, candidateVersion) <span class="hljs-symbol">-&gt;</span>
<a id="L465"></a><span class="ln"> 465</span>          <span class="hljs-keyword">let</span> privateRoot <span class="hljs-symbol">=</span>
<a id="L466"></a><span class="ln"> 466</span>            <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(
<a id="L467"></a><span class="ln"> 467</span>              <span class="hljs-title">Path</span>.<span class="hljs-title">GetTempPath</span>(),
<a id="L468"></a><span class="ln"> 468</span>              sprintf <span class="hljs-string">&quot;%s%s-%s&quot;</span> adoptedRootPrefix sessionId (<span class="hljs-title">Guid</span>.<span class="hljs-title">NewGuid</span>().<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;N&quot;</span>).[..<span class="hljs-number">7</span>]))
<a id="L469"></a><span class="ln"> 469</span>          materialize (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(sharedDaemonBaseDir, <span class="hljs-string">&quot;host&quot;</span>)) privateRoot path
<a id="L470"></a><span class="ln"> 470</span>          <span class="hljs-keyword">let</span> adopted <span class="hljs-symbol">=</span> (candidateVersion.<span class="hljs-title">ToString</span>(), <span class="hljs-title">File</span>.<span class="hljs-title">GetLastWriteTimeUtc</span> path)
<a id="L471"></a><span class="ln"> 471</span>          <span class="hljs-title">Ok</span> { <span class="hljs-title">LaunchRoot</span> <span class="hljs-symbol">=</span> privateRoot; <span class="hljs-title">Cleanup</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span>(<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> cleanup privateRoot); <span class="hljs-title">AdoptedCore</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> adopted; <span class="hljs-title">Note</span> <span class="hljs-symbol">=</span> <span class="hljs-title">AdoptionNote</span>.<span class="hljs-title">NothingToSay</span> }
<a id="L472"></a><span class="ln"> 472</span>      <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L473"></a><span class="ln"> 473</span>        <span class="hljs-title">Error</span>(sprintf <span class="hljs-string">&quot;Could not verify the session project&#39;s SageFs.Core build under %s: %s&quot;</span> (<span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span> (projectDirsOf projects)) ex.<span class="hljs-title">Message</span>)
<a id="L474"></a><span class="ln"> 474</span>  
<a id="L475"></a><span class="ln"> 475</span>    <span class="hljs-comment">/// Record the worker process that owns a materialized private launch</span>
<a id="L476"></a><span class="ln"> 476</span>    <span class="hljs-comment">/// root, as soon as its pid is known. The directory itself was already</span>
<a id="L477"></a><span class="ln"> 477</span>    <span class="hljs-comment">/// materialized by `resolveLaunchRoot`, before the worker process</span>
<a id="L478"></a><span class="ln"> 478</span>    <span class="hljs-comment">/// existed — the caller (`SessionManager.startWorkerProcess`) calls this</span>
<a id="L479"></a><span class="ln"> 479</span>    <span class="hljs-comment">/// immediately after `Process.Start` succeeds. This is the ground truth</span>
<a id="L480"></a><span class="ln"> 480</span>    <span class="hljs-comment">/// `sweepStaleAdoptedRoots` proves liveness against: a root with no</span>
<a id="L481"></a><span class="ln"> 481</span>    <span class="hljs-comment">/// marker (the worker hasn&#39;t started yet, or predates this fix) is never</span>
<a id="L482"></a><span class="ln"> 482</span>    <span class="hljs-comment">/// swept.</span>
<a id="L483"></a><span class="ln"> 483</span>    <span class="hljs-keyword">let</span> markAdoptedRootOwner (privateRoot<span class="hljs-symbol">:</span> string) (workerPid<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L484"></a><span class="ln"> 484</span>      <span class="hljs-title">OrphanTempDirSweep</span>.writeOwnerPid adoptedRootOwnerMarkerFileName privateRoot workerPid
<a id="L485"></a><span class="ln"> 485</span>  
<a id="L486"></a><span class="ln"> 486</span>    <span class="hljs-comment">/// Reclaims `sagefs-host-adopt-*` private launch roots under `tempDir`</span>
<a id="L487"></a><span class="ln"> 487</span>    <span class="hljs-comment">/// whose owning worker process is provably gone (see</span>
<a id="L488"></a><span class="ln"> 488</span>    <span class="hljs-comment">/// `OrphanTempDirSweep.stale`). This is the backstop for a daemon (or its</span>
<a id="L489"></a><span class="ln"> 489</span>    <span class="hljs-comment">/// worker) that was hard-killed before its own `Process.Exited` handler</span>
<a id="L490"></a><span class="ln"> 490</span>    <span class="hljs-comment">/// ever ran: run at daemon startup so ANY daemon starting after a</span>
<a id="L491"></a><span class="ln"> 491</span>    <span class="hljs-comment">/// hard-killed one reclaims its mess, and again periodically so a single</span>
<a id="L492"></a><span class="ln"> 492</span>    <span class="hljs-comment">/// long-lived daemon does not sit next to another dead process&#39;s leak for</span>
<a id="L493"></a><span class="ln"> 493</span>    <span class="hljs-comment">/// its whole uptime. Returns `(path, reclaimedBytes)` for every root</span>
<a id="L494"></a><span class="ln"> 494</span>    <span class="hljs-comment">/// actually removed, for log visibility.</span>
<a id="L495"></a><span class="ln"> 495</span>    <span class="hljs-keyword">let</span> sweepStaleAdoptedRootsIn (tempDir<span class="hljs-symbol">:</span> string) (liveness<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ShadowCopy</span>.<span class="hljs-title">OwnerLiveness</span>) <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> int64) list <span class="hljs-symbol">=</span>
<a id="L496"></a><span class="ln"> 496</span>      <span class="hljs-title">OrphanTempDirSweep</span>.sweep tempDir (adoptedRootPrefix <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;*&quot;</span>) adoptedRootOwnerMarkerFileName liveness
<a id="L497"></a><span class="ln"> 497</span>  
<a id="L498"></a><span class="ln"> 498</span>    <span class="hljs-keyword">let</span> sweepStaleAdoptedRoots () <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> int64) list <span class="hljs-symbol">=</span>
<a id="L499"></a><span class="ln"> 499</span>      sweepStaleAdoptedRootsIn (<span class="hljs-title">Path</span>.<span class="hljs-title">GetTempPath</span>()) <span class="hljs-title">ShadowCopy</span>.processLiveness
<a id="L500"></a><span class="ln"> 500</span>  
<a id="L501"></a><span class="ln"> 501</span>    <span class="hljs-comment">/// How the currently-loaded SageFs.Core build compares to the newest</span>
<a id="L502"></a><span class="ln"> 502</span>    <span class="hljs-comment">/// build found on disk — the F5b Phase 1 self-hosting signal: a loaded</span>
<a id="L503"></a><span class="ln"> 503</span>    <span class="hljs-comment">/// build must never silently run stale code without the daemon knowing</span>
<a id="L504"></a><span class="ln"> 504</span>    <span class="hljs-comment">/// it.</span>
<a id="L505"></a><span class="ln"> 505</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L506"></a><span class="ln"> 506</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">SelfHostFreshness</span> <span class="hljs-symbol">=</span>
<a id="L507"></a><span class="ln"> 507</span>      <span class="hljs-comment">/// The loaded build IS the newest build on disk.</span>
<a id="L508"></a><span class="ln"> 508</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Current</span>
<a id="L509"></a><span class="ln"> 509</span>      <span class="hljs-comment">/// A newer (or differently versioned) build exists on disk.</span>
<a id="L510"></a><span class="ln"> 510</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Stale</span> <span class="hljs-keyword">of</span> loaded<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> newest<span class="hljs-symbol">:</span> string
<a id="L511"></a><span class="ln"> 511</span>      <span class="hljs-comment">/// Freshness cannot be determined — no loaded copy, or no candidate</span>
<a id="L512"></a><span class="ln"> 512</span>      <span class="hljs-comment">/// found on disk.</span>
<a id="L513"></a><span class="ln"> 513</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Indeterminate</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L514"></a><span class="ln"> 514</span>  
<a id="L515"></a><span class="ln"> 515</span>    <span class="hljs-comment">/// Small tolerance against filesystem write-time jitter (copy/build</span>
<a id="L516"></a><span class="ln"> 516</span>    <span class="hljs-comment">/// pipelines can nudge a timestamp by a few hundred ms without the bytes</span>
<a id="L517"></a><span class="ln"> 517</span>    <span class="hljs-comment">/// actually changing) so a same-version build is never flagged Stale</span>
<a id="L518"></a><span class="ln"> 518</span>    <span class="hljs-comment">/// purely from clock noise.</span>
<a id="L519"></a><span class="ln"> 519</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> freshnessEpsilon <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.fileWriteTimeTolerance
<a id="L520"></a><span class="ln"> 520</span>  
<a id="L521"></a><span class="ln"> 521</span>    <span class="hljs-comment">/// Pure: is the loaded SageFs.Core the newest build on disk?</span>
<a id="L522"></a><span class="ln"> 522</span>    <span class="hljs-comment">///</span>
<a id="L523"></a><span class="ln"> 523</span>    <span class="hljs-comment">/// `loaded` and `newest` are each `(assemblyVersion, fileWriteTimeUtc)`,</span>
<a id="L524"></a><span class="ln"> 524</span>    <span class="hljs-comment">/// or `None` when there is nothing to compare (no build currently</span>
<a id="L525"></a><span class="ln"> 525</span>    <span class="hljs-comment">/// loaded, or no on-disk candidate at all). Stale when the newest</span>
<a id="L526"></a><span class="ln"> 526</span>    <span class="hljs-comment">/// candidate&#39;s version differs from the loaded one, OR its write time is</span>
<a id="L527"></a><span class="ln"> 527</span>    <span class="hljs-comment">/// newer than the loaded one&#39;s by more than `freshnessEpsilon`.</span>
<a id="L528"></a><span class="ln"> 528</span>    <span class="hljs-keyword">let</span> selfHostFreshness
<a id="L529"></a><span class="ln"> 529</span>      (loaded<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> <span class="hljs-title">DateTime</span>) option)
<a id="L530"></a><span class="ln"> 530</span>      (newest<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> <span class="hljs-title">DateTime</span>) option)
<a id="L531"></a><span class="ln"> 531</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">SelfHostFreshness</span> <span class="hljs-symbol">=</span>
<a id="L532"></a><span class="ln"> 532</span>      <span class="hljs-keyword">match</span> loaded, newest <span class="hljs-keyword">with</span>
<a id="L533"></a><span class="ln"> 533</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SelfHostFreshness</span>.<span class="hljs-title">Indeterminate</span> <span class="hljs-string">&quot;no SageFs.Core build is currently loaded to compare against&quot;</span>
<a id="L534"></a><span class="ln"> 534</span>      <span class="hljs-symbol">|</span> _, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SelfHostFreshness</span>.<span class="hljs-title">Indeterminate</span> <span class="hljs-string">&quot;no SageFs.Core build was found on disk to compare against&quot;</span>
<a id="L535"></a><span class="ln"> 535</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(loadedVersion, loadedWriteTime), <span class="hljs-title">Some</span>(newestVersion, newestWriteTime) <span class="hljs-symbol">-&gt;</span>
<a id="L536"></a><span class="ln"> 536</span>        <span class="hljs-keyword">let</span> versionDiffers <span class="hljs-symbol">=</span> newestVersion <span class="hljs-symbol">&lt;&gt;</span> loadedVersion
<a id="L537"></a><span class="ln"> 537</span>        <span class="hljs-keyword">let</span> newerOnDisk <span class="hljs-symbol">=</span> newestWriteTime <span class="hljs-symbol">-</span> loadedWriteTime <span class="hljs-symbol">&gt;</span> freshnessEpsilon
<a id="L538"></a><span class="ln"> 538</span>        <span class="hljs-keyword">match</span> versionDiffers <span class="hljs-symbol">||</span> newerOnDisk <span class="hljs-keyword">with</span>
<a id="L539"></a><span class="ln"> 539</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SelfHostFreshness</span>.<span class="hljs-title">Stale</span>(loadedVersion, newestVersion)
<a id="L540"></a><span class="ln"> 540</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SelfHostFreshness</span>.<span class="hljs-title">Current</span>
<a id="L541"></a><span class="ln"> 541</span>  
<a id="L542"></a><span class="ln"> 542</span>    <span class="hljs-comment">/// The newest SageFs.Core build currently on disk for these projects, as</span>
<a id="L543"></a><span class="ln"> 543</span>    <span class="hljs-comment">/// `(assemblyVersion, fileWriteTimeUtc)` — the &quot;newest&quot; side to feed</span>
<a id="L544"></a><span class="ln"> 544</span>    <span class="hljs-comment">/// `selfHostFreshness` at status time. `None` when no project ships its own</span>
<a id="L545"></a><span class="ln"> 545</span>    <span class="hljs-comment">/// SageFs.Core (the common non-self-hosting case) or nothing is readable.</span>
<a id="L546"></a><span class="ln"> 546</span>    <span class="hljs-comment">/// Fail-safe: any inspection error yields `None`, never throws — a status</span>
<a id="L547"></a><span class="ln"> 547</span>    <span class="hljs-comment">/// call must stay total.</span>
<a id="L548"></a><span class="ln"> 548</span>    <span class="hljs-keyword">let</span> newestCandidateIdentity (projects<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> <span class="hljs-title">DateTime</span>) option <span class="hljs-symbol">=</span>
<a id="L549"></a><span class="ln"> 549</span>      <span class="hljs-keyword">match</span> findCandidates (projectDirsOf projects) <span class="hljs-keyword">with</span>
<a id="L550"></a><span class="ln"> 550</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L551"></a><span class="ln"> 551</span>      <span class="hljs-symbol">|</span> best <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L552"></a><span class="ln"> 552</span>        <span class="hljs-keyword">try</span> <span class="hljs-title">Some</span>(<span class="hljs-title">AssemblyName</span>.<span class="hljs-title">GetAssemblyName</span>(best).<span class="hljs-title">Version</span>.<span class="hljs-title">ToString</span>(), <span class="hljs-title">File</span>.<span class="hljs-title">GetLastWriteTimeUtc</span> best)
<a id="L553"></a><span class="ln"> 553</span>        <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L554"></a><span class="ln"> 554</span>  
<a id="L555"></a><span class="ln"> 555</span>    <span class="hljs-comment">/// The one-line, actionable affordance to surface for a self-host session&#39;s</span>
<a id="L556"></a><span class="ln"> 556</span>    <span class="hljs-comment">/// freshness — `None` unless the loaded build is genuinely `Stale`, so</span>
<a id="L557"></a><span class="ln"> 557</span>    <span class="hljs-comment">/// normal (non-self-hosting or up-to-date) sessions show nothing. The</span>
<a id="L558"></a><span class="ln"> 558</span>    <span class="hljs-comment">/// message names both the loaded and the newer on-disk build and the exact</span>
<a id="L559"></a><span class="ln"> 559</span>    <span class="hljs-comment">/// remediation (`hard_reset_fsi_session rebuild=true`).</span>
<a id="L560"></a><span class="ln"> 560</span>    <span class="hljs-keyword">let</span> formatFreshnessAffordance (freshness<span class="hljs-symbol">:</span> <span class="hljs-title">SelfHostFreshness</span>) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L561"></a><span class="ln"> 561</span>      <span class="hljs-keyword">match</span> freshness <span class="hljs-keyword">with</span>
<a id="L562"></a><span class="ln"> 562</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SelfHostFreshness</span>.<span class="hljs-title">Current</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L563"></a><span class="ln"> 563</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SelfHostFreshness</span>.<span class="hljs-title">Indeterminate</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L564"></a><span class="ln"> 564</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SelfHostFreshness</span>.<span class="hljs-title">Stale</span>(loaded, newest) <span class="hljs-symbol">-&gt;</span>
<a id="L565"></a><span class="ln"> 565</span>        <span class="hljs-comment">// A local rebuild keeps the same assembly version (the version bumps</span>
<a id="L566"></a><span class="ln"> 566</span>        <span class="hljs-comment">// only on commit), so the common self-host case is &quot;same version, newer</span>
<a id="L567"></a><span class="ln"> 567</span>        <span class="hljs-comment">// bytes&quot;. Naming the identical version twice (&quot;loaded X … newer build</span>
<a id="L568"></a><span class="ln"> 568</span>        <span class="hljs-comment">// (X)&quot;) reads as a bug, so that case gets its own phrasing.</span>
<a id="L569"></a><span class="ln"> 569</span>        <span class="hljs-keyword">let</span> detail <span class="hljs-symbol">=</span>
<a id="L570"></a><span class="ln"> 570</span>          <span class="hljs-keyword">match</span> loaded <span class="hljs-symbol">=</span> newest <span class="hljs-keyword">with</span>
<a id="L571"></a><span class="ln"> 571</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;this session loaded SageFs.Core %s, but a newer build of the same version has been compiled on disk since&quot;</span> loaded
<a id="L572"></a><span class="ln"> 572</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;this session loaded SageFs.Core %s, but a newer build (%s) is on disk&quot;</span> loaded newest
<a id="L573"></a><span class="ln"> 573</span>        <span class="hljs-title">Some</span>(<span class="hljs-string">&quot;⚠ Self-host staleness: &quot;</span> <span class="hljs-symbol">+</span> detail <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;. Run hard_reset_fsi_session with rebuild=true to reload the current build.&quot;</span>)
<a id="L574"></a><span class="ln"> 574</span>  
</pre></body></html>