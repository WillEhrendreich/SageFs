<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/SourceStateProbe.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/SourceStateProbe.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// The edge of `SourceState`: the file system reads that turn &quot;a session loaded these projects&quot; into the evidence</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// `SourceState.decide` weighs. Every failure to read becomes a case of the evidence, never an exception and never a</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// default, so a file that cannot be read is reported as one that could not be read.</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SourceStateProbe</span>
<a id="L5"></a><span class="ln">   5</span>  
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Xml</span>.<span class="hljs-title">Linq</span>
<a id="L9"></a><span class="ln">   9</span>  
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// What a read of a worker&#39;s warmup context yielded. The old edge signature</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// took a `WarmupContext option`, and `None` stood for both &quot;our fetch failed&quot;</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// and &quot;there was no worker to ask&quot;. The probe had to pick one meaning and</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// chose to blame the worker — a false claim on a Ready, InSync session whose</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// only problem was a short dashboard timeout. An absence now names which</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// happened, so no reader can turn a failed observation into a fact about the</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// thing it failed to observe.</span>
<a id="L17"></a><span class="ln">  17</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">WarmupReading</span> <span class="hljs-symbol">=</span>
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-comment">/// The worker answered with its warmup report.</span>
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Reported</span> <span class="hljs-keyword">of</span> context<span class="hljs-symbol">:</span> <span class="hljs-title">WarmupContext</span>
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-comment">/// There was no worker to ask — a session still warming or faulted, or one</span>
<a id="L22"></a><span class="ln">  22</span>    <span class="hljs-comment">/// the registry does not know. Nothing was observed, and nothing failed.</span>
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotReported</span>
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-comment">/// A read was attempted and failed. The worker is not the party at fault.</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ReadFailed</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L26"></a><span class="ln">  26</span>  
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">WarmupReading</span> <span class="hljs-symbol">=</span>
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-comment">/// A transport-level option from a fetch site: `Some` is a report, `None` is</span>
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-comment">/// a read that did not produce one. Callers with no worker to ask say</span>
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-comment">/// `NotReported` explicitly instead of reaching for this helper.</span>
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-keyword">let</span> ofFetchResult (reason<span class="hljs-symbol">:</span> string) (result<span class="hljs-symbol">:</span> <span class="hljs-title">WarmupContext</span> option) <span class="hljs-symbol">:</span> <span class="hljs-title">WarmupReading</span> <span class="hljs-symbol">=</span>
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> context <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WarmupReading</span>.<span class="hljs-title">Reported</span> context
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WarmupReading</span>.<span class="hljs-title">ReadFailed</span> reason
<a id="L35"></a><span class="ln">  35</span>  
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-comment">/// `ofFetchResult` with the reason sites that have no more specific diagnosis use.</span>
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-keyword">let</span> ofFetch (result<span class="hljs-symbol">:</span> <span class="hljs-title">WarmupContext</span> option) <span class="hljs-symbol">:</span> <span class="hljs-title">WarmupReading</span> <span class="hljs-symbol">=</span>
<a id="L38"></a><span class="ln">  38</span>      ofFetchResult <span class="hljs-string">&quot;the warmup context could not be read&quot;</span> result
<a id="L39"></a><span class="ln">  39</span>  
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-comment">/// A file and its last-write time. `File.GetLastWriteTimeUtc` answers the year 1601 for a file that is not there and for one</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-comment">/// behind a directory that cannot be entered, and a stamp of 1601 reads as &quot;older than any build&quot;. `GetAttributes` throws for</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-comment">/// both, so the stat that fails is the one that says why.</span>
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> stampOf (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">StampedFile</span> <span class="hljs-symbol">=</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-keyword">try</span>
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-title">File</span>.<span class="hljs-title">GetAttributes</span> path <span class="hljs-symbol">|&gt;</span> ignore
<a id="L46"></a><span class="ln">  46</span>      { <span class="hljs-title">Path</span> <span class="hljs-symbol">=</span> path; <span class="hljs-title">Stamp</span> <span class="hljs-symbol">=</span> <span class="hljs-title">StampRead</span>.<span class="hljs-title">Written</span> (<span class="hljs-title">File</span>.<span class="hljs-title">GetLastWriteTimeUtc</span> path) }
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span> { <span class="hljs-title">Path</span> <span class="hljs-symbol">=</span> path; <span class="hljs-title">Stamp</span> <span class="hljs-symbol">=</span> <span class="hljs-title">StampRead</span>.<span class="hljs-title">Unreadable</span> ex.<span class="hljs-title">Message</span> }
<a id="L48"></a><span class="ln">  48</span>  
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-comment">/// What a project file says builds into its assembly.</span>
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-keyword">type</span> <span class="hljs-keyword">private</span> <span class="hljs-title">Listing</span> <span class="hljs-symbol">=</span>
<a id="L51"></a><span class="ln">  51</span>    { <span class="hljs-title">AssemblyName</span><span class="hljs-symbol">:</span> string
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-title">Sources</span><span class="hljs-symbol">:</span> string list }
<a id="L53"></a><span class="ln">  53</span>  
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-comment">/// An item that names no single file: a wildcard, or an MSBuild property or item reference.</span>
<a id="L55"></a><span class="ln">  55</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> needsEvaluation (item<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L56"></a><span class="ln">  56</span>    item.<span class="hljs-title">IndexOfAny</span> [<span class="hljs-symbol">|</span> &#39;<span class="hljs-symbol">*</span>&#39;; &#39;<span class="hljs-symbol">?</span>&#39;; &#39;<span class="hljs-symbol">$</span>&#39;; &#39;<span class="hljs-symbol">@</span>&#39;; &#39;<span class="hljs-symbol">%</span>&#39; <span class="hljs-symbol">|</span>] <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">0</span>
<a id="L57"></a><span class="ln">  57</span>  
<a id="L58"></a><span class="ln">  58</span>  <span class="hljs-comment">/// The assembly name and the Compile items an .fsproj lists. A wildcard or an MSBuild property in a Compile item cannot be</span>
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-comment">/// listed without evaluating the project, and a guess at what the build contained is exactly what this must not make.</span>
<a id="L60"></a><span class="ln">  60</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> listProject (projectFile<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Listing</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-keyword">try</span>
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-keyword">let</span> doc <span class="hljs-symbol">=</span> <span class="hljs-title">XDocument</span>.<span class="hljs-title">Load</span> projectFile
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-keyword">let</span> projectDir <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> (<span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> projectFile)
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-keyword">let</span> named (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> doc.<span class="hljs-title">Descendants</span>() <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.filter (<span class="hljs-keyword">fun</span> element <span class="hljs-symbol">-&gt;</span> element.<span class="hljs-title">Name</span>.<span class="hljs-title">LocalName</span> <span class="hljs-symbol">=</span> name)
<a id="L65"></a><span class="ln">  65</span>      <span class="hljs-keyword">let</span> includes <span class="hljs-symbol">=</span>
<a id="L66"></a><span class="ln">  66</span>        named <span class="hljs-string">&quot;Compile&quot;</span>
<a id="L67"></a><span class="ln">  67</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.choose (<span class="hljs-keyword">fun</span> element <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">match</span> element.<span class="hljs-title">Attribute</span> <span class="hljs-string">&quot;Include&quot;</span> <span class="hljs-keyword">with</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span> <span class="hljs-symbol">|</span> attribute <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> attribute.<span class="hljs-title">Value</span>)
<a id="L68"></a><span class="ln">  68</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.ofSeq
<a id="L69"></a><span class="ln">  69</span>      <span class="hljs-keyword">match</span> includes <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind needsEvaluation <span class="hljs-keyword">with</span>
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> item <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;it lists a Compile item with a wildcard or an MSBuild property, which cannot be listed without evaluating the project (%s)&quot;</span> item)
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L72"></a><span class="ln">  72</span>        <span class="hljs-keyword">let</span> assemblyName <span class="hljs-symbol">=</span>
<a id="L73"></a><span class="ln">  73</span>          named <span class="hljs-string">&quot;AssemblyName&quot;</span>
<a id="L74"></a><span class="ln">  74</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.tryHead
<a id="L75"></a><span class="ln">  75</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> element <span class="hljs-symbol">-&gt;</span> element.<span class="hljs-title">Value</span>.<span class="hljs-title">Trim</span>())
<a id="L76"></a><span class="ln">  76</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.filter (<span class="hljs-keyword">fun</span> name <span class="hljs-symbol">-&gt;</span> name <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> (needsEvaluation name))
<a id="L77"></a><span class="ln">  77</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue (<span class="hljs-title">Path</span>.<span class="hljs-title">GetFileNameWithoutExtension</span> projectFile)
<a id="L78"></a><span class="ln">  78</span>        <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span>
<a id="L79"></a><span class="ln">  79</span>          { <span class="hljs-title">AssemblyName</span> <span class="hljs-symbol">=</span> assemblyName
<a id="L80"></a><span class="ln">  80</span>            <span class="hljs-title">Sources</span> <span class="hljs-symbol">=</span> includes <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> item <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span> (projectDir, item.<span class="hljs-title">Replace</span> (&#39;\\&#39;, &#39;<span class="hljs-symbol">/</span>&#39;)))) }
<a id="L81"></a><span class="ln">  81</span>    <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> ex.<span class="hljs-title">Message</span>
<a id="L82"></a><span class="ln">  82</span>  
<a id="L83"></a><span class="ln">  83</span>  <span class="hljs-comment">/// What the edge read about one project: its project file and Compile items, and the build output the worker loaded.</span>
<a id="L84"></a><span class="ln">  84</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> evidenceFor (warmup<span class="hljs-symbol">:</span> <span class="hljs-title">WarmupContext</span>) (projectFile<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">ProjectEvidence</span> <span class="hljs-symbol">=</span>
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-keyword">match</span> listProject projectFile <span class="hljs-keyword">with</span>
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ProjectEvidence</span>.<span class="hljs-title">NotInspectable</span> (projectFile, reason)
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> listing <span class="hljs-symbol">-&gt;</span>
<a id="L88"></a><span class="ln">  88</span>      <span class="hljs-keyword">match</span> warmup.<span class="hljs-title">AssembliesLoaded</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> loaded <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">String</span>.<span class="hljs-title">Equals</span> (loaded.<span class="hljs-title">Name</span>, listing.<span class="hljs-title">AssemblyName</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>)) <span class="hljs-keyword">with</span>
<a id="L89"></a><span class="ln">  89</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ProjectEvidence</span>.<span class="hljs-title">NotInspectable</span> (projectFile, sprintf <span class="hljs-string">&quot;the worker loaded no assembly named %s&quot;</span> listing.<span class="hljs-title">AssemblyName</span>)
<a id="L90"></a><span class="ln">  90</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> assembly <span class="hljs-symbol">-&gt;</span>
<a id="L91"></a><span class="ln">  91</span>        <span class="hljs-title">ProjectEvidence</span>.<span class="hljs-title">Inspected</span> (projectFile, stampOf assembly.<span class="hljs-title">Path</span>, projectFile <span class="hljs-symbol">::</span> listing.<span class="hljs-title">Sources</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map stampOf)
<a id="L92"></a><span class="ln">  92</span>  
<a id="L93"></a><span class="ln">  93</span>  <span class="hljs-comment">/// What a session&#39;s projects, its worker&#39;s warmup and its rebuild record say about whether the build it runs is behind the</span>
<a id="L94"></a><span class="ln">  94</span>  <span class="hljs-comment">/// files on disk. A rebuild in progress answers without reading the disk. Every absent warmup names WHY it is absent: a</span>
<a id="L95"></a><span class="ln">  95</span>  <span class="hljs-comment">/// failed read and a session with no worker are different facts, and neither is a claim that the worker stayed silent.</span>
<a id="L96"></a><span class="ln">  96</span>  <span class="hljs-keyword">let</span> probe (rebuild<span class="hljs-symbol">:</span> <span class="hljs-title">LastRebuild</span>) (projectFiles<span class="hljs-symbol">:</span> string list) (warmup<span class="hljs-symbol">:</span> <span class="hljs-title">WarmupReading</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SourceState</span> <span class="hljs-symbol">=</span>
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-keyword">match</span> rebuild, warmup <span class="hljs-keyword">with</span>
<a id="L98"></a><span class="ln">  98</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">LastRebuild</span>.<span class="hljs-title">Latest</span> (<span class="hljs-title">RebuildOutcome</span>.<span class="hljs-title">InProgress</span> _), _ <span class="hljs-symbol">-&gt;</span>
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-title">SourceState</span>.decide rebuild (<span class="hljs-title">LoadedAt</span>.<span class="hljs-title">NotReported</span> <span class="hljs-string">&quot;a rebuild is in progress&quot;</span>) []
<a id="L100"></a><span class="ln"> 100</span>    <span class="hljs-symbol">|</span> _, <span class="hljs-title">WarmupReading</span>.<span class="hljs-title">NotReported</span> <span class="hljs-symbol">-&gt;</span>
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-keyword">let</span> reason <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;there was no worker to ask for its warmup&quot;</span>
<a id="L102"></a><span class="ln"> 102</span>      <span class="hljs-title">SourceState</span>.decide rebuild (<span class="hljs-title">LoadedAt</span>.<span class="hljs-title">NotReported</span> reason) (projectFiles <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> project <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ProjectEvidence</span>.<span class="hljs-title">NotInspectable</span> (project, reason)))
<a id="L103"></a><span class="ln"> 103</span>    <span class="hljs-symbol">|</span> _, <span class="hljs-title">WarmupReading</span>.<span class="hljs-title">ReadFailed</span> failure <span class="hljs-symbol">-&gt;</span>
<a id="L104"></a><span class="ln"> 104</span>      <span class="hljs-keyword">let</span> reason <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;the warmup check could not be read (%s)&quot;</span> failure
<a id="L105"></a><span class="ln"> 105</span>      <span class="hljs-title">SourceState</span>.decide rebuild (<span class="hljs-title">LoadedAt</span>.<span class="hljs-title">NotReported</span> reason) (projectFiles <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> project <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ProjectEvidence</span>.<span class="hljs-title">NotInspectable</span> (project, reason)))
<a id="L106"></a><span class="ln"> 106</span>    <span class="hljs-symbol">|</span> _, <span class="hljs-title">WarmupReading</span>.<span class="hljs-title">Reported</span> context <span class="hljs-symbol">-&gt;</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-title">SourceState</span>.decide rebuild (<span class="hljs-title">LoadedAt</span>.<span class="hljs-title">Reported</span> context.<span class="hljs-title">StartedAt</span>.<span class="hljs-title">UtcDateTime</span>) (projectFiles <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (evidenceFor context))
<a id="L108"></a><span class="ln"> 108</span>  
<a id="L109"></a><span class="ln"> 109</span>  <span class="hljs-comment">/// The same, for a session the registry knows.</span>
<a id="L110"></a><span class="ln"> 110</span>  <span class="hljs-keyword">let</span> ofSession (info<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span>) (warmup<span class="hljs-symbol">:</span> <span class="hljs-title">WarmupReading</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SourceState</span> <span class="hljs-symbol">=</span>
<a id="L111"></a><span class="ln"> 111</span>    probe info.<span class="hljs-title">Rebuild</span> (info.<span class="hljs-title">ProjectRoles</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> p.<span class="hljs-title">Path</span>)) warmup
<a id="L112"></a><span class="ln"> 112</span>  
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>  <span class="hljs-comment">/// The same, for a session id the registry may not know: a session with no record has no build the daemon can name.</span>
<a id="L115"></a><span class="ln"> 115</span>  <span class="hljs-keyword">let</span> ofSessionRecord (info<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> option) (warmup<span class="hljs-symbol">:</span> <span class="hljs-title">WarmupReading</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SourceState</span> <span class="hljs-symbol">=</span>
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-keyword">match</span> info <span class="hljs-keyword">with</span>
<a id="L117"></a><span class="ln"> 117</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> session <span class="hljs-symbol">-&gt;</span> ofSession session warmup
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SourceState</span>.<span class="hljs-title">Unknown</span> (<span class="hljs-title">UnknownReason</span>.<span class="hljs-title">LoadTimeNotReported</span> <span class="hljs-string">&quot;the registry has no record of the session&quot;</span>)
<a id="L119"></a><span class="ln"> 119</span>  
<a id="L120"></a><span class="ln"> 120</span>  <span class="hljs-comment">/// What a run&#39;s `source` field on the wire could be, decided from what the daemon has to read it.</span>
<a id="L121"></a><span class="ln"> 121</span>  <span class="hljs-comment">///</span>
<a id="L122"></a><span class="ln"> 122</span>  <span class="hljs-comment">/// THE FACT IS `SourceState`, NOT THIS. A reader who wants &quot;which build did that run use?&quot; is</span>
<a id="L123"></a><span class="ln"> 123</span>  <span class="hljs-comment">/// holding `Assessed` — the same closed DU `/api/sessions` and `list_sessions` carry, spelled by</span>
<a id="L124"></a><span class="ln"> 124</span>  <span class="hljs-comment">/// `SourceState.toWire`. The cases here are only the ABSENT side: &quot;this run has no verdict&quot;,</span>
<a id="L125"></a><span class="ln"> 125</span>  <span class="hljs-comment">/// which reaches the wire as NO `source` field at all, never a null a reader could mistake for</span>
<a id="L126"></a><span class="ln"> 126</span>  <span class="hljs-comment">/// &quot;nothing was stale&quot;. `SourceSourceRefusal` (the name is `Source` + `Source`, the first for</span>
<a id="L127"></a><span class="ln"> 127</span>  <span class="hljs-comment">/// the field and the second for `SourceState` — there is no second state type here).</span>
<a id="L128"></a><span class="ln"> 128</span>  <span class="hljs-comment">///</span>
<a id="L129"></a><span class="ln"> 129</span>  <span class="hljs-comment">/// NOT TO BE CONFLATED WITH `LiveTestDecision`&#39;s `Trust`/`Freshness` on the same payload. That</span>
<a id="L130"></a><span class="ln"> 130</span>  <span class="hljs-comment">/// is a DIFFERENT question — &quot;was the code EDITED SINCE THIS RUN WAS DISPATCHED&quot; — against</span>
<a id="L131"></a><span class="ln"> 131</span>  <span class="hljs-comment">/// `Assessed`&#39;s &quot;is the DISK AHEAD OF THE BUILD&quot;. They are true together, apart, or not at all,</span>
<a id="L132"></a><span class="ln"> 132</span>  <span class="hljs-comment">/// and neither implies the other. A reader must not read a `Fresh` freshness as an in-sync</span>
<a id="L133"></a><span class="ln"> 133</span>  <span class="hljs-comment">/// build, or an `InSync` source as code that was not edited mid-run.</span>
<a id="L134"></a><span class="ln"> 134</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L135"></a><span class="ln"> 135</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SourceSourceRefusal</span> <span class="hljs-symbol">=</span>
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-comment">/// The run carries no session id, so there is no session whose build could be named.</span>
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoSessionToRead</span>
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-comment">/// The session id is well-formed but the registry has no record of that session.</span>
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionNotKnown</span>
<a id="L140"></a><span class="ln"> 140</span>    <span class="hljs-comment">/// A reading the daemon can put on the wire.</span>
<a id="L141"></a><span class="ln"> 141</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Assessed</span> <span class="hljs-keyword">of</span> <span class="hljs-title">SourceState</span>
<a id="L142"></a><span class="ln"> 142</span>  
<a id="L143"></a><span class="ln"> 143</span>  <span class="hljs-comment">/// What one run says about the build it ran against, decided from what is available for it.</span>
<a id="L144"></a><span class="ln"> 144</span>  <span class="hljs-comment">///</span>
<a id="L145"></a><span class="ln"> 145</span>  <span class="hljs-comment">/// A named session plus a registry that knows it plus a reading, if the caller has one, is</span>
<a id="L146"></a><span class="ln"> 146</span>  <span class="hljs-comment">/// `Assessed` — the verdict, spelled on the wire by `SourceState.toWire`. Anything less is one of</span>
<a id="L147"></a><span class="ln"> 147</span>  <span class="hljs-comment">/// the refusal cases, and a refusal produces NO `source` field: the plugin&#39;s `run_source_is_authoritative`</span>
<a id="L148"></a><span class="ln"> 148</span>  <span class="hljs-comment">/// stays false, so it keeps asking the session list exactly as it did against a daemon with no such</span>
<a id="L149"></a><span class="ln"> 149</span>  <span class="hljs-comment">/// field at all. Absence is never read as &quot;in sync&quot;.</span>
<a id="L150"></a><span class="ln"> 150</span>  <span class="hljs-comment">///</span>
<a id="L151"></a><span class="ln"> 151</span>  <span class="hljs-comment">/// `readings` is `None` when the caller holds no way to get one (a publish site with no session</span>
<a id="L152"></a><span class="ln"> 152</span>  <span class="hljs-comment">/// ops wired), which is `Assessed (Unknown LoadTimeNotReported ...)` rather than a refusal: the</span>
<a id="L153"></a><span class="ln"> 153</span>  <span class="hljs-comment">/// session IS known and the honest answer to &quot;which build?&quot; is then &quot;could not be told&quot;, which the</span>
<a id="L154"></a><span class="ln"> 154</span>  <span class="hljs-comment">/// plugin already understands as a non-authoritative verdict.</span>
<a id="L155"></a><span class="ln"> 155</span>  <span class="hljs-keyword">let</span> runSourceOf
<a id="L156"></a><span class="ln"> 156</span>    (sessionId<span class="hljs-symbol">:</span> string option)
<a id="L157"></a><span class="ln"> 157</span>    (readings<span class="hljs-symbol">:</span> (unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> option <span class="hljs-symbol">*</span> <span class="hljs-title">WarmupContext</span> option) option)
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">SourceSourceRefusal</span> <span class="hljs-symbol">=</span>
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-keyword">match</span> sessionId <span class="hljs-keyword">with</span>
<a id="L160"></a><span class="ln"> 160</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SourceSourceRefusal</span>.<span class="hljs-title">NoSessionToRead</span>
<a id="L161"></a><span class="ln"> 161</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> sid <span class="hljs-symbol">-&gt;</span>
<a id="L162"></a><span class="ln"> 162</span>      <span class="hljs-keyword">match</span> readings <span class="hljs-keyword">with</span>
<a id="L163"></a><span class="ln"> 163</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SourceSourceRefusal</span>.<span class="hljs-title">Assessed</span> (<span class="hljs-title">SourceState</span>.<span class="hljs-title">Unknown</span> (<span class="hljs-title">UnknownReason</span>.<span class="hljs-title">LoadTimeNotReported</span> <span class="hljs-string">&quot;no way to read the session registry was wired&quot;</span>))
<a id="L164"></a><span class="ln"> 164</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> read <span class="hljs-symbol">-&gt;</span>
<a id="L165"></a><span class="ln"> 165</span>        <span class="hljs-keyword">let</span> (info, warmup) <span class="hljs-symbol">=</span> read ()
<a id="L166"></a><span class="ln"> 166</span>        <span class="hljs-keyword">match</span> info <span class="hljs-keyword">with</span>
<a id="L167"></a><span class="ln"> 167</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SourceSourceRefusal</span>.<span class="hljs-title">SessionNotKnown</span>
<a id="L168"></a><span class="ln"> 168</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L169"></a><span class="ln"> 169</span>          <span class="hljs-title">SourceSourceRefusal</span>.<span class="hljs-title">Assessed</span>
<a id="L170"></a><span class="ln"> 170</span>            (ofSessionRecord info (<span class="hljs-title">WarmupReading</span>.ofFetchResult <span class="hljs-string">&quot;the warmup context could not be read&quot;</span> warmup))
<a id="L171"></a><span class="ln"> 171</span>  
<a id="L172"></a><span class="ln"> 172</span>  <span class="hljs-comment">/// Every listed session&#39;s source state, each read off the disk and the worker&#39;s own warmup report, all sessions at once. The</span>
<a id="L173"></a><span class="ln"> 173</span>  <span class="hljs-comment">/// session list a client reads (`list_sessions`, `sessions://list`) takes this map, so each row says what was read for it.</span>
<a id="L174"></a><span class="ln"> 174</span>  <span class="hljs-keyword">let</span> readAll
<a id="L175"></a><span class="ln"> 175</span>    (warmupOf<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">WarmupContext</span> option<span class="hljs-symbol">&gt;</span>)
<a id="L176"></a><span class="ln"> 176</span>    (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list)
<a id="L177"></a><span class="ln"> 177</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">SourceState</span><span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-symbol">=</span>
<a id="L178"></a><span class="ln"> 178</span>    task {
<a id="L179"></a><span class="ln"> 179</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> readings <span class="hljs-symbol">=</span>
<a id="L180"></a><span class="ln"> 180</span>        sessions
<a id="L181"></a><span class="ln"> 181</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> session <span class="hljs-symbol">-&gt;</span>
<a id="L182"></a><span class="ln"> 182</span>          task {
<a id="L183"></a><span class="ln"> 183</span>            <span class="hljs-keyword">let</span> sid <span class="hljs-symbol">=</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value session.<span class="hljs-title">Id</span>
<a id="L184"></a><span class="ln"> 184</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> warmup <span class="hljs-symbol">=</span> warmupOf sid
<a id="L185"></a><span class="ln"> 185</span>            <span class="hljs-keyword">return</span> sid, ofSession session (<span class="hljs-title">WarmupReading</span>.ofFetchResult <span class="hljs-string">&quot;the warmup context could not be read&quot;</span> warmup)
<a id="L186"></a><span class="ln"> 186</span>          })
<a id="L187"></a><span class="ln"> 187</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span>.<span class="hljs-title">WhenAll</span>
<a id="L188"></a><span class="ln"> 188</span>      <span class="hljs-keyword">return</span> <span class="hljs-title">Map</span>.ofArray readings
<a id="L189"></a><span class="ln"> 189</span>    }
<a id="L190"></a><span class="ln"> 190</span>  
<a id="L191"></a><span class="ln"> 191</span>  <span class="hljs-comment">/// What `targeted_verify` makes of a source state: current only when it is in sync, stale when files changed after the build,</span>
<a id="L192"></a><span class="ln"> 192</span>  <span class="hljs-comment">/// and unknown otherwise (a rebuild in progress included), which it refuses just as it refuses stale. `artifact` names what</span>
<a id="L193"></a><span class="ln"> 193</span>  <span class="hljs-comment">/// was loaded.</span>
<a id="L194"></a><span class="ln"> 194</span>  <span class="hljs-keyword">let</span> loadedDefinitionOf (artifact<span class="hljs-symbol">:</span> string) (source<span class="hljs-symbol">:</span> <span class="hljs-title">SourceState</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Verification</span>.<span class="hljs-title">LoadedDefinitionState</span> <span class="hljs-symbol">=</span>
<a id="L195"></a><span class="ln"> 195</span>    <span class="hljs-keyword">match</span> source <span class="hljs-keyword">with</span>
<a id="L196"></a><span class="ln"> 196</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SourceState</span>.<span class="hljs-title">InSync</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Verification</span>.<span class="hljs-title">LoadedDefinitionState</span>.<span class="hljs-title">ConfirmedCurrent</span> artifact
<a id="L197"></a><span class="ln"> 197</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SourceState</span>.<span class="hljs-title">Stale</span> (first <span class="hljs-symbol">::</span> _) <span class="hljs-symbol">-&gt;</span>
<a id="L198"></a><span class="ln"> 198</span>      <span class="hljs-title">Features</span>.<span class="hljs-title">Verification</span>.<span class="hljs-title">LoadedDefinitionState</span>.<span class="hljs-title">ConfirmedStale</span> (first.<span class="hljs-title">Path</span>, <span class="hljs-string">&quot;the build this session loaded&quot;</span>)
<a id="L199"></a><span class="ln"> 199</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SourceState</span>.<span class="hljs-title">Stale</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Verification</span>.<span class="hljs-title">LoadedDefinitionState</span>.<span class="hljs-title">UnknownLoadState</span> <span class="hljs-string">&quot;the source is stale, but no file was named&quot;</span>
<a id="L200"></a><span class="ln"> 200</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SourceState</span>.<span class="hljs-title">Rebuilding</span> _
<a id="L201"></a><span class="ln"> 201</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SourceState</span>.<span class="hljs-title">Unknown</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Verification</span>.<span class="hljs-title">LoadedDefinitionState</span>.<span class="hljs-title">UnknownLoadState</span> (<span class="hljs-title">SourceState</span>.describe source)
<a id="L202"></a><span class="ln"> 202</span>  
<a id="L203"></a><span class="ln"> 203</span>  <span class="hljs-comment">/// `list_sessions`&#39; text: each session as `SessionOperations.formatSessionInfo` says it, with its source line under it. A</span>
<a id="L204"></a><span class="ln"> 204</span>  <span class="hljs-comment">/// session the sources map has no reading for says it was not read, never that it is in sync.</span>
<a id="L205"></a><span class="ln"> 205</span>  <span class="hljs-keyword">let</span> formatSessionListWithOwners
<a id="L206"></a><span class="ln"> 206</span>    (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>)
<a id="L207"></a><span class="ln"> 207</span>    (occupancy<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">SessionOperations</span>.<span class="hljs-title">SessionOccupancy</span> list<span class="hljs-symbol">&gt;</span> option)
<a id="L208"></a><span class="ln"> 208</span>    (sources<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">SourceState</span><span class="hljs-symbol">&gt;</span>)
<a id="L209"></a><span class="ln"> 209</span>    (owners<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span>)
<a id="L210"></a><span class="ln"> 210</span>    (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list)
<a id="L211"></a><span class="ln"> 211</span>    <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L212"></a><span class="ln"> 212</span>    <span class="hljs-keyword">match</span> sessions <span class="hljs-keyword">with</span>
<a id="L213"></a><span class="ln"> 213</span>    <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;No active sessions.&quot;</span>
<a id="L214"></a><span class="ln"> 214</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L215"></a><span class="ln"> 215</span>      sessions
<a id="L216"></a><span class="ln"> 216</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> info <span class="hljs-symbol">-&gt;</span>
<a id="L217"></a><span class="ln"> 217</span>        <span class="hljs-keyword">let</span> sid <span class="hljs-symbol">=</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value info.<span class="hljs-title">Id</span>
<a id="L218"></a><span class="ln"> 218</span>        <span class="hljs-keyword">let</span> occ <span class="hljs-symbol">=</span> occupancy <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind sid <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue [])
<a id="L219"></a><span class="ln"> 219</span>        <span class="hljs-keyword">let</span> source <span class="hljs-symbol">=</span> sources <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind sid <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue (<span class="hljs-title">SourceState</span>.<span class="hljs-title">Unknown</span> <span class="hljs-title">UnknownReason</span>.<span class="hljs-title">NotAssessed</span>)
<a id="L220"></a><span class="ln"> 220</span>        <span class="hljs-comment">// A session an agent made says whether its owner is still here, above the source line (which stays last). A session</span>
<a id="L221"></a><span class="ln"> 221</span>        <span class="hljs-comment">// a person made has no owner line.</span>
<a id="L222"></a><span class="ln"> 222</span>        <span class="hljs-keyword">let</span> ownerLine <span class="hljs-symbol">=</span>
<a id="L223"></a><span class="ln"> 223</span>          <span class="hljs-keyword">match</span> owners <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind sid <span class="hljs-keyword">with</span>
<a id="L224"></a><span class="ln"> 224</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> line <span class="hljs-keyword">when</span> line <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;\n  %s&quot;</span> line
<a id="L225"></a><span class="ln"> 225</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _
<a id="L226"></a><span class="ln"> 226</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L227"></a><span class="ln"> 227</span>        sprintf <span class="hljs-string">&quot;%s%s\n  %s&quot;</span> (<span class="hljs-title">SessionOperations</span>.formatSessionInfo now occ info) ownerLine (<span class="hljs-title">SourceState</span>.listLine source))
<a id="L228"></a><span class="ln"> 228</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;\n\n&quot;</span>
<a id="L229"></a><span class="ln"> 229</span>      <span class="hljs-symbol">|&gt;</span> sprintf <span class="hljs-string">&quot;%d active session(s):\n\n%s&quot;</span> sessions.<span class="hljs-title">Length</span>
<a id="L230"></a><span class="ln"> 230</span>  
<a id="L231"></a><span class="ln"> 231</span>  <span class="hljs-comment">/// `formatSessionListWithOwners` for a caller that has no owner lines to show.</span>
<a id="L232"></a><span class="ln"> 232</span>  <span class="hljs-keyword">let</span> formatSessionList
<a id="L233"></a><span class="ln"> 233</span>    (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>)
<a id="L234"></a><span class="ln"> 234</span>    (occupancy<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">SessionOperations</span>.<span class="hljs-title">SessionOccupancy</span> list<span class="hljs-symbol">&gt;</span> option)
<a id="L235"></a><span class="ln"> 235</span>    (sources<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">SourceState</span><span class="hljs-symbol">&gt;</span>)
<a id="L236"></a><span class="ln"> 236</span>    (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionInfo</span> list)
<a id="L237"></a><span class="ln"> 237</span>    <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L238"></a><span class="ln"> 238</span>    formatSessionListWithOwners now occupancy sources <span class="hljs-title">Map</span>.empty sessions
<a id="L239"></a><span class="ln"> 239</span>  
</pre></body></html>