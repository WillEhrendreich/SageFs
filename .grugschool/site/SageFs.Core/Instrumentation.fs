<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/Instrumentation.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/Instrumentation.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Metrics</span>
<a id="L5"></a><span class="ln">   5</span>  
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// Centralized OTel instrumentation for SageFs.</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// SessionManager: session lifecycle spans and counters.</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// Test cycle: end-to-end file-change → test-result timing.</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// When no collector is attached, StartActivity returns null (~50ns no-op).</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Instrumentation</span> <span class="hljs-symbol">=</span>
<a id="L11"></a><span class="ln">  11</span>  
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-keyword">let</span> sessionSource <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">ActivitySource</span>(<span class="hljs-string">&quot;SageFs.SessionManager&quot;</span>)
<a id="L13"></a><span class="ln">  13</span>    <span class="hljs-keyword">let</span> testCycleSource <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">ActivitySource</span>(<span class="hljs-string">&quot;SageFs.TestCycle&quot;</span>)
<a id="L14"></a><span class="ln">  14</span>    <span class="hljs-keyword">let</span> mcpSource <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">ActivitySource</span>(<span class="hljs-string">&quot;SageFs.Mcp&quot;</span>)
<a id="L15"></a><span class="ln">  15</span>    <span class="hljs-keyword">let</span> elmloopSource <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">ActivitySource</span>(<span class="hljs-string">&quot;SageFs.ElmLoop&quot;</span>)
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-keyword">let</span> daemonSource <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">ActivitySource</span>(<span class="hljs-string">&quot;SageFs.Daemon&quot;</span>)
<a id="L17"></a><span class="ln">  17</span>  
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-keyword">let</span> sessionMeter <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">Meter</span>(<span class="hljs-string">&quot;SageFs.SessionManager&quot;</span>)
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-keyword">let</span> testCycleMeter <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">Meter</span>(<span class="hljs-string">&quot;SageFs.TestCycle&quot;</span>)
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-keyword">let</span> mcpMeter <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">Meter</span>(<span class="hljs-string">&quot;SageFs.Mcp&quot;</span>)
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-keyword">let</span> daemonMeter <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">Meter</span>(<span class="hljs-string">&quot;SageFs.Daemon&quot;</span>)
<a id="L22"></a><span class="ln">  22</span>    <span class="hljs-keyword">let</span> renderMeter <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">Meter</span>(<span class="hljs-string">&quot;SageFs.RenderPipeline&quot;</span>)
<a id="L23"></a><span class="ln">  23</span>  
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-comment">// Daemon startup timing</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-keyword">let</span> startupDurationMs <span class="hljs-symbol">=</span>
<a id="L26"></a><span class="ln">  26</span>      daemonMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.daemon.startup_duration_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Daemon startup duration to ready state&quot;</span>)
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-keyword">let</span> sessionsCreated <span class="hljs-symbol">=</span>
<a id="L29"></a><span class="ln">  29</span>      sessionMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.sessions.created_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total sessions created&quot;</span>)
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-keyword">let</span> sessionsStopped <span class="hljs-symbol">=</span>
<a id="L31"></a><span class="ln">  31</span>      sessionMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.sessions.stopped_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total sessions stopped&quot;</span>)
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-keyword">let</span> sessionsRestarted <span class="hljs-symbol">=</span>
<a id="L33"></a><span class="ln">  33</span>      sessionMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.sessions.restarted_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total session restarts&quot;</span>)
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-keyword">let</span> coldRestarts <span class="hljs-symbol">=</span>
<a id="L35"></a><span class="ln">  35</span>      sessionMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.sessions.cold_restarts_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Restarts using stop-then-spawn (rebuild=true or spawn-first failure fallback)&quot;</span>)
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-keyword">let</span> activeSessions <span class="hljs-symbol">=</span>
<a id="L37"></a><span class="ln">  37</span>      sessionMeter.<span class="hljs-title">CreateUpDownCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.sessions.active&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Currently active sessions&quot;</span>)
<a id="L38"></a><span class="ln">  38</span>  
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-keyword">let</span> testCycleEndToEnd <span class="hljs-symbol">=</span>
<a id="L40"></a><span class="ln">  40</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.test_cycle.end_to_end_ms&quot;</span>, unit <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;ms&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Test cycle end-to-end latency&quot;</span>)
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-keyword">let</span> fcsTypecheckMs <span class="hljs-symbol">=</span>
<a id="L42"></a><span class="ln">  42</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.test_cycle.fcs_typecheck_ms&quot;</span>, unit <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;ms&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;FCS type-check latency&quot;</span>)
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-keyword">let</span> treeSitterParseMs <span class="hljs-symbol">=</span>
<a id="L44"></a><span class="ln">  44</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.test_cycle.treesitter_parse_ms&quot;</span>, unit <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;ms&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Tree-sitter parse latency&quot;</span>)
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-keyword">let</span> testExecutionMs <span class="hljs-symbol">=</span>
<a id="L46"></a><span class="ln">  46</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.test_cycle.test_execution_ms&quot;</span>, unit <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;ms&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Test execution latency&quot;</span>)
<a id="L47"></a><span class="ln">  47</span>  
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-keyword">let</span> mcpToolInvocations <span class="hljs-symbol">=</span>
<a id="L49"></a><span class="ln">  49</span>      mcpMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.mcp.tool_invocations_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total MCP tool invocations&quot;</span>)
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-keyword">let</span> mcpToolSuccesses <span class="hljs-symbol">=</span>
<a id="L51"></a><span class="ln">  51</span>      mcpMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.mcp.tool_successes_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total successful MCP tool invocations&quot;</span>)
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-keyword">let</span> mcpToolFailures <span class="hljs-symbol">=</span>
<a id="L53"></a><span class="ln">  53</span>      mcpMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.mcp.tool_failures_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total failed MCP tool invocations&quot;</span>)
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-keyword">let</span> fsiEvals <span class="hljs-symbol">=</span>
<a id="L55"></a><span class="ln">  55</span>      mcpMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.fsi.evals_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total FSI eval calls&quot;</span>)
<a id="L56"></a><span class="ln">  56</span>    <span class="hljs-keyword">let</span> fsiStatements <span class="hljs-symbol">=</span>
<a id="L57"></a><span class="ln">  57</span>      mcpMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.fsi.statements_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total FSI statements evaluated&quot;</span>)
<a id="L58"></a><span class="ln">  58</span>    <span class="hljs-keyword">let</span> sseConnectionsActive <span class="hljs-symbol">=</span>
<a id="L59"></a><span class="ln">  59</span>      mcpMeter.<span class="hljs-title">CreateUpDownCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.sse.connections_active&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Currently active SSE connections&quot;</span>)
<a id="L60"></a><span class="ln">  60</span>  
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-comment">// File watcher counter</span>
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-keyword">let</span> fileWatcherChanges <span class="hljs-symbol">=</span>
<a id="L63"></a><span class="ln">  63</span>      testCycleMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.filewatcher.changes_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total file watcher change events&quot;</span>)
<a id="L64"></a><span class="ln">  64</span>  
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-comment">// P0: EventStore retry envelope metrics</span>
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-keyword">let</span> eventstoreAppendRetries <span class="hljs-symbol">=</span>
<a id="L67"></a><span class="ln">  67</span>      sessionMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.eventstore.append_retries_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total event append retries due to version conflicts&quot;</span>)
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-keyword">let</span> eventstoreAppendDurationMs <span class="hljs-symbol">=</span>
<a id="L69"></a><span class="ln">  69</span>      sessionMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.eventstore.append_duration_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Event append duration including retries&quot;</span>)
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-keyword">let</span> eventstoreAppendFailures <span class="hljs-symbol">=</span>
<a id="L71"></a><span class="ln">  71</span>      sessionMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.eventstore.append_failures_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total event append failures after retry exhaustion&quot;</span>)
<a id="L72"></a><span class="ln">  72</span>  
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-comment">// P0: Daemon startup metrics</span>
<a id="L74"></a><span class="ln">  74</span>    <span class="hljs-keyword">let</span> daemonStartupMs <span class="hljs-symbol">=</span>
<a id="L75"></a><span class="ln">  75</span>      sessionMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.daemon.startup_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Daemon startup duration&quot;</span>)
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-keyword">let</span> daemonReplayEventCount <span class="hljs-symbol">=</span>
<a id="L77"></a><span class="ln">  77</span>      sessionMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.daemon.replay_event_count&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Event count during daemon startup replay&quot;</span>)
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-keyword">let</span> daemonSessionsResumed <span class="hljs-symbol">=</span>
<a id="L79"></a><span class="ln">  79</span>      sessionMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.daemon.sessions_resumed_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Sessions resumed during daemon startup&quot;</span>)
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-keyword">let</span> daemonDuplicatesPruned <span class="hljs-symbol">=</span>
<a id="L81"></a><span class="ln">  81</span>      sessionMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.daemon.duplicates_pruned_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Duplicate sessions pruned during startup&quot;</span>)
<a id="L82"></a><span class="ln">  82</span>  
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-comment">// P1: Elm loop metrics (histograms only — no spans near the lock)</span>
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-keyword">let</span> elmloopUpdateMs <span class="hljs-symbol">=</span>
<a id="L85"></a><span class="ln">  85</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.elmloop.update_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Elm loop Update phase duration&quot;</span>)
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-keyword">let</span> elmloopRenderMs <span class="hljs-symbol">=</span>
<a id="L87"></a><span class="ln">  87</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.elmloop.render_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Elm loop Render phase duration&quot;</span>)
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-keyword">let</span> elmloopCallbackMs <span class="hljs-symbol">=</span>
<a id="L89"></a><span class="ln">  89</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.elmloop.callback_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Elm loop OnModelChanged callback duration&quot;</span>)
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-keyword">let</span> elmloopEffectsSpawned <span class="hljs-symbol">=</span>
<a id="L91"></a><span class="ln">  91</span>      testCycleMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.elmloop.effects_spawned_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total effects spawned from Elm loop&quot;</span>)
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-keyword">let</span> elmloopLockWaitMs <span class="hljs-symbol">=</span>
<a id="L93"></a><span class="ln">  93</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.elmloop.lock_wait_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Time waiting to acquire Elm loop lock&quot;</span>)
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-keyword">let</span> elmloopTotalDispatchMs <span class="hljs-symbol">=</span>
<a id="L95"></a><span class="ln">  95</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.elmloop.total_dispatch_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Total end-to-end dispatch duration&quot;</span>)
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-keyword">let</span> elmloopQueueDepth <span class="hljs-symbol">=</span>
<a id="L97"></a><span class="ln">  97</span>      testCycleMeter.<span class="hljs-title">CreateUpDownCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.elmloop.queue_depth&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Number of dispatches waiting for the lock&quot;</span>)
<a id="L98"></a><span class="ln">  98</span>  
<a id="L99"></a><span class="ln">  99</span>    <span class="hljs-comment">// Render pipeline per-stage instrumentation</span>
<a id="L100"></a><span class="ln"> 100</span>    <span class="hljs-keyword">let</span> renderScreenDrawMs <span class="hljs-symbol">=</span>
<a id="L101"></a><span class="ln"> 101</span>      renderMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.render.screen_draw_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Screen.drawWith duration (model → CellGrid)&quot;</span>)
<a id="L102"></a><span class="ln"> 102</span>    <span class="hljs-keyword">let</span> renderEmitMs <span class="hljs-symbol">=</span>
<a id="L103"></a><span class="ln"> 103</span>      renderMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.render.emit_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;AnsiEmitter emit/emitDiff duration (CellGrid → escape codes)&quot;</span>)
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-keyword">let</span> renderConsoleWriteMs <span class="hljs-symbol">=</span>
<a id="L105"></a><span class="ln"> 105</span>      renderMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.render.console_write_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Console.Write duration (escape codes → terminal)&quot;</span>)
<a id="L106"></a><span class="ln"> 106</span>    <span class="hljs-keyword">let</span> renderFrameTotalMs <span class="hljs-symbol">=</span>
<a id="L107"></a><span class="ln"> 107</span>      renderMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.render.frame_total_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Total frame duration end-to-end&quot;</span>)
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-keyword">let</span> renderDiffCellCount <span class="hljs-symbol">=</span>
<a id="L109"></a><span class="ln"> 109</span>      renderMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.render.diff_cell_count&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Number of cells changed per diff emit frame&quot;</span>)
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-keyword">let</span> renderFullEmitCount <span class="hljs-symbol">=</span>
<a id="L111"></a><span class="ln"> 111</span>      renderMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.render.full_emit_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Frames that used full emit (no diff)&quot;</span>)
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-keyword">let</span> renderDiffEmitCount <span class="hljs-symbol">=</span>
<a id="L113"></a><span class="ln"> 113</span>      renderMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.render.diff_emit_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Frames that used diff emit&quot;</span>)
<a id="L114"></a><span class="ln"> 114</span>  
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-comment">// P1: LiveTesting additions</span>
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-keyword">let</span> liveTestingDiscoveryMs <span class="hljs-symbol">=</span>
<a id="L117"></a><span class="ln"> 117</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.live_testing.discovery_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Test discovery duration&quot;</span>)
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-keyword">let</span> liveTestingAssemblyLoadErrors <span class="hljs-symbol">=</span>
<a id="L119"></a><span class="ln"> 119</span>      testCycleMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.live_testing.assembly_load_errors_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total assembly load errors during test discovery&quot;</span>)
<a id="L120"></a><span class="ln"> 120</span>    <span class="hljs-keyword">let</span> liveTestingBufferedMergeMs <span class="hljs-symbol">=</span>
<a id="L121"></a><span class="ln"> 121</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.live_testing.buffered_merge_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Buffered test-result status merge duration&quot;</span>)
<a id="L122"></a><span class="ln"> 122</span>    <span class="hljs-keyword">let</span> liveTestingBufferedSummaryMs <span class="hljs-symbol">=</span>
<a id="L123"></a><span class="ln"> 123</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.live_testing.buffered_summary_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Buffered test-result summary refresh duration&quot;</span>)
<a id="L124"></a><span class="ln"> 124</span>    <span class="hljs-keyword">let</span> liveTestingBufferedNarrativesMs <span class="hljs-symbol">=</span>
<a id="L125"></a><span class="ln"> 125</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.live_testing.buffered_narratives_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Buffered test-result failure narrative refresh duration&quot;</span>)
<a id="L126"></a><span class="ln"> 126</span>    <span class="hljs-keyword">let</span> liveTestingBufferedAnnotationsMs <span class="hljs-symbol">=</span>
<a id="L127"></a><span class="ln"> 127</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.live_testing.buffered_annotations_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Buffered test-result editor annotation refresh duration&quot;</span>)
<a id="L128"></a><span class="ln"> 128</span>    <span class="hljs-keyword">let</span> liveTestingBufferedApplyMs <span class="hljs-symbol">=</span>
<a id="L129"></a><span class="ln"> 129</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.live_testing.buffered_apply_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Buffered test-result end-to-end apply duration&quot;</span>)
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-keyword">let</span> liveTestingRebuildRestartMs <span class="hljs-symbol">=</span>
<a id="L131"></a><span class="ln"> 131</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.live_testing.rebuild_restart_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Compiled-project rebuild restart duration&quot;</span>)
<a id="L132"></a><span class="ln"> 132</span>    <span class="hljs-keyword">let</span> liveTestingRebuildReadyWaitMs <span class="hljs-symbol">=</span>
<a id="L133"></a><span class="ln"> 133</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.live_testing.rebuild_ready_wait_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Time from rebuild restart completion until the session first reports Ready&quot;</span>)
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-keyword">let</span> liveTestingRebuildProxyWaitMs <span class="hljs-symbol">=</span>
<a id="L135"></a><span class="ln"> 135</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.live_testing.rebuild_proxy_wait_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Time from rebuild restart completion until the streaming test proxy is available&quot;</span>)
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-keyword">let</span> liveTestingRebuildPipelineMs <span class="hljs-symbol">=</span>
<a id="L137"></a><span class="ln"> 137</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.live_testing.rebuild_pipeline_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;End-to-end compiled-project rebuild wait duration&quot;</span>)
<a id="L138"></a><span class="ln"> 138</span>  
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-comment">// Coverage instrumentation observability</span>
<a id="L140"></a><span class="ln"> 140</span>    <span class="hljs-keyword">let</span> coverageMapsReceived <span class="hljs-symbol">=</span>
<a id="L141"></a><span class="ln"> 141</span>      testCycleMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.coverage.maps_received_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total instrumentation map batches received from workers&quot;</span>)
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-keyword">let</span> coverageProbesTotal <span class="hljs-symbol">=</span>
<a id="L143"></a><span class="ln"> 143</span>      testCycleMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.coverage.probes_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total IL probes across received instrumentation maps&quot;</span>)
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-keyword">let</span> coverageBitmapsCollected <span class="hljs-symbol">=</span>
<a id="L145"></a><span class="ln"> 145</span>      testCycleMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.coverage.bitmaps_collected_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total coverage bitmap collections from test runs&quot;</span>)
<a id="L146"></a><span class="ln"> 146</span>  
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-comment">// Daemon blocking diagnostics</span>
<a id="L148"></a><span class="ln"> 148</span>    <span class="hljs-keyword">let</span> threadPoolPending <span class="hljs-symbol">=</span>
<a id="L149"></a><span class="ln"> 149</span>      testCycleMeter.<span class="hljs-title">CreateObservableGauge</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(
<a id="L150"></a><span class="ln"> 150</span>        <span class="hljs-string">&quot;sagefs.threadpool.pending_work_items&quot;</span>,
<a id="L151"></a><span class="ln"> 151</span>        (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> int64 <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">ThreadPool</span>.<span class="hljs-title">PendingWorkItemCount</span>),
<a id="L152"></a><span class="ln"> 152</span>        description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;ThreadPool pending work items&quot;</span>)
<a id="L153"></a><span class="ln"> 153</span>    <span class="hljs-keyword">let</span> threadPoolCount <span class="hljs-symbol">=</span>
<a id="L154"></a><span class="ln"> 154</span>      testCycleMeter.<span class="hljs-title">CreateObservableGauge</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(
<a id="L155"></a><span class="ln"> 155</span>        <span class="hljs-string">&quot;sagefs.threadpool.thread_count&quot;</span>,
<a id="L156"></a><span class="ln"> 156</span>        (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> int64 <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">ThreadPool</span>.<span class="hljs-title">ThreadCount</span>),
<a id="L157"></a><span class="ln"> 157</span>        description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;ThreadPool active thread count&quot;</span>)
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-keyword">let</span> elmDispatchCount <span class="hljs-symbol">=</span>
<a id="L159"></a><span class="ln"> 159</span>      testCycleMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.elmloop.dispatch_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total Elm dispatch calls&quot;</span>)
<a id="L160"></a><span class="ln"> 160</span>    <span class="hljs-keyword">let</span> elmloopErrors <span class="hljs-symbol">=</span>
<a id="L161"></a><span class="ln"> 161</span>      testCycleMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.elmloop.errors_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total errors in Elm loop phases&quot;</span>)
<a id="L162"></a><span class="ln"> 162</span>    <span class="hljs-keyword">let</span> testResultBatchSize <span class="hljs-symbol">=</span>
<a id="L163"></a><span class="ln"> 163</span>      testCycleMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.live_testing.result_batch_size&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Number of results per TestResultsBatch dispatch&quot;</span>)
<a id="L164"></a><span class="ln"> 164</span>    <span class="hljs-keyword">let</span> testExecutionActiveCount <span class="hljs-symbol">=</span>
<a id="L165"></a><span class="ln"> 165</span>      testCycleMeter.<span class="hljs-title">CreateUpDownCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.live_testing.active_executions&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Currently executing test runs&quot;</span>)
<a id="L166"></a><span class="ln"> 166</span>  
<a id="L167"></a><span class="ln"> 167</span>    <span class="hljs-comment">// Eval actor queue diagnostics (Level 1)</span>
<a id="L168"></a><span class="ln"> 168</span>    <span class="hljs-keyword">let</span> evalQueueWaitMs <span class="hljs-symbol">=</span>
<a id="L169"></a><span class="ln"> 169</span>      mcpMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(
<a id="L170"></a><span class="ln"> 170</span>        <span class="hljs-string">&quot;sagefs.evalactor.queue_wait_ms&quot;</span>, unit <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;ms&quot;</span>,
<a id="L171"></a><span class="ln"> 171</span>        description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Time eval requests wait in the actor queue before processing starts&quot;</span>)
<a id="L172"></a><span class="ln"> 172</span>    <span class="hljs-keyword">let</span> evalQueueDepth <span class="hljs-symbol">=</span>
<a id="L173"></a><span class="ln"> 173</span>      mcpMeter.<span class="hljs-title">CreateUpDownCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(
<a id="L174"></a><span class="ln"> 174</span>        <span class="hljs-string">&quot;sagefs.evalactor.queue_depth&quot;</span>,
<a id="L175"></a><span class="ln"> 175</span>        description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Current eval actor queue depth&quot;</span>)
<a id="L176"></a><span class="ln"> 176</span>    <span class="hljs-keyword">let</span> evalCategoryCount <span class="hljs-symbol">=</span>
<a id="L177"></a><span class="ln"> 177</span>      mcpMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(
<a id="L178"></a><span class="ln"> 178</span>        <span class="hljs-string">&quot;sagefs.evalactor.eval_by_category_total&quot;</span>,
<a id="L179"></a><span class="ln"> 179</span>        description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Eval requests by category (repl/test/hotreload/warmup/check/completion)&quot;</span>)
<a id="L180"></a><span class="ln"> 180</span>  
<a id="L181"></a><span class="ln"> 181</span>    <span class="hljs-comment">// P2: DevReload connected clients</span>
<a id="L182"></a><span class="ln"> 182</span>    <span class="hljs-keyword">let</span> devReloadConnectedClients <span class="hljs-symbol">=</span>
<a id="L183"></a><span class="ln"> 183</span>      mcpMeter.<span class="hljs-title">CreateUpDownCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.devreload.connected_clients&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Currently connected SSE reload clients&quot;</span>)
<a id="L184"></a><span class="ln"> 184</span>  
<a id="L185"></a><span class="ln"> 185</span>    <span class="hljs-comment">// Binary cache persistence</span>
<a id="L186"></a><span class="ln"> 186</span>    <span class="hljs-keyword">let</span> cacheSaveCount <span class="hljs-symbol">=</span>
<a id="L187"></a><span class="ln"> 187</span>      sessionMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.cache.periodic_saves_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total periodic test cache saves&quot;</span>)
<a id="L188"></a><span class="ln"> 188</span>    <span class="hljs-keyword">let</span> cacheSaveMs <span class="hljs-symbol">=</span>
<a id="L189"></a><span class="ln"> 189</span>      sessionMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.cache.save_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Periodic test cache save duration&quot;</span>)
<a id="L190"></a><span class="ln"> 190</span>  
<a id="L191"></a><span class="ln"> 191</span>    <span class="hljs-comment">// P2: RED metric gaps — MCP tool duration</span>
<a id="L192"></a><span class="ln"> 192</span>    <span class="hljs-keyword">let</span> mcpToolDurationMs <span class="hljs-symbol">=</span>
<a id="L193"></a><span class="ln"> 193</span>      mcpMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.mcp.tool_duration_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;MCP tool invocation duration&quot;</span>)
<a id="L194"></a><span class="ln"> 194</span>  
<a id="L195"></a><span class="ln"> 195</span>    <span class="hljs-comment">// P2: RED metric gaps — Worker proxy</span>
<a id="L196"></a><span class="ln"> 196</span>    <span class="hljs-keyword">let</span> workerRequestDurationMs <span class="hljs-symbol">=</span>
<a id="L197"></a><span class="ln"> 197</span>      sessionMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.worker.request_duration_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;Daemon→worker proxy request duration&quot;</span>)
<a id="L198"></a><span class="ln"> 198</span>    <span class="hljs-keyword">let</span> workerRequestErrors <span class="hljs-symbol">=</span>
<a id="L199"></a><span class="ln"> 199</span>      sessionMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.worker.request_errors_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total daemon→worker proxy request errors&quot;</span>)
<a id="L200"></a><span class="ln"> 200</span>  
<a id="L201"></a><span class="ln"> 201</span>    <span class="hljs-comment">// P2: RED metric gaps — SSE</span>
<a id="L202"></a><span class="ln"> 202</span>    <span class="hljs-keyword">let</span> sseWriteErrors <span class="hljs-symbol">=</span>
<a id="L203"></a><span class="ln"> 203</span>      mcpMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.sse.write_errors_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total SSE write errors&quot;</span>)
<a id="L204"></a><span class="ln"> 204</span>    <span class="hljs-keyword">let</span> sseEventsDropped <span class="hljs-symbol">=</span>
<a id="L205"></a><span class="ln"> 205</span>      mcpMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.sse.events_dropped_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total SSE events dropped due to full buffer&quot;</span>)
<a id="L206"></a><span class="ln"> 206</span>    <span class="hljs-keyword">let</span> sseConnectionDurationMs <span class="hljs-symbol">=</span>
<a id="L207"></a><span class="ln"> 207</span>      mcpMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.sse.connection_duration_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;SSE connection lifetime duration&quot;</span>)
<a id="L208"></a><span class="ln"> 208</span>    <span class="hljs-keyword">let</span> sseFrameBytes <span class="hljs-symbol">=</span>
<a id="L209"></a><span class="ln"> 209</span>      mcpMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.sse.frame_bytes&quot;</span>, <span class="hljs-string">&quot;B&quot;</span>, <span class="hljs-string">&quot;SSE frame size in bytes&quot;</span>)
<a id="L210"></a><span class="ln"> 210</span>  
<a id="L211"></a><span class="ln"> 211</span>    <span class="hljs-comment">// P2: RED metric gaps — FSI eval</span>
<a id="L212"></a><span class="ln"> 212</span>    <span class="hljs-keyword">let</span> fsiEvalDurationMs <span class="hljs-symbol">=</span>
<a id="L213"></a><span class="ln"> 213</span>      mcpMeter.<span class="hljs-title">CreateHistogram</span><span class="hljs-symbol">&lt;</span>float<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.fsi.eval_duration_ms&quot;</span>, <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-string">&quot;FSI eval duration&quot;</span>)
<a id="L214"></a><span class="ln"> 214</span>    <span class="hljs-keyword">let</span> fsiEvalErrors <span class="hljs-symbol">=</span>
<a id="L215"></a><span class="ln"> 215</span>      mcpMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(<span class="hljs-string">&quot;sagefs.fsi.eval_errors_total&quot;</span>, description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Total FSI eval errors&quot;</span>)
<a id="L216"></a><span class="ln"> 216</span>  
<a id="L217"></a><span class="ln"> 217</span>    <span class="hljs-comment">// P0: Actor loop resilience counters</span>
<a id="L218"></a><span class="ln"> 218</span>    <span class="hljs-keyword">let</span> actorErrors <span class="hljs-symbol">=</span>
<a id="L219"></a><span class="ln"> 219</span>      sessionMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(
<a id="L220"></a><span class="ln"> 220</span>        <span class="hljs-string">&quot;sagefs.actor.errors_total&quot;</span>,
<a id="L221"></a><span class="ln"> 221</span>        description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Unhandled exceptions caught by ResilientActor wrapLoop&quot;</span>)
<a id="L222"></a><span class="ln"> 222</span>    <span class="hljs-keyword">let</span> fireAndForgetErrors <span class="hljs-symbol">=</span>
<a id="L223"></a><span class="ln"> 223</span>      sessionMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(
<a id="L224"></a><span class="ln"> 224</span>        <span class="hljs-string">&quot;sagefs.fire_and_forget.errors_total&quot;</span>,
<a id="L225"></a><span class="ln"> 225</span>        description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Unhandled exceptions caught by SafeFireAndForget&quot;</span>)
<a id="L226"></a><span class="ln"> 226</span>  
<a id="L227"></a><span class="ln"> 227</span>    <span class="hljs-comment">// P5: Background task error visibility (periodic saves, health checks)</span>
<a id="L228"></a><span class="ln"> 228</span>    <span class="hljs-keyword">let</span> periodicTaskErrors <span class="hljs-symbol">=</span>
<a id="L229"></a><span class="ln"> 229</span>      sessionMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(
<a id="L230"></a><span class="ln"> 230</span>        <span class="hljs-string">&quot;sagefs.daemon.periodic_task_errors_total&quot;</span>,
<a id="L231"></a><span class="ln"> 231</span>        description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Errors in periodic background tasks (cache_save, manifest_save)&quot;</span>)
<a id="L232"></a><span class="ln"> 232</span>  
<a id="L233"></a><span class="ln"> 233</span>    <span class="hljs-comment">// P5: GC/memory observable gauges (zero per-event cost)</span>
<a id="L234"></a><span class="ln"> 234</span>    <span class="hljs-keyword">let</span> gcHeapBytes <span class="hljs-symbol">=</span>
<a id="L235"></a><span class="ln"> 235</span>      sessionMeter.<span class="hljs-title">CreateObservableGauge</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(
<a id="L236"></a><span class="ln"> 236</span>        <span class="hljs-string">&quot;sagefs.gc.heap_bytes&quot;</span>,
<a id="L237"></a><span class="ln"> 237</span>        (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">GC</span>.<span class="hljs-title">GetTotalMemory</span>(<span class="hljs-literal">false</span>)),
<a id="L238"></a><span class="ln"> 238</span>        <span class="hljs-string">&quot;bytes&quot;</span>,
<a id="L239"></a><span class="ln"> 239</span>        <span class="hljs-string">&quot;GC managed heap size (approximate)&quot;</span>)
<a id="L240"></a><span class="ln"> 240</span>    <span class="hljs-keyword">let</span> gcGen2Collections <span class="hljs-symbol">=</span>
<a id="L241"></a><span class="ln"> 241</span>      sessionMeter.<span class="hljs-title">CreateObservableGauge</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(
<a id="L242"></a><span class="ln"> 242</span>        <span class="hljs-string">&quot;sagefs.gc.collections_gen2&quot;</span>,
<a id="L243"></a><span class="ln"> 243</span>        (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> int64 (<span class="hljs-title">System</span>.<span class="hljs-title">GC</span>.<span class="hljs-title">CollectionCount</span>(<span class="hljs-number">2</span>))),
<a id="L244"></a><span class="ln"> 244</span>        description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Gen2 GC collection count (cumulative)&quot;</span>)
<a id="L245"></a><span class="ln"> 245</span>  
<a id="L246"></a><span class="ln"> 246</span>    <span class="hljs-comment">// P5: Binary persistence error counters</span>
<a id="L247"></a><span class="ln"> 247</span>    <span class="hljs-keyword">let</span> persistenceSaveErrors <span class="hljs-symbol">=</span>
<a id="L248"></a><span class="ln"> 248</span>      sessionMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(
<a id="L249"></a><span class="ln"> 249</span>        <span class="hljs-string">&quot;sagefs.persistence.save_errors_total&quot;</span>,
<a id="L250"></a><span class="ln"> 250</span>        description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Binary file save failures (atomic write)&quot;</span>)
<a id="L251"></a><span class="ln"> 251</span>    <span class="hljs-keyword">let</span> persistenceCrcErrors <span class="hljs-symbol">=</span>
<a id="L252"></a><span class="ln"> 252</span>      sessionMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(
<a id="L253"></a><span class="ln"> 253</span>        <span class="hljs-string">&quot;sagefs.persistence.crc_errors_total&quot;</span>,
<a id="L254"></a><span class="ln"> 254</span>        description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;CRC validation failures on binary file reads&quot;</span>)
<a id="L255"></a><span class="ln"> 255</span>    <span class="hljs-keyword">let</span> persistenceOrphanedTmpCleanup <span class="hljs-symbol">=</span>
<a id="L256"></a><span class="ln"> 256</span>      sessionMeter.<span class="hljs-title">CreateCounter</span><span class="hljs-symbol">&lt;</span>int64<span class="hljs-symbol">&gt;</span>(
<a id="L257"></a><span class="ln"> 257</span>        <span class="hljs-string">&quot;sagefs.persistence.orphaned_tmp_cleanup_total&quot;</span>,
<a id="L258"></a><span class="ln"> 258</span>        description <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Orphaned .tmp files cleaned up at startup&quot;</span>)
<a id="L259"></a><span class="ln"> 259</span>  
<a id="L260"></a><span class="ln"> 260</span>    <span class="hljs-comment">/// SSE/long-lived paths to suppress in ASP.NET Core HTTP span instrumentation.</span>
<a id="L261"></a><span class="ln"> 261</span>    <span class="hljs-keyword">let</span> sseFilterPaths <span class="hljs-symbol">=</span>
<a id="L262"></a><span class="ln"> 262</span>      [ <span class="hljs-string">&quot;/events&quot;</span>; <span class="hljs-string">&quot;/diagnostics&quot;</span>; <span class="hljs-string">&quot;/__sagefs__/reload&quot;</span>; <span class="hljs-string">&quot;/sse&quot;</span>; <span class="hljs-string">&quot;/dashboard/stream&quot;</span>; <span class="hljs-string">&quot;/health&quot;</span> ]
<a id="L263"></a><span class="ln"> 263</span>  
<a id="L264"></a><span class="ln"> 264</span>    <span class="hljs-comment">/// Returns true if the HTTP path should be instrumented (not an SSE long-lived path).</span>
<a id="L265"></a><span class="ln"> 265</span>    <span class="hljs-keyword">let</span> shouldFilterHttpSpan (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L266"></a><span class="ln"> 266</span>      sseFilterPaths <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> path.<span class="hljs-title">StartsWith</span>(p)) <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">not</span>
<a id="L267"></a><span class="ln"> 267</span>  
<a id="L268"></a><span class="ln"> 268</span>    <span class="hljs-comment">/// W3C TraceContext traceparent header parsed into fields.</span>
<a id="L269"></a><span class="ln"> 269</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">TraceparentHeader</span> <span class="hljs-symbol">=</span> {
<a id="L270"></a><span class="ln"> 270</span>      version<span class="hljs-symbol">:</span> byte
<a id="L271"></a><span class="ln"> 271</span>      traceId<span class="hljs-symbol">:</span> string
<a id="L272"></a><span class="ln"> 272</span>      spanId<span class="hljs-symbol">:</span> string
<a id="L273"></a><span class="ln"> 273</span>      flags<span class="hljs-symbol">:</span> byte
<a id="L274"></a><span class="ln"> 274</span>    }
<a id="L275"></a><span class="ln"> 275</span>  
<a id="L276"></a><span class="ln"> 276</span>    <span class="hljs-comment">/// Format a TraceparentHeader as a W3C traceparent string: {version}-{traceId}-{spanId}-{flags}</span>
<a id="L277"></a><span class="ln"> 277</span>    <span class="hljs-keyword">let</span> formatTraceparent (h<span class="hljs-symbol">:</span> <span class="hljs-title">TraceparentHeader</span>) <span class="hljs-symbol">=</span>
<a id="L278"></a><span class="ln"> 278</span>      sprintf <span class="hljs-string">&quot;%02x-%s-%s-%02x&quot;</span> h.version h.traceId h.spanId h.flags
<a id="L279"></a><span class="ln"> 279</span>  
<a id="L280"></a><span class="ln"> 280</span>    <span class="hljs-comment">/// Parse a W3C traceparent string into a TraceparentHeader.</span>
<a id="L281"></a><span class="ln"> 281</span>    <span class="hljs-comment">/// Validates: 4 dash-separated segments, traceId=32 hex chars, spanId=16 hex chars, neither all-zero.</span>
<a id="L282"></a><span class="ln"> 282</span>    <span class="hljs-keyword">let</span> parseTraceparent (s<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TraceparentHeader</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L283"></a><span class="ln"> 283</span>      <span class="hljs-keyword">let</span> parts <span class="hljs-symbol">=</span> s.<span class="hljs-title">Split</span>(&#39;<span class="hljs-symbol">-</span>&#39;)
<a id="L284"></a><span class="ln"> 284</span>      <span class="hljs-keyword">match</span> parts.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">4</span> <span class="hljs-keyword">with</span>
<a id="L285"></a><span class="ln"> 285</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;expected at least 4 dash-separated segments&quot;</span>
<a id="L286"></a><span class="ln"> 286</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L287"></a><span class="ln"> 287</span>        <span class="hljs-keyword">let</span> ver <span class="hljs-symbol">=</span> parts.[<span class="hljs-number">0</span>]
<a id="L288"></a><span class="ln"> 288</span>        <span class="hljs-keyword">let</span> tid <span class="hljs-symbol">=</span> parts.[<span class="hljs-number">1</span>]
<a id="L289"></a><span class="ln"> 289</span>        <span class="hljs-keyword">let</span> sid <span class="hljs-symbol">=</span> parts.[<span class="hljs-number">2</span>]
<a id="L290"></a><span class="ln"> 290</span>        <span class="hljs-keyword">let</span> fl <span class="hljs-symbol">=</span> parts.[<span class="hljs-number">3</span>]
<a id="L291"></a><span class="ln"> 291</span>        <span class="hljs-keyword">match</span> tid.<span class="hljs-title">Length</span> <span class="hljs-symbol">=</span> <span class="hljs-number">32</span> <span class="hljs-keyword">with</span>
<a id="L292"></a><span class="ln"> 292</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;traceId must be 32 hex chars, got %d&quot;</span> tid.<span class="hljs-title">Length</span>)
<a id="L293"></a><span class="ln"> 293</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L294"></a><span class="ln"> 294</span>          <span class="hljs-keyword">match</span> sid.<span class="hljs-title">Length</span> <span class="hljs-symbol">=</span> <span class="hljs-number">16</span> <span class="hljs-keyword">with</span>
<a id="L295"></a><span class="ln"> 295</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;spanId must be 16 hex chars, got %d&quot;</span> sid.<span class="hljs-title">Length</span>)
<a id="L296"></a><span class="ln"> 296</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L297"></a><span class="ln"> 297</span>            <span class="hljs-keyword">match</span> tid <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">String</span>(&#39;<span class="hljs-number">0</span>&#39;, <span class="hljs-number">32</span>) <span class="hljs-keyword">with</span>
<a id="L298"></a><span class="ln"> 298</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;traceId must not be all-zero&quot;</span>
<a id="L299"></a><span class="ln"> 299</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L300"></a><span class="ln"> 300</span>              <span class="hljs-keyword">match</span> sid <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">String</span>(&#39;<span class="hljs-number">0</span>&#39;, <span class="hljs-number">16</span>) <span class="hljs-keyword">with</span>
<a id="L301"></a><span class="ln"> 301</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;spanId must not be all-zero&quot;</span>
<a id="L302"></a><span class="ln"> 302</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L303"></a><span class="ln"> 303</span>                <span class="hljs-title">Ok</span> {
<a id="L304"></a><span class="ln"> 304</span>                  version <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Convert</span>.<span class="hljs-title">ToByte</span>(ver, <span class="hljs-number">16</span>)
<a id="L305"></a><span class="ln"> 305</span>                  traceId <span class="hljs-symbol">=</span> tid
<a id="L306"></a><span class="ln"> 306</span>                  spanId <span class="hljs-symbol">=</span> sid
<a id="L307"></a><span class="ln"> 307</span>                  flags <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Convert</span>.<span class="hljs-title">ToByte</span>(fl, <span class="hljs-number">16</span>)
<a id="L308"></a><span class="ln"> 308</span>                }
<a id="L309"></a><span class="ln"> 309</span>  
<a id="L310"></a><span class="ln"> 310</span>    <span class="hljs-comment">/// Env vars to propagate to worker processes for OTel.</span>
<a id="L311"></a><span class="ln"> 311</span>    <span class="hljs-comment">/// Always includes service name; includes OTLP endpoint/protocol only if configured.</span>
<a id="L312"></a><span class="ln"> 312</span>    <span class="hljs-comment">/// Propagates current W3C TraceContext as TRACEPARENT so worker spans link to daemon traces.</span>
<a id="L313"></a><span class="ln"> 313</span>    <span class="hljs-keyword">let</span> workerOtelEnvVars (sessionId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string) list <span class="hljs-symbol">=</span>
<a id="L314"></a><span class="ln"> 314</span>      <span class="hljs-keyword">let</span> base&#39; <span class="hljs-symbol">=</span> [ <span class="hljs-string">&quot;OTEL_SERVICE_NAME&quot;</span>, sprintf <span class="hljs-string">&quot;sagefs-worker-%s&quot;</span> sessionId ]
<a id="L315"></a><span class="ln"> 315</span>      <span class="hljs-keyword">let</span> endpoint <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span>(<span class="hljs-string">&quot;OTEL_EXPORTER_OTLP_ENDPOINT&quot;</span>)
<a id="L316"></a><span class="ln"> 316</span>      <span class="hljs-keyword">let</span> protocol <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span>(<span class="hljs-string">&quot;OTEL_EXPORTER_OTLP_PROTOCOL&quot;</span>)
<a id="L317"></a><span class="ln"> 317</span>      <span class="hljs-keyword">let</span> extras <span class="hljs-symbol">=</span>
<a id="L318"></a><span class="ln"> 318</span>        [ <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> endpoint <span class="hljs-keyword">with</span>
<a id="L319"></a><span class="ln"> 319</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;OTEL_EXPORTER_OTLP_ENDPOINT&quot;</span>, endpoint
<a id="L320"></a><span class="ln"> 320</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L321"></a><span class="ln"> 321</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> protocol <span class="hljs-keyword">with</span>
<a id="L322"></a><span class="ln"> 322</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;OTEL_EXPORTER_OTLP_PROTOCOL&quot;</span>, protocol
<a id="L323"></a><span class="ln"> 323</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L324"></a><span class="ln"> 324</span>          <span class="hljs-comment">// W3C TraceContext: propagate current Activity as TRACEPARENT</span>
<a id="L325"></a><span class="ln"> 325</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">Current</span> <span class="hljs-keyword">with</span>
<a id="L326"></a><span class="ln"> 326</span>          <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L327"></a><span class="ln"> 327</span>          <span class="hljs-symbol">|</span> a <span class="hljs-symbol">-&gt;</span>
<a id="L328"></a><span class="ln"> 328</span>            <span class="hljs-keyword">let</span> header <span class="hljs-symbol">=</span> {
<a id="L329"></a><span class="ln"> 329</span>              version <span class="hljs-symbol">=</span> <span class="hljs-number">0uy</span>
<a id="L330"></a><span class="ln"> 330</span>              traceId <span class="hljs-symbol">=</span> a.<span class="hljs-title">TraceId</span>.<span class="hljs-title">ToHexString</span>()
<a id="L331"></a><span class="ln"> 331</span>              spanId <span class="hljs-symbol">=</span> a.<span class="hljs-title">SpanId</span>.<span class="hljs-title">ToHexString</span>()
<a id="L332"></a><span class="ln"> 332</span>              flags <span class="hljs-symbol">=</span> byte a.<span class="hljs-title">ActivityTraceFlags</span>
<a id="L333"></a><span class="ln"> 333</span>            }
<a id="L334"></a><span class="ln"> 334</span>            <span class="hljs-string">&quot;TRACEPARENT&quot;</span>, formatTraceparent header ]
<a id="L335"></a><span class="ln"> 335</span>      base&#39; <span class="hljs-symbol">@</span> extras
<a id="L336"></a><span class="ln"> 336</span>  
<a id="L337"></a><span class="ln"> 337</span>    <span class="hljs-comment">/// All ActivitySource names for OTel registration in McpServer.</span>
<a id="L338"></a><span class="ln"> 338</span>    <span class="hljs-keyword">let</span> allSources <span class="hljs-symbol">=</span>
<a id="L339"></a><span class="ln"> 339</span>      [ <span class="hljs-string">&quot;SageFs.SessionManager&quot;</span>
<a id="L340"></a><span class="ln"> 340</span>        <span class="hljs-string">&quot;SageFs.TestCycle&quot;</span>
<a id="L341"></a><span class="ln"> 341</span>        <span class="hljs-string">&quot;SageFs.LiveTesting&quot;</span>
<a id="L342"></a><span class="ln"> 342</span>        <span class="hljs-string">&quot;SageFs.ElmLoop&quot;</span>
<a id="L343"></a><span class="ln"> 343</span>        <span class="hljs-string">&quot;SageFs.Mcp&quot;</span>
<a id="L344"></a><span class="ln"> 344</span>        <span class="hljs-string">&quot;SageFs.Daemon&quot;</span> ]
<a id="L345"></a><span class="ln"> 345</span>  
<a id="L346"></a><span class="ln"> 346</span>    <span class="hljs-comment">/// All Meter names for OTel registration in McpServer.</span>
<a id="L347"></a><span class="ln"> 347</span>    <span class="hljs-keyword">let</span> allMeters <span class="hljs-symbol">=</span>
<a id="L348"></a><span class="ln"> 348</span>      [ <span class="hljs-string">&quot;SageFs.SessionManager&quot;</span>
<a id="L349"></a><span class="ln"> 349</span>        <span class="hljs-string">&quot;SageFs.TestCycle&quot;</span>
<a id="L350"></a><span class="ln"> 350</span>        <span class="hljs-string">&quot;SageFs.LiveTesting&quot;</span>
<a id="L351"></a><span class="ln"> 351</span>        <span class="hljs-string">&quot;SageFs.Mcp&quot;</span> ]
<a id="L352"></a><span class="ln"> 352</span>  
<a id="L353"></a><span class="ln"> 353</span>    <span class="hljs-comment">/// Start an Activity with initial tags. Returns null when no listener attached.</span>
<a id="L354"></a><span class="ln"> 354</span>    <span class="hljs-keyword">let</span> startSpan (source<span class="hljs-symbol">:</span> <span class="hljs-title">ActivitySource</span>) (name<span class="hljs-symbol">:</span> string) (tags<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> obj) list) <span class="hljs-symbol">=</span>
<a id="L355"></a><span class="ln"> 355</span>      <span class="hljs-keyword">let</span> activity <span class="hljs-symbol">=</span> source.<span class="hljs-title">StartActivity</span>(name)
<a id="L356"></a><span class="ln"> 356</span>      <span class="hljs-keyword">match</span> isNull activity <span class="hljs-keyword">with</span>
<a id="L357"></a><span class="ln"> 357</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L358"></a><span class="ln"> 358</span>        <span class="hljs-keyword">for</span> (k, v) <span class="hljs-keyword">in</span> tags <span class="hljs-keyword">do</span>
<a id="L359"></a><span class="ln"> 359</span>          activity.<span class="hljs-title">SetTag</span>(k, v) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L360"></a><span class="ln"> 360</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L361"></a><span class="ln"> 361</span>      activity
<a id="L362"></a><span class="ln"> 362</span>  
<a id="L363"></a><span class="ln"> 363</span>    <span class="hljs-comment">/// Start an Activity with a specific ActivityKind and initial tags.</span>
<a id="L364"></a><span class="ln"> 364</span>    <span class="hljs-keyword">let</span> startSpanWithKind (source<span class="hljs-symbol">:</span> <span class="hljs-title">ActivitySource</span>) (name<span class="hljs-symbol">:</span> string) (kind<span class="hljs-symbol">:</span> <span class="hljs-title">ActivityKind</span>) (tags<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> obj) list) <span class="hljs-symbol">=</span>
<a id="L365"></a><span class="ln"> 365</span>      <span class="hljs-keyword">let</span> activity <span class="hljs-symbol">=</span> source.<span class="hljs-title">StartActivity</span>(name, kind)
<a id="L366"></a><span class="ln"> 366</span>      <span class="hljs-keyword">match</span> isNull activity <span class="hljs-keyword">with</span>
<a id="L367"></a><span class="ln"> 367</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L368"></a><span class="ln"> 368</span>        <span class="hljs-keyword">for</span> (k, v) <span class="hljs-keyword">in</span> tags <span class="hljs-keyword">do</span>
<a id="L369"></a><span class="ln"> 369</span>          activity.<span class="hljs-title">SetTag</span>(k, v) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L370"></a><span class="ln"> 370</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L371"></a><span class="ln"> 371</span>      activity
<a id="L372"></a><span class="ln"> 372</span>  
<a id="L373"></a><span class="ln"> 373</span>    <span class="hljs-comment">/// Add tags to an activity that is still open. A null activity (nobody is listening) takes none.</span>
<a id="L374"></a><span class="ln"> 374</span>    <span class="hljs-keyword">let</span> tagSpan (activity<span class="hljs-symbol">:</span> <span class="hljs-title">Activity</span>) (tags<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> obj) list) <span class="hljs-symbol">=</span>
<a id="L375"></a><span class="ln"> 375</span>      <span class="hljs-keyword">match</span> isNull activity <span class="hljs-keyword">with</span>
<a id="L376"></a><span class="ln"> 376</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L377"></a><span class="ln"> 377</span>        <span class="hljs-keyword">for</span> (k, v) <span class="hljs-keyword">in</span> tags <span class="hljs-keyword">do</span>
<a id="L378"></a><span class="ln"> 378</span>          activity.<span class="hljs-title">SetTag</span>(k, v) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L379"></a><span class="ln"> 379</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L380"></a><span class="ln"> 380</span>  
<a id="L381"></a><span class="ln"> 381</span>    <span class="hljs-comment">/// Stop an activity with success status.</span>
<a id="L382"></a><span class="ln"> 382</span>    <span class="hljs-keyword">let</span> succeedSpan (activity<span class="hljs-symbol">:</span> <span class="hljs-title">Activity</span>) <span class="hljs-symbol">=</span>
<a id="L383"></a><span class="ln"> 383</span>      <span class="hljs-keyword">match</span> isNull activity <span class="hljs-keyword">with</span>
<a id="L384"></a><span class="ln"> 384</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L385"></a><span class="ln"> 385</span>        activity.<span class="hljs-title">Stop</span>()
<a id="L386"></a><span class="ln"> 386</span>        activity.<span class="hljs-title">Dispose</span>()
<a id="L387"></a><span class="ln"> 387</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L388"></a><span class="ln"> 388</span>  
<a id="L389"></a><span class="ln"> 389</span>    <span class="hljs-comment">/// Stop an activity with error status and message.</span>
<a id="L390"></a><span class="ln"> 390</span>    <span class="hljs-keyword">let</span> failSpan (activity<span class="hljs-symbol">:</span> <span class="hljs-title">Activity</span>) (message<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L391"></a><span class="ln"> 391</span>      <span class="hljs-keyword">match</span> isNull activity <span class="hljs-keyword">with</span>
<a id="L392"></a><span class="ln"> 392</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L393"></a><span class="ln"> 393</span>        activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;error&quot;</span>, <span class="hljs-literal">true</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L394"></a><span class="ln"> 394</span>        activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;error.message&quot;</span>, message) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L395"></a><span class="ln"> 395</span>        activity.<span class="hljs-title">SetStatus</span>(<span class="hljs-title">ActivityStatusCode</span>.<span class="hljs-title">Error</span>, message) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L396"></a><span class="ln"> 396</span>        activity.<span class="hljs-title">Stop</span>()
<a id="L397"></a><span class="ln"> 397</span>        activity.<span class="hljs-title">Dispose</span>()
<a id="L398"></a><span class="ln"> 398</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L399"></a><span class="ln"> 399</span>  
<a id="L400"></a><span class="ln"> 400</span>    <span class="hljs-comment">/// Wrap a synchronous operation with Activity tracing.</span>
<a id="L401"></a><span class="ln"> 401</span>    <span class="hljs-comment">/// Tags are set on the activity before it is stopped.</span>
<a id="L402"></a><span class="ln"> 402</span>    <span class="hljs-comment">/// Uses explicit Stop/Dispose for reliable ActivityStopped callbacks.</span>
<a id="L403"></a><span class="ln"> 403</span>    <span class="hljs-keyword">let</span> traced (source<span class="hljs-symbol">:</span> <span class="hljs-title">ActivitySource</span>) (name<span class="hljs-symbol">:</span> string) (tags<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> obj) list) (f<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> &#39;a) <span class="hljs-symbol">=</span>
<a id="L404"></a><span class="ln"> 404</span>      <span class="hljs-keyword">let</span> sw <span class="hljs-symbol">=</span> <span class="hljs-title">Stopwatch</span>.<span class="hljs-title">StartNew</span>()
<a id="L405"></a><span class="ln"> 405</span>      <span class="hljs-keyword">let</span> activity <span class="hljs-symbol">=</span> source.<span class="hljs-title">StartActivity</span>(name)
<a id="L406"></a><span class="ln"> 406</span>      <span class="hljs-keyword">try</span>
<a id="L407"></a><span class="ln"> 407</span>        <span class="hljs-keyword">let</span> result <span class="hljs-symbol">=</span> f ()
<a id="L408"></a><span class="ln"> 408</span>        sw.<span class="hljs-title">Stop</span>()
<a id="L409"></a><span class="ln"> 409</span>        <span class="hljs-keyword">match</span> isNull activity <span class="hljs-keyword">with</span>
<a id="L410"></a><span class="ln"> 410</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L411"></a><span class="ln"> 411</span>          <span class="hljs-keyword">for</span> (k, v) <span class="hljs-keyword">in</span> tags <span class="hljs-keyword">do</span>
<a id="L412"></a><span class="ln"> 412</span>            activity.<span class="hljs-title">SetTag</span>(k, v) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L413"></a><span class="ln"> 413</span>          activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;duration_ms&quot;</span>, sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L414"></a><span class="ln"> 414</span>          activity.<span class="hljs-title">Stop</span>()
<a id="L415"></a><span class="ln"> 415</span>          activity.<span class="hljs-title">Dispose</span>()
<a id="L416"></a><span class="ln"> 416</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L417"></a><span class="ln"> 417</span>        result
<a id="L418"></a><span class="ln"> 418</span>      <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L419"></a><span class="ln"> 419</span>        sw.<span class="hljs-title">Stop</span>()
<a id="L420"></a><span class="ln"> 420</span>        <span class="hljs-keyword">match</span> isNull activity <span class="hljs-keyword">with</span>
<a id="L421"></a><span class="ln"> 421</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L422"></a><span class="ln"> 422</span>          activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;error&quot;</span>, <span class="hljs-literal">true</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L423"></a><span class="ln"> 423</span>          activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;error.type&quot;</span>, ex.<span class="hljs-title">GetType</span>().<span class="hljs-title">Name</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L424"></a><span class="ln"> 424</span>          activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;error.message&quot;</span>, ex.<span class="hljs-title">Message</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L425"></a><span class="ln"> 425</span>          activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;duration_ms&quot;</span>, sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L426"></a><span class="ln"> 426</span>          activity.<span class="hljs-title">SetStatus</span>(<span class="hljs-title">ActivityStatusCode</span>.<span class="hljs-title">Error</span>, ex.<span class="hljs-title">Message</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L427"></a><span class="ln"> 427</span>          activity.<span class="hljs-title">Stop</span>()
<a id="L428"></a><span class="ln"> 428</span>          activity.<span class="hljs-title">Dispose</span>()
<a id="L429"></a><span class="ln"> 429</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L430"></a><span class="ln"> 430</span>        raise ex
<a id="L431"></a><span class="ln"> 431</span>  
<a id="L432"></a><span class="ln"> 432</span>    <span class="hljs-comment">/// Wrap an async operation with Activity tracing.</span>
<a id="L433"></a><span class="ln"> 433</span>    <span class="hljs-keyword">let</span> tracedAsync (source<span class="hljs-symbol">:</span> <span class="hljs-title">ActivitySource</span>) (name<span class="hljs-symbol">:</span> string) (tags<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> obj) list) (f<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>&#39;a<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">=</span>
<a id="L434"></a><span class="ln"> 434</span>      async {
<a id="L435"></a><span class="ln"> 435</span>        <span class="hljs-keyword">let</span> sw <span class="hljs-symbol">=</span> <span class="hljs-title">Stopwatch</span>.<span class="hljs-title">StartNew</span>()
<a id="L436"></a><span class="ln"> 436</span>        <span class="hljs-keyword">let</span> activity <span class="hljs-symbol">=</span> source.<span class="hljs-title">StartActivity</span>(name)
<a id="L437"></a><span class="ln"> 437</span>        <span class="hljs-keyword">try</span>
<a id="L438"></a><span class="ln"> 438</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> f ()
<a id="L439"></a><span class="ln"> 439</span>          sw.<span class="hljs-title">Stop</span>()
<a id="L440"></a><span class="ln"> 440</span>          <span class="hljs-keyword">match</span> isNull activity <span class="hljs-keyword">with</span>
<a id="L441"></a><span class="ln"> 441</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L442"></a><span class="ln"> 442</span>            <span class="hljs-keyword">for</span> (k, v) <span class="hljs-keyword">in</span> tags <span class="hljs-keyword">do</span>
<a id="L443"></a><span class="ln"> 443</span>              activity.<span class="hljs-title">SetTag</span>(k, v) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L444"></a><span class="ln"> 444</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;duration_ms&quot;</span>, sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L445"></a><span class="ln"> 445</span>            activity.<span class="hljs-title">Stop</span>()
<a id="L446"></a><span class="ln"> 446</span>            activity.<span class="hljs-title">Dispose</span>()
<a id="L447"></a><span class="ln"> 447</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L448"></a><span class="ln"> 448</span>          <span class="hljs-keyword">return</span> result
<a id="L449"></a><span class="ln"> 449</span>        <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L450"></a><span class="ln"> 450</span>          sw.<span class="hljs-title">Stop</span>()
<a id="L451"></a><span class="ln"> 451</span>          <span class="hljs-keyword">match</span> isNull activity <span class="hljs-keyword">with</span>
<a id="L452"></a><span class="ln"> 452</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L453"></a><span class="ln"> 453</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;error&quot;</span>, <span class="hljs-literal">true</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L454"></a><span class="ln"> 454</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;error.type&quot;</span>, ex.<span class="hljs-title">GetType</span>().<span class="hljs-title">Name</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L455"></a><span class="ln"> 455</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;error.message&quot;</span>, ex.<span class="hljs-title">Message</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L456"></a><span class="ln"> 456</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;duration_ms&quot;</span>, sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L457"></a><span class="ln"> 457</span>            activity.<span class="hljs-title">SetStatus</span>(<span class="hljs-title">ActivityStatusCode</span>.<span class="hljs-title">Error</span>, ex.<span class="hljs-title">Message</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L458"></a><span class="ln"> 458</span>            activity.<span class="hljs-title">Stop</span>()
<a id="L459"></a><span class="ln"> 459</span>            activity.<span class="hljs-title">Dispose</span>()
<a id="L460"></a><span class="ln"> 460</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L461"></a><span class="ln"> 461</span>          <span class="hljs-keyword">return</span> raise ex
<a id="L462"></a><span class="ln"> 462</span>      }
<a id="L463"></a><span class="ln"> 463</span>  
<a id="L464"></a><span class="ln"> 464</span>    <span class="hljs-comment">/// Wrap an MCP tool invocation with tracing, RPC semantic conventions, and counting.</span>
<a id="L465"></a><span class="ln"> 465</span>    <span class="hljs-keyword">let</span> tracedMcpTool (toolName<span class="hljs-symbol">:</span> string) (agentName<span class="hljs-symbol">:</span> string) (f<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L466"></a><span class="ln"> 466</span>      task {
<a id="L467"></a><span class="ln"> 467</span>        mcpToolInvocations.<span class="hljs-title">Add</span>(<span class="hljs-number">1L</span>)
<a id="L468"></a><span class="ln"> 468</span>        <span class="hljs-keyword">let</span> sw <span class="hljs-symbol">=</span> <span class="hljs-title">Stopwatch</span>.<span class="hljs-title">StartNew</span>()
<a id="L469"></a><span class="ln"> 469</span>        <span class="hljs-keyword">let</span> activity <span class="hljs-symbol">=</span> mcpSource.<span class="hljs-title">StartActivity</span>(<span class="hljs-string">&quot;mcp.tool.invoke&quot;</span>, <span class="hljs-title">ActivityKind</span>.<span class="hljs-title">Server</span>)
<a id="L470"></a><span class="ln"> 470</span>        <span class="hljs-keyword">try</span>
<a id="L471"></a><span class="ln"> 471</span>          <span class="hljs-keyword">match</span> isNull activity <span class="hljs-keyword">with</span>
<a id="L472"></a><span class="ln"> 472</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L473"></a><span class="ln"> 473</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;mcp.tool.name&quot;</span>, toolName) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L474"></a><span class="ln"> 474</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;mcp.agent.name&quot;</span>, agentName) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L475"></a><span class="ln"> 475</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;rpc.system&quot;</span>, <span class="hljs-string">&quot;mcp&quot;</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L476"></a><span class="ln"> 476</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;rpc.service&quot;</span>, <span class="hljs-string">&quot;sagefs&quot;</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L477"></a><span class="ln"> 477</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;rpc.method&quot;</span>, toolName) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L478"></a><span class="ln"> 478</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L479"></a><span class="ln"> 479</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> f ()
<a id="L480"></a><span class="ln"> 480</span>          sw.<span class="hljs-title">Stop</span>()
<a id="L481"></a><span class="ln"> 481</span>          <span class="hljs-keyword">let</span> tag <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">KeyValuePair</span>(<span class="hljs-string">&quot;mcp.tool.name&quot;</span>, box toolName)
<a id="L482"></a><span class="ln"> 482</span>          mcpToolSuccesses.<span class="hljs-title">Add</span>(<span class="hljs-number">1L</span>, tag)
<a id="L483"></a><span class="ln"> 483</span>          mcpToolDurationMs.<span class="hljs-title">Record</span>(sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>, tag)
<a id="L484"></a><span class="ln"> 484</span>          <span class="hljs-keyword">match</span> isNull activity <span class="hljs-keyword">with</span>
<a id="L485"></a><span class="ln"> 485</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L486"></a><span class="ln"> 486</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;duration_ms&quot;</span>, sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L487"></a><span class="ln"> 487</span>            activity.<span class="hljs-title">Stop</span>()
<a id="L488"></a><span class="ln"> 488</span>            activity.<span class="hljs-title">Dispose</span>()
<a id="L489"></a><span class="ln"> 489</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L490"></a><span class="ln"> 490</span>          <span class="hljs-keyword">return</span> result
<a id="L491"></a><span class="ln"> 491</span>        <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L492"></a><span class="ln"> 492</span>          sw.<span class="hljs-title">Stop</span>()
<a id="L493"></a><span class="ln"> 493</span>          <span class="hljs-keyword">let</span> tag <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">KeyValuePair</span>(<span class="hljs-string">&quot;mcp.tool.name&quot;</span>, box toolName)
<a id="L494"></a><span class="ln"> 494</span>          mcpToolFailures.<span class="hljs-title">Add</span>(<span class="hljs-number">1L</span>, tag)
<a id="L495"></a><span class="ln"> 495</span>          mcpToolDurationMs.<span class="hljs-title">Record</span>(sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>, tag)
<a id="L496"></a><span class="ln"> 496</span>          <span class="hljs-keyword">match</span> isNull activity <span class="hljs-keyword">with</span>
<a id="L497"></a><span class="ln"> 497</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L498"></a><span class="ln"> 498</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;error&quot;</span>, <span class="hljs-literal">true</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L499"></a><span class="ln"> 499</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;error.message&quot;</span>, ex.<span class="hljs-title">Message</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L500"></a><span class="ln"> 500</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;duration_ms&quot;</span>, sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L501"></a><span class="ln"> 501</span>            activity.<span class="hljs-title">SetStatus</span>(<span class="hljs-title">ActivityStatusCode</span>.<span class="hljs-title">Error</span>, ex.<span class="hljs-title">Message</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L502"></a><span class="ln"> 502</span>            activity.<span class="hljs-title">Stop</span>()
<a id="L503"></a><span class="ln"> 503</span>            activity.<span class="hljs-title">Dispose</span>()
<a id="L504"></a><span class="ln"> 504</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L505"></a><span class="ln"> 505</span>          <span class="hljs-keyword">return</span> raise ex
<a id="L506"></a><span class="ln"> 506</span>      }
<a id="L507"></a><span class="ln"> 507</span>  
<a id="L508"></a><span class="ln"> 508</span>    <span class="hljs-comment">/// Category of eval request for queue diagnostics.</span>
<a id="L509"></a><span class="ln"> 509</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">EvalCategory</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Repl</span> <span class="hljs-symbol">|</span> <span class="hljs-title">Test</span> <span class="hljs-symbol">|</span> <span class="hljs-title">HotReload</span> <span class="hljs-symbol">|</span> <span class="hljs-title">Warmup</span> <span class="hljs-symbol">|</span> <span class="hljs-title">Check</span> <span class="hljs-symbol">|</span> <span class="hljs-title">Completion</span>
<a id="L510"></a><span class="ln"> 510</span>  
<a id="L511"></a><span class="ln"> 511</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">EvalCategory</span> <span class="hljs-symbol">=</span>
<a id="L512"></a><span class="ln"> 512</span>      <span class="hljs-keyword">let</span> label <span class="hljs-symbol">=</span> <span class="hljs-keyword">function</span>
<a id="L513"></a><span class="ln"> 513</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Repl</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;repl&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-title">Test</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;test&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-title">HotReload</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;hotreload&quot;</span>
<a id="L514"></a><span class="ln"> 514</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Warmup</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;warmup&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-title">Check</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;check&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-title">Completion</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;completion&quot;</span>
<a id="L515"></a><span class="ln"> 515</span>  
<a id="L516"></a><span class="ln"> 516</span>    <span class="hljs-comment">/// Wrap an actor.PostAndAsyncReply call with queue-wait measurement.</span>
<a id="L517"></a><span class="ln"> 517</span>    <span class="hljs-keyword">let</span> tracedActorPost (category<span class="hljs-symbol">:</span> <span class="hljs-title">EvalCategory</span>) (postAndReply<span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>&#39;a<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>&#39;a<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L518"></a><span class="ln"> 518</span>      async {
<a id="L519"></a><span class="ln"> 519</span>        <span class="hljs-keyword">let</span> catLabel <span class="hljs-symbol">=</span> <span class="hljs-title">EvalCategory</span>.label category
<a id="L520"></a><span class="ln"> 520</span>        <span class="hljs-keyword">let</span> tag <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">KeyValuePair</span>(<span class="hljs-string">&quot;category&quot;</span>, catLabel <span class="hljs-symbol">:&gt;</span> obj)
<a id="L521"></a><span class="ln"> 521</span>        <span class="hljs-keyword">let</span> enqueuedAt <span class="hljs-symbol">=</span> <span class="hljs-title">Stopwatch</span>.<span class="hljs-title">GetTimestamp</span>()
<a id="L522"></a><span class="ln"> 522</span>        evalQueueDepth.<span class="hljs-title">Add</span>(<span class="hljs-number">1L</span>, tag)
<a id="L523"></a><span class="ln"> 523</span>        evalCategoryCount.<span class="hljs-title">Add</span>(<span class="hljs-number">1L</span>, tag)
<a id="L524"></a><span class="ln"> 524</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> postAndReply
<a id="L525"></a><span class="ln"> 525</span>        <span class="hljs-keyword">let</span> dequeuedAt <span class="hljs-symbol">=</span> <span class="hljs-title">Stopwatch</span>.<span class="hljs-title">GetTimestamp</span>()
<a id="L526"></a><span class="ln"> 526</span>        <span class="hljs-keyword">let</span> waitMs <span class="hljs-symbol">=</span> float (dequeuedAt <span class="hljs-symbol">-</span> enqueuedAt) <span class="hljs-symbol">/</span> float <span class="hljs-title">Stopwatch</span>.<span class="hljs-title">Frequency</span> <span class="hljs-symbol">*</span> <span class="hljs-number">1000.0</span>
<a id="L527"></a><span class="ln"> 527</span>        evalQueueWaitMs.<span class="hljs-title">Record</span>(waitMs, tag)
<a id="L528"></a><span class="ln"> 528</span>        evalQueueDepth.<span class="hljs-title">Add</span>(<span class="hljs-symbol">-</span><span class="hljs-number">1L</span>, tag)
<a id="L529"></a><span class="ln"> 529</span>        <span class="hljs-keyword">return</span> result
<a id="L530"></a><span class="ln"> 530</span>      }
<a id="L531"></a><span class="ln"> 531</span>  
<a id="L532"></a><span class="ln"> 532</span>    <span class="hljs-comment">/// Who an FSI eval is for: the agent that sent it and the session it runs in.</span>
<a id="L533"></a><span class="ln"> 533</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">EvalCaller</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">AgentName</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">SessionId</span><span class="hljs-symbol">:</span> string }
<a id="L534"></a><span class="ln"> 534</span>  
<a id="L535"></a><span class="ln"> 535</span>    <span class="hljs-comment">/// Wrap an FSI eval call with tracing and counting.</span>
<a id="L536"></a><span class="ln"> 536</span>    <span class="hljs-keyword">let</span> tracedFsiEval (caller<span class="hljs-symbol">:</span> <span class="hljs-title">EvalCaller</span>) (statementCount<span class="hljs-symbol">:</span> int) (f<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L537"></a><span class="ln"> 537</span>      <span class="hljs-keyword">let</span> agentName <span class="hljs-symbol">=</span> caller.<span class="hljs-title">AgentName</span>
<a id="L538"></a><span class="ln"> 538</span>      <span class="hljs-keyword">let</span> sessionId <span class="hljs-symbol">=</span> caller.<span class="hljs-title">SessionId</span>
<a id="L539"></a><span class="ln"> 539</span>      task {
<a id="L540"></a><span class="ln"> 540</span>        fsiEvals.<span class="hljs-title">Add</span>(<span class="hljs-number">1L</span>)
<a id="L541"></a><span class="ln"> 541</span>        fsiStatements.<span class="hljs-title">Add</span>(int64 statementCount)
<a id="L542"></a><span class="ln"> 542</span>        <span class="hljs-keyword">let</span> sw <span class="hljs-symbol">=</span> <span class="hljs-title">Stopwatch</span>.<span class="hljs-title">StartNew</span>()
<a id="L543"></a><span class="ln"> 543</span>        <span class="hljs-keyword">let</span> activity <span class="hljs-symbol">=</span> mcpSource.<span class="hljs-title">StartActivity</span>(<span class="hljs-string">&quot;fsi.eval&quot;</span>, <span class="hljs-title">ActivityKind</span>.<span class="hljs-title">Server</span>)
<a id="L544"></a><span class="ln"> 544</span>        <span class="hljs-keyword">try</span>
<a id="L545"></a><span class="ln"> 545</span>          <span class="hljs-keyword">match</span> isNull activity <span class="hljs-keyword">with</span>
<a id="L546"></a><span class="ln"> 546</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L547"></a><span class="ln"> 547</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;fsi.agent.name&quot;</span>, agentName) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L548"></a><span class="ln"> 548</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;fsi.statement.count&quot;</span>, statementCount) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L549"></a><span class="ln"> 549</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;fsi.session.id&quot;</span>, sessionId) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L550"></a><span class="ln"> 550</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L551"></a><span class="ln"> 551</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> f ()
<a id="L552"></a><span class="ln"> 552</span>          sw.<span class="hljs-title">Stop</span>()
<a id="L553"></a><span class="ln"> 553</span>          fsiEvalDurationMs.<span class="hljs-title">Record</span>(sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L554"></a><span class="ln"> 554</span>          <span class="hljs-keyword">match</span> isNull activity <span class="hljs-keyword">with</span>
<a id="L555"></a><span class="ln"> 555</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L556"></a><span class="ln"> 556</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;duration_ms&quot;</span>, sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L557"></a><span class="ln"> 557</span>            activity.<span class="hljs-title">Stop</span>()
<a id="L558"></a><span class="ln"> 558</span>            activity.<span class="hljs-title">Dispose</span>()
<a id="L559"></a><span class="ln"> 559</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L560"></a><span class="ln"> 560</span>          <span class="hljs-keyword">return</span> result
<a id="L561"></a><span class="ln"> 561</span>        <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L562"></a><span class="ln"> 562</span>          sw.<span class="hljs-title">Stop</span>()
<a id="L563"></a><span class="ln"> 563</span>          fsiEvalDurationMs.<span class="hljs-title">Record</span>(sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L564"></a><span class="ln"> 564</span>          fsiEvalErrors.<span class="hljs-title">Add</span>(<span class="hljs-number">1L</span>)
<a id="L565"></a><span class="ln"> 565</span>          <span class="hljs-keyword">match</span> isNull activity <span class="hljs-keyword">with</span>
<a id="L566"></a><span class="ln"> 566</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L567"></a><span class="ln"> 567</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;error&quot;</span>, <span class="hljs-literal">true</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L568"></a><span class="ln"> 568</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;error.message&quot;</span>, ex.<span class="hljs-title">Message</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L569"></a><span class="ln"> 569</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;duration_ms&quot;</span>, sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L570"></a><span class="ln"> 570</span>            activity.<span class="hljs-title">SetStatus</span>(<span class="hljs-title">ActivityStatusCode</span>.<span class="hljs-title">Error</span>, ex.<span class="hljs-title">Message</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L571"></a><span class="ln"> 571</span>            activity.<span class="hljs-title">Stop</span>()
<a id="L572"></a><span class="ln"> 572</span>            activity.<span class="hljs-title">Dispose</span>()
<a id="L573"></a><span class="ln"> 573</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L574"></a><span class="ln"> 574</span>          <span class="hljs-keyword">return</span> raise ex
<a id="L575"></a><span class="ln"> 575</span>      }
<a id="L576"></a><span class="ln"> 576</span>  
<a id="L577"></a><span class="ln"> 577</span>    <span class="hljs-comment">/// Wrap a Task-returning operation with Activity tracing.</span>
<a id="L578"></a><span class="ln"> 578</span>    <span class="hljs-keyword">let</span> tracedTask (source<span class="hljs-symbol">:</span> <span class="hljs-title">ActivitySource</span>) (name<span class="hljs-symbol">:</span> string) (tags<span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> obj) list) (f<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>.<span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>&#39;a<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">=</span>
<a id="L579"></a><span class="ln"> 579</span>      task {
<a id="L580"></a><span class="ln"> 580</span>        <span class="hljs-keyword">let</span> sw <span class="hljs-symbol">=</span> <span class="hljs-title">Stopwatch</span>.<span class="hljs-title">StartNew</span>()
<a id="L581"></a><span class="ln"> 581</span>        <span class="hljs-keyword">let</span> activity <span class="hljs-symbol">=</span> source.<span class="hljs-title">StartActivity</span>(name)
<a id="L582"></a><span class="ln"> 582</span>        <span class="hljs-keyword">try</span>
<a id="L583"></a><span class="ln"> 583</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> result <span class="hljs-symbol">=</span> f ()
<a id="L584"></a><span class="ln"> 584</span>          sw.<span class="hljs-title">Stop</span>()
<a id="L585"></a><span class="ln"> 585</span>          <span class="hljs-keyword">match</span> isNull activity <span class="hljs-keyword">with</span>
<a id="L586"></a><span class="ln"> 586</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L587"></a><span class="ln"> 587</span>            <span class="hljs-keyword">for</span> (k, v) <span class="hljs-keyword">in</span> tags <span class="hljs-keyword">do</span>
<a id="L588"></a><span class="ln"> 588</span>              activity.<span class="hljs-title">SetTag</span>(k, v) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L589"></a><span class="ln"> 589</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;duration_ms&quot;</span>, sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L590"></a><span class="ln"> 590</span>            activity.<span class="hljs-title">Stop</span>()
<a id="L591"></a><span class="ln"> 591</span>            activity.<span class="hljs-title">Dispose</span>()
<a id="L592"></a><span class="ln"> 592</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L593"></a><span class="ln"> 593</span>          <span class="hljs-keyword">return</span> result
<a id="L594"></a><span class="ln"> 594</span>        <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L595"></a><span class="ln"> 595</span>          sw.<span class="hljs-title">Stop</span>()
<a id="L596"></a><span class="ln"> 596</span>          <span class="hljs-keyword">match</span> isNull activity <span class="hljs-keyword">with</span>
<a id="L597"></a><span class="ln"> 597</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L598"></a><span class="ln"> 598</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;error&quot;</span>, <span class="hljs-literal">true</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L599"></a><span class="ln"> 599</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;error.type&quot;</span>, ex.<span class="hljs-title">GetType</span>().<span class="hljs-title">Name</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L600"></a><span class="ln"> 600</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;error.message&quot;</span>, ex.<span class="hljs-title">Message</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L601"></a><span class="ln"> 601</span>            activity.<span class="hljs-title">SetTag</span>(<span class="hljs-string">&quot;duration_ms&quot;</span>, sw.<span class="hljs-title">Elapsed</span>.<span class="hljs-title">TotalMilliseconds</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L602"></a><span class="ln"> 602</span>            activity.<span class="hljs-title">SetStatus</span>(<span class="hljs-title">ActivityStatusCode</span>.<span class="hljs-title">Error</span>, ex.<span class="hljs-title">Message</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L603"></a><span class="ln"> 603</span>            activity.<span class="hljs-title">Stop</span>()
<a id="L604"></a><span class="ln"> 604</span>            activity.<span class="hljs-title">Dispose</span>()
<a id="L605"></a><span class="ln"> 605</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L606"></a><span class="ln"> 606</span>          <span class="hljs-keyword">return</span> raise ex
<a id="L607"></a><span class="ln"> 607</span>      }
<a id="L608"></a><span class="ln"> 608</span>  
</pre></body></html>