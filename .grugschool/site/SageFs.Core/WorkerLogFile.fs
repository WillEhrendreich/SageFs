<!doctype html><html lang="en" data-theme="day"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/WorkerLogFile.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'night' ? 'night' : 'day'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/WorkerLogFile.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>
<a id="L6"></a><span class="ln">   6</span>  
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// Why a per-session log path could not be built.</span>
<a id="L8"></a><span class="ln">   8</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">WorkerLogPathError</span> <span class="hljs-symbol">=</span>
<a id="L10"></a><span class="ln">  10</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">EmptySessionId</span>
<a id="L11"></a><span class="ln">  11</span>    <span class="hljs-comment">/// The id would name something other than one file directly under the</span>
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-comment">/// workers directory (a separator, &quot;.&quot; or &quot;..&quot;).</span>
<a id="L13"></a><span class="ln">  13</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotABareFileName</span> <span class="hljs-keyword">of</span> sessionId<span class="hljs-symbol">:</span> string
<a id="L14"></a><span class="ln">  14</span>  
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// Why a `SizeCappedLogWriter` could not be opened.</span>
<a id="L16"></a><span class="ln">  16</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">LogWriterError</span> <span class="hljs-symbol">=</span>
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CapTooSmall</span> <span class="hljs-keyword">of</span> requested<span class="hljs-symbol">:</span> int64 <span class="hljs-symbol">*</span> minimum<span class="hljs-symbol">:</span> int64
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CannotOpen</span> <span class="hljs-keyword">of</span> path<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> reason<span class="hljs-symbol">:</span> string
<a id="L20"></a><span class="ln">  20</span>  
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// Severity of a worker log line.</span>
<a id="L22"></a><span class="ln">  22</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">WorkerLogLevel</span> <span class="hljs-symbol">=</span>
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Info</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Debug</span>
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Warn</span>
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-comment">// Not `Error`: a bare Error case shadows Result.Error wherever this type&#39;s</span>
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-comment">// module is opened (a repo test enforces it).</span>
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Errored</span>
<a id="L30"></a><span class="ln">  30</span>  
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">/// The four sinks `SageFs.Utils.Log` routes to.</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">LogSinks</span> <span class="hljs-symbol">=</span>
<a id="L33"></a><span class="ln">  33</span>    { <span class="hljs-title">Info</span><span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-title">Debug</span><span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-title">Warn</span><span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-title">Error</span><span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit }
<a id="L37"></a><span class="ln">  37</span>  
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// A writer&#39;s life: open on a stream, or closed. A closed writer refuses to</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-comment">/// write and, above all, refuses to rotate (rotating would re-create the file</span>
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-comment">/// the worker just stopped using).</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-keyword">type</span> <span class="hljs-keyword">internal</span> <span class="hljs-title">WriterState</span> <span class="hljs-symbol">=</span>
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Open</span> <span class="hljs-keyword">of</span> <span class="hljs-title">FileStream</span>
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Closed</span>
<a id="L44"></a><span class="ln">  44</span>  
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-comment">/// Appends UTF-8 lines to one file and caps its size in BYTES: when the next</span>
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-comment">/// line would pass the cap, the current file becomes `&lt;path&gt;.1` (replacing the</span>
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-comment">/// previous generation) and a fresh file starts. Disk use is therefore bounded</span>
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-comment">/// at two caps. No packages, no background thread: one lock, one open stream,</span>
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-comment">/// one flush per entry (worker log volume is low; losing the last lines of a</span>
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-comment">/// crashing worker would defeat the point).</span>
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-comment">///</span>
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-comment">/// It never throws out of `Append`. A log call must not be able to take down</span>
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-comment">/// the worker that made it, so a failed write is counted in `DroppedEntries`</span>
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-comment">/// instead of raised.</span>
<a id="L55"></a><span class="ln">  55</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Sealed</span><span class="hljs-symbol">&gt;</span>]
<a id="L56"></a><span class="ln">  56</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SizeCappedLogWriter</span> <span class="hljs-keyword">private</span> (path<span class="hljs-symbol">:</span> string, maxBytes<span class="hljs-symbol">:</span> int64, initial<span class="hljs-symbol">:</span> <span class="hljs-title">FileStream</span>) <span class="hljs-symbol">=</span>
<a id="L57"></a><span class="ln">  57</span>    <span class="hljs-keyword">let</span> gate <span class="hljs-symbol">=</span> obj ()
<a id="L58"></a><span class="ln">  58</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> state <span class="hljs-symbol">=</span> <span class="hljs-title">WriterState</span>.<span class="hljs-title">Open</span> initial
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> written <span class="hljs-symbol">=</span> initial.<span class="hljs-title">Length</span>
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> dropped <span class="hljs-symbol">=</span> <span class="hljs-number">0L</span>
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-keyword">let</span> encoding <span class="hljs-symbol">=</span> <span class="hljs-title">UTF8Encoding</span>(<span class="hljs-literal">false</span>)
<a id="L62"></a><span class="ln">  62</span>  
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-comment">/// Smallest cap accepted. Below this a single ordinary line forces a rotation</span>
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-comment">/// on every write.</span>
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-keyword">static</span> <span class="hljs-keyword">member</span> <span class="hljs-title">MinimumCapBytes</span> <span class="hljs-symbol">:</span> int64 <span class="hljs-symbol">=</span> <span class="hljs-number">64L</span>
<a id="L66"></a><span class="ln">  66</span>  
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-keyword">static</span> <span class="hljs-keyword">member</span> <span class="hljs-keyword">private</span> <span class="hljs-title">OpenAppend</span>(path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">FileStream</span> <span class="hljs-symbol">=</span>
<a id="L68"></a><span class="ln">  68</span>      <span class="hljs-keyword">let</span> options <span class="hljs-symbol">=</span>
<a id="L69"></a><span class="ln">  69</span>        <span class="hljs-title">FileStreamOptions</span>(
<a id="L70"></a><span class="ln">  70</span>          <span class="hljs-title">Mode</span> <span class="hljs-symbol">=</span> <span class="hljs-title">FileMode</span>.<span class="hljs-title">Append</span>,
<a id="L71"></a><span class="ln">  71</span>          <span class="hljs-title">Access</span> <span class="hljs-symbol">=</span> <span class="hljs-title">FileAccess</span>.<span class="hljs-title">Write</span>,
<a id="L72"></a><span class="ln">  72</span>          <span class="hljs-comment">// Others may read (tail -f, the daemon) and delete/rotate the file.</span>
<a id="L73"></a><span class="ln">  73</span>          <span class="hljs-title">Share</span> <span class="hljs-symbol">=</span> (<span class="hljs-title">FileShare</span>.<span class="hljs-title">ReadWrite</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">FileShare</span>.<span class="hljs-title">Delete</span>))
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-comment">// Worker logs carry project paths and error text: owner-only where the OS</span>
<a id="L75"></a><span class="ln">  75</span>      <span class="hljs-comment">// has file modes (same stance as the data dir itself).</span>
<a id="L76"></a><span class="ln">  76</span>      <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">OperatingSystem</span>.<span class="hljs-title">IsWindows</span>()) <span class="hljs-keyword">then</span>
<a id="L77"></a><span class="ln">  77</span>        options.<span class="hljs-title">UnixCreateMode</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">Nullable</span>(<span class="hljs-title">UnixFileMode</span>.<span class="hljs-title">UserRead</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">UnixFileMode</span>.<span class="hljs-title">UserWrite</span>)
<a id="L78"></a><span class="ln">  78</span>      <span class="hljs-keyword">new</span> <span class="hljs-title">FileStream</span>(path, options)
<a id="L79"></a><span class="ln">  79</span>  
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-keyword">static</span> <span class="hljs-keyword">member</span> <span class="hljs-title">TryOpen</span>(path<span class="hljs-symbol">:</span> string, maxBytes<span class="hljs-symbol">:</span> int64) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">SizeCappedLogWriter</span>, <span class="hljs-title">LogWriterError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L81"></a><span class="ln">  81</span>      <span class="hljs-keyword">match</span> maxBytes <span class="hljs-symbol">&gt;=</span> <span class="hljs-title">SizeCappedLogWriter</span>.<span class="hljs-title">MinimumCapBytes</span> <span class="hljs-keyword">with</span>
<a id="L82"></a><span class="ln">  82</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">LogWriterError</span>.<span class="hljs-title">CapTooSmall</span> (maxBytes, <span class="hljs-title">SizeCappedLogWriter</span>.<span class="hljs-title">MinimumCapBytes</span>))
<a id="L83"></a><span class="ln">  83</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L84"></a><span class="ln">  84</span>        <span class="hljs-keyword">try</span>
<a id="L85"></a><span class="ln">  85</span>          <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> path
<a id="L86"></a><span class="ln">  86</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> dir <span class="hljs-keyword">with</span>
<a id="L87"></a><span class="ln">  87</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L88"></a><span class="ln">  88</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L89"></a><span class="ln">  89</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">OperatingSystem</span>.<span class="hljs-title">IsWindows</span>() <span class="hljs-keyword">with</span>
<a id="L90"></a><span class="ln">  90</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span> dir <span class="hljs-symbol">|&gt;</span> ignore
<a id="L91"></a><span class="ln">  91</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L92"></a><span class="ln">  92</span>              <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span>(dir, <span class="hljs-title">UnixFileMode</span>.<span class="hljs-title">UserRead</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">UnixFileMode</span>.<span class="hljs-title">UserWrite</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">UnixFileMode</span>.<span class="hljs-title">UserExecute</span>)
<a id="L93"></a><span class="ln">  93</span>              <span class="hljs-symbol">|&gt;</span> ignore
<a id="L94"></a><span class="ln">  94</span>          <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> (<span class="hljs-keyword">new</span> <span class="hljs-title">SizeCappedLogWriter</span>(path, maxBytes, <span class="hljs-title">SizeCappedLogWriter</span>.<span class="hljs-title">OpenAppend</span> path))
<a id="L95"></a><span class="ln">  95</span>        <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L96"></a><span class="ln">  96</span>          <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">LogWriterError</span>.<span class="hljs-title">CannotOpen</span> (path, ex.<span class="hljs-title">Message</span>))
<a id="L97"></a><span class="ln">  97</span>  
<a id="L98"></a><span class="ln">  98</span>    <span class="hljs-comment">/// Entries that could not be written (I/O failure, or written after Dispose).</span>
<a id="L99"></a><span class="ln">  99</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">DroppedEntries</span> <span class="hljs-symbol">:</span> int64 <span class="hljs-symbol">=</span> lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> dropped)
<a id="L100"></a><span class="ln"> 100</span>  
<a id="L101"></a><span class="ln"> 101</span>    <span class="hljs-comment">/// Append one entry plus a newline. An entry larger than the whole cap is</span>
<a id="L102"></a><span class="ln"> 102</span>    <span class="hljs-comment">/// truncated to fit rather than allowed to defeat it.</span>
<a id="L103"></a><span class="ln"> 103</span>    <span class="hljs-keyword">member</span> _.<span class="hljs-title">Append</span>(text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L104"></a><span class="ln"> 104</span>      lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L105"></a><span class="ln"> 105</span>        <span class="hljs-keyword">try</span>
<a id="L106"></a><span class="ln"> 106</span>          <span class="hljs-keyword">match</span> state <span class="hljs-keyword">with</span>
<a id="L107"></a><span class="ln"> 107</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">WriterState</span>.<span class="hljs-title">Closed</span> <span class="hljs-symbol">-&gt;</span> dropped <span class="hljs-symbol">&lt;-</span> dropped <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span>
<a id="L108"></a><span class="ln"> 108</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">WriterState</span>.<span class="hljs-title">Open</span> stream <span class="hljs-symbol">-&gt;</span>
<a id="L109"></a><span class="ln"> 109</span>            <span class="hljs-comment">// UTF-8 is at most 3 bytes per UTF-16 char (a surrogate pair is 2</span>
<a id="L110"></a><span class="ln"> 110</span>            <span class="hljs-comment">// chars for 4 bytes), so this many chars always fit under the cap.</span>
<a id="L111"></a><span class="ln"> 111</span>            <span class="hljs-keyword">let</span> maxChars <span class="hljs-symbol">=</span> int ((maxBytes <span class="hljs-symbol">-</span> <span class="hljs-number">1L</span>) <span class="hljs-symbol">/</span> <span class="hljs-number">3L</span>)
<a id="L112"></a><span class="ln"> 112</span>            <span class="hljs-keyword">let</span> fitted <span class="hljs-symbol">=</span>
<a id="L113"></a><span class="ln"> 113</span>              <span class="hljs-keyword">match</span> text.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> maxChars <span class="hljs-keyword">with</span>
<a id="L114"></a><span class="ln"> 114</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> text.<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, maxChars <span class="hljs-symbol">-</span> <span class="hljs-number">3</span>) <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;...&quot;</span>
<a id="L115"></a><span class="ln"> 115</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> text
<a id="L116"></a><span class="ln"> 116</span>            <span class="hljs-keyword">let</span> bytes <span class="hljs-symbol">=</span> encoding.<span class="hljs-title">GetBytes</span>(fitted <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;\n&quot;</span>)
<a id="L117"></a><span class="ln"> 117</span>            <span class="hljs-keyword">let</span> length <span class="hljs-symbol">=</span> int64 bytes.<span class="hljs-title">Length</span>
<a id="L118"></a><span class="ln"> 118</span>            <span class="hljs-keyword">let</span> target <span class="hljs-symbol">=</span>
<a id="L119"></a><span class="ln"> 119</span>              <span class="hljs-keyword">match</span> written <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0L</span> <span class="hljs-symbol">&amp;&amp;</span> written <span class="hljs-symbol">+</span> length <span class="hljs-symbol">&gt;</span> maxBytes <span class="hljs-keyword">with</span>
<a id="L120"></a><span class="ln"> 120</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L121"></a><span class="ln"> 121</span>                stream.<span class="hljs-title">Dispose</span>()
<a id="L122"></a><span class="ln"> 122</span>                <span class="hljs-title">File</span>.<span class="hljs-title">Move</span>(path, path <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.1&quot;</span>, <span class="hljs-literal">true</span>)
<a id="L123"></a><span class="ln"> 123</span>                <span class="hljs-keyword">let</span> fresh <span class="hljs-symbol">=</span> <span class="hljs-title">SizeCappedLogWriter</span>.<span class="hljs-title">OpenAppend</span> path
<a id="L124"></a><span class="ln"> 124</span>                state <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">WriterState</span>.<span class="hljs-title">Open</span> fresh
<a id="L125"></a><span class="ln"> 125</span>                written <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0L</span>
<a id="L126"></a><span class="ln"> 126</span>                fresh
<a id="L127"></a><span class="ln"> 127</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> stream
<a id="L128"></a><span class="ln"> 128</span>            target.<span class="hljs-title">Write</span>(bytes, <span class="hljs-number">0</span>, bytes.<span class="hljs-title">Length</span>)
<a id="L129"></a><span class="ln"> 129</span>            target.<span class="hljs-title">Flush</span>()
<a id="L130"></a><span class="ln"> 130</span>            written <span class="hljs-symbol">&lt;-</span> written <span class="hljs-symbol">+</span> length
<a id="L131"></a><span class="ln"> 131</span>        <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L132"></a><span class="ln"> 132</span>          dropped <span class="hljs-symbol">&lt;-</span> dropped <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span>)
<a id="L133"></a><span class="ln"> 133</span>  
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-keyword">interface</span> <span class="hljs-title">IDisposable</span> <span class="hljs-keyword">with</span>
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">Dispose</span>() <span class="hljs-symbol">=</span>
<a id="L136"></a><span class="ln"> 136</span>        lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L137"></a><span class="ln"> 137</span>          <span class="hljs-keyword">match</span> state <span class="hljs-keyword">with</span>
<a id="L138"></a><span class="ln"> 138</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">WriterState</span>.<span class="hljs-title">Open</span> stream <span class="hljs-symbol">-&gt;</span>
<a id="L139"></a><span class="ln"> 139</span>            state <span class="hljs-symbol">&lt;-</span> <span class="hljs-title">WriterState</span>.<span class="hljs-title">Closed</span>
<a id="L140"></a><span class="ln"> 140</span>            <span class="hljs-keyword">try</span> stream.<span class="hljs-title">Dispose</span>() <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L141"></a><span class="ln"> 141</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">WriterState</span>.<span class="hljs-title">Closed</span> <span class="hljs-symbol">-&gt;</span> ())
<a id="L142"></a><span class="ln"> 142</span>  
<a id="L143"></a><span class="ln"> 143</span>  <span class="hljs-comment">/// Why the worker&#39;s file sink could not be installed.</span>
<a id="L144"></a><span class="ln"> 144</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L145"></a><span class="ln"> 145</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">WorkerLogSetupError</span> <span class="hljs-symbol">=</span>
<a id="L146"></a><span class="ln"> 146</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">BadPath</span> <span class="hljs-keyword">of</span> <span class="hljs-title">WorkerLogPathError</span>
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CannotWrite</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LogWriterError</span>
<a id="L148"></a><span class="ln"> 148</span>  
<a id="L149"></a><span class="ln"> 149</span>  <span class="hljs-comment">/// The worker process&#39;s diagnostic log. A worker&#39;s stderr ends at the daemon&#39;s</span>
<a id="L150"></a><span class="ln"> 150</span>  <span class="hljs-comment">/// bounded tail once the port handshake is done and the host has no</span>
<a id="L151"></a><span class="ln"> 151</span>  <span class="hljs-comment">/// `ILogger` sinks, so without this every `Log.*` call after that point was</span>
<a id="L152"></a><span class="ln"> 152</span>  <span class="hljs-comment">/// dropped. This gives them a real file the user can open.</span>
<a id="L153"></a><span class="ln"> 153</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">WorkerLogFile</span> <span class="hljs-symbol">=</span>
<a id="L154"></a><span class="ln"> 154</span>  
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-comment">/// Largest one generation of a worker log may grow. Two generations are kept</span>
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-comment">/// (current and `.1`), so a worker&#39;s logs cost at most twice this on disk.</span>
<a id="L157"></a><span class="ln"> 157</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-keyword">let</span> maxBytesPerGeneration <span class="hljs-symbol">=</span> <span class="hljs-number">4194304L</span>
<a id="L159"></a><span class="ln"> 159</span>  
<a id="L160"></a><span class="ln"> 160</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L161"></a><span class="ln"> 161</span>    <span class="hljs-keyword">let</span> directoryName <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;workers&quot;</span>
<a id="L162"></a><span class="ln"> 162</span>  
<a id="L163"></a><span class="ln"> 163</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L164"></a><span class="ln"> 164</span>    <span class="hljs-keyword">let</span> fileExtension <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;.log&quot;</span>
<a id="L165"></a><span class="ln"> 165</span>  
<a id="L166"></a><span class="ln"> 166</span>    <span class="hljs-comment">/// `&lt;dataDir&gt;/workers/&lt;sessionId&gt;.log`. The session id must be one bare file</span>
<a id="L167"></a><span class="ln"> 167</span>    <span class="hljs-comment">/// name, so a hostile id cannot write outside the workers directory.</span>
<a id="L168"></a><span class="ln"> 168</span>    <span class="hljs-keyword">let</span> tryPathFor (dataDir<span class="hljs-symbol">:</span> string) (sessionId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">WorkerLogPathError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L169"></a><span class="ln"> 169</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> sessionId <span class="hljs-keyword">with</span>
<a id="L170"></a><span class="ln"> 170</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> <span class="hljs-title">WorkerLogPathError</span>.<span class="hljs-title">EmptySessionId</span>
<a id="L171"></a><span class="ln"> 171</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L172"></a><span class="ln"> 172</span>        <span class="hljs-keyword">let</span> bare <span class="hljs-symbol">=</span>
<a id="L173"></a><span class="ln"> 173</span>          sessionId <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-string">&quot;.&quot;</span> <span class="hljs-symbol">&amp;&amp;</span> sessionId <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-string">&quot;..&quot;</span>
<a id="L174"></a><span class="ln"> 174</span>          <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span> sessionId <span class="hljs-symbol">=</span> sessionId
<a id="L175"></a><span class="ln"> 175</span>          <span class="hljs-symbol">&amp;&amp;</span> sessionId.<span class="hljs-title">IndexOfAny</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">GetInvalidFileNameChars</span>()) <span class="hljs-symbol">&lt;</span> <span class="hljs-number">0</span>
<a id="L176"></a><span class="ln"> 176</span>        <span class="hljs-keyword">match</span> bare <span class="hljs-keyword">with</span>
<a id="L177"></a><span class="ln"> 177</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> (<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dataDir, directoryName, sessionId <span class="hljs-symbol">+</span> fileExtension))
<a id="L178"></a><span class="ln"> 178</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">WorkerLogPathError</span>.<span class="hljs-title">NotABareFileName</span> sessionId)
<a id="L179"></a><span class="ln"> 179</span>  
<a id="L180"></a><span class="ln"> 180</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> tag (level<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerLogLevel</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L181"></a><span class="ln"> 181</span>      <span class="hljs-keyword">match</span> level <span class="hljs-keyword">with</span>
<a id="L182"></a><span class="ln"> 182</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerLogLevel</span>.<span class="hljs-title">Info</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;INF&quot;</span>
<a id="L183"></a><span class="ln"> 183</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerLogLevel</span>.<span class="hljs-title">Debug</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;DBG&quot;</span>
<a id="L184"></a><span class="ln"> 184</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerLogLevel</span>.<span class="hljs-title">Warn</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;WRN&quot;</span>
<a id="L185"></a><span class="ln"> 185</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkerLogLevel</span>.<span class="hljs-title">Errored</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;ERR&quot;</span>
<a id="L186"></a><span class="ln"> 186</span>  
<a id="L187"></a><span class="ln"> 187</span>    <span class="hljs-comment">/// `&lt;UTC ISO-8601 with milliseconds&gt; [&lt;tag&gt;] &lt;message&gt;`.</span>
<a id="L188"></a><span class="ln"> 188</span>    <span class="hljs-keyword">let</span> formatLine (at<span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>) (level<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerLogLevel</span>) (message<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L189"></a><span class="ln"> 189</span>      sprintf <span class="hljs-string">&quot;%s [%s] %s&quot;</span> (at.<span class="hljs-title">UtcDateTime</span>.<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;yyyy-MM-dd&#39;T&#39;HH:mm:ss.fff&#39;Z&#39;&quot;</span>)) (tag level) message
<a id="L190"></a><span class="ln"> 190</span>  
<a id="L191"></a><span class="ln"> 191</span>    <span class="hljs-comment">/// Sinks that format each entry once and hand the same text to `write` (the</span>
<a id="L192"></a><span class="ln"> 192</span>    <span class="hljs-comment">/// file) and `echo` (stderr, which the daemon&#39;s tail captures). Neither may</span>
<a id="L193"></a><span class="ln"> 193</span>    <span class="hljs-comment">/// throw into the caller: a log line must not crash the worker.</span>
<a id="L194"></a><span class="ln"> 194</span>    <span class="hljs-keyword">let</span> sinksFor (clock<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DateTimeOffset</span>) (write<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit) (echo<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit) <span class="hljs-symbol">:</span> <span class="hljs-title">LogSinks</span> <span class="hljs-symbol">=</span>
<a id="L195"></a><span class="ln"> 195</span>      <span class="hljs-keyword">let</span> emit (level<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerLogLevel</span>) (message<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L196"></a><span class="ln"> 196</span>        <span class="hljs-keyword">let</span> line <span class="hljs-symbol">=</span> formatLine (clock ()) level message
<a id="L197"></a><span class="ln"> 197</span>        <span class="hljs-keyword">try</span> write line <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L198"></a><span class="ln"> 198</span>        <span class="hljs-keyword">try</span> echo line <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L199"></a><span class="ln"> 199</span>      { <span class="hljs-title">Info</span> <span class="hljs-symbol">=</span> emit <span class="hljs-title">WorkerLogLevel</span>.<span class="hljs-title">Info</span>
<a id="L200"></a><span class="ln"> 200</span>        <span class="hljs-title">Debug</span> <span class="hljs-symbol">=</span> emit <span class="hljs-title">WorkerLogLevel</span>.<span class="hljs-title">Debug</span>
<a id="L201"></a><span class="ln"> 201</span>        <span class="hljs-title">Warn</span> <span class="hljs-symbol">=</span> emit <span class="hljs-title">WorkerLogLevel</span>.<span class="hljs-title">Warn</span>
<a id="L202"></a><span class="ln"> 202</span>        <span class="hljs-title">Error</span> <span class="hljs-symbol">=</span> emit <span class="hljs-title">WorkerLogLevel</span>.<span class="hljs-title">Errored</span> }
<a id="L203"></a><span class="ln"> 203</span>  
<a id="L204"></a><span class="ln"> 204</span>    <span class="hljs-comment">/// The sinks `Log` currently routes to.</span>
<a id="L205"></a><span class="ln"> 205</span>    <span class="hljs-keyword">let</span> currentSinks () <span class="hljs-symbol">:</span> <span class="hljs-title">LogSinks</span> <span class="hljs-symbol">=</span>
<a id="L206"></a><span class="ln"> 206</span>      { <span class="hljs-title">Info</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.logInfo
<a id="L207"></a><span class="ln"> 207</span>        <span class="hljs-title">Debug</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.logDebug
<a id="L208"></a><span class="ln"> 208</span>        <span class="hljs-title">Warn</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.logWarn
<a id="L209"></a><span class="ln"> 209</span>        <span class="hljs-title">Error</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.logError }
<a id="L210"></a><span class="ln"> 210</span>  
<a id="L211"></a><span class="ln"> 211</span>    <span class="hljs-comment">/// Point `Log` at `sinks`.</span>
<a id="L212"></a><span class="ln"> 212</span>    <span class="hljs-keyword">let</span> restore (sinks<span class="hljs-symbol">:</span> <span class="hljs-title">LogSinks</span>) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L213"></a><span class="ln"> 213</span>      <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.logInfo <span class="hljs-symbol">&lt;-</span> sinks.<span class="hljs-title">Info</span>
<a id="L214"></a><span class="ln"> 214</span>      <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.logDebug <span class="hljs-symbol">&lt;-</span> sinks.<span class="hljs-title">Debug</span>
<a id="L215"></a><span class="ln"> 215</span>      <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.logWarn <span class="hljs-symbol">&lt;-</span> sinks.<span class="hljs-title">Warn</span>
<a id="L216"></a><span class="ln"> 216</span>      <span class="hljs-title">SageFs</span>.<span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.logError <span class="hljs-symbol">&lt;-</span> sinks.<span class="hljs-title">Error</span>
<a id="L217"></a><span class="ln"> 217</span>  
<a id="L218"></a><span class="ln"> 218</span>    <span class="hljs-comment">/// Open `&lt;dataDir&gt;/workers/&lt;sessionId&gt;.log` and route every `Log.*` call to</span>
<a id="L219"></a><span class="ln"> 219</span>    <span class="hljs-comment">/// it (and still to stderr). The caller owns the returned writer and keeps it</span>
<a id="L220"></a><span class="ln"> 220</span>    <span class="hljs-comment">/// for the life of the process. On `Error` the sinks are left as they were.</span>
<a id="L221"></a><span class="ln"> 221</span>    <span class="hljs-keyword">let</span> tryInstall (dataDir<span class="hljs-symbol">:</span> string) (sessionId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">SizeCappedLogWriter</span>, <span class="hljs-title">WorkerLogSetupError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L222"></a><span class="ln"> 222</span>      <span class="hljs-keyword">match</span> tryPathFor dataDir sessionId <span class="hljs-keyword">with</span>
<a id="L223"></a><span class="ln"> 223</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">WorkerLogSetupError</span>.<span class="hljs-title">BadPath</span> err)
<a id="L224"></a><span class="ln"> 224</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> path <span class="hljs-symbol">-&gt;</span>
<a id="L225"></a><span class="ln"> 225</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">SizeCappedLogWriter</span>.<span class="hljs-title">TryOpen</span>(path, maxBytesPerGeneration) <span class="hljs-keyword">with</span>
<a id="L226"></a><span class="ln"> 226</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">WorkerLogSetupError</span>.<span class="hljs-title">CannotWrite</span> err)
<a id="L227"></a><span class="ln"> 227</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> writer <span class="hljs-symbol">-&gt;</span>
<a id="L228"></a><span class="ln"> 228</span>          <span class="hljs-comment">// Keep worker diagnostics on the original transport, not on the app&#39;s</span>
<a id="L229"></a><span class="ln"> 229</span>          <span class="hljs-comment">// Console.Error writer installed later by AppRunner.</span>
<a id="L230"></a><span class="ln"> 230</span>          <span class="hljs-keyword">let</span> diagnosticOutput <span class="hljs-symbol">=</span> <span class="hljs-title">Console</span>.<span class="hljs-title">Error</span>
<a id="L231"></a><span class="ln"> 231</span>          restore (sinksFor (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span>) writer.<span class="hljs-title">Append</span> diagnosticOutput.<span class="hljs-title">WriteLine</span>)
<a id="L232"></a><span class="ln"> 232</span>          <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> writer
<a id="L233"></a><span class="ln"> 233</span>  
</pre></body></html>