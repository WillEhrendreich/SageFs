<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Tests/RestartPolicyTests.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Tests/RestartPolicyTests.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">RestartPolicyTests</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Flip</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">FsCheck</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">FsCheck</span>.<span class="hljs-title">FSharp</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">RestartPolicy</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">SharedGenerators</span>
<a id="L11"></a><span class="ln">  11</span>  
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">let</span> now <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>(<span class="hljs-number">2026</span>, <span class="hljs-number">2</span>, <span class="hljs-number">14</span>, <span class="hljs-number">12</span>, <span class="hljs-number">0</span>, <span class="hljs-number">0</span>)
<a id="L13"></a><span class="ln">  13</span>  
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">let</span> nextBackoffTests <span class="hljs-symbol">=</span> testList <span class="hljs-string">&quot;nextBackoff&quot;</span> [
<a id="L15"></a><span class="ln">  15</span>    test <span class="hljs-string">&quot;count 0 returns base&quot;</span> {
<a id="L16"></a><span class="ln">  16</span>      nextBackoff defaultPolicy <span class="hljs-number">0</span>
<a id="L17"></a><span class="ln">  17</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;base delay&quot;</span> defaultPolicy.<span class="hljs-title">BackoffBase</span>
<a id="L18"></a><span class="ln">  18</span>    }
<a id="L19"></a><span class="ln">  19</span>    test <span class="hljs-string">&quot;count 1 returns base (2^0 = 1)&quot;</span> {
<a id="L20"></a><span class="ln">  20</span>      nextBackoff defaultPolicy <span class="hljs-number">1</span>
<a id="L21"></a><span class="ln">  21</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;1s&quot;</span> defaultPolicy.<span class="hljs-title">BackoffBase</span>
<a id="L22"></a><span class="ln">  22</span>    }
<a id="L23"></a><span class="ln">  23</span>    test <span class="hljs-string">&quot;count 2 returns 2s (2^1)&quot;</span> {
<a id="L24"></a><span class="ln">  24</span>      nextBackoff defaultPolicy <span class="hljs-number">2</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;2s&quot;</span> (defaultPolicy.<span class="hljs-title">BackoffBase</span> <span class="hljs-symbol">*</span> <span class="hljs-number">2.0</span>)
<a id="L26"></a><span class="ln">  26</span>    }
<a id="L27"></a><span class="ln">  27</span>    test <span class="hljs-string">&quot;count 3 returns 4s (2^2)&quot;</span> {
<a id="L28"></a><span class="ln">  28</span>      nextBackoff defaultPolicy <span class="hljs-number">3</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;4s&quot;</span> (defaultPolicy.<span class="hljs-title">BackoffBase</span> <span class="hljs-symbol">*</span> <span class="hljs-number">4.0</span>)
<a id="L30"></a><span class="ln">  30</span>    }
<a id="L31"></a><span class="ln">  31</span>    test <span class="hljs-string">&quot;count 4 returns 8s (2^3)&quot;</span> {
<a id="L32"></a><span class="ln">  32</span>      nextBackoff defaultPolicy <span class="hljs-number">4</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;8s&quot;</span> (defaultPolicy.<span class="hljs-title">BackoffBase</span> <span class="hljs-symbol">*</span> <span class="hljs-number">8.0</span>)
<a id="L34"></a><span class="ln">  34</span>    }
<a id="L35"></a><span class="ln">  35</span>    test <span class="hljs-string">&quot;count 5 returns 16s (2^4)&quot;</span> {
<a id="L36"></a><span class="ln">  36</span>      nextBackoff defaultPolicy <span class="hljs-number">5</span>
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;16s&quot;</span> (defaultPolicy.<span class="hljs-title">BackoffBase</span> <span class="hljs-symbol">*</span> <span class="hljs-number">16.0</span>)
<a id="L38"></a><span class="ln">  38</span>    }
<a id="L39"></a><span class="ln">  39</span>    test <span class="hljs-string">&quot;count 6 returns 30s (capped)&quot;</span> {
<a id="L40"></a><span class="ln">  40</span>      nextBackoff defaultPolicy <span class="hljs-number">6</span>
<a id="L41"></a><span class="ln">  41</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;capped at 30s&quot;</span> defaultPolicy.<span class="hljs-title">BackoffMax</span>
<a id="L42"></a><span class="ln">  42</span>    }
<a id="L43"></a><span class="ln">  43</span>    test <span class="hljs-string">&quot;very high count still capped&quot;</span> {
<a id="L44"></a><span class="ln">  44</span>      nextBackoff defaultPolicy <span class="hljs-number">100</span>
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;still 30s&quot;</span> defaultPolicy.<span class="hljs-title">BackoffMax</span>
<a id="L46"></a><span class="ln">  46</span>    }
<a id="L47"></a><span class="ln">  47</span>  ]
<a id="L48"></a><span class="ln">  48</span>  
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-keyword">let</span> decideTests <span class="hljs-symbol">=</span> testList <span class="hljs-string">&quot;decide&quot;</span> [
<a id="L50"></a><span class="ln">  50</span>    test <span class="hljs-string">&quot;first restart allowed with 1s delay&quot;</span> {
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-keyword">let</span> decision, newState <span class="hljs-symbol">=</span> decide defaultPolicy emptyState now
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-keyword">match</span> decision <span class="hljs-keyword">with</span>
<a id="L53"></a><span class="ln">  53</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">Restart</span> delay <span class="hljs-symbol">-&gt;</span>
<a id="L54"></a><span class="ln">  54</span>        <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;1s delay&quot;</span> defaultPolicy.<span class="hljs-title">BackoffBase</span> delay
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">GiveUp</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L56"></a><span class="ln">  56</span>        failtest <span class="hljs-string">&quot;should restart, not give up&quot;</span>
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;count is 1&quot;</span> <span class="hljs-number">1</span> newState.<span class="hljs-title">RestartCount</span>
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;window started&quot;</span> (<span class="hljs-title">Some</span> now) newState.<span class="hljs-title">WindowStart</span>
<a id="L59"></a><span class="ln">  59</span>    }
<a id="L60"></a><span class="ln">  60</span>  
<a id="L61"></a><span class="ln">  61</span>    test <span class="hljs-string">&quot;successive restarts increase backoff&quot;</span> {
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-comment">// Restarts spaced beyond the startup-crash window (10s) are steady-state</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-comment">// crashes: backoff grows 2x (1s -&gt; 2s). (Rapid restarts within the window</span>
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-comment">// hit the circuit breaker and back off 4x — covered by</span>
<a id="L65"></a><span class="ln">  65</span>      <span class="hljs-comment">// RestartPolicyCircuitBreakerTests.)</span>
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-keyword">let</span> _, s1 <span class="hljs-symbol">=</span> decide defaultPolicy emptyState now
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-keyword">let</span> d2, s2 <span class="hljs-symbol">=</span> decide defaultPolicy s1 (now <span class="hljs-symbol">+</span> <span class="hljs-title">TestTimeouts</span>.crashGapSpaced)
<a id="L68"></a><span class="ln">  68</span>      <span class="hljs-keyword">match</span> d2 <span class="hljs-keyword">with</span>
<a id="L69"></a><span class="ln">  69</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">Restart</span> delay <span class="hljs-symbol">-&gt;</span>
<a id="L70"></a><span class="ln">  70</span>        <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;2s delay&quot;</span> (defaultPolicy.<span class="hljs-title">BackoffBase</span> <span class="hljs-symbol">*</span> <span class="hljs-number">2.0</span>) delay
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">GiveUp</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L72"></a><span class="ln">  72</span>        failtest <span class="hljs-string">&quot;should restart&quot;</span>
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;count is 2&quot;</span> <span class="hljs-number">2</span> s2.<span class="hljs-title">RestartCount</span>
<a id="L74"></a><span class="ln">  74</span>    }
<a id="L75"></a><span class="ln">  75</span>  
<a id="L76"></a><span class="ln">  76</span>    test <span class="hljs-string">&quot;gives up after max restarts&quot;</span> {
<a id="L77"></a><span class="ln">  77</span>      <span class="hljs-comment">// Steady-state restarts (spaced beyond the startup window) hit the full</span>
<a id="L78"></a><span class="ln">  78</span>      <span class="hljs-comment">// MaxRestarts ceiling of 5.</span>
<a id="L79"></a><span class="ln">  79</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> state <span class="hljs-symbol">=</span> emptyState
<a id="L80"></a><span class="ln">  80</span>      <span class="hljs-keyword">for</span> i <span class="hljs-keyword">in</span> <span class="hljs-number">1..5</span> <span class="hljs-keyword">do</span>
<a id="L81"></a><span class="ln">  81</span>        <span class="hljs-keyword">let</span> _, s <span class="hljs-symbol">=</span> decide defaultPolicy state (now <span class="hljs-symbol">+</span> <span class="hljs-title">TestTimeouts</span>.crashGapSpaced <span class="hljs-symbol">*</span> float i)
<a id="L82"></a><span class="ln">  82</span>        state <span class="hljs-symbol">&lt;-</span> s
<a id="L83"></a><span class="ln">  83</span>      <span class="hljs-keyword">let</span> decision, _ <span class="hljs-symbol">=</span> decide defaultPolicy state (now <span class="hljs-symbol">+</span> <span class="hljs-title">TestTimeouts</span>.crashGapSpaced <span class="hljs-symbol">*</span> <span class="hljs-number">6.0</span>)
<a id="L84"></a><span class="ln">  84</span>      <span class="hljs-keyword">match</span> decision <span class="hljs-keyword">with</span>
<a id="L85"></a><span class="ln">  85</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">GiveUp</span> error <span class="hljs-symbol">-&gt;</span>
<a id="L86"></a><span class="ln">  86</span>        <span class="hljs-keyword">let</span> desc <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsError</span>.describe error
<a id="L87"></a><span class="ln">  87</span>        <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;mentions count&quot;</span> <span class="hljs-string">&quot;5&quot;</span> desc
<a id="L88"></a><span class="ln">  88</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">Restart</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L89"></a><span class="ln">  89</span>        failtest <span class="hljs-string">&quot;should give up after max restarts&quot;</span>
<a id="L90"></a><span class="ln">  90</span>    }
<a id="L91"></a><span class="ln">  91</span>  
<a id="L92"></a><span class="ln">  92</span>    test <span class="hljs-string">&quot;window reset allows restart after cooldown&quot;</span> {
<a id="L93"></a><span class="ln">  93</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> state <span class="hljs-symbol">=</span> emptyState
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-keyword">for</span> i <span class="hljs-keyword">in</span> <span class="hljs-number">1..5</span> <span class="hljs-keyword">do</span>
<a id="L95"></a><span class="ln">  95</span>        <span class="hljs-keyword">let</span> _, s <span class="hljs-symbol">=</span> decide defaultPolicy state (now <span class="hljs-symbol">+</span> <span class="hljs-title">TestTimeouts</span>.crashGapSpaced <span class="hljs-symbol">*</span> float i)
<a id="L96"></a><span class="ln">  96</span>        state <span class="hljs-symbol">&lt;-</span> s
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-comment">// 6 minutes later — beyond the 5 minute reset window</span>
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-keyword">let</span> decision, newState <span class="hljs-symbol">=</span>
<a id="L99"></a><span class="ln">  99</span>        decide defaultPolicy state (now <span class="hljs-symbol">+</span> <span class="hljs-title">TestTimeouts</span>.quietPastResetWindow)
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-keyword">match</span> decision <span class="hljs-keyword">with</span>
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">Restart</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L102"></a><span class="ln"> 102</span>        <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;count reset to 1&quot;</span> <span class="hljs-number">1</span> newState.<span class="hljs-title">RestartCount</span>
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">GiveUp</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L104"></a><span class="ln"> 104</span>        failtest <span class="hljs-string">&quot;window should have reset&quot;</span>
<a id="L105"></a><span class="ln"> 105</span>    }
<a id="L106"></a><span class="ln"> 106</span>  
<a id="L107"></a><span class="ln"> 107</span>    test <span class="hljs-string">&quot;window start is preserved across restarts&quot;</span> {
<a id="L108"></a><span class="ln"> 108</span>      <span class="hljs-keyword">let</span> _, s1 <span class="hljs-symbol">=</span> decide defaultPolicy emptyState now
<a id="L109"></a><span class="ln"> 109</span>      <span class="hljs-keyword">let</span> _, s2 <span class="hljs-symbol">=</span> decide defaultPolicy s1 (now <span class="hljs-symbol">+</span> <span class="hljs-title">TestTimeouts</span>.crashGapRapid)
<a id="L110"></a><span class="ln"> 110</span>      <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;window start unchanged&quot;</span> (<span class="hljs-title">Some</span> now) s2.<span class="hljs-title">WindowStart</span>
<a id="L111"></a><span class="ln"> 111</span>    }
<a id="L112"></a><span class="ln"> 112</span>  ]
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>  <span class="hljs-keyword">let</span> propertyTests <span class="hljs-symbol">=</span> testList <span class="hljs-string">&quot;properties&quot;</span> [
<a id="L115"></a><span class="ln"> 115</span>    testPropertyWithConfig propConfig <span class="hljs-string">&quot;nextBackoff is monotonically non-decreasing&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L116"></a><span class="ln"> 116</span>      <span class="hljs-keyword">fun</span> (<span class="hljs-title">PositiveInt</span> a) (<span class="hljs-title">PositiveInt</span> b) <span class="hljs-symbol">-&gt;</span>
<a id="L117"></a><span class="ln"> 117</span>        <span class="hljs-keyword">let</span> lo <span class="hljs-symbol">=</span> min a b
<a id="L118"></a><span class="ln"> 118</span>        <span class="hljs-keyword">let</span> hi <span class="hljs-symbol">=</span> max a b
<a id="L119"></a><span class="ln"> 119</span>        <span class="hljs-keyword">let</span> loDelay <span class="hljs-symbol">=</span> nextBackoff defaultPolicy lo
<a id="L120"></a><span class="ln"> 120</span>        <span class="hljs-keyword">let</span> hiDelay <span class="hljs-symbol">=</span> nextBackoff defaultPolicy hi
<a id="L121"></a><span class="ln"> 121</span>        (hiDelay, loDelay) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isGreaterThanOrEqual <span class="hljs-string">&quot;higher count =&gt; higher or equal delay&quot;</span>
<a id="L122"></a><span class="ln"> 122</span>  
<a id="L123"></a><span class="ln"> 123</span>    testPropertyWithConfig propConfig <span class="hljs-string">&quot;nextBackoff never exceeds BackoffMax&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L124"></a><span class="ln"> 124</span>      <span class="hljs-keyword">fun</span> (<span class="hljs-title">NonNegativeInt</span> count) <span class="hljs-symbol">-&gt;</span>
<a id="L125"></a><span class="ln"> 125</span>        <span class="hljs-keyword">let</span> delay <span class="hljs-symbol">=</span> nextBackoff defaultPolicy count
<a id="L126"></a><span class="ln"> 126</span>        (defaultPolicy.<span class="hljs-title">BackoffMax</span>, delay) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isGreaterThanOrEqual <span class="hljs-string">&quot;capped at max&quot;</span>
<a id="L127"></a><span class="ln"> 127</span>  
<a id="L128"></a><span class="ln"> 128</span>    testPropertyWithConfig propConfig <span class="hljs-string">&quot;nextBackoff is always positive&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L129"></a><span class="ln"> 129</span>      <span class="hljs-keyword">fun</span> (<span class="hljs-title">NonNegativeInt</span> count) <span class="hljs-symbol">-&gt;</span>
<a id="L130"></a><span class="ln"> 130</span>        <span class="hljs-keyword">let</span> delay <span class="hljs-symbol">=</span> nextBackoff defaultPolicy count
<a id="L131"></a><span class="ln"> 131</span>        (delay.<span class="hljs-title">TotalMilliseconds</span>, <span class="hljs-number">0.0</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isGreaterThan <span class="hljs-string">&quot;positive delay&quot;</span>
<a id="L132"></a><span class="ln"> 132</span>  
<a id="L133"></a><span class="ln"> 133</span>    testPropertyWithConfig propConfig <span class="hljs-string">&quot;decide: restart count increases monotonically&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L134"></a><span class="ln"> 134</span>      <span class="hljs-keyword">fun</span> (<span class="hljs-title">PositiveInt</span> n) <span class="hljs-symbol">-&gt;</span>
<a id="L135"></a><span class="ln"> 135</span>        <span class="hljs-comment">// Cap at the startup-crash ceiling (3) — beyond that the circuit</span>
<a id="L136"></a><span class="ln"> 136</span>        <span class="hljs-comment">// breaker gives up (count stops increasing), which is correct.</span>
<a id="L137"></a><span class="ln"> 137</span>        <span class="hljs-keyword">let</span> steps <span class="hljs-symbol">=</span> min n <span class="hljs-number">3</span>
<a id="L138"></a><span class="ln"> 138</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> state <span class="hljs-symbol">=</span> emptyState
<a id="L139"></a><span class="ln"> 139</span>        <span class="hljs-keyword">for</span> i <span class="hljs-keyword">in</span> <span class="hljs-number">1..steps</span> <span class="hljs-keyword">do</span>
<a id="L140"></a><span class="ln"> 140</span>          <span class="hljs-keyword">let</span> _, s <span class="hljs-symbol">=</span> decide defaultPolicy state (now.<span class="hljs-title">AddSeconds</span>(float i))
<a id="L141"></a><span class="ln"> 141</span>          (s.<span class="hljs-title">RestartCount</span>, state.<span class="hljs-title">RestartCount</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isGreaterThan <span class="hljs-string">&quot;count increases&quot;</span>
<a id="L142"></a><span class="ln"> 142</span>          state <span class="hljs-symbol">&lt;-</span> s
<a id="L143"></a><span class="ln"> 143</span>  
<a id="L144"></a><span class="ln"> 144</span>    testPropertyWithConfig propConfig <span class="hljs-string">&quot;decide: window reset allows fresh restarts&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L145"></a><span class="ln"> 145</span>      <span class="hljs-keyword">fun</span> (<span class="hljs-title">PositiveInt</span> extraMinutes) <span class="hljs-symbol">-&gt;</span>
<a id="L146"></a><span class="ln"> 146</span>        <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> state <span class="hljs-symbol">=</span> emptyState
<a id="L147"></a><span class="ln"> 147</span>        <span class="hljs-keyword">for</span> i <span class="hljs-keyword">in</span> <span class="hljs-number">1..defaultPolicy.MaxRestarts</span> <span class="hljs-keyword">do</span>
<a id="L148"></a><span class="ln"> 148</span>          <span class="hljs-keyword">let</span> _, s <span class="hljs-symbol">=</span> decide defaultPolicy state (now.<span class="hljs-title">AddSeconds</span>(float i))
<a id="L149"></a><span class="ln"> 149</span>          state <span class="hljs-symbol">&lt;-</span> s
<a id="L150"></a><span class="ln"> 150</span>        <span class="hljs-keyword">let</span> afterWindow <span class="hljs-symbol">=</span> now.<span class="hljs-title">AddMinutes</span>(float (defaultPolicy.<span class="hljs-title">ResetWindow</span>.<span class="hljs-title">TotalMinutes</span> <span class="hljs-symbol">+</span> float extraMinutes))
<a id="L151"></a><span class="ln"> 151</span>        <span class="hljs-keyword">let</span> decision, newState <span class="hljs-symbol">=</span> decide defaultPolicy state afterWindow
<a id="L152"></a><span class="ln"> 152</span>        <span class="hljs-keyword">match</span> decision <span class="hljs-keyword">with</span>
<a id="L153"></a><span class="ln"> 153</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">Restart</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L154"></a><span class="ln"> 154</span>          newState.<span class="hljs-title">RestartCount</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;reset to 1&quot;</span> <span class="hljs-number">1</span>
<a id="L155"></a><span class="ln"> 155</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Decision</span>.<span class="hljs-title">GiveUp</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L156"></a><span class="ln"> 156</span>          failtest <span class="hljs-string">&quot;should have reset window&quot;</span>
<a id="L157"></a><span class="ln"> 157</span>  ]
<a id="L158"></a><span class="ln"> 158</span>  
<a id="L159"></a><span class="ln"> 159</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L160"></a><span class="ln"> 160</span>  <span class="hljs-keyword">let</span> tests <span class="hljs-symbol">=</span> testList <span class="hljs-string">&quot;RestartPolicy&quot;</span> [
<a id="L161"></a><span class="ln"> 161</span>    nextBackoffTests
<a id="L162"></a><span class="ln"> 162</span>    decideTests
<a id="L163"></a><span class="ln"> 163</span>    propertyTests
<a id="L164"></a><span class="ln"> 164</span>  ]
<a id="L165"></a><span class="ln"> 165</span>  
</pre></body></html>