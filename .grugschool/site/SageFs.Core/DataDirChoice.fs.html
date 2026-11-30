<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/DataDirChoice.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/DataDirChoice.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L5"></a><span class="ln">   5</span>  
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">// Its own file, and the file before DaemonState.fs, so that finding the data directory does not run DaemonState&#39;s</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">// static initialiser. That one builds an HttpClient from `Timeouts`, and `Timeouts` fixes every scaled wait the</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">// moment it is first read, which has to be after the machine tier is settled from the profile in this directory.</span>
<a id="L9"></a><span class="ln">   9</span>  
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// Whose state a daemon owns: the user&#39;s own, or an isolated directory named by</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// SAGEFS_DATA_DIR (tests, throwaway daemons). The manifest dir and the log dir</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// both read this one decision, so a daemon that is isolated for one is isolated</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// for the other.</span>
<a id="L14"></a><span class="ln">  14</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DataDirChoice</span> <span class="hljs-symbol">=</span>
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Isolated</span> <span class="hljs-keyword">of</span> dir<span class="hljs-symbol">:</span> string
<a id="L17"></a><span class="ln">  17</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UserDefault</span>
<a id="L18"></a><span class="ln">  18</span>  
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DataDirChoice</span> <span class="hljs-symbol">=</span>
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-comment">/// The environment variable that requests isolation.</span>
<a id="L21"></a><span class="ln">  21</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L22"></a><span class="ln">  22</span>    <span class="hljs-keyword">let</span> envVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_DATA_DIR&quot;</span>
<a id="L23"></a><span class="ln">  23</span>  
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-comment">/// Unset, empty and blank all mean &quot;not isolated&quot;.</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-keyword">let</span> ofEnvValue (value<span class="hljs-symbol">:</span> string <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">DataDirChoice</span> <span class="hljs-symbol">=</span>
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-keyword">match</span> value <span class="hljs-keyword">with</span>
<a id="L27"></a><span class="ln">  27</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DataDirChoice</span>.<span class="hljs-title">UserDefault</span>
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-symbol">|</span> v <span class="hljs-keyword">when</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> v <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DataDirChoice</span>.<span class="hljs-title">UserDefault</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-symbol">|</span> v <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DataDirChoice</span>.<span class="hljs-title">Isolated</span> (<span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> v)
<a id="L30"></a><span class="ln">  30</span>  
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-keyword">let</span> current () <span class="hljs-symbol">:</span> <span class="hljs-title">DataDirChoice</span> <span class="hljs-symbol">=</span>
<a id="L32"></a><span class="ln">  32</span>      ofEnvValue (<span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> envVar)
<a id="L33"></a><span class="ln">  33</span>  
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-comment">/// The data directory this process uses: the isolated one, else `~/.SageFs`.</span>
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-keyword">let</span> dataDirectory () <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-keyword">match</span> current () <span class="hljs-keyword">with</span>
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DataDirChoice</span>.<span class="hljs-title">Isolated</span> dir <span class="hljs-symbol">-&gt;</span> dir
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DataDirChoice</span>.<span class="hljs-title">UserDefault</span> <span class="hljs-symbol">-&gt;</span>
<a id="L39"></a><span class="ln">  39</span>        <span class="hljs-keyword">let</span> home <span class="hljs-symbol">=</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">GetFolderPath</span>(<span class="hljs-title">Environment</span>.<span class="hljs-title">SpecialFolder</span>.<span class="hljs-title">UserProfile</span>)
<a id="L40"></a><span class="ln">  40</span>        <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(home, <span class="hljs-string">&quot;.SageFs&quot;</span>)
<a id="L41"></a><span class="ln">  41</span>  
</pre></body></html>