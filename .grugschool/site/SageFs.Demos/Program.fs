<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Demos/Program.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Demos/Program.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// `sagefs-demos` CLI entry point (demo-gif-plan.md &#167;8): `doctor | list |</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// storyboard | record | check | measure | compose`, plus the hidden</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// `cell-agent` verb this same binary runs AS when it is executed inside a</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// sealed cell (&#167;4.1: one process, one boundary, no second published tool).</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// Standalone tool — this project never references SageFs.Core/SageFs; it</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// drives the daemon over HTTP and Playwright at runtime instead (the</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// host-closure lesson, &#167;4/roast &#167;1).</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Demos</span>.<span class="hljs-title">Program</span>
<a id="L9"></a><span class="ln">   9</span>  
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L11"></a><span class="ln">  11</span>  
<a id="L12"></a><span class="ln">  12</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Verb</span> <span class="hljs-symbol">=</span>
<a id="L14"></a><span class="ln">  14</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Doctor</span>
<a id="L15"></a><span class="ln">  15</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">List</span>
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Storyboard</span>
<a id="L17"></a><span class="ln">  17</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Record</span> <span class="hljs-keyword">of</span> scenarioId<span class="hljs-symbol">:</span> string option
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Check</span>
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Measure</span>
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Compose</span>
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CellAgent</span>
<a id="L22"></a><span class="ln">  22</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Unknown</span> <span class="hljs-keyword">of</span> string
<a id="L23"></a><span class="ln">  23</span>  
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> parseVerb (argv<span class="hljs-symbol">:</span> string[]) <span class="hljs-symbol">:</span> <span class="hljs-title">Verb</span> option <span class="hljs-symbol">=</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-keyword">match</span> argv <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.tryHead <span class="hljs-keyword">with</span>
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;doctor&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Doctor</span>
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;list&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">List</span>
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;storyboard&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Storyboard</span>
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;record&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(<span class="hljs-title">Verb</span>.<span class="hljs-title">Record</span>(argv <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.tryItem <span class="hljs-number">1</span>))
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;check&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Check</span>
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;measure&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Measure</span>
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;compose&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Compose</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;cell-agent&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">CellAgent</span>
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> other <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(<span class="hljs-title">Verb</span>.<span class="hljs-title">Unknown</span> other)
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L36"></a><span class="ln">  36</span>  
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> notImplemented (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L38"></a><span class="ln">  38</span>    printfn <span class="hljs-string">&quot;%s: not implemented&quot;</span> name
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-number">0</span>
<a id="L40"></a><span class="ln">  40</span>  
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-comment">/// The full scenario registry (Island F, demo-actors-plan.md &#167;1.3): every</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-comment">/// client&#39;s scenarios, aggregated once in `Scenarios.All.fs`. After Island F,</span>
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">/// no actor island ever edits this file again — each fills its own</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-comment">/// `Scenarios.&lt;X&gt;.scenarios` stub instead.</span>
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> allScenarios<span class="hljs-symbol">:</span> <span class="hljs-title">Domain</span>.<span class="hljs-title">Scenario</span> list <span class="hljs-symbol">=</span> <span class="hljs-title">Scenarios</span>.<span class="hljs-title">All</span>.all
<a id="L46"></a><span class="ln">  46</span>  
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> scenarioById (scenarioId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Domain</span>.<span class="hljs-title">Scenario</span> option <span class="hljs-symbol">=</span>
<a id="L48"></a><span class="ln">  48</span>    allScenarios <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Domain</span>.<span class="hljs-title">ScenarioId</span>.value s.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> scenarioId)
<a id="L49"></a><span class="ln">  49</span>  
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-comment">/// `record &lt;scenarioId&gt;` — builds the daemon from this worktree&#39;s source,</span>
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-comment">/// records the cell, and writes the artifacts under `artifacts/demos/&lt;id&gt;/`</span>
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-comment">/// (&#167;1, &#167;10 Phase 1). Every failure is reported with the exact stage reached,</span>
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-comment">/// never silently swallowed (the job&#39;s own &quot;do NOT fake it&quot; instruction).</span>
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> runRecord (scenarioIdArg<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-keyword">match</span> scenarioIdArg <span class="hljs-keyword">with</span>
<a id="L56"></a><span class="ln">  56</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L57"></a><span class="ln">  57</span>      eprintfn <span class="hljs-string">&quot;usage: sagefs-demos record &lt;scenario-id&gt;&quot;</span>
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-number">1</span>
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> scenarioId <span class="hljs-symbol">-&gt;</span>
<a id="L60"></a><span class="ln">  60</span>  
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-keyword">match</span> scenarioById scenarioId <span class="hljs-keyword">with</span>
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-keyword">let</span> known <span class="hljs-symbol">=</span> allScenarios <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Domain</span>.<span class="hljs-title">ScenarioId</span>.value s.<span class="hljs-title">Id</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span>
<a id="L64"></a><span class="ln">  64</span>      eprintfn <span class="hljs-string">&quot;sagefs-demos: unknown scenario &#39;%s&#39; (known: %s)&quot;</span> scenarioId known
<a id="L65"></a><span class="ln">  65</span>      <span class="hljs-number">1</span>
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> scenario <span class="hljs-symbol">-&gt;</span>
<a id="L67"></a><span class="ln">  67</span>  
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">Runtime</span>.<span class="hljs-title">Core</span>.findRepoRoot <span class="hljs-title">AppContext</span>.<span class="hljs-title">BaseDirectory</span> <span class="hljs-keyword">with</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L70"></a><span class="ln">  70</span>      eprintfn <span class="hljs-string">&quot;sagefs-demos: could not find the repo root (no SageFs.slnx above %s)&quot;</span> <span class="hljs-title">AppContext</span>.<span class="hljs-title">BaseDirectory</span>
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-number">1</span>
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> repoRoot <span class="hljs-symbol">-&gt;</span>
<a id="L73"></a><span class="ln">  73</span>  
<a id="L74"></a><span class="ln">  74</span>    printfn <span class="hljs-string">&quot;sagefs-demos: recording &#39;%s&#39; from %s ...&quot;</span> scenarioId repoRoot
<a id="L75"></a><span class="ln">  75</span>  
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">Runtime</span>.<span class="hljs-title">Core</span>.record repoRoot scenario <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">RunSynchronously</span> <span class="hljs-keyword">with</span>
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> message <span class="hljs-symbol">-&gt;</span>
<a id="L78"></a><span class="ln">  78</span>      eprintfn <span class="hljs-string">&quot;sagefs-demos: record failed:\n%s&quot;</span> message
<a id="L79"></a><span class="ln">  79</span>      <span class="hljs-number">1</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>(stepLog, artifacts) <span class="hljs-symbol">-&gt;</span>
<a id="L81"></a><span class="ln">  81</span>      printfn <span class="hljs-string">&quot;sagefs-demos: recorded &#39;%s&#39;&quot;</span> scenarioId
<a id="L82"></a><span class="ln">  82</span>  
<a id="L83"></a><span class="ln">  83</span>      <span class="hljs-keyword">for</span> step <span class="hljs-keyword">in</span> stepLog.<span class="hljs-title">Steps</span> <span class="hljs-keyword">do</span>
<a id="L84"></a><span class="ln">  84</span>        printfn <span class="hljs-string">&quot;  step %d [%s]: %s&quot;</span> step.<span class="hljs-title">Index</span> step.<span class="hljs-title">Outcome</span> step.<span class="hljs-title">Message</span>
<a id="L85"></a><span class="ln">  85</span>  
<a id="L86"></a><span class="ln">  86</span>      printfn <span class="hljs-string">&quot;  gif:      %s&quot;</span> artifacts.<span class="hljs-title">Gif</span>
<a id="L87"></a><span class="ln">  87</span>      printfn <span class="hljs-string">&quot;  mp4:      %s&quot;</span> artifacts.<span class="hljs-title">Mp4</span>
<a id="L88"></a><span class="ln">  88</span>      printfn <span class="hljs-string">&quot;  stills:   %s&quot;</span> artifacts.<span class="hljs-title">StillsDir</span>
<a id="L89"></a><span class="ln">  89</span>      printfn <span class="hljs-string">&quot;  steps.md: %s&quot;</span> artifacts.<span class="hljs-title">StepsMd</span>
<a id="L90"></a><span class="ln">  90</span>      printfn <span class="hljs-string">&quot;  manifest: %s&quot;</span> artifacts.<span class="hljs-title">Manifest</span>
<a id="L91"></a><span class="ln">  91</span>  
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-comment">// Fail only on a real Failed beat; a Skipped (no-expectation) beat is</span>
<a id="L93"></a><span class="ln">  93</span>      <span class="hljs-comment">// honestly unverified, visible as not-Passed in the manifest, and does not</span>
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-comment">// fail the record — a green can be audited for what it did NOT prove.</span>
<a id="L95"></a><span class="ln">  95</span>      <span class="hljs-keyword">if</span> stepLog.<span class="hljs-title">Steps</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.forall (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Outcome</span> <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-string">&quot;Failed&quot;</span>) <span class="hljs-keyword">then</span> <span class="hljs-number">0</span> <span class="hljs-keyword">else</span> <span class="hljs-number">1</span>
<a id="L96"></a><span class="ln">  96</span>  
<a id="L97"></a><span class="ln">  97</span>  <span class="hljs-comment">/// The cell-agent verb: runs ONLY inside a sealed cell, as the bwrap-launched</span>
<a id="L98"></a><span class="ln">  98</span>  <span class="hljs-comment">/// pid 1 (`Runtime.fs`&#39;s inner script invokes exactly this). Never throws</span>
<a id="L99"></a><span class="ln">  99</span>  <span class="hljs-comment">/// past `main` — every unhandled exception is caught, reported as a `Failed`</span>
<a id="L100"></a><span class="ln"> 100</span>  <span class="hljs-comment">/// StepLog line, and turned into a non-zero exit (&#167;4.11: no `abort()`, ever).</span>
<a id="L101"></a><span class="ln"> 101</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> runCellAgent () <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L102"></a><span class="ln"> 102</span>    <span class="hljs-keyword">try</span>
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-title">CellAgent</span>.run () <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">RunSynchronously</span>
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L105"></a><span class="ln"> 105</span>      <span class="hljs-keyword">let</span> log<span class="hljs-symbol">:</span> <span class="hljs-title">Wire</span>.<span class="hljs-title">StepLog</span> <span class="hljs-symbol">=</span>
<a id="L106"></a><span class="ln"> 106</span>        { <span class="hljs-title">ScenarioId</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;unknown&quot;</span>
<a id="L107"></a><span class="ln"> 107</span>          <span class="hljs-title">Steps</span> <span class="hljs-symbol">=</span>
<a id="L108"></a><span class="ln"> 108</span>            [ { <span class="hljs-title">Index</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L109"></a><span class="ln"> 109</span>                <span class="hljs-title">Caption</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;cell-agent crashed&quot;</span>
<a id="L110"></a><span class="ln"> 110</span>                <span class="hljs-title">Segment</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L111"></a><span class="ln"> 111</span>                <span class="hljs-title">StartedMs</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0L</span>
<a id="L112"></a><span class="ln"> 112</span>                <span class="hljs-title">EndedMs</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0L</span>
<a id="L113"></a><span class="ln"> 113</span>                <span class="hljs-title">PointerPath</span> <span class="hljs-symbol">=</span> []
<a id="L114"></a><span class="ln"> 114</span>                <span class="hljs-title">ObservedAtMs</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0L</span>
<a id="L115"></a><span class="ln"> 115</span>                <span class="hljs-title">Outcome</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Failed&quot;</span>
<a id="L116"></a><span class="ln"> 116</span>                <span class="hljs-title">Message</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;unhandled exception: %s&quot;</span> (ex.<span class="hljs-title">ToString</span>()) } ] }
<a id="L117"></a><span class="ln"> 117</span>  
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-title">Wire</span>.serializeStepLog log <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>.<span class="hljs-title">WriteLine</span>
<a id="L119"></a><span class="ln"> 119</span>      <span class="hljs-title">Console</span>.<span class="hljs-title">Out</span>.<span class="hljs-title">Flush</span>()
<a id="L120"></a><span class="ln"> 120</span>      <span class="hljs-number">1</span>
<a id="L121"></a><span class="ln"> 121</span>  
<a id="L122"></a><span class="ln"> 122</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">EntryPoint</span><span class="hljs-symbol">&gt;</span>]
<a id="L123"></a><span class="ln"> 123</span>  <span class="hljs-keyword">let</span> main argv <span class="hljs-symbol">=</span>
<a id="L124"></a><span class="ln"> 124</span>    <span class="hljs-keyword">try</span>
<a id="L125"></a><span class="ln"> 125</span>      <span class="hljs-keyword">match</span> parseVerb argv <span class="hljs-keyword">with</span>
<a id="L126"></a><span class="ln"> 126</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Doctor</span> <span class="hljs-symbol">-&gt;</span> notImplemented <span class="hljs-string">&quot;doctor&quot;</span>
<a id="L127"></a><span class="ln"> 127</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">List</span> <span class="hljs-symbol">-&gt;</span> notImplemented <span class="hljs-string">&quot;list&quot;</span>
<a id="L128"></a><span class="ln"> 128</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Storyboard</span> <span class="hljs-symbol">-&gt;</span> notImplemented <span class="hljs-string">&quot;storyboard&quot;</span>
<a id="L129"></a><span class="ln"> 129</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(<span class="hljs-title">Verb</span>.<span class="hljs-title">Record</span> scenarioIdArg) <span class="hljs-symbol">-&gt;</span> runRecord scenarioIdArg
<a id="L130"></a><span class="ln"> 130</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Check</span> <span class="hljs-symbol">-&gt;</span> notImplemented <span class="hljs-string">&quot;check&quot;</span>
<a id="L131"></a><span class="ln"> 131</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Measure</span> <span class="hljs-symbol">-&gt;</span> notImplemented <span class="hljs-string">&quot;measure&quot;</span>
<a id="L132"></a><span class="ln"> 132</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">Compose</span> <span class="hljs-symbol">-&gt;</span> notImplemented <span class="hljs-string">&quot;compose&quot;</span>
<a id="L133"></a><span class="ln"> 133</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-title">Verb</span>.<span class="hljs-title">CellAgent</span> <span class="hljs-symbol">-&gt;</span> runCellAgent ()
<a id="L134"></a><span class="ln"> 134</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(<span class="hljs-title">Verb</span>.<span class="hljs-title">Unknown</span> other) <span class="hljs-symbol">-&gt;</span>
<a id="L135"></a><span class="ln"> 135</span>        eprintfn <span class="hljs-string">&quot;sagefs-demos: unknown verb &#39;%s&#39;&quot;</span> other
<a id="L136"></a><span class="ln"> 136</span>        eprintfn <span class="hljs-string">&quot;usage: sagefs-demos &lt;doctor|list|storyboard|record|check|measure|compose&gt; [args]&quot;</span>
<a id="L137"></a><span class="ln"> 137</span>        <span class="hljs-number">1</span>
<a id="L138"></a><span class="ln"> 138</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L139"></a><span class="ln"> 139</span>        eprintfn <span class="hljs-string">&quot;usage: sagefs-demos &lt;doctor|list|storyboard|record|check|measure|compose&gt; [args]&quot;</span>
<a id="L140"></a><span class="ln"> 140</span>        <span class="hljs-number">1</span>
<a id="L141"></a><span class="ln"> 141</span>    <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L142"></a><span class="ln"> 142</span>      <span class="hljs-comment">// &#167;4.11: no unhandled exception ever reaches the runtime&#39;s abort() path</span>
<a id="L143"></a><span class="ln"> 143</span>      <span class="hljs-comment">// — this is the top-level try/with every entry point in this tool needs.</span>
<a id="L144"></a><span class="ln"> 144</span>      eprintfn <span class="hljs-string">&quot;sagefs-demos: fatal: %s&quot;</span> (ex.<span class="hljs-title">ToString</span>())
<a id="L145"></a><span class="ln"> 145</span>      <span class="hljs-number">1</span>
<a id="L146"></a><span class="ln"> 146</span>  
</pre></body></html>