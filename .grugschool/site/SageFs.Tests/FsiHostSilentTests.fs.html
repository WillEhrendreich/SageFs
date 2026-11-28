<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Tests/FsiHostSilentTests.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Tests/FsiHostSilentTests.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// What the client side of the FSI host does when the host is alive and answers nothing.</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">///</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// Found by hand on 2026-11-09: with `dotnet-debug attach &lt;pid&gt;` on the host (or after the debugger was killed), a release sent to</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// the daemon never answered, because `AgentDebugContinue` waited on the host with no bound, and the session read Ready the whole</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// time. These cases drive a real FsiHostSession against a host that is only a socket and a gate: while the gate is shut the host</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// has read a request and answers nothing, as a host whose runtime is stopped does, and when it opens the host answers what it</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// had been sent, in order.</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">FsiHostSilentTests</span>
<a id="L9"></a><span class="ln">   9</span>  
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>.<span class="hljs-title">Sockets</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Flip</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FsiHost</span>.<span class="hljs-title">FsiProtocol</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FsiHostClient</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">HostAgent</span>.<span class="hljs-title">TestDebug</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>
<a id="L24"></a><span class="ln">  24</span>  
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// The pid the fake host says it has.</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> hostPid <span class="hljs-symbol">=</span> <span class="hljs-number">4242</span>
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> ticket <span class="hljs-symbol">=</span> <span class="hljs-title">DebugTicket</span> <span class="hljs-string">&quot;debug-4242-1&quot;</span>
<a id="L29"></a><span class="ln">  29</span>  
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-keyword">type</span> <span class="hljs-keyword">private</span> <span class="hljs-title">FakeHost</span> <span class="hljs-symbol">=</span>
<a id="L31"></a><span class="ln">  31</span>    { <span class="hljs-title">Session</span><span class="hljs-symbol">:</span> <span class="hljs-title">FsiHostSession</span>
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-comment">/// Shut: the host answers nothing. Open: it answers what it has read.</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-title">Gate</span><span class="hljs-symbol">:</span> <span class="hljs-title">ManualResetEventSlim</span>
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-comment">/// The tickets of the continues the host read, in order.</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-title">Continues</span><span class="hljs-symbol">:</span> <span class="hljs-title">ResizeArray</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DebugTicket</span><span class="hljs-symbol">&gt;</span>
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-title">Exit</span><span class="hljs-symbol">:</span> <span class="hljs-title">TaskCompletionSource</span><span class="hljs-symbol">&lt;</span>int<span class="hljs-symbol">&gt;</span> }
<a id="L37"></a><span class="ln">  37</span>  
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> startSilent (frozen<span class="hljs-symbol">:</span> bool) <span class="hljs-symbol">:</span> <span class="hljs-title">FakeHost</span> <span class="hljs-symbol">=</span>
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-keyword">let</span> listener <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">TcpListener</span>(<span class="hljs-title">IPAddress</span>.<span class="hljs-title">Loopback</span>, <span class="hljs-number">0</span>)
<a id="L40"></a><span class="ln">  40</span>    listener.<span class="hljs-title">Start</span>()
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-keyword">let</span> port <span class="hljs-symbol">=</span> (listener.<span class="hljs-title">LocalEndpoint</span> <span class="hljs-symbol">:?&gt;</span> <span class="hljs-title">IPEndPoint</span>).<span class="hljs-title">Port</span>
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-keyword">let</span> client <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">TcpClient</span>()
<a id="L43"></a><span class="ln">  43</span>    client.<span class="hljs-title">Connect</span>(<span class="hljs-title">IPAddress</span>.<span class="hljs-title">Loopback</span>, port)
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-keyword">let</span> wire <span class="hljs-symbol">=</span> listener.<span class="hljs-title">AcceptTcpClient</span>()
<a id="L45"></a><span class="ln">  45</span>    listener.<span class="hljs-title">Stop</span>()
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-keyword">let</span> exit <span class="hljs-symbol">=</span> <span class="hljs-title">TaskCompletionSource</span><span class="hljs-symbol">&lt;</span>int<span class="hljs-symbol">&gt;</span>(<span class="hljs-title">TaskCreationOptions</span>.<span class="hljs-title">RunContinuationsAsynchronously</span>)
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-keyword">let</span> gate <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">ManualResetEventSlim</span>(<span class="hljs-keyword">not</span> frozen)
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-keyword">let</span> continues <span class="hljs-symbol">=</span> <span class="hljs-title">ResizeArray</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DebugTicket</span><span class="hljs-symbol">&gt;</span>()
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-keyword">let</span> hostReader <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">StreamReader</span>(wire.<span class="hljs-title">GetStream</span>(), <span class="hljs-title">UTF8Encoding</span> <span class="hljs-literal">false</span>)
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-keyword">let</span> hostWriter <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">StreamWriter</span>(wire.<span class="hljs-title">GetStream</span>(), <span class="hljs-title">UTF8Encoding</span> <span class="hljs-literal">false</span>, <span class="hljs-title">AutoFlush</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>)
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-keyword">let</span> serve () <span class="hljs-symbol">=</span>
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-keyword">try</span>
<a id="L53"></a><span class="ln">  53</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> go <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>
<a id="L54"></a><span class="ln">  54</span>        <span class="hljs-keyword">while</span> go <span class="hljs-keyword">do</span>
<a id="L55"></a><span class="ln">  55</span>          <span class="hljs-keyword">match</span> hostReader.<span class="hljs-title">ReadLine</span>() <span class="hljs-keyword">with</span>
<a id="L56"></a><span class="ln">  56</span>          <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> go <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">false</span>
<a id="L57"></a><span class="ln">  57</span>          <span class="hljs-symbol">|</span> line <span class="hljs-symbol">-&gt;</span>
<a id="L58"></a><span class="ln">  58</span>            <span class="hljs-comment">// The line is read and the host then does nothing until the gate opens: a stopped runtime holds what it was sent.</span>
<a id="L59"></a><span class="ln">  59</span>            gate.<span class="hljs-title">WaitHandle</span>.<span class="hljs-title">WaitOne</span>() <span class="hljs-symbol">|&gt;</span> ignore
<a id="L60"></a><span class="ln">  60</span>            <span class="hljs-keyword">match</span> decodeRequest line <span class="hljs-keyword">with</span>
<a id="L61"></a><span class="ln">  61</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span>(<span class="hljs-title">AgentDebugContinue</span>(id, held, _)) <span class="hljs-symbol">-&gt;</span>
<a id="L62"></a><span class="ln">  62</span>              lock continues (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> continues.<span class="hljs-title">Add</span> held)
<a id="L63"></a><span class="ln">  63</span>              hostWriter.<span class="hljs-title">WriteLine</span>(encodeResponse (<span class="hljs-title">AgentDebugContinueResult</span>(id, <span class="hljs-title">DebugProgress</span>.<span class="hljs-title">StillRunning</span>)))
<a id="L64"></a><span class="ln">  64</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span>(<span class="hljs-title">AgentDebugBegin</span>(id, _)) <span class="hljs-symbol">-&gt;</span>
<a id="L65"></a><span class="ln">  65</span>              hostWriter.<span class="hljs-title">WriteLine</span>(
<a id="L66"></a><span class="ln">  66</span>                encodeResponse (<span class="hljs-title">AgentDebugBeginResult</span>(id, <span class="hljs-title">DebugBegin</span>.<span class="hljs-title">Unsupported</span>(<span class="hljs-title">UnsupportedReason</span>.<span class="hljs-title">HoldAlreadyOpen</span> ticket)))
<a id="L67"></a><span class="ln">  67</span>              )
<a id="L68"></a><span class="ln">  68</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> <span class="hljs-title">Shutdown</span> <span class="hljs-symbol">-&gt;</span>
<a id="L69"></a><span class="ln">  69</span>              exit.<span class="hljs-title">TrySetResult</span> <span class="hljs-number">0</span> <span class="hljs-symbol">|&gt;</span> ignore
<a id="L70"></a><span class="ln">  70</span>              wire.<span class="hljs-title">Close</span>()
<a id="L71"></a><span class="ln">  71</span>              go <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">false</span>
<a id="L72"></a><span class="ln">  72</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L74"></a><span class="ln">  74</span>    <span class="hljs-title">TestInfrastructure</span>.<span class="hljs-title">DedicatedThread</span>.run <span class="hljs-string">&quot;silent-fsi-host&quot;</span> serve <span class="hljs-symbol">|&gt;</span> ignore
<a id="L75"></a><span class="ln">  75</span>    <span class="hljs-keyword">let</span> proc <span class="hljs-symbol">:</span> <span class="hljs-title">HostProcess</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> hostPid; <span class="hljs-title">Exit</span> <span class="hljs-symbol">=</span> exit.<span class="hljs-title">Task</span>; <span class="hljs-title">Kill</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> exit.<span class="hljs-title">TrySetResult</span> <span class="hljs-symbol">-</span><span class="hljs-number">9</span> <span class="hljs-symbol">|&gt;</span> ignore }
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-keyword">let</span> reader <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">StreamReader</span>(client.<span class="hljs-title">GetStream</span>(), <span class="hljs-title">UTF8Encoding</span> <span class="hljs-literal">false</span>)
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-keyword">let</span> session <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">FsiHostSession</span>(proc, client, reader, <span class="hljs-string">&quot;.NET fake&quot;</span>, <span class="hljs-string">&quot;0.0&quot;</span>, <span class="hljs-string">&quot;&quot;</span>, (<span class="hljs-keyword">fun</span> _ _ <span class="hljs-symbol">-&gt;</span> ()), ignore, <span class="hljs-title">HostOutputTail</span>())
<a id="L78"></a><span class="ln">  78</span>    { <span class="hljs-title">Session</span> <span class="hljs-symbol">=</span> session; <span class="hljs-title">Gate</span> <span class="hljs-symbol">=</span> gate; <span class="hljs-title">Continues</span> <span class="hljs-symbol">=</span> continues; <span class="hljs-title">Exit</span> <span class="hljs-symbol">=</span> exit }
<a id="L79"></a><span class="ln">  79</span>  
<a id="L80"></a><span class="ln">  80</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> stop (host<span class="hljs-symbol">:</span> <span class="hljs-title">FakeHost</span>) <span class="hljs-symbol">=</span>
<a id="L81"></a><span class="ln">  81</span>    host.<span class="hljs-title">Gate</span>.<span class="hljs-title">Set</span>()
<a id="L82"></a><span class="ln">  82</span>    (host.<span class="hljs-title">Session</span> <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">IDisposable</span>).<span class="hljs-title">Dispose</span>()
<a id="L83"></a><span class="ln">  83</span>  
<a id="L84"></a><span class="ln">  84</span>  <span class="hljs-comment">/// What the caller waits for a continue to take at the most: the host&#39;s ceiling, and then the time a test gives anything to</span>
<a id="L85"></a><span class="ln">  85</span>  <span class="hljs-comment">/// finish once that has passed.</span>
<a id="L86"></a><span class="ln">  86</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> deadlineFor (park<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">=</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-title">SilentHost</span>.<span class="hljs-title">Wait</span>.ceilingFor park <span class="hljs-title">Timeouts</span>.debugHostAnswerGrace <span class="hljs-symbol">+</span> <span class="hljs-title">TestTimeouts</span>.patienceBrief
<a id="L88"></a><span class="ln">  88</span>  
<a id="L89"></a><span class="ln">  89</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> within (bound<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) (pending<span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>&#39;a<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span><span class="hljs-symbol">&lt;</span>&#39;a<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L90"></a><span class="ln">  90</span>    task {
<a id="L91"></a><span class="ln">  91</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> first <span class="hljs-symbol">=</span> <span class="hljs-title">Task</span>.<span class="hljs-title">WhenAny</span>(pending <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">Task</span>, <span class="hljs-title">Task</span>.<span class="hljs-title">Delay</span> bound)
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-keyword">match</span> obj.<span class="hljs-title">ReferenceEquals</span>(first, pending) <span class="hljs-keyword">with</span>
<a id="L93"></a><span class="ln">  93</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> pending
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> failtestf <span class="hljs-string">&quot;did not answer within %A: a call on a silent host must end at its ceiling&quot;</span> bound
<a id="L95"></a><span class="ln">  95</span>    }
<a id="L96"></a><span class="ln">  96</span>  
<a id="L97"></a><span class="ln">  97</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> park <span class="hljs-symbol">=</span> <span class="hljs-title">TestTimeouts</span>.settle
<a id="L98"></a><span class="ln">  98</span>  
<a id="L99"></a><span class="ln">  99</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> aTest <span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCase</span> <span class="hljs-symbol">=</span>
<a id="L100"></a><span class="ln"> 100</span>    { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestId</span>.create <span class="hljs-string">&quot;suite/adds&quot;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestFramework</span>.<span class="hljs-title">Expecto</span>
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-title">FullName</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;suite/adds&quot;</span>
<a id="L102"></a><span class="ln"> 102</span>      <span class="hljs-title">DisplayName</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;suite/adds&quot;</span>
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-title">NamePath</span> <span class="hljs-symbol">=</span> []
<a id="L104"></a><span class="ln"> 104</span>      <span class="hljs-title">Origin</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestOrigin</span>.<span class="hljs-title">ReflectionOnly</span>
<a id="L105"></a><span class="ln"> 105</span>      <span class="hljs-title">Labels</span> <span class="hljs-symbol">=</span> []
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-title">Framework</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestFramework</span>.<span class="hljs-title">Expecto</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-title">Category</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestCategory</span>.<span class="hljs-title">Unit</span> }
<a id="L108"></a><span class="ln"> 108</span>  
<a id="L109"></a><span class="ln"> 109</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L110"></a><span class="ln"> 110</span>  <span class="hljs-keyword">let</span> tests <span class="hljs-symbol">=</span>
<a id="L111"></a><span class="ln"> 111</span>    testList <span class="hljs-string">&quot;FsiHostSession: a host that is alive and answers nothing&quot;</span> [
<a id="L112"></a><span class="ln"> 112</span>  
<a id="L113"></a><span class="ln"> 113</span>      testTask <span class="hljs-string">&quot;WHY: a host that answers inside the ceiling is believed, and the pulse stays responsive&quot;</span> {
<a id="L114"></a><span class="ln"> 114</span>        <span class="hljs-keyword">let</span> host <span class="hljs-symbol">=</span> startSilent <span class="hljs-literal">false</span>
<a id="L115"></a><span class="ln"> 115</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> answer <span class="hljs-symbol">=</span> within (deadlineFor park) (<span class="hljs-title">Started</span>.asTask (host.<span class="hljs-title">Session</span>.<span class="hljs-title">AgentDebugContinue</span>(ticket, park)))
<a id="L116"></a><span class="ln"> 116</span>        stop host
<a id="L117"></a><span class="ln"> 117</span>        answer <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;the host&#39;s own answer&quot;</span> (<span class="hljs-title">Answered</span> <span class="hljs-title">DebugProgress</span>.<span class="hljs-title">StillRunning</span>)
<a id="L118"></a><span class="ln"> 118</span>        host.<span class="hljs-title">Session</span>.<span class="hljs-title">Pulse</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;responsive&quot;</span> <span class="hljs-title">SilentHost</span>.<span class="hljs-title">Pulse</span>.<span class="hljs-title">Responsive</span>
<a id="L119"></a><span class="ln"> 119</span>      }
<a id="L120"></a><span class="ln"> 120</span>  
<a id="L121"></a><span class="ln"> 121</span>      testTask <span class="hljs-string">&quot;WHY: a frozen host gets a named answer at the ceiling, and the pulse says it is silent&quot;</span> {
<a id="L122"></a><span class="ln"> 122</span>        <span class="hljs-keyword">let</span> host <span class="hljs-symbol">=</span> startSilent <span class="hljs-literal">true</span>
<a id="L123"></a><span class="ln"> 123</span>        <span class="hljs-keyword">let</span> ceiling <span class="hljs-symbol">=</span> <span class="hljs-title">SilentHost</span>.<span class="hljs-title">Wait</span>.ceilingFor park <span class="hljs-title">Timeouts</span>.debugHostAnswerGrace
<a id="L124"></a><span class="ln"> 124</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> answer <span class="hljs-symbol">=</span> within (deadlineFor park) (<span class="hljs-title">Started</span>.asTask (host.<span class="hljs-title">Session</span>.<span class="hljs-title">AgentDebugContinue</span>(ticket, park)))
<a id="L125"></a><span class="ln"> 125</span>        <span class="hljs-keyword">match</span> answer <span class="hljs-keyword">with</span>
<a id="L126"></a><span class="ln"> 126</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span>(<span class="hljs-title">DebugProgress</span>.<span class="hljs-title">HostSilent</span> silence) <span class="hljs-symbol">-&gt;</span>
<a id="L127"></a><span class="ln"> 127</span>          silence.<span class="hljs-title">HostPid</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;the host&#39;s pid&quot;</span> hostPid
<a id="L128"></a><span class="ln"> 128</span>          silence.<span class="hljs-title">Waited</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;how long the host was given&quot;</span> ceiling
<a id="L129"></a><span class="ln"> 129</span>          host.<span class="hljs-title">Session</span>.<span class="hljs-title">Pulse</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;silent, with the same account&quot;</span> (<span class="hljs-title">SilentHost</span>.<span class="hljs-title">Pulse</span>.<span class="hljs-title">Silent</span> silence)
<a id="L130"></a><span class="ln"> 130</span>        <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> failtestf <span class="hljs-string">&quot;expected the host to be called silent, got %A&quot;</span> other
<a id="L131"></a><span class="ln"> 131</span>        stop host
<a id="L132"></a><span class="ln"> 132</span>      }
<a id="L133"></a><span class="ln"> 133</span>  
<a id="L134"></a><span class="ln"> 134</span>      testTask <span class="hljs-string">&quot;WHY: after the host thaws the same ticket still works, and the pulse goes back to responsive&quot;</span> {
<a id="L135"></a><span class="ln"> 135</span>        <span class="hljs-keyword">let</span> host <span class="hljs-symbol">=</span> startSilent <span class="hljs-literal">true</span>
<a id="L136"></a><span class="ln"> 136</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> first <span class="hljs-symbol">=</span> within (deadlineFor park) (<span class="hljs-title">Started</span>.asTask (host.<span class="hljs-title">Session</span>.<span class="hljs-title">AgentDebugContinue</span>(ticket, park)))
<a id="L137"></a><span class="ln"> 137</span>        <span class="hljs-keyword">let</span> wasSilent <span class="hljs-symbol">=</span>
<a id="L138"></a><span class="ln"> 138</span>          <span class="hljs-keyword">match</span> first <span class="hljs-keyword">with</span>
<a id="L139"></a><span class="ln"> 139</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span>(<span class="hljs-title">DebugProgress</span>.<span class="hljs-title">HostSilent</span> _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L140"></a><span class="ln"> 140</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L141"></a><span class="ln"> 141</span>        wasSilent <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue (sprintf <span class="hljs-string">&quot;expected silence first, got %A&quot;</span> first)
<a id="L142"></a><span class="ln"> 142</span>        host.<span class="hljs-title">Gate</span>.<span class="hljs-title">Set</span>()
<a id="L143"></a><span class="ln"> 143</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> second <span class="hljs-symbol">=</span> within (deadlineFor park) (<span class="hljs-title">Started</span>.asTask (host.<span class="hljs-title">Session</span>.<span class="hljs-title">AgentDebugContinue</span>(ticket, park)))
<a id="L144"></a><span class="ln"> 144</span>        second <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;the host&#39;s real answer, not another refusal&quot;</span> (<span class="hljs-title">Answered</span> <span class="hljs-title">DebugProgress</span>.<span class="hljs-title">StillRunning</span>)
<a id="L145"></a><span class="ln"> 145</span>        host.<span class="hljs-title">Session</span>.<span class="hljs-title">Pulse</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;the host spoke, so it is responsive&quot;</span> <span class="hljs-title">SilentHost</span>.<span class="hljs-title">Pulse</span>.<span class="hljs-title">Responsive</span>
<a id="L146"></a><span class="ln"> 146</span>        lock host.<span class="hljs-title">Continues</span> (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> host.<span class="hljs-title">Continues</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.toList)
<a id="L147"></a><span class="ln"> 147</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;the host read the first release too, with the same ticket&quot;</span> [ ticket; ticket ]
<a id="L148"></a><span class="ln"> 148</span>        stop host
<a id="L149"></a><span class="ln"> 149</span>      }
<a id="L150"></a><span class="ln"> 150</span>  
<a id="L151"></a><span class="ln"> 151</span>      testTask <span class="hljs-string">&quot;WHY: a begin on a frozen host says the host is unavailable and why, instead of waiting&quot;</span> {
<a id="L152"></a><span class="ln"> 152</span>        <span class="hljs-keyword">let</span> host <span class="hljs-symbol">=</span> startSilent <span class="hljs-literal">true</span>
<a id="L153"></a><span class="ln"> 153</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> answer <span class="hljs-symbol">=</span> within (deadlineFor <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span>) (<span class="hljs-title">Started</span>.asTask (host.<span class="hljs-title">Session</span>.<span class="hljs-title">AgentDebugBegin</span> aTest))
<a id="L154"></a><span class="ln"> 154</span>        stop host
<a id="L155"></a><span class="ln"> 155</span>        <span class="hljs-keyword">match</span> answer <span class="hljs-keyword">with</span>
<a id="L156"></a><span class="ln"> 156</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Answered</span>(<span class="hljs-title">DebugBegin</span>.<span class="hljs-title">Unsupported</span>(<span class="hljs-title">UnsupportedReason</span>.<span class="hljs-title">HostUnavailable</span> reason)) <span class="hljs-symbol">-&gt;</span>
<a id="L157"></a><span class="ln"> 157</span>          reason <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;names the host&quot;</span> (string hostPid)
<a id="L158"></a><span class="ln"> 158</span>          reason <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;says what to do&quot;</span> <span class="hljs-string">&quot;ask again&quot;</span>
<a id="L159"></a><span class="ln"> 159</span>        <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> failtestf <span class="hljs-string">&quot;expected HostUnavailable, got %A&quot;</span> other
<a id="L160"></a><span class="ln"> 160</span>      }
<a id="L161"></a><span class="ln"> 161</span>    ]
<a id="L162"></a><span class="ln"> 162</span>  
</pre></body></html>