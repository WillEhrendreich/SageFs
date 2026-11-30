<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/OrphanTempDirSweep.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/OrphanTempDirSweep.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">OrphanTempDirSweep</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L5"></a><span class="ln">   5</span>  
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// The general mechanism behind every &quot;materializes a private directory</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// under the OS temp root, per session/process, with no shared owner&quot; leak</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// in SageFs: `sagefs-host-adopt-*` private launch roots (680-835MB each —</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// see HostCoreAdoption) and isolated `sagefs-test/&lt;guid&gt;` daemon data dirs</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// (SAGEFS_DATA_DIR). Both are created by one process for another process&#39;s</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// (or its own future) exclusive use, and both are only ever cleaned up by</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// an in-process `finally`/`Exited` handler — which never runs if that</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// process is killed (`kill -9`, OOM, a force-exit sweep) before it gets a</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// chance. The fix is the same shape as `ShadowCopy.staleShadowDirs`,</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// generalized: a directory records its owning process&#39;s pid in a marker</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// file as soon as that owner is known, so a LATER process — not</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// necessarily the one that created it, and not necessarily even a restart</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// of the same daemon — can prove the owner is gone before deleting</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// anything it did not create itself.</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">///</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// Fail-closed throughout: a directory with no marker (predates this fix,</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// or its owner hasn&#39;t finished registering yet), an unparsable marker, or</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// an owner whose liveness cannot be determined is NEVER a sweep candidate.</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">/// Deleting a live process&#39;s directory out from under it is far worse than</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// leaking one — this is a &quot;prove orphaned&quot;, never a &quot;prove still needed&quot;,</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// check.</span>
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// Record `pid` as the owner of `dir` by writing `markerFileName` inside</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">/// it. Best-effort: a write failure just means this directory can never be</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">/// proven orphaned later (the fail-closed direction), not that the</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">/// caller&#39;s own work fails.</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-keyword">let</span> writeOwnerPid (markerFileName<span class="hljs-symbol">:</span> string) (dir<span class="hljs-symbol">:</span> string) (pid<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-keyword">try</span> <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, markerFileName), string pid)
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L35"></a><span class="ln">  35</span>  
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">/// The pid recorded for `dir` via `markerFileName`, if the marker exists</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">/// and parses to a positive pid. `None` on any other outcome (missing,</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// unreadable, garbled) — never throws.</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-keyword">let</span> readOwnerPid (markerFileName<span class="hljs-symbol">:</span> string) (dir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> int option <span class="hljs-symbol">=</span>
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-keyword">let</span> path <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, markerFileName)
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-keyword">try</span>
<a id="L42"></a><span class="ln">  42</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> path <span class="hljs-keyword">with</span>
<a id="L43"></a><span class="ln">  43</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L44"></a><span class="ln">  44</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L45"></a><span class="ln">  45</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span>((<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span> path).<span class="hljs-title">Trim</span>()) <span class="hljs-keyword">with</span>
<a id="L46"></a><span class="ln">  46</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, pid <span class="hljs-keyword">when</span> pid <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> pid
<a id="L47"></a><span class="ln">  47</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L49"></a><span class="ln">  49</span>  
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-comment">/// Pure: which of `dirs` are provably orphaned — they have a recorded</span>
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-comment">/// owner pid AND that owner&#39;s liveness is `Gone`. A directory with no</span>
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-comment">/// marker, a live owner, or an owner whose liveness cannot be determined</span>
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-comment">/// is always kept.</span>
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-keyword">let</span> stale
<a id="L55"></a><span class="ln">  55</span>    (readMarker<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> int option)
<a id="L56"></a><span class="ln">  56</span>    (liveness<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ShadowCopy</span>.<span class="hljs-title">OwnerLiveness</span>)
<a id="L57"></a><span class="ln">  57</span>    (dirs<span class="hljs-symbol">:</span> string list)
<a id="L58"></a><span class="ln">  58</span>    <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L59"></a><span class="ln">  59</span>    dirs
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-keyword">match</span> readMarker dir <span class="hljs-keyword">with</span>
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> pid <span class="hljs-symbol">-&gt;</span>
<a id="L64"></a><span class="ln">  64</span>        <span class="hljs-keyword">match</span> liveness pid <span class="hljs-keyword">with</span>
<a id="L65"></a><span class="ln">  65</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ShadowCopy</span>.<span class="hljs-title">OwnerLiveness</span>.<span class="hljs-title">Gone</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L66"></a><span class="ln">  66</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ShadowCopy</span>.<span class="hljs-title">OwnerLiveness</span>.<span class="hljs-title">Running</span>
<a id="L67"></a><span class="ln">  67</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ShadowCopy</span>.<span class="hljs-title">OwnerLiveness</span>.<span class="hljs-title">Unknown</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>)
<a id="L68"></a><span class="ln">  68</span>  
<a id="L69"></a><span class="ln">  69</span>  <span class="hljs-comment">/// Best-effort size of a directory tree, for reclaimed-space reporting.</span>
<a id="L70"></a><span class="ln">  70</span>  <span class="hljs-comment">/// Never throws: an unreadable file or subdirectory contributes 0 rather</span>
<a id="L71"></a><span class="ln">  71</span>  <span class="hljs-comment">/// than failing the whole measurement.</span>
<a id="L72"></a><span class="ln">  72</span>  <span class="hljs-keyword">let</span> directorySizeBytes (dir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> int64 <span class="hljs-symbol">=</span>
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-keyword">try</span>
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-title">Directory</span>.<span class="hljs-title">EnumerateFiles</span>(dir, <span class="hljs-string">&quot;*&quot;</span>, <span class="hljs-title">SearchOption</span>.<span class="hljs-title">AllDirectories</span>)
<a id="L75"></a><span class="ln">  75</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.sumBy (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">try</span> <span class="hljs-title">FileInfo</span>(f).<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0L</span>)
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0L</span>
<a id="L77"></a><span class="ln">  77</span>  
<a id="L78"></a><span class="ln">  78</span>  <span class="hljs-comment">/// `sweep`, but only for directories nobody has written to for `minAge`: a run that just crashed keeps its</span>
<a id="L79"></a><span class="ln">  79</span>  <span class="hljs-comment">/// leftovers for a person to read, and the sweep that comes later takes them. A zero age is no age filter.</span>
<a id="L80"></a><span class="ln">  80</span>  <span class="hljs-keyword">let</span> sweepOlderThan
<a id="L81"></a><span class="ln">  81</span>    (parentDir<span class="hljs-symbol">:</span> string)
<a id="L82"></a><span class="ln">  82</span>    (namePattern<span class="hljs-symbol">:</span> string)
<a id="L83"></a><span class="ln">  83</span>    (markerFileName<span class="hljs-symbol">:</span> string)
<a id="L84"></a><span class="ln">  84</span>    (liveness<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ShadowCopy</span>.<span class="hljs-title">OwnerLiveness</span>)
<a id="L85"></a><span class="ln">  85</span>    (minAge<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>)
<a id="L86"></a><span class="ln">  86</span>    (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>)
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> int64) list <span class="hljs-symbol">=</span>
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-keyword">try</span>
<a id="L89"></a><span class="ln">  89</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> parentDir <span class="hljs-keyword">with</span>
<a id="L90"></a><span class="ln">  90</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L91"></a><span class="ln">  91</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L92"></a><span class="ln">  92</span>        <span class="hljs-title">Directory</span>.<span class="hljs-title">GetDirectories</span>(parentDir, namePattern)
<a id="L93"></a><span class="ln">  93</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L94"></a><span class="ln">  94</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L95"></a><span class="ln">  95</span>          <span class="hljs-keyword">match</span> minAge <span class="hljs-symbol">&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span> <span class="hljs-keyword">with</span>
<a id="L96"></a><span class="ln">  96</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L97"></a><span class="ln">  97</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> now <span class="hljs-symbol">-</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">GetLastWriteTimeUtc</span> dir <span class="hljs-symbol">&gt;=</span> minAge)
<a id="L98"></a><span class="ln">  98</span>        <span class="hljs-symbol">|&gt;</span> stale (readOwnerPid markerFileName) liveness
<a id="L99"></a><span class="ln">  99</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L100"></a><span class="ln"> 100</span>          <span class="hljs-keyword">let</span> size <span class="hljs-symbol">=</span> directorySizeBytes dir
<a id="L101"></a><span class="ln"> 101</span>          <span class="hljs-keyword">try</span>
<a id="L102"></a><span class="ln"> 102</span>            <span class="hljs-title">Directory</span>.<span class="hljs-title">Delete</span>(dir, <span class="hljs-literal">true</span>)
<a id="L103"></a><span class="ln"> 103</span>            <span class="hljs-title">Some</span>(dir, size)
<a id="L104"></a><span class="ln"> 104</span>          <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L105"></a><span class="ln"> 105</span>    <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> []
<a id="L106"></a><span class="ln"> 106</span>  
<a id="L107"></a><span class="ln"> 107</span>  <span class="hljs-comment">/// Deletes every directory matching `namePattern` directly under</span>
<a id="L108"></a><span class="ln"> 108</span>  <span class="hljs-comment">/// `parentDir` whose owner (recorded via `markerFileName`) is provably</span>
<a id="L109"></a><span class="ln"> 109</span>  <span class="hljs-comment">/// gone. Best-effort per directory: a locked or partially-deleted</span>
<a id="L110"></a><span class="ln"> 110</span>  <span class="hljs-comment">/// directory is skipped, never thrown. A missing `parentDir` (nothing has</span>
<a id="L111"></a><span class="ln"> 111</span>  <span class="hljs-comment">/// ever leaked there) sweeps to nothing rather than erroring. Returns</span>
<a id="L112"></a><span class="ln"> 112</span>  <span class="hljs-comment">/// `(path, reclaimedBytes)` for every directory actually removed, for</span>
<a id="L113"></a><span class="ln"> 113</span>  <span class="hljs-comment">/// startup/periodic-log visibility.</span>
<a id="L114"></a><span class="ln"> 114</span>  <span class="hljs-keyword">let</span> sweep
<a id="L115"></a><span class="ln"> 115</span>    (parentDir<span class="hljs-symbol">:</span> string)
<a id="L116"></a><span class="ln"> 116</span>    (namePattern<span class="hljs-symbol">:</span> string)
<a id="L117"></a><span class="ln"> 117</span>    (markerFileName<span class="hljs-symbol">:</span> string)
<a id="L118"></a><span class="ln"> 118</span>    (liveness<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ShadowCopy</span>.<span class="hljs-title">OwnerLiveness</span>)
<a id="L119"></a><span class="ln"> 119</span>    <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> int64) list <span class="hljs-symbol">=</span>
<a id="L120"></a><span class="ln"> 120</span>    sweepOlderThan parentDir namePattern markerFileName liveness <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L121"></a><span class="ln"> 121</span>  
<a id="L122"></a><span class="ln"> 122</span>  
</pre></body></html>