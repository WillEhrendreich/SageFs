<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/DaemonLogging.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/DaemonLogging.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// The daemon&#39;s logging setup: what reaches the file, how big the file may get,</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// and where it lives.</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">///</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// Serilog.Extensions.Logging.File 9.0.0-dev-02303 (the package `AddFile` used to</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// come from) cannot do this job, and reading its source shows why:</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">///   * it registers its provider with `AddFilter&lt;SerilogLoggerProvider&gt;(null,</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">///     Trace)`. MEL picks the rules that name a provider over the rules that name</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">///     none, so every category rule (`AddFilter(&quot;Microsoft.AspNetCore&quot;, Warning)`)</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">///     was ignored for the file. That is why `Request starting` reached the log.</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">///   * it builds the sink with `rollOnFileSizeLimit = false`, so a file that hits</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">///     its size limit stops writing until midnight, with no rotation.</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// So the file sink is built here from Serilog directly (both packages are</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// already in the closure): category levels become Serilog overrides, and the</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// sink rolls by day AND by size.</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DaemonLogging</span>
<a id="L16"></a><span class="ln">  16</span>  
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Microsoft</span>.<span class="hljs-title">AspNetCore</span>.<span class="hljs-title">Builder</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Microsoft</span>.<span class="hljs-title">AspNetCore</span>.<span class="hljs-title">Hosting</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Microsoft</span>.<span class="hljs-title">Extensions</span>.<span class="hljs-title">Logging</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">OpenTelemetry</span>.<span class="hljs-title">Logs</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Serilog</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Serilog</span>.<span class="hljs-title">Events</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Serilog</span>.<span class="hljs-title">Extensions</span>.<span class="hljs-title">Logging</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L26"></a><span class="ln">  26</span>  
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">/// Which categories are quiet, and how quiet. One table, applied to the file</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// (as Serilog overrides) and to every other provider (as MEL filters), so the</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">/// two cannot drift apart.</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-keyword">let</span> categoryLevels <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> <span class="hljs-title">LogLevel</span>) list <span class="hljs-symbol">=</span>
<a id="L31"></a><span class="ln">  31</span>    [ <span class="hljs-string">&quot;Microsoft.AspNetCore&quot;</span>, <span class="hljs-title">LogLevel</span>.<span class="hljs-title">Warning</span>
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-string">&quot;Microsoft.AspNetCore.Server.Kestrel&quot;</span>, <span class="hljs-title">LogLevel</span>.<span class="hljs-title">Warning</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-string">&quot;Microsoft.Hosting&quot;</span>, <span class="hljs-title">LogLevel</span>.<span class="hljs-title">Warning</span>
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-string">&quot;ModelContextProtocol.Server.McpServer&quot;</span>, <span class="hljs-title">LogLevel</span>.<span class="hljs-title">Warning</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-string">&quot;ModelContextProtocol.AspNetCore.SseHandler&quot;</span>, <span class="hljs-title">LogLevel</span>.<span class="hljs-title">Warning</span>
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-string">&quot;SageFs&quot;</span>, <span class="hljs-title">LogLevel</span>.<span class="hljs-title">Information</span> ]
<a id="L37"></a><span class="ln">  37</span>  
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// One line per event: time, level, the category that wrote it, the message,</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-comment">/// then the exception with its stack.</span>
<a id="L40"></a><span class="ln">  40</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> outputTemplate <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;{Timestamp:o} [{Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}&quot;</span>
<a id="L42"></a><span class="ln">  42</span>  
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">/// How often the file sink flushes to disk, so a crash loses seconds, not minutes.</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> flushInterval <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.logFlushInterval
<a id="L45"></a><span class="ln">  45</span>  
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-comment">/// The file logger: daily files that also roll at `bounds.MaxFileBytes`, keeping</span>
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-comment">/// `bounds.RetainedFiles` of them, at most Information, with `categoryLevels`</span>
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-comment">/// applied.</span>
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-keyword">let</span> createFileLogger (logPath<span class="hljs-symbol">:</span> string) (bounds<span class="hljs-symbol">:</span> <span class="hljs-title">LogBounds</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Serilog</span>.<span class="hljs-title">Core</span>.<span class="hljs-title">Logger</span> <span class="hljs-symbol">=</span>
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-keyword">let</span> config <span class="hljs-symbol">=</span>
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-title">LoggerConfiguration</span>()
<a id="L52"></a><span class="ln">  52</span>        .<span class="hljs-title">MinimumLevel</span>.<span class="hljs-title">Is</span>(<span class="hljs-title">LogEventLevel</span>.<span class="hljs-title">Information</span>)
<a id="L53"></a><span class="ln">  53</span>        .<span class="hljs-title">Enrich</span>.<span class="hljs-title">FromLogContext</span>()
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-keyword">for</span> (category, level) <span class="hljs-keyword">in</span> categoryLevels <span class="hljs-keyword">do</span>
<a id="L55"></a><span class="ln">  55</span>      config.<span class="hljs-title">MinimumLevel</span>.<span class="hljs-title">Override</span>(category, <span class="hljs-title">LevelConvert</span>.<span class="hljs-title">ToSerilogLevel</span> level) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L56"></a><span class="ln">  56</span>    config.<span class="hljs-title">WriteTo</span>.<span class="hljs-title">Async</span>(<span class="hljs-keyword">fun</span> sink <span class="hljs-symbol">-&gt;</span>
<a id="L57"></a><span class="ln">  57</span>      sink.<span class="hljs-title">File</span>(
<a id="L58"></a><span class="ln">  58</span>        logPath,
<a id="L59"></a><span class="ln">  59</span>        outputTemplate <span class="hljs-symbol">=</span> outputTemplate,
<a id="L60"></a><span class="ln">  60</span>        fileSizeLimitBytes <span class="hljs-symbol">=</span> <span class="hljs-title">Nullable</span> bounds.<span class="hljs-title">MaxFileBytes</span>,
<a id="L61"></a><span class="ln">  61</span>        rollingInterval <span class="hljs-symbol">=</span> <span class="hljs-title">RollingInterval</span>.<span class="hljs-title">Day</span>,
<a id="L62"></a><span class="ln">  62</span>        rollOnFileSizeLimit <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>,
<a id="L63"></a><span class="ln">  63</span>        retainedFileCountLimit <span class="hljs-symbol">=</span> <span class="hljs-title">Nullable</span> bounds.<span class="hljs-title">RetainedFiles</span>,
<a id="L64"></a><span class="ln">  64</span>        shared <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>,
<a id="L65"></a><span class="ln">  65</span>        flushToDiskInterval <span class="hljs-symbol">=</span> <span class="hljs-title">Nullable</span> flushInterval)
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-symbol">|&gt;</span> ignore)
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-symbol">|&gt;</span> ignore
<a id="L68"></a><span class="ln">  68</span>    config.<span class="hljs-title">CreateLogger</span>()
<a id="L69"></a><span class="ln">  69</span>  
<a id="L70"></a><span class="ln">  70</span>  <span class="hljs-comment">/// Wire console, the bounded file, and (when configured) OpenTelemetry.</span>
<a id="L71"></a><span class="ln">  71</span>  <span class="hljs-keyword">let</span> configure (builder<span class="hljs-symbol">:</span> <span class="hljs-title">WebApplicationBuilder</span>) (logPath<span class="hljs-symbol">:</span> string) (bounds<span class="hljs-symbol">:</span> <span class="hljs-title">LogBounds</span>) (otelConfigured<span class="hljs-symbol">:</span> bool) <span class="hljs-symbol">=</span>
<a id="L72"></a><span class="ln">  72</span>    builder.<span class="hljs-title">WebHost</span>.<span class="hljs-title">ConfigureLogging</span>(<span class="hljs-keyword">fun</span> logging <span class="hljs-symbol">-&gt;</span>
<a id="L73"></a><span class="ln">  73</span>      logging.<span class="hljs-title">AddConsole</span>() <span class="hljs-symbol">|&gt;</span> ignore
<a id="L74"></a><span class="ln">  74</span>      logging.<span class="hljs-title">AddSerilog</span>(createFileLogger logPath bounds, dispose <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L75"></a><span class="ln">  75</span>      <span class="hljs-keyword">for</span> (category, level) <span class="hljs-keyword">in</span> categoryLevels <span class="hljs-keyword">do</span>
<a id="L76"></a><span class="ln">  76</span>        logging.<span class="hljs-title">AddFilter</span>(category, level) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L77"></a><span class="ln">  77</span>      <span class="hljs-keyword">match</span> otelConfigured <span class="hljs-keyword">with</span>
<a id="L78"></a><span class="ln">  78</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L79"></a><span class="ln">  79</span>        logging.<span class="hljs-title">AddOpenTelemetry</span>(<span class="hljs-keyword">fun</span> otel <span class="hljs-symbol">-&gt;</span>
<a id="L80"></a><span class="ln">  80</span>          otel.<span class="hljs-title">IncludeFormattedMessage</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L81"></a><span class="ln">  81</span>          otel.<span class="hljs-title">IncludeScopes</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">true</span>
<a id="L82"></a><span class="ln">  82</span>          otel.<span class="hljs-title">AddOtlpExporter</span>() <span class="hljs-symbol">|&gt;</span> ignore
<a id="L83"></a><span class="ln">  83</span>        ) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L84"></a><span class="ln">  84</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L85"></a><span class="ln">  85</span>    ) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L86"></a><span class="ln">  86</span>  
</pre></body></html>