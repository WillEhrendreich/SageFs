<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/Features/DaemonPersistence.fs</title>
<link rel="stylesheet" href="../../grug.css">
<link rel="stylesheet" href="../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../index.html">back to the school</a></p>
<h1>SageFs.Core/Features/DaemonPersistence.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>
<a id="L4"></a><span class="ln">   4</span>  
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// Daemon-level coordination between domain types and binary file I/O.</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// Bridges LiveTestState ↔ .sagetc cache and the daemon manifest ↔ daemon.sagefm.</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DaemonPersistence</span> <span class="hljs-symbol">=</span>
<a id="L8"></a><span class="ln">   8</span>  
<a id="L9"></a><span class="ln">   9</span>    <span class="hljs-comment">/// Compute a stable hash key from project paths for cache lookup.</span>
<a id="L10"></a><span class="ln">  10</span>    <span class="hljs-comment">/// Order-independent, case-insensitive, path-separator-normalized.</span>
<a id="L11"></a><span class="ln">  11</span>    <span class="hljs-keyword">let</span> projectHash (projects<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">=</span>
<a id="L12"></a><span class="ln">  12</span>      <span class="hljs-keyword">let</span> normalized <span class="hljs-symbol">=</span>
<a id="L13"></a><span class="ln">  13</span>        projects
<a id="L14"></a><span class="ln">  14</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sort
<a id="L15"></a><span class="ln">  15</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> p.<span class="hljs-title">Replace</span>(<span class="hljs-string">&quot;\\&quot;</span>, <span class="hljs-string">&quot;/&quot;</span>).<span class="hljs-title">ToLowerInvariant</span>())
<a id="L16"></a><span class="ln">  16</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;|&quot;</span>
<a id="L17"></a><span class="ln">  17</span>      <span class="hljs-comment">// FNV-1a hash → 8-char hex string</span>
<a id="L18"></a><span class="ln">  18</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> h <span class="hljs-symbol">=</span> <span class="hljs-number">2166136261u</span>
<a id="L19"></a><span class="ln">  19</span>      <span class="hljs-keyword">for</span> c <span class="hljs-keyword">in</span> normalized <span class="hljs-keyword">do</span>
<a id="L20"></a><span class="ln">  20</span>        h <span class="hljs-symbol">&lt;-</span> h <span class="hljs-symbol">^^^</span> (uint32 c)
<a id="L21"></a><span class="ln">  21</span>        h <span class="hljs-symbol">&lt;-</span> h <span class="hljs-symbol">*</span> <span class="hljs-number">16777619u</span>
<a id="L22"></a><span class="ln">  22</span>      sprintf <span class="hljs-string">&quot;%08x&quot;</span> h
<a id="L23"></a><span class="ln">  23</span>  
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-comment">/// Save LiveTestState to .sagetc binary cache.</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-keyword">let</span> saveTestCache (sageFsDir<span class="hljs-symbol">:</span> string) (projects<span class="hljs-symbol">:</span> string list) (state<span class="hljs-symbol">:</span> <span class="hljs-title">LiveTestState</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-keyword">let</span> hash <span class="hljs-symbol">=</span> projectHash projects
<a id="L27"></a><span class="ln">  27</span>      <span class="hljs-keyword">let</span> stcData <span class="hljs-symbol">=</span> <span class="hljs-title">TestCacheMapping</span>.fromLiveTestState state
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-title">TestCacheFile</span>.save sageFsDir hash stcData
<a id="L29"></a><span class="ln">  29</span>  
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-comment">/// Load LiveTestState from .sagetc binary cache.</span>
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-keyword">let</span> loadTestCache (sageFsDir<span class="hljs-symbol">:</span> string) (projects<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">LiveTestState</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-keyword">let</span> hash <span class="hljs-symbol">=</span> projectHash projects
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-title">TestCacheFile</span>.load sageFsDir hash
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.map <span class="hljs-title">TestCacheMapping</span>.toLiveTestState
<a id="L35"></a><span class="ln">  35</span>  
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-comment">/// Save daemon session manifest to .sagefm binary.</span>
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-keyword">let</span> saveManifest (sageFsDir<span class="hljs-symbol">:</span> string) (state<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonManifest</span>.<span class="hljs-title">DaemonManifestState</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-keyword">let</span> data <span class="hljs-symbol">=</span> <span class="hljs-title">ManifestMapping</span>.fromManifestState state
<a id="L39"></a><span class="ln">  39</span>      <span class="hljs-title">ManifestFile</span>.save sageFsDir data
<a id="L40"></a><span class="ln">  40</span>  
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-comment">/// Load daemon session manifest from .sagefm binary.</span>
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-comment">/// W26(R12): Returns ManifestLoadError DU instead of stringly-typed error string.</span>
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-comment">/// Strips ManifestSource — backup fallback is logged inside ManifestFile.load.</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-keyword">let</span> loadManifest (sageFsDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DaemonManifest</span>.<span class="hljs-title">DaemonManifestState</span>, <span class="hljs-title">ManifestTypes</span>.<span class="hljs-title">ManifestLoadError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-title">ManifestFile</span>.load sageFsDir
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.map (<span class="hljs-keyword">fun</span> (data, _source) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ManifestMapping</span>.toManifestState data)
<a id="L47"></a><span class="ln">  47</span>  
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-comment">/// W35(R14): Rename a corrupt manifest file to unblock future saves.</span>
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-comment">/// CorruptData is permanent — the file will never become readable again.</span>
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-comment">/// Renaming to daemon.sagefm.corrupt.&lt;ms&gt; lets loadManifest return NotFound,</span>
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-comment">/// so subsequent mergeManifestWithExisting calls can proceed normally.</span>
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-comment">/// Returns true if renamed successfully, false if file does not exist or rename fails.</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-comment">/// NOTE: Only call on CorruptData — do NOT call on IoError (transient lock; file may recover).</span>
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-keyword">let</span> renameCorruptManifest (sageFsDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-keyword">let</span> path <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(sageFsDir, <span class="hljs-string">&quot;daemon.sagefm&quot;</span>)
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">File</span>.<span class="hljs-title">Exists</span>(path) <span class="hljs-keyword">with</span>
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L59"></a><span class="ln">  59</span>        <span class="hljs-keyword">let</span> backupPath <span class="hljs-symbol">=</span>
<a id="L60"></a><span class="ln">  60</span>          sprintf <span class="hljs-string">&quot;%s.corrupt.%d&quot;</span> path (<span class="hljs-title">System</span>.<span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span>.<span class="hljs-title">ToUnixTimeMilliseconds</span>())
<a id="L61"></a><span class="ln">  61</span>        <span class="hljs-keyword">try</span>
<a id="L62"></a><span class="ln">  62</span>          <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">File</span>.<span class="hljs-title">Move</span>(path, backupPath)
<a id="L63"></a><span class="ln">  63</span>          <span class="hljs-literal">true</span>
<a id="L64"></a><span class="ln">  64</span>        <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L65"></a><span class="ln">  65</span>          <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[DaemonPersistence] Failed to rename corrupt manifest: %s&quot;</span> ex.<span class="hljs-title">Message</span>
<a id="L66"></a><span class="ln">  66</span>          <span class="hljs-literal">false</span>
<a id="L67"></a><span class="ln">  67</span>  
</pre></body></html>