<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/SafeDirectoryWalk.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/SafeDirectoryWalk.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L5"></a><span class="ln">   5</span>  
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// A bounded, symlink-cycle-proof directory walk — the primitive</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// `.fsproj`/`.fs` discovery should have been built on from the start.</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">///</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// The incident this exists for: the daemon&#39;s own RSS climbing ~2GB/minute</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// with zero sessions, project-independent, worst when started from $HOME.</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// The live process dump found the cause — a `System.String` 3,000+</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// characters long and growing, its `gcroot` a live thread inside</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// `List.collect`, walking `~/.local/share/Steam/steamapps/compatdata/.../</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// dosdevices/z:` — Wine maps that `z:` entry to `/`, so the walk goes</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// Steam -&gt; dosdevices/z: -&gt; / -&gt; home -&gt; .local -&gt; share -&gt; Steam -&gt;</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// forever, manufacturing an ever-longer path string on every lap.</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// `Directory.EnumerateFiles(_, _, SearchOption.AllDirectories)` follows</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// directory symlinks with no cycle detection at all, and the three call</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// sites that used it (`DashboardTypes.discoverProjects`,</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// `Mcp.fs`&#39;s private `discoverProjects`, `DaemonMode.fs`&#39;s tree-sitter</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// file scan) all filtered noise (bin/obj/.git/...) AFTER the walk</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// finished, which discards unwanted results but never stops the walk</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// itself from reaching them.</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SafeDirectoryWalk</span> <span class="hljs-symbol">=</span>
<a id="L25"></a><span class="ln">  25</span>  
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-comment">/// Caps for one walk: this repo&#39;s own worktree-laden checkout is ~1,300</span>
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-comment">/// entries, 15 levels deep, so these are generous for any real project</span>
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-comment">/// tree while still bounding a walk that starts somewhere unbounded (a</span>
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-comment">/// user&#39;s $HOME is not a project tree) or that somehow still reaches a</span>
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-comment">/// cycle these defenses didn&#39;t catch.</span>
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Bounds</span> <span class="hljs-symbol">=</span> {
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-comment">/// Refuse to descend more than this many directory levels below the root.</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-title">MaxDepth</span><span class="hljs-symbol">:</span> int
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-comment">/// Refuse to examine more than this many directory entries in total</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-comment">/// (directories and files together, summed across the whole walk).</span>
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-title">MaxEntries</span><span class="hljs-symbol">:</span> int
<a id="L37"></a><span class="ln">  37</span>    }
<a id="L38"></a><span class="ln">  38</span>  
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Bounds</span> <span class="hljs-symbol">=</span>
<a id="L40"></a><span class="ln">  40</span>      <span class="hljs-keyword">let</span> standard <span class="hljs-symbol">:</span> <span class="hljs-title">Bounds</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">MaxDepth</span> <span class="hljs-symbol">=</span> <span class="hljs-number">64</span>; <span class="hljs-title">MaxEntries</span> <span class="hljs-symbol">=</span> <span class="hljs-number">50000</span> }
<a id="L41"></a><span class="ln">  41</span>  
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-comment">/// What a walk actually saw. `Truncated` must be surfaced to the caller,</span>
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-comment">/// never swallowed — trusting a truncated `Files` list as if it were</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-comment">/// complete is the same failure mode as having no bound at all, just a</span>
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-comment">/// quieter one. A caller that cares should say so (a log line, a status</span>
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-comment">/// field), not silently ship a partial answer as gospel.</span>
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Result</span> <span class="hljs-symbol">=</span> {
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-title">Files</span><span class="hljs-symbol">:</span> string list
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-title">Truncated</span><span class="hljs-symbol">:</span> bool
<a id="L50"></a><span class="ln">  50</span>    }
<a id="L51"></a><span class="ln">  51</span>  
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-comment">/// Whether `dir` is itself a symlink (a directory reparse point) — never</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-comment">/// descended into, full stop. This alone stops the Steam/Wine case: `z:`</span>
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-comment">/// is a symlink to `/`, so the walk simply never follows it. Checked</span>
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-comment">/// against `DirectoryInfo.LinkTarget`, which is `null` for an ordinary</span>
<a id="L56"></a><span class="ln">  56</span>    <span class="hljs-comment">/// directory and non-null for a symlink regardless of whether its target</span>
<a id="L57"></a><span class="ln">  57</span>    <span class="hljs-comment">/// exists or is itself a loop. Public: `FileWatcher.watchableDirs` walks</span>
<a id="L58"></a><span class="ln">  58</span>    <span class="hljs-comment">/// directories (not files) for a different reason (seeding a watch, not</span>
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-comment">/// finding projects) but has the exact same symlink-cycle exposure, so it</span>
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-comment">/// reuses this same one-line defense rather than a second copy of it.</span>
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-keyword">let</span> isSymlinkDir (dir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-keyword">try</span>
<a id="L63"></a><span class="ln">  63</span>        <span class="hljs-keyword">not</span> (isNull (<span class="hljs-title">DirectoryInfo</span>(dir).<span class="hljs-title">LinkTarget</span>))
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L65"></a><span class="ln">  65</span>        <span class="hljs-comment">// Can&#39;t tell — refuse to descend rather than risk it. A directory we</span>
<a id="L66"></a><span class="ln">  66</span>        <span class="hljs-comment">// can&#39;t even stat is not one we can safely walk into.</span>
<a id="L67"></a><span class="ln">  67</span>        <span class="hljs-literal">true</span>
<a id="L68"></a><span class="ln">  68</span>  
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-comment">/// Walk `root` for files matching `isWanted` (given the file&#39;s full</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-comment">/// path), pruning a subtree BEFORE descending into it via `prune` (given</span>
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-comment">/// a candidate subdirectory&#39;s full path) rather than filtering results</span>
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-comment">/// after a full recursive enumeration — the whole point: an excluded</span>
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-comment">/// subtree costs one `Directory.GetDirectories` call, not however many</span>
<a id="L74"></a><span class="ln">  74</span>    <span class="hljs-comment">/// files live under it, and a symlink cycle a caller would otherwise</span>
<a id="L75"></a><span class="ln">  75</span>    <span class="hljs-comment">/// wander into is never entered at all.</span>
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-comment">///</span>
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-comment">/// Two independent defenses against cycles, because either one alone has</span>
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-comment">/// a gap the other closes: `isSymlinkDir` refuses to follow ANY</span>
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-comment">/// directory symlink (covers Wine&#39;s `z:` and every ordinary symlink</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-comment">/// loop), and `visited` tracks every directory&#39;s own canonical</span>
<a id="L81"></a><span class="ln">  81</span>    <span class="hljs-comment">/// (`Path.GetFullPath`, case-insensitive) path across the WHOLE walk —</span>
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-comment">/// so two different logical paths that resolve to the same real</span>
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-comment">/// directory (a bind mount, `..`-shaped traversal) are only ever entered</span>
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-comment">/// once, even if neither one is itself a symlink.</span>
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-comment">///</span>
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-comment">/// `bounds` caps depth and total entries examined so a walk that starts</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-comment">/// somewhere genuinely unbounded, or reaches a cycle neither defense</span>
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-comment">/// above catches, terminates on its own and says so via `Truncated`</span>
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-comment">/// rather than running until something else (the process&#39;s own memory)</span>
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-comment">/// stops it.</span>
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-keyword">let</span> walkFiles
<a id="L92"></a><span class="ln">  92</span>      (root<span class="hljs-symbol">:</span> string)
<a id="L93"></a><span class="ln">  93</span>      (isWanted<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> bool)
<a id="L94"></a><span class="ln">  94</span>      (prune<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> bool)
<a id="L95"></a><span class="ln">  95</span>      (bounds<span class="hljs-symbol">:</span> <span class="hljs-title">Bounds</span>)
<a id="L96"></a><span class="ln">  96</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span> <span class="hljs-symbol">=</span>
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-keyword">let</span> visited <span class="hljs-symbol">=</span> <span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">HashSet</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span>(<span class="hljs-title">StringComparer</span>.<span class="hljs-title">OrdinalIgnoreCase</span>)
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-keyword">let</span> matched <span class="hljs-symbol">=</span> <span class="hljs-title">ResizeArray</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span>()
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> examined <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> truncated <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L101"></a><span class="ln"> 101</span>  
<a id="L102"></a><span class="ln"> 102</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> walk (dir<span class="hljs-symbol">:</span> string) (depth<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L103"></a><span class="ln"> 103</span>        <span class="hljs-keyword">if</span> truncated <span class="hljs-keyword">then</span>
<a id="L104"></a><span class="ln"> 104</span>          ()
<a id="L105"></a><span class="ln"> 105</span>        <span class="hljs-keyword">elif</span> depth <span class="hljs-symbol">&gt;</span> bounds.<span class="hljs-title">MaxDepth</span> <span class="hljs-keyword">then</span>
<a id="L106"></a><span class="ln"> 106</span>          truncated <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L107"></a><span class="ln"> 107</span>        <span class="hljs-keyword">elif</span> examined <span class="hljs-symbol">&gt;=</span> bounds.<span class="hljs-title">MaxEntries</span> <span class="hljs-keyword">then</span>
<a id="L108"></a><span class="ln"> 108</span>          truncated <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L109"></a><span class="ln"> 109</span>        <span class="hljs-keyword">else</span>
<a id="L110"></a><span class="ln"> 110</span>          <span class="hljs-keyword">let</span> full <span class="hljs-symbol">=</span> <span class="hljs-keyword">try</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> dir <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> dir
<a id="L111"></a><span class="ln"> 111</span>          <span class="hljs-keyword">match</span> visited.<span class="hljs-title">Add</span> full <span class="hljs-keyword">with</span>
<a id="L112"></a><span class="ln"> 112</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L113"></a><span class="ln"> 113</span>            <span class="hljs-comment">// Already walked this real directory via some other path —</span>
<a id="L114"></a><span class="ln"> 114</span>            <span class="hljs-comment">// a cycle, or two logical paths landing on the same place.</span>
<a id="L115"></a><span class="ln"> 115</span>            <span class="hljs-comment">// Either way, walking it again cannot find anything new.</span>
<a id="L116"></a><span class="ln"> 116</span>            ()
<a id="L117"></a><span class="ln"> 117</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L118"></a><span class="ln"> 118</span>            <span class="hljs-keyword">let</span> entries <span class="hljs-symbol">=</span>
<a id="L119"></a><span class="ln"> 119</span>              <span class="hljs-keyword">try</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">GetFileSystemEntries</span> dir
<a id="L120"></a><span class="ln"> 120</span>              <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> [<span class="hljs-symbol">||</span>]
<a id="L121"></a><span class="ln"> 121</span>            <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> i <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L122"></a><span class="ln"> 122</span>            <span class="hljs-keyword">while</span> <span class="hljs-keyword">not</span> truncated <span class="hljs-symbol">&amp;&amp;</span> i <span class="hljs-symbol">&lt;</span> entries.<span class="hljs-title">Length</span> <span class="hljs-keyword">do</span>
<a id="L123"></a><span class="ln"> 123</span>              <span class="hljs-keyword">let</span> entry <span class="hljs-symbol">=</span> entries.[i]
<a id="L124"></a><span class="ln"> 124</span>              i <span class="hljs-symbol">&lt;-</span> i <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L125"></a><span class="ln"> 125</span>              examined <span class="hljs-symbol">&lt;-</span> examined <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L126"></a><span class="ln"> 126</span>              <span class="hljs-keyword">if</span> examined <span class="hljs-symbol">&gt;</span> bounds.<span class="hljs-title">MaxEntries</span> <span class="hljs-keyword">then</span>
<a id="L127"></a><span class="ln"> 127</span>                truncated <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L128"></a><span class="ln"> 128</span>              <span class="hljs-keyword">else</span>
<a id="L129"></a><span class="ln"> 129</span>                <span class="hljs-keyword">let</span> isDir <span class="hljs-symbol">=</span> <span class="hljs-keyword">try</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> entry <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L130"></a><span class="ln"> 130</span>                <span class="hljs-keyword">match</span> isDir <span class="hljs-keyword">with</span>
<a id="L131"></a><span class="ln"> 131</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L132"></a><span class="ln"> 132</span>                  <span class="hljs-keyword">match</span> isSymlinkDir entry <span class="hljs-symbol">||</span> prune entry <span class="hljs-keyword">with</span>
<a id="L133"></a><span class="ln"> 133</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L134"></a><span class="ln"> 134</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> walk entry (depth <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>)
<a id="L135"></a><span class="ln"> 135</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L136"></a><span class="ln"> 136</span>                  <span class="hljs-keyword">if</span> isWanted entry <span class="hljs-keyword">then</span> matched.<span class="hljs-title">Add</span> entry
<a id="L137"></a><span class="ln"> 137</span>  
<a id="L138"></a><span class="ln"> 138</span>      walk root <span class="hljs-number">0</span>
<a id="L139"></a><span class="ln"> 139</span>      { <span class="hljs-title">Files</span> <span class="hljs-symbol">=</span> matched <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.ofSeq
<a id="L140"></a><span class="ln"> 140</span>        <span class="hljs-title">Truncated</span> <span class="hljs-symbol">=</span> truncated }
<a id="L141"></a><span class="ln"> 141</span>  
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-comment">/// Directory names no source walk enters: build output, version control and package caches. A</span>
<a id="L143"></a><span class="ln"> 143</span>    <span class="hljs-comment">/// subtree under one of these is never listed, because `obj/` alone can hold more files than the</span>
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-comment">/// project it belongs to, and a symlinked `node_modules` can lead out of the tree.</span>
<a id="L145"></a><span class="ln"> 145</span>    <span class="hljs-keyword">let</span> buildAndVcsDirNames <span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.ofList [ <span class="hljs-string">&quot;bin&quot;</span>; <span class="hljs-string">&quot;obj&quot;</span>; <span class="hljs-string">&quot;.git&quot;</span>; <span class="hljs-string">&quot;node_modules&quot;</span> ]
<a id="L146"></a><span class="ln"> 146</span>  
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-comment">/// A `prune` for `walkFiles` that refuses the directories in `buildAndVcsDirNames`, judged on the</span>
<a id="L148"></a><span class="ln"> 148</span>    <span class="hljs-comment">/// candidate&#39;s own name so the answer does not depend on where the root sits.</span>
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-keyword">let</span> isBuildOrVcsDir (dir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L150"></a><span class="ln"> 150</span>      <span class="hljs-keyword">let</span> name <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span>(dir.<span class="hljs-title">TrimEnd</span>(&#39;<span class="hljs-symbol">/</span>&#39;, &#39;\\&#39;))
<a id="L151"></a><span class="ln"> 151</span>      buildAndVcsDirNames <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.exists (<span class="hljs-keyword">fun</span> noise <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">String</span>.<span class="hljs-title">Equals</span>(noise, name, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>))
<a id="L152"></a><span class="ln"> 152</span>  
<a id="L153"></a><span class="ln"> 153</span>    <span class="hljs-comment">/// The files under `root` whose name ends in one of `extensions` (for example `&quot;.fs&quot;`), found by a</span>
<a id="L154"></a><span class="ln"> 154</span>    <span class="hljs-comment">/// `walkFiles` that prunes with `prune` before it descends. The standard bounds apply; a caller</span>
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-comment">/// reads `Truncated` and says so.</span>
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-keyword">let</span> sourceFiles (extensions<span class="hljs-symbol">:</span> string list) (prune<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> bool) (root<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span> <span class="hljs-symbol">=</span>
<a id="L157"></a><span class="ln"> 157</span>      <span class="hljs-keyword">let</span> isSource (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L158"></a><span class="ln"> 158</span>        extensions <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">fun</span> extension <span class="hljs-symbol">-&gt;</span> path.<span class="hljs-title">EndsWith</span>(extension, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>))
<a id="L159"></a><span class="ln"> 159</span>      walkFiles root isSource prune <span class="hljs-title">Bounds</span>.standard
<a id="L160"></a><span class="ln"> 160</span>  
<a id="L161"></a><span class="ln"> 161</span>    <span class="hljs-comment">/// `sourceFiles`, for a caller that only wants the list: a walk that hit its bound says so in the</span>
<a id="L162"></a><span class="ln"> 162</span>    <span class="hljs-comment">/// log and answers with what it found, so a partial answer is never presented as a whole one.</span>
<a id="L163"></a><span class="ln"> 163</span>    <span class="hljs-keyword">let</span> sourceFileList (extensions<span class="hljs-symbol">:</span> string list) (prune<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> bool) (root<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L164"></a><span class="ln"> 164</span>      <span class="hljs-keyword">let</span> result <span class="hljs-symbol">=</span> sourceFiles extensions prune root
<a id="L165"></a><span class="ln"> 165</span>      <span class="hljs-keyword">if</span> result.<span class="hljs-title">Truncated</span> <span class="hljs-keyword">then</span>
<a id="L166"></a><span class="ln"> 166</span>        <span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[SafeDirectoryWalk] The source walk in %s hit its depth/entry bound, so some files may be missing. %s is probably not a project tree.&quot;</span> root root
<a id="L167"></a><span class="ln"> 167</span>      result.<span class="hljs-title">Files</span>
<a id="L168"></a><span class="ln"> 168</span>  
</pre></body></html>