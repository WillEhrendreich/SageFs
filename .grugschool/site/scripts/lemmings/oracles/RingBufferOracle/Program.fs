<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>scripts/lemmings/oracles/RingBufferOracle/Program.fs</title>
<link rel="stylesheet" href="../../../../grug.css">
<link rel="stylesheet" href="../../../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../../../index.html">back to the school</a></p>
<h1>scripts/lemmings/oracles/RingBufferOracle/Program.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">RingBufferOracle</span>.<span class="hljs-title">Program</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>
<a id="L4"></a><span class="ln">   4</span>  
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// Runs the RingBuffer tests the copy carries. Expecto&#39;s own exit code is the verdict, and</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// the run is unfiltered, so a typo in a filter can never turn this green by running nothing.</span>
<a id="L7"></a><span class="ln">   7</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">EntryPoint</span><span class="hljs-symbol">&gt;</span>]
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">let</span> main argv <span class="hljs-symbol">=</span> runTestsInAssemblyWithCLIArgs [] argv
<a id="L9"></a><span class="ln">   9</span>  
</pre></body></html>