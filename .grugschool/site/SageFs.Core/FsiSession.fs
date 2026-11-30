<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/FsiSession.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/FsiSession.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// The seam between SageFs&#39;s session logic and the FSI session it drives.</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">///</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// `IFsiSession` names exactly what the worker needs from a session, in FCS-free terms, so the session can be</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// either in this process (`InProcessFsiSession`, wrapping an FsiEvaluationSession) or in an isolated host</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// process (the remote implementation over FsiProtocol). Nothing above this seam touches a compiler-service type.</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FsiSession</span>
<a id="L7"></a><span class="ln">   7</span>  
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Reflection</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">FSharp</span>.<span class="hljs-title">Compiler</span>.<span class="hljs-title">Interactive</span>.<span class="hljs-title">Shell</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">HostAgent</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>
<a id="L15"></a><span class="ln">  15</span>  
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// A boolean feature gate bound in the session (`_SageFsHotReload`, `_SageFsCompExpr`).</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FlagValue</span> <span class="hljs-symbol">=</span>
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FlagUnbound</span>
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FlagBound</span> <span class="hljs-keyword">of</span> value<span class="hljs-symbol">:</span> bool
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FlagNotBool</span> <span class="hljs-keyword">of</span> typeName<span class="hljs-symbol">:</span> string
<a id="L21"></a><span class="ln">  21</span>  
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// How a submission ended.</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FsiEvalOutcome</span> <span class="hljs-symbol">=</span>
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FsiSucceeded</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FsiFailed</span> <span class="hljs-keyword">of</span> exn
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FsiInterrupted</span>
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FsiEval</span> <span class="hljs-symbol">=</span>
<a id="L29"></a><span class="ln">  29</span>    { <span class="hljs-title">Outcome</span><span class="hljs-symbol">:</span> <span class="hljs-title">FsiEvalOutcome</span>
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-title">Diagnostics</span><span class="hljs-symbol">:</span> <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Diagnostic</span> array
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-comment">/// What the eval cost where it ran (the session&#39;s process): time, bytes allocated, GC counts. `EvalCost.unmeasured` when the</span>
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-comment">/// session could not say, for instance because its host was lost.</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-title">Cost</span><span class="hljs-symbol">:</span> <span class="hljs-title">EvalCost</span> }
<a id="L34"></a><span class="ln">  34</span>  
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">/// Whether the process the session&#39;s FSI lives in can end on its own, and how to learn that it did.</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">HostLifetime</span> <span class="hljs-symbol">=</span>
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-comment">/// FSI is in this process, so it lives and dies with the worker; there is nothing separate to watch.</span>
<a id="L38"></a><span class="ln">  38</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SharesTheWorkerProcess</span>
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-comment">/// FSI is in a host process of its own. `ended` completes once, with how that process&#39;s life ended.</span>
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SeparateHost</span> <span class="hljs-keyword">of</span> ended<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">HostEnd</span><span class="hljs-symbol">&gt;</span>
<a id="L41"></a><span class="ln">  41</span>  
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-comment">/// What telling a session its walk mode came to.</span>
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">WalkModeOutcome</span> <span class="hljs-symbol">=</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-comment">/// The session walks in this mode from now on.</span>
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WalkModeNow</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LiveValueTree</span>.<span class="hljs-title">WalkMode</span>
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-comment">/// The mode could not be put to the session, for this reason.</span>
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WalkModeNotSet</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FsiHost</span>.<span class="hljs-title">FsiProtocol</span>.<span class="hljs-title">MemberUnavailableReason</span>
<a id="L48"></a><span class="ln">  48</span>  
<a id="L49"></a><span class="ln">  49</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">AllowNullLiteral</span><span class="hljs-symbol">&gt;</span>]
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">IFsiSession</span> <span class="hljs-symbol">=</span>
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-keyword">inherit</span> <span class="hljs-title">IDisposable</span>
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-comment">/// Where the session&#39;s FSI lives, and the way to watch it die.</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">HostLifetime</span><span class="hljs-symbol">:</span> <span class="hljs-title">HostLifetime</span>
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-comment">/// Evaluate a submission without throwing. Cancelling the token interrupts the eval.</span>
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">Eval</span><span class="hljs-symbol">:</span> code<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> cancellationToken<span class="hljs-symbol">:</span> <span class="hljs-title">CancellationToken</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FsiEval</span>
<a id="L56"></a><span class="ln">  56</span>    <span class="hljs-comment">/// Read a boolean feature gate.</span>
<a id="L57"></a><span class="ln">  57</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">ReadFlag</span><span class="hljs-symbol">:</span> name<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FlagValue</span>
<a id="L58"></a><span class="ln">  58</span>    <span class="hljs-comment">/// The session&#39;s bound values as a serialized LiveValueSnapshot (increments the generation).</span>
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">LiveValuesJson</span><span class="hljs-symbol">:</span> generation<span class="hljs-symbol">:</span> int64 ref <span class="hljs-symbol">-&gt;</span> string
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-comment">/// Run ONE getter the live-values walk listed as &quot;not evaluated&quot;, under containment, and answer with the JSON of a</span>
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-comment">/// FsiProtocol.MemberOutcome: the binding walked again, or why the click was not run. Only an isolated host can contain a</span>
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-comment">/// getter, so an in-process session answers MemberUnavailable.</span>
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">EvaluateMember</span><span class="hljs-symbol">:</span> binding<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> path<span class="hljs-symbol">:</span> string list <span class="hljs-symbol">-&gt;</span> string
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-comment">/// Choose how much of a class the live-values walk may run, from now on. A new session walks in Safe mode.</span>
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">SetWalkMode</span><span class="hljs-symbol">:</span> mode<span class="hljs-symbol">:</span> <span class="hljs-title">LiveValueTree</span>.<span class="hljs-title">WalkMode</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WalkModeOutcome</span>
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-comment">/// Ranked candidates at the caret, cut to `limit`, with the size of the set they came from; or why nobody could look.</span>
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">Completions</span><span class="hljs-symbol">:</span> text<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> caret<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> word<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> limit<span class="hljs-symbol">:</span> <span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionLimit</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionAnswer</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionItem</span><span class="hljs-symbol">&gt;</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">Diagnose</span><span class="hljs-symbol">:</span> text<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Diagnostic</span> array
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">TypeCheckWithSymbols</span><span class="hljs-symbol">:</span> filePath<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> text<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">TypeCheckWithSymbolsResult</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-comment">/// The current value of a bound name, or null when it is not bound.</span>
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">BoundValue</span><span class="hljs-symbol">:</span> name<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> obj <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span>
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-comment">/// What starting the session&#39;s agent found (which project assemblies could not be loaded, and why).</span>
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">AgentStarted</span><span class="hljs-symbol">:</span> <span class="hljs-title">AgentReply</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">AgentStarted</span><span class="hljs-symbol">&gt;</span>
<a id="L74"></a><span class="ln">  74</span>    <span class="hljs-comment">/// The agent&#39;s work after an eval: redefined methods (detoured when asked) and the tests found. The agent runs where</span>
<a id="L75"></a><span class="ln">  75</span>    <span class="hljs-comment">/// the user&#39;s code runs, so this is an in-process call or a message to the isolated host.</span>
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">AfterEval</span><span class="hljs-symbol">:</span> <span class="hljs-title">AfterEval</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AgentReply</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">AfterEvalReport</span><span class="hljs-symbol">&gt;</span>
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-comment">/// The coverage the instrumented assemblies recorded since the last take (and reset it).</span>
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">TakeCoverage</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AgentReply</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">CoverageReading</span><span class="hljs-symbol">&gt;</span>
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-comment">/// The simple names of the assemblies the session&#39;s process has loaded.</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">LoadedAssemblyNames</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AgentReply</span><span class="hljs-symbol">&lt;</span>string list<span class="hljs-symbol">&gt;</span>
<a id="L81"></a><span class="ln">  81</span>    <span class="hljs-comment">/// Scan what the session&#39;s process has loaded for tests.</span>
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">DiscoverLoaded</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AgentReply</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Discovery</span><span class="hljs-symbol">&gt;</span>
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-comment">/// Where each named module value&#39;s reads went, and which readers ran (hot reload rule 2).</span>
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">ValueReads</span><span class="hljs-symbol">:</span> values<span class="hljs-symbol">:</span> string list <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AgentReply</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">ValueEvidence</span> list<span class="hljs-symbol">&gt;</span>
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-comment">/// Where rule 2&#39;s reflection reads stand in the session&#39;s process.</span>
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">ReflectionReads</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AgentReply</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">ReflectionReadsReport</span><span class="hljs-symbol">&gt;</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-comment">/// Switch the reflection read mode of the running app.</span>
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">SetReflectionMode</span><span class="hljs-symbol">:</span> mode<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">ReflectionReadMode</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AgentReply</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">ReflectionReadsReport</span><span class="hljs-symbol">&gt;</span>
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-comment">/// Wait until every probe has been sighted (the patched function&#39;s new body ran, or a newer save replaced it) or the</span>
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-comment">/// bound passes, then say what is known. Where the user&#39;s code runs, like every other agent call.</span>
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">AwaitEntries</span><span class="hljs-symbol">:</span> probes<span class="hljs-symbol">:</span> int64 list <span class="hljs-symbol">*</span> bound<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">AgentReply</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">EntryProbes</span>.<span class="hljs-title">EntryReading</span><span class="hljs-symbol">&gt;&gt;</span>
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-comment">/// Run one discovered test where it lives.</span>
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">RunTest</span><span class="hljs-symbol">:</span> test<span class="hljs-symbol">:</span> <span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCase</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">AgentReply</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestResult</span><span class="hljs-symbol">&gt;&gt;</span>
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-comment">/// Hold one test where it lives, for a debugger: the process to attach to and the ticket that releases the test.</span>
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">DebugBegin</span><span class="hljs-symbol">:</span> test<span class="hljs-symbol">:</span> <span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCase</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">AgentReply</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TestDebug</span>.<span class="hljs-title">DebugBegin</span><span class="hljs-symbol">&gt;&gt;</span>
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-comment">/// Release a held test (the editor&#39;s debugger is attached) and wait up to `park` for it to finish.</span>
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-keyword">abstract</span> <span class="hljs-title">DebugContinue</span><span class="hljs-symbol">:</span> ticket<span class="hljs-symbol">:</span> <span class="hljs-title">TestDebug</span>.<span class="hljs-title">DebugTicket</span> <span class="hljs-symbol">*</span> park<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">AgentReply</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TestDebug</span>.<span class="hljs-title">DebugProgress</span><span class="hljs-symbol">&gt;&gt;</span>
<a id="L98"></a><span class="ln">  98</span>  
<a id="L99"></a><span class="ln">  99</span>  <span class="hljs-comment">/// A session&#39;s diagnostics in the warmup&#39;s shape, so a warmup report and a failed startup script describe an error</span>
<a id="L100"></a><span class="ln"> 100</span>  <span class="hljs-comment">/// the same way. Neither session kind carries a file name, so none is given, and `formatLine` shows no location: a</span>
<a id="L101"></a><span class="ln"> 101</span>  <span class="hljs-comment">/// line alone could belong to a file the script `#load`s.</span>
<a id="L102"></a><span class="ln"> 102</span>  <span class="hljs-keyword">let</span> warmupDiagnostics (diagnostics<span class="hljs-symbol">:</span> <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Diagnostic</span> array) <span class="hljs-symbol">:</span> <span class="hljs-title">WarmUp</span>.<span class="hljs-title">WarmupFcsDiagnostic</span> list <span class="hljs-symbol">=</span>
<a id="L103"></a><span class="ln"> 103</span>    diagnostics
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> d <span class="hljs-symbol">-&gt;</span>
<a id="L105"></a><span class="ln"> 105</span>      ({ <span class="hljs-title">Message</span> <span class="hljs-symbol">=</span> d.<span class="hljs-title">Message</span>
<a id="L106"></a><span class="ln"> 106</span>         <span class="hljs-title">Severity</span> <span class="hljs-symbol">=</span>
<a id="L107"></a><span class="ln"> 107</span>           <span class="hljs-keyword">match</span> d.<span class="hljs-title">Severity</span> <span class="hljs-keyword">with</span>
<a id="L108"></a><span class="ln"> 108</span>           <span class="hljs-symbol">|</span> <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">DiagnosticSeverity</span>.<span class="hljs-title">Blocking</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WarmUp</span>.<span class="hljs-title">WarmupSeverity</span>.<span class="hljs-title">Blocking</span>
<a id="L109"></a><span class="ln"> 109</span>           <span class="hljs-symbol">|</span> <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">DiagnosticSeverity</span>.<span class="hljs-title">Warning</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WarmUp</span>.<span class="hljs-title">WarmupSeverity</span>.<span class="hljs-title">Warning</span>
<a id="L110"></a><span class="ln"> 110</span>           <span class="hljs-symbol">|</span> <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">DiagnosticSeverity</span>.<span class="hljs-title">Info</span>
<a id="L111"></a><span class="ln"> 111</span>           <span class="hljs-symbol">|</span> <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">DiagnosticSeverity</span>.<span class="hljs-title">Hidden</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WarmUp</span>.<span class="hljs-title">WarmupSeverity</span>.<span class="hljs-title">Info</span>
<a id="L112"></a><span class="ln"> 112</span>         <span class="hljs-title">ErrorNumber</span> <span class="hljs-symbol">=</span> d.<span class="hljs-title">ErrorNumber</span>
<a id="L113"></a><span class="ln"> 113</span>         <span class="hljs-title">FileName</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L114"></a><span class="ln"> 114</span>         <span class="hljs-title">StartLine</span> <span class="hljs-symbol">=</span> d.<span class="hljs-title">Range</span>.<span class="hljs-title">StartLine</span>
<a id="L115"></a><span class="ln"> 115</span>         <span class="hljs-title">EndLine</span> <span class="hljs-symbol">=</span> d.<span class="hljs-title">Range</span>.<span class="hljs-title">EndLine</span>
<a id="L116"></a><span class="ln"> 116</span>         <span class="hljs-title">StartColumn</span> <span class="hljs-symbol">=</span> d.<span class="hljs-title">Range</span>.<span class="hljs-title">StartColumn</span>
<a id="L117"></a><span class="ln"> 117</span>         <span class="hljs-title">EndColumn</span> <span class="hljs-symbol">=</span> d.<span class="hljs-title">Range</span>.<span class="hljs-title">EndColumn</span> } <span class="hljs-symbol">:</span> <span class="hljs-title">WarmUp</span>.<span class="hljs-title">WarmupFcsDiagnostic</span>))
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L119"></a><span class="ln"> 119</span>  
<a id="L120"></a><span class="ln"> 120</span>  <span class="hljs-comment">/// Whether callers tell this failure apart by its type: a cancellation or a structured SageFs error, including one that</span>
<a id="L121"></a><span class="ln"> 121</span>  <span class="hljs-comment">/// arrives inside an `AggregateException`, which callers unwrap before they look (`McpRouteError.tryMapTransportFailure`).</span>
<a id="L122"></a><span class="ln"> 122</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> <span class="hljs-keyword">private</span> isTyped (ex<span class="hljs-symbol">:</span> exn) <span class="hljs-symbol">=</span>
<a id="L123"></a><span class="ln"> 123</span>    <span class="hljs-keyword">match</span> ex <span class="hljs-keyword">with</span>
<a id="L124"></a><span class="ln"> 124</span>    <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">OperationCanceledException</span>
<a id="L125"></a><span class="ln"> 125</span>    <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">SageFsErrorException</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L126"></a><span class="ln"> 126</span>    <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">AggregateException</span> <span class="hljs-keyword">as</span> aggregate <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> (isNull aggregate.<span class="hljs-title">InnerException</span>) <span class="hljs-symbol">-&gt;</span> isTyped aggregate.<span class="hljs-title">InnerException</span>
<a id="L127"></a><span class="ln"> 127</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L128"></a><span class="ln"> 128</span>  
<a id="L129"></a><span class="ln"> 129</span>  <span class="hljs-comment">/// The exception a failed startup script raises. One with error diagnostics carries them in its message, with FSI&#39;s</span>
<a id="L130"></a><span class="ln"> 130</span>  <span class="hljs-comment">/// exception inside, since its message alone names no cause. A typed failure is raised as it is, because wrapping it</span>
<a id="L131"></a><span class="ln"> 131</span>  <span class="hljs-comment">/// would hide it from the callers that match on its type.</span>
<a id="L132"></a><span class="ln"> 132</span>  <span class="hljs-keyword">let</span> failureToRaise (ex<span class="hljs-symbol">:</span> exn) (diagnostics<span class="hljs-symbol">:</span> <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Diagnostic</span> array) <span class="hljs-symbol">:</span> exn <span class="hljs-symbol">=</span>
<a id="L133"></a><span class="ln"> 133</span>    <span class="hljs-keyword">match</span> isTyped ex, <span class="hljs-title">WarmUp</span>.<span class="hljs-title">WarmupFcsDiagnostic</span>.failureMessage ex.<span class="hljs-title">Message</span> (warmupDiagnostics diagnostics) <span class="hljs-keyword">with</span>
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-symbol">|</span> _, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ex
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-title">Some</span> message <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Exception</span>(message, ex)
<a id="L137"></a><span class="ln"> 137</span>  
<a id="L138"></a><span class="ln"> 138</span>  <span class="hljs-comment">/// Free a worker thread that is blocked running an eval, as a cancel does. For FSI inside this process that thread IS the</span>
<a id="L139"></a><span class="ln"> 139</span>  <span class="hljs-comment">/// eval, and an interrupt frees it from a wait. For FSI in a host process the thread only waits for the host&#39;s answer, and</span>
<a id="L140"></a><span class="ln"> 140</span>  <span class="hljs-comment">/// interrupting that wait abandons it: the eval goes on running in the host, the session reads Ready, and the next eval</span>
<a id="L141"></a><span class="ln"> 141</span>  <span class="hljs-comment">/// queues behind a run nobody waits for. The cancel reaches the host through the eval&#39;s token instead, and the call ends</span>
<a id="L142"></a><span class="ln"> 142</span>  <span class="hljs-comment">/// when the host says its eval stopped (or is killed when it does not).</span>
<a id="L143"></a><span class="ln"> 143</span>  <span class="hljs-keyword">let</span> interruptWorkerThread (session<span class="hljs-symbol">:</span> <span class="hljs-title">IFsiSession</span>) (thread<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Thread</span>) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-keyword">match</span> session.<span class="hljs-title">HostLifetime</span> <span class="hljs-keyword">with</span>
<a id="L145"></a><span class="ln"> 145</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SharesTheWorkerProcess</span> <span class="hljs-symbol">-&gt;</span> thread.<span class="hljs-title">Interrupt</span>()
<a id="L146"></a><span class="ln"> 146</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SeparateHost</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L147"></a><span class="ln"> 147</span>  
<a id="L148"></a><span class="ln"> 148</span>  <span class="hljs-comment">/// Evaluate and raise on failure: the throwing form, for startup scripts whose failure must abort.</span>
<a id="L149"></a><span class="ln"> 149</span>  <span class="hljs-keyword">let</span> evalOrThrow (session<span class="hljs-symbol">:</span> <span class="hljs-title">IFsiSession</span>) (code<span class="hljs-symbol">:</span> string) (cancellationToken<span class="hljs-symbol">:</span> <span class="hljs-title">CancellationToken</span>) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-keyword">let</span> eval <span class="hljs-symbol">=</span> session.<span class="hljs-title">Eval</span>(code, cancellationToken)
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-keyword">match</span> eval.<span class="hljs-title">Outcome</span> <span class="hljs-keyword">with</span>
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FsiSucceeded</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L153"></a><span class="ln"> 153</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FsiFailed</span> ex <span class="hljs-symbol">-&gt;</span> raise (failureToRaise ex eval.<span class="hljs-title">Diagnostics</span>)
<a id="L154"></a><span class="ln"> 154</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FsiInterrupted</span> <span class="hljs-symbol">-&gt;</span> raise (<span class="hljs-title">OperationCanceledException</span> <span class="hljs-string">&quot;the evaluation was interrupted&quot;</span>)
<a id="L155"></a><span class="ln"> 155</span>  
<a id="L156"></a><span class="ln"> 156</span>  <span class="hljs-comment">/// Reflection-walk an FSI session&#39;s bound values into a JSON-serialized Features.LiveValueTree.LiveValueSnapshot,</span>
<a id="L157"></a><span class="ln"> 157</span>  <span class="hljs-comment">/// for the dashboard&#39;s watch window. Pulled on demand AFTER an eval reply, never attached to it — the walk used to</span>
<a id="L158"></a><span class="ln"> 158</span>  <span class="hljs-comment">/// sit between the eval finishing and the caller getting its result (roast-4 #2).</span>
<a id="L159"></a><span class="ln"> 159</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> captureLiveValueSnapshotJson (session<span class="hljs-symbol">:</span> <span class="hljs-title">FsiEvaluationSession</span>) (mode<span class="hljs-symbol">:</span> <span class="hljs-title">LiveValueTree</span>.<span class="hljs-title">WalkMode</span>) (generationRef<span class="hljs-symbol">:</span> int64 ref) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L160"></a><span class="ln"> 160</span>    <span class="hljs-keyword">try</span>
<a id="L161"></a><span class="ln"> 161</span>      <span class="hljs-keyword">let</span> boundValues <span class="hljs-symbol">=</span>
<a id="L162"></a><span class="ln"> 162</span>        session.<span class="hljs-title">GetBoundValues</span>()
<a id="L163"></a><span class="ln"> 163</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> bv <span class="hljs-symbol">-&gt;</span>
<a id="L164"></a><span class="ln"> 164</span>          <span class="hljs-keyword">let</span> value <span class="hljs-symbol">=</span>
<a id="L165"></a><span class="ln"> 165</span>            <span class="hljs-keyword">try</span> bv.<span class="hljs-title">Value</span>.<span class="hljs-title">ReflectionValue</span>
<a id="L166"></a><span class="ln"> 166</span>            <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">null</span>
<a id="L167"></a><span class="ln"> 167</span>          <span class="hljs-keyword">let</span> typeSig <span class="hljs-symbol">=</span>
<a id="L168"></a><span class="ln"> 168</span>            <span class="hljs-keyword">try</span>
<a id="L169"></a><span class="ln"> 169</span>              <span class="hljs-keyword">match</span> bv.<span class="hljs-title">Value</span>.<span class="hljs-title">ReflectionType</span> <span class="hljs-keyword">with</span>
<a id="L170"></a><span class="ln"> 170</span>              <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L171"></a><span class="ln"> 171</span>              <span class="hljs-symbol">|</span> t <span class="hljs-symbol">-&gt;</span> t.<span class="hljs-title">Name</span>
<a id="L172"></a><span class="ln"> 172</span>            <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L173"></a><span class="ln"> 173</span>          (bv.<span class="hljs-title">Name</span>, typeSig, value))
<a id="L174"></a><span class="ln"> 174</span>      <span class="hljs-keyword">let</span> generation <span class="hljs-symbol">=</span> <span class="hljs-title">Interlocked</span>.<span class="hljs-title">Increment</span>(<span class="hljs-symbol">&amp;</span>generationRef.contents)
<a id="L175"></a><span class="ln"> 175</span>      <span class="hljs-keyword">let</span> snap <span class="hljs-symbol">=</span> <span class="hljs-title">LiveValueTree</span>.buildSnapshotWith (<span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> (name, value) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LiveValueTree</span>.buildValueNodeIn mode name value)) <span class="hljs-string">&quot;&quot;</span> generation boundValues
<a id="L176"></a><span class="ln"> 176</span>      <span class="hljs-comment">// Use WorkerProtocol.Serialization (FSharp.SystemTextJson) so the NodeKind DU and other F# types serialize correctly.</span>
<a id="L177"></a><span class="ln"> 177</span>      <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">Serialization</span>.serialize snap
<a id="L178"></a><span class="ln"> 178</span>    <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L179"></a><span class="ln"> 179</span>      <span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[FsiSession] Live value snapshot capture failed: %s\n%s&quot;</span> ex.<span class="hljs-title">Message</span> (ex.<span class="hljs-title">StackTrace</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.ofObj <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;&quot;</span>)
<a id="L180"></a><span class="ln"> 180</span>      <span class="hljs-keyword">let</span> generation <span class="hljs-symbol">=</span> <span class="hljs-title">Interlocked</span>.<span class="hljs-title">Increment</span>(<span class="hljs-symbol">&amp;</span>generationRef.contents)
<a id="L181"></a><span class="ln"> 181</span>      <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">Serialization</span>.serialize (<span class="hljs-title">LiveValueTree</span>.buildSnapshot <span class="hljs-string">&quot;&quot;</span> generation [])
<a id="L182"></a><span class="ln"> 182</span>  
<a id="L183"></a><span class="ln"> 183</span>  <span class="hljs-comment">/// An FSI session that lives in THIS process: today&#39;s behaviour, behind the port.</span>
<a id="L184"></a><span class="ln"> 184</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Sealed</span>; <span class="hljs-title">AllowNullLiteral</span><span class="hljs-symbol">&gt;</span>]
<a id="L185"></a><span class="ln"> 185</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">InProcessFsiSession</span>(session<span class="hljs-symbol">:</span> <span class="hljs-title">FsiEvaluationSession</span>, init<span class="hljs-symbol">:</span> <span class="hljs-title">AgentInit</span>) <span class="hljs-symbol">=</span>
<a id="L186"></a><span class="ln"> 186</span>    <span class="hljs-keyword">let</span> agent <span class="hljs-symbol">=</span> <span class="hljs-title">Agent</span>(init, currentProcess (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> session.<span class="hljs-title">DynamicAssemblies</span>))
<a id="L187"></a><span class="ln"> 187</span>    <span class="hljs-comment">// How much of a class the walk may run: Safe until the worker says otherwise.</span>
<a id="L188"></a><span class="ln"> 188</span>    <span class="hljs-keyword">let</span> walkMode <span class="hljs-symbol">=</span> ref <span class="hljs-title">LiveValueTree</span>.<span class="hljs-title">WalkMode</span>.<span class="hljs-title">Safe</span>
<a id="L189"></a><span class="ln"> 189</span>  
<a id="L190"></a><span class="ln"> 190</span>    <span class="hljs-keyword">interface</span> <span class="hljs-title">IFsiSession</span> <span class="hljs-keyword">with</span>
<a id="L191"></a><span class="ln"> 191</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">HostLifetime</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SharesTheWorkerProcess</span>
<a id="L192"></a><span class="ln"> 192</span>  
<a id="L193"></a><span class="ln"> 193</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">Eval</span>(code, cancellationToken) <span class="hljs-symbol">=</span>
<a id="L194"></a><span class="ln"> 194</span>        <span class="hljs-keyword">let</span> before <span class="hljs-symbol">=</span> <span class="hljs-title">EvalCost</span>.take ()
<a id="L195"></a><span class="ln"> 195</span>        <span class="hljs-keyword">let</span> result, diagnostics <span class="hljs-symbol">=</span> session.<span class="hljs-title">EvalInteractionNonThrowing</span>(code, cancellationToken)
<a id="L196"></a><span class="ln"> 196</span>        <span class="hljs-keyword">let</span> cost <span class="hljs-symbol">=</span> <span class="hljs-title">EvalCost</span>.between before (<span class="hljs-title">EvalCost</span>.take ())
<a id="L197"></a><span class="ln"> 197</span>        { <span class="hljs-title">Outcome</span> <span class="hljs-symbol">=</span>
<a id="L198"></a><span class="ln"> 198</span>            <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L199"></a><span class="ln"> 199</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Choice1Of2</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FsiSucceeded</span>
<a id="L200"></a><span class="ln"> 200</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Choice2Of2</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FsiFailed</span> ex
<a id="L201"></a><span class="ln"> 201</span>          <span class="hljs-title">Diagnostics</span> <span class="hljs-symbol">=</span> diagnostics <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Diagnostic</span>.mkDiagnostic
<a id="L202"></a><span class="ln"> 202</span>          <span class="hljs-title">Cost</span> <span class="hljs-symbol">=</span> cost }
<a id="L203"></a><span class="ln"> 203</span>  
<a id="L204"></a><span class="ln"> 204</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">ReadFlag</span>(name) <span class="hljs-symbol">=</span>
<a id="L205"></a><span class="ln"> 205</span>        <span class="hljs-keyword">match</span> session.<span class="hljs-title">TryFindBoundValue</span> name <span class="hljs-keyword">with</span>
<a id="L206"></a><span class="ln"> 206</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FlagUnbound</span>
<a id="L207"></a><span class="ln"> 207</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> bound <span class="hljs-symbol">-&gt;</span>
<a id="L208"></a><span class="ln"> 208</span>          <span class="hljs-keyword">match</span> bound.<span class="hljs-title">Value</span>.<span class="hljs-title">ReflectionValue</span> <span class="hljs-keyword">with</span>
<a id="L209"></a><span class="ln"> 209</span>          <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> bool <span class="hljs-keyword">as</span> value <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FlagBound</span> value
<a id="L210"></a><span class="ln"> 210</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L211"></a><span class="ln"> 211</span>            <span class="hljs-title">FlagNotBool</span>(
<a id="L212"></a><span class="ln"> 212</span>              <span class="hljs-keyword">match</span> bound.<span class="hljs-title">Value</span>.<span class="hljs-title">ReflectionType</span> <span class="hljs-keyword">with</span>
<a id="L213"></a><span class="ln"> 213</span>              <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L214"></a><span class="ln"> 214</span>              <span class="hljs-symbol">|</span> t <span class="hljs-symbol">-&gt;</span> t.<span class="hljs-title">Name</span>
<a id="L215"></a><span class="ln"> 215</span>            )
<a id="L216"></a><span class="ln"> 216</span>  
<a id="L217"></a><span class="ln"> 217</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">LiveValuesJson</span>(generation) <span class="hljs-symbol">=</span> captureLiveValueSnapshotJson session (<span class="hljs-title">Volatile</span>.<span class="hljs-title">Read</span>(<span class="hljs-symbol">&amp;</span>walkMode.contents)) generation
<a id="L218"></a><span class="ln"> 218</span>  
<a id="L219"></a><span class="ln"> 219</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">EvaluateMember</span>(_, _) <span class="hljs-symbol">=</span>
<a id="L220"></a><span class="ln"> 220</span>        <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">Serialization</span>.serialize (<span class="hljs-title">SageFs</span>.<span class="hljs-title">FsiHost</span>.<span class="hljs-title">FsiProtocol</span>.<span class="hljs-title">MemberUnavailable</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FsiHost</span>.<span class="hljs-title">FsiProtocol</span>.<span class="hljs-title">NoIsolatedHost</span>)
<a id="L221"></a><span class="ln"> 221</span>  
<a id="L222"></a><span class="ln"> 222</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">SetWalkMode</span>(mode) <span class="hljs-symbol">=</span>
<a id="L223"></a><span class="ln"> 223</span>        <span class="hljs-title">Volatile</span>.<span class="hljs-title">Write</span>(<span class="hljs-symbol">&amp;</span>walkMode.contents, mode)
<a id="L224"></a><span class="ln"> 224</span>        <span class="hljs-title">WalkModeNow</span> mode
<a id="L225"></a><span class="ln"> 225</span>  
<a id="L226"></a><span class="ln"> 226</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">Completions</span>(text, caret, word, limit) <span class="hljs-symbol">=</span> <span class="hljs-title">AutoCompletion</span>.getCompletions session limit text caret (<span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">EnteredWord</span> word)
<a id="L227"></a><span class="ln"> 227</span>  
<a id="L228"></a><span class="ln"> 228</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">Diagnose</span>(text) <span class="hljs-symbol">=</span> <span class="hljs-title">Diagnostics</span>.getDiagnostics session text
<a id="L229"></a><span class="ln"> 229</span>  
<a id="L230"></a><span class="ln"> 230</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">TypeCheckWithSymbols</span>(filePath, text) <span class="hljs-symbol">=</span> <span class="hljs-title">Diagnostics</span>.getTypeCheckWithSymbols session filePath text
<a id="L231"></a><span class="ln"> 231</span>  
<a id="L232"></a><span class="ln"> 232</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">BoundValue</span>(name) <span class="hljs-symbol">=</span>
<a id="L233"></a><span class="ln"> 233</span>        session.<span class="hljs-title">GetBoundValues</span>()
<a id="L234"></a><span class="ln"> 234</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> bound <span class="hljs-symbol">-&gt;</span> bound.<span class="hljs-title">Name</span> <span class="hljs-symbol">=</span> name)
<a id="L235"></a><span class="ln"> 235</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> bound <span class="hljs-symbol">-&gt;</span> bound.<span class="hljs-title">Value</span>.<span class="hljs-title">ReflectionValue</span>)
<a id="L236"></a><span class="ln"> 236</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.toObj
<a id="L237"></a><span class="ln"> 237</span>  
<a id="L238"></a><span class="ln"> 238</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">AgentStarted</span> <span class="hljs-symbol">=</span> <span class="hljs-title">AgentAnswered</span> agent.<span class="hljs-title">Started</span>
<a id="L239"></a><span class="ln"> 239</span>  
<a id="L240"></a><span class="ln"> 240</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">AfterEval</span>(request) <span class="hljs-symbol">=</span> <span class="hljs-title">AgentAnswered</span>(agent.<span class="hljs-title">AfterEval</span> request)
<a id="L241"></a><span class="ln"> 241</span>  
<a id="L242"></a><span class="ln"> 242</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">TakeCoverage</span>() <span class="hljs-symbol">=</span> <span class="hljs-title">AgentAnswered</span>(agent.<span class="hljs-title">TakeCoverage</span>())
<a id="L243"></a><span class="ln"> 243</span>  
<a id="L244"></a><span class="ln"> 244</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">LoadedAssemblyNames</span>() <span class="hljs-symbol">=</span> <span class="hljs-title">AgentAnswered</span>(agent.<span class="hljs-title">LoadedAssemblyNames</span>())
<a id="L245"></a><span class="ln"> 245</span>  
<a id="L246"></a><span class="ln"> 246</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">DiscoverLoaded</span>() <span class="hljs-symbol">=</span> <span class="hljs-title">AgentAnswered</span>(agent.<span class="hljs-title">DiscoverLoaded</span>())
<a id="L247"></a><span class="ln"> 247</span>  
<a id="L248"></a><span class="ln"> 248</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">ValueReads</span>(values) <span class="hljs-symbol">=</span> <span class="hljs-title">AgentAnswered</span>(agent.<span class="hljs-title">ValueReads</span> values)
<a id="L249"></a><span class="ln"> 249</span>  
<a id="L250"></a><span class="ln"> 250</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">ReflectionReads</span>() <span class="hljs-symbol">=</span> <span class="hljs-title">AgentAnswered</span>(agent.<span class="hljs-title">ReflectionReads</span>())
<a id="L251"></a><span class="ln"> 251</span>  
<a id="L252"></a><span class="ln"> 252</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">SetReflectionMode</span>(mode) <span class="hljs-symbol">=</span> <span class="hljs-title">AgentAnswered</span>(agent.<span class="hljs-title">SetReflectionMode</span> mode)
<a id="L253"></a><span class="ln"> 253</span>  
<a id="L254"></a><span class="ln"> 254</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">AwaitEntries</span>(probes, bound) <span class="hljs-symbol">=</span>
<a id="L255"></a><span class="ln"> 255</span>        async {
<a id="L256"></a><span class="ln"> 256</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> reading <span class="hljs-symbol">=</span> agent.<span class="hljs-title">AwaitEntries</span>(probes, bound)
<a id="L257"></a><span class="ln"> 257</span>          <span class="hljs-keyword">return</span> <span class="hljs-title">AgentAnswered</span> reading
<a id="L258"></a><span class="ln"> 258</span>        }
<a id="L259"></a><span class="ln"> 259</span>  
<a id="L260"></a><span class="ln"> 260</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">RunTest</span>(test) <span class="hljs-symbol">=</span>
<a id="L261"></a><span class="ln"> 261</span>        async {
<a id="L262"></a><span class="ln"> 262</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> agent.<span class="hljs-title">RunTest</span> test
<a id="L263"></a><span class="ln"> 263</span>          <span class="hljs-keyword">return</span> <span class="hljs-title">AgentAnswered</span> result
<a id="L264"></a><span class="ln"> 264</span>        }
<a id="L265"></a><span class="ln"> 265</span>  
<a id="L266"></a><span class="ln"> 266</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">DebugBegin</span>(test) <span class="hljs-symbol">=</span> async { <span class="hljs-keyword">return</span> <span class="hljs-title">AgentAnswered</span>(agent.<span class="hljs-title">DebugBegin</span> test) }
<a id="L267"></a><span class="ln"> 267</span>  
<a id="L268"></a><span class="ln"> 268</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">DebugContinue</span>(ticket, park) <span class="hljs-symbol">=</span>
<a id="L269"></a><span class="ln"> 269</span>        async {
<a id="L270"></a><span class="ln"> 270</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> progress <span class="hljs-symbol">=</span> agent.<span class="hljs-title">DebugContinue</span>(ticket, park)
<a id="L271"></a><span class="ln"> 271</span>          <span class="hljs-keyword">return</span> <span class="hljs-title">AgentAnswered</span> progress
<a id="L272"></a><span class="ln"> 272</span>        }
<a id="L273"></a><span class="ln"> 273</span>  
<a id="L274"></a><span class="ln"> 274</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">Dispose</span>() <span class="hljs-symbol">=</span> (session <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">IDisposable</span>).<span class="hljs-title">Dispose</span>()
<a id="L275"></a><span class="ln"> 275</span>  
</pre></body></html>