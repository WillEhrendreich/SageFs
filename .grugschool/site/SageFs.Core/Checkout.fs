<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/Checkout.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/Checkout.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L5"></a><span class="ln">   5</span>  
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// Git checkout identity, computed purely from the filesystem — no `git`</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// subprocess. Phase 0 item 3 of sagefs-multiagent-vision.md &#167;3.2: a checkout</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// marker (`.git`, directory in a normal checkout, FILE in a worktree) is a</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// ROUTING BOUNDARY, and the worktree case needs its own root/branch, not the</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// main checkout&#39;s.</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Checkout</span> <span class="hljs-symbol">=</span>
<a id="L12"></a><span class="ln">  12</span>  
<a id="L13"></a><span class="ln">  13</span>    <span class="hljs-comment">/// A checkout marker on disk: `.git` is a directory in a repository and a</span>
<a id="L14"></a><span class="ln">  14</span>    <span class="hljs-comment">/// FILE (a &quot;gitdir:&quot; pointer) in a git worktree. Semantically the same</span>
<a id="L15"></a><span class="ln">  15</span>    <span class="hljs-comment">/// check as SageFs.FileWatcher.hasCheckoutMarker; kept independent here</span>
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-comment">/// because WorkerProtocol.fs (which needs this) compiles before</span>
<a id="L17"></a><span class="ln">  17</span>    <span class="hljs-comment">/// FileWatcher.fs in SageFs.Core.fsproj — see the module doc on `classify`.</span>
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-keyword">let</span> hasCheckoutMarker (dir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L19"></a><span class="ln">  19</span>      <span class="hljs-keyword">let</span> marker <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, <span class="hljs-string">&quot;.git&quot;</span>)
<a id="L20"></a><span class="ln">  20</span>      <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> marker <span class="hljs-symbol">||</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> marker
<a id="L21"></a><span class="ln">  21</span>  
<a id="L22"></a><span class="ln">  22</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Checkout</span> <span class="hljs-symbol">=</span>
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-comment">/// An ordinary repository checkout — `.git` is a directory at `root`.</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">MainCheckout</span> <span class="hljs-keyword">of</span> root<span class="hljs-symbol">:</span> string
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-comment">/// A `git worktree`-created checkout — `.git` at `root` is a pointer</span>
<a id="L27"></a><span class="ln">  27</span>      <span class="hljs-comment">/// file into the main checkout&#39;s `.git/worktrees/&lt;name&gt;` admin dir, and</span>
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-comment">/// `branch` is that worktree&#39;s own checked-out branch (from its admin</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-comment">/// dir&#39;s own HEAD file, not the main checkout&#39;s).</span>
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Worktree</span> <span class="hljs-keyword">of</span> root<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> branch<span class="hljs-symbol">:</span> string
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotAGitCheckout</span>
<a id="L32"></a><span class="ln">  32</span>  
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-comment">/// Walk up from `startDir` to the nearest checkout marker and classify what</span>
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-comment">/// was found. FIXED (sagefs-multiagent-vision.md &#167;1.6 #2): the previous</span>
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-comment">/// `SessionInfo.findGitRoot` checked `Directory.Exists &quot;.git&quot;` only, so</span>
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-comment">/// from inside a worktree it walked straight past the worktree&#39;s `.git`</span>
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-comment">/// FILE to the main checkout&#39;s `.git` DIRECTORY further up and returned</span>
<a id="L38"></a><span class="ln">  38</span>    <span class="hljs-comment">/// the wrong (main checkout&#39;s) root. This walk stops at the FIRST checkout</span>
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-comment">/// marker of either shape.</span>
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-keyword">let</span> classify (startDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Checkout</span> <span class="hljs-symbol">=</span>
<a id="L41"></a><span class="ln">  41</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> walk (dir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L42"></a><span class="ln">  42</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> dir <span class="hljs-keyword">with</span>
<a id="L43"></a><span class="ln">  43</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L44"></a><span class="ln">  44</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L45"></a><span class="ln">  45</span>          <span class="hljs-keyword">match</span> hasCheckoutMarker dir <span class="hljs-keyword">with</span>
<a id="L46"></a><span class="ln">  46</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> dir
<a id="L47"></a><span class="ln">  47</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L48"></a><span class="ln">  48</span>            <span class="hljs-keyword">let</span> parent <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> dir
<a id="L49"></a><span class="ln">  49</span>            <span class="hljs-keyword">match</span> isNull parent <span class="hljs-symbol">||</span> parent <span class="hljs-symbol">=</span> dir <span class="hljs-keyword">with</span>
<a id="L50"></a><span class="ln">  50</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L51"></a><span class="ln">  51</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> walk parent
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-keyword">match</span> walk startDir <span class="hljs-keyword">with</span>
<a id="L53"></a><span class="ln">  53</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Checkout</span>.<span class="hljs-title">NotAGitCheckout</span>
<a id="L54"></a><span class="ln">  54</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> root <span class="hljs-symbol">-&gt;</span>
<a id="L55"></a><span class="ln">  55</span>        <span class="hljs-keyword">let</span> gitPath <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(root, <span class="hljs-string">&quot;.git&quot;</span>)
<a id="L56"></a><span class="ln">  56</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> gitPath <span class="hljs-keyword">with</span>
<a id="L57"></a><span class="ln">  57</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Checkout</span>.<span class="hljs-title">MainCheckout</span> root
<a id="L58"></a><span class="ln">  58</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L59"></a><span class="ln">  59</span>          <span class="hljs-comment">// `.git` is a FILE: &quot;gitdir: &lt;path-to-this-worktree&#39;s-admin-dir&gt;&quot;,</span>
<a id="L60"></a><span class="ln">  60</span>          <span class="hljs-comment">// e.g. &quot;gitdir: /repo/.git/worktrees/agent-x&quot;. That admin dir has</span>
<a id="L61"></a><span class="ln">  61</span>          <span class="hljs-comment">// its OWN HEAD file naming this worktree&#39;s checked-out branch —</span>
<a id="L62"></a><span class="ln">  62</span>          <span class="hljs-comment">// reading the main checkout&#39;s HEAD instead (the old bug) would</span>
<a id="L63"></a><span class="ln">  63</span>          <span class="hljs-comment">// report every worktree as being on the main checkout&#39;s branch.</span>
<a id="L64"></a><span class="ln">  64</span>          <span class="hljs-keyword">try</span>
<a id="L65"></a><span class="ln">  65</span>            <span class="hljs-keyword">let</span> contents <span class="hljs-symbol">=</span> (<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span> gitPath).<span class="hljs-title">Trim</span>()
<a id="L66"></a><span class="ln">  66</span>            <span class="hljs-keyword">let</span> prefix <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;gitdir:&quot;</span>
<a id="L67"></a><span class="ln">  67</span>            <span class="hljs-keyword">let</span> adminDirRaw <span class="hljs-symbol">=</span>
<a id="L68"></a><span class="ln">  68</span>              <span class="hljs-keyword">match</span> contents.<span class="hljs-title">StartsWith</span>(prefix, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>) <span class="hljs-keyword">with</span>
<a id="L69"></a><span class="ln">  69</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> contents.<span class="hljs-title">Substring</span>(prefix.<span class="hljs-title">Length</span>).<span class="hljs-title">Trim</span>()
<a id="L70"></a><span class="ln">  70</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> contents
<a id="L71"></a><span class="ln">  71</span>            <span class="hljs-keyword">let</span> adminDir <span class="hljs-symbol">=</span>
<a id="L72"></a><span class="ln">  72</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">Path</span>.<span class="hljs-title">IsPathRooted</span> adminDirRaw <span class="hljs-keyword">with</span>
<a id="L73"></a><span class="ln">  73</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> adminDirRaw
<a id="L74"></a><span class="ln">  74</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(root, adminDirRaw))
<a id="L75"></a><span class="ln">  75</span>            <span class="hljs-keyword">let</span> headPath <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(adminDir, <span class="hljs-string">&quot;HEAD&quot;</span>)
<a id="L76"></a><span class="ln">  76</span>            <span class="hljs-keyword">let</span> branch <span class="hljs-symbol">=</span>
<a id="L77"></a><span class="ln">  77</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> headPath <span class="hljs-keyword">with</span>
<a id="L78"></a><span class="ln">  78</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;unknown&quot;</span>
<a id="L79"></a><span class="ln">  79</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L80"></a><span class="ln">  80</span>                <span class="hljs-keyword">let</span> head <span class="hljs-symbol">=</span> (<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span> headPath).<span class="hljs-title">Trim</span>()
<a id="L81"></a><span class="ln">  81</span>                <span class="hljs-keyword">let</span> refPrefix <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;ref: refs/heads/&quot;</span>
<a id="L82"></a><span class="ln">  82</span>                <span class="hljs-keyword">match</span> head.<span class="hljs-title">StartsWith</span>(refPrefix, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-keyword">with</span>
<a id="L83"></a><span class="ln">  83</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> head.<span class="hljs-title">Substring</span>(refPrefix.<span class="hljs-title">Length</span>)
<a id="L84"></a><span class="ln">  84</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> head <span class="hljs-comment">// detached HEAD: the raw commit sha</span>
<a id="L85"></a><span class="ln">  85</span>            <span class="hljs-title">Checkout</span>.<span class="hljs-title">Worktree</span>(root, branch)
<a id="L86"></a><span class="ln">  86</span>          <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L87"></a><span class="ln">  87</span>            <span class="hljs-title">Checkout</span>.<span class="hljs-title">Worktree</span>(root, <span class="hljs-string">&quot;unknown&quot;</span>)
<a id="L88"></a><span class="ln">  88</span>  
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-comment">/// The checkout&#39;s root directory, when it is a git checkout at all.</span>
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-keyword">let</span> root <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L91"></a><span class="ln">  91</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Checkout</span>.<span class="hljs-title">MainCheckout</span> r <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> r
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Checkout</span>.<span class="hljs-title">Worktree</span>(r, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> r
<a id="L93"></a><span class="ln">  93</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Checkout</span>.<span class="hljs-title">NotAGitCheckout</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L94"></a><span class="ln">  94</span>  
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> lastSegment (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L96"></a><span class="ln">  96</span>      <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span>(path.<span class="hljs-title">TrimEnd</span>(&#39;<span class="hljs-symbol">/</span>&#39;, &#39;\\&#39;))
<a id="L97"></a><span class="ln">  97</span>  
<a id="L98"></a><span class="ln">  98</span>    <span class="hljs-comment">/// Short human-readable label — used in list_sessions / the dashboard.</span>
<a id="L99"></a><span class="ln">  99</span>    <span class="hljs-keyword">let</span> describe <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Checkout</span>.<span class="hljs-title">MainCheckout</span> r <span class="hljs-symbol">-&gt;</span> lastSegment r
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Checkout</span>.<span class="hljs-title">Worktree</span>(r, branch) <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s (%s)&quot;</span> (lastSegment r) branch
<a id="L102"></a><span class="ln"> 102</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Checkout</span>.<span class="hljs-title">NotAGitCheckout</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;(not a git checkout)&quot;</span>
<a id="L103"></a><span class="ln"> 103</span>  
</pre></body></html>