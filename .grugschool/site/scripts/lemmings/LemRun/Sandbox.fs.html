<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>scripts/lemmings/LemRun/Sandbox.fs</title>
<link rel="stylesheet" href="../../../grug.css">
<link rel="stylesheet" href="../../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../../index.html">back to the school</a></p>
<h1>scripts/lemmings/LemRun/Sandbox.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// The bubblewrap sandbox every lemming-facing process runs in, as pure functions from a description</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// to an argument list. Nothing here starts a process, so every wall can be read and tested as data.</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">///</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// The sandbox: the toolchain read-only, a tmpfs HOME, its own pid, ipc and uts namespaces (so it</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// cannot see or signal a host process, the shared daemon included), a cleared environment, and</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// only the working directory, a scratch directory and the run&#39;s own NuGet folder writable. The</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// network is NOT isolated unless asked: the model API and localhost are reachable, because the</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// lemming&#39;s MCP bridge talks to the daemon over localhost. What the daemon does for a lemming is</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// outside this sandbox (README.md, Isolation).</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">LemRun</span>.<span class="hljs-title">Sandbox</span>
<a id="L11"></a><span class="ln">  11</span>  
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L13"></a><span class="ln">  13</span>  
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// Whether the sandbox can reach the network. An oracle that runs the lemming&#39;s code is isolated.</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Network</span> <span class="hljs-symbol">=</span>
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NetworkOpen</span>
<a id="L17"></a><span class="ln">  17</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NetworkIsolated</span>
<a id="L18"></a><span class="ln">  18</span>  
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// What the core sandbox is built from.</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Core</span> <span class="hljs-symbol">=</span>
<a id="L21"></a><span class="ln">  21</span>    { <span class="hljs-title">Home</span><span class="hljs-symbol">:</span> string
<a id="L22"></a><span class="ln">  22</span>      <span class="hljs-title">RunDir</span><span class="hljs-symbol">:</span> string
<a id="L23"></a><span class="ln">  23</span>      <span class="hljs-title">Workdir</span><span class="hljs-symbol">:</span> string
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-comment">/// A directory put on PATH ahead of the system&#39;s (cmdc&#39;s, say).</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-title">ExtraPath</span><span class="hljs-symbol">:</span> string option
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-comment">/// The user&#39;s NuGet cache exists: it is mounted read-only as a fallback folder.</span>
<a id="L27"></a><span class="ln">  27</span>      <span class="hljs-title">NugetCache</span><span class="hljs-symbol">:</span> bool
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-comment">/// The global tools (the published `sagefs`, which can stop the shared daemon) are hidden.</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-title">MaskDotnetTools</span><span class="hljs-symbol">:</span> bool
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-comment">/// Stored builds the sandbox may read, mounted read-only at their own paths.</span>
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-title">ReadOnlyMounts</span><span class="hljs-symbol">:</span> string list }
<a id="L32"></a><span class="ln">  32</span>  
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-comment">/// The directory of the SDK the lemming builds with, and the scratch area it writes to.</span>
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-keyword">let</span> dotnetHome (c<span class="hljs-symbol">:</span> <span class="hljs-title">Core</span>) <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(c.<span class="hljs-title">RunDir</span>, <span class="hljs-string">&quot;dotnethome&quot;</span>)
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-keyword">let</span> sbxDir (c<span class="hljs-symbol">:</span> <span class="hljs-title">Core</span>) <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(c.<span class="hljs-title">RunDir</span>, <span class="hljs-string">&quot;out&quot;</span>, <span class="hljs-string">&quot;sbx&quot;</span>)
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-keyword">let</span> binDir (c<span class="hljs-symbol">:</span> <span class="hljs-title">Core</span>) <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(c.<span class="hljs-title">RunDir</span>, <span class="hljs-string">&quot;bin&quot;</span>)
<a id="L37"></a><span class="ln">  37</span>  
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> mount (flag<span class="hljs-symbol">:</span> string) (src<span class="hljs-symbol">:</span> string) (dst<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> [ flag; src; dst ]
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> roBind (p<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> mount <span class="hljs-string">&quot;--ro-bind&quot;</span> p p
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> bind (p<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> mount <span class="hljs-string">&quot;--bind&quot;</span> p p
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> setenv (name<span class="hljs-symbol">:</span> string) (value<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> [ <span class="hljs-string">&quot;--setenv&quot;</span>; name; value ]
<a id="L42"></a><span class="ln">  42</span>  
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">/// The core sandbox. The same arguments the bash harness built, in the same order.</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-keyword">let</span> baseArgs (c<span class="hljs-symbol">:</span> <span class="hljs-title">Core</span>) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-keyword">let</span> nuget <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dotnetHome c, <span class="hljs-string">&quot;nuget&quot;</span>)
<a id="L46"></a><span class="ln">  46</span>    [ [ <span class="hljs-string">&quot;--die-with-parent&quot;</span>; <span class="hljs-string">&quot;--unshare-pid&quot;</span>; <span class="hljs-string">&quot;--unshare-ipc&quot;</span>; <span class="hljs-string">&quot;--unshare-uts&quot;</span>; <span class="hljs-string">&quot;--clearenv&quot;</span> ]
<a id="L47"></a><span class="ln">  47</span>      roBind <span class="hljs-string">&quot;/usr&quot;</span> <span class="hljs-symbol">@</span> roBind <span class="hljs-string">&quot;/etc&quot;</span>
<a id="L48"></a><span class="ln">  48</span>      [ <span class="hljs-string">&quot;--symlink&quot;</span>; <span class="hljs-string">&quot;usr/bin&quot;</span>; <span class="hljs-string">&quot;/bin&quot;</span>; <span class="hljs-string">&quot;--symlink&quot;</span>; <span class="hljs-string">&quot;usr/sbin&quot;</span>; <span class="hljs-string">&quot;/sbin&quot;</span>; <span class="hljs-string">&quot;--symlink&quot;</span>; <span class="hljs-string">&quot;usr/lib&quot;</span>; <span class="hljs-string">&quot;/lib&quot;</span>; <span class="hljs-string">&quot;--symlink&quot;</span>; <span class="hljs-string">&quot;usr/lib64&quot;</span>; <span class="hljs-string">&quot;/lib64&quot;</span> ]
<a id="L49"></a><span class="ln">  49</span>      roBind <span class="hljs-string">&quot;/run/systemd/resolve&quot;</span>
<a id="L50"></a><span class="ln">  50</span>      [ <span class="hljs-string">&quot;--proc&quot;</span>; <span class="hljs-string">&quot;/proc&quot;</span>; <span class="hljs-string">&quot;--dev&quot;</span>; <span class="hljs-string">&quot;/dev&quot;</span>; <span class="hljs-string">&quot;--tmpfs&quot;</span>; <span class="hljs-string">&quot;/tmp&quot;</span>; <span class="hljs-string">&quot;--tmpfs&quot;</span>; c.<span class="hljs-title">Home</span> ]
<a id="L51"></a><span class="ln">  51</span>      roBind (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(c.<span class="hljs-title">Home</span>, <span class="hljs-string">&quot;.dotnet&quot;</span>))
<a id="L52"></a><span class="ln">  52</span>      roBind (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(c.<span class="hljs-title">Home</span>, <span class="hljs-string">&quot;.local&quot;</span>, <span class="hljs-string">&quot;share&quot;</span>, <span class="hljs-string">&quot;mise&quot;</span>))
<a id="L53"></a><span class="ln">  53</span>      bind c.<span class="hljs-title">Workdir</span>
<a id="L54"></a><span class="ln">  54</span>      roBind (binDir c)
<a id="L55"></a><span class="ln">  55</span>      (c.<span class="hljs-title">ReadOnlyMounts</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect roBind)
<a id="L56"></a><span class="ln">  56</span>      bind (dotnetHome c)
<a id="L57"></a><span class="ln">  57</span>      bind (sbxDir c)
<a id="L58"></a><span class="ln">  58</span>      [ <span class="hljs-string">&quot;--chdir&quot;</span>; c.<span class="hljs-title">Workdir</span> ]
<a id="L59"></a><span class="ln">  59</span>      setenv <span class="hljs-string">&quot;HOME&quot;</span> c.<span class="hljs-title">Home</span> <span class="hljs-symbol">@</span> setenv <span class="hljs-string">&quot;TERM&quot;</span> <span class="hljs-string">&quot;dumb&quot;</span> <span class="hljs-symbol">@</span> setenv <span class="hljs-string">&quot;LANG&quot;</span> <span class="hljs-string">&quot;C.UTF-8&quot;</span>
<a id="L60"></a><span class="ln">  60</span>      setenv <span class="hljs-string">&quot;PATH&quot;</span> (sprintf <span class="hljs-string">&quot;%s/.dotnet:%s/.dotnet/tools:%s/usr/bin:/bin&quot;</span> c.<span class="hljs-title">Home</span> c.<span class="hljs-title">Home</span> (<span class="hljs-keyword">match</span> c.<span class="hljs-title">ExtraPath</span> <span class="hljs-keyword">with</span> <span class="hljs-title">Some</span> p <span class="hljs-symbol">-&gt;</span> p <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;:&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>))
<a id="L61"></a><span class="ln">  61</span>      setenv <span class="hljs-string">&quot;DOTNET_ROOT&quot;</span> (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(c.<span class="hljs-title">Home</span>, <span class="hljs-string">&quot;.dotnet&quot;</span>)) <span class="hljs-symbol">@</span> setenv <span class="hljs-string">&quot;DOTNET_CLI_HOME&quot;</span> (dotnetHome c)
<a id="L62"></a><span class="ln">  62</span>      setenv <span class="hljs-string">&quot;DOTNET_CLI_TELEMETRY_OPTOUT&quot;</span> <span class="hljs-string">&quot;1&quot;</span> <span class="hljs-symbol">@</span> setenv <span class="hljs-string">&quot;DOTNET_NOLOGO&quot;</span> <span class="hljs-string">&quot;1&quot;</span> <span class="hljs-symbol">@</span> setenv <span class="hljs-string">&quot;DOTNET_SKIP_FIRST_TIME_EXPERIENCE&quot;</span> <span class="hljs-string">&quot;1&quot;</span>
<a id="L63"></a><span class="ln">  63</span>      setenv <span class="hljs-string">&quot;NUGET_PACKAGES&quot;</span> (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(nuget, <span class="hljs-string">&quot;packages&quot;</span>))
<a id="L64"></a><span class="ln">  64</span>      setenv <span class="hljs-string">&quot;NUGET_HTTP_CACHE_PATH&quot;</span> (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(nuget, <span class="hljs-string">&quot;http&quot;</span>))
<a id="L65"></a><span class="ln">  65</span>      setenv <span class="hljs-string">&quot;NUGET_PLUGINS_CACHE_PATH&quot;</span> (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(nuget, <span class="hljs-string">&quot;plugins&quot;</span>))
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-comment">// The packages the lemming restores go to a cache of this run&#39;s own, and the user&#39;s package cache</span>
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-comment">// is only a read-only fallback, so a restore cannot change what the next build on this machine sees.</span>
<a id="L68"></a><span class="ln">  68</span>      (<span class="hljs-keyword">match</span> c.<span class="hljs-title">NugetCache</span> <span class="hljs-keyword">with</span>
<a id="L69"></a><span class="ln">  69</span>       <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L70"></a><span class="ln">  70</span>         <span class="hljs-keyword">let</span> cache <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(c.<span class="hljs-title">Home</span>, <span class="hljs-string">&quot;.nuget&quot;</span>, <span class="hljs-string">&quot;packages&quot;</span>)
<a id="L71"></a><span class="ln">  71</span>         roBind cache <span class="hljs-symbol">@</span> setenv <span class="hljs-string">&quot;NUGET_FALLBACK_PACKAGES&quot;</span> cache
<a id="L72"></a><span class="ln">  72</span>       <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> [])
<a id="L73"></a><span class="ln">  73</span>      (<span class="hljs-keyword">match</span> c.<span class="hljs-title">MaskDotnetTools</span> <span class="hljs-keyword">with</span>
<a id="L74"></a><span class="ln">  74</span>       <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-string">&quot;--tmpfs&quot;</span>; <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(c.<span class="hljs-title">Home</span>, <span class="hljs-string">&quot;.dotnet&quot;</span>, <span class="hljs-string">&quot;tools&quot;</span>) ]
<a id="L75"></a><span class="ln">  75</span>       <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []) ]
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.concat
<a id="L77"></a><span class="ln">  77</span>  
<a id="L78"></a><span class="ln">  78</span>  <span class="hljs-comment">/// What cmdc is given on top of the core sandbox: its own private ~/.commandcode with only the</span>
<a id="L79"></a><span class="ln">  79</span>  <span class="hljs-comment">/// credential bound over it, read-only, plus the caller&#39;s extra environment and mounts.</span>
<a id="L80"></a><span class="ln">  80</span>  <span class="hljs-keyword">let</span> lemmingArgs (c<span class="hljs-symbol">:</span> <span class="hljs-title">Core</span>) (extraEnv<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list) (extraBwrap<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L81"></a><span class="ln">  81</span>    <span class="hljs-keyword">let</span> commandcode <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(c.<span class="hljs-title">Home</span>, <span class="hljs-string">&quot;.commandcode&quot;</span>)
<a id="L82"></a><span class="ln">  82</span>    baseArgs c
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-symbol">@</span> mount <span class="hljs-string">&quot;--bind&quot;</span> (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(c.<span class="hljs-title">RunDir</span>, <span class="hljs-string">&quot;cmdchome&quot;</span>)) commandcode
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-symbol">@</span> mount <span class="hljs-string">&quot;--ro-bind&quot;</span> (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(commandcode, <span class="hljs-string">&quot;auth.json&quot;</span>)) (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(commandcode, <span class="hljs-string">&quot;auth.json&quot;</span>))
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-symbol">@</span> setenv <span class="hljs-string">&quot;COMMANDCODE_SKIP_UPDATES&quot;</span> <span class="hljs-string">&quot;1&quot;</span>
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-symbol">@</span> (extraEnv <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect (<span class="hljs-keyword">fun</span> (k, v) <span class="hljs-symbol">-&gt;</span> setenv k v))
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-symbol">@</span> extraBwrap
<a id="L88"></a><span class="ln">  88</span>  
<a id="L89"></a><span class="ln">  89</span>  <span class="hljs-comment">/// The sandbox for an oracle that runs code the lemming wrote: the core sandbox, no network unless</span>
<a id="L90"></a><span class="ln">  90</span>  <span class="hljs-comment">/// the run needs a restore, and no credentials (nothing here binds them).</span>
<a id="L91"></a><span class="ln">  91</span>  <span class="hljs-keyword">let</span> execArgs (c<span class="hljs-symbol">:</span> <span class="hljs-title">Core</span>) (network<span class="hljs-symbol">:</span> <span class="hljs-title">Network</span>) (extraBwrap<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L92"></a><span class="ln">  92</span>    baseArgs c
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-symbol">@</span> (<span class="hljs-keyword">match</span> network <span class="hljs-keyword">with</span>
<a id="L94"></a><span class="ln">  94</span>       <span class="hljs-symbol">|</span> <span class="hljs-title">NetworkIsolated</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-string">&quot;--unshare-net&quot;</span> ]
<a id="L95"></a><span class="ln">  95</span>       <span class="hljs-symbol">|</span> <span class="hljs-title">NetworkOpen</span> <span class="hljs-symbol">-&gt;</span> [])
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-symbol">@</span> extraBwrap
<a id="L97"></a><span class="ln">  97</span>  
<a id="L98"></a><span class="ln">  98</span>  <span class="hljs-comment">/// The command that ends a process after a limit, the way the bash harness did, so its exit</span>
<a id="L99"></a><span class="ln">  99</span>  <span class="hljs-comment">/// codes (124 on the limit, 137 when it had to KILL) mean what they always meant.</span>
<a id="L100"></a><span class="ln"> 100</span>  <span class="hljs-keyword">let</span> withTimeout (killAfterSeconds<span class="hljs-symbol">:</span> int) (seconds<span class="hljs-symbol">:</span> int) (command<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L101"></a><span class="ln"> 101</span>    [ <span class="hljs-string">&quot;timeout&quot;</span>; sprintf <span class="hljs-string">&quot;--kill-after=%d&quot;</span> killAfterSeconds; string seconds ] <span class="hljs-symbol">@</span> command
<a id="L102"></a><span class="ln"> 102</span>  
<a id="L103"></a><span class="ln"> 103</span>  <span class="hljs-comment">/// The command line cmdc is run with, headless, on a free model.</span>
<a id="L104"></a><span class="ln"> 104</span>  <span class="hljs-keyword">let</span> cmdcCommand (prompt<span class="hljs-symbol">:</span> string) (model<span class="hljs-symbol">:</span> string) (maxTurns<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L105"></a><span class="ln"> 105</span>    [ <span class="hljs-string">&quot;cmdc&quot;</span>; <span class="hljs-string">&quot;-p&quot;</span>; prompt; <span class="hljs-string">&quot;--model&quot;</span>; model; <span class="hljs-string">&quot;--max-turns&quot;</span>; string maxTurns
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-string">&quot;--output-format&quot;</span>; <span class="hljs-string">&quot;json&quot;</span>; <span class="hljs-string">&quot;--yolo&quot;</span>; <span class="hljs-string">&quot;--no-session&quot;</span>; <span class="hljs-string">&quot;--skip-onboarding&quot;</span>; <span class="hljs-string">&quot;--no-auto-update&quot;</span> ]
<a id="L107"></a><span class="ln"> 107</span>  
<a id="L108"></a><span class="ln"> 108</span>  <span class="hljs-comment">/// Runs inside the sandbox, in place of the shell the bash harness used: runs the command, and when</span>
<a id="L109"></a><span class="ln"> 109</span>  <span class="hljs-comment">/// it has exited lists what is still alive in the sandbox (the residue of processes) into</span>
<a id="L110"></a><span class="ln"> 110</span>  <span class="hljs-comment">/// `&lt;out/sbx&gt;/ps.txt`. Everything in the sandbox dies with it, so this is a record, not a cleanup.</span>
<a id="L111"></a><span class="ln"> 111</span>  <span class="hljs-comment">/// The exit code is the command&#39;s.</span>
<a id="L112"></a><span class="ln"> 112</span>  <span class="hljs-keyword">let</span> supervise (psDir<span class="hljs-symbol">:</span> string) (command<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L113"></a><span class="ln"> 113</span>    <span class="hljs-keyword">match</span> command <span class="hljs-keyword">with</span>
<a id="L114"></a><span class="ln"> 114</span>    <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">2</span>
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-symbol">|</span> file <span class="hljs-symbol">::</span> args <span class="hljs-symbol">-&gt;</span>
<a id="L116"></a><span class="ln"> 116</span>      <span class="hljs-keyword">let</span> code <span class="hljs-symbol">=</span> <span class="hljs-title">Proc</span>.runInheriting (<span class="hljs-title">Proc</span>.spec file args)
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-keyword">let</span> ps <span class="hljs-symbol">=</span> <span class="hljs-title">Proc</span>.run (<span class="hljs-title">Proc</span>.spec <span class="hljs-string">&quot;ps&quot;</span> [ <span class="hljs-string">&quot;-eo&quot;</span>; <span class="hljs-string">&quot;pid,ppid,etimes,args&quot;</span>; <span class="hljs-string">&quot;--no-headers&quot;</span> ]) <span class="hljs-title">None</span>
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(psDir, <span class="hljs-string">&quot;ps.txt&quot;</span>), ps.<span class="hljs-title">Stdout</span>)
<a id="L119"></a><span class="ln"> 119</span>      code
<a id="L120"></a><span class="ln"> 120</span>  
<a id="L121"></a><span class="ln"> 121</span>  <span class="hljs-comment">/// Creates the directories the sandbox mounts: bubblewrap refuses a mount whose source is missing.</span>
<a id="L122"></a><span class="ln"> 122</span>  <span class="hljs-keyword">let</span> ensureDirs (c<span class="hljs-symbol">:</span> <span class="hljs-title">Core</span>) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L123"></a><span class="ln"> 123</span>    <span class="hljs-keyword">for</span> d <span class="hljs-keyword">in</span> [ dotnetHome c; <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dotnetHome c, <span class="hljs-string">&quot;nuget&quot;</span>); sbxDir c; binDir c ] <span class="hljs-keyword">do</span>
<a id="L124"></a><span class="ln"> 124</span>      <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span> d <span class="hljs-symbol">|&gt;</span> ignore
<a id="L125"></a><span class="ln"> 125</span>  
</pre></body></html>