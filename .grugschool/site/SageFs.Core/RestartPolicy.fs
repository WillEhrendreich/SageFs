<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/RestartPolicy.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/RestartPolicy.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// Pure, deterministic restart policy for Erlang-style supervision.</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// Used by SessionManager for worker auto-restart and</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// by Supervisor for daemon-level watchdog.</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// No IO, no side effects — just decisions based on state.</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">RestartPolicy</span> <span class="hljs-symbol">=</span>
<a id="L10"></a><span class="ln">  10</span>  
<a id="L11"></a><span class="ln">  11</span>    <span class="hljs-comment">/// Configuration for restart behavior.</span>
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Policy</span> <span class="hljs-symbol">=</span> {
<a id="L13"></a><span class="ln">  13</span>      <span class="hljs-comment">/// Maximum number of restarts before giving up.</span>
<a id="L14"></a><span class="ln">  14</span>      <span class="hljs-title">MaxRestarts</span><span class="hljs-symbol">:</span> int
<a id="L15"></a><span class="ln">  15</span>      <span class="hljs-comment">/// Base delay for exponential backoff (e.g. 1 second).</span>
<a id="L16"></a><span class="ln">  16</span>      <span class="hljs-title">BackoffBase</span><span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L17"></a><span class="ln">  17</span>      <span class="hljs-comment">/// Maximum delay cap (e.g. 30 seconds).</span>
<a id="L18"></a><span class="ln">  18</span>      <span class="hljs-title">BackoffMax</span><span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L19"></a><span class="ln">  19</span>      <span class="hljs-comment">/// Window for counting restarts. Restarts older than this are forgotten.</span>
<a id="L20"></a><span class="ln">  20</span>      <span class="hljs-comment">/// Prevents permanent give-up after spaced-out transient failures.</span>
<a id="L21"></a><span class="ln">  21</span>      <span class="hljs-title">ResetWindow</span><span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L22"></a><span class="ln">  22</span>      <span class="hljs-comment">/// Circuit breaker: a crash within this window of the previous restart is</span>
<a id="L23"></a><span class="ln">  23</span>      <span class="hljs-comment">/// a STARTUP crash (host failing to come up). Startup crashes back off 4x</span>
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-comment">/// and give up at a lower ceiling — a host that fails to start is almost</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-comment">/// always a permanent config error, so fail fast rather than burn cycles.</span>
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-title">StartupCrashWindow</span><span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L27"></a><span class="ln">  27</span>      <span class="hljs-comment">/// Ceiling for startup-crash loops (lower than MaxRestarts).</span>
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-title">StartupCrashMaxRestarts</span><span class="hljs-symbol">:</span> int
<a id="L29"></a><span class="ln">  29</span>    }
<a id="L30"></a><span class="ln">  30</span>  
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-comment">/// Per-session restart tracking state.</span>
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> {
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-comment">/// How many restarts have occurred within the reset window.</span>
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-title">RestartCount</span><span class="hljs-symbol">:</span> int
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-comment">/// When the last restart happened.</span>
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-title">LastRestartAt</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span> option
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-comment">/// When the window started (first restart in current window).</span>
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-title">WindowStart</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span> option
<a id="L39"></a><span class="ln">  39</span>    }
<a id="L40"></a><span class="ln">  40</span>  
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-comment">/// Decision from the restart policy.</span>
<a id="L42"></a><span class="ln">  42</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Decision</span> <span class="hljs-symbol">=</span>
<a id="L44"></a><span class="ln">  44</span>      <span class="hljs-comment">/// Restart the worker after waiting the specified delay.</span>
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Restart</span> <span class="hljs-keyword">of</span> delay<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-comment">/// Give up — too many restarts in the window.</span>
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">GiveUp</span> <span class="hljs-keyword">of</span> <span class="hljs-title">SageFsError</span>
<a id="L48"></a><span class="ln">  48</span>  
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-keyword">let</span> emptyState <span class="hljs-symbol">:</span> <span class="hljs-title">State</span> <span class="hljs-symbol">=</span> {
<a id="L50"></a><span class="ln">  50</span>      <span class="hljs-title">RestartCount</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-title">LastRestartAt</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-title">WindowStart</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L53"></a><span class="ln">  53</span>    }
<a id="L54"></a><span class="ln">  54</span>  
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-keyword">let</span> defaultPolicy <span class="hljs-symbol">:</span> <span class="hljs-title">Policy</span> <span class="hljs-symbol">=</span> {
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-title">MaxRestarts</span> <span class="hljs-symbol">=</span> <span class="hljs-number">5</span>
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-title">BackoffBase</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.restartBaseBackoff
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-title">BackoffMax</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.restartMaxBackoff
<a id="L59"></a><span class="ln">  59</span>      <span class="hljs-title">ResetWindow</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.restartCountResetWindow
<a id="L60"></a><span class="ln">  60</span>      <span class="hljs-title">StartupCrashWindow</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.restartStartupCrashWindow
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-title">StartupCrashMaxRestarts</span> <span class="hljs-symbol">=</span> <span class="hljs-number">3</span>
<a id="L62"></a><span class="ln">  62</span>    }
<a id="L63"></a><span class="ln">  63</span>  
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-comment">/// Calculate the backoff delay for a given restart count.</span>
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-comment">/// Exponential: base * 2^(count-1), capped at max.</span>
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-keyword">let</span> nextBackoff (policy<span class="hljs-symbol">:</span> <span class="hljs-title">Policy</span>) (restartCount<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">=</span>
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-keyword">match</span> restartCount <span class="hljs-symbol">&lt;=</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L68"></a><span class="ln">  68</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> policy.<span class="hljs-title">BackoffBase</span>
<a id="L69"></a><span class="ln">  69</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L70"></a><span class="ln">  70</span>        <span class="hljs-keyword">let</span> exponent <span class="hljs-symbol">=</span> min restartCount <span class="hljs-number">20</span>
<a id="L71"></a><span class="ln">  71</span>        <span class="hljs-keyword">let</span> multiplier <span class="hljs-symbol">=</span> <span class="hljs-title">Math</span>.<span class="hljs-title">Pow</span>(<span class="hljs-number">2.0</span>, float (exponent <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>))
<a id="L72"></a><span class="ln">  72</span>        <span class="hljs-keyword">let</span> delay <span class="hljs-symbol">=</span> policy.<span class="hljs-title">BackoffBase</span>.<span class="hljs-title">TotalMilliseconds</span> <span class="hljs-symbol">*</span> multiplier
<a id="L73"></a><span class="ln">  73</span>        <span class="hljs-keyword">let</span> capped <span class="hljs-symbol">=</span> min delay policy.<span class="hljs-title">BackoffMax</span>.<span class="hljs-title">TotalMilliseconds</span>
<a id="L74"></a><span class="ln">  74</span>        <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(capped)
<a id="L75"></a><span class="ln">  75</span>  
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-comment">/// The seed a jittered delay is drawn from. A single-case union, so a seed is never mistaken for a</span>
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-comment">/// count, a pid or a delay. The caller supplies it (a hash of the session id and the crash time is</span>
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-comment">/// enough), which keeps the policy pure: the same seed always gives the same delay.</span>
<a id="L79"></a><span class="ln">  79</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Struct</span><span class="hljs-symbol">&gt;</span>]
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">JitterSeed</span> <span class="hljs-symbol">=</span> <span class="hljs-title">JitterSeed</span> <span class="hljs-keyword">of</span> int64
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-comment">/// The lowest a jittered delay may fall, as a fraction of the computed delay. Jitter spreads a delay</span>
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-comment">/// over [MinDelayFraction, 1] of itself: half the delay is the most it may be shortened, and it is</span>
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-comment">/// never lengthened, so the exponential schedule and the cap still hold. A band of +/-20% was only</span>
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-comment">/// about 200ms on a 1s first delay, which barely breaks a herd, and at the cap the upward half was</span>
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-comment">/// clamped so delays piled up on the cap itself.</span>
<a id="L87"></a><span class="ln">  87</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">MinDelayFraction</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0.5</span>
<a id="L89"></a><span class="ln">  89</span>  
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-comment">/// How many bits the sample keeps. A double holds exactly 53 bits of mantissa, so a 53 bit integer</span>
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-comment">/// over 2^53 is uniform in [0, 1) and never reaches 1.</span>
<a id="L92"></a><span class="ln">  92</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> <span class="hljs-title">SampleBits</span> <span class="hljs-symbol">=</span> <span class="hljs-number">53</span>
<a id="L94"></a><span class="ln">  94</span>  
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-comment">/// A number in [0, 1) that is a pure function of the seed. SplitMix64&#39;s finalizer, so seeds that</span>
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-comment">/// differ by one (session ids in a row) land far apart rather than next to each other.</span>
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-keyword">let</span> jitterSample (<span class="hljs-title">JitterSeed</span> seed) <span class="hljs-symbol">:</span> float <span class="hljs-symbol">=</span>
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-keyword">let</span> step1 <span class="hljs-symbol">=</span> uint64 seed <span class="hljs-symbol">+</span> <span class="hljs-number">0x9E3779B97F4A7C15UL</span>
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-keyword">let</span> step2 <span class="hljs-symbol">=</span> (step1 <span class="hljs-symbol">^^^</span> (step1 <span class="hljs-symbol">&gt;&gt;&gt;</span> <span class="hljs-number">30</span>)) <span class="hljs-symbol">*</span> <span class="hljs-number">0xBF58476D1CE4E5B9UL</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-keyword">let</span> step3 <span class="hljs-symbol">=</span> (step2 <span class="hljs-symbol">^^^</span> (step2 <span class="hljs-symbol">&gt;&gt;&gt;</span> <span class="hljs-number">27</span>)) <span class="hljs-symbol">*</span> <span class="hljs-number">0x94D049BB133111EBUL</span>
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-keyword">let</span> mixed <span class="hljs-symbol">=</span> step3 <span class="hljs-symbol">^^^</span> (step3 <span class="hljs-symbol">&gt;&gt;&gt;</span> <span class="hljs-number">31</span>)
<a id="L102"></a><span class="ln"> 102</span>      float (mixed <span class="hljs-symbol">&gt;&gt;&gt;</span> (<span class="hljs-number">64</span> <span class="hljs-symbol">-</span> <span class="hljs-title">SampleBits</span>)) <span class="hljs-symbol">/</span> float (<span class="hljs-number">1UL</span> <span class="hljs-symbol">&lt;&lt;&lt;</span> <span class="hljs-title">SampleBits</span>)
<a id="L103"></a><span class="ln"> 103</span>  
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-comment">/// Spread a delay so sessions whose workers died together do not all retry at the same instant.</span>
<a id="L105"></a><span class="ln"> 105</span>    <span class="hljs-comment">/// The result is within [MinDelayFraction * delay, min(delay, cap)]: never below half the delay and</span>
<a id="L106"></a><span class="ln"> 106</span>    <span class="hljs-comment">/// never above the delay or the policy cap. Pure: the same seed and delay always give the same result.</span>
<a id="L107"></a><span class="ln"> 107</span>    <span class="hljs-keyword">let</span> withJitter (policy<span class="hljs-symbol">:</span> <span class="hljs-title">Policy</span>) (seed<span class="hljs-symbol">:</span> <span class="hljs-title">JitterSeed</span>) (delay<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">=</span>
<a id="L108"></a><span class="ln"> 108</span>      <span class="hljs-keyword">let</span> keptFraction <span class="hljs-symbol">=</span> <span class="hljs-title">MinDelayFraction</span> <span class="hljs-symbol">+</span> (<span class="hljs-number">1.0</span> <span class="hljs-symbol">-</span> <span class="hljs-title">MinDelayFraction</span>) <span class="hljs-symbol">*</span> jitterSample seed
<a id="L109"></a><span class="ln"> 109</span>      <span class="hljs-keyword">let</span> jitteredMs <span class="hljs-symbol">=</span> delay.<span class="hljs-title">TotalMilliseconds</span> <span class="hljs-symbol">*</span> keptFraction
<a id="L110"></a><span class="ln"> 110</span>      <span class="hljs-keyword">let</span> boundedMs <span class="hljs-symbol">=</span> max <span class="hljs-number">0.0</span> (min jitteredMs policy.<span class="hljs-title">BackoffMax</span>.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L111"></a><span class="ln"> 111</span>      <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span> boundedMs
<a id="L112"></a><span class="ln"> 112</span>  
<a id="L113"></a><span class="ln"> 113</span>    <span class="hljs-comment">/// Should we restart? Pure function: policy + state + current time → decision + new state.</span>
<a id="L114"></a><span class="ln"> 114</span>    <span class="hljs-comment">///</span>
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-comment">/// Rules:</span>
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-comment">/// 1. If the reset window has expired since the first restart, counts reset to zero.</span>
<a id="L117"></a><span class="ln"> 117</span>    <span class="hljs-comment">/// 2. Circuit breaker: if the previous crash was a STARTUP crash (within</span>
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-comment">///    StartupCrashWindow of the prior restart), the ceiling drops to</span>
<a id="L119"></a><span class="ln"> 119</span>    <span class="hljs-comment">///    StartupCrashMaxRestarts and the backoff multiplies by 4x.</span>
<a id="L120"></a><span class="ln"> 120</span>    <span class="hljs-comment">/// 3. If restart count has reached the (effective) max, give up.</span>
<a id="L121"></a><span class="ln"> 121</span>    <span class="hljs-comment">/// 4. Otherwise, restart with exponential backoff delay.</span>
<a id="L122"></a><span class="ln"> 122</span>    <span class="hljs-keyword">let</span> decide
<a id="L123"></a><span class="ln"> 123</span>      (policy<span class="hljs-symbol">:</span> <span class="hljs-title">Policy</span>)
<a id="L124"></a><span class="ln"> 124</span>      (state<span class="hljs-symbol">:</span> <span class="hljs-title">State</span>)
<a id="L125"></a><span class="ln"> 125</span>      (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>)
<a id="L126"></a><span class="ln"> 126</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">Decision</span> <span class="hljs-symbol">*</span> <span class="hljs-title">State</span> <span class="hljs-symbol">=</span>
<a id="L127"></a><span class="ln"> 127</span>      <span class="hljs-comment">// Check if the restart window has expired — reset count if so</span>
<a id="L128"></a><span class="ln"> 128</span>      <span class="hljs-keyword">let</span> effectiveState <span class="hljs-symbol">=</span>
<a id="L129"></a><span class="ln"> 129</span>        <span class="hljs-keyword">match</span> state.<span class="hljs-title">WindowStart</span> <span class="hljs-keyword">with</span>
<a id="L130"></a><span class="ln"> 130</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> start <span class="hljs-keyword">when</span> (now <span class="hljs-symbol">-</span> start) <span class="hljs-symbol">&gt;</span> policy.<span class="hljs-title">ResetWindow</span> <span class="hljs-symbol">-&gt;</span>
<a id="L131"></a><span class="ln"> 131</span>          emptyState
<a id="L132"></a><span class="ln"> 132</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> state
<a id="L133"></a><span class="ln"> 133</span>  
<a id="L134"></a><span class="ln"> 134</span>      <span class="hljs-comment">// Circuit breaker: is this a startup-crash loop? The previous restart was</span>
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-comment">// recent (within StartupCrashWindow of now) — the host keeps dying right</span>
<a id="L136"></a><span class="ln"> 136</span>      <span class="hljs-comment">// after starting.</span>
<a id="L137"></a><span class="ln"> 137</span>      <span class="hljs-keyword">let</span> isStartupCrash <span class="hljs-symbol">=</span>
<a id="L138"></a><span class="ln"> 138</span>        <span class="hljs-keyword">match</span> effectiveState.<span class="hljs-title">LastRestartAt</span> <span class="hljs-keyword">with</span>
<a id="L139"></a><span class="ln"> 139</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> last <span class="hljs-keyword">when</span> (now <span class="hljs-symbol">-</span> last) <span class="hljs-symbol">&lt;=</span> policy.<span class="hljs-title">StartupCrashWindow</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L140"></a><span class="ln"> 140</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L141"></a><span class="ln"> 141</span>  
<a id="L142"></a><span class="ln"> 142</span>      <span class="hljs-keyword">let</span> maxRestarts <span class="hljs-symbol">=</span>
<a id="L143"></a><span class="ln"> 143</span>        <span class="hljs-keyword">match</span> isStartupCrash <span class="hljs-keyword">with</span>
<a id="L144"></a><span class="ln"> 144</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> min policy.<span class="hljs-title">StartupCrashMaxRestarts</span> policy.<span class="hljs-title">MaxRestarts</span>
<a id="L145"></a><span class="ln"> 145</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> policy.<span class="hljs-title">MaxRestarts</span>
<a id="L146"></a><span class="ln"> 146</span>  
<a id="L147"></a><span class="ln"> 147</span>      <span class="hljs-keyword">match</span> effectiveState.<span class="hljs-title">RestartCount</span> <span class="hljs-symbol">&gt;=</span> maxRestarts <span class="hljs-keyword">with</span>
<a id="L148"></a><span class="ln"> 148</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L149"></a><span class="ln"> 149</span>        <span class="hljs-keyword">let</span> error <span class="hljs-symbol">=</span>
<a id="L150"></a><span class="ln"> 150</span>          <span class="hljs-title">SageFsError</span>.<span class="hljs-title">RestartLimitExceeded</span>(
<a id="L151"></a><span class="ln"> 151</span>            effectiveState.<span class="hljs-title">RestartCount</span>,
<a id="L152"></a><span class="ln"> 152</span>            policy.<span class="hljs-title">ResetWindow</span>.<span class="hljs-title">TotalMinutes</span>)
<a id="L153"></a><span class="ln"> 153</span>        <span class="hljs-title">Decision</span>.<span class="hljs-title">GiveUp</span> error, effectiveState
<a id="L154"></a><span class="ln"> 154</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L155"></a><span class="ln"> 155</span>        <span class="hljs-keyword">let</span> newCount <span class="hljs-symbol">=</span> effectiveState.<span class="hljs-title">RestartCount</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L156"></a><span class="ln"> 156</span>        <span class="hljs-comment">// Startup crashes back off at a fixed 4x base (circuit breaker): the</span>
<a id="L157"></a><span class="ln"> 157</span>        <span class="hljs-comment">// second startup-crash backoff is 4x the first (1s -&gt; 4s), not 2x.</span>
<a id="L158"></a><span class="ln"> 158</span>        <span class="hljs-keyword">let</span> delay <span class="hljs-symbol">=</span>
<a id="L159"></a><span class="ln"> 159</span>          <span class="hljs-keyword">match</span> isStartupCrash <span class="hljs-keyword">with</span>
<a id="L160"></a><span class="ln"> 160</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L161"></a><span class="ln"> 161</span>            <span class="hljs-keyword">let</span> multiplied <span class="hljs-symbol">=</span> policy.<span class="hljs-title">BackoffBase</span>.<span class="hljs-title">TotalMilliseconds</span> <span class="hljs-symbol">*</span> <span class="hljs-number">4.0</span>
<a id="L162"></a><span class="ln"> 162</span>            <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(min multiplied policy.<span class="hljs-title">BackoffMax</span>.<span class="hljs-title">TotalMilliseconds</span>)
<a id="L163"></a><span class="ln"> 163</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> nextBackoff policy newCount
<a id="L164"></a><span class="ln"> 164</span>        <span class="hljs-keyword">let</span> newState <span class="hljs-symbol">=</span> {
<a id="L165"></a><span class="ln"> 165</span>          <span class="hljs-title">RestartCount</span> <span class="hljs-symbol">=</span> newCount
<a id="L166"></a><span class="ln"> 166</span>          <span class="hljs-title">LastRestartAt</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> now
<a id="L167"></a><span class="ln"> 167</span>          <span class="hljs-title">WindowStart</span> <span class="hljs-symbol">=</span>
<a id="L168"></a><span class="ln"> 168</span>            <span class="hljs-keyword">match</span> effectiveState.<span class="hljs-title">WindowStart</span> <span class="hljs-keyword">with</span>
<a id="L169"></a><span class="ln"> 169</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> now
<a id="L170"></a><span class="ln"> 170</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-keyword">as</span> ws <span class="hljs-symbol">-&gt;</span> ws
<a id="L171"></a><span class="ln"> 171</span>        }
<a id="L172"></a><span class="ln"> 172</span>        <span class="hljs-title">Decision</span>.<span class="hljs-title">Restart</span> delay, newState
<a id="L173"></a><span class="ln"> 173</span>  
<a id="L174"></a><span class="ln"> 174</span>    <span class="hljs-comment">/// `decide`, with the restart delay spread by `withJitter`. The next state and the give-up decision</span>
<a id="L175"></a><span class="ln"> 175</span>    <span class="hljs-comment">/// are exactly what `decide` returns: jitter only moves the delay, never the count or the window.</span>
<a id="L176"></a><span class="ln"> 176</span>    <span class="hljs-keyword">let</span> decideWithJitter
<a id="L177"></a><span class="ln"> 177</span>      (policy<span class="hljs-symbol">:</span> <span class="hljs-title">Policy</span>)
<a id="L178"></a><span class="ln"> 178</span>      (seed<span class="hljs-symbol">:</span> <span class="hljs-title">JitterSeed</span>)
<a id="L179"></a><span class="ln"> 179</span>      (state<span class="hljs-symbol">:</span> <span class="hljs-title">State</span>)
<a id="L180"></a><span class="ln"> 180</span>      (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>)
<a id="L181"></a><span class="ln"> 181</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">Decision</span> <span class="hljs-symbol">*</span> <span class="hljs-title">State</span> <span class="hljs-symbol">=</span>
<a id="L182"></a><span class="ln"> 182</span>      <span class="hljs-keyword">let</span> decision, newState <span class="hljs-symbol">=</span> decide policy state now
<a id="L183"></a><span class="ln"> 183</span>      <span class="hljs-keyword">match</span> decision <span class="hljs-keyword">with</span>
<a id="L184"></a><span class="ln"> 184</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">Restart</span> delay <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">Restart</span>(withJitter policy seed delay), newState
<a id="L185"></a><span class="ln"> 185</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">GiveUp</span> _ <span class="hljs-symbol">-&gt;</span> decision, newState
<a id="L186"></a><span class="ln"> 186</span>  
</pre></body></html>