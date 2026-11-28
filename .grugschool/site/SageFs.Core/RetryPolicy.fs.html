<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/RetryPolicy.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/RetryPolicy.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">RetryPolicy</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Measures</span>
<a id="L5"></a><span class="ln">   5</span>  
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">RetryConfig</span> <span class="hljs-symbol">=</span> {
<a id="L7"></a><span class="ln">   7</span>    <span class="hljs-title">MaxRetries</span><span class="hljs-symbol">:</span> int
<a id="L8"></a><span class="ln">   8</span>    <span class="hljs-title">BaseDelayMs</span><span class="hljs-symbol">:</span> int<span class="hljs-symbol">&lt;</span>ms<span class="hljs-symbol">&gt;</span>
<a id="L9"></a><span class="ln">   9</span>  }
<a id="L10"></a><span class="ln">  10</span>  
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">RetryOutcome</span> <span class="hljs-symbol">=</span>
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Success</span>
<a id="L13"></a><span class="ln">  13</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RetryAfter</span> <span class="hljs-keyword">of</span> delayMs<span class="hljs-symbol">:</span> int<span class="hljs-symbol">&lt;</span>ms<span class="hljs-symbol">&gt;</span>
<a id="L14"></a><span class="ln">  14</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">GiveUp</span> <span class="hljs-keyword">of</span> exn
<a id="L15"></a><span class="ln">  15</span>  
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">let</span> defaults <span class="hljs-symbol">=</span> { <span class="hljs-title">MaxRetries</span> <span class="hljs-symbol">=</span> <span class="hljs-number">3</span>; <span class="hljs-title">BaseDelayMs</span> <span class="hljs-symbol">=</span> int <span class="hljs-title">Timeouts</span>.retryBaseDelay.<span class="hljs-title">TotalMilliseconds</span> <span class="hljs-symbol">*</span> <span class="hljs-number">1</span><span class="hljs-symbol">&lt;</span>ms<span class="hljs-symbol">&gt;</span> }
<a id="L17"></a><span class="ln">  17</span>  
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// Calculate backoff with jitter: base * (attempt + 1) &#177; 50%</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-keyword">let</span> backoffMs (config<span class="hljs-symbol">:</span> <span class="hljs-title">RetryConfig</span>) (attempt<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> int<span class="hljs-symbol">&lt;</span>ms<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-keyword">let</span> baseDelay <span class="hljs-symbol">=</span> config.<span class="hljs-title">BaseDelayMs</span> <span class="hljs-symbol">*</span> (attempt <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>)
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-keyword">let</span> jitterRange <span class="hljs-symbol">=</span> baseDelay <span class="hljs-symbol">/</span> <span class="hljs-number">2</span>
<a id="L22"></a><span class="ln">  22</span>    <span class="hljs-keyword">match</span> jitterRange <span class="hljs-symbol">=</span> <span class="hljs-number">0</span><span class="hljs-symbol">&lt;</span>ms<span class="hljs-symbol">&gt;</span> <span class="hljs-keyword">with</span>
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> baseDelay
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> baseDelay <span class="hljs-symbol">-</span> jitterRange <span class="hljs-symbol">+</span> <span class="hljs-title">System</span>.<span class="hljs-title">Random</span>.<span class="hljs-title">Shared</span>.<span class="hljs-title">Next</span>(int jitterRange <span class="hljs-symbol">*</span> <span class="hljs-number">2</span>) <span class="hljs-symbol">*</span> <span class="hljs-number">1</span><span class="hljs-symbol">&lt;</span>ms<span class="hljs-symbol">&gt;</span>
<a id="L25"></a><span class="ln">  25</span>  
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// Whether more retries are available</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-keyword">let</span> shouldRetry (config<span class="hljs-symbol">:</span> <span class="hljs-title">RetryConfig</span>) (attempt<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L28"></a><span class="ln">  28</span>    attempt <span class="hljs-symbol">&lt;</span> config.<span class="hljs-title">MaxRetries</span>
<a id="L29"></a><span class="ln">  29</span>  
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">/// Pure decision: given a retryability predicate, config, attempt number, and exception, decide what to do.</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-keyword">let</span> decide (isRetryable<span class="hljs-symbol">:</span> exn <span class="hljs-symbol">-&gt;</span> bool) (config<span class="hljs-symbol">:</span> <span class="hljs-title">RetryConfig</span>) (attempt<span class="hljs-symbol">:</span> int) (ex<span class="hljs-symbol">:</span> exn) <span class="hljs-symbol">:</span> <span class="hljs-title">RetryOutcome</span> <span class="hljs-symbol">=</span>
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-keyword">match</span> isRetryable ex <span class="hljs-keyword">with</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">GiveUp</span> ex
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-keyword">match</span> shouldRetry config attempt <span class="hljs-keyword">with</span>
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">GiveUp</span> ex
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">RetryAfter</span> (backoffMs config attempt)
<a id="L38"></a><span class="ln">  38</span>  
</pre></body></html>