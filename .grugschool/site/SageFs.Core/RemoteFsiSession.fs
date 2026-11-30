<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/RemoteFsiSession.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/RemoteFsiSession.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// `IFsiSession` over an isolated FSI host process (FsiHostClient). Nothing here touches a compiler-service</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// type: the user&#39;s code runs in the host, next to nothing of SageFs.</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">///</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// Capability status (kept honest, and mirrored by which contract tests run for this implementation):</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">///   implemented: Eval, ReadFlag, BoundValue (display text), LiveValuesJson (typed snapshot over the wire), Dispose</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">///   also implemented: Completions (candidates from the host, ranked in SageFs; descriptions fetched lazily),</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">///   Diagnose and TypeCheckWithSymbols (FCS runs in the host and answers with wire types)</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">///   in-process by nature until the host agent exists: DynamicAssemblies (hot reload / live testing) -&gt; empty</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">RemoteFsiSession</span>
<a id="L10"></a><span class="ln">  10</span>  
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Reflection</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">FSharp</span>.<span class="hljs-title">Compiler</span>.<span class="hljs-title">EditorServices</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">FSharp</span>.<span class="hljs-title">Compiler</span>.<span class="hljs-title">Text</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Microsoft</span>.<span class="hljs-title">FSharp</span>.<span class="hljs-title">Reflection</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FsiHost</span>.<span class="hljs-title">FsiProtocol</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FsiHostClient</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FsiSession</span>
<a id="L21"></a><span class="ln">  21</span>  
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> severityOf (severity<span class="hljs-symbol">:</span> <span class="hljs-title">DiagnosticSeverity</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">DiagnosticSeverity</span> <span class="hljs-symbol">=</span>
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-keyword">match</span> severity <span class="hljs-keyword">with</span>
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DiagHidden</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">DiagnosticSeverity</span>.<span class="hljs-title">Hidden</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DiagInfo</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">DiagnosticSeverity</span>.<span class="hljs-title">Info</span>
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DiagWarning</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">DiagnosticSeverity</span>.<span class="hljs-title">Warning</span>
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DiagError</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">DiagnosticSeverity</span>.<span class="hljs-title">Blocking</span>
<a id="L28"></a><span class="ln">  28</span>  
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> toDiagnostic (d<span class="hljs-symbol">:</span> <span class="hljs-title">FsiDiagnostic</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Diagnostic</span> <span class="hljs-symbol">=</span>
<a id="L30"></a><span class="ln">  30</span>    { <span class="hljs-title">Message</span> <span class="hljs-symbol">=</span> d.<span class="hljs-title">Message</span>
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-title">Subcategory</span> <span class="hljs-symbol">=</span> d.<span class="hljs-title">Subcategory</span>
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-title">ErrorNumber</span> <span class="hljs-symbol">=</span> d.<span class="hljs-title">ErrorNumber</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-title">Severity</span> <span class="hljs-symbol">=</span> severityOf d.<span class="hljs-title">Severity</span>
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-title">Range</span> <span class="hljs-symbol">=</span>
<a id="L35"></a><span class="ln">  35</span>        { <span class="hljs-title">StartLine</span> <span class="hljs-symbol">=</span> d.<span class="hljs-title">StartLine</span>
<a id="L36"></a><span class="ln">  36</span>          <span class="hljs-title">StartColumn</span> <span class="hljs-symbol">=</span> d.<span class="hljs-title">StartColumn</span>
<a id="L37"></a><span class="ln">  37</span>          <span class="hljs-title">EndLine</span> <span class="hljs-symbol">=</span> d.<span class="hljs-title">EndLine</span>
<a id="L38"></a><span class="ln">  38</span>          <span class="hljs-title">EndColumn</span> <span class="hljs-symbol">=</span> d.<span class="hljs-title">EndColumn</span> } }
<a id="L39"></a><span class="ln">  39</span>  
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> toSymbolReference (symbol<span class="hljs-symbol">:</span> <span class="hljs-title">WireSymbolRef</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">LiveTesting</span>.<span class="hljs-title">SymbolReference</span> <span class="hljs-symbol">=</span>
<a id="L41"></a><span class="ln">  41</span>    { <span class="hljs-title">SymbolFullName</span> <span class="hljs-symbol">=</span> symbol.<span class="hljs-title">SymbolFullName</span>
<a id="L42"></a><span class="ln">  42</span>      <span class="hljs-title">UseKind</span> <span class="hljs-symbol">=</span>
<a id="L43"></a><span class="ln">  43</span>        (<span class="hljs-keyword">match</span> symbol.<span class="hljs-title">Use</span> <span class="hljs-keyword">with</span>
<a id="L44"></a><span class="ln">  44</span>         <span class="hljs-symbol">|</span> <span class="hljs-title">WireDefinition</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LiveTesting</span>.<span class="hljs-title">SymbolUseKind</span>.<span class="hljs-title">Definition</span>
<a id="L45"></a><span class="ln">  45</span>         <span class="hljs-symbol">|</span> <span class="hljs-title">WireUsage</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LiveTesting</span>.<span class="hljs-title">SymbolUseKind</span>.<span class="hljs-title">Reference</span>)
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-title">UsedInTestId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-title">FilePath</span> <span class="hljs-symbol">=</span> symbol.<span class="hljs-title">FilePath</span>
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-title">Line</span> <span class="hljs-symbol">=</span> symbol.<span class="hljs-title">Line</span> }
<a id="L49"></a><span class="ln">  49</span>  
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-comment">/// Every case of this FCS&#39;s `FSharpGlyph`, by name, already mapped through the exhaustive `ofGlyph`. Built once, on first</span>
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-comment">/// use: scanning the union cases and calling `MakeUnion` for each completion item cost about 120 microseconds an item,</span>
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-comment">/// 62 ms for a list of 500 on every keystroke.</span>
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-keyword">let</span> completionKindsByGlyphName <span class="hljs-symbol">:</span> <span class="hljs-title">Lazy</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionKind</span><span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-keyword">lazy</span>
<a id="L55"></a><span class="ln">  55</span>      (<span class="hljs-title">FSharpType</span>.<span class="hljs-title">GetUnionCases</span> typeof<span class="hljs-symbol">&lt;</span><span class="hljs-title">FSharpGlyph</span><span class="hljs-symbol">&gt;</span>
<a id="L56"></a><span class="ln">  56</span>       <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> case <span class="hljs-symbol">-&gt;</span>
<a id="L57"></a><span class="ln">  57</span>         case.<span class="hljs-title">Name</span>, <span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionKind</span>.ofGlyph (<span class="hljs-title">FSharpValue</span>.<span class="hljs-title">MakeUnion</span>(case, [<span class="hljs-symbol">||</span>]) <span class="hljs-symbol">:?&gt;</span> <span class="hljs-title">FSharpGlyph</span>))
<a id="L58"></a><span class="ln">  58</span>       <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofArray)
<a id="L59"></a><span class="ln">  59</span>  
<a id="L60"></a><span class="ln">  60</span>  <span class="hljs-comment">/// Map FCS&#39;s glyph name (sent by the host, taken from ITS FSharpGlyph type) back to SageFs&#39;s CompletionKind through</span>
<a id="L61"></a><span class="ln">  61</span>  <span class="hljs-comment">/// the existing exhaustive `ofGlyph`. A glyph this SageFs&#39;s FCS does not know (a newer SDK&#39;s) degrades to Type.</span>
<a id="L62"></a><span class="ln">  62</span>  <span class="hljs-keyword">let</span> kindOfGlyph (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionKind</span> <span class="hljs-symbol">=</span>
<a id="L63"></a><span class="ln">  63</span>    completionKindsByGlyphName.<span class="hljs-title">Value</span>
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind name
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionKind</span>.<span class="hljs-title">Type</span>
<a id="L66"></a><span class="ln">  66</span>  
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-comment">/// The one sync-over-async seam of this file. `IFsiSession` is a synchronous port (an in-process FSI is), and its</span>
<a id="L68"></a><span class="ln">  68</span>  <span class="hljs-comment">/// callers run on the session&#39;s dedicated eval/actor threads, so a remote call blocks one of those and never a</span>
<a id="L69"></a><span class="ln">  69</span>  <span class="hljs-comment">/// request handler&#39;s pool thread.</span>
<a id="L70"></a><span class="ln">  70</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> blockOnHost (call<span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>&#39;a<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> &#39;a <span class="hljs-symbol">=</span> <span class="hljs-title">Async</span>.<span class="hljs-title">RunSynchronously</span> call
<a id="L71"></a><span class="ln">  71</span>  
<a id="L72"></a><span class="ln">  72</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> toCompletionItem (host<span class="hljs-symbol">:</span> <span class="hljs-title">FsiHostSession</span>) (completionsId<span class="hljs-symbol">:</span> int64) (index<span class="hljs-symbol">:</span> int) (item<span class="hljs-symbol">:</span> <span class="hljs-title">WireCompletion</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionItem</span> <span class="hljs-symbol">=</span>
<a id="L73"></a><span class="ln">  73</span>    { <span class="hljs-title">DisplayText</span> <span class="hljs-symbol">=</span> item.<span class="hljs-title">DisplayText</span>
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-title">ReplacementText</span> <span class="hljs-symbol">=</span> item.<span class="hljs-title">ReplacementText</span>
<a id="L75"></a><span class="ln">  75</span>      <span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> kindOfGlyph item.<span class="hljs-title">Glyph</span>
<a id="L76"></a><span class="ln">  76</span>      <span class="hljs-comment">// Fetched on demand, like the in-process closure over FCS&#39;s tooltip.</span>
<a id="L77"></a><span class="ln">  77</span>      <span class="hljs-title">GetDescription</span> <span class="hljs-symbol">=</span>
<a id="L78"></a><span class="ln">  78</span>        <span class="hljs-title">Some</span>(<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L79"></a><span class="ln">  79</span>          <span class="hljs-keyword">match</span> blockOnHost (host.<span class="hljs-title">Describe</span>(completionsId, index)) <span class="hljs-keyword">with</span>
<a id="L80"></a><span class="ln">  80</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> text <span class="hljs-keyword">when</span> text.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> [<span class="hljs-symbol">|</span> <span class="hljs-title">TaggedText</span>.tagText text <span class="hljs-symbol">|</span>]
<a id="L81"></a><span class="ln">  81</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> _
<a id="L82"></a><span class="ln">  82</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> _ <span class="hljs-symbol">-&gt;</span> [<span class="hljs-symbol">||</span>]) }
<a id="L83"></a><span class="ln">  83</span>  
<a id="L84"></a><span class="ln">  84</span>  <span class="hljs-comment">/// A session whose FSI lives in an isolated host process.</span>
<a id="L85"></a><span class="ln">  85</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Sealed</span>; <span class="hljs-title">AllowNullLiteral</span><span class="hljs-symbol">&gt;</span>]
<a id="L86"></a><span class="ln">  86</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">RemoteFsiSession</span>(host<span class="hljs-symbol">:</span> <span class="hljs-title">FsiHostSession</span>, started<span class="hljs-symbol">:</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentStarted</span>) <span class="hljs-symbol">=</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-keyword">let</span> wait (call<span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>&#39;a<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> &#39;a <span class="hljs-symbol">=</span> blockOnHost call
<a id="L88"></a><span class="ln">  88</span>  
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Host</span> <span class="hljs-symbol">=</span> host
<a id="L90"></a><span class="ln">  90</span>  
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-keyword">interface</span> <span class="hljs-title">IFsiSession</span> <span class="hljs-keyword">with</span>
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">HostLifetime</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SeparateHost</span> host.<span class="hljs-title">Ended</span>
<a id="L93"></a><span class="ln">  93</span>  
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">Eval</span>(code, cancellationToken) <span class="hljs-symbol">=</span>
<a id="L95"></a><span class="ln">  95</span>        <span class="hljs-keyword">match</span> wait (host.<span class="hljs-title">Eval</span>(code, cancellationToken)) <span class="hljs-keyword">with</span>
<a id="L96"></a><span class="ln">  96</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Completed</span>(outcome, diagnostics, cost) <span class="hljs-symbol">-&gt;</span>
<a id="L97"></a><span class="ln">  97</span>          { <span class="hljs-title">Outcome</span> <span class="hljs-symbol">=</span>
<a id="L98"></a><span class="ln">  98</span>              <span class="hljs-keyword">match</span> outcome <span class="hljs-keyword">with</span>
<a id="L99"></a><span class="ln">  99</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">EvalSucceeded</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FsiSucceeded</span>
<a id="L100"></a><span class="ln"> 100</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">EvalFailed</span> message <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FsiFailed</span>(<span class="hljs-title">Exception</span> message)
<a id="L101"></a><span class="ln"> 101</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">EvalInterrupted</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FsiInterrupted</span>
<a id="L102"></a><span class="ln"> 102</span>              <span class="hljs-comment">// Queued behind another eval when its caller cancelled it: say so, as a named failure, not as an interrupted run.</span>
<a id="L103"></a><span class="ln"> 103</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">EvalNeverRan</span> <span class="hljs-symbol">-&gt;</span>
<a id="L104"></a><span class="ln"> 104</span>                <span class="hljs-title">FsiFailed</span>(<span class="hljs-title">SageFsErrorException</span>(<span class="hljs-title">SageFsError</span>.<span class="hljs-title">EvalFailed</span> <span class="hljs-string">&quot;the eval was still queued behind another eval when its call was cancelled, so it never ran and nothing was evaluated.&quot;</span>))
<a id="L105"></a><span class="ln"> 105</span>            <span class="hljs-title">Diagnostics</span> <span class="hljs-symbol">=</span> diagnostics <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map toDiagnostic <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.toArray
<a id="L106"></a><span class="ln"> 106</span>            <span class="hljs-title">Cost</span> <span class="hljs-symbol">=</span> cost }
<a id="L107"></a><span class="ln"> 107</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HostLost</span> reason <span class="hljs-symbol">-&gt;</span>
<a id="L108"></a><span class="ln"> 108</span>          { <span class="hljs-title">Outcome</span> <span class="hljs-symbol">=</span> <span class="hljs-title">FsiFailed</span>(<span class="hljs-title">InvalidOperationException</span> reason)
<a id="L109"></a><span class="ln"> 109</span>            <span class="hljs-title">Diagnostics</span> <span class="hljs-symbol">=</span> [<span class="hljs-symbol">||</span>]
<a id="L110"></a><span class="ln"> 110</span>            <span class="hljs-title">Cost</span> <span class="hljs-symbol">=</span> <span class="hljs-title">EvalCost</span>.unmeasured }
<a id="L111"></a><span class="ln"> 111</span>        <span class="hljs-comment">// The structured case, so the worker boundary and the agent see a crash, not a sentence to classify.</span>
<a id="L112"></a><span class="ln"> 112</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HostCrashed</span> crash <span class="hljs-symbol">-&gt;</span>
<a id="L113"></a><span class="ln"> 113</span>          { <span class="hljs-title">Outcome</span> <span class="hljs-symbol">=</span> <span class="hljs-title">FsiFailed</span>(<span class="hljs-title">SageFsErrorException</span>(<span class="hljs-title">SageFsError</span>.<span class="hljs-title">FsiHostCrashed</span> crash))
<a id="L114"></a><span class="ln"> 114</span>            <span class="hljs-title">Diagnostics</span> <span class="hljs-symbol">=</span> [<span class="hljs-symbol">||</span>]
<a id="L115"></a><span class="ln"> 115</span>            <span class="hljs-title">Cost</span> <span class="hljs-symbol">=</span> <span class="hljs-title">EvalCost</span>.unmeasured }
<a id="L116"></a><span class="ln"> 116</span>  
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">ReadFlag</span>(name) <span class="hljs-symbol">=</span>
<a id="L118"></a><span class="ln"> 118</span>        <span class="hljs-keyword">match</span> wait (host.<span class="hljs-title">ReadFlag</span> name) <span class="hljs-keyword">with</span>
<a id="L119"></a><span class="ln"> 119</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> <span class="hljs-title">FlagWasUnbound</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FlagUnbound</span>
<a id="L120"></a><span class="ln"> 120</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span>(<span class="hljs-title">FlagWasBool</span> value) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FlagBound</span> value
<a id="L121"></a><span class="ln"> 121</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span>(<span class="hljs-title">FlagWasNotBool</span> typeName) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FlagNotBool</span> typeName
<a id="L122"></a><span class="ln"> 122</span>        <span class="hljs-comment">// A lost host has no gates set: report unbound, the same as a session that never ran base.fsx.</span>
<a id="L123"></a><span class="ln"> 123</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FlagUnbound</span>
<a id="L124"></a><span class="ln"> 124</span>  
<a id="L125"></a><span class="ln"> 125</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">BoundValue</span>(name) <span class="hljs-symbol">=</span>
<a id="L126"></a><span class="ln"> 126</span>        <span class="hljs-keyword">match</span> wait (host.<span class="hljs-title">ReadValue</span> name) <span class="hljs-keyword">with</span>
<a id="L127"></a><span class="ln"> 127</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span>(<span class="hljs-title">ValueText</span>(_, text)) <span class="hljs-symbol">-&gt;</span> box text
<a id="L128"></a><span class="ln"> 128</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> <span class="hljs-title">ValueUnbound</span>
<a id="L129"></a><span class="ln"> 129</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">null</span>
<a id="L130"></a><span class="ln"> 130</span>  
<a id="L131"></a><span class="ln"> 131</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">LiveValuesJson</span>(generation) <span class="hljs-symbol">=</span>
<a id="L132"></a><span class="ln"> 132</span>        <span class="hljs-keyword">let</span> next <span class="hljs-symbol">=</span> <span class="hljs-title">Interlocked</span>.<span class="hljs-title">Increment</span>(<span class="hljs-symbol">&amp;</span>generation.contents)
<a id="L133"></a><span class="ln"> 133</span>        <span class="hljs-keyword">match</span> wait (host.<span class="hljs-title">ReadLiveValues</span> next) <span class="hljs-keyword">with</span>
<a id="L134"></a><span class="ln"> 134</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> snapshot <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">Serialization</span>.serialize snapshot
<a id="L135"></a><span class="ln"> 135</span>        <span class="hljs-comment">// A lost host has no values: an empty snapshot, exactly what a session with no bindings reports.</span>
<a id="L136"></a><span class="ln"> 136</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">Serialization</span>.serialize (<span class="hljs-title">LiveValueTree</span>.buildSnapshot <span class="hljs-string">&quot;&quot;</span> next [])
<a id="L137"></a><span class="ln"> 137</span>  
<a id="L138"></a><span class="ln"> 138</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">EvaluateMember</span>(binding, path) <span class="hljs-symbol">=</span>
<a id="L139"></a><span class="ln"> 139</span>        <span class="hljs-keyword">let</span> outcome <span class="hljs-symbol">=</span>
<a id="L140"></a><span class="ln"> 140</span>          <span class="hljs-keyword">match</span> wait (host.<span class="hljs-title">EvaluateMember</span>(binding, path)) <span class="hljs-keyword">with</span>
<a id="L141"></a><span class="ln"> 141</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> outcome <span class="hljs-symbol">-&gt;</span> outcome
<a id="L142"></a><span class="ln"> 142</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">MemberUnavailable</span>(<span class="hljs-title">HostNotRunning</span> reason)
<a id="L143"></a><span class="ln"> 143</span>        <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">Serialization</span>.serialize outcome
<a id="L144"></a><span class="ln"> 144</span>  
<a id="L145"></a><span class="ln"> 145</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">SetWalkMode</span>(mode) <span class="hljs-symbol">=</span>
<a id="L146"></a><span class="ln"> 146</span>        <span class="hljs-keyword">match</span> wait (host.<span class="hljs-title">SetWalkMode</span> mode) <span class="hljs-keyword">with</span>
<a id="L147"></a><span class="ln"> 147</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> held <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WalkModeNow</span> held
<a id="L148"></a><span class="ln"> 148</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WalkModeNotSet</span>(<span class="hljs-title">HostNotRunning</span> reason)
<a id="L149"></a><span class="ln"> 149</span>  
<a id="L150"></a><span class="ln"> 150</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">Completions</span>(text, caret, word, limit) <span class="hljs-symbol">=</span>
<a id="L151"></a><span class="ln"> 151</span>        <span class="hljs-comment">// F# candidates come from the host, unsorted; SageFs ranks them exactly as it does in-process.</span>
<a id="L152"></a><span class="ln"> 152</span>        <span class="hljs-keyword">let</span> fromHost (queryText<span class="hljs-symbol">:</span> string) (queryCaret<span class="hljs-symbol">:</span> int) (_word<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionItem</span> seq, <span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionUnavailable</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L153"></a><span class="ln"> 153</span>          <span class="hljs-keyword">match</span> wait (host.<span class="hljs-title">Complete</span>(queryText, queryCaret)) <span class="hljs-keyword">with</span>
<a id="L154"></a><span class="ln"> 154</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span>(<span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span>(completionsId, items)) <span class="hljs-symbol">-&gt;</span>
<a id="L155"></a><span class="ln"> 155</span>            <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span>(items <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.mapi (<span class="hljs-keyword">fun</span> index item <span class="hljs-symbol">-&gt;</span> toCompletionItem host completionsId index item) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.ofList)
<a id="L156"></a><span class="ln"> 156</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span>(<span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> <span class="hljs-title">ListingFlaggedError</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L157"></a><span class="ln"> 157</span>            <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span>(<span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionUnavailable</span>.<span class="hljs-title">CompilerError</span> <span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">FsCompletions</span>.compilerErrorMessage)
<a id="L158"></a><span class="ln"> 158</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span>(<span class="hljs-title">Result</span>.<span class="hljs-title">Error</span>(<span class="hljs-title">CheckRaised</span> message)) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span>(<span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionUnavailable</span>.<span class="hljs-title">CheckThrew</span> message)
<a id="L159"></a><span class="ln"> 159</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span>(<span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionUnavailable</span>.<span class="hljs-title">HostLost</span> reason)
<a id="L160"></a><span class="ln"> 160</span>        <span class="hljs-title">AutoCompletion</span>.getCompletionsWith fromHost limit text caret (<span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">EnteredWord</span> word)
<a id="L161"></a><span class="ln"> 161</span>  
<a id="L162"></a><span class="ln"> 162</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">Diagnose</span>(text) <span class="hljs-symbol">=</span>
<a id="L163"></a><span class="ln"> 163</span>        <span class="hljs-keyword">match</span> wait (host.<span class="hljs-title">Check</span> text) <span class="hljs-keyword">with</span>
<a id="L164"></a><span class="ln"> 164</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> diagnostics <span class="hljs-symbol">-&gt;</span> diagnostics <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map toDiagnostic <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.toArray
<a id="L165"></a><span class="ln"> 165</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> _ <span class="hljs-symbol">-&gt;</span> [<span class="hljs-symbol">||</span>]
<a id="L166"></a><span class="ln"> 166</span>  
<a id="L167"></a><span class="ln"> 167</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">TypeCheckWithSymbols</span>(filePath, text) <span class="hljs-symbol">=</span>
<a id="L168"></a><span class="ln"> 168</span>        <span class="hljs-keyword">match</span> wait (host.<span class="hljs-title">CheckWithSymbols</span>(filePath, text)) <span class="hljs-keyword">with</span>
<a id="L169"></a><span class="ln"> 169</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span>(diagnostics, symbols) <span class="hljs-symbol">-&gt;</span>
<a id="L170"></a><span class="ln"> 170</span>          { <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">TypeCheckWithSymbolsResult</span>.<span class="hljs-title">Diagnostics</span> <span class="hljs-symbol">=</span> diagnostics <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map toDiagnostic <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.toArray
<a id="L171"></a><span class="ln"> 171</span>            <span class="hljs-title">SymbolRefs</span> <span class="hljs-symbol">=</span> symbols <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map toSymbolReference }
<a id="L172"></a><span class="ln"> 172</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L173"></a><span class="ln"> 173</span>          { <span class="hljs-title">Diagnostics</span>.<span class="hljs-title">TypeCheckWithSymbolsResult</span>.<span class="hljs-title">Diagnostics</span> <span class="hljs-symbol">=</span> [<span class="hljs-symbol">||</span>]
<a id="L174"></a><span class="ln"> 174</span>            <span class="hljs-title">SymbolRefs</span> <span class="hljs-symbol">=</span> [] }
<a id="L175"></a><span class="ln"> 175</span>  
<a id="L176"></a><span class="ln"> 176</span>      <span class="hljs-comment">// Hot reload and live testing act on the user&#39;s assemblies, so they run in the host, beside the user&#39;s code. A lost</span>
<a id="L177"></a><span class="ln"> 177</span>      <span class="hljs-comment">// host is AgentUnavailable with its reason: never an empty report standing in for &quot;nothing found&quot;.</span>
<a id="L178"></a><span class="ln"> 178</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">AgentStarted</span> <span class="hljs-symbol">=</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentAnswered</span> started
<a id="L179"></a><span class="ln"> 179</span>  
<a id="L180"></a><span class="ln"> 180</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">AfterEval</span>(request) <span class="hljs-symbol">=</span>
<a id="L181"></a><span class="ln"> 181</span>        <span class="hljs-keyword">match</span> wait (host.<span class="hljs-title">AgentAfterEval</span> request) <span class="hljs-keyword">with</span>
<a id="L182"></a><span class="ln"> 182</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> report <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentAnswered</span> report
<a id="L183"></a><span class="ln"> 183</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentUnavailable</span> reason
<a id="L184"></a><span class="ln"> 184</span>  
<a id="L185"></a><span class="ln"> 185</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">TakeCoverage</span>() <span class="hljs-symbol">=</span>
<a id="L186"></a><span class="ln"> 186</span>        <span class="hljs-keyword">match</span> wait (host.<span class="hljs-title">AgentTakeCoverage</span>()) <span class="hljs-keyword">with</span>
<a id="L187"></a><span class="ln"> 187</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> coverage <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentAnswered</span> coverage
<a id="L188"></a><span class="ln"> 188</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentUnavailable</span> reason
<a id="L189"></a><span class="ln"> 189</span>  
<a id="L190"></a><span class="ln"> 190</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">LoadedAssemblyNames</span>() <span class="hljs-symbol">=</span>
<a id="L191"></a><span class="ln"> 191</span>        <span class="hljs-keyword">match</span> wait (host.<span class="hljs-title">AgentLoadedAssemblies</span>()) <span class="hljs-keyword">with</span>
<a id="L192"></a><span class="ln"> 192</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> names <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentAnswered</span> names
<a id="L193"></a><span class="ln"> 193</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentUnavailable</span> reason
<a id="L194"></a><span class="ln"> 194</span>  
<a id="L195"></a><span class="ln"> 195</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">ValueReads</span>(values) <span class="hljs-symbol">=</span>
<a id="L196"></a><span class="ln"> 196</span>        <span class="hljs-keyword">match</span> wait (host.<span class="hljs-title">AgentValueReads</span> values) <span class="hljs-keyword">with</span>
<a id="L197"></a><span class="ln"> 197</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> evidence <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentAnswered</span> evidence
<a id="L198"></a><span class="ln"> 198</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentUnavailable</span> reason
<a id="L199"></a><span class="ln"> 199</span>  
<a id="L200"></a><span class="ln"> 200</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">ReflectionReads</span>() <span class="hljs-symbol">=</span>
<a id="L201"></a><span class="ln"> 201</span>        <span class="hljs-keyword">match</span> wait (host.<span class="hljs-title">AgentReflectionReads</span>()) <span class="hljs-keyword">with</span>
<a id="L202"></a><span class="ln"> 202</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> report <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentAnswered</span> report
<a id="L203"></a><span class="ln"> 203</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentUnavailable</span> reason
<a id="L204"></a><span class="ln"> 204</span>  
<a id="L205"></a><span class="ln"> 205</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">SetReflectionMode</span>(mode) <span class="hljs-symbol">=</span>
<a id="L206"></a><span class="ln"> 206</span>        <span class="hljs-keyword">match</span> wait (host.<span class="hljs-title">AgentSetReflectionMode</span> mode) <span class="hljs-keyword">with</span>
<a id="L207"></a><span class="ln"> 207</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> report <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentAnswered</span> report
<a id="L208"></a><span class="ln"> 208</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentUnavailable</span> reason
<a id="L209"></a><span class="ln"> 209</span>  
<a id="L210"></a><span class="ln"> 210</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">DiscoverLoaded</span>() <span class="hljs-symbol">=</span>
<a id="L211"></a><span class="ln"> 211</span>        <span class="hljs-keyword">match</span> wait (host.<span class="hljs-title">AgentDiscoverLoaded</span>()) <span class="hljs-keyword">with</span>
<a id="L212"></a><span class="ln"> 212</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> discovery <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentAnswered</span> discovery
<a id="L213"></a><span class="ln"> 213</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentUnavailable</span> reason
<a id="L214"></a><span class="ln"> 214</span>  
<a id="L215"></a><span class="ln"> 215</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">AwaitEntries</span>(probes, bound) <span class="hljs-symbol">=</span>
<a id="L216"></a><span class="ln"> 216</span>        async {
<a id="L217"></a><span class="ln"> 217</span>          <span class="hljs-keyword">match</span><span class="hljs-symbol">!</span> host.<span class="hljs-title">AgentAwaitEntries</span>(probes, bound) <span class="hljs-keyword">with</span>
<a id="L218"></a><span class="ln"> 218</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> reading <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentAnswered</span> reading
<a id="L219"></a><span class="ln"> 219</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentUnavailable</span> reason
<a id="L220"></a><span class="ln"> 220</span>        }
<a id="L221"></a><span class="ln"> 221</span>  
<a id="L222"></a><span class="ln"> 222</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">RunTest</span>(test) <span class="hljs-symbol">=</span>
<a id="L223"></a><span class="ln"> 223</span>        async {
<a id="L224"></a><span class="ln"> 224</span>          <span class="hljs-keyword">match</span><span class="hljs-symbol">!</span> host.<span class="hljs-title">AgentRunTest</span> test <span class="hljs-keyword">with</span>
<a id="L225"></a><span class="ln"> 225</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> result <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentAnswered</span> result
<a id="L226"></a><span class="ln"> 226</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentUnavailable</span> reason
<a id="L227"></a><span class="ln"> 227</span>        }
<a id="L228"></a><span class="ln"> 228</span>  
<a id="L229"></a><span class="ln"> 229</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">DebugBegin</span>(test) <span class="hljs-symbol">=</span>
<a id="L230"></a><span class="ln"> 230</span>        async {
<a id="L231"></a><span class="ln"> 231</span>          <span class="hljs-keyword">match</span><span class="hljs-symbol">!</span> host.<span class="hljs-title">AgentDebugBegin</span> test <span class="hljs-keyword">with</span>
<a id="L232"></a><span class="ln"> 232</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> answer <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentAnswered</span> answer
<a id="L233"></a><span class="ln"> 233</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentUnavailable</span> reason
<a id="L234"></a><span class="ln"> 234</span>        }
<a id="L235"></a><span class="ln"> 235</span>  
<a id="L236"></a><span class="ln"> 236</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">DebugContinue</span>(ticket, park) <span class="hljs-symbol">=</span>
<a id="L237"></a><span class="ln"> 237</span>        async {
<a id="L238"></a><span class="ln"> 238</span>          <span class="hljs-keyword">match</span><span class="hljs-symbol">!</span> host.<span class="hljs-title">AgentDebugContinue</span>(ticket, park) <span class="hljs-keyword">with</span>
<a id="L239"></a><span class="ln"> 239</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> progress <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentAnswered</span> progress
<a id="L240"></a><span class="ln"> 240</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentUnavailable</span> reason
<a id="L241"></a><span class="ln"> 241</span>        }
<a id="L242"></a><span class="ln"> 242</span>  
<a id="L243"></a><span class="ln"> 243</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">Dispose</span>() <span class="hljs-symbol">=</span> (host <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">IDisposable</span>).<span class="hljs-title">Dispose</span>()
<a id="L244"></a><span class="ln"> 244</span>  
<a id="L245"></a><span class="ln"> 245</span>  <span class="hljs-comment">/// Why a session could not be attached to a running host.</span>
<a id="L246"></a><span class="ln"> 246</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">AttachError</span> <span class="hljs-symbol">=</span> <span class="hljs-title">AgentDidNotStart</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L247"></a><span class="ln"> 247</span>  
<a id="L248"></a><span class="ln"> 248</span>  <span class="hljs-keyword">let</span> describeAttachError (error<span class="hljs-symbol">:</span> <span class="hljs-title">AttachError</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L249"></a><span class="ln"> 249</span>    <span class="hljs-keyword">match</span> error <span class="hljs-keyword">with</span>
<a id="L250"></a><span class="ln"> 250</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AgentDidNotStart</span> reason <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;the isolated FSI host is running but its hot reload / live testing agent did not start: %s&quot;</span> reason
<a id="L251"></a><span class="ln"> 251</span>  
<a id="L252"></a><span class="ln"> 252</span>  <span class="hljs-comment">/// Attach a session to a running host. The agent is started FIRST, so a session never exists without one; if it cannot</span>
<a id="L253"></a><span class="ln"> 253</span>  <span class="hljs-comment">/// start, the host is disposed rather than left running.</span>
<a id="L254"></a><span class="ln"> 254</span>  <span class="hljs-keyword">let</span> attach (host<span class="hljs-symbol">:</span> <span class="hljs-title">FsiHostSession</span>) (init<span class="hljs-symbol">:</span> <span class="hljs-title">HostAgent</span>.<span class="hljs-title">AgentInit</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">RemoteFsiSession</span>, <span class="hljs-title">AttachError</span><span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L255"></a><span class="ln"> 255</span>    async {
<a id="L256"></a><span class="ln"> 256</span>      <span class="hljs-keyword">match</span><span class="hljs-symbol">!</span> host.<span class="hljs-title">AgentStart</span> init <span class="hljs-keyword">with</span>
<a id="L257"></a><span class="ln"> 257</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span> started <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span>(<span class="hljs-keyword">new</span> <span class="hljs-title">RemoteFsiSession</span>(host, started))
<a id="L258"></a><span class="ln"> 258</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HostGone</span> reason <span class="hljs-symbol">-&gt;</span>
<a id="L259"></a><span class="ln"> 259</span>        (host <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">IDisposable</span>).<span class="hljs-title">Dispose</span>()
<a id="L260"></a><span class="ln"> 260</span>        <span class="hljs-keyword">return</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span>(<span class="hljs-title">AgentDidNotStart</span> reason)
<a id="L261"></a><span class="ln"> 261</span>    }
<a id="L262"></a><span class="ln"> 262</span>  
</pre></body></html>