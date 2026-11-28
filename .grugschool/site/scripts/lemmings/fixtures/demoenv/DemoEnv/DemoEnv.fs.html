<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>scripts/lemmings/fixtures/demoenv/DemoEnv/DemoEnv.fs</title>
<link rel="stylesheet" href="../../../../../grug.css">
<link rel="stylesheet" href="../../../../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../../../../index.html">back to the school</a></p>
<h1>scripts/lemmings/fixtures/demoenv/DemoEnv/DemoEnv.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">// Pure parsing for the demo-recording environment variables that the Raylib</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">// samples honor: SAGEFS_DEMO_WINDOW (window position + size) and</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">// SAGEFS_DEMO_SEED (RNG seed), so recorded demos are reproducible.</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">//</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">// This module is intentionally side-effect-free: it takes the already-read</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">// environment value as a `string option` (None when the var is unset) and</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">// returns None whenever the value is missing or malformed.</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Samples</span>.<span class="hljs-title">DemoEnv</span>
<a id="L9"></a><span class="ln">   9</span>  
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L11"></a><span class="ln">  11</span>  
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// A demo-recording window placement: pixel position and size on screen.</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">WindowSpec</span> <span class="hljs-symbol">=</span>
<a id="L14"></a><span class="ln">  14</span>    { <span class="hljs-title">X</span><span class="hljs-symbol">:</span> int
<a id="L15"></a><span class="ln">  15</span>      <span class="hljs-title">Y</span><span class="hljs-symbol">:</span> int
<a id="L16"></a><span class="ln">  16</span>      <span class="hljs-title">Width</span><span class="hljs-symbol">:</span> int
<a id="L17"></a><span class="ln">  17</span>      <span class="hljs-title">Height</span><span class="hljs-symbol">:</span> int }
<a id="L18"></a><span class="ln">  18</span>  
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// Parses &quot;x,y,w,h&quot; (e.g. &quot;10,20,800,600&quot;) into a WindowSpec.</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// Returns None for a missing value, an empty/whitespace string, wrong arity,</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// non-integer components, or a non-positive width/height.</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-keyword">let</span> parseWindow (raw<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">:</span> <span class="hljs-title">WindowSpec</span> option <span class="hljs-symbol">=</span>
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-keyword">match</span> raw <span class="hljs-keyword">with</span>
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> text <span class="hljs-symbol">-&gt;</span>
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-keyword">match</span> text.<span class="hljs-title">Trim</span>() <span class="hljs-keyword">with</span>
<a id="L27"></a><span class="ln">  27</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-symbol">|</span> trimmed <span class="hljs-symbol">-&gt;</span>
<a id="L29"></a><span class="ln">  29</span>        <span class="hljs-keyword">match</span> trimmed.<span class="hljs-title">Split</span>(&#39;,&#39;) <span class="hljs-keyword">with</span>
<a id="L30"></a><span class="ln">  30</span>        <span class="hljs-symbol">|</span> [<span class="hljs-symbol">|</span> xs; ys; ws; hs <span class="hljs-symbol">|</span>] <span class="hljs-symbol">-&gt;</span>
<a id="L31"></a><span class="ln">  31</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span> xs, <span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span> ys, <span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span> ws, <span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span> hs <span class="hljs-keyword">with</span>
<a id="L32"></a><span class="ln">  32</span>          <span class="hljs-symbol">|</span> (<span class="hljs-literal">true</span>, x), (<span class="hljs-literal">true</span>, y), (<span class="hljs-literal">true</span>, w), (<span class="hljs-literal">true</span>, h) <span class="hljs-keyword">when</span> w <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> h <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span>
<a id="L33"></a><span class="ln">  33</span>            <span class="hljs-title">Some</span> { <span class="hljs-title">X</span> <span class="hljs-symbol">=</span> x; <span class="hljs-title">Y</span> <span class="hljs-symbol">=</span> y; <span class="hljs-title">Width</span> <span class="hljs-symbol">=</span> w; <span class="hljs-title">Height</span> <span class="hljs-symbol">=</span> h }
<a id="L34"></a><span class="ln">  34</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L35"></a><span class="ln">  35</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L36"></a><span class="ln">  36</span>  
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">/// Parses an integer RNG seed. Returns None for a missing or non-integer value.</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-keyword">let</span> parseSeed (raw<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">:</span> int option <span class="hljs-symbol">=</span>
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-keyword">match</span> raw <span class="hljs-keyword">with</span>
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> text <span class="hljs-symbol">-&gt;</span>
<a id="L42"></a><span class="ln">  42</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span>(text.<span class="hljs-title">Trim</span>()) <span class="hljs-keyword">with</span>
<a id="L43"></a><span class="ln">  43</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, value <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> value
<a id="L44"></a><span class="ln">  44</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L45"></a><span class="ln">  45</span>  
</pre></body></html>