<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/Features/ManifestPersistence.fs</title>
<link rel="stylesheet" href="../../grug.css">
<link rel="stylesheet" href="../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../index.html">back to the school</a></p>
<h1>SageFs.Core/Features/ManifestPersistence.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L6"></a><span class="ln">   6</span>  
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// Domain types for .sagefm v1 binary format (daemon session manifest).</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">ManifestTypes</span> <span class="hljs-symbol">=</span>
<a id="L9"></a><span class="ln">   9</span>  
<a id="L10"></a><span class="ln">  10</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ManifestSessionEntry</span> <span class="hljs-symbol">=</span> {
<a id="L11"></a><span class="ln">  11</span>      <span class="hljs-title">SessionId</span><span class="hljs-symbol">:</span> string
<a id="L12"></a><span class="ln">  12</span>      <span class="hljs-title">Projects</span><span class="hljs-symbol">:</span> string list
<a id="L13"></a><span class="ln">  13</span>      <span class="hljs-title">WorkingDir</span><span class="hljs-symbol">:</span> string
<a id="L14"></a><span class="ln">  14</span>      <span class="hljs-title">CreatedAt</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span>
<a id="L15"></a><span class="ln">  15</span>      <span class="hljs-title">StoppedAt</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTimeOffset</span> option
<a id="L16"></a><span class="ln">  16</span>    }
<a id="L17"></a><span class="ln">  17</span>  
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">DaemonManifestData</span> <span class="hljs-symbol">=</span> {
<a id="L19"></a><span class="ln">  19</span>      <span class="hljs-title">Entries</span><span class="hljs-symbol">:</span> <span class="hljs-title">ManifestSessionEntry</span> list
<a id="L20"></a><span class="ln">  20</span>      <span class="hljs-title">ActiveSessionId</span><span class="hljs-symbol">:</span> string option
<a id="L21"></a><span class="ln">  21</span>      <span class="hljs-title">CreatedAtMs</span><span class="hljs-symbol">:</span> int64
<a id="L22"></a><span class="ln">  22</span>    }
<a id="L23"></a><span class="ln">  23</span>  
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">DaemonManifestData</span> <span class="hljs-symbol">=</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-keyword">let</span> empty <span class="hljs-symbol">=</span> {
<a id="L26"></a><span class="ln">  26</span>        <span class="hljs-title">Entries</span> <span class="hljs-symbol">=</span> []
<a id="L27"></a><span class="ln">  27</span>        <span class="hljs-title">ActiveSessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L28"></a><span class="ln">  28</span>        <span class="hljs-title">CreatedAtMs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UnixEpoch</span>.<span class="hljs-title">ToUnixTimeMilliseconds</span>()
<a id="L29"></a><span class="ln">  29</span>      }
<a id="L30"></a><span class="ln">  30</span>  
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-comment">/// Structured error returned by ManifestFile.load and DaemonPersistence.loadManifest.</span>
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-comment">/// W26(R12): Replaces the stringly-typed &quot;No manifest file found&quot; sentinel.</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ManifestLoadError</span> <span class="hljs-symbol">=</span>
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotFound</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">IoError</span> <span class="hljs-keyword">of</span> string
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">CorruptData</span> <span class="hljs-keyword">of</span> string
<a id="L37"></a><span class="ln">  37</span>  
<a id="L38"></a><span class="ln">  38</span>    <span class="hljs-comment">/// Indicates whether manifest data was loaded from the primary file or backup.</span>
<a id="L39"></a><span class="ln">  39</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ManifestSource</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Primary</span> <span class="hljs-symbol">|</span> <span class="hljs-title">Backup</span>
<a id="L41"></a><span class="ln">  41</span>  
<a id="L42"></a><span class="ln">  42</span>  
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">/// Writer for .sagefm v1 binary format (daemon session manifest).</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">ManifestWriter</span> <span class="hljs-symbol">=</span>
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-keyword">open</span> <span class="hljs-title">ManifestTypes</span>
<a id="L46"></a><span class="ln">  46</span>  
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> writeSess (entries<span class="hljs-symbol">:</span> <span class="hljs-title">ManifestSessionEntry</span> list) <span class="hljs-symbol">:</span> byte[] <span class="hljs-symbol">=</span>
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>()
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-keyword">use</span> bw <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryWriter</span>(ms)
<a id="L50"></a><span class="ln">  50</span>      bw.<span class="hljs-title">Write</span>(uint32 (<span class="hljs-title">List</span>.length entries))
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-keyword">for</span> e <span class="hljs-keyword">in</span> entries <span class="hljs-keyword">do</span>
<a id="L52"></a><span class="ln">  52</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw e.<span class="hljs-title">SessionId</span>
<a id="L53"></a><span class="ln">  53</span>        bw.<span class="hljs-title">Write</span>(uint32 (<span class="hljs-title">List</span>.length e.<span class="hljs-title">Projects</span>))
<a id="L54"></a><span class="ln">  54</span>        <span class="hljs-keyword">for</span> p <span class="hljs-keyword">in</span> e.<span class="hljs-title">Projects</span> <span class="hljs-keyword">do</span>
<a id="L55"></a><span class="ln">  55</span>          <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw p
<a id="L56"></a><span class="ln">  56</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw e.<span class="hljs-title">WorkingDir</span>
<a id="L57"></a><span class="ln">  57</span>        bw.<span class="hljs-title">Write</span>(e.<span class="hljs-title">CreatedAt</span>.<span class="hljs-title">ToUnixTimeMilliseconds</span>())
<a id="L58"></a><span class="ln">  58</span>        <span class="hljs-keyword">match</span> e.<span class="hljs-title">StoppedAt</span> <span class="hljs-keyword">with</span>
<a id="L59"></a><span class="ln">  59</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> bw.<span class="hljs-title">Write</span>(<span class="hljs-symbol">-</span><span class="hljs-number">1L</span>)
<a id="L60"></a><span class="ln">  60</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> dto <span class="hljs-symbol">-&gt;</span> bw.<span class="hljs-title">Write</span>(dto.<span class="hljs-title">ToUnixTimeMilliseconds</span>())
<a id="L61"></a><span class="ln">  61</span>      bw.<span class="hljs-title">Flush</span>()
<a id="L62"></a><span class="ln">  62</span>      ms.<span class="hljs-title">ToArray</span>()
<a id="L63"></a><span class="ln">  63</span>  
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-keyword">let</span> currentFormatVersion <span class="hljs-symbol">=</span> <span class="hljs-number">1us</span>
<a id="L65"></a><span class="ln">  65</span>  
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-keyword">let</span> write (data<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonManifestData</span>) <span class="hljs-symbol">:</span> byte[] <span class="hljs-symbol">=</span>
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-keyword">let</span> sessPayload <span class="hljs-symbol">=</span> writeSess data.<span class="hljs-title">Entries</span>
<a id="L68"></a><span class="ln">  68</span>      <span class="hljs-keyword">let</span> sectionCount <span class="hljs-symbol">=</span> <span class="hljs-number">1u</span>
<a id="L69"></a><span class="ln">  69</span>      <span class="hljs-keyword">let</span> headerSize <span class="hljs-symbol">=</span> <span class="hljs-number">64</span>
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-keyword">let</span> dirEntrySize <span class="hljs-symbol">=</span> <span class="hljs-number">16</span>
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-keyword">let</span> dirSize <span class="hljs-symbol">=</span> int sectionCount <span class="hljs-symbol">*</span> dirEntrySize
<a id="L72"></a><span class="ln">  72</span>  
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-keyword">let</span> sessOffset <span class="hljs-symbol">=</span> uint64 (headerSize <span class="hljs-symbol">+</span> dirSize)
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-keyword">let</span> totalSize <span class="hljs-symbol">=</span> sessOffset <span class="hljs-symbol">+</span> uint64 sessPayload.<span class="hljs-title">Length</span>
<a id="L75"></a><span class="ln">  75</span>  
<a id="L76"></a><span class="ln">  76</span>      <span class="hljs-keyword">let</span> sessCrc <span class="hljs-symbol">=</span> <span class="hljs-title">Crc32</span>.computeAll sessPayload
<a id="L77"></a><span class="ln">  77</span>  
<a id="L78"></a><span class="ln">  78</span>      <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>()
<a id="L79"></a><span class="ln">  79</span>      <span class="hljs-keyword">use</span> bw <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryWriter</span>(ms)
<a id="L80"></a><span class="ln">  80</span>  
<a id="L81"></a><span class="ln">  81</span>      <span class="hljs-comment">// Header (64 bytes)</span>
<a id="L82"></a><span class="ln">  82</span>      bw.<span class="hljs-title">Write</span>([<span class="hljs-symbol">|</span> <span class="hljs-number">0x53uy</span>; <span class="hljs-number">0x46uy</span>; <span class="hljs-number">0x4Duy</span>; <span class="hljs-number">0x31uy</span> <span class="hljs-symbol">|</span>]) <span class="hljs-comment">// &quot;SFM1&quot;</span>
<a id="L83"></a><span class="ln">  83</span>      bw.<span class="hljs-title">Write</span>(currentFormatVersion)                    <span class="hljs-comment">// format_version</span>
<a id="L84"></a><span class="ln">  84</span>      bw.<span class="hljs-title">Write</span>(<span class="hljs-number">1us</span>)                                     <span class="hljs-comment">// min_reader_version</span>
<a id="L85"></a><span class="ln">  85</span>      bw.<span class="hljs-title">Write</span>(sectionCount)                            <span class="hljs-comment">// section_count</span>
<a id="L86"></a><span class="ln">  86</span>      bw.<span class="hljs-title">Write</span>(<span class="hljs-number">0u</span>)                                      <span class="hljs-comment">// flags</span>
<a id="L87"></a><span class="ln">  87</span>      bw.<span class="hljs-title">Write</span>(data.<span class="hljs-title">CreatedAtMs</span>)                        <span class="hljs-comment">// created_at_ms</span>
<a id="L88"></a><span class="ln">  88</span>      bw.<span class="hljs-title">Write</span>(totalSize)                               <span class="hljs-comment">// total_file_size</span>
<a id="L89"></a><span class="ln">  89</span>      bw.<span class="hljs-title">Write</span>(uint32 (<span class="hljs-title">List</span>.length data.<span class="hljs-title">Entries</span>))       <span class="hljs-comment">// session_count</span>
<a id="L90"></a><span class="ln">  90</span>      bw.<span class="hljs-title">Write</span>(<span class="hljs-number">0u</span>)                                      <span class="hljs-comment">// header_crc placeholder @36</span>
<a id="L91"></a><span class="ln">  91</span>      <span class="hljs-title">BinaryPrimitives</span>.writeLpStringOption bw data.<span class="hljs-title">ActiveSessionId</span>
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-keyword">let</span> pos <span class="hljs-symbol">=</span> int ms.<span class="hljs-title">Position</span>
<a id="L93"></a><span class="ln">  93</span>      <span class="hljs-keyword">let</span> padLen <span class="hljs-symbol">=</span> headerSize <span class="hljs-symbol">-</span> pos
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-keyword">match</span> padLen <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L95"></a><span class="ln">  95</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> bw.<span class="hljs-title">Write</span>(<span class="hljs-title">Array</span>.zeroCreate<span class="hljs-symbol">&lt;</span>byte<span class="hljs-symbol">&gt;</span> padLen)
<a id="L96"></a><span class="ln">  96</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-keyword">when</span> padLen <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L98"></a><span class="ln">  98</span>        invalidOp (sprintf <span class="hljs-string">&quot;Manifest header overflow: ActiveSessionId is too long. padLen=%d. Use shorter session IDs (max ~20 chars).&quot;</span> padLen)
<a id="L99"></a><span class="ln">  99</span>  
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-comment">// Directory (1 &#215; 16 bytes: tag:u32 + offset:u64 + crc:u32)</span>
<a id="L101"></a><span class="ln"> 101</span>      bw.<span class="hljs-title">Write</span>(<span class="hljs-number">0x53455353u</span>); bw.<span class="hljs-title">Write</span>(sessOffset); bw.<span class="hljs-title">Write</span>(sessCrc) <span class="hljs-comment">// SESS</span>
<a id="L102"></a><span class="ln"> 102</span>  
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-comment">// Payload</span>
<a id="L104"></a><span class="ln"> 104</span>      bw.<span class="hljs-title">Write</span>(sessPayload)
<a id="L105"></a><span class="ln"> 105</span>      bw.<span class="hljs-title">Flush</span>()
<a id="L106"></a><span class="ln"> 106</span>  
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-comment">// Patch header CRC</span>
<a id="L108"></a><span class="ln"> 108</span>      <span class="hljs-keyword">let</span> result <span class="hljs-symbol">=</span> ms.<span class="hljs-title">ToArray</span>()
<a id="L109"></a><span class="ln"> 109</span>      <span class="hljs-keyword">let</span> forCrc <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.copy result
<a id="L110"></a><span class="ln"> 110</span>      forCrc.[<span class="hljs-number">36</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0uy</span>; forCrc.[<span class="hljs-number">37</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0uy</span>; forCrc.[<span class="hljs-number">38</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0uy</span>; forCrc.[<span class="hljs-number">39</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0uy</span>
<a id="L111"></a><span class="ln"> 111</span>      <span class="hljs-keyword">let</span> hcrc <span class="hljs-symbol">=</span> <span class="hljs-title">Crc32</span>.computeAll forCrc
<a id="L112"></a><span class="ln"> 112</span>      <span class="hljs-keyword">let</span> cb <span class="hljs-symbol">=</span> <span class="hljs-title">BitConverter</span>.<span class="hljs-title">GetBytes</span>(hcrc)
<a id="L113"></a><span class="ln"> 113</span>      <span class="hljs-title">Array</span>.<span class="hljs-title">Copy</span>(cb, <span class="hljs-number">0</span>, result, <span class="hljs-number">36</span>, <span class="hljs-number">4</span>)
<a id="L114"></a><span class="ln"> 114</span>      result
<a id="L115"></a><span class="ln"> 115</span>  
<a id="L116"></a><span class="ln"> 116</span>  
<a id="L117"></a><span class="ln"> 117</span>  <span class="hljs-comment">/// Reader for .sagefm v1 binary format.</span>
<a id="L118"></a><span class="ln"> 118</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">ManifestReader</span> <span class="hljs-symbol">=</span>
<a id="L119"></a><span class="ln"> 119</span>    <span class="hljs-keyword">open</span> <span class="hljs-title">ManifestTypes</span>
<a id="L120"></a><span class="ln"> 120</span>  
<a id="L121"></a><span class="ln"> 121</span>    <span class="hljs-keyword">let</span> readerVersion <span class="hljs-symbol">=</span> <span class="hljs-number">1us</span>
<a id="L122"></a><span class="ln"> 122</span>  
<a id="L123"></a><span class="ln"> 123</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> err msg <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>&#39;a, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Error</span> msg
<a id="L124"></a><span class="ln"> 124</span>  
<a id="L125"></a><span class="ln"> 125</span>    <span class="hljs-keyword">let</span> read (data<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DaemonManifestData</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L126"></a><span class="ln"> 126</span>      <span class="hljs-keyword">try</span>
<a id="L127"></a><span class="ln"> 127</span>        <span class="hljs-keyword">match</span> data.<span class="hljs-title">Length</span> <span class="hljs-symbol">&lt;</span> <span class="hljs-number">64</span> <span class="hljs-keyword">with</span>
<a id="L128"></a><span class="ln"> 128</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> err <span class="hljs-string">&quot;File too small for header&quot;</span>
<a id="L129"></a><span class="ln"> 129</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L130"></a><span class="ln"> 130</span>  
<a id="L131"></a><span class="ln"> 131</span>        <span class="hljs-keyword">match</span> data.[<span class="hljs-number">0</span>] <span class="hljs-symbol">=</span> <span class="hljs-number">0x53uy</span> <span class="hljs-symbol">&amp;&amp;</span> data.[<span class="hljs-number">1</span>] <span class="hljs-symbol">=</span> <span class="hljs-number">0x46uy</span> <span class="hljs-symbol">&amp;&amp;</span> data.[<span class="hljs-number">2</span>] <span class="hljs-symbol">=</span> <span class="hljs-number">0x4Duy</span> <span class="hljs-symbol">&amp;&amp;</span> data.[<span class="hljs-number">3</span>] <span class="hljs-symbol">=</span> <span class="hljs-number">0x31uy</span> <span class="hljs-keyword">with</span>
<a id="L132"></a><span class="ln"> 132</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> err <span class="hljs-string">&quot;Invalid magic bytes (expected SFM1)&quot;</span>
<a id="L133"></a><span class="ln"> 133</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L134"></a><span class="ln"> 134</span>  
<a id="L135"></a><span class="ln"> 135</span>        <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>(data)
<a id="L136"></a><span class="ln"> 136</span>        <span class="hljs-keyword">use</span> br <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryReader</span>(ms)
<a id="L137"></a><span class="ln"> 137</span>  
<a id="L138"></a><span class="ln"> 138</span>        br.<span class="hljs-title">ReadBytes</span>(<span class="hljs-number">4</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L139"></a><span class="ln"> 139</span>        <span class="hljs-keyword">let</span> formatVersion <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt16</span>()
<a id="L140"></a><span class="ln"> 140</span>  
<a id="L141"></a><span class="ln"> 141</span>        <span class="hljs-keyword">match</span> formatVersion <span class="hljs-keyword">with</span>
<a id="L142"></a><span class="ln"> 142</span>        <span class="hljs-symbol">|</span> <span class="hljs-number">0us</span> <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;Unsupported format version %d&quot;</span> formatVersion)
<a id="L143"></a><span class="ln"> 143</span>        <span class="hljs-symbol">|</span> v <span class="hljs-keyword">when</span> v <span class="hljs-symbol">&gt;</span> <span class="hljs-title">ManifestWriter</span>.currentFormatVersion <span class="hljs-symbol">-&gt;</span>
<a id="L144"></a><span class="ln"> 144</span>          err (sprintf <span class="hljs-string">&quot;Unsupported format version %d (expected %d)&quot;</span> v <span class="hljs-title">ManifestWriter</span>.currentFormatVersion)
<a id="L145"></a><span class="ln"> 145</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L146"></a><span class="ln"> 146</span>  
<a id="L147"></a><span class="ln"> 147</span>        <span class="hljs-keyword">let</span> minReaderVersion <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt16</span>()
<a id="L148"></a><span class="ln"> 148</span>        <span class="hljs-keyword">let</span> rawSectionCount <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt32</span>()
<a id="L149"></a><span class="ln"> 149</span>        <span class="hljs-keyword">let</span> _flags <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt32</span>()
<a id="L150"></a><span class="ln"> 150</span>        <span class="hljs-keyword">let</span> createdAtMs <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadInt64</span>()
<a id="L151"></a><span class="ln"> 151</span>        <span class="hljs-keyword">let</span> declaredTotalSize <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt64</span>()
<a id="L152"></a><span class="ln"> 152</span>        <span class="hljs-keyword">let</span> declaredSessionCount <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt32</span>()
<a id="L153"></a><span class="ln"> 153</span>        <span class="hljs-keyword">let</span> storedCrc <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt32</span>()
<a id="L154"></a><span class="ln"> 154</span>  
<a id="L155"></a><span class="ln"> 155</span>        <span class="hljs-comment">// W15(R10): The stored CRC covers the ENTIRE file (header + payload) with bytes [36..39]</span>
<a id="L156"></a><span class="ln"> 156</span>        <span class="hljs-comment">// zeroed, so payload corruption also trips it. The error message below says</span>
<a id="L157"></a><span class="ln"> 157</span>        <span class="hljs-comment">// &quot;File integrity CRC&quot; for that reason and never calls it a header CRC.</span>
<a id="L158"></a><span class="ln"> 158</span>        <span class="hljs-keyword">let</span> forCrc <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.copy data
<a id="L159"></a><span class="ln"> 159</span>        forCrc.[<span class="hljs-number">36</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0uy</span>; forCrc.[<span class="hljs-number">37</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0uy</span>; forCrc.[<span class="hljs-number">38</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0uy</span>; forCrc.[<span class="hljs-number">39</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0uy</span>
<a id="L160"></a><span class="ln"> 160</span>        <span class="hljs-keyword">let</span> computedCrc <span class="hljs-symbol">=</span> <span class="hljs-title">Crc32</span>.computeAll forCrc
<a id="L161"></a><span class="ln"> 161</span>        <span class="hljs-keyword">match</span> storedCrc <span class="hljs-symbol">=</span> computedCrc <span class="hljs-keyword">with</span>
<a id="L162"></a><span class="ln"> 162</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L163"></a><span class="ln"> 163</span>          <span class="hljs-title">Instrumentation</span>.persistenceCrcErrors.<span class="hljs-title">Add</span>(
<a id="L164"></a><span class="ln"> 164</span>            <span class="hljs-number">1L</span>, <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">KeyValuePair</span>(<span class="hljs-string">&quot;format&quot;</span>, box <span class="hljs-string">&quot;sfm1&quot;</span>))
<a id="L165"></a><span class="ln"> 165</span>          err (sprintf <span class="hljs-string">&quot;File integrity CRC mismatch (whole-file check): stored=%08x computed=%08x&quot;</span> storedCrc computedCrc)
<a id="L166"></a><span class="ln"> 166</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L167"></a><span class="ln"> 167</span>  
<a id="L168"></a><span class="ln"> 168</span>        <span class="hljs-comment">// Header-declared sizes are cross-checked against the actual bytes: the</span>
<a id="L169"></a><span class="ln"> 169</span>        <span class="hljs-comment">// CRC gate protects against corruption, not against a CONSISTENT hostile</span>
<a id="L170"></a><span class="ln"> 170</span>        <span class="hljs-comment">// rewrite that recomputes the CRC over inflated header fields. A declared</span>
<a id="L171"></a><span class="ln"> 171</span>        <span class="hljs-comment">// total size or session count that does not match the real payload is a</span>
<a id="L172"></a><span class="ln"> 172</span>        <span class="hljs-comment">// clean parse error, never silently trusted.</span>
<a id="L173"></a><span class="ln"> 173</span>        <span class="hljs-keyword">let</span> headerAndPayloadLen <span class="hljs-symbol">=</span> uint64 data.<span class="hljs-title">Length</span>
<a id="L174"></a><span class="ln"> 174</span>        <span class="hljs-keyword">match</span> declaredTotalSize <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-number">0UL</span> <span class="hljs-symbol">&amp;&amp;</span> declaredTotalSize <span class="hljs-symbol">&lt;&gt;</span> headerAndPayloadLen <span class="hljs-keyword">with</span>
<a id="L175"></a><span class="ln"> 175</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;Declared total size %d does not match actual file size %d&quot;</span> declaredTotalSize headerAndPayloadLen)
<a id="L176"></a><span class="ln"> 176</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L177"></a><span class="ln"> 177</span>        <span class="hljs-comment">// Directory capacity: after the 64-byte header, each entry is 16 bytes</span>
<a id="L178"></a><span class="ln"> 178</span>        <span class="hljs-comment">// (u32 tag + u64 offset + u32 crc). Cap sectionCount by what physically</span>
<a id="L179"></a><span class="ln"> 179</span>        <span class="hljs-comment">// fits so a hostile count fails cleanly instead of looping out of bounds.</span>
<a id="L180"></a><span class="ln"> 180</span>        <span class="hljs-keyword">let</span> maxSections <span class="hljs-symbol">=</span> uint32 ((data.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-number">64</span>) <span class="hljs-symbol">/</span> <span class="hljs-number">16</span>)
<a id="L181"></a><span class="ln"> 181</span>        <span class="hljs-keyword">match</span> rawSectionCount <span class="hljs-symbol">&gt;</span> maxSections <span class="hljs-keyword">with</span>
<a id="L182"></a><span class="ln"> 182</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;Header section count %d exceeds directory capacity %d&quot;</span> rawSectionCount maxSections)
<a id="L183"></a><span class="ln"> 183</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L184"></a><span class="ln"> 184</span>        <span class="hljs-keyword">let</span> sectionCount <span class="hljs-symbol">=</span> int rawSectionCount
<a id="L185"></a><span class="ln"> 185</span>  
<a id="L186"></a><span class="ln"> 186</span>        <span class="hljs-keyword">let</span> activeSessionId <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpStringOption br
<a id="L187"></a><span class="ln"> 187</span>        ms.<span class="hljs-title">Position</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">64L</span>
<a id="L188"></a><span class="ln"> 188</span>  
<a id="L189"></a><span class="ln"> 189</span>        <span class="hljs-keyword">match</span> minReaderVersion <span class="hljs-symbol">&gt;</span> readerVersion <span class="hljs-keyword">with</span>
<a id="L190"></a><span class="ln"> 190</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;Format requires reader v%d but we are v%d&quot;</span> minReaderVersion readerVersion)
<a id="L191"></a><span class="ln"> 191</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L192"></a><span class="ln"> 192</span>  
<a id="L193"></a><span class="ln"> 193</span>        <span class="hljs-keyword">let</span> dirEntries <span class="hljs-symbol">=</span>
<a id="L194"></a><span class="ln"> 194</span>          [ <span class="hljs-keyword">for</span> _ <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. sectionCount <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-keyword">do</span>
<a id="L195"></a><span class="ln"> 195</span>              <span class="hljs-keyword">let</span> tag <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt32</span>()
<a id="L196"></a><span class="ln"> 196</span>              <span class="hljs-keyword">let</span> offset <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt64</span>()
<a id="L197"></a><span class="ln"> 197</span>              <span class="hljs-keyword">let</span> crc <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt32</span>()
<a id="L198"></a><span class="ln"> 198</span>              (tag, offset, crc) ]
<a id="L199"></a><span class="ln"> 199</span>  
<a id="L200"></a><span class="ln"> 200</span>        <span class="hljs-keyword">let</span> sessEntry <span class="hljs-symbol">=</span> dirEntries <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> (t, _, _) <span class="hljs-symbol">-&gt;</span> t <span class="hljs-symbol">=</span> <span class="hljs-number">0x53455353u</span>)
<a id="L201"></a><span class="ln"> 201</span>        <span class="hljs-keyword">match</span> sessEntry <span class="hljs-keyword">with</span>
<a id="L202"></a><span class="ln"> 202</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> err <span class="hljs-string">&quot;Missing SESS section&quot;</span>
<a id="L203"></a><span class="ln"> 203</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (_, sessOffset, sessCrcStored) <span class="hljs-symbol">-&gt;</span>
<a id="L204"></a><span class="ln"> 204</span>  
<a id="L205"></a><span class="ln"> 205</span>        <span class="hljs-comment">// Validate every directory offset stays inside the file (hostile rewrite</span>
<a id="L206"></a><span class="ln"> 206</span>        <span class="hljs-comment">// protection — CRC alone cannot catch a consistent rewrite).</span>
<a id="L207"></a><span class="ln"> 207</span>        <span class="hljs-keyword">let</span> dirOob <span class="hljs-symbol">=</span>
<a id="L208"></a><span class="ln"> 208</span>          dirEntries
<a id="L209"></a><span class="ln"> 209</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> (_, o, _) <span class="hljs-symbol">-&gt;</span> o <span class="hljs-symbol">&gt;=</span> uint64 data.<span class="hljs-title">Length</span>)
<a id="L210"></a><span class="ln"> 210</span>        <span class="hljs-keyword">match</span> dirOob <span class="hljs-keyword">with</span>
<a id="L211"></a><span class="ln"> 211</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (t, o, _) <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;Section 0x%08X offset %d exceeds file length %d&quot;</span> t o data.<span class="hljs-title">Length</span>)
<a id="L212"></a><span class="ln"> 212</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L213"></a><span class="ln"> 213</span>  
<a id="L214"></a><span class="ln"> 214</span>        <span class="hljs-keyword">let</span> payloadStart <span class="hljs-symbol">=</span> int sessOffset
<a id="L215"></a><span class="ln"> 215</span>        <span class="hljs-keyword">let</span> payloadEnd <span class="hljs-symbol">=</span>
<a id="L216"></a><span class="ln"> 216</span>          dirEntries
<a id="L217"></a><span class="ln"> 217</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (_, o, _) <span class="hljs-symbol">-&gt;</span> int o)
<a id="L218"></a><span class="ln"> 218</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> o <span class="hljs-symbol">-&gt;</span> o <span class="hljs-symbol">&gt;</span> payloadStart)
<a id="L219"></a><span class="ln"> 219</span>          <span class="hljs-symbol">|&gt;</span> (<span class="hljs-keyword">fun</span> offsets <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">match</span> offsets <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> data.<span class="hljs-title">Length</span> <span class="hljs-symbol">|</span> xs <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">List</span>.min xs)
<a id="L220"></a><span class="ln"> 220</span>        <span class="hljs-keyword">let</span> payload <span class="hljs-symbol">=</span> data.[payloadStart .. payloadEnd <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>]
<a id="L221"></a><span class="ln"> 221</span>  
<a id="L222"></a><span class="ln"> 222</span>        <span class="hljs-keyword">let</span> payloadCrc <span class="hljs-symbol">=</span> <span class="hljs-title">Crc32</span>.computeAll payload
<a id="L223"></a><span class="ln"> 223</span>        <span class="hljs-keyword">match</span> payloadCrc <span class="hljs-symbol">=</span> sessCrcStored <span class="hljs-keyword">with</span>
<a id="L224"></a><span class="ln"> 224</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L225"></a><span class="ln"> 225</span>          <span class="hljs-title">Instrumentation</span>.persistenceCrcErrors.<span class="hljs-title">Add</span>(
<a id="L226"></a><span class="ln"> 226</span>            <span class="hljs-number">1L</span>, <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">KeyValuePair</span>(<span class="hljs-string">&quot;format&quot;</span>, box <span class="hljs-string">&quot;sfm1&quot;</span>))
<a id="L227"></a><span class="ln"> 227</span>          err (sprintf <span class="hljs-string">&quot;SESS CRC mismatch: stored=%08x computed=%08x&quot;</span> sessCrcStored payloadCrc)
<a id="L228"></a><span class="ln"> 228</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L229"></a><span class="ln"> 229</span>  
<a id="L230"></a><span class="ln"> 230</span>        <span class="hljs-keyword">use</span> pms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>(payload)
<a id="L231"></a><span class="ln"> 231</span>        <span class="hljs-keyword">use</span> pbr <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryReader</span>(pms)
<a id="L232"></a><span class="ln"> 232</span>        <span class="hljs-keyword">let</span> payloadLen <span class="hljs-symbol">=</span> pms.<span class="hljs-title">Length</span>
<a id="L233"></a><span class="ln"> 233</span>        <span class="hljs-comment">// Each session entry needs at least: lp-string sid (4 prefix + &gt;=0),</span>
<a id="L234"></a><span class="ln"> 234</span>        <span class="hljs-comment">// u32 projCount, lp-string workDir, two int64 timestamps — floor of 4</span>
<a id="L235"></a><span class="ln"> 235</span>        <span class="hljs-comment">// bytes per plausible entry is impossible; use a generous physical cap:</span>
<a id="L236"></a><span class="ln"> 236</span>        <span class="hljs-comment">// every entry must contain &gt;= 24 bytes of fixed fields (sid prefix 4 +</span>
<a id="L237"></a><span class="ln"> 237</span>        <span class="hljs-comment">// projCount 4 + workDir prefix 4 + 16 timestamp bytes) so no more than</span>
<a id="L238"></a><span class="ln"> 238</span>        <span class="hljs-comment">// payload/24 entries can exist. Anything more is a hostile header.</span>
<a id="L239"></a><span class="ln"> 239</span>        <span class="hljs-keyword">let</span> rawCount <span class="hljs-symbol">=</span> pbr.<span class="hljs-title">ReadUInt32</span>() <span class="hljs-symbol">|&gt;</span> int64
<a id="L240"></a><span class="ln"> 240</span>        <span class="hljs-keyword">let</span> maxEntries <span class="hljs-symbol">=</span> max <span class="hljs-number">0L</span> (payloadLen <span class="hljs-symbol">-</span> <span class="hljs-number">4L</span>) <span class="hljs-symbol">/</span> <span class="hljs-number">24L</span>
<a id="L241"></a><span class="ln"> 241</span>        <span class="hljs-keyword">match</span> rawCount <span class="hljs-symbol">&gt;</span> maxEntries <span class="hljs-keyword">with</span>
<a id="L242"></a><span class="ln"> 242</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;SESS count %d exceeds section payload capacity %d&quot;</span> rawCount maxEntries)
<a id="L243"></a><span class="ln"> 243</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L244"></a><span class="ln"> 244</span>        <span class="hljs-keyword">let</span> count <span class="hljs-symbol">=</span> int rawCount
<a id="L245"></a><span class="ln"> 245</span>        <span class="hljs-keyword">let</span> budget () <span class="hljs-symbol">=</span> max <span class="hljs-number">0L</span> (pms.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> pms.<span class="hljs-title">Position</span>)
<a id="L246"></a><span class="ln"> 246</span>        <span class="hljs-keyword">let</span> entries <span class="hljs-symbol">=</span>
<a id="L247"></a><span class="ln"> 247</span>          [ <span class="hljs-keyword">for</span> _ <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. count <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-keyword">do</span>
<a id="L248"></a><span class="ln"> 248</span>              <span class="hljs-keyword">let</span> sid <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpStringBounded pbr (budget ())
<a id="L249"></a><span class="ln"> 249</span>              <span class="hljs-keyword">let</span> projCount <span class="hljs-symbol">=</span> pbr.<span class="hljs-title">ReadUInt32</span>() <span class="hljs-symbol">|&gt;</span> int64
<a id="L250"></a><span class="ln"> 250</span>              <span class="hljs-comment">// Same physical-cap discipline per entry: each project needs an</span>
<a id="L251"></a><span class="ln"> 251</span>              <span class="hljs-comment">// lp-string &gt;= 4 bytes (prefix), and the fixed fields already</span>
<a id="L252"></a><span class="ln"> 252</span>              <span class="hljs-comment">// consumed budget; bound by what remains. Throwing flows to the</span>
<a id="L253"></a><span class="ln"> 253</span>              <span class="hljs-comment">// enclosing try/with which converts to a clean parse error.</span>
<a id="L254"></a><span class="ln"> 254</span>              <span class="hljs-keyword">let</span> remaining <span class="hljs-symbol">=</span> budget ()
<a id="L255"></a><span class="ln"> 255</span>              <span class="hljs-keyword">if</span> projCount <span class="hljs-symbol">&gt;</span> max <span class="hljs-number">0L</span> (remaining <span class="hljs-symbol">/</span> <span class="hljs-number">4L</span>) <span class="hljs-keyword">then</span>
<a id="L256"></a><span class="ln"> 256</span>                invalidOp (sprintf <span class="hljs-string">&quot;SESS project count %d exceeds remaining payload %d&quot;</span> projCount remaining)
<a id="L257"></a><span class="ln"> 257</span>              <span class="hljs-keyword">let</span> projects <span class="hljs-symbol">=</span> [ <span class="hljs-keyword">for</span> _ <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. int projCount <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-keyword">do</span> <span class="hljs-title">BinaryPrimitives</span>.readLpStringBounded pbr (budget ()) ]
<a id="L258"></a><span class="ln"> 258</span>              <span class="hljs-keyword">let</span> workDir <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpStringBounded pbr (budget ())
<a id="L259"></a><span class="ln"> 259</span>              <span class="hljs-keyword">let</span> createdMs <span class="hljs-symbol">=</span> pbr.<span class="hljs-title">ReadInt64</span>()
<a id="L260"></a><span class="ln"> 260</span>              <span class="hljs-keyword">let</span> stoppedMs <span class="hljs-symbol">=</span> pbr.<span class="hljs-title">ReadInt64</span>()
<a id="L261"></a><span class="ln"> 261</span>              {
<a id="L262"></a><span class="ln"> 262</span>                <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> sid
<a id="L263"></a><span class="ln"> 263</span>                <span class="hljs-title">Projects</span> <span class="hljs-symbol">=</span> projects
<a id="L264"></a><span class="ln"> 264</span>                <span class="hljs-title">WorkingDir</span> <span class="hljs-symbol">=</span> workDir
<a id="L265"></a><span class="ln"> 265</span>                <span class="hljs-title">CreatedAt</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">FromUnixTimeMilliseconds</span>(createdMs)
<a id="L266"></a><span class="ln"> 266</span>                <span class="hljs-title">StoppedAt</span> <span class="hljs-symbol">=</span>
<a id="L267"></a><span class="ln"> 267</span>                  <span class="hljs-keyword">match</span> stoppedMs <span class="hljs-keyword">with</span>
<a id="L268"></a><span class="ln"> 268</span>                  <span class="hljs-symbol">|</span> <span class="hljs-symbol">-</span><span class="hljs-number">1L</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L269"></a><span class="ln"> 269</span>                  <span class="hljs-symbol">|</span> v <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">FromUnixTimeMilliseconds</span>(v))
<a id="L270"></a><span class="ln"> 270</span>              } ]
<a id="L271"></a><span class="ln"> 271</span>  
<a id="L272"></a><span class="ln"> 272</span>        <span class="hljs-comment">// declaredSessionCount is advisory in the header; when nonzero it must</span>
<a id="L273"></a><span class="ln"> 273</span>        <span class="hljs-comment">// match what was actually parsed (a consistent rewrite that inflates it</span>
<a id="L274"></a><span class="ln"> 274</span>        <span class="hljs-comment">// gets caught here, not silently trusted).</span>
<a id="L275"></a><span class="ln"> 275</span>        <span class="hljs-keyword">let</span> parsedCount <span class="hljs-symbol">=</span> entries <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.length
<a id="L276"></a><span class="ln"> 276</span>        <span class="hljs-keyword">match</span> declaredSessionCount <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-number">0u</span> <span class="hljs-symbol">&amp;&amp;</span> declaredSessionCount <span class="hljs-symbol">&lt;&gt;</span> uint32 parsedCount <span class="hljs-keyword">with</span>
<a id="L277"></a><span class="ln"> 277</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;Declared session count %d does not match parsed count %d&quot;</span> declaredSessionCount parsedCount)
<a id="L278"></a><span class="ln"> 278</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L279"></a><span class="ln"> 279</span>  
<a id="L280"></a><span class="ln"> 280</span>        <span class="hljs-title">Ok</span> {
<a id="L281"></a><span class="ln"> 281</span>          <span class="hljs-title">Entries</span> <span class="hljs-symbol">=</span> entries
<a id="L282"></a><span class="ln"> 282</span>          <span class="hljs-title">ActiveSessionId</span> <span class="hljs-symbol">=</span> activeSessionId
<a id="L283"></a><span class="ln"> 283</span>          <span class="hljs-title">CreatedAtMs</span> <span class="hljs-symbol">=</span> createdAtMs
<a id="L284"></a><span class="ln"> 284</span>        }
<a id="L285"></a><span class="ln"> 285</span>  
<a id="L286"></a><span class="ln"> 286</span>      <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L287"></a><span class="ln"> 287</span>        err (sprintf <span class="hljs-string">&quot;Failed to parse manifest: %s&quot;</span> ex.<span class="hljs-title">Message</span>)
<a id="L288"></a><span class="ln"> 288</span>  
<a id="L289"></a><span class="ln"> 289</span>  
<a id="L290"></a><span class="ln"> 290</span>  <span class="hljs-comment">/// File I/O for .sagefm daemon manifest.</span>
<a id="L291"></a><span class="ln"> 291</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">ManifestFile</span> <span class="hljs-symbol">=</span>
<a id="L292"></a><span class="ln"> 292</span>    <span class="hljs-keyword">open</span> <span class="hljs-title">ManifestTypes</span>
<a id="L293"></a><span class="ln"> 293</span>  
<a id="L294"></a><span class="ln"> 294</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> manifestPath (sageFsDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L295"></a><span class="ln"> 295</span>      <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(sageFsDir, <span class="hljs-string">&quot;daemon.sagefm&quot;</span>)
<a id="L296"></a><span class="ln"> 296</span>  
<a id="L297"></a><span class="ln"> 297</span>    <span class="hljs-comment">/// Save manifest to .sagefm with atomic write.</span>
<a id="L298"></a><span class="ln"> 298</span>    <span class="hljs-comment">/// Creates a .bak backup of the current manifest before overwriting.</span>
<a id="L299"></a><span class="ln"> 299</span>    <span class="hljs-comment">/// The temp file is unique per write, so no two writes can share (and</span>
<a id="L300"></a><span class="ln"> 300</span>    <span class="hljs-comment">/// clobber) one staging file; it is removed if the write does not complete.</span>
<a id="L301"></a><span class="ln"> 301</span>    <span class="hljs-keyword">let</span> save (sageFsDir<span class="hljs-symbol">:</span> string) (data<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonManifestData</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L302"></a><span class="ln"> 302</span>      <span class="hljs-keyword">let</span> path <span class="hljs-symbol">=</span> manifestPath sageFsDir
<a id="L303"></a><span class="ln"> 303</span>      <span class="hljs-keyword">let</span> tmpPath <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;%s.%s.tmp&quot;</span> path (<span class="hljs-title">Guid</span>.<span class="hljs-title">NewGuid</span>().<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;N&quot;</span>))
<a id="L304"></a><span class="ln"> 304</span>      <span class="hljs-keyword">try</span>
<a id="L305"></a><span class="ln"> 305</span>        <span class="hljs-keyword">try</span>
<a id="L306"></a><span class="ln"> 306</span>          <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span>(sageFsDir) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L307"></a><span class="ln"> 307</span>          <span class="hljs-keyword">let</span> bakPath <span class="hljs-symbol">=</span> path <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.bak&quot;</span>
<a id="L308"></a><span class="ln"> 308</span>          <span class="hljs-keyword">let</span> bytes <span class="hljs-symbol">=</span> <span class="hljs-title">ManifestWriter</span>.write data
<a id="L309"></a><span class="ln"> 309</span>          <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllBytes</span>(tmpPath, bytes)
<a id="L310"></a><span class="ln"> 310</span>          <span class="hljs-comment">// Best-effort backup — don&#39;t fail the save if .bak creation fails</span>
<a id="L311"></a><span class="ln"> 311</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span>(path) <span class="hljs-keyword">with</span>
<a id="L312"></a><span class="ln"> 312</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L313"></a><span class="ln"> 313</span>            <span class="hljs-keyword">try</span> <span class="hljs-title">File</span>.<span class="hljs-title">Copy</span>(path, bakPath, overwrite <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>)
<a id="L314"></a><span class="ln"> 314</span>            <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L315"></a><span class="ln"> 315</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L316"></a><span class="ln"> 316</span>          <span class="hljs-title">File</span>.<span class="hljs-title">Move</span>(tmpPath, path, overwrite <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>)
<a id="L317"></a><span class="ln"> 317</span>          <span class="hljs-title">Ok</span> path
<a id="L318"></a><span class="ln"> 318</span>        <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L319"></a><span class="ln"> 319</span>          <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;Failed to save manifest: %s&quot;</span> ex.<span class="hljs-title">Message</span>)
<a id="L320"></a><span class="ln"> 320</span>      <span class="hljs-keyword">finally</span>
<a id="L321"></a><span class="ln"> 321</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span>(tmpPath) <span class="hljs-keyword">with</span>
<a id="L322"></a><span class="ln"> 322</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">try</span> <span class="hljs-title">File</span>.<span class="hljs-title">Delete</span>(tmpPath) <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L323"></a><span class="ln"> 323</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L324"></a><span class="ln"> 324</span>  
<a id="L325"></a><span class="ln"> 325</span>    <span class="hljs-comment">/// Load manifest from .sagefm, falling back to .sagefm.bak if primary is corrupt/missing.</span>
<a id="L326"></a><span class="ln"> 326</span>    <span class="hljs-comment">/// Returns the loaded data paired with the source (Primary or Backup).</span>
<a id="L327"></a><span class="ln"> 327</span>    <span class="hljs-keyword">let</span> load (sageFsDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DaemonManifestData</span> <span class="hljs-symbol">*</span> <span class="hljs-title">ManifestSource</span>, <span class="hljs-title">ManifestLoadError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L328"></a><span class="ln"> 328</span>      <span class="hljs-keyword">let</span> path <span class="hljs-symbol">=</span> manifestPath sageFsDir
<a id="L329"></a><span class="ln"> 329</span>      <span class="hljs-keyword">let</span> bakPath <span class="hljs-symbol">=</span> path <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.bak&quot;</span>
<a id="L330"></a><span class="ln"> 330</span>      <span class="hljs-keyword">let</span> tryReadFile (filePath<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L331"></a><span class="ln"> 331</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span>(filePath) <span class="hljs-keyword">with</span>
<a id="L332"></a><span class="ln"> 332</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L333"></a><span class="ln"> 333</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L334"></a><span class="ln"> 334</span>          <span class="hljs-keyword">try</span>
<a id="L335"></a><span class="ln"> 335</span>            <span class="hljs-keyword">let</span> bytes <span class="hljs-symbol">=</span> <span class="hljs-title">File</span>.<span class="hljs-title">ReadAllBytes</span>(filePath)
<a id="L336"></a><span class="ln"> 336</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">ManifestReader</span>.read bytes <span class="hljs-keyword">with</span>
<a id="L337"></a><span class="ln"> 337</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> data <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Ok</span> data)
<a id="L338"></a><span class="ln"> 338</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> msg <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Error</span> (<span class="hljs-title">CorruptData</span> msg))
<a id="L339"></a><span class="ln"> 339</span>          <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L340"></a><span class="ln"> 340</span>            <span class="hljs-title">Some</span> (<span class="hljs-title">Error</span> (<span class="hljs-title">IoError</span> (sprintf <span class="hljs-string">&quot;Failed to read manifest: %s&quot;</span> ex.<span class="hljs-title">Message</span>)))
<a id="L341"></a><span class="ln"> 341</span>      <span class="hljs-keyword">match</span> tryReadFile path <span class="hljs-keyword">with</span>
<a id="L342"></a><span class="ln"> 342</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Ok</span> data) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> (data, <span class="hljs-title">ManifestSource</span>.<span class="hljs-title">Primary</span>)
<a id="L343"></a><span class="ln"> 343</span>      <span class="hljs-symbol">|</span> primaryResult <span class="hljs-symbol">-&gt;</span>
<a id="L344"></a><span class="ln"> 344</span>        <span class="hljs-comment">// Primary failed or missing — try backup</span>
<a id="L345"></a><span class="ln"> 345</span>        <span class="hljs-keyword">match</span> tryReadFile bakPath <span class="hljs-keyword">with</span>
<a id="L346"></a><span class="ln"> 346</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Ok</span> data) <span class="hljs-symbol">-&gt;</span>
<a id="L347"></a><span class="ln"> 347</span>          <span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[ManifestPersistence] Primary manifest corrupt or missing, recovered from backup&quot;</span>
<a id="L348"></a><span class="ln"> 348</span>          <span class="hljs-title">Ok</span> (data, <span class="hljs-title">ManifestSource</span>.<span class="hljs-title">Backup</span>)
<a id="L349"></a><span class="ln"> 349</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Error</span> backupErr) <span class="hljs-symbol">-&gt;</span>
<a id="L350"></a><span class="ln"> 350</span>          <span class="hljs-comment">// Backup also failed — return the primary error if it exists, else the backup error</span>
<a id="L351"></a><span class="ln"> 351</span>          <span class="hljs-keyword">match</span> primaryResult <span class="hljs-keyword">with</span>
<a id="L352"></a><span class="ln"> 352</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Error</span> primaryErr) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> primaryErr
<a id="L353"></a><span class="ln"> 353</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> backupErr
<a id="L354"></a><span class="ln"> 354</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L355"></a><span class="ln"> 355</span>          <span class="hljs-comment">// No backup — return primary error or NotFound</span>
<a id="L356"></a><span class="ln"> 356</span>          <span class="hljs-keyword">match</span> primaryResult <span class="hljs-keyword">with</span>
<a id="L357"></a><span class="ln"> 357</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (<span class="hljs-title">Error</span> primaryErr) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> primaryErr
<a id="L358"></a><span class="ln"> 358</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-title">NotFound</span>
<a id="L359"></a><span class="ln"> 359</span>  
<a id="L360"></a><span class="ln"> 360</span>  
<a id="L361"></a><span class="ln"> 361</span>  <span class="hljs-comment">/// Mapping between DaemonManifestState and DaemonManifestData.</span>
<a id="L362"></a><span class="ln"> 362</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">ManifestMapping</span> <span class="hljs-symbol">=</span>
<a id="L363"></a><span class="ln"> 363</span>    <span class="hljs-keyword">open</span> <span class="hljs-title">ManifestTypes</span>
<a id="L364"></a><span class="ln"> 364</span>    <span class="hljs-keyword">open</span> <span class="hljs-title">DaemonManifest</span>
<a id="L365"></a><span class="ln"> 365</span>  
<a id="L366"></a><span class="ln"> 366</span>    <span class="hljs-keyword">let</span> fromManifestState (state<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonManifestState</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">DaemonManifestData</span> <span class="hljs-symbol">=</span>
<a id="L367"></a><span class="ln"> 367</span>      <span class="hljs-keyword">let</span> entries <span class="hljs-symbol">=</span>
<a id="L368"></a><span class="ln"> 368</span>        state.<span class="hljs-title">Sessions</span>
<a id="L369"></a><span class="ln"> 369</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L370"></a><span class="ln"> 370</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (_, r<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonSessionRecord</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L371"></a><span class="ln"> 371</span>          {
<a id="L372"></a><span class="ln"> 372</span>            <span class="hljs-title">ManifestSessionEntry</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> r.<span class="hljs-title">SessionId</span>
<a id="L373"></a><span class="ln"> 373</span>            <span class="hljs-title">Projects</span> <span class="hljs-symbol">=</span> r.<span class="hljs-title">Projects</span>
<a id="L374"></a><span class="ln"> 374</span>            <span class="hljs-title">WorkingDir</span> <span class="hljs-symbol">=</span> r.<span class="hljs-title">WorkingDir</span>
<a id="L375"></a><span class="ln"> 375</span>            <span class="hljs-title">CreatedAt</span> <span class="hljs-symbol">=</span> r.<span class="hljs-title">CreatedAt</span>
<a id="L376"></a><span class="ln"> 376</span>            <span class="hljs-title">StoppedAt</span> <span class="hljs-symbol">=</span> r.<span class="hljs-title">StoppedAt</span>
<a id="L377"></a><span class="ln"> 377</span>          })
<a id="L378"></a><span class="ln"> 378</span>      {
<a id="L379"></a><span class="ln"> 379</span>        <span class="hljs-title">Entries</span> <span class="hljs-symbol">=</span> entries
<a id="L380"></a><span class="ln"> 380</span>        <span class="hljs-title">ActiveSessionId</span> <span class="hljs-symbol">=</span> state.<span class="hljs-title">ActiveSessionId</span>
<a id="L381"></a><span class="ln"> 381</span>        <span class="hljs-title">CreatedAtMs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span>.<span class="hljs-title">ToUnixTimeMilliseconds</span>()
<a id="L382"></a><span class="ln"> 382</span>      }
<a id="L383"></a><span class="ln"> 383</span>  
<a id="L384"></a><span class="ln"> 384</span>    <span class="hljs-keyword">let</span> toManifestState (manifest<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonManifestData</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">DaemonManifestState</span> <span class="hljs-symbol">=</span>
<a id="L385"></a><span class="ln"> 385</span>      <span class="hljs-keyword">let</span> cutoff <span class="hljs-symbol">=</span> <span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span>.<span class="hljs-title">AddDays</span>(<span class="hljs-symbol">-</span><span class="hljs-number">7.0</span>)
<a id="L386"></a><span class="ln"> 386</span>      <span class="hljs-keyword">let</span> sessions <span class="hljs-symbol">=</span>
<a id="L387"></a><span class="ln"> 387</span>        manifest.<span class="hljs-title">Entries</span>
<a id="L388"></a><span class="ln"> 388</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (e<span class="hljs-symbol">:</span> <span class="hljs-title">ManifestSessionEntry</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L389"></a><span class="ln"> 389</span>          <span class="hljs-comment">// W4(R8): Compare against StoppedAt (when stopped), not CreatedAt.</span>
<a id="L390"></a><span class="ln"> 390</span>          <span class="hljs-comment">// A session stopped recently but created &gt;7 days ago should NOT be pruned yet.</span>
<a id="L391"></a><span class="ln"> 391</span>          <span class="hljs-keyword">not</span> (e.<span class="hljs-title">StoppedAt</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.exists (<span class="hljs-keyword">fun</span> stoppedAt <span class="hljs-symbol">-&gt;</span> stoppedAt <span class="hljs-symbol">&lt;</span> cutoff)))
<a id="L392"></a><span class="ln"> 392</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (e<span class="hljs-symbol">:</span> <span class="hljs-title">ManifestSessionEntry</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L393"></a><span class="ln"> 393</span>          e.<span class="hljs-title">SessionId</span>,
<a id="L394"></a><span class="ln"> 394</span>          {
<a id="L395"></a><span class="ln"> 395</span>            <span class="hljs-title">DaemonSessionRecord</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> e.<span class="hljs-title">SessionId</span>
<a id="L396"></a><span class="ln"> 396</span>            <span class="hljs-title">Projects</span> <span class="hljs-symbol">=</span> e.<span class="hljs-title">Projects</span>
<a id="L397"></a><span class="ln"> 397</span>            <span class="hljs-title">WorkingDir</span> <span class="hljs-symbol">=</span> e.<span class="hljs-title">WorkingDir</span>
<a id="L398"></a><span class="ln"> 398</span>            <span class="hljs-title">CreatedAt</span> <span class="hljs-symbol">=</span> e.<span class="hljs-title">CreatedAt</span>
<a id="L399"></a><span class="ln"> 399</span>            <span class="hljs-title">StoppedAt</span> <span class="hljs-symbol">=</span> e.<span class="hljs-title">StoppedAt</span>
<a id="L400"></a><span class="ln"> 400</span>          })
<a id="L401"></a><span class="ln"> 401</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofList
<a id="L402"></a><span class="ln"> 402</span>      {
<a id="L403"></a><span class="ln"> 403</span>        <span class="hljs-title">Sessions</span> <span class="hljs-symbol">=</span> sessions
<a id="L404"></a><span class="ln"> 404</span>        <span class="hljs-title">ActiveSessionId</span> <span class="hljs-symbol">=</span> manifest.<span class="hljs-title">ActiveSessionId</span>
<a id="L405"></a><span class="ln"> 405</span>      }
<a id="L406"></a><span class="ln"> 406</span>  
</pre></body></html>