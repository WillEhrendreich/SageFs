<!doctype html><html lang="en" data-theme="day"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>scripts/pre-push.fsx</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'night' ? 'night' : 'day'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>scripts/pre-push.fsx</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">// scripts/pre-push.fsx   the git pre-push hook: refuse a master push that is not shippable.</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">//</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">// Not run by hand. git runs it as the pre-push hook through the shim next to it, `scripts/pre-push`, which</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">// `scripts/install-hooks.fsx` links into .git/hooks. (`dotnet fsi` only runs files that end in .fsx, and git</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">// runs the hook under the name `pre-push`, so the shim is a one-line shebang that names this file.)</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">//</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">// Refuses to push master to a commit that has not passed scripts/local-gate.fsx on this machine. The check is</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">// only a file lookup, so pushing a gated commit is instant. To gate and push in one step, run</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">// `dotnet fsi scripts/ship.fsx`.</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">//</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">// A master push must also RAISE the version. Publishing is keyed on it, and NuGet&#39;s --skip-duplicate means a</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">// repeated version ships nothing at all while the pipeline stays green. Nothing bumps on commit any more</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">// (scripts/ship.fsx owns it), so this is where the rule is enforced.</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">//</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">// Emergency override (logged, never silent): SAGEFS_SKIP_GATE=1 git push ...</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">// The self-hosted &quot;main build&quot; job still runs the full gate on an ungated commit before promoting anything,</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">// so the override skips only the local wait.</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">//</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">// The decisions are ReleaseRules.judgePush, tested in SageFs.Tests; this file is the IO around it: stdin</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">// (the lines git feeds a pre-push hook), `git show`, the gate&#39;s pass records, stderr and the override log.</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">//</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">// Exit codes: 0 every pushed ref is fine; 1 at least one is refused.</span>
<a id="L23"></a><span class="ln">  23</span>  #load <span class="hljs-string">&quot;ReleaseRules.fs&quot;</span>
<a id="L24"></a><span class="ln">  24</span>  
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L28"></a><span class="ln">  28</span>  
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">// ── named values ─────────────────────────────────────────────────────────────</span>
<a id="L30"></a><span class="ln">  30</span>  
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-keyword">let</span> gitTimeout <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span> <span class="hljs-number">30.</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-keyword">let</span> gateHome <span class="hljs-symbol">=</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> <span class="hljs-string">&quot;SAGEFS_GATE_HOME&quot;</span> <span class="hljs-keyword">with</span>
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(<span class="hljs-title">Environment</span>.<span class="hljs-title">GetFolderPath</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">SpecialFolder</span>.<span class="hljs-title">UserProfile</span>, <span class="hljs-string">&quot;.local&quot;</span>, <span class="hljs-string">&quot;share&quot;</span>, <span class="hljs-string">&quot;sagefs-gate&quot;</span>)
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-symbol">|</span> path <span class="hljs-symbol">-&gt;</span> path
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-keyword">let</span> overridesLog <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(gateHome, <span class="hljs-string">&quot;overrides.log&quot;</span>)
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-keyword">let</span> skipGate <span class="hljs-symbol">=</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> <span class="hljs-string">&quot;SAGEFS_SKIP_GATE&quot;</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;1&quot;</span>
<a id="L38"></a><span class="ln">  38</span>  
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-comment">// ── facts about the world ────────────────────────────────────────────────────</span>
<a id="L40"></a><span class="ln">  40</span>  
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-comment">/// `git show &lt;sha&gt;:Directory.Build.props`, or None when git cannot show it (an object this clone lacks).</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-keyword">let</span> propsAt (sha<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-keyword">try</span>
<a id="L44"></a><span class="ln">  44</span>      <span class="hljs-keyword">let</span> psi <span class="hljs-symbol">=</span> <span class="hljs-title">ProcessStartInfo</span>(<span class="hljs-string">&quot;git&quot;</span>)
<a id="L45"></a><span class="ln">  45</span>      [ <span class="hljs-string">&quot;show&quot;</span>; sha <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;:Directory.Build.props&quot;</span> ] <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter psi.<span class="hljs-title">ArgumentList</span>.<span class="hljs-title">Add</span>
<a id="L46"></a><span class="ln">  46</span>      psi.<span class="hljs-title">UseShellExecute</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">false</span>
<a id="L47"></a><span class="ln">  47</span>      psi.<span class="hljs-title">RedirectStandardOutput</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L48"></a><span class="ln">  48</span>      psi.<span class="hljs-title">RedirectStandardError</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-keyword">use</span> p <span class="hljs-symbol">=</span> <span class="hljs-title">Process</span>.<span class="hljs-title">Start</span> psi
<a id="L50"></a><span class="ln">  50</span>      <span class="hljs-keyword">let</span> out <span class="hljs-symbol">=</span> p.<span class="hljs-title">StandardOutput</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-keyword">let</span> err <span class="hljs-symbol">=</span> p.<span class="hljs-title">StandardError</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-keyword">match</span> p.<span class="hljs-title">WaitForExit</span> gitTimeout <span class="hljs-symbol">&amp;&amp;</span> p.<span class="hljs-title">ExitCode</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L53"></a><span class="ln">  53</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> out.<span class="hljs-title">Result</span>
<a id="L54"></a><span class="ln">  54</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L56"></a><span class="ln">  56</span>  
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-comment">/// How many release commits the pushed range carries. One push to master is one release: the pipeline</span>
<a id="L58"></a><span class="ln">  58</span>  <span class="hljs-comment">/// publishes the version at the tip, so a range with two release commits in it loses the first one</span>
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-comment">/// silently. The marker is the commit subject `scripts/ship.fsx` writes (ReleaseRules.releaseSubject), and</span>
<a id="L60"></a><span class="ln">  60</span>  <span class="hljs-comment">/// ReleaseRules.releaseShasIn is the one reader of it, shared with ship&#39;s own bump plan.</span>
<a id="L61"></a><span class="ln">  61</span>  <span class="hljs-comment">/// A count of zero when git cannot answer means &quot;nothing to say about the range&quot;, not &quot;no releases&quot;:</span>
<a id="L62"></a><span class="ln">  62</span>  <span class="hljs-comment">/// the rule below refuses only on a count above one, so an unreadable range never blocks a push on its own.</span>
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-keyword">let</span> releaseCommitsInRange (fromSha<span class="hljs-symbol">:</span> string) (toSha<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-keyword">try</span>
<a id="L65"></a><span class="ln">  65</span>      <span class="hljs-keyword">let</span> psi <span class="hljs-symbol">=</span> <span class="hljs-title">ProcessStartInfo</span>(<span class="hljs-string">&quot;git&quot;</span>)
<a id="L66"></a><span class="ln">  66</span>      [ <span class="hljs-string">&quot;log&quot;</span>; <span class="hljs-string">&quot;--format=%H %s&quot;</span>; fromSha <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;..&quot;</span> <span class="hljs-symbol">+</span> toSha ] <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter psi.<span class="hljs-title">ArgumentList</span>.<span class="hljs-title">Add</span>
<a id="L67"></a><span class="ln">  67</span>      psi.<span class="hljs-title">UseShellExecute</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">false</span>
<a id="L68"></a><span class="ln">  68</span>      psi.<span class="hljs-title">RedirectStandardOutput</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L69"></a><span class="ln">  69</span>      psi.<span class="hljs-title">RedirectStandardError</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-keyword">use</span> p <span class="hljs-symbol">=</span> <span class="hljs-title">Process</span>.<span class="hljs-title">Start</span> psi
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-keyword">let</span> out <span class="hljs-symbol">=</span> p.<span class="hljs-title">StandardOutput</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-keyword">let</span> err <span class="hljs-symbol">=</span> p.<span class="hljs-title">StandardError</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-keyword">match</span> p.<span class="hljs-title">WaitForExit</span> gitTimeout <span class="hljs-symbol">&amp;&amp;</span> p.<span class="hljs-title">ExitCode</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> out.<span class="hljs-title">Result</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">ReleaseRules</span>.releaseShasIn <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.length
<a id="L75"></a><span class="ln">  75</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span>
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span>
<a id="L77"></a><span class="ln">  77</span>  
<a id="L78"></a><span class="ln">  78</span>  <span class="hljs-comment">/// The blobs over GitHub&#39;s 100 MB limit that the pushed range carries. &quot;git rev-list --objects&quot; names</span>
<a id="L79"></a><span class="ln">  79</span>  <span class="hljs-comment">/// every object the range adds, including blobs a later commit deleted, and &quot;git cat-file --batch-check&quot;</span>
<a id="L80"></a><span class="ln">  80</span>  <span class="hljs-comment">/// sizes them, so this finds the file a push would be refused for rather than the one the tip is missing.</span>
<a id="L81"></a><span class="ln">  81</span>  <span class="hljs-comment">/// An empty list when git cannot answer: the server is the last word, and a broken probe must not block</span>
<a id="L82"></a><span class="ln">  82</span>  <span class="hljs-comment">/// a push on its own.</span>
<a id="L83"></a><span class="ln">  83</span>  <span class="hljs-keyword">let</span> oversizedBlobsInRange (fromSha<span class="hljs-symbol">:</span> string) (toSha<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">ReleaseRules</span>.<span class="hljs-title">OversizedBlob</span> list <span class="hljs-symbol">=</span>
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-keyword">try</span>
<a id="L85"></a><span class="ln">  85</span>      <span class="hljs-keyword">let</span> psiList <span class="hljs-symbol">=</span> <span class="hljs-title">ProcessStartInfo</span>(<span class="hljs-string">&quot;git&quot;</span>)
<a id="L86"></a><span class="ln">  86</span>      [ <span class="hljs-string">&quot;rev-list&quot;</span>; <span class="hljs-string">&quot;--objects&quot;</span>; fromSha <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;..&quot;</span> <span class="hljs-symbol">+</span> toSha ] <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter psiList.<span class="hljs-title">ArgumentList</span>.<span class="hljs-title">Add</span>
<a id="L87"></a><span class="ln">  87</span>      psiList.<span class="hljs-title">UseShellExecute</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">false</span>
<a id="L88"></a><span class="ln">  88</span>      psiList.<span class="hljs-title">RedirectStandardOutput</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L89"></a><span class="ln">  89</span>      psiList.<span class="hljs-title">RedirectStandardError</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L90"></a><span class="ln">  90</span>      <span class="hljs-keyword">use</span> listProc <span class="hljs-symbol">=</span> <span class="hljs-title">Process</span>.<span class="hljs-title">Start</span> psiList
<a id="L91"></a><span class="ln">  91</span>      <span class="hljs-keyword">let</span> objects <span class="hljs-symbol">=</span> listProc.<span class="hljs-title">StandardOutput</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-keyword">let</span> listErr <span class="hljs-symbol">=</span> listProc.<span class="hljs-title">StandardError</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L93"></a><span class="ln">  93</span>      <span class="hljs-keyword">match</span> listProc.<span class="hljs-title">WaitForExit</span> gitTimeout <span class="hljs-symbol">&amp;&amp;</span> listProc.<span class="hljs-title">ExitCode</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L95"></a><span class="ln">  95</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L96"></a><span class="ln">  96</span>        <span class="hljs-keyword">let</span> psiCheck <span class="hljs-symbol">=</span> <span class="hljs-title">ProcessStartInfo</span>(<span class="hljs-string">&quot;git&quot;</span>)
<a id="L97"></a><span class="ln">  97</span>        [ <span class="hljs-string">&quot;cat-file&quot;</span>; <span class="hljs-string">&quot;--batch-check=%(objecttype) %(objectsize) %(rest)&quot;</span> ] <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter psiCheck.<span class="hljs-title">ArgumentList</span>.<span class="hljs-title">Add</span>
<a id="L98"></a><span class="ln">  98</span>        psiCheck.<span class="hljs-title">UseShellExecute</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">false</span>
<a id="L99"></a><span class="ln">  99</span>        psiCheck.<span class="hljs-title">RedirectStandardInput</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L100"></a><span class="ln"> 100</span>        psiCheck.<span class="hljs-title">RedirectStandardOutput</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L101"></a><span class="ln"> 101</span>        psiCheck.<span class="hljs-title">RedirectStandardError</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L102"></a><span class="ln"> 102</span>        <span class="hljs-keyword">use</span> checkProc <span class="hljs-symbol">=</span> <span class="hljs-title">Process</span>.<span class="hljs-title">Start</span> psiCheck
<a id="L103"></a><span class="ln"> 103</span>        <span class="hljs-comment">// Read before writing: the object list is longer than a pipe buffer, so the child fills stdout while</span>
<a id="L104"></a><span class="ln"> 104</span>        <span class="hljs-comment">// the parent is still writing stdin and both wait forever.</span>
<a id="L105"></a><span class="ln"> 105</span>        <span class="hljs-keyword">let</span> sized <span class="hljs-symbol">=</span> checkProc.<span class="hljs-title">StandardOutput</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L106"></a><span class="ln"> 106</span>        <span class="hljs-keyword">let</span> checkErr <span class="hljs-symbol">=</span> checkProc.<span class="hljs-title">StandardError</span>.<span class="hljs-title">ReadToEndAsync</span>()
<a id="L107"></a><span class="ln"> 107</span>        checkProc.<span class="hljs-title">StandardInput</span>.<span class="hljs-title">Write</span> objects.<span class="hljs-title">Result</span>
<a id="L108"></a><span class="ln"> 108</span>        checkProc.<span class="hljs-title">StandardInput</span>.<span class="hljs-title">Close</span>()
<a id="L109"></a><span class="ln"> 109</span>        <span class="hljs-keyword">match</span> checkProc.<span class="hljs-title">WaitForExit</span> gitTimeout <span class="hljs-symbol">&amp;&amp;</span> checkProc.<span class="hljs-title">ExitCode</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L110"></a><span class="ln"> 110</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L111"></a><span class="ln"> 111</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L112"></a><span class="ln"> 112</span>          sized.<span class="hljs-title">Result</span>.<span class="hljs-title">Replace</span>(<span class="hljs-string">&quot;\r\n&quot;</span>, <span class="hljs-string">&quot;\n&quot;</span>).<span class="hljs-title">Split</span>(&#39;\n&#39;)
<a id="L113"></a><span class="ln"> 113</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.choose (<span class="hljs-keyword">fun</span> line <span class="hljs-symbol">-&gt;</span>
<a id="L114"></a><span class="ln"> 114</span>            <span class="hljs-keyword">match</span> line.<span class="hljs-title">Split</span>(&#39; &#39;) <span class="hljs-keyword">with</span>
<a id="L115"></a><span class="ln"> 115</span>            <span class="hljs-symbol">|</span> [<span class="hljs-symbol">|</span> <span class="hljs-string">&quot;blob&quot;</span>; bytes; path <span class="hljs-symbol">|</span>] <span class="hljs-keyword">when</span> path <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span>
<a id="L116"></a><span class="ln"> 116</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">Int64</span>.<span class="hljs-title">TryParse</span> bytes <span class="hljs-keyword">with</span>
<a id="L117"></a><span class="ln"> 117</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, size <span class="hljs-keyword">when</span> size <span class="hljs-symbol">&gt;</span> <span class="hljs-title">ReleaseRules</span>.githubBlobLimitBytes <span class="hljs-symbol">-&gt;</span>
<a id="L118"></a><span class="ln"> 118</span>                <span class="hljs-title">Some</span>({ <span class="hljs-title">ReleaseRules</span>.<span class="hljs-title">Path</span> <span class="hljs-symbol">=</span> path; <span class="hljs-title">ReleaseRules</span>.<span class="hljs-title">Bytes</span> <span class="hljs-symbol">=</span> size })
<a id="L119"></a><span class="ln"> 119</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L120"></a><span class="ln"> 120</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L121"></a><span class="ln"> 121</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.sortByDescending (<span class="hljs-keyword">fun</span> blob <span class="hljs-symbol">-&gt;</span> blob.<span class="hljs-title">Bytes</span>)
<a id="L122"></a><span class="ln"> 122</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.ofArray
<a id="L123"></a><span class="ln"> 123</span>    <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> []
<a id="L124"></a><span class="ln"> 124</span>  
<a id="L125"></a><span class="ln"> 125</span>  <span class="hljs-keyword">let</span> facts <span class="hljs-symbol">:</span> <span class="hljs-title">ReleaseRules</span>.<span class="hljs-title">PushFacts</span> <span class="hljs-symbol">=</span>
<a id="L126"></a><span class="ln"> 126</span>    { <span class="hljs-title">VersionAt</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> sha <span class="hljs-symbol">-&gt;</span> propsAt sha <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.bind <span class="hljs-title">ReleaseRules</span>.versionIn
<a id="L127"></a><span class="ln"> 127</span>      <span class="hljs-title">HasPass</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> sha <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(gateHome, <span class="hljs-string">&quot;passed&quot;</span>, sha, <span class="hljs-string">&quot;ok&quot;</span>))
<a id="L128"></a><span class="ln"> 128</span>      <span class="hljs-title">SkipGate</span> <span class="hljs-symbol">=</span> skipGate
<a id="L129"></a><span class="ln"> 129</span>      <span class="hljs-title">ReleaseCountInRange</span> <span class="hljs-symbol">=</span> releaseCommitsInRange
<a id="L130"></a><span class="ln"> 130</span>      <span class="hljs-title">OversizedBlobsInRange</span> <span class="hljs-symbol">=</span> oversizedBlobsInRange }
<a id="L131"></a><span class="ln"> 131</span>  
<a id="L132"></a><span class="ln"> 132</span>  <span class="hljs-comment">/// The override is logged, never silent: one line per ungated push, kept next to the gate&#39;s own state.</span>
<a id="L133"></a><span class="ln"> 133</span>  <span class="hljs-keyword">let</span> recordOverride (sha<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-keyword">try</span>
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span> gateHome <span class="hljs-symbol">|&gt;</span> ignore
<a id="L136"></a><span class="ln"> 136</span>      <span class="hljs-title">File</span>.<span class="hljs-title">AppendAllText</span>(overridesLog, sprintf <span class="hljs-string">&quot;%s skip-gate %s\n&quot;</span> (<span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">Now</span>.<span class="hljs-title">ToString</span> <span class="hljs-string">&quot;yyyy-MM-dd&#39;T&#39;HH:mm:sszzz&quot;</span>) sha)
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L138"></a><span class="ln"> 138</span>  
<a id="L139"></a><span class="ln"> 139</span>  <span class="hljs-comment">// ── the hook ─────────────────────────────────────────────────────────────────</span>
<a id="L140"></a><span class="ln"> 140</span>  
<a id="L141"></a><span class="ln"> 141</span>  <span class="hljs-keyword">let</span> pushedRefs <span class="hljs-symbol">:</span> <span class="hljs-title">ReleaseRules</span>.<span class="hljs-title">PushedRef</span> list <span class="hljs-symbol">=</span>
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-title">Seq</span>.initInfinite (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Console</span>.<span class="hljs-title">In</span>.<span class="hljs-title">ReadLine</span>())
<a id="L143"></a><span class="ln"> 143</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.takeWhile (<span class="hljs-keyword">fun</span> line <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> (isNull line))
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.choose <span class="hljs-title">ReleaseRules</span>.parsePushLine
<a id="L145"></a><span class="ln"> 145</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.ofSeq
<a id="L146"></a><span class="ln"> 146</span>  
<a id="L147"></a><span class="ln"> 147</span>  <span class="hljs-keyword">let</span> verdicts <span class="hljs-symbol">=</span> pushedRefs <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-title">ReleaseRules</span>.judgePush facts)
<a id="L148"></a><span class="ln"> 148</span>  
<a id="L149"></a><span class="ln"> 149</span>  <span class="hljs-keyword">for</span> verdict <span class="hljs-keyword">in</span> verdicts <span class="hljs-keyword">do</span>
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-title">ReleaseRules</span>.messagesFor verdict <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (eprintfn <span class="hljs-string">&quot;%s&quot;</span>)
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-keyword">match</span> verdict <span class="hljs-keyword">with</span>
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ReleaseRules</span>.<span class="hljs-title">SkippedGate</span> sha <span class="hljs-symbol">-&gt;</span> recordOverride sha
<a id="L153"></a><span class="ln"> 153</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L154"></a><span class="ln"> 154</span>  
<a id="L155"></a><span class="ln"> 155</span>  exit (<span class="hljs-keyword">if</span> <span class="hljs-title">List</span>.exists <span class="hljs-title">ReleaseRules</span>.refuses verdicts <span class="hljs-keyword">then</span> <span class="hljs-number">1</span> <span class="hljs-keyword">else</span> <span class="hljs-number">0</span>)
<a id="L156"></a><span class="ln"> 156</span>  
</pre></body></html>