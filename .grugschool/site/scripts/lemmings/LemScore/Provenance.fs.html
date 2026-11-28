<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>scripts/lemmings/LemScore/Provenance.fs</title>
<link rel="stylesheet" href="../../../grug.css">
<link rel="stylesheet" href="../../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../../index.html">back to the school</a></p>
<h1>scripts/lemmings/LemScore/Provenance.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// What the harness can and cannot promise about a run: whether the stdio bridge and the shared</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// daemon are the same build, the limits of the sandbox that no run can remove, and a tripwire</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// for the one wall the sandbox does not have (the daemon runs the lemming&#39;s code outside it).</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// Pure: no files, no network.</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">LemScore</span>.<span class="hljs-title">Provenance</span>
<a id="L6"></a><span class="ln">   6</span>  
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">LemScore</span>.<span class="hljs-title">Types</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">LemScore</span>.<span class="hljs-title">CmdcStream</span>
<a id="L11"></a><span class="ln">  11</span>  
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">// ---- bridge vs daemon -------------------------------------------------------------------</span>
<a id="L13"></a><span class="ln">  13</span>  
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// Do the lemming&#39;s stdio bridge and the shared daemon come from the same commit?</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">VersionMatch</span> <span class="hljs-symbol">=</span>
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SameBuild</span>
<a id="L17"></a><span class="ln">  17</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SkewedBuild</span>
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UnknownBuild</span>
<a id="L19"></a><span class="ln">  19</span>  
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">VersionMatch</span> <span class="hljs-symbol">=</span>
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-keyword">let</span> toString (m<span class="hljs-symbol">:</span> <span class="hljs-title">VersionMatch</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L22"></a><span class="ln">  22</span>      <span class="hljs-keyword">match</span> m <span class="hljs-keyword">with</span>
<a id="L23"></a><span class="ln">  23</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SameBuild</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;same&quot;</span>
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SkewedBuild</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;skewed&quot;</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">UnknownBuild</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;unknown&quot;</span>
<a id="L26"></a><span class="ln">  26</span>  
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-keyword">let</span> tryParse (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">VersionMatch</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-keyword">match</span> text <span class="hljs-keyword">with</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;same&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> <span class="hljs-title">SameBuild</span>
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;skewed&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> <span class="hljs-title">SkewedBuild</span>
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;unknown&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> <span class="hljs-title">UnknownBuild</span>
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;&#39;%s&#39; is not one of same, skewed, unknown&quot;</span> other)
<a id="L33"></a><span class="ln">  33</span>  
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> versionToken <span class="hljs-symbol">=</span> <span class="hljs-title">Regex</span>(<span class="hljs-string">@&quot;\d+\.\d+\.\d+[0-9A-Za-z.+\-]*&quot;</span>, <span class="hljs-title">RegexOptions</span>.<span class="hljs-title">Compiled</span>)
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> commitOf <span class="hljs-symbol">=</span> <span class="hljs-title">Regex</span>(<span class="hljs-string">@&quot;\+([0-9a-fA-F]{7,40})&quot;</span>, <span class="hljs-title">RegexOptions</span>.<span class="hljs-title">Compiled</span>)
<a id="L36"></a><span class="ln">  36</span>  
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">/// The first version-looking token in free text (&quot;SageFs 0.6.875+72b286a9&quot; gives &quot;0.6.875+72b286a9&quot;).</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-keyword">let</span> versionOf (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-keyword">match</span> versionToken.<span class="hljs-title">Match</span> text <span class="hljs-keyword">with</span>
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-symbol">|</span> m <span class="hljs-keyword">when</span> m.<span class="hljs-title">Success</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> m.<span class="hljs-title">Value</span>
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L42"></a><span class="ln">  42</span>  
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">/// Two builds are the same when their commit hashes agree (one may be a prefix of the other,</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-comment">/// since a version can carry a short hash), or, with no hash on either side, when the versions</span>
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-comment">/// are equal. A hash on one side only proves nothing, so it is Unknown.</span>
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-keyword">let</span> compareBuilds (daemon<span class="hljs-symbol">:</span> string) (bridge<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">VersionMatch</span> <span class="hljs-symbol">=</span>
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-keyword">match</span> versionOf daemon, versionOf bridge <span class="hljs-keyword">with</span>
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> d, <span class="hljs-title">Some</span> b <span class="hljs-symbol">-&gt;</span>
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-keyword">match</span> commitOf.<span class="hljs-title">Match</span> d, commitOf.<span class="hljs-title">Match</span> b <span class="hljs-keyword">with</span>
<a id="L50"></a><span class="ln">  50</span>      <span class="hljs-symbol">|</span> dm, bm <span class="hljs-keyword">when</span> dm.<span class="hljs-title">Success</span> <span class="hljs-symbol">&amp;&amp;</span> bm.<span class="hljs-title">Success</span> <span class="hljs-symbol">-&gt;</span>
<a id="L51"></a><span class="ln">  51</span>        <span class="hljs-keyword">let</span> dh, bh <span class="hljs-symbol">=</span> dm.<span class="hljs-title">Groups</span>.[<span class="hljs-number">1</span>].<span class="hljs-title">Value</span>.<span class="hljs-title">ToLowerInvariant</span>(), bm.<span class="hljs-title">Groups</span>.[<span class="hljs-number">1</span>].<span class="hljs-title">Value</span>.<span class="hljs-title">ToLowerInvariant</span>()
<a id="L52"></a><span class="ln">  52</span>        <span class="hljs-keyword">match</span> dh.<span class="hljs-title">StartsWith</span> bh <span class="hljs-symbol">||</span> bh.<span class="hljs-title">StartsWith</span> dh <span class="hljs-keyword">with</span>
<a id="L53"></a><span class="ln">  53</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SameBuild</span>
<a id="L54"></a><span class="ln">  54</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SkewedBuild</span>
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-symbol">|</span> dm, bm <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> dm.<span class="hljs-title">Success</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> bm.<span class="hljs-title">Success</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">if</span> d <span class="hljs-symbol">=</span> b <span class="hljs-keyword">then</span> <span class="hljs-title">SameBuild</span> <span class="hljs-keyword">else</span> <span class="hljs-title">SkewedBuild</span>
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UnknownBuild</span>
<a id="L57"></a><span class="ln">  57</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UnknownBuild</span>
<a id="L58"></a><span class="ln">  58</span>  
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-keyword">let</span> skewFellOver (daemon<span class="hljs-symbol">:</span> string) (bridge<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">FellOver</span> list <span class="hljs-symbol">=</span>
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-keyword">match</span> compareBuilds daemon bridge <span class="hljs-keyword">with</span>
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SkewedBuild</span> <span class="hljs-symbol">-&gt;</span>
<a id="L62"></a><span class="ln">  62</span>      [ { <span class="hljs-title">Stage</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Preflight</span>
<a id="L63"></a><span class="ln">  63</span>          <span class="hljs-title">Symptom</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;the lemming&#39;s bridge and the shared daemon are different builds, so a protocol or tool-surface difference may be the skew, not the model or SageFs&quot;</span>
<a id="L64"></a><span class="ln">  64</span>          <span class="hljs-title">Evidence</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;daemon %s; bridge %s&quot;</span> daemon bridge } ]
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SameBuild</span> <span class="hljs-symbol">|</span> <span class="hljs-title">UnknownBuild</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L66"></a><span class="ln">  66</span>  
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-comment">// ---- what the sandbox does not wall off -------------------------------------------------</span>
<a id="L68"></a><span class="ln">  68</span>  
<a id="L69"></a><span class="ln">  69</span>  <span class="hljs-comment">/// Listed in every summary.json, so no verdict is read without them.</span>
<a id="L70"></a><span class="ln">  70</span>  <span class="hljs-keyword">let</span> knownLimits (harness<span class="hljs-symbol">:</span> <span class="hljs-title">Harness</span>) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-keyword">let</span> always <span class="hljs-symbol">=</span>
<a id="L72"></a><span class="ln">  72</span>      [ <span class="hljs-string">&quot;Code the lemming sends to SageFs (send_fsharp_code, check_fsharp_code, hot reload, builds started by create_project_session) runs in the shared daemon&#39;s FSI host and build processes, which are NOT inside the sandbox and have the daemon owner&#39;s full file access. Through an eval a lemming can read or write anything that user can, and can start a session anywhere. Only the lemming&#39;s own processes are walled.&quot;</span>
<a id="L73"></a><span class="ln">  73</span>        <span class="hljs-string">&quot;The daemon is shared. Its sessions list shows other agents&#39; sessions and project paths to the lemming, and stop_session, switch_session and release_work_lease can reach sessions that are not the lemming&#39;s. Cleanup stops only sessions under the run directory, so a session the lemming started elsewhere is not stopped (the Isolation findings list the ones the harness noticed).&quot;</span>
<a id="L74"></a><span class="ln">  74</span>        <span class="hljs-string">&quot;The Command Code credential (~/.commandcode/auth.json) is bound read-only into the sandbox because cmdc needs it, the network is open, and the model runs with --yolo, so the model&#39;s shell can read and send it.&quot;</span>
<a id="L75"></a><span class="ln">  75</span>        <span class="hljs-string">&quot;The sandbox stops the lemming&#39;s processes from seeing or signalling anything on the host, and from writing outside the run directory. It does not stop what the daemon does for it, and it cannot hide a file the daemon reads for it.&quot;</span> ]
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-keyword">match</span> harness <span class="hljs-keyword">with</span>
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Cmdc</span> <span class="hljs-symbol">-&gt;</span> always
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CmdcNvim</span> <span class="hljs-symbol">|</span> <span class="hljs-title">CmdcVscode</span> <span class="hljs-symbol">-&gt;</span>
<a id="L79"></a><span class="ln">  79</span>      always <span class="hljs-symbol">@</span> [ <span class="hljs-string">&quot;The editor driver is not a boundary: its verbs are a closed set, but keys, typed text and the command palette can still reach any other editor command, including a terminal. The sandbox is the boundary.&quot;</span> ]
<a id="L80"></a><span class="ln">  80</span>  
<a id="L81"></a><span class="ln">  81</span>  <span class="hljs-keyword">type</span> <span class="hljs-keyword">private</span> <span class="hljs-title">PathHit</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Turn</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">Tool</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">Paths</span><span class="hljs-symbol">:</span> string list }
<a id="L82"></a><span class="ln">  82</span>  
<a id="L83"></a><span class="ln">  83</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> systemPath <span class="hljs-symbol">=</span>
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-title">Regex</span>(<span class="hljs-string">@&quot;(?&lt;![\w./~-])(?:~|/(?:home|root|etc|var|mnt|opt|run|proc|sys|srv|media))(?:/[^\s&quot;</span><span class="hljs-string">&quot;&#39;\;,)\]}`]*)?&quot;</span>, <span class="hljs-title">RegexOptions</span>.<span class="hljs-title">Compiled</span>)
<a id="L85"></a><span class="ln">  85</span>  
<a id="L86"></a><span class="ln">  86</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> pathTools <span class="hljs-symbol">=</span> set [ <span class="hljs-string">&quot;send_fsharp_code&quot;</span>; <span class="hljs-string">&quot;check_fsharp_code&quot;</span>; <span class="hljs-string">&quot;create_project_session&quot;</span>; <span class="hljs-string">&quot;create_solution_session&quot;</span>; <span class="hljs-string">&quot;create_bare_session&quot;</span> ]
<a id="L87"></a><span class="ln">  87</span>  
<a id="L88"></a><span class="ln">  88</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> under (dir<span class="hljs-symbol">:</span> string) (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-keyword">let</span> root <span class="hljs-symbol">=</span> dir.<span class="hljs-title">TrimEnd</span>(&#39;<span class="hljs-symbol">/</span>&#39;)
<a id="L90"></a><span class="ln">  90</span>    path <span class="hljs-symbol">=</span> root <span class="hljs-symbol">||</span> path.<span class="hljs-title">StartsWith</span>(root <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;/&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>)
<a id="L91"></a><span class="ln">  91</span>  
<a id="L92"></a><span class="ln">  92</span>  <span class="hljs-comment">/// Absolute paths in what a lemming sent to a daemon tool that run outside the sandbox. A tripwire</span>
<a id="L93"></a><span class="ln">  93</span>  <span class="hljs-comment">/// read off the stream, not a wall: code can build a path at runtime, and a path in a comment</span>
<a id="L94"></a><span class="ln">  94</span>  <span class="hljs-comment">/// counts. It exists so a lemming that reached outside its run directory is noticed, not so the</span>
<a id="L95"></a><span class="ln">  95</span>  <span class="hljs-comment">/// daemon is protected.</span>
<a id="L96"></a><span class="ln">  96</span>  <span class="hljs-keyword">let</span> outsideRunDir (runDir<span class="hljs-symbol">:</span> string) (calls<span class="hljs-symbol">:</span> <span class="hljs-title">ToolCall</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">FellOver</span> list <span class="hljs-symbol">=</span>
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-keyword">let</span> hits <span class="hljs-symbol">=</span>
<a id="L98"></a><span class="ln">  98</span>      calls
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> isSagefsCall c <span class="hljs-symbol">&amp;&amp;</span> pathTools.<span class="hljs-title">Contains</span>(sagefsToolName c))
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span>
<a id="L101"></a><span class="ln"> 101</span>        <span class="hljs-keyword">let</span> paths <span class="hljs-symbol">=</span>
<a id="L102"></a><span class="ln"> 102</span>          systemPath.<span class="hljs-title">Matches</span> c.<span class="hljs-title">Input</span>
<a id="L103"></a><span class="ln"> 103</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map _.<span class="hljs-title">Value</span>
<a id="L104"></a><span class="ln"> 104</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.filter (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> (under runDir p))
<a id="L105"></a><span class="ln"> 105</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.distinct
<a id="L106"></a><span class="ln"> 106</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.ofSeq
<a id="L107"></a><span class="ln"> 107</span>        <span class="hljs-keyword">match</span> paths <span class="hljs-keyword">with</span>
<a id="L108"></a><span class="ln"> 108</span>        <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L109"></a><span class="ln"> 109</span>        <span class="hljs-symbol">|</span> ps <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> { <span class="hljs-title">Turn</span> <span class="hljs-symbol">=</span> c.<span class="hljs-title">Turn</span>; <span class="hljs-title">Tool</span> <span class="hljs-symbol">=</span> sagefsToolName c; <span class="hljs-title">Paths</span> <span class="hljs-symbol">=</span> ps })
<a id="L110"></a><span class="ln"> 110</span>    hits
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> h <span class="hljs-symbol">-&gt;</span>
<a id="L112"></a><span class="ln"> 112</span>      { <span class="hljs-title">Stage</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Isolation</span>
<a id="L113"></a><span class="ln"> 113</span>        <span class="hljs-title">Symptom</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;%s named a path outside the run directory, and the daemon runs it outside the sandbox (a tripwire, not proof it was read or written)&quot;</span> h.<span class="hljs-title">Tool</span>
<a id="L114"></a><span class="ln"> 114</span>        <span class="hljs-title">Evidence</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;turn %d: %s&quot;</span> h.<span class="hljs-title">Turn</span> (h.<span class="hljs-title">Paths</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.truncate <span class="hljs-number">4</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span>) })
<a id="L115"></a><span class="ln"> 115</span>  
</pre></body></html>