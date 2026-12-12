<!doctype html><html lang="en" data-theme="day"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/DaemonPort.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'night' ? 'night' : 'day'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/DaemonPort.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// The one rule for which port the daemon binds, and which port the clients that have to find it ask for.</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">///</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// Four sources, in order: `--mcp-port` on the command line, `SAGEFS_MCP_PORT`, the port the Settings</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// panel persisted, then the default. It lives here rather than in the CLI because two other places have</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// to answer the same question and must not answer it differently: the watchdog picks a jitter seed from</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// the port it thinks the supervised daemon has, and the stdio bridge decides from it whether the daemon</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// it spawns is everybody&#39;s daemon or one of its own. Two of them resolving it differently is a client</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// that cannot find the daemon it is talking to.</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L10"></a><span class="ln">  10</span>  
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L12"></a><span class="ln">  12</span>  
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DaemonPort</span> <span class="hljs-symbol">=</span>
<a id="L14"></a><span class="ln">  14</span>  
<a id="L15"></a><span class="ln">  15</span>    <span class="hljs-comment">/// The port the command line names, when it names one. A `--mcp-port` whose value is not a number</span>
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-comment">/// names nothing, so the configured port keeps its say rather than the flag failing silently.</span>
<a id="L17"></a><span class="ln">  17</span>    <span class="hljs-keyword">let</span> fromFlag (args<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> int option <span class="hljs-symbol">=</span>
<a id="L18"></a><span class="ln">  18</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> find (rest<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">=</span>
<a id="L19"></a><span class="ln">  19</span>        <span class="hljs-keyword">match</span> rest <span class="hljs-keyword">with</span>
<a id="L20"></a><span class="ln">  20</span>        <span class="hljs-symbol">|</span> (<span class="hljs-string">&quot;--mcp-port&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;--port&quot;</span>) <span class="hljs-symbol">::</span> value <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L21"></a><span class="ln">  21</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span> value <span class="hljs-keyword">with</span>
<a id="L22"></a><span class="ln">  22</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, port <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> port
<a id="L23"></a><span class="ln">  23</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L24"></a><span class="ln">  24</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">::</span> tail <span class="hljs-symbol">-&gt;</span> find tail
<a id="L25"></a><span class="ln">  25</span>        <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L26"></a><span class="ln">  26</span>      find args
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-comment">/// What is wrong with a verb&#39;s arguments, if anything: one pass over everything it was given, because two scans left</span>
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-comment">/// a hole. A bare positional port (`sagefs stop 47700`) was neither a flag nor a port flag, so the verb fell back to</span>
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-comment">/// the configured port and acted on a daemon the caller did not name.</span>
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-keyword">let</span> argumentProblem (verb<span class="hljs-symbol">:</span> string) (allowed<span class="hljs-symbol">:</span> string list) (args<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-keyword">let</span> isPortFlag (a<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> a <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;--mcp-port&quot;</span> <span class="hljs-symbol">||</span> a <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;--port&quot;</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-keyword">let</span> isPort (value<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L34"></a><span class="ln">  34</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span> value <span class="hljs-keyword">with</span>
<a id="L35"></a><span class="ln">  35</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, port <span class="hljs-symbol">-&gt;</span> port <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> port <span class="hljs-symbol">&lt;</span> <span class="hljs-number">65536</span>
<a id="L36"></a><span class="ln">  36</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-keyword">let</span> flags <span class="hljs-symbol">=</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span> allowed
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> go (rest<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">=</span>
<a id="L39"></a><span class="ln">  39</span>        <span class="hljs-keyword">match</span> rest <span class="hljs-keyword">with</span>
<a id="L40"></a><span class="ln">  40</span>        <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L41"></a><span class="ln">  41</span>        <span class="hljs-symbol">|</span> flag <span class="hljs-symbol">::</span> value <span class="hljs-symbol">::</span> tail <span class="hljs-keyword">when</span> isPortFlag flag <span class="hljs-symbol">&amp;&amp;</span> isPort value <span class="hljs-symbol">-&gt;</span> go tail
<a id="L42"></a><span class="ln">  42</span>        <span class="hljs-symbol">|</span> flag <span class="hljs-symbol">::</span> _ <span class="hljs-keyword">when</span> isPortFlag flag <span class="hljs-symbol">-&gt;</span>
<a id="L43"></a><span class="ln">  43</span>          <span class="hljs-title">Some</span>(sprintf <span class="hljs-string">&quot;sagefs %s: %s does not name a port. → The flags are %s.&quot;</span> verb flag flags)
<a id="L44"></a><span class="ln">  44</span>        <span class="hljs-symbol">|</span> flag <span class="hljs-symbol">::</span> tail <span class="hljs-keyword">when</span> <span class="hljs-title">List</span>.contains flag allowed <span class="hljs-symbol">-&gt;</span> go tail
<a id="L45"></a><span class="ln">  45</span>        <span class="hljs-symbol">|</span> token <span class="hljs-symbol">::</span> _ <span class="hljs-keyword">when</span> token.<span class="hljs-title">StartsWith</span> <span class="hljs-string">&quot;-&quot;</span> <span class="hljs-symbol">-&gt;</span>
<a id="L46"></a><span class="ln">  46</span>          <span class="hljs-title">Some</span>(sprintf <span class="hljs-string">&quot;sagefs %s: %s is not a flag of `sagefs %s`. → The flags are %s.&quot;</span> verb token verb flags)
<a id="L47"></a><span class="ln">  47</span>        <span class="hljs-symbol">|</span> token <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L48"></a><span class="ln">  48</span>          <span class="hljs-title">Some</span>(sprintf <span class="hljs-string">&quot;sagefs %s: %s is not something `sagefs %s` takes. → The flags are %s.&quot;</span> verb token verb flags)
<a id="L49"></a><span class="ln">  49</span>      go args
<a id="L50"></a><span class="ln">  50</span>  
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-comment">/// The port a run that names no `--mcp-port` uses: the environment, then the port the Settings panel</span>
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-comment">/// persisted, then the default. This is the port the user&#39;s own daemon is on, whatever set it there,</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-comment">/// and it is what &quot;home port&quot; means everywhere below.</span>
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-keyword">let</span> configured () <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-title">SageFsConfig</span>.chooseMcpPort
<a id="L56"></a><span class="ln">  56</span>        <span class="hljs-title">None</span>
<a id="L57"></a><span class="ln">  57</span>        <span class="hljs-title">SageFsConfig</span>.<span class="hljs-title">McpPortFromEnvOpt</span>
<a id="L58"></a><span class="ln">  58</span>        (<span class="hljs-title">SettingsCatalog</span>.mcpPortFromLayers <span class="hljs-title">DaemonState</span>.<span class="hljs-title">SageFsDir</span>)
<a id="L59"></a><span class="ln">  59</span>  
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-comment">/// The port this invocation binds: the command line over the configured port. The environment and the</span>
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-comment">/// panel are already inside `configured`, so there is nothing else to pass. The configured port is a</span>
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-comment">/// parameter rather than a read, so the rule can be driven without the machine&#39;s settings file.</span>
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-keyword">let</span> resolveWith (configuredPort<span class="hljs-symbol">:</span> int) (args<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-title">SageFsConfig</span>.chooseMcpPort (fromFlag args) <span class="hljs-title">None</span> (<span class="hljs-title">Some</span> configuredPort)
<a id="L65"></a><span class="ln">  65</span>  
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-comment">/// `resolveWith`, with the configured port read for you.</span>
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-keyword">let</span> resolve (args<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span> resolveWith (configured ()) args
<a id="L68"></a><span class="ln">  68</span>  
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-comment">/// Whether the command line asks for a port that is NOT the configured one. This is the whole</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-comment">/// distinction the ownership gate and the bridge draw: a plain `sagefs`, and `sagefs --mcp-port` naming</span>
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-comment">/// exactly what is configured, both get the daemon everyone shares; only the other case is a daemon of</span>
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-comment">/// somebody&#39;s own, which has to say who owns it or when it gives up. Stated against the resolved port</span>
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-comment">/// so there is one answer to &quot;is this mine&quot;, not a second reading of the flag.</span>
<a id="L74"></a><span class="ln">  74</span>    <span class="hljs-keyword">let</span> hasOwnPortWith (configuredPort<span class="hljs-symbol">:</span> int) (args<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L75"></a><span class="ln">  75</span>      resolveWith configuredPort args <span class="hljs-symbol">&lt;&gt;</span> configuredPort
<a id="L76"></a><span class="ln">  76</span>  
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-comment">/// `hasOwnPortWith`, with the configured port read for you.</span>
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-keyword">let</span> hasOwnPort (args<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span> hasOwnPortWith (configured ()) args
<a id="L79"></a><span class="ln">  79</span>  
</pre></body></html>