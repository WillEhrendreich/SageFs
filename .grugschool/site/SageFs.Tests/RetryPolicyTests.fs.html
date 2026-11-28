<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Tests/RetryPolicyTests.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Tests/RetryPolicyTests.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">RetryPolicyTests</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Flip</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">FsCheck</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">RetryPolicy</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">SharedGenerators</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Measures</span>
<a id="L10"></a><span class="ln">  10</span>  
<a id="L11"></a><span class="ln">  11</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">let</span> retryPolicyTests <span class="hljs-symbol">=</span>
<a id="L13"></a><span class="ln">  13</span>    testList <span class="hljs-string">&quot;RetryPolicy&quot;</span> [
<a id="L14"></a><span class="ln">  14</span>      testList <span class="hljs-string">&quot;shouldRetry&quot;</span> [
<a id="L15"></a><span class="ln">  15</span>        test <span class="hljs-string">&quot;allows retry when attempt below max&quot;</span> {
<a id="L16"></a><span class="ln">  16</span>          shouldRetry defaults <span class="hljs-number">0</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;attempt 0 should allow retry&quot;</span>
<a id="L17"></a><span class="ln">  17</span>        }
<a id="L18"></a><span class="ln">  18</span>        test <span class="hljs-string">&quot;allows retry at max minus one&quot;</span> {
<a id="L19"></a><span class="ln">  19</span>          shouldRetry defaults <span class="hljs-number">2</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;attempt 2 should allow retry with max 3&quot;</span>
<a id="L20"></a><span class="ln">  20</span>        }
<a id="L21"></a><span class="ln">  21</span>        test <span class="hljs-string">&quot;disallows retry at max&quot;</span> {
<a id="L22"></a><span class="ln">  22</span>          shouldRetry defaults <span class="hljs-number">3</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;attempt 3 should not allow retry with max 3&quot;</span>
<a id="L23"></a><span class="ln">  23</span>        }
<a id="L24"></a><span class="ln">  24</span>        test <span class="hljs-string">&quot;disallows retry above max&quot;</span> {
<a id="L25"></a><span class="ln">  25</span>          shouldRetry defaults <span class="hljs-number">10</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;attempt 10 should not allow retry&quot;</span>
<a id="L26"></a><span class="ln">  26</span>        }
<a id="L27"></a><span class="ln">  27</span>        test <span class="hljs-string">&quot;custom config with higher max&quot;</span> {
<a id="L28"></a><span class="ln">  28</span>          <span class="hljs-keyword">let</span> config <span class="hljs-symbol">=</span> { <span class="hljs-title">MaxRetries</span> <span class="hljs-symbol">=</span> <span class="hljs-number">5</span>; <span class="hljs-title">BaseDelayMs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">PinnedDurations</span>.retryBaseMs }
<a id="L29"></a><span class="ln">  29</span>          shouldRetry config <span class="hljs-number">4</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;attempt 4 with max 5 should allow&quot;</span>
<a id="L30"></a><span class="ln">  30</span>        }
<a id="L31"></a><span class="ln">  31</span>      ]
<a id="L32"></a><span class="ln">  32</span>      testList <span class="hljs-string">&quot;backoffMs&quot;</span> [
<a id="L33"></a><span class="ln">  33</span>        test <span class="hljs-string">&quot;attempt 0 gives base delay range&quot;</span> {
<a id="L34"></a><span class="ln">  34</span>          <span class="hljs-keyword">let</span> config <span class="hljs-symbol">=</span> { <span class="hljs-title">MaxRetries</span> <span class="hljs-symbol">=</span> <span class="hljs-number">3</span>; <span class="hljs-title">BaseDelayMs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">PinnedDurations</span>.retryBaseMs }
<a id="L35"></a><span class="ln">  35</span>          <span class="hljs-keyword">let</span> delay <span class="hljs-symbol">=</span> backoffMs config <span class="hljs-number">0</span>
<a id="L36"></a><span class="ln">  36</span>          (delay, <span class="hljs-number">50</span><span class="hljs-symbol">&lt;</span>ms<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isGreaterThanOrEqual <span class="hljs-string">&quot;should be at least 50&quot;</span>
<a id="L37"></a><span class="ln">  37</span>          (delay, <span class="hljs-number">150</span><span class="hljs-symbol">&lt;</span>ms<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isLessThan <span class="hljs-string">&quot;should be less than 150&quot;</span>
<a id="L38"></a><span class="ln">  38</span>        }
<a id="L39"></a><span class="ln">  39</span>        test <span class="hljs-string">&quot;attempt 1 gives higher delay range&quot;</span> {
<a id="L40"></a><span class="ln">  40</span>          <span class="hljs-keyword">let</span> config <span class="hljs-symbol">=</span> { <span class="hljs-title">MaxRetries</span> <span class="hljs-symbol">=</span> <span class="hljs-number">3</span>; <span class="hljs-title">BaseDelayMs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">PinnedDurations</span>.retryBaseMs }
<a id="L41"></a><span class="ln">  41</span>          <span class="hljs-keyword">let</span> delay <span class="hljs-symbol">=</span> backoffMs config <span class="hljs-number">1</span>
<a id="L42"></a><span class="ln">  42</span>          (delay, <span class="hljs-number">100</span><span class="hljs-symbol">&lt;</span>ms<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isGreaterThanOrEqual <span class="hljs-string">&quot;should be at least 100&quot;</span>
<a id="L43"></a><span class="ln">  43</span>          (delay, <span class="hljs-number">300</span><span class="hljs-symbol">&lt;</span>ms<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isLessThan <span class="hljs-string">&quot;should be less than 300&quot;</span>
<a id="L44"></a><span class="ln">  44</span>        }
<a id="L45"></a><span class="ln">  45</span>        test <span class="hljs-string">&quot;attempt 2 gives even higher delay range&quot;</span> {
<a id="L46"></a><span class="ln">  46</span>          <span class="hljs-keyword">let</span> config <span class="hljs-symbol">=</span> { <span class="hljs-title">MaxRetries</span> <span class="hljs-symbol">=</span> <span class="hljs-number">3</span>; <span class="hljs-title">BaseDelayMs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">PinnedDurations</span>.retryBaseMs }
<a id="L47"></a><span class="ln">  47</span>          <span class="hljs-keyword">let</span> delay <span class="hljs-symbol">=</span> backoffMs config <span class="hljs-number">2</span>
<a id="L48"></a><span class="ln">  48</span>          (delay, <span class="hljs-number">150</span><span class="hljs-symbol">&lt;</span>ms<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isGreaterThanOrEqual <span class="hljs-string">&quot;should be at least 150&quot;</span>
<a id="L49"></a><span class="ln">  49</span>          (delay, <span class="hljs-number">450</span><span class="hljs-symbol">&lt;</span>ms<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isLessThan <span class="hljs-string">&quot;should be less than 450&quot;</span>
<a id="L50"></a><span class="ln">  50</span>        }
<a id="L51"></a><span class="ln">  51</span>        test <span class="hljs-string">&quot;zero jitter range returns base delay&quot;</span> {
<a id="L52"></a><span class="ln">  52</span>          <span class="hljs-keyword">let</span> config <span class="hljs-symbol">=</span> { <span class="hljs-title">MaxRetries</span> <span class="hljs-symbol">=</span> <span class="hljs-number">3</span>; <span class="hljs-title">BaseDelayMs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">PinnedDurations</span>.retryBaseNoJitterMs }
<a id="L53"></a><span class="ln">  53</span>          <span class="hljs-keyword">let</span> delay <span class="hljs-symbol">=</span> backoffMs config <span class="hljs-number">0</span>
<a id="L54"></a><span class="ln">  54</span>          delay <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;should return exact base delay with no jitter&quot;</span> <span class="hljs-number">1</span><span class="hljs-symbol">&lt;</span>ms<span class="hljs-symbol">&gt;</span>
<a id="L55"></a><span class="ln">  55</span>        }
<a id="L56"></a><span class="ln">  56</span>      ]
<a id="L57"></a><span class="ln">  57</span>      testList <span class="hljs-string">&quot;decide&quot;</span> [
<a id="L58"></a><span class="ln">  58</span>        test <span class="hljs-string">&quot;retryable predicate returns RetryAfter when attempts remain&quot;</span> {
<a id="L59"></a><span class="ln">  59</span>          <span class="hljs-keyword">let</span> ex <span class="hljs-symbol">=</span> exn <span class="hljs-string">&quot;transient error&quot;</span>
<a id="L60"></a><span class="ln">  60</span>          <span class="hljs-keyword">match</span> decide (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>) defaults <span class="hljs-number">0</span> ex <span class="hljs-keyword">with</span>
<a id="L61"></a><span class="ln">  61</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">RetryAfter</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L62"></a><span class="ln">  62</span>          <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;expected RetryAfter but got %A&quot;</span> other
<a id="L63"></a><span class="ln">  63</span>        }
<a id="L64"></a><span class="ln">  64</span>        test <span class="hljs-string">&quot;non-retryable predicate always gives up regardless of attempt&quot;</span> {
<a id="L65"></a><span class="ln">  65</span>          <span class="hljs-keyword">let</span> ex <span class="hljs-symbol">=</span> exn <span class="hljs-string">&quot;permanent error&quot;</span>
<a id="L66"></a><span class="ln">  66</span>          <span class="hljs-keyword">match</span> decide (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>) defaults <span class="hljs-number">0</span> ex <span class="hljs-keyword">with</span>
<a id="L67"></a><span class="ln">  67</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">GiveUp</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L68"></a><span class="ln">  68</span>          <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;expected GiveUp but got %A&quot;</span> other
<a id="L69"></a><span class="ln">  69</span>        }
<a id="L70"></a><span class="ln">  70</span>        test <span class="hljs-string">&quot;retryable predicate gives up when attempts exhausted&quot;</span> {
<a id="L71"></a><span class="ln">  71</span>          <span class="hljs-keyword">let</span> ex <span class="hljs-symbol">=</span> exn <span class="hljs-string">&quot;transient error&quot;</span>
<a id="L72"></a><span class="ln">  72</span>          <span class="hljs-keyword">match</span> decide (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>) defaults defaults.<span class="hljs-title">MaxRetries</span> ex <span class="hljs-keyword">with</span>
<a id="L73"></a><span class="ln">  73</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">GiveUp</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L74"></a><span class="ln">  74</span>          <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;expected GiveUp but got %A&quot;</span> other
<a id="L75"></a><span class="ln">  75</span>        }
<a id="L76"></a><span class="ln">  76</span>        test <span class="hljs-string">&quot;predicate receives the exception&quot;</span> {
<a id="L77"></a><span class="ln">  77</span>          <span class="hljs-keyword">let</span> target <span class="hljs-symbol">=</span> exn <span class="hljs-string">&quot;specific&quot;</span>
<a id="L78"></a><span class="ln">  78</span>          <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> seen <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L79"></a><span class="ln">  79</span>          <span class="hljs-keyword">match</span> decide (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> seen <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Some</span> e; <span class="hljs-literal">false</span>) defaults <span class="hljs-number">0</span> target <span class="hljs-keyword">with</span>
<a id="L80"></a><span class="ln">  80</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">GiveUp</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L81"></a><span class="ln">  81</span>            seen <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;predicate should have seen the exception&quot;</span> (<span class="hljs-title">Some</span> target)
<a id="L82"></a><span class="ln">  82</span>          <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;expected GiveUp but got %A&quot;</span> other
<a id="L83"></a><span class="ln">  83</span>        }
<a id="L84"></a><span class="ln">  84</span>      ]
<a id="L85"></a><span class="ln">  85</span>  
<a id="L86"></a><span class="ln">  86</span>      testList <span class="hljs-string">&quot;properties&quot;</span> [
<a id="L87"></a><span class="ln">  87</span>        testPropertyWithConfig propConfig <span class="hljs-string">&quot;shouldRetry is anti-monotone&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L88"></a><span class="ln">  88</span>          <span class="hljs-keyword">fun</span> (<span class="hljs-title">NonNegativeInt</span> attempt) <span class="hljs-symbol">-&gt;</span>
<a id="L89"></a><span class="ln">  89</span>            <span class="hljs-keyword">match</span> attempt <span class="hljs-keyword">with</span>
<a id="L90"></a><span class="ln">  90</span>            <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L91"></a><span class="ln">  91</span>            <span class="hljs-symbol">|</span> a <span class="hljs-symbol">-&gt;</span>
<a id="L92"></a><span class="ln">  92</span>              <span class="hljs-keyword">match</span> shouldRetry defaults a <span class="hljs-keyword">with</span>
<a id="L93"></a><span class="ln">  93</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> shouldRetry defaults (a <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;anti-monotone&quot;</span>
<a id="L94"></a><span class="ln">  94</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L95"></a><span class="ln">  95</span>  
<a id="L96"></a><span class="ln">  96</span>        testPropertyWithConfig propConfig <span class="hljs-string">&quot;attempt &lt; MaxRetries always allowed&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L97"></a><span class="ln">  97</span>          <span class="hljs-keyword">fun</span> (<span class="hljs-title">NonNegativeInt</span> raw) <span class="hljs-symbol">-&gt;</span>
<a id="L98"></a><span class="ln">  98</span>            <span class="hljs-keyword">let</span> config <span class="hljs-symbol">=</span> { <span class="hljs-title">MaxRetries</span> <span class="hljs-symbol">=</span> <span class="hljs-number">5</span>; <span class="hljs-title">BaseDelayMs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">PinnedDurations</span>.retryBaseMs }
<a id="L99"></a><span class="ln">  99</span>            <span class="hljs-keyword">let</span> attempt <span class="hljs-symbol">=</span> raw <span class="hljs-symbol">%</span> config.<span class="hljs-title">MaxRetries</span>
<a id="L100"></a><span class="ln"> 100</span>            shouldRetry config attempt <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;below max&quot;</span>
<a id="L101"></a><span class="ln"> 101</span>  
<a id="L102"></a><span class="ln"> 102</span>        testPropertyWithConfig propConfig <span class="hljs-string">&quot;attempt &gt;= MaxRetries never allowed&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L103"></a><span class="ln"> 103</span>          <span class="hljs-keyword">fun</span> (<span class="hljs-title">NonNegativeInt</span> extra) <span class="hljs-symbol">-&gt;</span>
<a id="L104"></a><span class="ln"> 104</span>            <span class="hljs-keyword">let</span> config <span class="hljs-symbol">=</span> { <span class="hljs-title">MaxRetries</span> <span class="hljs-symbol">=</span> <span class="hljs-number">3</span>; <span class="hljs-title">BaseDelayMs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">PinnedDurations</span>.retryBaseMs }
<a id="L105"></a><span class="ln"> 105</span>            shouldRetry config (config.<span class="hljs-title">MaxRetries</span> <span class="hljs-symbol">+</span> extra)
<a id="L106"></a><span class="ln"> 106</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;at or above max&quot;</span>
<a id="L107"></a><span class="ln"> 107</span>  
<a id="L108"></a><span class="ln"> 108</span>        testPropertyWithConfig propConfig <span class="hljs-string">&quot;backoffMs is always positive&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L109"></a><span class="ln"> 109</span>          <span class="hljs-keyword">fun</span> (<span class="hljs-title">NonNegativeInt</span> attempt) <span class="hljs-symbol">-&gt;</span>
<a id="L110"></a><span class="ln"> 110</span>            <span class="hljs-keyword">let</span> delay <span class="hljs-symbol">=</span> backoffMs defaults attempt
<a id="L111"></a><span class="ln"> 111</span>            (delay, <span class="hljs-number">0</span><span class="hljs-symbol">&lt;</span>ms<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isGreaterThan <span class="hljs-string">&quot;positive&quot;</span>
<a id="L112"></a><span class="ln"> 112</span>  
<a id="L113"></a><span class="ln"> 113</span>        testPropertyWithConfig propConfig <span class="hljs-string">&quot;non-retryable predicate always gives up&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L114"></a><span class="ln"> 114</span>          <span class="hljs-keyword">fun</span> (<span class="hljs-title">NonNegativeInt</span> attempt) <span class="hljs-symbol">-&gt;</span>
<a id="L115"></a><span class="ln"> 115</span>            <span class="hljs-keyword">let</span> ex <span class="hljs-symbol">=</span> exn <span class="hljs-string">&quot;not retryable&quot;</span>
<a id="L116"></a><span class="ln"> 116</span>            <span class="hljs-keyword">match</span> decide (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>) defaults attempt ex <span class="hljs-keyword">with</span>
<a id="L117"></a><span class="ln"> 117</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">GiveUp</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L118"></a><span class="ln"> 118</span>            <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;expected GiveUp but got %A&quot;</span> other
<a id="L119"></a><span class="ln"> 119</span>  
<a id="L120"></a><span class="ln"> 120</span>        testPropertyWithConfig propConfig <span class="hljs-string">&quot;retryable predicate retries while attempts remain&quot;</span> <span class="hljs-symbol">&lt;|</span>
<a id="L121"></a><span class="ln"> 121</span>          <span class="hljs-keyword">fun</span> (<span class="hljs-title">NonNegativeInt</span> attempt) <span class="hljs-symbol">-&gt;</span>
<a id="L122"></a><span class="ln"> 122</span>            <span class="hljs-keyword">let</span> ex <span class="hljs-symbol">=</span> exn <span class="hljs-string">&quot;retryable&quot;</span>
<a id="L123"></a><span class="ln"> 123</span>            <span class="hljs-keyword">match</span> decide (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>) defaults attempt ex <span class="hljs-keyword">with</span>
<a id="L124"></a><span class="ln"> 124</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">RetryAfter</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L125"></a><span class="ln"> 125</span>              attempt <span class="hljs-symbol">&lt;</span> defaults.<span class="hljs-title">MaxRetries</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;should retry when attempts remain&quot;</span>
<a id="L126"></a><span class="ln"> 126</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">GiveUp</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L127"></a><span class="ln"> 127</span>              attempt <span class="hljs-symbol">&lt;</span> defaults.<span class="hljs-title">MaxRetries</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;should give up when exhausted&quot;</span>
<a id="L128"></a><span class="ln"> 128</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Success</span> <span class="hljs-symbol">-&gt;</span> failwith <span class="hljs-string">&quot;unexpected Success outcome&quot;</span>
<a id="L129"></a><span class="ln"> 129</span>      ]
<a id="L130"></a><span class="ln"> 130</span>    ]
<a id="L131"></a><span class="ln"> 131</span>  
</pre></body></html>