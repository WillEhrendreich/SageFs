<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/FsiHostCrash.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/FsiHostCrash.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// How the isolated FSI host&#39;s process was seen to end.</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">HostExit</span> <span class="hljs-symbol">=</span>
<a id="L5"></a><span class="ln">   5</span>    <span class="hljs-comment">/// The process exited and the client read its exit code.</span>
<a id="L6"></a><span class="ln">   6</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ExitedWith</span> <span class="hljs-keyword">of</span> code<span class="hljs-symbol">:</span> int
<a id="L7"></a><span class="ln">   7</span>    <span class="hljs-comment">/// The connection to the host closed and the process was not reported as exited in time.</span>
<a id="L8"></a><span class="ln">   8</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ConnectionClosed</span>
<a id="L9"></a><span class="ln">   9</span>    <span class="hljs-comment">/// The runtime wrote &quot;Stack overflow.&quot; on the host&#39;s stderr before the process ended: code in an eval recursed</span>
<a id="L10"></a><span class="ln">  10</span>    <span class="hljs-comment">/// past the eval thread&#39;s stack, and the runtime does not let a process survive that.</span>
<a id="L11"></a><span class="ln">  11</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OverflowedStack</span>
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-comment">/// An eval was cancelled and the host did not confirm that it had stopped within `waited`, so SageFs killed it.</span>
<a id="L13"></a><span class="ln">  13</span>    <span class="hljs-comment">/// A native call, a loop that nothing can interrupt, or a very deep unwind keeps the eval thread from answering.</span>
<a id="L14"></a><span class="ln">  14</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">StoppedAfterCancel</span> <span class="hljs-keyword">of</span> waited<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">TimeSpan</span>
<a id="L15"></a><span class="ln">  15</span>  
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// What is known about a host that went away without being asked to: how it ended and the last thing it said.</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// The output is the end of the host&#39;s stdout and stderr, which is where an unhandled exception is written. For a</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// stack overflow it is the runtime&#39;s own report instead (its first lines), because the end of that output is a</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// few hundred identical frames.</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">HostCrash</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Exit</span><span class="hljs-symbol">:</span> <span class="hljs-title">HostExit</span>; <span class="hljs-title">Output</span><span class="hljs-symbol">:</span> string }
<a id="L21"></a><span class="ln">  21</span>  
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// How a host&#39;s life ended. Retired is the session&#39;s own doing (a stop, a reset, a restart) and is never reported as a</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// failure; Crashed is everything else.</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">HostEnd</span> <span class="hljs-symbol">=</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Retired</span>
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Crashed</span> <span class="hljs-keyword">of</span> <span class="hljs-title">HostCrash</span>
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">HostCrash</span> <span class="hljs-symbol">=</span>
<a id="L29"></a><span class="ln">  29</span>  
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-comment">/// Lines of host output kept with a crash.</span>
<a id="L31"></a><span class="ln">  31</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-keyword">let</span> maxOutputLines <span class="hljs-symbol">=</span> <span class="hljs-number">40</span>
<a id="L33"></a><span class="ln">  33</span>  
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-comment">/// Characters of host output kept with a crash, so a host that wrote one enormous line cannot bloat a status reply.</span>
<a id="L35"></a><span class="ln">  35</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-keyword">let</span> maxOutputChars <span class="hljs-symbol">=</span> <span class="hljs-number">4000</span>
<a id="L37"></a><span class="ln">  37</span>  
<a id="L38"></a><span class="ln">  38</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> elision <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;...\n&quot;</span>
<a id="L39"></a><span class="ln">  39</span>  
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-comment">/// A crash with the END of `lines` kept, bounded in lines and in characters.</span>
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-keyword">let</span> ofTail (exit<span class="hljs-symbol">:</span> <span class="hljs-title">HostExit</span>) (lines<span class="hljs-symbol">:</span> string array) <span class="hljs-symbol">:</span> <span class="hljs-title">HostCrash</span> <span class="hljs-symbol">=</span>
<a id="L42"></a><span class="ln">  42</span>      <span class="hljs-keyword">let</span> kept <span class="hljs-symbol">=</span> lines <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.skip (max <span class="hljs-number">0</span> (lines.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> maxOutputLines)) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;\n&quot;</span>
<a id="L43"></a><span class="ln">  43</span>      <span class="hljs-keyword">let</span> bounded <span class="hljs-symbol">=</span>
<a id="L44"></a><span class="ln">  44</span>        <span class="hljs-keyword">match</span> kept.<span class="hljs-title">Length</span> <span class="hljs-symbol">&lt;=</span> maxOutputChars <span class="hljs-keyword">with</span>
<a id="L45"></a><span class="ln">  45</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> kept
<a id="L46"></a><span class="ln">  46</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> elision <span class="hljs-symbol">+</span> kept.<span class="hljs-title">Substring</span>(kept.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> (maxOutputChars <span class="hljs-symbol">-</span> elision.<span class="hljs-title">Length</span>))
<a id="L47"></a><span class="ln">  47</span>      { <span class="hljs-title">Exit</span> <span class="hljs-symbol">=</span> exit; <span class="hljs-title">Output</span> <span class="hljs-symbol">=</span> bounded }
<a id="L48"></a><span class="ln">  48</span>  
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-comment">/// Lines of the runtime&#39;s stack overflow report kept: &quot;Stack overflow.&quot;, then &quot;Repeated N times:&quot;, the separator and the</span>
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-comment">/// repeating frame, which names the function that recursed.</span>
<a id="L51"></a><span class="ln">  51</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-keyword">let</span> stackOverflowReportLines <span class="hljs-symbol">=</span> <span class="hljs-number">4</span>
<a id="L53"></a><span class="ln">  53</span>  
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-comment">/// Whether a line of host output is the runtime announcing a stack overflow.</span>
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-keyword">let</span> isStackOverflowLine (line<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-keyword">not</span> (isNull line) <span class="hljs-symbol">&amp;&amp;</span> line.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;Stack overflow&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>)
<a id="L57"></a><span class="ln">  57</span>  
<a id="L58"></a><span class="ln">  58</span>    <span class="hljs-comment">/// A crash whose cause is a stack overflow, carrying the runtime&#39;s own report of it.</span>
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-keyword">let</span> ofStackOverflow (report<span class="hljs-symbol">:</span> string array) <span class="hljs-symbol">:</span> <span class="hljs-title">HostCrash</span> <span class="hljs-symbol">=</span>
<a id="L60"></a><span class="ln">  60</span>      { <span class="hljs-title">Exit</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OverflowedStack</span>
<a id="L61"></a><span class="ln">  61</span>        <span class="hljs-title">Output</span> <span class="hljs-symbol">=</span> report <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.truncate stackOverflowReportLines <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;\n&quot;</span> }
<a id="L62"></a><span class="ln">  62</span>  
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-comment">/// What happened and what it cost: the state of the session lives in the host, so all of it is gone.</span>
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-keyword">let</span> describe (crash<span class="hljs-symbol">:</span> <span class="hljs-title">HostCrash</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L65"></a><span class="ln">  65</span>      <span class="hljs-keyword">let</span> lost <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;so the state of this session and all of its definitions are gone.&quot;</span>
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-keyword">let</span> said (heading<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L67"></a><span class="ln">  67</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> crash.<span class="hljs-title">Output</span> <span class="hljs-keyword">with</span>
<a id="L68"></a><span class="ln">  68</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;The host left no output.&quot;</span>
<a id="L69"></a><span class="ln">  69</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s\n%s&quot;</span> heading crash.<span class="hljs-title">Output</span>
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-keyword">match</span> crash.<span class="hljs-title">Exit</span> <span class="hljs-keyword">with</span>
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ExitedWith</span> code <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;the FSI host crashed (exit %d), %s %s&quot;</span> code lost (said <span class="hljs-string">&quot;Last output from the host:&quot;</span>)
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ConnectionClosed</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;the FSI host crashed (its connection closed), %s %s&quot;</span> lost (said <span class="hljs-string">&quot;Last output from the host:&quot;</span>)
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OverflowedStack</span> <span class="hljs-symbol">-&gt;</span>
<a id="L74"></a><span class="ln">  74</span>        sprintf
<a id="L75"></a><span class="ln">  75</span>          <span class="hljs-string">&quot;the FSI host crashed (stack overflow), %s Code in the eval recursed past the end of the eval thread&#39;s stack, and the runtime ends the whole process when that happens. Make the recursion tail-recursive, or loop. %s&quot;</span>
<a id="L76"></a><span class="ln">  76</span>          lost
<a id="L77"></a><span class="ln">  77</span>          (said <span class="hljs-string">&quot;The runtime reported:&quot;</span>)
<a id="L78"></a><span class="ln">  78</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StoppedAfterCancel</span> waited <span class="hljs-symbol">-&gt;</span>
<a id="L79"></a><span class="ln">  79</span>        sprintf
<a id="L80"></a><span class="ln">  80</span>          <span class="hljs-string">&quot;the FSI host was stopped, because an eval did not stop within %.0f seconds of being cancelled (a native call, a loop nothing can interrupt, or a very deep unwind), %s %s&quot;</span>
<a id="L81"></a><span class="ln">  81</span>          waited.<span class="hljs-title">TotalSeconds</span>
<a id="L82"></a><span class="ln">  82</span>          lost
<a id="L83"></a><span class="ln">  83</span>          (said <span class="hljs-string">&quot;Last output from the host:&quot;</span>)
<a id="L84"></a><span class="ln">  84</span>  
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-comment">/// What to do about it.</span>
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-keyword">let</span> recovery <span class="hljs-symbol">=</span>
<a id="L87"></a><span class="ln">  87</span>      <span class="hljs-string">&quot;Call hard_reset_fsi_session to start a fresh host, then run your definitions again. Fix the code that crashed the host first, or it will crash it again.&quot;</span>
<a id="L88"></a><span class="ln">  88</span>  
</pre></body></html>