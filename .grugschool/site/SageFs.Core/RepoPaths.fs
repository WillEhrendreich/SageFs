<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/RepoPaths.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/RepoPaths.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// Runtime-located paths for THIS repository.</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">///</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// ## Why this exists instead of `__SOURCE_DIRECTORY__`</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">///</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// In COMPILED code `__SOURCE_DIRECTORY__` is a build-time F# constant: the compiler</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// bakes the source directory into the assembly when it compiles. A test that locates a</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// CHECKED-OUT repository through it therefore measures wherever the assembly was</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// COMPILED, not wherever it RUNS. That is the whole failure: the fixture looks right,</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// the paths look plausible, and it silently resolves against a stale or absent tree.</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">///</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// (In a `.fsx` SCRIPT the same constant is correct — the FSI host expands it per run,</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// naming the script&#39;s real location regardless of the working directory. That is why</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// the script locators in `scripts/` keep it as the START of an upward walk. This file</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// is the answer for the compiled case only.)</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">///</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// The fix is to resolve at RUNTIME, from the executing assembly&#39;s own location, and</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// walk up until a marker that only a real checkout has. Every path here is built with</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// `System.IO.Path`, so the composed result is platform-independent by construction and</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// no absolute path is ever written into source.</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">///</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// ## How to use it</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">///</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// This module declares NO namespace — it is a global-namespace</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">/// `[&lt;RequireQualifiedAccess&gt;] module` — so `open SageFs.RepoPaths` fails with FS0039.</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// Call it fully qualified:</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">///</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">/// ```fsharp</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// RepoPaths.repoPath [| &quot;samples&quot;; &quot;getting-started.fsx&quot; |]</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">/// ```</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">///</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">/// A fixture sitting BESIDE a test&#39;s source file is NOT at the repo root; for that,</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">/// use the assembly&#39;s own directory (see `design.md`).</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-comment">///</span>
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-comment">/// Prefer `Path.Combine` over string concatenation with separators: it is what makes</span>
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">/// this platform-independent, and it is why this file exists at all.</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">///</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">/// The values live in a `[&lt;RequireQualifiedAccess&gt;]` module rather than directly in the</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// namespace: F# forbids value declarations in a `namespace`, and qualifying every call</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-comment">/// (`RepoPaths.repoRoot ()`) also keeps the helper from colliding with a call site&#39;s own</span>
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-comment">/// `Path`/`File` opens.</span>
<a id="L41"></a><span class="ln">  41</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">RepoPaths</span>
<a id="L43"></a><span class="ln">  43</span>  
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L46"></a><span class="ln">  46</span>  
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-comment">/// The file that identifies a directory as the root of THIS repository. A checkout has</span>
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-comment">/// exactly one at its root; a build output directory, a temp dir, or a published package</span>
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-comment">/// does not.</span>
<a id="L50"></a><span class="ln">  50</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> <span class="hljs-title">RepoMarker</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SageFs.slnx&quot;</span>
<a id="L52"></a><span class="ln">  52</span>  
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-comment">/// How far up to walk looking for the marker before giving up.</span>
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-comment">///</span>
<a id="L55"></a><span class="ln">  55</span>  <span class="hljs-comment">/// A CI agent can build into a deep path, and an artifact can be unpacked somewhere</span>
<a id="L56"></a><span class="ln">  56</span>  <span class="hljs-comment">/// unusual, so this is generous on purpose — but it is FINITE, so a genuinely missing</span>
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-comment">/// checkout produces a clear failure instead of an unbounded walk.</span>
<a id="L58"></a><span class="ln">  58</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> <span class="hljs-title">MaxWalkDepth</span> <span class="hljs-symbol">=</span> <span class="hljs-number">24</span>
<a id="L60"></a><span class="ln">  60</span>  
<a id="L61"></a><span class="ln">  61</span>  <span class="hljs-comment">/// Is `dir` the root of this repository?</span>
<a id="L62"></a><span class="ln">  62</span>  <span class="hljs-comment">///</span>
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-comment">/// Probes both as a FILE and a DIRECTORY, because `.git` is a directory in a normal</span>
<a id="L64"></a><span class="ln">  64</span>  <span class="hljs-comment">/// checkout and a FILE in a worktree — and a probe that only checks one of the two</span>
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-comment">/// silently fails on half of every real repository. `RepoMarker` is the primary signal</span>
<a id="L66"></a><span class="ln">  66</span>  <span class="hljs-comment">/// (a source file, never ambiguous); `.git` is accepted as well so the helper still</span>
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-comment">/// works in a checkout where the solution file has been removed.</span>
<a id="L68"></a><span class="ln">  68</span>  <span class="hljs-keyword">let</span> isRepoRoot (dir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L69"></a><span class="ln">  69</span>      <span class="hljs-keyword">if</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> dir <span class="hljs-keyword">then</span>
<a id="L70"></a><span class="ln">  70</span>          <span class="hljs-literal">false</span>
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-keyword">else</span>
<a id="L72"></a><span class="ln">  72</span>          <span class="hljs-keyword">let</span> marker <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, <span class="hljs-title">RepoMarker</span>)
<a id="L73"></a><span class="ln">  73</span>          <span class="hljs-keyword">let</span> git <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, <span class="hljs-string">&quot;.git&quot;</span>)
<a id="L74"></a><span class="ln">  74</span>          <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> marker <span class="hljs-symbol">||</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> marker <span class="hljs-symbol">||</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> git <span class="hljs-symbol">||</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> git
<a id="L75"></a><span class="ln">  75</span>  
<a id="L76"></a><span class="ln">  76</span>  <span class="hljs-comment">/// Walk from `start` towards the filesystem root, returning the first repository root.</span>
<a id="L77"></a><span class="ln">  77</span>  <span class="hljs-comment">///</span>
<a id="L78"></a><span class="ln">  78</span>  <span class="hljs-comment">/// Returns `None` when no ancestor qualifies, which is the honest answer: &quot;I looked and</span>
<a id="L79"></a><span class="ln">  79</span>  <span class="hljs-comment">/// there was nothing&quot; is not the same as &quot;here is the root&quot; — and a caller that treats</span>
<a id="L80"></a><span class="ln">  80</span>  <span class="hljs-comment">/// the failure as success ends up reading a fixture from the wrong tree.</span>
<a id="L81"></a><span class="ln">  81</span>  <span class="hljs-keyword">let</span> findRepoRootUpward (start<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L82"></a><span class="ln">  82</span>      <span class="hljs-keyword">if</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> start <span class="hljs-keyword">then</span>
<a id="L83"></a><span class="ln">  83</span>          <span class="hljs-title">None</span>
<a id="L84"></a><span class="ln">  84</span>      <span class="hljs-keyword">else</span>
<a id="L85"></a><span class="ln">  85</span>      <span class="hljs-comment">// `GetFullPath` collapses `..` and `.` LEXICALLY. A trailing separator survives</span>
<a id="L86"></a><span class="ln">  86</span>      <span class="hljs-comment">// it and would defeat the directory probe below, so trim to the canonical form</span>
<a id="L87"></a><span class="ln">  87</span>      <span class="hljs-comment">// FIRST — and never trim a filesystem root to the empty string.</span>
<a id="L88"></a><span class="ln">  88</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> dir <span class="hljs-symbol">=</span>
<a id="L89"></a><span class="ln">  89</span>          <span class="hljs-keyword">try</span>
<a id="L90"></a><span class="ln">  90</span>              <span class="hljs-keyword">let</span> full <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> start
<a id="L91"></a><span class="ln">  91</span>              <span class="hljs-keyword">let</span> root <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetPathRoot</span> full
<a id="L92"></a><span class="ln">  92</span>              <span class="hljs-keyword">if</span> full <span class="hljs-symbol">=</span> root <span class="hljs-keyword">then</span> full <span class="hljs-keyword">else</span> <span class="hljs-title">Path</span>.<span class="hljs-title">TrimEndingDirectorySeparator</span> full
<a id="L93"></a><span class="ln">  93</span>          <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L94"></a><span class="ln">  94</span>              start
<a id="L95"></a><span class="ln">  95</span>  
<a id="L96"></a><span class="ln">  96</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> depth <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> found <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L98"></a><span class="ln">  98</span>  
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-keyword">while</span> found.<span class="hljs-title">IsNone</span> <span class="hljs-symbol">&amp;&amp;</span> depth <span class="hljs-symbol">&lt;=</span> <span class="hljs-title">MaxWalkDepth</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> dir) <span class="hljs-keyword">do</span>
<a id="L100"></a><span class="ln"> 100</span>          <span class="hljs-keyword">if</span> isRepoRoot dir <span class="hljs-keyword">then</span>
<a id="L101"></a><span class="ln"> 101</span>              found <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Some</span> dir
<a id="L102"></a><span class="ln"> 102</span>          <span class="hljs-keyword">else</span>
<a id="L103"></a><span class="ln"> 103</span>              <span class="hljs-keyword">let</span> parent <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> dir
<a id="L104"></a><span class="ln"> 104</span>              <span class="hljs-comment">// `GetDirectoryName` returns null at a filesystem root, which is the</span>
<a id="L105"></a><span class="ln"> 105</span>              <span class="hljs-comment">// natural end of the walk.</span>
<a id="L106"></a><span class="ln"> 106</span>              <span class="hljs-keyword">if</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> parent <span class="hljs-symbol">||</span> parent <span class="hljs-symbol">=</span> dir <span class="hljs-keyword">then</span>
<a id="L107"></a><span class="ln"> 107</span>                  dir <span class="hljs-symbol">&lt;-</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L108"></a><span class="ln"> 108</span>              <span class="hljs-keyword">else</span>
<a id="L109"></a><span class="ln"> 109</span>                  dir <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Path</span>.<span class="hljs-title">TrimEndingDirectorySeparator</span> parent
<a id="L110"></a><span class="ln"> 110</span>              depth <span class="hljs-symbol">&lt;-</span> depth <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L111"></a><span class="ln"> 111</span>  
<a id="L112"></a><span class="ln"> 112</span>      found
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>  <span class="hljs-comment">/// The root of the repository this assembly was BUILT INTO, found at runtime.</span>
<a id="L115"></a><span class="ln"> 115</span>  <span class="hljs-comment">///</span>
<a id="L116"></a><span class="ln"> 116</span>  <span class="hljs-comment">/// ## Why `Assembly.Location` and NOT `AppContext.BaseDirectory`</span>
<a id="L117"></a><span class="ln"> 117</span>  <span class="hljs-comment">///</span>
<a id="L118"></a><span class="ln"> 118</span>  <span class="hljs-comment">/// `AppContext.BaseDirectory` is the base directory of the currently-running HOST, not</span>
<a id="L119"></a><span class="ln"> 119</span>  <span class="hljs-comment">/// of the assembly that called it. Measured under `dotnet fsi`, where a script `#r`s a</span>
<a id="L120"></a><span class="ln"> 120</span>  <span class="hljs-comment">/// compiled assembly:</span>
<a id="L121"></a><span class="ln"> 121</span>  <span class="hljs-comment">///</span>
<a id="L122"></a><span class="ln"> 122</span>  <span class="hljs-comment">/// ```</span>
<a id="L123"></a><span class="ln"> 123</span>  <span class="hljs-comment">/// AppContext.BaseDirectory      = ~/.dotnet/sdk/11.0.100-rc.1.26425.128/FSharp/</span>
<a id="L124"></a><span class="ln"> 124</span>  <span class="hljs-comment">/// SageFs.Core assembly Location = ~/Work/SageFs/SageFs.Core/bin/Debug/net11.0/SageFs.Core.dll</span>
<a id="L125"></a><span class="ln"> 125</span>  <span class="hljs-comment">/// ```</span>
<a id="L126"></a><span class="ln"> 126</span>  <span class="hljs-comment">///</span>
<a id="L127"></a><span class="ln"> 127</span>  <span class="hljs-comment">/// So walking up from `BaseDirectory` walks up from the F# COMPILER&#39;s install directory,</span>
<a id="L128"></a><span class="ln"> 128</span>  <span class="hljs-comment">/// finds no repository, and a script run from a perfectly good checkout cannot locate it.</span>
<a id="L129"></a><span class="ln"> 129</span>  <span class="hljs-comment">/// That is the same class of bug as the build-time constant, wearing a runtime hat: a</span>
<a id="L130"></a><span class="ln"> 130</span>  <span class="hljs-comment">/// path that measures the wrong thing while looking perfectly reasonable.</span>
<a id="L131"></a><span class="ln"> 131</span>  <span class="hljs-comment">///</span>
<a id="L132"></a><span class="ln"> 132</span>  <span class="hljs-comment">/// `typeof&lt;...&gt;.Assembly.Location` is the assembly&#39;s own directory, which is a property</span>
<a id="L133"></a><span class="ln"> 133</span>  <span class="hljs-comment">/// of the RUN and survives both scenarios. A single-file publish has an empty `Location`,</span>
<a id="L134"></a><span class="ln"> 134</span>  <span class="hljs-comment">/// so that case falls through to the working directory rather than throwing — `None` is</span>
<a id="L135"></a><span class="ln"> 135</span>  <span class="hljs-comment">/// the honest answer there, not a fabricated path.</span>
<a id="L136"></a><span class="ln"> 136</span>  <span class="hljs-keyword">let</span> assemblyRepoRoot () <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L137"></a><span class="ln"> 137</span>      <span class="hljs-keyword">let</span> asmDir <span class="hljs-symbol">=</span>
<a id="L138"></a><span class="ln"> 138</span>          <span class="hljs-keyword">try</span>
<a id="L139"></a><span class="ln"> 139</span>              <span class="hljs-keyword">let</span> loc <span class="hljs-symbol">=</span> <span class="hljs-title">Reflection</span>.<span class="hljs-title">Assembly</span>.<span class="hljs-title">GetExecutingAssembly</span>().<span class="hljs-title">Location</span>
<a id="L140"></a><span class="ln"> 140</span>              <span class="hljs-keyword">if</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> loc <span class="hljs-keyword">then</span> <span class="hljs-title">None</span> <span class="hljs-keyword">else</span> <span class="hljs-title">Some</span> loc
<a id="L141"></a><span class="ln"> 141</span>          <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L142"></a><span class="ln"> 142</span>              <span class="hljs-comment">// A shadow-copied or otherwise relocated assembly can refuse to report its</span>
<a id="L143"></a><span class="ln"> 143</span>              <span class="hljs-comment">// location. Falling back to the host base directory is still better than</span>
<a id="L144"></a><span class="ln"> 144</span>              <span class="hljs-comment">// inventing a path, and the caller falls back again if it is not in a repo.</span>
<a id="L145"></a><span class="ln"> 145</span>              <span class="hljs-title">Some</span> <span class="hljs-title">AppContext</span>.<span class="hljs-title">BaseDirectory</span>
<a id="L146"></a><span class="ln"> 146</span>  
<a id="L147"></a><span class="ln"> 147</span>      <span class="hljs-keyword">match</span> asmDir <span class="hljs-keyword">with</span>
<a id="L148"></a><span class="ln"> 148</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L149"></a><span class="ln"> 149</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> loc <span class="hljs-symbol">-&gt;</span>
<a id="L150"></a><span class="ln"> 150</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> loc <span class="hljs-keyword">with</span>
<a id="L151"></a><span class="ln"> 151</span>          <span class="hljs-symbol">|</span> d <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> d) <span class="hljs-symbol">-&gt;</span> findRepoRootUpward d
<a id="L152"></a><span class="ln"> 152</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> findRepoRootUpward <span class="hljs-title">AppContext</span>.<span class="hljs-title">BaseDirectory</span>
<a id="L153"></a><span class="ln"> 153</span>  
<a id="L154"></a><span class="ln"> 154</span>  <span class="hljs-comment">/// The root of the repository the CALLER is running in, found at runtime.</span>
<a id="L155"></a><span class="ln"> 155</span>  <span class="hljs-comment">///</span>
<a id="L156"></a><span class="ln"> 156</span>  <span class="hljs-comment">/// This is the correct answer for scripts and tools, which run from a directory the user</span>
<a id="L157"></a><span class="ln"> 157</span>  <span class="hljs-comment">/// chose. It walks up from the working directory, so `dotnet fsi scripts/foo.fsx` works</span>
<a id="L158"></a><span class="ln"> 158</span>  <span class="hljs-comment">/// from anywhere inside the checkout. It is deliberately NOT cached across calls, because</span>
<a id="L159"></a><span class="ln"> 159</span>  <span class="hljs-comment">/// a test may change the working directory between cases and a cached value would</span>
<a id="L160"></a><span class="ln"> 160</span>  <span class="hljs-comment">/// silently describe the first one.</span>
<a id="L161"></a><span class="ln"> 161</span>  <span class="hljs-keyword">let</span> cwdRepoRoot () <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L162"></a><span class="ln"> 162</span>      findRepoRootUpward (<span class="hljs-title">Directory</span>.<span class="hljs-title">GetCurrentDirectory</span>())
<a id="L163"></a><span class="ln"> 163</span>  
<a id="L164"></a><span class="ln"> 164</span>  <span class="hljs-comment">/// The repository root, from whichever signal is available.</span>
<a id="L165"></a><span class="ln"> 165</span>  <span class="hljs-comment">///</span>
<a id="L166"></a><span class="ln"> 166</span>  <span class="hljs-comment">/// Order matters: an explicit `SAGEFS_REPO_ROOT` wins (an operator who knows where their</span>
<a id="L167"></a><span class="ln"> 167</span>  <span class="hljs-comment">/// checkout is should not have to be guessed at), then the assembly&#39;s own location (the</span>
<a id="L168"></a><span class="ln"> 168</span>  <span class="hljs-comment">/// most trustworthy, because it is where this code provably came from), then the working</span>
<a id="L169"></a><span class="ln"> 169</span>  <span class="hljs-comment">/// directory for a script with no assembly of its own.</span>
<a id="L170"></a><span class="ln"> 170</span>  <span class="hljs-comment">///</span>
<a id="L171"></a><span class="ln"> 171</span>  <span class="hljs-comment">/// Never returns a hardcoded path, so a checkout anywhere on the machine works.</span>
<a id="L172"></a><span class="ln"> 172</span>  <span class="hljs-keyword">let</span> repoRoot () <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L173"></a><span class="ln"> 173</span>      <span class="hljs-keyword">let</span> fromEnv <span class="hljs-symbol">=</span>
<a id="L174"></a><span class="ln"> 174</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> <span class="hljs-string">&quot;SAGEFS_REPO_ROOT&quot;</span> <span class="hljs-keyword">with</span>
<a id="L175"></a><span class="ln"> 175</span>          <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span>
<a id="L176"></a><span class="ln"> 176</span>          <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L177"></a><span class="ln"> 177</span>          <span class="hljs-symbol">|</span> v <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> v
<a id="L178"></a><span class="ln"> 178</span>  
<a id="L179"></a><span class="ln"> 179</span>      <span class="hljs-keyword">match</span> fromEnv <span class="hljs-keyword">with</span>
<a id="L180"></a><span class="ln"> 180</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> r <span class="hljs-symbol">-&gt;</span> findRepoRootUpward r
<a id="L181"></a><span class="ln"> 181</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L182"></a><span class="ln"> 182</span>          <span class="hljs-keyword">match</span> assemblyRepoRoot () <span class="hljs-keyword">with</span>
<a id="L183"></a><span class="ln"> 183</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> r <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> r
<a id="L184"></a><span class="ln"> 184</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> cwdRepoRoot ()
<a id="L185"></a><span class="ln"> 185</span>  
<a id="L186"></a><span class="ln"> 186</span>  <span class="hljs-comment">/// The repository root, or a thrown error that says where it looked.</span>
<a id="L187"></a><span class="ln"> 187</span>  <span class="hljs-comment">///</span>
<a id="L188"></a><span class="ln"> 188</span>  <span class="hljs-comment">/// For call sites that genuinely cannot proceed without it — most tests that read a</span>
<a id="L189"></a><span class="ln"> 189</span>  <span class="hljs-comment">/// checked-in fixture. The message names BOTH signals tried, because &quot;file not found&quot;</span>
<a id="L190"></a><span class="ln"> 190</span>  <span class="hljs-comment">/// without that is a debugging session and with it is one line.</span>
<a id="L191"></a><span class="ln"> 191</span>  <span class="hljs-keyword">let</span> requireRepoRoot () <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L192"></a><span class="ln"> 192</span>      <span class="hljs-keyword">match</span> repoRoot () <span class="hljs-keyword">with</span>
<a id="L193"></a><span class="ln"> 193</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> r <span class="hljs-symbol">-&gt;</span> r
<a id="L194"></a><span class="ln"> 194</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L195"></a><span class="ln"> 195</span>          failwithf
<a id="L196"></a><span class="ln"> 196</span>              <span class="hljs-string">&quot;Could not locate the %s repository. Looked upward from the assembly location (%s) and the working directory (%s). \</span>
<a id="L197"></a><span class="ln"> 197</span>  <span class="hljs-string">             Run from inside a checkout, or set SAGEFS_REPO_ROOT to point at it.&quot;</span>
<a id="L198"></a><span class="ln"> 198</span>              <span class="hljs-title">RepoMarker</span>
<a id="L199"></a><span class="ln"> 199</span>              (<span class="hljs-title">AppContext</span>.<span class="hljs-title">BaseDirectory</span>)
<a id="L200"></a><span class="ln"> 200</span>              (<span class="hljs-title">Directory</span>.<span class="hljs-title">GetCurrentDirectory</span>())
<a id="L201"></a><span class="ln"> 201</span>  
<a id="L202"></a><span class="ln"> 202</span>  <span class="hljs-comment">/// What a worktree&#39;s `.git` FILE starts with before the path of its admin directory.</span>
<a id="L203"></a><span class="ln"> 203</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L204"></a><span class="ln"> 204</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">GitFilePointerPrefix</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;gitdir:&quot;</span>
<a id="L205"></a><span class="ln"> 205</span>  
<a id="L206"></a><span class="ln"> 206</span>  <span class="hljs-comment">/// The name of git&#39;s own directory, both at a checkout&#39;s root and at the top of a worktree&#39;s admin path.</span>
<a id="L207"></a><span class="ln"> 207</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L208"></a><span class="ln"> 208</span>  <span class="hljs-keyword">let</span> <span class="hljs-title">GitDirName</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;.git&quot;</span>
<a id="L209"></a><span class="ln"> 209</span>  
<a id="L210"></a><span class="ln"> 210</span>  <span class="hljs-comment">/// The MAIN checkout `root` belongs to. A normal checkout is its own main checkout. A git worktree has a `.git`</span>
<a id="L211"></a><span class="ln"> 211</span>  <span class="hljs-comment">/// FILE whose pointer names `&lt;main&gt;/.git/worktrees/&lt;name&gt;`, so its main checkout is the parent of the `.git`</span>
<a id="L212"></a><span class="ln"> 212</span>  <span class="hljs-comment">/// directory that pointer passes through (a relative pointer is read against the worktree). Anything unreadable</span>
<a id="L213"></a><span class="ln"> 213</span>  <span class="hljs-comment">/// answers `root` itself: a guess at another directory would be worse than the honest one.</span>
<a id="L214"></a><span class="ln"> 214</span>  <span class="hljs-keyword">let</span> mainCheckoutRoot (root<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L215"></a><span class="ln"> 215</span>      <span class="hljs-keyword">let</span> gitPath <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(root, <span class="hljs-title">GitDirName</span>)
<a id="L216"></a><span class="ln"> 216</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> gitPath <span class="hljs-keyword">with</span>
<a id="L217"></a><span class="ln"> 217</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> root
<a id="L218"></a><span class="ln"> 218</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L219"></a><span class="ln"> 219</span>          <span class="hljs-keyword">try</span>
<a id="L220"></a><span class="ln"> 220</span>              <span class="hljs-keyword">let</span> contents <span class="hljs-symbol">=</span> (<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span> gitPath).<span class="hljs-title">Trim</span>()
<a id="L221"></a><span class="ln"> 221</span>              <span class="hljs-keyword">let</span> pointer <span class="hljs-symbol">=</span>
<a id="L222"></a><span class="ln"> 222</span>                  <span class="hljs-keyword">match</span> contents.<span class="hljs-title">StartsWith</span>(<span class="hljs-title">GitFilePointerPrefix</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>) <span class="hljs-keyword">with</span>
<a id="L223"></a><span class="ln"> 223</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> contents.<span class="hljs-title">Substring</span>(<span class="hljs-title">GitFilePointerPrefix</span>.<span class="hljs-title">Length</span>).<span class="hljs-title">Trim</span>()
<a id="L224"></a><span class="ln"> 224</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> contents
<a id="L225"></a><span class="ln"> 225</span>              <span class="hljs-keyword">let</span> adminDir <span class="hljs-symbol">=</span>
<a id="L226"></a><span class="ln"> 226</span>                  <span class="hljs-keyword">match</span> <span class="hljs-title">Path</span>.<span class="hljs-title">IsPathRooted</span> pointer <span class="hljs-keyword">with</span>
<a id="L227"></a><span class="ln"> 227</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> pointer
<a id="L228"></a><span class="ln"> 228</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(root, pointer))
<a id="L229"></a><span class="ln"> 229</span>              <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> upToGitDir (dir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L230"></a><span class="ln"> 230</span>                  <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> dir <span class="hljs-keyword">with</span>
<a id="L231"></a><span class="ln"> 231</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L232"></a><span class="ln"> 232</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L233"></a><span class="ln"> 233</span>                      <span class="hljs-keyword">match</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">TrimEndingDirectorySeparator</span> dir) <span class="hljs-symbol">=</span> <span class="hljs-title">GitDirName</span> <span class="hljs-keyword">with</span>
<a id="L234"></a><span class="ln"> 234</span>                      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> dir <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.ofObj
<a id="L235"></a><span class="ln"> 235</span>                      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> upToGitDir (<span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> dir)
<a id="L236"></a><span class="ln"> 236</span>              upToGitDir adminDir <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue root
<a id="L237"></a><span class="ln"> 237</span>          <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L238"></a><span class="ln"> 238</span>              root
<a id="L239"></a><span class="ln"> 239</span>  
<a id="L240"></a><span class="ln"> 240</span>  <span class="hljs-comment">/// Where a repository that lives NEXT TO this one (`sagefs.nvim`) is checked out: a child of the main checkout&#39;s</span>
<a id="L241"></a><span class="ln"> 241</span>  <span class="hljs-comment">/// parent. From a worktree the repo root&#39;s own parent is `&lt;main&gt;/.claude/worktrees`, which holds no siblings,</span>
<a id="L242"></a><span class="ln"> 242</span>  <span class="hljs-comment">/// so the lookup goes through `mainCheckoutRoot` and finds the same directory from either kind of checkout.</span>
<a id="L243"></a><span class="ln"> 243</span>  <span class="hljs-keyword">let</span> siblingCheckoutDir (root<span class="hljs-symbol">:</span> string) (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L244"></a><span class="ln"> 244</span>      <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span>(mainCheckoutRoot root), name) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span>
<a id="L245"></a><span class="ln"> 245</span>  
<a id="L246"></a><span class="ln"> 246</span>  <span class="hljs-comment">/// `requireRepoRoot` joined with one or more relative segments.</span>
<a id="L247"></a><span class="ln"> 247</span>  <span class="hljs-comment">///</span>
<a id="L248"></a><span class="ln"> 248</span>  <span class="hljs-comment">/// The single place relative paths are built, so no call site concatenates separators</span>
<a id="L249"></a><span class="ln"> 249</span>  <span class="hljs-comment">/// by hand.</span>
<a id="L250"></a><span class="ln"> 250</span>  <span class="hljs-keyword">let</span> repoPath ([<span class="hljs-symbol">&lt;</span><span class="hljs-title">ParamArray</span><span class="hljs-symbol">&gt;</span>] segments<span class="hljs-symbol">:</span> string array) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L251"></a><span class="ln"> 251</span>      segments <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.fold (<span class="hljs-keyword">fun</span> acc seg <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(acc, seg)) (requireRepoRoot ())
<a id="L252"></a><span class="ln"> 252</span>  
<a id="L253"></a><span class="ln"> 253</span>  <span class="hljs-comment">/// `repoPath`, resolved to a canonical full path.</span>
<a id="L254"></a><span class="ln"> 254</span>  <span class="hljs-comment">///</span>
<a id="L255"></a><span class="ln"> 255</span>  <span class="hljs-comment">/// `Path.GetFullPath` collapses `.` and `..` without touching the filesystem, so this is</span>
<a id="L256"></a><span class="ln"> 256</span>  <span class="hljs-comment">/// free and makes two spellings of one location compare equal.</span>
<a id="L257"></a><span class="ln"> 257</span>  <span class="hljs-keyword">let</span> repoPathFull ([<span class="hljs-symbol">&lt;</span><span class="hljs-title">ParamArray</span><span class="hljs-symbol">&gt;</span>] segments<span class="hljs-symbol">:</span> string array) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L258"></a><span class="ln"> 258</span>      repoPath segments <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span>
</pre></body></html>