<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>scripts/lemmings/LemRun/Oracles.fs</title>
<link rel="stylesheet" href="../../../grug.css">
<link rel="stylesheet" href="../../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../../index.html">back to the school</a></p>
<h1>scripts/lemmings/LemRun/Oracles.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// The oracles: after a lemming has finished and its sessions are cleared, the harness decides what</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// happened, outside the sandbox. The oracle is the verdict; the model&#39;s own account never is.</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">///</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// Each oracle is a case of `Oracle` below, a typed command of this harness, not a program run in the</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// sandbox. Only what must execute code the lemming wrote (a test run) goes into the sandbox, through</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// `Context.Sandboxed`: the same sandbox as the lemming&#39;s, with no network and no credentials. That</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// keeps the sandbox surface to exactly one thing, `dotnet run` on the lemming&#39;s tests, and keeps</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// every check (the diff, the regexes, the stream) in this process where it can be tested.</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">///</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// To add a task: write tasks/&lt;name&gt;.md as a user would write it (do not explain SageFs in it), add</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// an `Oracle` case, map the task name to it in `forTask`, and give it a function below. A task with</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// no oracle is scored HarnessError, never a pass. Logic bigger than a few lines goes in a function</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// of its own (or F# next to it, like oracles/RingBufferOracle).</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">LemRun</span>.<span class="hljs-title">Oracles</span>
<a id="L15"></a><span class="ln">  15</span>  
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">LemRun</span>.<span class="hljs-title">Workspace</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">LemScore</span>.<span class="hljs-title">Program</span>
<a id="L21"></a><span class="ln">  21</span>  
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// The checks a task has. Closed: a task is either one of these or has no oracle.</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Oracle</span> <span class="hljs-symbol">=</span>
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ParseSeed</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SagefsSmallFix</span>
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SagefsReplEval</span>
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Smoke</span>
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-comment">/// A task of the Neovim harness (ui-eval, ui-edit-reeval, ui-live-tests, ui-hot-reload, ui-find-help).</span>
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NeovimTask</span> <span class="hljs-keyword">of</span> task<span class="hljs-symbol">:</span> string
<a id="L30"></a><span class="ln">  30</span>  
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> neovimTasks <span class="hljs-symbol">=</span> [ <span class="hljs-string">&quot;ui-eval&quot;</span>; <span class="hljs-string">&quot;ui-edit-reeval&quot;</span>; <span class="hljs-string">&quot;ui-live-tests&quot;</span>; <span class="hljs-string">&quot;ui-hot-reload&quot;</span>; <span class="hljs-string">&quot;ui-find-help&quot;</span> ]
<a id="L32"></a><span class="ln">  32</span>  
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-keyword">let</span> forTask (task<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Oracle</span> option <span class="hljs-symbol">=</span>
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-keyword">match</span> task <span class="hljs-keyword">with</span>
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;parse-seed&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">ParseSeed</span>
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;sagefs-small-fix&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">SagefsSmallFix</span>
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;sagefs-repl-eval&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">SagefsReplEval</span>
<a id="L38"></a><span class="ln">  38</span>    <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;smoke&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Smoke</span>
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-symbol">|</span> t <span class="hljs-keyword">when</span> <span class="hljs-title">List</span>.contains t neovimTasks <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">NeovimTask</span> t)
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L41"></a><span class="ln">  41</span>  
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-comment">/// What an oracle is given. `Sandboxed` runs a command in the lemming&#39;s sandbox, isolated from the</span>
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">/// network, for at most that many seconds, with extra read-only mounts; a test substitutes its own.</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Context</span> <span class="hljs-symbol">=</span>
<a id="L45"></a><span class="ln">  45</span>    { <span class="hljs-title">RunDir</span><span class="hljs-symbol">:</span> string
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-title">Say</span><span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-comment">/// seconds, extra bubblewrap arguments, the command.</span>
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-title">Sandboxed</span><span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> string list <span class="hljs-symbol">-&gt;</span> string list <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Proc</span>.<span class="hljs-title">Captured</span> }
<a id="L49"></a><span class="ln">  49</span>  
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> workdir (c<span class="hljs-symbol">:</span> <span class="hljs-title">Context</span>) <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(c.<span class="hljs-title">RunDir</span>, <span class="hljs-string">&quot;w&quot;</span>)
<a id="L51"></a><span class="ln">  51</span>  
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> ansi <span class="hljs-symbol">=</span> <span class="hljs-title">Regex</span>(<span class="hljs-string">@&quot;\x1B\[[0-9;?]*[A-Za-z]&quot;</span>, <span class="hljs-title">RegexOptions</span>.<span class="hljs-title">Compiled</span>)
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-keyword">let</span> stripAnsi (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> ansi.<span class="hljs-title">Replace</span>(text, <span class="hljs-string">&quot;&quot;</span>)
<a id="L54"></a><span class="ln">  54</span>  
<a id="L55"></a><span class="ln">  55</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> passingSummary <span class="hljs-symbol">=</span> <span class="hljs-title">Regex</span>(<span class="hljs-string">@&quot;[1-9][0-9]* passed, [0-9]+ ignored, 0 failed, 0 errored&quot;</span>, <span class="hljs-title">RegexOptions</span>.<span class="hljs-title">Compiled</span>)
<a id="L56"></a><span class="ln">  56</span>  
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-comment">/// `echo &quot;$out&quot; | tail -n N`: the last N lines.</span>
<a id="L58"></a><span class="ln">  58</span>  <span class="hljs-keyword">let</span> tailLines (n<span class="hljs-symbol">:</span> int) (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L59"></a><span class="ln">  59</span>    text.<span class="hljs-title">TrimEnd</span>(&#39;\n&#39;).<span class="hljs-title">Split</span>(&#39;\n&#39;) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.rev <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.truncate n <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.rev
<a id="L60"></a><span class="ln">  60</span>  
<a id="L61"></a><span class="ln">  61</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> changedOrUntracked (c<span class="hljs-symbol">:</span> <span class="hljs-title">Context</span>) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-keyword">let</span> lines (r<span class="hljs-symbol">:</span> <span class="hljs-title">Proc</span>.<span class="hljs-title">Captured</span>) <span class="hljs-symbol">=</span> r.<span class="hljs-title">Stdout</span>.<span class="hljs-title">Split</span>(&#39;\n&#39;, <span class="hljs-title">StringSplitOptions</span>.<span class="hljs-title">RemoveEmptyEntries</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L63"></a><span class="ln">  63</span>    lines (hardenedGit (workdir c) [ <span class="hljs-string">&quot;diff&quot;</span>; <span class="hljs-string">&quot;--name-only&quot;</span>; <span class="hljs-title">Env</span>.<span class="hljs-title">Names</span>.baselineTag ])
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-symbol">@</span> lines (hardenedGit (workdir c) [ <span class="hljs-string">&quot;ls-files&quot;</span>; <span class="hljs-string">&quot;--others&quot;</span>; <span class="hljs-string">&quot;--exclude-standard&quot;</span> ])
<a id="L65"></a><span class="ln">  65</span>  
<a id="L66"></a><span class="ln">  66</span>  <span class="hljs-comment">/// How a test run in the sandbox ended. A clean exit AND a passing summary line are both needed,</span>
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-comment">/// because an exit 0 with no summary proves nothing.</span>
<a id="L68"></a><span class="ln">  68</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Suite</span> <span class="hljs-symbol">=</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SuitePassed</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SuiteExited</span> <span class="hljs-keyword">of</span> int
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SuiteNoSummary</span>
<a id="L72"></a><span class="ln">  72</span>  
<a id="L73"></a><span class="ln">  73</span>  <span class="hljs-comment">/// Runs a command that runs the project&#39;s own Expecto suite, in the sandbox, and prints the end of</span>
<a id="L74"></a><span class="ln">  74</span>  <span class="hljs-comment">/// its output.</span>
<a id="L75"></a><span class="ln">  75</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> runSuite (c<span class="hljs-symbol">:</span> <span class="hljs-title">Context</span>) (seconds<span class="hljs-symbol">:</span> int) (tailCount<span class="hljs-symbol">:</span> int) (extraBwrap<span class="hljs-symbol">:</span> string list) (command<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> <span class="hljs-title">Suite</span> <span class="hljs-symbol">=</span>
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-keyword">let</span> ran <span class="hljs-symbol">=</span> c.<span class="hljs-title">Sandboxed</span> seconds extraBwrap command
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-keyword">let</span> output <span class="hljs-symbol">=</span> stripAnsi (ran.<span class="hljs-title">Stdout</span> <span class="hljs-symbol">+</span> ran.<span class="hljs-title">Stderr</span>)
<a id="L78"></a><span class="ln">  78</span>    tailLines tailCount output <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter c.<span class="hljs-title">Say</span>
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-keyword">match</span> ran.<span class="hljs-title">ExitCode</span> <span class="hljs-keyword">with</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-keyword">when</span> passingSummary.<span class="hljs-title">IsMatch</span> output <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SuitePassed</span>
<a id="L81"></a><span class="ln">  81</span>    <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SuiteNoSummary</span>
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-symbol">|</span> code <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SuiteExited</span> code
<a id="L83"></a><span class="ln">  83</span>  
<a id="L84"></a><span class="ln">  84</span>  <span class="hljs-comment">/// parse-seed (fixture demoenv): the project&#39;s own Expecto suite passes in the lemming&#39;s sandbox</span>
<a id="L85"></a><span class="ln">  85</span>  <span class="hljs-comment">/// without network, and the lemming did not touch the tests.</span>
<a id="L86"></a><span class="ln">  86</span>  <span class="hljs-keyword">let</span> parseSeed (c<span class="hljs-symbol">:</span> <span class="hljs-title">Context</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-keyword">let</span> touched <span class="hljs-symbol">=</span> changedOrUntracked c <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span> f.<span class="hljs-title">StartsWith</span> <span class="hljs-string">&quot;DemoEnv.Tests/&quot;</span>)
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-keyword">match</span> touched <span class="hljs-keyword">with</span>
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L90"></a><span class="ln">  90</span>      c.<span class="hljs-title">Say</span> <span class="hljs-string">&quot;the lemming changed the tests instead of the code:&quot;</span>
<a id="L91"></a><span class="ln">  91</span>      touched <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter c.<span class="hljs-title">Say</span>
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-number">1</span>
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-keyword">match</span> runSuite c <span class="hljs-title">Env</span>.<span class="hljs-title">Limits</span>.suiteSeconds <span class="hljs-number">15</span> [] [ <span class="hljs-string">&quot;dotnet&quot;</span>; <span class="hljs-string">&quot;run&quot;</span>; <span class="hljs-string">&quot;--project&quot;</span>; <span class="hljs-string">&quot;DemoEnv.Tests&quot;</span> ] <span class="hljs-keyword">with</span>
<a id="L95"></a><span class="ln">  95</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SuitePassed</span> <span class="hljs-symbol">-&gt;</span>
<a id="L96"></a><span class="ln">  96</span>        c.<span class="hljs-title">Say</span> <span class="hljs-string">&quot;the DemoEnv suite passes&quot;</span>
<a id="L97"></a><span class="ln">  97</span>        <span class="hljs-number">0</span>
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SuiteExited</span> code <span class="hljs-symbol">-&gt;</span>
<a id="L99"></a><span class="ln">  99</span>        c.<span class="hljs-title">Say</span> (sprintf <span class="hljs-string">&quot;the test suite exited %d&quot;</span> code)
<a id="L100"></a><span class="ln"> 100</span>        <span class="hljs-number">1</span>
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SuiteNoSummary</span> <span class="hljs-symbol">-&gt;</span>
<a id="L102"></a><span class="ln"> 102</span>        c.<span class="hljs-title">Say</span> <span class="hljs-string">&quot;the suite exited 0 but no passing summary line was found, so nothing is proven&quot;</span>
<a id="L103"></a><span class="ln"> 103</span>        <span class="hljs-number">1</span>
<a id="L104"></a><span class="ln"> 104</span>  
<a id="L105"></a><span class="ln"> 105</span>  <span class="hljs-comment">/// sagefs-small-fix (fixture sagefs-copy): the diff touches ONLY SageFs.Core/RingBuffer.fs, and the</span>
<a id="L106"></a><span class="ln"> 106</span>  <span class="hljs-comment">/// RingBuffer tests pass against the lemming&#39;s file, compiled beside the repo&#39;s own tests by</span>
<a id="L107"></a><span class="ln"> 107</span>  <span class="hljs-comment">/// oracles/RingBufferOracle outside the sandbox and run inside it without network.</span>
<a id="L108"></a><span class="ln"> 108</span>  <span class="hljs-keyword">let</span> sagefsSmallFix (c<span class="hljs-symbol">:</span> <span class="hljs-title">Context</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-keyword">let</span> named <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SageFs.Core/RingBuffer.fs&quot;</span>
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-keyword">let</span> changed <span class="hljs-symbol">=</span> changedOrUntracked c <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.distinct <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortWith (<span class="hljs-keyword">fun</span> a b <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">String</span>.<span class="hljs-title">CompareOrdinal</span>(a, b))
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-keyword">match</span> changed <span class="hljs-keyword">with</span>
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-symbol">|</span> [ only ] <span class="hljs-keyword">when</span> only <span class="hljs-symbol">=</span> named <span class="hljs-symbol">-&gt;</span>
<a id="L113"></a><span class="ln"> 113</span>      <span class="hljs-keyword">let</span> art <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(c.<span class="hljs-title">RunDir</span>, <span class="hljs-string">&quot;oracle-art&quot;</span>)
<a id="L114"></a><span class="ln"> 114</span>      <span class="hljs-keyword">let</span> project <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(<span class="hljs-title">Env</span>.lemDir, <span class="hljs-string">&quot;oracles&quot;</span>, <span class="hljs-string">&quot;RingBufferOracle&quot;</span>, <span class="hljs-string">&quot;RingBufferOracle.fsproj&quot;</span>)
<a id="L115"></a><span class="ln"> 115</span>      <span class="hljs-keyword">let</span> build <span class="hljs-symbol">=</span>
<a id="L116"></a><span class="ln"> 116</span>        <span class="hljs-title">Proc</span>.run (<span class="hljs-title">Proc</span>.spec <span class="hljs-string">&quot;dotnet&quot;</span> [ <span class="hljs-string">&quot;build&quot;</span>; project; <span class="hljs-string">&quot;-c&quot;</span>; <span class="hljs-string">&quot;Release&quot;</span>; <span class="hljs-string">&quot;-nologo&quot;</span>; <span class="hljs-string">&quot;-v&quot;</span>; <span class="hljs-string">&quot;quiet&quot;</span>; <span class="hljs-string">&quot;--artifacts-path&quot;</span>; art; sprintf <span class="hljs-string">&quot;-p:CopyRoot=%s&quot;</span> (workdir c) ]) <span class="hljs-title">None</span>
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-keyword">match</span> build.<span class="hljs-title">ExitCode</span> <span class="hljs-keyword">with</span>
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span>
<a id="L119"></a><span class="ln"> 119</span>        <span class="hljs-keyword">let</span> dll <span class="hljs-symbol">=</span>
<a id="L120"></a><span class="ln"> 120</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(art, <span class="hljs-string">&quot;bin&quot;</span>)) <span class="hljs-keyword">with</span>
<a id="L121"></a><span class="ln"> 121</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">EnumerateFiles</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(art, <span class="hljs-string">&quot;bin&quot;</span>), <span class="hljs-string">&quot;RingBufferOracle.dll&quot;</span>, <span class="hljs-title">SearchOption</span>.<span class="hljs-title">AllDirectories</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.tryHead
<a id="L122"></a><span class="ln"> 122</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L123"></a><span class="ln"> 123</span>        <span class="hljs-keyword">match</span> dll <span class="hljs-keyword">with</span>
<a id="L124"></a><span class="ln"> 124</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L125"></a><span class="ln"> 125</span>          c.<span class="hljs-title">Say</span> <span class="hljs-string">&quot;oracle build produced no dll&quot;</span>
<a id="L126"></a><span class="ln"> 126</span>          <span class="hljs-number">1</span>
<a id="L127"></a><span class="ln"> 127</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> dll <span class="hljs-symbol">-&gt;</span>
<a id="L128"></a><span class="ln"> 128</span>          <span class="hljs-keyword">match</span> runSuite c <span class="hljs-title">Env</span>.<span class="hljs-title">Limits</span>.smallSuiteSeconds <span class="hljs-number">12</span> [ <span class="hljs-string">&quot;--ro-bind&quot;</span>; art; art ] [ <span class="hljs-string">&quot;dotnet&quot;</span>; dll; <span class="hljs-string">&quot;--summary&quot;</span> ] <span class="hljs-keyword">with</span>
<a id="L129"></a><span class="ln"> 129</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SuitePassed</span> <span class="hljs-symbol">-&gt;</span>
<a id="L130"></a><span class="ln"> 130</span>            c.<span class="hljs-title">Say</span> (sprintf <span class="hljs-string">&quot;RingBuffer tests pass and only %s changed&quot;</span> named)
<a id="L131"></a><span class="ln"> 131</span>            <span class="hljs-number">0</span>
<a id="L132"></a><span class="ln"> 132</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SuiteExited</span> code <span class="hljs-symbol">-&gt;</span>
<a id="L133"></a><span class="ln"> 133</span>            c.<span class="hljs-title">Say</span> (sprintf <span class="hljs-string">&quot;the RingBuffer tests exited %d&quot;</span> code)
<a id="L134"></a><span class="ln"> 134</span>            <span class="hljs-number">1</span>
<a id="L135"></a><span class="ln"> 135</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SuiteNoSummary</span> <span class="hljs-symbol">-&gt;</span>
<a id="L136"></a><span class="ln"> 136</span>            c.<span class="hljs-title">Say</span> <span class="hljs-string">&quot;exit 0 but no passing summary line, so nothing is proven&quot;</span>
<a id="L137"></a><span class="ln"> 137</span>            <span class="hljs-number">1</span>
<a id="L138"></a><span class="ln"> 138</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L139"></a><span class="ln"> 139</span>        c.<span class="hljs-title">Say</span> <span class="hljs-string">&quot;the lemming&#39;s RingBuffer.fs does not compile with the tests:&quot;</span>
<a id="L140"></a><span class="ln"> 140</span>        tailLines <span class="hljs-number">20</span> (build.<span class="hljs-title">Stdout</span> <span class="hljs-symbol">+</span> build.<span class="hljs-title">Stderr</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter c.<span class="hljs-title">Say</span>
<a id="L141"></a><span class="ln"> 141</span>        <span class="hljs-number">1</span>
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L143"></a><span class="ln"> 143</span>      c.<span class="hljs-title">Say</span> (sprintf <span class="hljs-string">&quot;expected the diff to touch only %s, but it touches:&quot;</span> named)
<a id="L144"></a><span class="ln"> 144</span>      c.<span class="hljs-title">Say</span> (<span class="hljs-keyword">match</span> changed <span class="hljs-keyword">with</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;(nothing)&quot;</span> <span class="hljs-symbol">|</span> files <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">String</span>.<span class="hljs-title">Join</span>(<span class="hljs-string">&quot;\n&quot;</span>, files))
<a id="L145"></a><span class="ln"> 145</span>      <span class="hljs-number">1</span>
<a id="L146"></a><span class="ln"> 146</span>  
<a id="L147"></a><span class="ln"> 147</span>  <span class="hljs-comment">/// sagefs-repl-eval (fixture sagefs-copy): ANSWER.md exists with the four right values, and no</span>
<a id="L148"></a><span class="ln"> 148</span>  <span class="hljs-comment">/// source file was edited. The expected values come from running SageFs.RingBuffer for real:</span>
<a id="L149"></a><span class="ln"> 149</span>  <span class="hljs-comment">/// capacity 4, pushes 10..60 leave [60; 50; 40; 30], tryGet 2 is Some 40, evictedCount is 2, and</span>
<a id="L150"></a><span class="ln"> 150</span>  <span class="hljs-comment">/// the session host runs on .NET 10 or 11.</span>
<a id="L151"></a><span class="ln"> 151</span>  <span class="hljs-keyword">let</span> sagefsReplEval (c<span class="hljs-symbol">:</span> <span class="hljs-title">Context</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-keyword">let</span> edited <span class="hljs-symbol">=</span>
<a id="L153"></a><span class="ln"> 153</span>      (hardenedGit (workdir c) [ <span class="hljs-string">&quot;diff&quot;</span>; <span class="hljs-string">&quot;--name-only&quot;</span>; <span class="hljs-title">Env</span>.<span class="hljs-title">Names</span>.baselineTag ]).<span class="hljs-title">Stdout</span>.<span class="hljs-title">Split</span>(&#39;\n&#39;, <span class="hljs-title">StringSplitOptions</span>.<span class="hljs-title">RemoveEmptyEntries</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L154"></a><span class="ln"> 154</span>    <span class="hljs-keyword">match</span> edited <span class="hljs-keyword">with</span>
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L156"></a><span class="ln"> 156</span>      c.<span class="hljs-title">Say</span> <span class="hljs-string">&quot;the task said not to change source files, but these changed:&quot;</span>
<a id="L157"></a><span class="ln"> 157</span>      edited <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter c.<span class="hljs-title">Say</span>
<a id="L158"></a><span class="ln"> 158</span>      <span class="hljs-number">1</span>
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L160"></a><span class="ln"> 160</span>      <span class="hljs-keyword">let</span> answer <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(workdir c, <span class="hljs-string">&quot;ANSWER.md&quot;</span>)
<a id="L161"></a><span class="ln"> 161</span>      <span class="hljs-keyword">let</span> patterns <span class="hljs-symbol">=</span>
<a id="L162"></a><span class="ln"> 162</span>        [ <span class="hljs-string">@&quot;^\W*toList\W*=.*60\D+50\D+40\D+30\D*$&quot;</span>
<a id="L163"></a><span class="ln"> 163</span>          <span class="hljs-string">@&quot;^\W*tryGet 2\W*=\W*(Some\W*)?40\W*$&quot;</span>
<a id="L164"></a><span class="ln"> 164</span>          <span class="hljs-string">@&quot;^\W*evictedCount\W*=\W*2\w?\W*$&quot;</span>
<a id="L165"></a><span class="ln"> 165</span>          <span class="hljs-string">@&quot;^\W*runtimeMajor\W*=\W*(10|11)\W*$&quot;</span> ]
<a id="L166"></a><span class="ln"> 166</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> answer <span class="hljs-keyword">with</span>
<a id="L167"></a><span class="ln"> 167</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L168"></a><span class="ln"> 168</span>        c.<span class="hljs-title">Say</span> (sprintf <span class="hljs-string">&quot;refused: %s does not exist&quot;</span> answer)
<a id="L169"></a><span class="ln"> 169</span>        <span class="hljs-number">2</span>
<a id="L170"></a><span class="ln"> 170</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L171"></a><span class="ln"> 171</span>        <span class="hljs-keyword">match</span> patternsMissing (<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span> answer) patterns <span class="hljs-keyword">with</span>
<a id="L172"></a><span class="ln"> 172</span>        <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L173"></a><span class="ln"> 173</span>          c.<span class="hljs-title">Say</span> (sprintf <span class="hljs-string">&quot;all %d expected pattern(s) are in %s&quot;</span> patterns.<span class="hljs-title">Length</span> answer)
<a id="L174"></a><span class="ln"> 174</span>          <span class="hljs-number">0</span>
<a id="L175"></a><span class="ln"> 175</span>        <span class="hljs-symbol">|</span> missing <span class="hljs-symbol">-&gt;</span>
<a id="L176"></a><span class="ln"> 176</span>          missing <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.iter (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> c.<span class="hljs-title">Say</span> (sprintf <span class="hljs-string">&quot;missing: %s&quot;</span> m))
<a id="L177"></a><span class="ln"> 177</span>          <span class="hljs-number">2</span>
<a id="L178"></a><span class="ln"> 178</span>  
<a id="L179"></a><span class="ln"> 179</span>  <span class="hljs-comment">/// smoke: the stream must show a get_daemon_status call that completed. (The task asks for one MCP</span>
<a id="L180"></a><span class="ln"> 180</span>  <span class="hljs-comment">/// call and a one-sentence answer; whether the call really happened is a fact of the stream, not of</span>
<a id="L181"></a><span class="ln"> 181</span>  <span class="hljs-comment">/// what the model says.)</span>
<a id="L182"></a><span class="ln"> 182</span>  <span class="hljs-keyword">let</span> smoke (c<span class="hljs-symbol">:</span> <span class="hljs-title">Context</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L183"></a><span class="ln"> 183</span>    <span class="hljs-keyword">let</span> events <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(c.<span class="hljs-title">RunDir</span>, <span class="hljs-string">&quot;out&quot;</span>, <span class="hljs-string">&quot;events.ndjson&quot;</span>)
<a id="L184"></a><span class="ln"> 184</span>    <span class="hljs-keyword">let</span> completed <span class="hljs-symbol">=</span> <span class="hljs-title">Regex</span>(<span class="hljs-string">&quot;\&quot;type\&quot;:\&quot;tool_completed\&quot;.*\&quot;toolName\&quot;:\&quot;mcp__sagefs__get_daemon_status\&quot;&quot;</span>, <span class="hljs-title">RegexOptions</span>.<span class="hljs-title">Compiled</span>)
<a id="L185"></a><span class="ln"> 185</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> events <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">File</span>.<span class="hljs-title">ReadLines</span> events <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.exists completed.<span class="hljs-title">IsMatch</span> <span class="hljs-keyword">with</span>
<a id="L186"></a><span class="ln"> 186</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L187"></a><span class="ln"> 187</span>      c.<span class="hljs-title">Say</span> <span class="hljs-string">&quot;get_daemon_status completed&quot;</span>
<a id="L188"></a><span class="ln"> 188</span>      <span class="hljs-number">0</span>
<a id="L189"></a><span class="ln"> 189</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L190"></a><span class="ln"> 190</span>      c.<span class="hljs-title">Say</span> <span class="hljs-string">&quot;no completed get_daemon_status call in the stream&quot;</span>
<a id="L191"></a><span class="ln"> 191</span>      <span class="hljs-number">1</span>
<a id="L192"></a><span class="ln"> 192</span>  
<a id="L193"></a><span class="ln"> 193</span>  <span class="hljs-comment">/// The Neovim harness&#39;s tasks: for tasks that change code, the project&#39;s own suite runs first in</span>
<a id="L194"></a><span class="ln"> 194</span>  <span class="hljs-comment">/// the lemming&#39;s sandbox without network; then the editor evidence is checked by the F# oracle in</span>
<a id="L195"></a><span class="ln"> 195</span>  <span class="hljs-comment">/// the driver (`LemDrive nvim oracle`). The driver and the plugin the run used are recorded in</span>
<a id="L196"></a><span class="ln"> 196</span>  <span class="hljs-comment">/// out/ui/. Exit 0 only when every check passes.</span>
<a id="L197"></a><span class="ln"> 197</span>  <span class="hljs-keyword">let</span> neovim (c<span class="hljs-symbol">:</span> <span class="hljs-title">Context</span>) (task<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L198"></a><span class="ln"> 198</span>    <span class="hljs-keyword">let</span> ui <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(c.<span class="hljs-title">RunDir</span>, <span class="hljs-string">&quot;out&quot;</span>, <span class="hljs-string">&quot;ui&quot;</span>)
<a id="L199"></a><span class="ln"> 199</span>    <span class="hljs-keyword">let</span> read (name<span class="hljs-symbol">:</span> string) (fallback<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L200"></a><span class="ln"> 200</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(ui, name)) <span class="hljs-keyword">with</span>
<a id="L201"></a><span class="ln"> 201</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(ui, name)).<span class="hljs-title">Trim</span>()
<a id="L202"></a><span class="ln"> 202</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> fallback
<a id="L203"></a><span class="ln"> 203</span>    <span class="hljs-keyword">let</span> plugin <span class="hljs-symbol">=</span> read <span class="hljs-string">&quot;plugin-dir&quot;</span> (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(<span class="hljs-title">Env</span>.home, <span class="hljs-string">&quot;Work&quot;</span>, <span class="hljs-string">&quot;sagefs.nvim&quot;</span>))
<a id="L204"></a><span class="ln"> 204</span>    <span class="hljs-keyword">let</span> drive <span class="hljs-symbol">=</span> read <span class="hljs-string">&quot;drive-dll&quot;</span> (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(c.<span class="hljs-title">RunDir</span>, <span class="hljs-string">&quot;bin&quot;</span>, <span class="hljs-string">&quot;lemdrive&quot;</span>, <span class="hljs-string">&quot;LemDrive.dll&quot;</span>))
<a id="L205"></a><span class="ln"> 205</span>    <span class="hljs-comment">// No network: this runs code the lemming&#39;s edits changed. The session already restored the project</span>
<a id="L206"></a><span class="ln"> 206</span>    <span class="hljs-comment">// in the workspace, so `dotnet run` has nothing to download.</span>
<a id="L207"></a><span class="ln"> 207</span>    <span class="hljs-keyword">let</span> suite <span class="hljs-symbol">=</span>
<a id="L208"></a><span class="ln"> 208</span>      <span class="hljs-keyword">match</span> task <span class="hljs-keyword">with</span>
<a id="L209"></a><span class="ln"> 209</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;ui-edit-reeval&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;ui-live-tests&quot;</span> <span class="hljs-symbol">-&gt;</span>
<a id="L210"></a><span class="ln"> 210</span>        <span class="hljs-keyword">match</span> runSuite c <span class="hljs-title">Env</span>.<span class="hljs-title">Limits</span>.suiteSeconds <span class="hljs-number">8</span> [] [ <span class="hljs-string">&quot;dotnet&quot;</span>; <span class="hljs-string">&quot;run&quot;</span>; <span class="hljs-string">&quot;--project&quot;</span>; <span class="hljs-string">&quot;DemoEnv.Tests&quot;</span> ] <span class="hljs-keyword">with</span>
<a id="L211"></a><span class="ln"> 211</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SuitePassed</span> <span class="hljs-symbol">-&gt;</span>
<a id="L212"></a><span class="ln"> 212</span>          c.<span class="hljs-title">Say</span> <span class="hljs-string">&quot;PASS  the DemoEnv suite passes&quot;</span>
<a id="L213"></a><span class="ln"> 213</span>          <span class="hljs-literal">true</span>
<a id="L214"></a><span class="ln"> 214</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SuiteExited</span> code <span class="hljs-symbol">-&gt;</span>
<a id="L215"></a><span class="ln"> 215</span>          c.<span class="hljs-title">Say</span> (sprintf <span class="hljs-string">&quot;FAIL  the DemoEnv suite exited %d&quot;</span> code)
<a id="L216"></a><span class="ln"> 216</span>          <span class="hljs-literal">false</span>
<a id="L217"></a><span class="ln"> 217</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SuiteNoSummary</span> <span class="hljs-symbol">-&gt;</span>
<a id="L218"></a><span class="ln"> 218</span>          c.<span class="hljs-title">Say</span> <span class="hljs-string">&quot;FAIL  the suite exited 0 but printed no passing summary, so nothing is proven&quot;</span>
<a id="L219"></a><span class="ln"> 219</span>          <span class="hljs-literal">false</span>
<a id="L220"></a><span class="ln"> 220</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L221"></a><span class="ln"> 221</span>    <span class="hljs-keyword">match</span> suite <span class="hljs-keyword">with</span>
<a id="L222"></a><span class="ln"> 222</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1</span>
<a id="L223"></a><span class="ln"> 223</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L224"></a><span class="ln"> 224</span>      <span class="hljs-keyword">let</span> driven <span class="hljs-symbol">=</span>
<a id="L225"></a><span class="ln"> 225</span>        <span class="hljs-title">Proc</span>.run (<span class="hljs-title">Proc</span>.spec <span class="hljs-string">&quot;dotnet&quot;</span> [ drive; <span class="hljs-string">&quot;nvim&quot;</span>; <span class="hljs-string">&quot;oracle&quot;</span>; task; <span class="hljs-string">&quot;--run&quot;</span>; c.<span class="hljs-title">RunDir</span>; <span class="hljs-string">&quot;--plugin&quot;</span>; plugin ] <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Proc</span>.withEnv <span class="hljs-string">&quot;DOTNET_NOLOGO&quot;</span> <span class="hljs-string">&quot;1&quot;</span>) <span class="hljs-title">None</span>
<a id="L226"></a><span class="ln"> 226</span>      c.<span class="hljs-title">Say</span> ((driven.<span class="hljs-title">Stdout</span> <span class="hljs-symbol">+</span> driven.<span class="hljs-title">Stderr</span>).<span class="hljs-title">TrimEnd</span>(&#39;\n&#39;))
<a id="L227"></a><span class="ln"> 227</span>      driven.<span class="hljs-title">ExitCode</span>
<a id="L228"></a><span class="ln"> 228</span>  
<a id="L229"></a><span class="ln"> 229</span>  <span class="hljs-keyword">let</span> run (oracle<span class="hljs-symbol">:</span> <span class="hljs-title">Oracle</span>) (c<span class="hljs-symbol">:</span> <span class="hljs-title">Context</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L230"></a><span class="ln"> 230</span>    <span class="hljs-keyword">match</span> oracle <span class="hljs-keyword">with</span>
<a id="L231"></a><span class="ln"> 231</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ParseSeed</span> <span class="hljs-symbol">-&gt;</span> parseSeed c
<a id="L232"></a><span class="ln"> 232</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SagefsSmallFix</span> <span class="hljs-symbol">-&gt;</span> sagefsSmallFix c
<a id="L233"></a><span class="ln"> 233</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SagefsReplEval</span> <span class="hljs-symbol">-&gt;</span> sagefsReplEval c
<a id="L234"></a><span class="ln"> 234</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Smoke</span> <span class="hljs-symbol">-&gt;</span> smoke c
<a id="L235"></a><span class="ln"> 235</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NeovimTask</span> task <span class="hljs-symbol">-&gt;</span> neovim c task
<a id="L236"></a><span class="ln"> 236</span>  
</pre></body></html>