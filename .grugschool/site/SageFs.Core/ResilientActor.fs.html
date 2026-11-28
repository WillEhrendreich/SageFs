<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/ResilientActor.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/ResilientActor.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">Tasks</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>
<a id="L6"></a><span class="ln">   6</span>  
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// Resilient wrappers for MailboxProcessor loops and fire-and-forget tasks.</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">///</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// Actor loops (MailboxProcessor) can silently die if an unhandled exception</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// escapes the message-processing function. ResilientActor.wrapLoop catches</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// non-cancellation exceptions, logs them, increments an OTel counter, and</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// returns the previous state so the loop continues.</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">///</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// Fire-and-forget tasks (Task.Run |&gt; ignore) can lose exceptions to the</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// unobserved task exception handler. SafeFireAndForget.startTask wraps</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// the work with structured logging and metrics.</span>
<a id="L17"></a><span class="ln">  17</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">ResilientActor</span> <span class="hljs-symbol">=</span>
<a id="L19"></a><span class="ln">  19</span>  
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-comment">/// Turns a reply function into one that runs at most once. A message that carries a reply and can also fault</span>
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-comment">/// is answered by its handler on the way through and by `onFault` when a step throws; this keeps the second</span>
<a id="L22"></a><span class="ln">  22</span>    <span class="hljs-comment">/// answer from reaching a caller that already has the first (a `Post` callback is not an `AsyncReplyChannel`,</span>
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-comment">/// which tolerates a second reply, so it would run twice).</span>
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-keyword">let</span> replyOnce (reply<span class="hljs-symbol">:</span> &#39;<span class="hljs-title">Reply</span> <span class="hljs-symbol">-&gt;</span> unit) <span class="hljs-symbol">:</span> &#39;<span class="hljs-title">Reply</span> <span class="hljs-symbol">-&gt;</span> unit <span class="hljs-symbol">=</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-comment">// `TrySetResult` succeeds for exactly one caller, which is the whole of the once-only rule.</span>
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-keyword">let</span> answered <span class="hljs-symbol">=</span> <span class="hljs-title">TaskCompletionSource</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span>()
<a id="L27"></a><span class="ln">  27</span>      <span class="hljs-keyword">fun</span> value <span class="hljs-symbol">-&gt;</span>
<a id="L28"></a><span class="ln">  28</span>        <span class="hljs-keyword">match</span> answered.<span class="hljs-title">TrySetResult</span>() <span class="hljs-keyword">with</span>
<a id="L29"></a><span class="ln">  29</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> reply value
<a id="L30"></a><span class="ln">  30</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L31"></a><span class="ln">  31</span>  
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-comment">/// Wraps a MailboxProcessor loop body so that exceptions in message</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-comment">/// processing are caught, logged, and the loop continues with previous state.</span>
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-comment">/// OperationCanceledException propagates (actor should stop on cancellation).</span>
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-comment">///</span>
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-comment">/// `onFault` is the contract for a message a caller waits on: when the handler throws, `onFault msg ex`</span>
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-comment">/// runs before the loop moves on, and it must answer the caller of `msg` (with a typed failure), because</span>
<a id="L38"></a><span class="ln">  38</span>    <span class="hljs-comment">/// the handler that would have answered is gone. A message with no reply channel has nothing to answer</span>
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-comment">/// and passes a no-op. `onFault` throwing is logged and swallowed: the loop outlives it.</span>
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">inline</span> wrapLoopAnswering
<a id="L41"></a><span class="ln">  41</span>      (logger<span class="hljs-symbol">:</span> <span class="hljs-title">ILogger</span>)
<a id="L42"></a><span class="ln">  42</span>      (actorName<span class="hljs-symbol">:</span> string)
<a id="L43"></a><span class="ln">  43</span>      (onFault<span class="hljs-symbol">:</span> &#39;<span class="hljs-title">Msg</span> <span class="hljs-symbol">-&gt;</span> exn <span class="hljs-symbol">-&gt;</span> unit)
<a id="L44"></a><span class="ln">  44</span>      (processMessage<span class="hljs-symbol">:</span> &#39;<span class="hljs-title">State</span> <span class="hljs-symbol">-&gt;</span> &#39;<span class="hljs-title">Msg</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">State</span><span class="hljs-symbol">&gt;</span>)
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-symbol">:</span> &#39;<span class="hljs-title">State</span> <span class="hljs-symbol">-&gt;</span> &#39;<span class="hljs-title">Msg</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">State</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-keyword">fun</span> state msg <span class="hljs-symbol">-&gt;</span>
<a id="L47"></a><span class="ln">  47</span>        async {
<a id="L48"></a><span class="ln">  48</span>          <span class="hljs-keyword">try</span>
<a id="L49"></a><span class="ln">  49</span>            <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> processMessage state msg
<a id="L50"></a><span class="ln">  50</span>          <span class="hljs-keyword">with</span>
<a id="L51"></a><span class="ln">  51</span>          <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">OperationCanceledException</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span><span class="hljs-symbol">!</span> raise (<span class="hljs-title">OperationCanceledException</span>())
<a id="L52"></a><span class="ln">  52</span>          <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L53"></a><span class="ln">  53</span>            logger.<span class="hljs-title">LogError</span>(
<a id="L54"></a><span class="ln">  54</span>              sprintf <span class="hljs-string">&quot;[%s] Unhandled exception processing message, continuing with previous state: %s&quot;</span>
<a id="L55"></a><span class="ln">  55</span>                actorName (string ex))
<a id="L56"></a><span class="ln">  56</span>            <span class="hljs-title">Instrumentation</span>.actorErrors.<span class="hljs-title">Add</span>(
<a id="L57"></a><span class="ln">  57</span>              <span class="hljs-number">1L</span>,
<a id="L58"></a><span class="ln">  58</span>              <span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">KeyValuePair</span>(<span class="hljs-string">&quot;actor.name&quot;</span>, actorName <span class="hljs-symbol">:&gt;</span> obj))
<a id="L59"></a><span class="ln">  59</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> answered <span class="hljs-symbol">=</span> async { onFault msg ex } <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">Catch</span>
<a id="L60"></a><span class="ln">  60</span>            <span class="hljs-keyword">match</span> answered <span class="hljs-keyword">with</span>
<a id="L61"></a><span class="ln">  61</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Choice1Of2</span> () <span class="hljs-symbol">-&gt;</span> ()
<a id="L62"></a><span class="ln">  62</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Choice2Of2</span> answerEx <span class="hljs-symbol">-&gt;</span>
<a id="L63"></a><span class="ln">  63</span>              logger.<span class="hljs-title">LogError</span>(
<a id="L64"></a><span class="ln">  64</span>                sprintf <span class="hljs-string">&quot;[%s] The fault handler for the failed message threw as well: %s&quot;</span> actorName answerEx.<span class="hljs-title">Message</span>)
<a id="L65"></a><span class="ln">  65</span>            <span class="hljs-keyword">return</span> state
<a id="L66"></a><span class="ln">  66</span>        }
<a id="L67"></a><span class="ln">  67</span>  
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-comment">/// `wrapLoopAnswering` for an actor whose messages carry no reply channel, so a throw leaves no caller</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-comment">/// waiting. An actor with a reply-carrying message uses `wrapLoopAnswering`: this one eats the reply.</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-comment">/// `ActorReplyContractTests` lists the call sites that still use it.</span>
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">inline</span> wrapLoop
<a id="L72"></a><span class="ln">  72</span>      (logger<span class="hljs-symbol">:</span> <span class="hljs-title">ILogger</span>)
<a id="L73"></a><span class="ln">  73</span>      (actorName<span class="hljs-symbol">:</span> string)
<a id="L74"></a><span class="ln">  74</span>      (processMessage<span class="hljs-symbol">:</span> &#39;<span class="hljs-title">State</span> <span class="hljs-symbol">-&gt;</span> &#39;<span class="hljs-title">Msg</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">State</span><span class="hljs-symbol">&gt;</span>)
<a id="L75"></a><span class="ln">  75</span>      <span class="hljs-symbol">:</span> &#39;<span class="hljs-title">State</span> <span class="hljs-symbol">-&gt;</span> &#39;<span class="hljs-title">Msg</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">State</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L76"></a><span class="ln">  76</span>      wrapLoopAnswering logger actorName (<span class="hljs-keyword">fun</span> _ _ <span class="hljs-symbol">-&gt;</span> ()) processMessage
<a id="L77"></a><span class="ln">  77</span>  
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-comment">/// The caller&#39;s side of the same contract: post a message that carries a reply and wait at most `ceiling` for it.</span>
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-comment">/// `None` means the actor did not answer inside the ceiling (stuck in a step that never returns), which the</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-comment">/// caller turns into its own typed failure. Replaces an untimed `PostAndAsyncReply`, which waits forever.</span>
<a id="L81"></a><span class="ln">  81</span>    <span class="hljs-keyword">let</span> awaitReply
<a id="L82"></a><span class="ln">  82</span>      (mailbox<span class="hljs-symbol">:</span> <span class="hljs-title">MailboxProcessor</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Msg</span><span class="hljs-symbol">&gt;</span>)
<a id="L83"></a><span class="ln">  83</span>      (ceiling<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>)
<a id="L84"></a><span class="ln">  84</span>      (build<span class="hljs-symbol">:</span> <span class="hljs-title">AsyncReplyChannel</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Reply</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">-&gt;</span> &#39;<span class="hljs-title">Msg</span>)
<a id="L85"></a><span class="ln">  85</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Reply</span> option<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L86"></a><span class="ln">  86</span>      mailbox.<span class="hljs-title">PostAndTryAsyncReply</span>(build, int ceiling.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L87"></a><span class="ln">  87</span>  
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-comment">/// A flush: completes when the actor answers, and faults with a `TimeoutException` that names the actor when it does not</span>
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-comment">/// answer inside `ceiling`. Flush is the drain call, so an actor that never answers has no useful value to fall back to.</span>
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-keyword">let</span> awaitFlush
<a id="L91"></a><span class="ln">  91</span>      (actorName<span class="hljs-symbol">:</span> string)
<a id="L92"></a><span class="ln">  92</span>      (mailbox<span class="hljs-symbol">:</span> <span class="hljs-title">MailboxProcessor</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Msg</span><span class="hljs-symbol">&gt;</span>)
<a id="L93"></a><span class="ln">  93</span>      (ceiling<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>)
<a id="L94"></a><span class="ln">  94</span>      (build<span class="hljs-symbol">:</span> <span class="hljs-title">AsyncReplyChannel</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">-&gt;</span> &#39;<span class="hljs-title">Msg</span>)
<a id="L95"></a><span class="ln">  95</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">Task</span> <span class="hljs-symbol">=</span>
<a id="L96"></a><span class="ln">  96</span>      task {
<a id="L97"></a><span class="ln">  97</span>        <span class="hljs-keyword">match</span><span class="hljs-symbol">!</span> awaitReply mailbox ceiling build <span class="hljs-keyword">with</span>
<a id="L98"></a><span class="ln">  98</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> () <span class="hljs-symbol">-&gt;</span> ()
<a id="L99"></a><span class="ln">  99</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Task</span>.<span class="hljs-title">FromException</span>(<span class="hljs-title">TimeoutException</span>(sprintf <span class="hljs-string">&quot;%s did not answer a flush within %A&quot;</span> actorName ceiling))
<a id="L100"></a><span class="ln"> 100</span>      }
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">Task</span>
<a id="L102"></a><span class="ln"> 102</span>  
<a id="L103"></a><span class="ln"> 103</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L104"></a><span class="ln"> 104</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SafeFireAndForget</span> <span class="hljs-symbol">=</span>
<a id="L105"></a><span class="ln"> 105</span>  
<a id="L106"></a><span class="ln"> 106</span>    <span class="hljs-comment">/// Wraps a fire-and-forget task so that unhandled exceptions are logged and</span>
<a id="L107"></a><span class="ln"> 107</span>    <span class="hljs-comment">/// metricked, not lost to TaskScheduler.UnobservedTaskException.</span>
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-comment">/// OperationCanceledException is silently absorbed (expected during shutdown).</span>
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-keyword">let</span> startTask (logger<span class="hljs-symbol">:</span> <span class="hljs-title">ILogger</span>) (name<span class="hljs-symbol">:</span> string) (work<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Task</span>) <span class="hljs-symbol">=</span>
<a id="L110"></a><span class="ln"> 110</span>      <span class="hljs-title">Task</span>.<span class="hljs-title">Run</span>(<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L111"></a><span class="ln"> 111</span>        task {
<a id="L112"></a><span class="ln"> 112</span>          <span class="hljs-keyword">try</span>
<a id="L113"></a><span class="ln"> 113</span>            <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> work ()
<a id="L114"></a><span class="ln"> 114</span>          <span class="hljs-keyword">with</span>
<a id="L115"></a><span class="ln"> 115</span>          <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">OperationCanceledException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L116"></a><span class="ln"> 116</span>          <span class="hljs-symbol">|</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L117"></a><span class="ln"> 117</span>            logger.<span class="hljs-title">LogWarning</span>(
<a id="L118"></a><span class="ln"> 118</span>              sprintf <span class="hljs-string">&quot;[%s] Fire-and-forget task failed: %s&quot;</span> name ex.<span class="hljs-title">Message</span>)
<a id="L119"></a><span class="ln"> 119</span>            <span class="hljs-title">Instrumentation</span>.fireAndForgetErrors.<span class="hljs-title">Add</span>(
<a id="L120"></a><span class="ln"> 120</span>              <span class="hljs-number">1L</span>,
<a id="L121"></a><span class="ln"> 121</span>              <span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">KeyValuePair</span>(<span class="hljs-string">&quot;task.name&quot;</span>, name <span class="hljs-symbol">:&gt;</span> obj))
<a id="L122"></a><span class="ln"> 122</span>        } <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">Task</span>
<a id="L123"></a><span class="ln"> 123</span>      ) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L124"></a><span class="ln"> 124</span>  
</pre></body></html>