<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/Features/TestCachePersistence.fs</title>
<link rel="stylesheet" href="../../grug.css">
<link rel="stylesheet" href="../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../index.html">back to the school</a></p>
<h1>SageFs.Core/Features/TestCachePersistence.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L7"></a><span class="ln">   7</span>  
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// Domain types for the .sagetc test-cache binary format.</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">TestCacheTypes</span> <span class="hljs-symbol">=</span>
<a id="L10"></a><span class="ln">  10</span>  
<a id="L11"></a><span class="ln">  11</span>    <span class="hljs-comment">/// A test outcome byte in the TRES section. Values 0-4 are the STC v1</span>
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-comment">/// codes. Values 5-7 are the STC v2 failure-kind refinement: v1 collapsed</span>
<a id="L13"></a><span class="ln">  13</span>    <span class="hljs-comment">/// every TestFailure kind into Fail (1); v2 gives AssertionFailed (5),</span>
<a id="L14"></a><span class="ln">  14</span>    <span class="hljs-comment">/// ExceptionThrown (6) and TimedOut (7) distinct bytes so write→read</span>
<a id="L15"></a><span class="ln">  15</span>    <span class="hljs-comment">/// round-trips preserve the failure kind across restarts. The reader treats</span>
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-comment">/// byte 1 (Fail) as AssertionFailed, which is exactly what v1 writers meant.</span>
<a id="L17"></a><span class="ln">  17</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Outcome</span> <span class="hljs-symbol">=</span>
<a id="L19"></a><span class="ln">  19</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Pass</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0uy</span>
<a id="L20"></a><span class="ln">  20</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Fail</span> <span class="hljs-symbol">=</span> <span class="hljs-number">1uy</span>
<a id="L21"></a><span class="ln">  21</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Skip</span> <span class="hljs-symbol">=</span> <span class="hljs-number">2uy</span>
<a id="L22"></a><span class="ln">  22</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> <span class="hljs-symbol">=</span> <span class="hljs-number">3uy</span>
<a id="L23"></a><span class="ln">  23</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotRun</span> <span class="hljs-symbol">=</span> <span class="hljs-number">4uy</span>
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AssertionFailed</span> <span class="hljs-symbol">=</span> <span class="hljs-number">5uy</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ExceptionThrown</span> <span class="hljs-symbol">=</span> <span class="hljs-number">6uy</span>
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TimedOut</span> <span class="hljs-symbol">=</span> <span class="hljs-number">7uy</span>
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Outcome</span> <span class="hljs-symbol">=</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-keyword">let</span> tryParse (b<span class="hljs-symbol">:</span> byte) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Outcome</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L30"></a><span class="ln">  30</span>        <span class="hljs-keyword">match</span> b <span class="hljs-symbol">&lt;=</span> <span class="hljs-number">7uy</span> <span class="hljs-keyword">with</span>
<a id="L31"></a><span class="ln">  31</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> (<span class="hljs-title">LanguagePrimitives</span>.<span class="hljs-title">EnumOfValue</span><span class="hljs-symbol">&lt;</span>byte, <span class="hljs-title">Outcome</span><span class="hljs-symbol">&gt;</span> b)
<a id="L32"></a><span class="ln">  32</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;Unknown Outcome value: %d&quot;</span> b)
<a id="L33"></a><span class="ln">  33</span>  
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CoverageEntry</span> <span class="hljs-symbol">=</span> {
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-title">TestId</span><span class="hljs-symbol">:</span> string
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-title">BitmapWordCount</span><span class="hljs-symbol">:</span> uint32
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-title">BitmapWords</span><span class="hljs-symbol">:</span> uint64[]
<a id="L38"></a><span class="ln">  38</span>    }
<a id="L39"></a><span class="ln">  39</span>  
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ResultEntry</span> <span class="hljs-symbol">=</span> {
<a id="L41"></a><span class="ln">  41</span>      <span class="hljs-title">TestId</span><span class="hljs-symbol">:</span> string
<a id="L42"></a><span class="ln">  42</span>      <span class="hljs-title">Outcome</span><span class="hljs-symbol">:</span> <span class="hljs-title">Outcome</span>
<a id="L43"></a><span class="ln">  43</span>      <span class="hljs-title">DurationMs</span><span class="hljs-symbol">:</span> uint32
<a id="L44"></a><span class="ln">  44</span>      <span class="hljs-title">Message</span><span class="hljs-symbol">:</span> string option
<a id="L45"></a><span class="ln">  45</span>    }
<a id="L46"></a><span class="ln">  46</span>  
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-comment">/// A test&#39;s flaky-detection sample window (mirrors</span>
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-comment">/// SageFs.Features.LiveTesting.ResultWindow), serialized bit-for-bit:</span>
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-comment">/// Outcomes carries every window slot (0 = Pass, 1 = Fail), not just the</span>
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-comment">/// Count that are meaningful, so WriteIndex/Count/the full circular buffer</span>
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-comment">/// reconstruct byte-identically on read. A lossy encoding here would</span>
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-comment">/// silently reset flake detection&#39;s sample history — exactly the bug this</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-comment">/// section exists to fix.</span>
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">FlakyEntry</span> <span class="hljs-symbol">=</span> {
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-title">TestId</span><span class="hljs-symbol">:</span> string
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-title">WindowSize</span><span class="hljs-symbol">:</span> uint32
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-title">WriteIndex</span><span class="hljs-symbol">:</span> uint32
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-title">Count</span><span class="hljs-symbol">:</span> uint32
<a id="L59"></a><span class="ln">  59</span>      <span class="hljs-title">Outcomes</span><span class="hljs-symbol">:</span> byte[]
<a id="L60"></a><span class="ln">  60</span>      <span class="hljs-comment">/// The input epoch of each window slot (format 4). A cache written before epochs existed reads every slot</span>
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-comment">/// as its own epoch, so no flip is counted from a history whose edits nobody recorded.</span>
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-title">Epochs</span><span class="hljs-symbol">:</span> int64[]
<a id="L63"></a><span class="ln">  63</span>    }
<a id="L64"></a><span class="ln">  64</span>  
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-comment">/// A quarantined test (QRNT section, format 4), so a restart neither releases nor forgets it.</span>
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">QuarantineEntry</span> <span class="hljs-symbol">=</span> {
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-title">TestId</span><span class="hljs-symbol">:</span> string
<a id="L68"></a><span class="ln">  68</span>      <span class="hljs-title">FlipCount</span><span class="hljs-symbol">:</span> uint32
<a id="L69"></a><span class="ln">  69</span>      <span class="hljs-title">DetectedAtMs</span><span class="hljs-symbol">:</span> int64
<a id="L70"></a><span class="ln">  70</span>    }
<a id="L71"></a><span class="ln">  71</span>  
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">StcData</span> <span class="hljs-symbol">=</span> {
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-title">CoverageEntries</span><span class="hljs-symbol">:</span> <span class="hljs-title">CoverageEntry</span> list
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-title">ResultEntries</span><span class="hljs-symbol">:</span> <span class="hljs-title">ResultEntry</span> list
<a id="L75"></a><span class="ln">  75</span>      <span class="hljs-title">FlakyEntries</span><span class="hljs-symbol">:</span> <span class="hljs-title">FlakyEntry</span> list
<a id="L76"></a><span class="ln">  76</span>      <span class="hljs-title">QuarantineEntries</span><span class="hljs-symbol">:</span> <span class="hljs-title">QuarantineEntry</span> list
<a id="L77"></a><span class="ln">  77</span>      <span class="hljs-title">ImapGeneration</span><span class="hljs-symbol">:</span> uint32
<a id="L78"></a><span class="ln">  78</span>      <span class="hljs-title">CreatedAtMs</span><span class="hljs-symbol">:</span> int64
<a id="L79"></a><span class="ln">  79</span>    }
<a id="L80"></a><span class="ln">  80</span>  
<a id="L81"></a><span class="ln">  81</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">StcData</span> <span class="hljs-symbol">=</span>
<a id="L82"></a><span class="ln">  82</span>      <span class="hljs-keyword">let</span> empty <span class="hljs-symbol">=</span> {
<a id="L83"></a><span class="ln">  83</span>        <span class="hljs-title">CoverageEntries</span> <span class="hljs-symbol">=</span> []
<a id="L84"></a><span class="ln">  84</span>        <span class="hljs-title">ResultEntries</span> <span class="hljs-symbol">=</span> []
<a id="L85"></a><span class="ln">  85</span>        <span class="hljs-title">FlakyEntries</span> <span class="hljs-symbol">=</span> []
<a id="L86"></a><span class="ln">  86</span>        <span class="hljs-title">QuarantineEntries</span> <span class="hljs-symbol">=</span> []
<a id="L87"></a><span class="ln">  87</span>        <span class="hljs-title">ImapGeneration</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0u</span>
<a id="L88"></a><span class="ln">  88</span>        <span class="hljs-title">CreatedAtMs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UnixEpoch</span>.<span class="hljs-title">ToUnixTimeMilliseconds</span>()
<a id="L89"></a><span class="ln">  89</span>      }
<a id="L90"></a><span class="ln">  90</span>  
<a id="L91"></a><span class="ln">  91</span>  
<a id="L92"></a><span class="ln">  92</span>  <span class="hljs-comment">/// Writer for .sagetc v1 binary format.</span>
<a id="L93"></a><span class="ln">  93</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">TestCacheWriter</span> <span class="hljs-symbol">=</span>
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-keyword">open</span> <span class="hljs-title">TestCacheTypes</span>
<a id="L95"></a><span class="ln">  95</span>  
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> writeImap (entries<span class="hljs-symbol">:</span> <span class="hljs-title">CoverageEntry</span> list) <span class="hljs-symbol">:</span> byte[] <span class="hljs-symbol">=</span>
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>()
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-keyword">use</span> bw <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryWriter</span>(ms)
<a id="L99"></a><span class="ln">  99</span>      bw.<span class="hljs-title">Write</span>(uint32 (<span class="hljs-title">List</span>.length entries))
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-keyword">for</span> e <span class="hljs-keyword">in</span> entries <span class="hljs-keyword">do</span>
<a id="L101"></a><span class="ln"> 101</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw e.<span class="hljs-title">TestId</span>
<a id="L102"></a><span class="ln"> 102</span>        bw.<span class="hljs-title">Write</span>(e.<span class="hljs-title">BitmapWordCount</span>)
<a id="L103"></a><span class="ln"> 103</span>        <span class="hljs-keyword">for</span> w <span class="hljs-keyword">in</span> e.<span class="hljs-title">BitmapWords</span> <span class="hljs-keyword">do</span>
<a id="L104"></a><span class="ln"> 104</span>          bw.<span class="hljs-title">Write</span>(w)
<a id="L105"></a><span class="ln"> 105</span>      bw.<span class="hljs-title">Flush</span>()
<a id="L106"></a><span class="ln"> 106</span>      ms.<span class="hljs-title">ToArray</span>()
<a id="L107"></a><span class="ln"> 107</span>  
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> writeTcov (entries<span class="hljs-symbol">:</span> <span class="hljs-title">CoverageEntry</span> list) <span class="hljs-symbol">:</span> byte[] <span class="hljs-symbol">=</span>
<a id="L109"></a><span class="ln"> 109</span>      <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>()
<a id="L110"></a><span class="ln"> 110</span>      <span class="hljs-keyword">use</span> bw <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryWriter</span>(ms)
<a id="L111"></a><span class="ln"> 111</span>      bw.<span class="hljs-title">Write</span>(uint32 (<span class="hljs-title">List</span>.length entries))
<a id="L112"></a><span class="ln"> 112</span>      <span class="hljs-keyword">for</span> e <span class="hljs-keyword">in</span> entries <span class="hljs-keyword">do</span>
<a id="L113"></a><span class="ln"> 113</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw e.<span class="hljs-title">TestId</span>
<a id="L114"></a><span class="ln"> 114</span>        bw.<span class="hljs-title">Write</span>(e.<span class="hljs-title">BitmapWordCount</span> <span class="hljs-symbol">*</span> <span class="hljs-number">64u</span>)
<a id="L115"></a><span class="ln"> 115</span>      bw.<span class="hljs-title">Flush</span>()
<a id="L116"></a><span class="ln"> 116</span>      ms.<span class="hljs-title">ToArray</span>()
<a id="L117"></a><span class="ln"> 117</span>  
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> writeTres (entries<span class="hljs-symbol">:</span> <span class="hljs-title">ResultEntry</span> list) <span class="hljs-symbol">:</span> byte[] <span class="hljs-symbol">=</span>
<a id="L119"></a><span class="ln"> 119</span>      <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>()
<a id="L120"></a><span class="ln"> 120</span>      <span class="hljs-keyword">use</span> bw <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryWriter</span>(ms)
<a id="L121"></a><span class="ln"> 121</span>      bw.<span class="hljs-title">Write</span>(uint32 (<span class="hljs-title">List</span>.length entries))
<a id="L122"></a><span class="ln"> 122</span>      <span class="hljs-keyword">for</span> e <span class="hljs-keyword">in</span> entries <span class="hljs-keyword">do</span>
<a id="L123"></a><span class="ln"> 123</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw e.<span class="hljs-title">TestId</span>
<a id="L124"></a><span class="ln"> 124</span>        bw.<span class="hljs-title">Write</span>(byte e.<span class="hljs-title">Outcome</span>)
<a id="L125"></a><span class="ln"> 125</span>        bw.<span class="hljs-title">Write</span>(e.<span class="hljs-title">DurationMs</span>)
<a id="L126"></a><span class="ln"> 126</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpStringOption bw e.<span class="hljs-title">Message</span>
<a id="L127"></a><span class="ln"> 127</span>      bw.<span class="hljs-title">Flush</span>()
<a id="L128"></a><span class="ln"> 128</span>      ms.<span class="hljs-title">ToArray</span>()
<a id="L129"></a><span class="ln"> 129</span>  
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-comment">/// FLKY section: one entry per test with a non-empty flaky-detection</span>
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-comment">/// sample window. The full WindowSize outcome bytes are written (not just</span>
<a id="L132"></a><span class="ln"> 132</span>    <span class="hljs-comment">/// Count of them) so the reader can reconstruct the exact circular buffer.</span>
<a id="L133"></a><span class="ln"> 133</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> writeFlky (entries<span class="hljs-symbol">:</span> <span class="hljs-title">FlakyEntry</span> list) <span class="hljs-symbol">:</span> byte[] <span class="hljs-symbol">=</span>
<a id="L134"></a><span class="ln"> 134</span>      <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>()
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-keyword">use</span> bw <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryWriter</span>(ms)
<a id="L136"></a><span class="ln"> 136</span>      bw.<span class="hljs-title">Write</span>(uint32 (<span class="hljs-title">List</span>.length entries))
<a id="L137"></a><span class="ln"> 137</span>      <span class="hljs-keyword">for</span> e <span class="hljs-keyword">in</span> entries <span class="hljs-keyword">do</span>
<a id="L138"></a><span class="ln"> 138</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw e.<span class="hljs-title">TestId</span>
<a id="L139"></a><span class="ln"> 139</span>        bw.<span class="hljs-title">Write</span>(e.<span class="hljs-title">WindowSize</span>)
<a id="L140"></a><span class="ln"> 140</span>        bw.<span class="hljs-title">Write</span>(e.<span class="hljs-title">WriteIndex</span>)
<a id="L141"></a><span class="ln"> 141</span>        bw.<span class="hljs-title">Write</span>(e.<span class="hljs-title">Count</span>)
<a id="L142"></a><span class="ln"> 142</span>        <span class="hljs-keyword">for</span> b <span class="hljs-keyword">in</span> e.<span class="hljs-title">Outcomes</span> <span class="hljs-keyword">do</span> bw.<span class="hljs-title">Write</span>(b)
<a id="L143"></a><span class="ln"> 143</span>        <span class="hljs-keyword">for</span> epoch <span class="hljs-keyword">in</span> e.<span class="hljs-title">Epochs</span> <span class="hljs-keyword">do</span> bw.<span class="hljs-title">Write</span>(epoch)
<a id="L144"></a><span class="ln"> 144</span>      bw.<span class="hljs-title">Flush</span>()
<a id="L145"></a><span class="ln"> 145</span>      ms.<span class="hljs-title">ToArray</span>()
<a id="L146"></a><span class="ln"> 146</span>  
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> writeQrnt (entries<span class="hljs-symbol">:</span> <span class="hljs-title">QuarantineEntry</span> list) <span class="hljs-symbol">:</span> byte[] <span class="hljs-symbol">=</span>
<a id="L148"></a><span class="ln"> 148</span>      <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>()
<a id="L149"></a><span class="ln"> 149</span>      <span class="hljs-keyword">use</span> bw <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryWriter</span>(ms)
<a id="L150"></a><span class="ln"> 150</span>      bw.<span class="hljs-title">Write</span>(uint32 (<span class="hljs-title">List</span>.length entries))
<a id="L151"></a><span class="ln"> 151</span>      <span class="hljs-keyword">for</span> e <span class="hljs-keyword">in</span> entries <span class="hljs-keyword">do</span>
<a id="L152"></a><span class="ln"> 152</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw e.<span class="hljs-title">TestId</span>
<a id="L153"></a><span class="ln"> 153</span>        bw.<span class="hljs-title">Write</span>(e.<span class="hljs-title">FlipCount</span>)
<a id="L154"></a><span class="ln"> 154</span>        bw.<span class="hljs-title">Write</span>(e.<span class="hljs-title">DetectedAtMs</span>)
<a id="L155"></a><span class="ln"> 155</span>      bw.<span class="hljs-title">Flush</span>()
<a id="L156"></a><span class="ln"> 156</span>      ms.<span class="hljs-title">ToArray</span>()
<a id="L157"></a><span class="ln"> 157</span>  
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-keyword">let</span> write (data<span class="hljs-symbol">:</span> <span class="hljs-title">StcData</span>) <span class="hljs-symbol">:</span> byte[] <span class="hljs-symbol">=</span>
<a id="L159"></a><span class="ln"> 159</span>      <span class="hljs-keyword">let</span> imapPayload <span class="hljs-symbol">=</span> writeImap data.<span class="hljs-title">CoverageEntries</span>
<a id="L160"></a><span class="ln"> 160</span>      <span class="hljs-keyword">let</span> tcovPayload <span class="hljs-symbol">=</span> writeTcov data.<span class="hljs-title">CoverageEntries</span>
<a id="L161"></a><span class="ln"> 161</span>      <span class="hljs-keyword">let</span> tresPayload <span class="hljs-symbol">=</span> writeTres data.<span class="hljs-title">ResultEntries</span>
<a id="L162"></a><span class="ln"> 162</span>      <span class="hljs-keyword">let</span> flkyPayload <span class="hljs-symbol">=</span> writeFlky data.<span class="hljs-title">FlakyEntries</span>
<a id="L163"></a><span class="ln"> 163</span>      <span class="hljs-keyword">let</span> qrntPayload <span class="hljs-symbol">=</span> writeQrnt data.<span class="hljs-title">QuarantineEntries</span>
<a id="L164"></a><span class="ln"> 164</span>  
<a id="L165"></a><span class="ln"> 165</span>      <span class="hljs-keyword">let</span> sectionCount <span class="hljs-symbol">=</span> <span class="hljs-number">5u</span>
<a id="L166"></a><span class="ln"> 166</span>      <span class="hljs-keyword">let</span> headerSize <span class="hljs-symbol">=</span> <span class="hljs-number">64</span>
<a id="L167"></a><span class="ln"> 167</span>      <span class="hljs-keyword">let</span> dirEntrySize <span class="hljs-symbol">=</span> <span class="hljs-number">16</span>
<a id="L168"></a><span class="ln"> 168</span>      <span class="hljs-keyword">let</span> dirSize <span class="hljs-symbol">=</span> int sectionCount <span class="hljs-symbol">*</span> dirEntrySize
<a id="L169"></a><span class="ln"> 169</span>  
<a id="L170"></a><span class="ln"> 170</span>      <span class="hljs-comment">// Physical payload order is IMAP, TCOV, FLKY, TRES — TRES stays the</span>
<a id="L171"></a><span class="ln"> 171</span>      <span class="hljs-comment">// PHYSICALLY LAST section (the file&#39;s largest offset) even though its</span>
<a id="L172"></a><span class="ln"> 172</span>      <span class="hljs-comment">// directory entry stays at index 2 and FLKY&#39;s new entry is appended at</span>
<a id="L173"></a><span class="ln"> 173</span>      <span class="hljs-comment">// index 3. Several existing tests locate TRES&#39;s payload as &quot;from its</span>
<a id="L174"></a><span class="ln"> 174</span>      <span class="hljs-comment">// offset to end of file&quot;; placing FLKY&#39;s bytes ahead of TRES instead of</span>
<a id="L175"></a><span class="ln"> 175</span>      <span class="hljs-comment">// after it keeps that invariant true.</span>
<a id="L176"></a><span class="ln"> 176</span>      <span class="hljs-keyword">let</span> imapOffset <span class="hljs-symbol">=</span> uint64 (headerSize <span class="hljs-symbol">+</span> dirSize)
<a id="L177"></a><span class="ln"> 177</span>      <span class="hljs-keyword">let</span> tcovOffset <span class="hljs-symbol">=</span> imapOffset <span class="hljs-symbol">+</span> uint64 imapPayload.<span class="hljs-title">Length</span>
<a id="L178"></a><span class="ln"> 178</span>      <span class="hljs-keyword">let</span> flkyOffset <span class="hljs-symbol">=</span> tcovOffset <span class="hljs-symbol">+</span> uint64 tcovPayload.<span class="hljs-title">Length</span>
<a id="L179"></a><span class="ln"> 179</span>      <span class="hljs-keyword">let</span> qrntOffset <span class="hljs-symbol">=</span> flkyOffset <span class="hljs-symbol">+</span> uint64 flkyPayload.<span class="hljs-title">Length</span>
<a id="L180"></a><span class="ln"> 180</span>      <span class="hljs-keyword">let</span> tresOffset <span class="hljs-symbol">=</span> qrntOffset <span class="hljs-symbol">+</span> uint64 qrntPayload.<span class="hljs-title">Length</span>
<a id="L181"></a><span class="ln"> 181</span>      <span class="hljs-keyword">let</span> totalSize <span class="hljs-symbol">=</span> tresOffset <span class="hljs-symbol">+</span> uint64 tresPayload.<span class="hljs-title">Length</span>
<a id="L182"></a><span class="ln"> 182</span>  
<a id="L183"></a><span class="ln"> 183</span>      <span class="hljs-keyword">let</span> imapCrc <span class="hljs-symbol">=</span> <span class="hljs-title">Crc32</span>.computeAll imapPayload
<a id="L184"></a><span class="ln"> 184</span>      <span class="hljs-keyword">let</span> tcovCrc <span class="hljs-symbol">=</span> <span class="hljs-title">Crc32</span>.computeAll tcovPayload
<a id="L185"></a><span class="ln"> 185</span>      <span class="hljs-keyword">let</span> tresCrc <span class="hljs-symbol">=</span> <span class="hljs-title">Crc32</span>.computeAll tresPayload
<a id="L186"></a><span class="ln"> 186</span>      <span class="hljs-keyword">let</span> flkyCrc <span class="hljs-symbol">=</span> <span class="hljs-title">Crc32</span>.computeAll flkyPayload
<a id="L187"></a><span class="ln"> 187</span>      <span class="hljs-keyword">let</span> qrntCrc <span class="hljs-symbol">=</span> <span class="hljs-title">Crc32</span>.computeAll qrntPayload
<a id="L188"></a><span class="ln"> 188</span>  
<a id="L189"></a><span class="ln"> 189</span>      <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>()
<a id="L190"></a><span class="ln"> 190</span>      <span class="hljs-keyword">use</span> bw <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryWriter</span>(ms)
<a id="L191"></a><span class="ln"> 191</span>  
<a id="L192"></a><span class="ln"> 192</span>      <span class="hljs-comment">// Header (64 bytes) — matches spec &#167;3.2</span>
<a id="L193"></a><span class="ln"> 193</span>      bw.<span class="hljs-title">Write</span>([<span class="hljs-symbol">|</span> <span class="hljs-number">0x53uy</span>; <span class="hljs-number">0x54uy</span>; <span class="hljs-number">0x43uy</span>; <span class="hljs-number">0x31uy</span> <span class="hljs-symbol">|</span>]) <span class="hljs-comment">// &quot;STC1&quot;</span>
<a id="L194"></a><span class="ln"> 194</span>      bw.<span class="hljs-title">Write</span>(<span class="hljs-number">4us</span>)                                     <span class="hljs-comment">// format_version — 3 added the FLKY section, 4</span>
<a id="L195"></a><span class="ln"> 195</span>                                                        <span class="hljs-comment">//   added an input epoch per FLKY slot and QRNT</span>
<a id="L196"></a><span class="ln"> 196</span>      bw.<span class="hljs-title">Write</span>(<span class="hljs-number">1us</span>)                                     <span class="hljs-comment">// min_reader_version — unchanged: FLKY is</span>
<a id="L197"></a><span class="ln"> 197</span>                                                        <span class="hljs-comment">//   additive and the reader treats an</span>
<a id="L198"></a><span class="ln"> 198</span>                                                        <span class="hljs-comment">//   absent/unknown section as no data, so a</span>
<a id="L199"></a><span class="ln"> 199</span>                                                        <span class="hljs-comment">//   v1 reader tolerant of extra sections</span>
<a id="L200"></a><span class="ln"> 200</span>                                                        <span class="hljs-comment">//   still reads IMAP/TRES fine</span>
<a id="L201"></a><span class="ln"> 201</span>      bw.<span class="hljs-title">Write</span>(sectionCount)                            <span class="hljs-comment">// section_count (u32) — now 5</span>
<a id="L202"></a><span class="ln"> 202</span>      bw.<span class="hljs-title">Write</span>(<span class="hljs-number">0u</span>)                                      <span class="hljs-comment">// flags</span>
<a id="L203"></a><span class="ln"> 203</span>      bw.<span class="hljs-title">Write</span>(data.<span class="hljs-title">CreatedAtMs</span>)                        <span class="hljs-comment">// created_at_ms</span>
<a id="L204"></a><span class="ln"> 204</span>      bw.<span class="hljs-title">Write</span>(totalSize)                               <span class="hljs-comment">// total_file_size</span>
<a id="L205"></a><span class="ln"> 205</span>      bw.<span class="hljs-title">Write</span>(uint32 (<span class="hljs-title">List</span>.length data.<span class="hljs-title">ResultEntries</span>)) <span class="hljs-comment">// test_count</span>
<a id="L206"></a><span class="ln"> 206</span>      bw.<span class="hljs-title">Write</span>(<span class="hljs-number">0u</span>)                                      <span class="hljs-comment">// header_crc placeholder @36</span>
<a id="L207"></a><span class="ln"> 207</span>      bw.<span class="hljs-title">Write</span>(data.<span class="hljs-title">ImapGeneration</span>)                     <span class="hljs-comment">// imap_generation</span>
<a id="L208"></a><span class="ln"> 208</span>      bw.<span class="hljs-title">Write</span>(<span class="hljs-title">Array</span>.zeroCreate<span class="hljs-symbol">&lt;</span>byte<span class="hljs-symbol">&gt;</span> <span class="hljs-number">20</span>)               <span class="hljs-comment">// reserved to 64</span>
<a id="L209"></a><span class="ln"> 209</span>  
<a id="L210"></a><span class="ln"> 210</span>      <span class="hljs-comment">// Directory (5 &#215; 16 bytes: tag:u32 + offset:u64 + crc:u32)</span>
<a id="L211"></a><span class="ln"> 211</span>      bw.<span class="hljs-title">Write</span>(<span class="hljs-number">0x494D4150u</span>); bw.<span class="hljs-title">Write</span>(imapOffset); bw.<span class="hljs-title">Write</span>(imapCrc) <span class="hljs-comment">// IMAP</span>
<a id="L212"></a><span class="ln"> 212</span>      bw.<span class="hljs-title">Write</span>(<span class="hljs-number">0x54434F56u</span>); bw.<span class="hljs-title">Write</span>(tcovOffset); bw.<span class="hljs-title">Write</span>(tcovCrc) <span class="hljs-comment">// TCOV</span>
<a id="L213"></a><span class="ln"> 213</span>      bw.<span class="hljs-title">Write</span>(<span class="hljs-number">0x54524553u</span>); bw.<span class="hljs-title">Write</span>(tresOffset); bw.<span class="hljs-title">Write</span>(tresCrc) <span class="hljs-comment">// TRES</span>
<a id="L214"></a><span class="ln"> 214</span>      bw.<span class="hljs-title">Write</span>(<span class="hljs-number">0x464C4B59u</span>); bw.<span class="hljs-title">Write</span>(flkyOffset); bw.<span class="hljs-title">Write</span>(flkyCrc) <span class="hljs-comment">// FLKY</span>
<a id="L215"></a><span class="ln"> 215</span>      bw.<span class="hljs-title">Write</span>(<span class="hljs-number">0x51524E54u</span>); bw.<span class="hljs-title">Write</span>(qrntOffset); bw.<span class="hljs-title">Write</span>(qrntCrc) <span class="hljs-comment">// QRNT</span>
<a id="L216"></a><span class="ln"> 216</span>  
<a id="L217"></a><span class="ln"> 217</span>      <span class="hljs-comment">// Payloads — physical order matches the offsets above (IMAP, TCOV, FLKY, QRNT, TRES)</span>
<a id="L218"></a><span class="ln"> 218</span>      bw.<span class="hljs-title">Write</span>(imapPayload)
<a id="L219"></a><span class="ln"> 219</span>      bw.<span class="hljs-title">Write</span>(tcovPayload)
<a id="L220"></a><span class="ln"> 220</span>      bw.<span class="hljs-title">Write</span>(flkyPayload)
<a id="L221"></a><span class="ln"> 221</span>      bw.<span class="hljs-title">Write</span>(qrntPayload)
<a id="L222"></a><span class="ln"> 222</span>      bw.<span class="hljs-title">Write</span>(tresPayload)
<a id="L223"></a><span class="ln"> 223</span>      bw.<span class="hljs-title">Flush</span>()
<a id="L224"></a><span class="ln"> 224</span>  
<a id="L225"></a><span class="ln"> 225</span>      <span class="hljs-comment">// Patch header CRC — covers entire file (header + TOC + payloads)</span>
<a id="L226"></a><span class="ln"> 226</span>      <span class="hljs-keyword">let</span> result <span class="hljs-symbol">=</span> ms.<span class="hljs-title">ToArray</span>()
<a id="L227"></a><span class="ln"> 227</span>      <span class="hljs-keyword">let</span> forCrc <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.copy result
<a id="L228"></a><span class="ln"> 228</span>      forCrc.[<span class="hljs-number">36</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0uy</span>; forCrc.[<span class="hljs-number">37</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0uy</span>; forCrc.[<span class="hljs-number">38</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0uy</span>; forCrc.[<span class="hljs-number">39</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0uy</span>
<a id="L229"></a><span class="ln"> 229</span>      <span class="hljs-keyword">let</span> hcrc <span class="hljs-symbol">=</span> <span class="hljs-title">Crc32</span>.computeAll forCrc
<a id="L230"></a><span class="ln"> 230</span>      <span class="hljs-keyword">let</span> cb <span class="hljs-symbol">=</span> <span class="hljs-title">BitConverter</span>.<span class="hljs-title">GetBytes</span>(hcrc)
<a id="L231"></a><span class="ln"> 231</span>      <span class="hljs-title">Array</span>.<span class="hljs-title">Copy</span>(cb, <span class="hljs-number">0</span>, result, <span class="hljs-number">36</span>, <span class="hljs-number">4</span>)
<a id="L232"></a><span class="ln"> 232</span>      result
<a id="L233"></a><span class="ln"> 233</span>  
<a id="L234"></a><span class="ln"> 234</span>  
<a id="L235"></a><span class="ln"> 235</span>  <span class="hljs-comment">/// Reader for .sagetc v1 binary format.</span>
<a id="L236"></a><span class="ln"> 236</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">TestCacheReader</span> <span class="hljs-symbol">=</span>
<a id="L237"></a><span class="ln"> 237</span>    <span class="hljs-keyword">open</span> <span class="hljs-title">TestCacheTypes</span>
<a id="L238"></a><span class="ln"> 238</span>  
<a id="L239"></a><span class="ln"> 239</span>    <span class="hljs-comment">/// The format version this reader supports.</span>
<a id="L240"></a><span class="ln"> 240</span>    <span class="hljs-keyword">let</span> readerVersion <span class="hljs-symbol">=</span> <span class="hljs-number">1us</span>
<a id="L241"></a><span class="ln"> 241</span>  
<a id="L242"></a><span class="ln"> 242</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> ok v <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>_, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Ok</span> v
<a id="L243"></a><span class="ln"> 243</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> err msg <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>_, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> <span class="hljs-title">FSharp</span>.<span class="hljs-title">Core</span>.<span class="hljs-title">Error</span> msg
<a id="L244"></a><span class="ln"> 244</span>  
<a id="L245"></a><span class="ln"> 245</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">DirEntry</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Tag</span><span class="hljs-symbol">:</span> uint32; <span class="hljs-title">Offset</span><span class="hljs-symbol">:</span> uint64; <span class="hljs-title">Crc</span><span class="hljs-symbol">:</span> uint32 }
<a id="L246"></a><span class="ln"> 246</span>  
<a id="L247"></a><span class="ln"> 247</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> findSection (tag<span class="hljs-symbol">:</span> uint32) (entries<span class="hljs-symbol">:</span> <span class="hljs-title">DirEntry</span> list) <span class="hljs-symbol">=</span>
<a id="L248"></a><span class="ln"> 248</span>      entries <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> e.<span class="hljs-title">Tag</span> <span class="hljs-symbol">=</span> tag)
<a id="L249"></a><span class="ln"> 249</span>  
<a id="L250"></a><span class="ln"> 250</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> <span class="hljs-keyword">private</span> readItems (remaining<span class="hljs-symbol">:</span> int) (acc<span class="hljs-symbol">:</span> &#39;<span class="hljs-title">T</span> list) (readOne<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">T</span>, string<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">T</span> list, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L251"></a><span class="ln"> 251</span>      <span class="hljs-keyword">match</span> remaining <span class="hljs-keyword">with</span>
<a id="L252"></a><span class="ln"> 252</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> (<span class="hljs-title">List</span>.rev acc)
<a id="L253"></a><span class="ln"> 253</span>      <span class="hljs-symbol">|</span> n <span class="hljs-symbol">-&gt;</span>
<a id="L254"></a><span class="ln"> 254</span>        <span class="hljs-keyword">match</span> readOne () <span class="hljs-keyword">with</span>
<a id="L255"></a><span class="ln"> 255</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L256"></a><span class="ln"> 256</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> v <span class="hljs-symbol">-&gt;</span> readItems (n <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>) (v <span class="hljs-symbol">::</span> acc) readOne
<a id="L257"></a><span class="ln"> 257</span>  
<a id="L258"></a><span class="ln"> 258</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> parseImap (payload<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">CoverageEntry</span> list, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L259"></a><span class="ln"> 259</span>      <span class="hljs-keyword">try</span>
<a id="L260"></a><span class="ln"> 260</span>        <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>(payload)
<a id="L261"></a><span class="ln"> 261</span>        <span class="hljs-keyword">use</span> br <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryReader</span>(ms)
<a id="L262"></a><span class="ln"> 262</span>        <span class="hljs-keyword">let</span> payloadLen <span class="hljs-symbol">=</span> ms.<span class="hljs-title">Length</span>
<a id="L263"></a><span class="ln"> 263</span>        <span class="hljs-comment">// Each IMAP entry needs a tid lp-string (&gt;=4 bytes) plus a u32 word</span>
<a id="L264"></a><span class="ln"> 264</span>        <span class="hljs-comment">// count — floor of 4 bytes per plausible entry is impossible; use a</span>
<a id="L265"></a><span class="ln"> 265</span>        <span class="hljs-comment">// generous physical cap: every entry must contain &gt;= 5 bytes (4 prefix</span>
<a id="L266"></a><span class="ln"> 266</span>        <span class="hljs-comment">// + 1 word-count byte) so no more than payload/5 entries can exist.</span>
<a id="L267"></a><span class="ln"> 267</span>        <span class="hljs-keyword">let</span> rawCount <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt32</span>() <span class="hljs-symbol">|&gt;</span> int64
<a id="L268"></a><span class="ln"> 268</span>        <span class="hljs-keyword">let</span> maxPossible <span class="hljs-symbol">=</span> max <span class="hljs-number">0L</span> (payloadLen <span class="hljs-symbol">-</span> <span class="hljs-number">4L</span>) <span class="hljs-symbol">/</span> <span class="hljs-number">5L</span>
<a id="L269"></a><span class="ln"> 269</span>        <span class="hljs-keyword">match</span> rawCount <span class="hljs-symbol">&gt;</span> maxPossible <span class="hljs-keyword">with</span>
<a id="L270"></a><span class="ln"> 270</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;IMAP parse error: count %d exceeds section payload capacity %d&quot;</span> rawCount maxPossible)
<a id="L271"></a><span class="ln"> 271</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L272"></a><span class="ln"> 272</span>        <span class="hljs-keyword">let</span> count <span class="hljs-symbol">=</span> int rawCount
<a id="L273"></a><span class="ln"> 273</span>        readItems count [] (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L274"></a><span class="ln"> 274</span>          <span class="hljs-keyword">let</span> tid <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpStringBounded br (max <span class="hljs-number">0L</span> (ms.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> ms.<span class="hljs-title">Position</span>))
<a id="L275"></a><span class="ln"> 275</span>          <span class="hljs-keyword">let</span> wc <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt32</span>()
<a id="L276"></a><span class="ln"> 276</span>          <span class="hljs-keyword">let</span> remaining <span class="hljs-symbol">=</span> ms.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> ms.<span class="hljs-title">Position</span>
<a id="L277"></a><span class="ln"> 277</span>          <span class="hljs-keyword">match</span> int64 wc <span class="hljs-symbol">*</span> <span class="hljs-number">8L</span> <span class="hljs-symbol">&gt;</span> remaining <span class="hljs-keyword">with</span>
<a id="L278"></a><span class="ln"> 278</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L279"></a><span class="ln"> 279</span>            <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;IMAP parse error: Bitmap word count %d requires %d bytes but only %d remain&quot;</span> wc (wc <span class="hljs-symbol">*</span> <span class="hljs-number">8u</span>) remaining)
<a id="L280"></a><span class="ln"> 280</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L281"></a><span class="ln"> 281</span>          <span class="hljs-keyword">let</span> words <span class="hljs-symbol">=</span>
<a id="L282"></a><span class="ln"> 282</span>            <span class="hljs-keyword">match</span> wc <span class="hljs-keyword">with</span>
<a id="L283"></a><span class="ln"> 283</span>            <span class="hljs-symbol">|</span> <span class="hljs-number">0u</span> <span class="hljs-symbol">-&gt;</span> [<span class="hljs-symbol">||</span>]
<a id="L284"></a><span class="ln"> 284</span>            <span class="hljs-symbol">|</span> n <span class="hljs-symbol">-&gt;</span> [<span class="hljs-symbol">|</span> <span class="hljs-keyword">for</span> _ <span class="hljs-keyword">in</span> <span class="hljs-number">1u</span> .. n <span class="hljs-symbol">-&gt;</span> br.<span class="hljs-title">ReadUInt64</span>() <span class="hljs-symbol">|</span>]
<a id="L285"></a><span class="ln"> 285</span>          <span class="hljs-title">Ok</span> { <span class="hljs-title">TestId</span> <span class="hljs-symbol">=</span> tid; <span class="hljs-title">BitmapWordCount</span> <span class="hljs-symbol">=</span> wc; <span class="hljs-title">BitmapWords</span> <span class="hljs-symbol">=</span> words })
<a id="L286"></a><span class="ln"> 286</span>      <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;IMAP parse error: %s&quot;</span> ex.<span class="hljs-title">Message</span>)
<a id="L287"></a><span class="ln"> 287</span>  
<a id="L288"></a><span class="ln"> 288</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> parseTres (payload<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ResultEntry</span> list, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L289"></a><span class="ln"> 289</span>      <span class="hljs-keyword">try</span>
<a id="L290"></a><span class="ln"> 290</span>        <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>(payload)
<a id="L291"></a><span class="ln"> 291</span>        <span class="hljs-keyword">use</span> br <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryReader</span>(ms)
<a id="L292"></a><span class="ln"> 292</span>        <span class="hljs-keyword">let</span> payloadLen <span class="hljs-symbol">=</span> ms.<span class="hljs-title">Length</span>
<a id="L293"></a><span class="ln"> 293</span>        <span class="hljs-comment">// Each TRES entry needs a tid lp-string (&gt;=4 bytes) + outcome byte +</span>
<a id="L294"></a><span class="ln"> 294</span>        <span class="hljs-comment">// duration u32 + optional message — floor of 9 bytes per entry.</span>
<a id="L295"></a><span class="ln"> 295</span>        <span class="hljs-keyword">let</span> rawCount <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt32</span>() <span class="hljs-symbol">|&gt;</span> int64
<a id="L296"></a><span class="ln"> 296</span>        <span class="hljs-keyword">let</span> maxPossible <span class="hljs-symbol">=</span> max <span class="hljs-number">0L</span> (payloadLen <span class="hljs-symbol">-</span> <span class="hljs-number">4L</span>) <span class="hljs-symbol">/</span> <span class="hljs-number">9L</span>
<a id="L297"></a><span class="ln"> 297</span>        <span class="hljs-keyword">match</span> rawCount <span class="hljs-symbol">&gt;</span> maxPossible <span class="hljs-keyword">with</span>
<a id="L298"></a><span class="ln"> 298</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;TRES parse error: count %d exceeds section payload capacity %d&quot;</span> rawCount maxPossible)
<a id="L299"></a><span class="ln"> 299</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L300"></a><span class="ln"> 300</span>        <span class="hljs-keyword">let</span> count <span class="hljs-symbol">=</span> int rawCount
<a id="L301"></a><span class="ln"> 301</span>        readItems count [] (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L302"></a><span class="ln"> 302</span>          <span class="hljs-keyword">let</span> tid <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpStringBounded br (max <span class="hljs-number">0L</span> (ms.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> ms.<span class="hljs-title">Position</span>))
<a id="L303"></a><span class="ln"> 303</span>          <span class="hljs-keyword">let</span> rawOutcome <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadByte</span>()
<a id="L304"></a><span class="ln"> 304</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Outcome</span>.tryParse rawOutcome <span class="hljs-keyword">with</span>
<a id="L305"></a><span class="ln"> 305</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> msg <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;TRES parse error: %s&quot;</span> msg)
<a id="L306"></a><span class="ln"> 306</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> outcome <span class="hljs-symbol">-&gt;</span>
<a id="L307"></a><span class="ln"> 307</span>          <span class="hljs-keyword">let</span> dur <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt32</span>()
<a id="L308"></a><span class="ln"> 308</span>          <span class="hljs-keyword">let</span> msg <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpStringOptionBounded br (max <span class="hljs-number">0L</span> (ms.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> ms.<span class="hljs-title">Position</span>))
<a id="L309"></a><span class="ln"> 309</span>          <span class="hljs-title">Ok</span> { <span class="hljs-title">TestId</span> <span class="hljs-symbol">=</span> tid; <span class="hljs-title">Outcome</span> <span class="hljs-symbol">=</span> outcome; <span class="hljs-title">DurationMs</span> <span class="hljs-symbol">=</span> dur; <span class="hljs-title">Message</span> <span class="hljs-symbol">=</span> msg })
<a id="L310"></a><span class="ln"> 310</span>      <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;TRES parse error: %s&quot;</span> ex.<span class="hljs-title">Message</span>)
<a id="L311"></a><span class="ln"> 311</span>  
<a id="L312"></a><span class="ln"> 312</span>    <span class="hljs-comment">/// Tag for the FLKY (flaky-detection history) section. Absent from older</span>
<a id="L313"></a><span class="ln"> 313</span>    <span class="hljs-comment">/// caches — that decodes to an empty history, never an error (see `read`).</span>
<a id="L314"></a><span class="ln"> 314</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> flkyTag <span class="hljs-symbol">=</span> <span class="hljs-number">0x464C4B59u</span>
<a id="L315"></a><span class="ln"> 315</span>  
<a id="L316"></a><span class="ln"> 316</span>    <span class="hljs-comment">/// The first format whose FLKY slots carry an input epoch.</span>
<a id="L317"></a><span class="ln"> 317</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> epochsSince <span class="hljs-symbol">=</span> <span class="hljs-number">4us</span>
<a id="L318"></a><span class="ln"> 318</span>  
<a id="L319"></a><span class="ln"> 319</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> parseFlky (formatVersion<span class="hljs-symbol">:</span> uint16) (payload<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">FlakyEntry</span> list, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L320"></a><span class="ln"> 320</span>      <span class="hljs-keyword">try</span>
<a id="L321"></a><span class="ln"> 321</span>        <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>(payload)
<a id="L322"></a><span class="ln"> 322</span>        <span class="hljs-keyword">use</span> br <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryReader</span>(ms)
<a id="L323"></a><span class="ln"> 323</span>        <span class="hljs-keyword">let</span> payloadLen <span class="hljs-symbol">=</span> ms.<span class="hljs-title">Length</span>
<a id="L324"></a><span class="ln"> 324</span>        <span class="hljs-comment">// Each FLKY entry needs a tid lp-string (&gt;=4 bytes) + windowSize u32 +</span>
<a id="L325"></a><span class="ln"> 325</span>        <span class="hljs-comment">// writeIndex u32 + count u32 (&gt;= 0 outcome bytes follow) — floor of 16</span>
<a id="L326"></a><span class="ln"> 326</span>        <span class="hljs-comment">// bytes per plausible entry.</span>
<a id="L327"></a><span class="ln"> 327</span>        <span class="hljs-keyword">let</span> rawCount <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt32</span>() <span class="hljs-symbol">|&gt;</span> int64
<a id="L328"></a><span class="ln"> 328</span>        <span class="hljs-keyword">let</span> maxPossible <span class="hljs-symbol">=</span> max <span class="hljs-number">0L</span> (payloadLen <span class="hljs-symbol">-</span> <span class="hljs-number">4L</span>) <span class="hljs-symbol">/</span> <span class="hljs-number">16L</span>
<a id="L329"></a><span class="ln"> 329</span>        <span class="hljs-keyword">match</span> rawCount <span class="hljs-symbol">&gt;</span> maxPossible <span class="hljs-keyword">with</span>
<a id="L330"></a><span class="ln"> 330</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;FLKY parse error: count %d exceeds section payload capacity %d&quot;</span> rawCount maxPossible)
<a id="L331"></a><span class="ln"> 331</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L332"></a><span class="ln"> 332</span>        <span class="hljs-keyword">let</span> count <span class="hljs-symbol">=</span> int rawCount
<a id="L333"></a><span class="ln"> 333</span>        readItems count [] (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L334"></a><span class="ln"> 334</span>          <span class="hljs-keyword">let</span> tid <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpStringBounded br (max <span class="hljs-number">0L</span> (ms.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> ms.<span class="hljs-title">Position</span>))
<a id="L335"></a><span class="ln"> 335</span>          <span class="hljs-keyword">let</span> windowSize <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt32</span>()
<a id="L336"></a><span class="ln"> 336</span>          <span class="hljs-comment">// Bound-check against what remains of THIS SECTION&#39;s slice, never</span>
<a id="L337"></a><span class="ln"> 337</span>          <span class="hljs-comment">// the whole stream: writeIndex(4) + count(4) + one outcome byte per</span>
<a id="L338"></a><span class="ln"> 338</span>          <span class="hljs-comment">// window slot must all fit in what parseFlky was actually handed.</span>
<a id="L339"></a><span class="ln"> 339</span>          <span class="hljs-keyword">let</span> remaining <span class="hljs-symbol">=</span> ms.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> ms.<span class="hljs-title">Position</span>
<a id="L340"></a><span class="ln"> 340</span>          <span class="hljs-keyword">let</span> perSlot <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> formatVersion <span class="hljs-symbol">&gt;=</span> epochsSince <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">9L</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1L</span>
<a id="L341"></a><span class="ln"> 341</span>          <span class="hljs-keyword">match</span> remaining <span class="hljs-symbol">&lt;</span> <span class="hljs-number">8L</span> <span class="hljs-symbol">+</span> perSlot <span class="hljs-symbol">*</span> int64 windowSize <span class="hljs-keyword">with</span>
<a id="L342"></a><span class="ln"> 342</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L343"></a><span class="ln"> 343</span>            <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;FLKY parse error: window size %d needs %d more bytes but only %d remain&quot;</span> windowSize (<span class="hljs-number">8L</span> <span class="hljs-symbol">+</span> perSlot <span class="hljs-symbol">*</span> int64 windowSize) remaining)
<a id="L344"></a><span class="ln"> 344</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L345"></a><span class="ln"> 345</span>          <span class="hljs-keyword">let</span> writeIndex <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt32</span>()
<a id="L346"></a><span class="ln"> 346</span>          <span class="hljs-keyword">let</span> sampleCount <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt32</span>()
<a id="L347"></a><span class="ln"> 347</span>          <span class="hljs-keyword">match</span> writeIndex <span class="hljs-symbol">&gt;</span> windowSize <span class="hljs-symbol">||</span> sampleCount <span class="hljs-symbol">&gt;</span> windowSize <span class="hljs-keyword">with</span>
<a id="L348"></a><span class="ln"> 348</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L349"></a><span class="ln"> 349</span>            <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;FLKY parse error: writeIndex %d / count %d exceed window size %d&quot;</span> writeIndex sampleCount windowSize)
<a id="L350"></a><span class="ln"> 350</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L351"></a><span class="ln"> 351</span>          <span class="hljs-keyword">let</span> outcomes <span class="hljs-symbol">=</span>
<a id="L352"></a><span class="ln"> 352</span>            <span class="hljs-keyword">match</span> windowSize <span class="hljs-keyword">with</span>
<a id="L353"></a><span class="ln"> 353</span>            <span class="hljs-symbol">|</span> <span class="hljs-number">0u</span> <span class="hljs-symbol">-&gt;</span> [<span class="hljs-symbol">||</span>]
<a id="L354"></a><span class="ln"> 354</span>            <span class="hljs-symbol">|</span> n <span class="hljs-symbol">-&gt;</span> [<span class="hljs-symbol">|</span> <span class="hljs-keyword">for</span> _ <span class="hljs-keyword">in</span> <span class="hljs-number">1u</span> .. n <span class="hljs-symbol">-&gt;</span> br.<span class="hljs-title">ReadByte</span>() <span class="hljs-symbol">|</span>]
<a id="L355"></a><span class="ln"> 355</span>          <span class="hljs-keyword">let</span> epochs <span class="hljs-symbol">=</span>
<a id="L356"></a><span class="ln"> 356</span>            <span class="hljs-keyword">match</span> formatVersion <span class="hljs-symbol">&gt;=</span> epochsSince <span class="hljs-keyword">with</span>
<a id="L357"></a><span class="ln"> 357</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> [<span class="hljs-symbol">|</span> <span class="hljs-keyword">for</span> _ <span class="hljs-keyword">in</span> <span class="hljs-number">1u</span> .. windowSize <span class="hljs-symbol">-&gt;</span> br.<span class="hljs-title">ReadInt64</span>() <span class="hljs-symbol">|</span>]
<a id="L358"></a><span class="ln"> 358</span>            <span class="hljs-comment">// Migration from format 3: every slot its own epoch, so the old history counts no flip.</span>
<a id="L359"></a><span class="ln"> 359</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Array</span>.init (int windowSize) (<span class="hljs-keyword">fun</span> i <span class="hljs-symbol">-&gt;</span> <span class="hljs-symbol">-</span>(int64 i <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span>))
<a id="L360"></a><span class="ln"> 360</span>          <span class="hljs-title">Ok</span> { <span class="hljs-title">TestId</span> <span class="hljs-symbol">=</span> tid; <span class="hljs-title">WindowSize</span> <span class="hljs-symbol">=</span> windowSize; <span class="hljs-title">WriteIndex</span> <span class="hljs-symbol">=</span> writeIndex; <span class="hljs-title">Count</span> <span class="hljs-symbol">=</span> sampleCount; <span class="hljs-title">Outcomes</span> <span class="hljs-symbol">=</span> outcomes; <span class="hljs-title">Epochs</span> <span class="hljs-symbol">=</span> epochs })
<a id="L361"></a><span class="ln"> 361</span>      <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;FLKY parse error: %s&quot;</span> ex.<span class="hljs-title">Message</span>)
<a id="L362"></a><span class="ln"> 362</span>  
<a id="L363"></a><span class="ln"> 363</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> qrntTag <span class="hljs-symbol">=</span> <span class="hljs-number">0x51524E54u</span>
<a id="L364"></a><span class="ln"> 364</span>  
<a id="L365"></a><span class="ln"> 365</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> parseQrnt (payload<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">=</span>
<a id="L366"></a><span class="ln"> 366</span>      <span class="hljs-keyword">try</span>
<a id="L367"></a><span class="ln"> 367</span>        <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>(payload)
<a id="L368"></a><span class="ln"> 368</span>        <span class="hljs-keyword">use</span> br <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryReader</span>(ms)
<a id="L369"></a><span class="ln"> 369</span>        <span class="hljs-comment">// Each QRNT entry is a tid lp-string (&gt;=4 bytes) + flips u32 + detectedAt i64: a floor of 16 bytes.</span>
<a id="L370"></a><span class="ln"> 370</span>        <span class="hljs-keyword">let</span> rawCount <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt32</span>() <span class="hljs-symbol">|&gt;</span> int64
<a id="L371"></a><span class="ln"> 371</span>        <span class="hljs-keyword">let</span> maxPossible <span class="hljs-symbol">=</span> max <span class="hljs-number">0L</span> (ms.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-number">4L</span>) <span class="hljs-symbol">/</span> <span class="hljs-number">16L</span>
<a id="L372"></a><span class="ln"> 372</span>        <span class="hljs-keyword">match</span> rawCount <span class="hljs-symbol">&gt;</span> maxPossible <span class="hljs-keyword">with</span>
<a id="L373"></a><span class="ln"> 373</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;QRNT parse error: count %d exceeds section payload capacity %d&quot;</span> rawCount maxPossible)
<a id="L374"></a><span class="ln"> 374</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L375"></a><span class="ln"> 375</span>        readItems (int rawCount) [] (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L376"></a><span class="ln"> 376</span>          <span class="hljs-keyword">let</span> tid <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpStringBounded br (max <span class="hljs-number">0L</span> (ms.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> ms.<span class="hljs-title">Position</span>))
<a id="L377"></a><span class="ln"> 377</span>          <span class="hljs-keyword">let</span> flips <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadUInt32</span>()
<a id="L378"></a><span class="ln"> 378</span>          <span class="hljs-keyword">let</span> at <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadInt64</span>()
<a id="L379"></a><span class="ln"> 379</span>          <span class="hljs-title">Ok</span> { <span class="hljs-title">TestId</span> <span class="hljs-symbol">=</span> tid; <span class="hljs-title">FlipCount</span> <span class="hljs-symbol">=</span> flips; <span class="hljs-title">DetectedAtMs</span> <span class="hljs-symbol">=</span> at })
<a id="L380"></a><span class="ln"> 380</span>      <span class="hljs-keyword">with</span>
<a id="L381"></a><span class="ln"> 381</span>      <span class="hljs-comment">// A short section ends the stream; a length that does not fit is refused by readLpStringBounded.</span>
<a id="L382"></a><span class="ln"> 382</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">EndOfStreamException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;QRNT parse error: %s&quot;</span> ex.<span class="hljs-title">Message</span>)
<a id="L383"></a><span class="ln"> 383</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">InvalidOperationException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;QRNT parse error: %s&quot;</span> ex.<span class="hljs-title">Message</span>)
<a id="L384"></a><span class="ln"> 384</span>  
<a id="L385"></a><span class="ln"> 385</span>    <span class="hljs-keyword">let</span> read (data<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">StcData</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L386"></a><span class="ln"> 386</span>      <span class="hljs-keyword">if</span> data.<span class="hljs-title">Length</span> <span class="hljs-symbol">&lt;</span> <span class="hljs-number">64</span> <span class="hljs-keyword">then</span> err <span class="hljs-string">&quot;File too short for STC1 header&quot;</span>
<a id="L387"></a><span class="ln"> 387</span>      <span class="hljs-keyword">elif</span> data.[<span class="hljs-number">0</span>] <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-number">0x53uy</span> <span class="hljs-symbol">||</span> data.[<span class="hljs-number">1</span>] <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-number">0x54uy</span> <span class="hljs-symbol">||</span> data.[<span class="hljs-number">2</span>] <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-number">0x43uy</span> <span class="hljs-symbol">||</span> data.[<span class="hljs-number">3</span>] <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-number">0x31uy</span> <span class="hljs-keyword">then</span>
<a id="L388"></a><span class="ln"> 388</span>        err <span class="hljs-string">&quot;Invalid magic: expected STC1&quot;</span>
<a id="L389"></a><span class="ln"> 389</span>      <span class="hljs-keyword">else</span>
<a id="L390"></a><span class="ln"> 390</span>        <span class="hljs-keyword">let</span> storedCrc <span class="hljs-symbol">=</span> <span class="hljs-title">BitConverter</span>.<span class="hljs-title">ToUInt32</span>(data, <span class="hljs-number">36</span>)
<a id="L391"></a><span class="ln"> 391</span>        <span class="hljs-keyword">let</span> forCrc <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.copy data
<a id="L392"></a><span class="ln"> 392</span>        forCrc.[<span class="hljs-number">36</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0uy</span>; forCrc.[<span class="hljs-number">37</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0uy</span>; forCrc.[<span class="hljs-number">38</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0uy</span>; forCrc.[<span class="hljs-number">39</span>] <span class="hljs-symbol">&lt;-</span> <span class="hljs-number">0uy</span>
<a id="L393"></a><span class="ln"> 393</span>        <span class="hljs-keyword">let</span> computed <span class="hljs-symbol">=</span> <span class="hljs-title">Crc32</span>.computeAll forCrc
<a id="L394"></a><span class="ln"> 394</span>        <span class="hljs-keyword">if</span> storedCrc <span class="hljs-symbol">&lt;&gt;</span> computed <span class="hljs-keyword">then</span>
<a id="L395"></a><span class="ln"> 395</span>          <span class="hljs-title">Instrumentation</span>.persistenceCrcErrors.<span class="hljs-title">Add</span>(
<a id="L396"></a><span class="ln"> 396</span>            <span class="hljs-number">1L</span>, <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">KeyValuePair</span>(<span class="hljs-string">&quot;format&quot;</span>, box <span class="hljs-string">&quot;stc1&quot;</span>))
<a id="L397"></a><span class="ln"> 397</span>          err (sprintf <span class="hljs-string">&quot;Header CRC mismatch: stored=%08X computed=%08X&quot;</span> storedCrc computed)
<a id="L398"></a><span class="ln"> 398</span>        <span class="hljs-keyword">else</span>
<a id="L399"></a><span class="ln"> 399</span>          <span class="hljs-keyword">let</span> minVersion <span class="hljs-symbol">=</span> <span class="hljs-title">BitConverter</span>.<span class="hljs-title">ToUInt16</span>(data, <span class="hljs-number">6</span>)
<a id="L400"></a><span class="ln"> 400</span>          <span class="hljs-keyword">if</span> minVersion <span class="hljs-symbol">&gt;</span> readerVersion <span class="hljs-keyword">then</span>
<a id="L401"></a><span class="ln"> 401</span>            err (sprintf <span class="hljs-string">&quot;File requires reader version %d but this reader is version %d&quot;</span> minVersion readerVersion)
<a id="L402"></a><span class="ln"> 402</span>          <span class="hljs-keyword">else</span>
<a id="L403"></a><span class="ln"> 403</span>          <span class="hljs-keyword">let</span> formatVersion <span class="hljs-symbol">=</span> <span class="hljs-title">BitConverter</span>.<span class="hljs-title">ToUInt16</span>(data, <span class="hljs-number">4</span>)
<a id="L404"></a><span class="ln"> 404</span>          <span class="hljs-keyword">let</span> rawSectionCount <span class="hljs-symbol">=</span> <span class="hljs-title">BitConverter</span>.<span class="hljs-title">ToUInt32</span>(data, <span class="hljs-number">8</span>)
<a id="L405"></a><span class="ln"> 405</span>          <span class="hljs-keyword">let</span> createdAtMs <span class="hljs-symbol">=</span> <span class="hljs-title">BitConverter</span>.<span class="hljs-title">ToInt64</span>(data, <span class="hljs-number">16</span>)
<a id="L406"></a><span class="ln"> 406</span>          <span class="hljs-keyword">let</span> imapGen <span class="hljs-symbol">=</span> <span class="hljs-title">BitConverter</span>.<span class="hljs-title">ToUInt32</span>(data, <span class="hljs-number">40</span>)
<a id="L407"></a><span class="ln"> 407</span>  
<a id="L408"></a><span class="ln"> 408</span>          <span class="hljs-comment">// Directory capacity: after the 64-byte header, each entry is 16 bytes</span>
<a id="L409"></a><span class="ln"> 409</span>          <span class="hljs-comment">// (tag:u32 + offset:u64 + crc:u32). A consistent hostile rewrite that</span>
<a id="L410"></a><span class="ln"> 410</span>          <span class="hljs-comment">// inflates section_count must fail cleanly here — never walk the loop</span>
<a id="L411"></a><span class="ln"> 411</span>          <span class="hljs-comment">// past the directory into the payload and misparse it as entries.</span>
<a id="L412"></a><span class="ln"> 412</span>          <span class="hljs-keyword">let</span> maxSections <span class="hljs-symbol">=</span> uint32 ((data.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-number">64</span>) <span class="hljs-symbol">/</span> <span class="hljs-number">16</span>)
<a id="L413"></a><span class="ln"> 413</span>          <span class="hljs-keyword">match</span> rawSectionCount <span class="hljs-symbol">&gt;</span> maxSections <span class="hljs-keyword">with</span>
<a id="L414"></a><span class="ln"> 414</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;Header section count %d exceeds directory capacity %d&quot;</span> rawSectionCount maxSections)
<a id="L415"></a><span class="ln"> 415</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L416"></a><span class="ln"> 416</span>          <span class="hljs-keyword">let</span> sectionCount <span class="hljs-symbol">=</span> int rawSectionCount
<a id="L417"></a><span class="ln"> 417</span>          <span class="hljs-keyword">let</span> dirEntries <span class="hljs-symbol">=</span> [
<a id="L418"></a><span class="ln"> 418</span>            <span class="hljs-keyword">for</span> i <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. sectionCount <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-keyword">do</span>
<a id="L419"></a><span class="ln"> 419</span>              <span class="hljs-keyword">let</span> o <span class="hljs-symbol">=</span> <span class="hljs-number">64</span> <span class="hljs-symbol">+</span> i <span class="hljs-symbol">*</span> <span class="hljs-number">16</span>
<a id="L420"></a><span class="ln"> 420</span>              <span class="hljs-keyword">yield</span> {
<a id="L421"></a><span class="ln"> 421</span>                <span class="hljs-title">Tag</span> <span class="hljs-symbol">=</span> <span class="hljs-title">BitConverter</span>.<span class="hljs-title">ToUInt32</span>(data, o)
<a id="L422"></a><span class="ln"> 422</span>                <span class="hljs-title">Offset</span> <span class="hljs-symbol">=</span> <span class="hljs-title">BitConverter</span>.<span class="hljs-title">ToUInt64</span>(data, o <span class="hljs-symbol">+</span> <span class="hljs-number">4</span>)
<a id="L423"></a><span class="ln"> 423</span>                <span class="hljs-title">Crc</span> <span class="hljs-symbol">=</span> <span class="hljs-title">BitConverter</span>.<span class="hljs-title">ToUInt32</span>(data, o <span class="hljs-symbol">+</span> <span class="hljs-number">12</span>)
<a id="L424"></a><span class="ln"> 424</span>              } ]
<a id="L425"></a><span class="ln"> 425</span>  
<a id="L426"></a><span class="ln"> 426</span>          <span class="hljs-comment">// Compute section sizes from offset gaps</span>
<a id="L427"></a><span class="ln"> 427</span>          <span class="hljs-keyword">let</span> sorted <span class="hljs-symbol">=</span> dirEntries <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortBy (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> e.<span class="hljs-title">Offset</span>)
<a id="L428"></a><span class="ln"> 428</span>          <span class="hljs-keyword">let</span> totalSize <span class="hljs-symbol">=</span> <span class="hljs-title">BitConverter</span>.<span class="hljs-title">ToUInt64</span>(data, <span class="hljs-number">24</span>)
<a id="L429"></a><span class="ln"> 429</span>          <span class="hljs-keyword">let</span> fileLen <span class="hljs-symbol">=</span> uint64 data.<span class="hljs-title">Length</span>
<a id="L430"></a><span class="ln"> 430</span>  
<a id="L431"></a><span class="ln"> 431</span>          <span class="hljs-comment">// Declared total size is a section boundary for the LAST payload; it</span>
<a id="L432"></a><span class="ln"> 432</span>          <span class="hljs-comment">// must match the actual file length or section slicing walks nowhere.</span>
<a id="L433"></a><span class="ln"> 433</span>          <span class="hljs-keyword">match</span> totalSize <span class="hljs-symbol">&lt;&gt;</span> fileLen <span class="hljs-keyword">with</span>
<a id="L434"></a><span class="ln"> 434</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;Declared total size %d does not match actual file size %d&quot;</span> totalSize fileLen)
<a id="L435"></a><span class="ln"> 435</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L436"></a><span class="ln"> 436</span>  
<a id="L437"></a><span class="ln"> 437</span>          <span class="hljs-comment">// Bounds check: all offsets must be within the file</span>
<a id="L438"></a><span class="ln"> 438</span>          <span class="hljs-keyword">let</span> oob <span class="hljs-symbol">=</span> sorted <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> e.<span class="hljs-title">Offset</span> <span class="hljs-symbol">&gt;=</span> fileLen)
<a id="L439"></a><span class="ln"> 439</span>          <span class="hljs-keyword">match</span> oob <span class="hljs-keyword">with</span>
<a id="L440"></a><span class="ln"> 440</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> e <span class="hljs-symbol">-&gt;</span> err (sprintf <span class="hljs-string">&quot;Section offset %d exceeds file length %d&quot;</span> e.<span class="hljs-title">Offset</span> fileLen)
<a id="L441"></a><span class="ln"> 441</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L442"></a><span class="ln"> 442</span>  
<a id="L443"></a><span class="ln"> 443</span>          <span class="hljs-keyword">let</span> sectionPayloads <span class="hljs-symbol">=</span>
<a id="L444"></a><span class="ln"> 444</span>            sorted <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.mapi (<span class="hljs-keyword">fun</span> i e <span class="hljs-symbol">-&gt;</span>
<a id="L445"></a><span class="ln"> 445</span>              <span class="hljs-keyword">let</span> nextOff <span class="hljs-symbol">=</span>
<a id="L446"></a><span class="ln"> 446</span>                <span class="hljs-keyword">match</span> <span class="hljs-title">List</span>.tryItem (i <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>) sorted <span class="hljs-keyword">with</span>
<a id="L447"></a><span class="ln"> 447</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> next <span class="hljs-symbol">-&gt;</span> next.<span class="hljs-title">Offset</span>
<a id="L448"></a><span class="ln"> 448</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> totalSize
<a id="L449"></a><span class="ln"> 449</span>              <span class="hljs-keyword">let</span> endPos <span class="hljs-symbol">=</span> int e.<span class="hljs-title">Offset</span> <span class="hljs-symbol">+</span> int (nextOff <span class="hljs-symbol">-</span> e.<span class="hljs-title">Offset</span>)
<a id="L450"></a><span class="ln"> 450</span>              <span class="hljs-keyword">match</span> endPos <span class="hljs-symbol">&gt;</span> data.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L451"></a><span class="ln"> 451</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> (e, [<span class="hljs-symbol">||</span>], <span class="hljs-literal">false</span>)
<a id="L452"></a><span class="ln"> 452</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L453"></a><span class="ln"> 453</span>              <span class="hljs-keyword">let</span> size <span class="hljs-symbol">=</span> int (nextOff <span class="hljs-symbol">-</span> e.<span class="hljs-title">Offset</span>)
<a id="L454"></a><span class="ln"> 454</span>              <span class="hljs-keyword">let</span> payload <span class="hljs-symbol">=</span> data.[int e.<span class="hljs-title">Offset</span> .. int e.<span class="hljs-title">Offset</span> <span class="hljs-symbol">+</span> size <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>]
<a id="L455"></a><span class="ln"> 455</span>              <span class="hljs-keyword">let</span> computed <span class="hljs-symbol">=</span> <span class="hljs-title">Crc32</span>.computeAll payload
<a id="L456"></a><span class="ln"> 456</span>              (e, payload, computed <span class="hljs-symbol">=</span> e.<span class="hljs-title">Crc</span>))
<a id="L457"></a><span class="ln"> 457</span>  
<a id="L458"></a><span class="ln"> 458</span>          <span class="hljs-keyword">let</span> crcOk <span class="hljs-symbol">=</span> sectionPayloads <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.forall (<span class="hljs-keyword">fun</span> (_, _, ok) <span class="hljs-symbol">-&gt;</span> ok)
<a id="L459"></a><span class="ln"> 459</span>          <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> crcOk <span class="hljs-keyword">then</span>
<a id="L460"></a><span class="ln"> 460</span>            <span class="hljs-title">Instrumentation</span>.persistenceCrcErrors.<span class="hljs-title">Add</span>(
<a id="L461"></a><span class="ln"> 461</span>              <span class="hljs-number">1L</span>, <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">KeyValuePair</span>(<span class="hljs-string">&quot;format&quot;</span>, box <span class="hljs-string">&quot;stc1&quot;</span>))
<a id="L462"></a><span class="ln"> 462</span>            err <span class="hljs-string">&quot;Section CRC mismatch&quot;</span>
<a id="L463"></a><span class="ln"> 463</span>          <span class="hljs-keyword">else</span>
<a id="L464"></a><span class="ln"> 464</span>            <span class="hljs-keyword">let</span> payloadMap <span class="hljs-symbol">=</span> sectionPayloads <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (e, p, _) <span class="hljs-symbol">-&gt;</span> (e.<span class="hljs-title">Tag</span>, p)) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofList
<a id="L465"></a><span class="ln"> 465</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind <span class="hljs-number">0x494D4150u</span> payloadMap, <span class="hljs-title">Map</span>.tryFind <span class="hljs-number">0x54524553u</span> payloadMap <span class="hljs-keyword">with</span>
<a id="L466"></a><span class="ln"> 466</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> imapP, <span class="hljs-title">Some</span> tresP <span class="hljs-symbol">-&gt;</span>
<a id="L467"></a><span class="ln"> 467</span>              <span class="hljs-keyword">match</span> parseImap imapP <span class="hljs-keyword">with</span>
<a id="L468"></a><span class="ln"> 468</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> err e
<a id="L469"></a><span class="ln"> 469</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> coverage <span class="hljs-symbol">-&gt;</span>
<a id="L470"></a><span class="ln"> 470</span>              <span class="hljs-keyword">match</span> parseTres tresP <span class="hljs-keyword">with</span>
<a id="L471"></a><span class="ln"> 471</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> err e
<a id="L472"></a><span class="ln"> 472</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> results <span class="hljs-symbol">-&gt;</span>
<a id="L473"></a><span class="ln"> 473</span>              <span class="hljs-comment">// FLKY is OPTIONAL: absent (older caches, before this section</span>
<a id="L474"></a><span class="ln"> 474</span>              <span class="hljs-comment">// existed) decodes to an empty flaky history, never an error.</span>
<a id="L475"></a><span class="ln"> 475</span>              <span class="hljs-comment">// When present its CRC already passed the uniform section-CRC</span>
<a id="L476"></a><span class="ln"> 476</span>              <span class="hljs-comment">// gate above, same as every other section — a genuinely corrupt</span>
<a id="L477"></a><span class="ln"> 477</span>              <span class="hljs-comment">// FLKY section fails the whole read exactly like a corrupt</span>
<a id="L478"></a><span class="ln"> 478</span>              <span class="hljs-comment">// IMAP/TRES/TCOV section would, rather than silently degrading</span>
<a id="L479"></a><span class="ln"> 479</span>              <span class="hljs-comment">// one section while accepting a tampered file.</span>
<a id="L480"></a><span class="ln"> 480</span>              <span class="hljs-keyword">let</span> flakyResult <span class="hljs-symbol">=</span>
<a id="L481"></a><span class="ln"> 481</span>                <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind flkyTag payloadMap <span class="hljs-keyword">with</span>
<a id="L482"></a><span class="ln"> 482</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ok []
<a id="L483"></a><span class="ln"> 483</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> flkyP <span class="hljs-symbol">-&gt;</span> parseFlky formatVersion flkyP
<a id="L484"></a><span class="ln"> 484</span>              <span class="hljs-keyword">match</span> flakyResult <span class="hljs-keyword">with</span>
<a id="L485"></a><span class="ln"> 485</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> err e
<a id="L486"></a><span class="ln"> 486</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> flakyEntries <span class="hljs-symbol">-&gt;</span>
<a id="L487"></a><span class="ln"> 487</span>              <span class="hljs-comment">// QRNT is optional the same way: a cache from before it has no quarantine to restore.</span>
<a id="L488"></a><span class="ln"> 488</span>              <span class="hljs-keyword">let</span> quarantineResult <span class="hljs-symbol">=</span>
<a id="L489"></a><span class="ln"> 489</span>                <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind qrntTag payloadMap <span class="hljs-keyword">with</span>
<a id="L490"></a><span class="ln"> 490</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ok []
<a id="L491"></a><span class="ln"> 491</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> qrntP <span class="hljs-symbol">-&gt;</span> parseQrnt qrntP
<a id="L492"></a><span class="ln"> 492</span>              <span class="hljs-keyword">match</span> quarantineResult <span class="hljs-keyword">with</span>
<a id="L493"></a><span class="ln"> 493</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> err e
<a id="L494"></a><span class="ln"> 494</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> quarantineEntries <span class="hljs-symbol">-&gt;</span>
<a id="L495"></a><span class="ln"> 495</span>              ok {
<a id="L496"></a><span class="ln"> 496</span>                <span class="hljs-title">CoverageEntries</span> <span class="hljs-symbol">=</span> coverage
<a id="L497"></a><span class="ln"> 497</span>                <span class="hljs-title">ResultEntries</span> <span class="hljs-symbol">=</span> results
<a id="L498"></a><span class="ln"> 498</span>                <span class="hljs-title">FlakyEntries</span> <span class="hljs-symbol">=</span> flakyEntries
<a id="L499"></a><span class="ln"> 499</span>                <span class="hljs-title">QuarantineEntries</span> <span class="hljs-symbol">=</span> quarantineEntries
<a id="L500"></a><span class="ln"> 500</span>                <span class="hljs-title">ImapGeneration</span> <span class="hljs-symbol">=</span> imapGen
<a id="L501"></a><span class="ln"> 501</span>                <span class="hljs-title">CreatedAtMs</span> <span class="hljs-symbol">=</span> createdAtMs
<a id="L502"></a><span class="ln"> 502</span>              }
<a id="L503"></a><span class="ln"> 503</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> err <span class="hljs-string">&quot;Missing required IMAP or TRES section&quot;</span>
<a id="L504"></a><span class="ln"> 504</span>  
<a id="L505"></a><span class="ln"> 505</span>  
<a id="L506"></a><span class="ln"> 506</span>  <span class="hljs-comment">/// Maps between LiveTestState and StcData for binary persistence.</span>
<a id="L507"></a><span class="ln"> 507</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">TestCacheMapping</span> <span class="hljs-symbol">=</span>
<a id="L508"></a><span class="ln"> 508</span>    <span class="hljs-keyword">open</span> <span class="hljs-title">TestCacheTypes</span>
<a id="L509"></a><span class="ln"> 509</span>    <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>
<a id="L510"></a><span class="ln"> 510</span>  
<a id="L511"></a><span class="ln"> 511</span>    <span class="hljs-comment">// ── TimedOut message format helpers ─────────────────────────────</span>
<a id="L512"></a><span class="ln"> 512</span>    <span class="hljs-comment">// A TimedOut failure&#39;s TimeSpan lives on the wire only as a string (the</span>
<a id="L513"></a><span class="ln"> 513</span>    <span class="hljs-comment">// TRES entry has a single lp-string-option message). The message is written</span>
<a id="L514"></a><span class="ln"> 514</span>    <span class="hljs-comment">// in a parseable form so kind AND timeout duration round-trip losslessly.</span>
<a id="L515"></a><span class="ln"> 515</span>  
<a id="L516"></a><span class="ln"> 516</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> timedOutPrefix <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Timed out after &quot;</span>
<a id="L517"></a><span class="ln"> 517</span>  
<a id="L518"></a><span class="ln"> 518</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> tryParseTimedOutMessage (msg<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> option <span class="hljs-symbol">=</span>
<a id="L519"></a><span class="ln"> 519</span>      <span class="hljs-keyword">match</span> msg.<span class="hljs-title">StartsWith</span>(timedOutPrefix, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-keyword">with</span>
<a id="L520"></a><span class="ln"> 520</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L521"></a><span class="ln"> 521</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L522"></a><span class="ln"> 522</span>        <span class="hljs-keyword">let</span> rest <span class="hljs-symbol">=</span> msg.<span class="hljs-title">Substring</span>(timedOutPrefix.<span class="hljs-title">Length</span>).<span class="hljs-title">Trim</span>()
<a id="L523"></a><span class="ln"> 523</span>        <span class="hljs-keyword">let</span> trimmed <span class="hljs-symbol">=</span>
<a id="L524"></a><span class="ln"> 524</span>          <span class="hljs-keyword">match</span> rest.<span class="hljs-title">EndsWith</span>(<span class="hljs-string">&quot;s&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-keyword">with</span>
<a id="L525"></a><span class="ln"> 525</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> rest.<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, rest.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>).<span class="hljs-title">Trim</span>()
<a id="L526"></a><span class="ln"> 526</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> rest
<a id="L527"></a><span class="ln"> 527</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Double</span>.<span class="hljs-title">TryParse</span>(trimmed, <span class="hljs-title">Globalization</span>.<span class="hljs-title">NumberStyles</span>.<span class="hljs-title">Float</span>, <span class="hljs-title">Globalization</span>.<span class="hljs-title">CultureInfo</span>.<span class="hljs-title">InvariantCulture</span>) <span class="hljs-keyword">with</span>
<a id="L528"></a><span class="ln"> 528</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, seconds <span class="hljs-keyword">when</span> seconds <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">0.0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span> seconds)
<a id="L529"></a><span class="ln"> 529</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L530"></a><span class="ln"> 530</span>  
<a id="L531"></a><span class="ln"> 531</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> formatTimeSpan (ts<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L532"></a><span class="ln"> 532</span>      <span class="hljs-keyword">let</span> seconds <span class="hljs-symbol">=</span> <span class="hljs-title">Math</span>.<span class="hljs-title">Round</span>(ts.<span class="hljs-title">TotalSeconds</span>, <span class="hljs-number">3</span>)
<a id="L533"></a><span class="ln"> 533</span>      sprintf <span class="hljs-string">&quot;%s%ss&quot;</span> timedOutPrefix (seconds.<span class="hljs-title">ToString</span>(<span class="hljs-title">Globalization</span>.<span class="hljs-title">CultureInfo</span>.<span class="hljs-title">InvariantCulture</span>))
<a id="L534"></a><span class="ln"> 534</span>  
<a id="L535"></a><span class="ln"> 535</span>    <span class="hljs-comment">/// A failure&#39;s kind alongside the message persisted for it. Rehydrating a</span>
<a id="L536"></a><span class="ln"> 536</span>    <span class="hljs-comment">/// TimedOut needs the duration (&quot;Timed out after X&quot;) as the elapsed span —</span>
<a id="L537"></a><span class="ln"> 537</span>    <span class="hljs-comment">/// exact kind + duration both survive, which v1&#39;s single Fail byte erased.</span>
<a id="L538"></a><span class="ln"> 538</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> failureInfo (failure<span class="hljs-symbol">:</span> <span class="hljs-title">TestFailure</span>) (duration<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Outcome</span> <span class="hljs-symbol">*</span> string <span class="hljs-symbol">=</span>
<a id="L539"></a><span class="ln"> 539</span>      <span class="hljs-keyword">match</span> failure <span class="hljs-keyword">with</span>
<a id="L540"></a><span class="ln"> 540</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestFailure</span>.<span class="hljs-title">AssertionFailed</span> m <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Outcome</span>.<span class="hljs-title">AssertionFailed</span>, m
<a id="L541"></a><span class="ln"> 541</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestFailure</span>.<span class="hljs-title">ExceptionThrown</span> (m, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Outcome</span>.<span class="hljs-title">ExceptionThrown</span>, m
<a id="L542"></a><span class="ln"> 542</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestFailure</span>.<span class="hljs-title">TimedOut</span> after <span class="hljs-symbol">-&gt;</span>
<a id="L543"></a><span class="ln"> 543</span>        <span class="hljs-comment">// Persist the timeout span, rounded to whole seconds when it does not</span>
<a id="L544"></a><span class="ln"> 544</span>        <span class="hljs-comment">// already land on a whole millisecond. Live-testing timeouts are built</span>
<a id="L545"></a><span class="ln"> 545</span>        <span class="hljs-comment">// from whole seconds (Timeouts.perTestDefault), and duration_ms on the</span>
<a id="L546"></a><span class="ln"> 546</span>        <span class="hljs-comment">// wire is whole milliseconds anyway, so this keeps the round-trip exact</span>
<a id="L547"></a><span class="ln"> 547</span>        <span class="hljs-comment">// for every value a real executor can produce.</span>
<a id="L548"></a><span class="ln"> 548</span>        <span class="hljs-keyword">let</span> ts <span class="hljs-symbol">=</span>
<a id="L549"></a><span class="ln"> 549</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(float (int64 after.<span class="hljs-title">TotalMilliseconds</span>)) <span class="hljs-symbol">=</span> after <span class="hljs-keyword">with</span>
<a id="L550"></a><span class="ln"> 550</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> after
<a id="L551"></a><span class="ln"> 551</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span> after.<span class="hljs-title">TotalSeconds</span>
<a id="L552"></a><span class="ln"> 552</span>        <span class="hljs-title">Outcome</span>.<span class="hljs-title">TimedOut</span>, formatTimeSpan ts
<a id="L553"></a><span class="ln"> 553</span>  
<a id="L554"></a><span class="ln"> 554</span>    <span class="hljs-comment">// ── FlakyHistory &lt;-&gt; FLKY section ────────────────────────────────</span>
<a id="L555"></a><span class="ln"> 555</span>    <span class="hljs-comment">// ResultWindow.Outcomes is a two-valued TestOutcome; the wire byte just</span>
<a id="L556"></a><span class="ln"> 556</span>    <span class="hljs-comment">// needs to distinguish the two, so 0/1 round-trips it exactly.</span>
<a id="L557"></a><span class="ln"> 557</span>  
<a id="L558"></a><span class="ln"> 558</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> flakyOutcomeToByte (o<span class="hljs-symbol">:</span> <span class="hljs-title">TestOutcome</span>) <span class="hljs-symbol">:</span> byte <span class="hljs-symbol">=</span>
<a id="L559"></a><span class="ln"> 559</span>      <span class="hljs-keyword">match</span> o <span class="hljs-keyword">with</span>
<a id="L560"></a><span class="ln"> 560</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestOutcome</span>.<span class="hljs-title">Pass</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0uy</span>
<a id="L561"></a><span class="ln"> 561</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TestOutcome</span>.<span class="hljs-title">Fail</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1uy</span>
<a id="L562"></a><span class="ln"> 562</span>  
<a id="L563"></a><span class="ln"> 563</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> flakyOutcomeOfByte (b<span class="hljs-symbol">:</span> byte) <span class="hljs-symbol">:</span> <span class="hljs-title">TestOutcome</span> <span class="hljs-symbol">=</span>
<a id="L564"></a><span class="ln"> 564</span>      <span class="hljs-keyword">match</span> b <span class="hljs-keyword">with</span>
<a id="L565"></a><span class="ln"> 565</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">1uy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestOutcome</span>.<span class="hljs-title">Fail</span>
<a id="L566"></a><span class="ln"> 566</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestOutcome</span>.<span class="hljs-title">Pass</span>
<a id="L567"></a><span class="ln"> 567</span>  
<a id="L568"></a><span class="ln"> 568</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> flakyEntriesOf (history<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TestId</span>, <span class="hljs-title">ResultWindow</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">FlakyEntry</span> list <span class="hljs-symbol">=</span>
<a id="L569"></a><span class="ln"> 569</span>      history
<a id="L570"></a><span class="ln"> 570</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L571"></a><span class="ln"> 571</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (<span class="hljs-title">TestId</span>.<span class="hljs-title">TestId</span> tid, w) <span class="hljs-symbol">-&gt;</span>
<a id="L572"></a><span class="ln"> 572</span>        { <span class="hljs-title">TestId</span> <span class="hljs-symbol">=</span> tid
<a id="L573"></a><span class="ln"> 573</span>          <span class="hljs-title">WindowSize</span> <span class="hljs-symbol">=</span> uint32 w.<span class="hljs-title">WindowSize</span>
<a id="L574"></a><span class="ln"> 574</span>          <span class="hljs-title">WriteIndex</span> <span class="hljs-symbol">=</span> uint32 w.<span class="hljs-title">WriteIndex</span>
<a id="L575"></a><span class="ln"> 575</span>          <span class="hljs-title">Count</span> <span class="hljs-symbol">=</span> uint32 w.<span class="hljs-title">Count</span>
<a id="L576"></a><span class="ln"> 576</span>          <span class="hljs-title">Outcomes</span> <span class="hljs-symbol">=</span> w.<span class="hljs-title">Outcomes</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map flakyOutcomeToByte
<a id="L577"></a><span class="ln"> 577</span>          <span class="hljs-title">Epochs</span> <span class="hljs-symbol">=</span> w.<span class="hljs-title">Epochs</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> (<span class="hljs-title">InputEpoch</span> e) <span class="hljs-symbol">-&gt;</span> e) })
<a id="L578"></a><span class="ln"> 578</span>  
<a id="L579"></a><span class="ln"> 579</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> flakyHistoryOf (entries<span class="hljs-symbol">:</span> <span class="hljs-title">FlakyEntry</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TestId</span>, <span class="hljs-title">ResultWindow</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L580"></a><span class="ln"> 580</span>      entries
<a id="L581"></a><span class="ln"> 581</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L582"></a><span class="ln"> 582</span>        <span class="hljs-keyword">let</span> window <span class="hljs-symbol">:</span> <span class="hljs-title">ResultWindow</span> <span class="hljs-symbol">=</span> {
<a id="L583"></a><span class="ln"> 583</span>          <span class="hljs-title">Outcomes</span> <span class="hljs-symbol">=</span> e.<span class="hljs-title">Outcomes</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map flakyOutcomeOfByte
<a id="L584"></a><span class="ln"> 584</span>          <span class="hljs-title">Epochs</span> <span class="hljs-symbol">=</span> e.<span class="hljs-title">Epochs</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map <span class="hljs-title">InputEpoch</span>
<a id="L585"></a><span class="ln"> 585</span>          <span class="hljs-title">WriteIndex</span> <span class="hljs-symbol">=</span> int e.<span class="hljs-title">WriteIndex</span>
<a id="L586"></a><span class="ln"> 586</span>          <span class="hljs-title">Count</span> <span class="hljs-symbol">=</span> int e.<span class="hljs-title">Count</span>
<a id="L587"></a><span class="ln"> 587</span>          <span class="hljs-title">WindowSize</span> <span class="hljs-symbol">=</span> int e.<span class="hljs-title">WindowSize</span> }
<a id="L588"></a><span class="ln"> 588</span>        <span class="hljs-title">TestId</span>.<span class="hljs-title">TestId</span> e.<span class="hljs-title">TestId</span>, window)
<a id="L589"></a><span class="ln"> 589</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofList
<a id="L590"></a><span class="ln"> 590</span>  
<a id="L591"></a><span class="ln"> 591</span>    <span class="hljs-comment">/// Convert LiveTestState coverage/results to binary-serializable StcData.</span>
<a id="L592"></a><span class="ln"> 592</span>    <span class="hljs-keyword">let</span> fromLiveTestState (state<span class="hljs-symbol">:</span> <span class="hljs-title">LiveTestState</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">StcData</span> <span class="hljs-symbol">=</span>
<a id="L593"></a><span class="ln"> 593</span>      <span class="hljs-keyword">let</span> coverageEntries <span class="hljs-symbol">=</span>
<a id="L594"></a><span class="ln"> 594</span>        state.<span class="hljs-title">TestCoverageBitmaps</span>
<a id="L595"></a><span class="ln"> 595</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L596"></a><span class="ln"> 596</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (<span class="hljs-title">TestId</span>.<span class="hljs-title">TestId</span> tid, bm) <span class="hljs-symbol">-&gt;</span>
<a id="L597"></a><span class="ln"> 597</span>          { <span class="hljs-title">TestId</span> <span class="hljs-symbol">=</span> tid
<a id="L598"></a><span class="ln"> 598</span>            <span class="hljs-title">BitmapWordCount</span> <span class="hljs-symbol">=</span> uint32 bm.<span class="hljs-title">Bits</span>.<span class="hljs-title">Length</span>
<a id="L599"></a><span class="ln"> 599</span>            <span class="hljs-title">BitmapWords</span> <span class="hljs-symbol">=</span> bm.<span class="hljs-title">Bits</span> })
<a id="L600"></a><span class="ln"> 600</span>  
<a id="L601"></a><span class="ln"> 601</span>      <span class="hljs-keyword">let</span> resultEntries <span class="hljs-symbol">=</span>
<a id="L602"></a><span class="ln"> 602</span>        state.<span class="hljs-title">LastResults</span>
<a id="L603"></a><span class="ln"> 603</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L604"></a><span class="ln"> 604</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (<span class="hljs-title">TestId</span>.<span class="hljs-title">TestId</span> tid, runResult) <span class="hljs-symbol">-&gt;</span>
<a id="L605"></a><span class="ln"> 605</span>          <span class="hljs-keyword">let</span> outcome, durationMs, message <span class="hljs-symbol">=</span>
<a id="L606"></a><span class="ln"> 606</span>            <span class="hljs-keyword">match</span> runResult.<span class="hljs-title">Result</span> <span class="hljs-keyword">with</span>
<a id="L607"></a><span class="ln"> 607</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">Passed</span> duration <span class="hljs-symbol">-&gt;</span>
<a id="L608"></a><span class="ln"> 608</span>              <span class="hljs-title">Outcome</span>.<span class="hljs-title">Pass</span>, uint32 duration.<span class="hljs-title">TotalMilliseconds</span>, <span class="hljs-title">None</span>
<a id="L609"></a><span class="ln"> 609</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">Failed</span> (failure, duration) <span class="hljs-symbol">-&gt;</span>
<a id="L610"></a><span class="ln"> 610</span>              <span class="hljs-keyword">let</span> kind, msg <span class="hljs-symbol">=</span> failureInfo failure duration
<a id="L611"></a><span class="ln"> 611</span>              kind, uint32 duration.<span class="hljs-title">TotalMilliseconds</span>, <span class="hljs-title">Some</span> msg
<a id="L612"></a><span class="ln"> 612</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">Skipped</span> reason <span class="hljs-symbol">-&gt;</span>
<a id="L613"></a><span class="ln"> 613</span>              <span class="hljs-title">Outcome</span>.<span class="hljs-title">Skip</span>, <span class="hljs-number">0u</span>, <span class="hljs-title">Some</span> reason
<a id="L614"></a><span class="ln"> 614</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">NotRun</span> <span class="hljs-symbol">-&gt;</span>
<a id="L615"></a><span class="ln"> 615</span>              <span class="hljs-title">Outcome</span>.<span class="hljs-title">NotRun</span>, <span class="hljs-number">0u</span>, <span class="hljs-title">None</span>
<a id="L616"></a><span class="ln"> 616</span>            <span class="hljs-comment">// A test that never reported has no result worth restoring: after a</span>
<a id="L617"></a><span class="ln"> 617</span>            <span class="hljs-comment">// reload it is simply not run yet, which is the truth. Persisting it</span>
<a id="L618"></a><span class="ln"> 618</span>            <span class="hljs-comment">// as NotRun keeps the on-disk format unchanged.</span>
<a id="L619"></a><span class="ln"> 619</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">NoResult</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L620"></a><span class="ln"> 620</span>              <span class="hljs-title">Outcome</span>.<span class="hljs-title">NotRun</span>, <span class="hljs-number">0u</span>, <span class="hljs-title">None</span>
<a id="L621"></a><span class="ln"> 621</span>          { <span class="hljs-title">TestId</span> <span class="hljs-symbol">=</span> tid
<a id="L622"></a><span class="ln"> 622</span>            <span class="hljs-title">Outcome</span> <span class="hljs-symbol">=</span> outcome
<a id="L623"></a><span class="ln"> 623</span>            <span class="hljs-title">DurationMs</span> <span class="hljs-symbol">=</span> durationMs
<a id="L624"></a><span class="ln"> 624</span>            <span class="hljs-title">Message</span> <span class="hljs-symbol">=</span> message })
<a id="L625"></a><span class="ln"> 625</span>  
<a id="L626"></a><span class="ln"> 626</span>      <span class="hljs-keyword">let</span> generation <span class="hljs-symbol">=</span>
<a id="L627"></a><span class="ln"> 627</span>        <span class="hljs-keyword">match</span> state.<span class="hljs-title">LastGeneration</span> <span class="hljs-keyword">with</span>
<a id="L628"></a><span class="ln"> 628</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">RunGeneration</span> g <span class="hljs-symbol">-&gt;</span> uint32 g
<a id="L629"></a><span class="ln"> 629</span>  
<a id="L630"></a><span class="ln"> 630</span>      { <span class="hljs-title">ImapGeneration</span> <span class="hljs-symbol">=</span> generation
<a id="L631"></a><span class="ln"> 631</span>        <span class="hljs-title">CoverageEntries</span> <span class="hljs-symbol">=</span> coverageEntries
<a id="L632"></a><span class="ln"> 632</span>        <span class="hljs-title">ResultEntries</span> <span class="hljs-symbol">=</span> resultEntries
<a id="L633"></a><span class="ln"> 633</span>        <span class="hljs-title">FlakyEntries</span> <span class="hljs-symbol">=</span> flakyEntriesOf state.<span class="hljs-title">FlakyHistory</span>
<a id="L634"></a><span class="ln"> 634</span>        <span class="hljs-title">QuarantineEntries</span> <span class="hljs-symbol">=</span>
<a id="L635"></a><span class="ln"> 635</span>          state.<span class="hljs-title">Quarantined</span>
<a id="L636"></a><span class="ln"> 636</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L637"></a><span class="ln"> 637</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (<span class="hljs-title">TestId</span>.<span class="hljs-title">TestId</span> tid, <span class="hljs-title">EnvironmentalFlaky</span> (flips, at)) <span class="hljs-symbol">-&gt;</span>
<a id="L638"></a><span class="ln"> 638</span>            { <span class="hljs-title">TestId</span> <span class="hljs-symbol">=</span> tid; <span class="hljs-title">FlipCount</span> <span class="hljs-symbol">=</span> uint32 flips; <span class="hljs-title">DetectedAtMs</span> <span class="hljs-symbol">=</span> at.<span class="hljs-title">ToUnixTimeMilliseconds</span>() })
<a id="L639"></a><span class="ln"> 639</span>        <span class="hljs-title">CreatedAtMs</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span>.<span class="hljs-title">ToUnixTimeMilliseconds</span>() }
<a id="L640"></a><span class="ln"> 640</span>  
<a id="L641"></a><span class="ln"> 641</span>    <span class="hljs-comment">/// Restore LiveTestState from deserialized StcData.</span>
<a id="L642"></a><span class="ln"> 642</span>    <span class="hljs-keyword">let</span> toLiveTestState (data<span class="hljs-symbol">:</span> <span class="hljs-title">StcData</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">LiveTestState</span> <span class="hljs-symbol">=</span>
<a id="L643"></a><span class="ln"> 643</span>      <span class="hljs-keyword">let</span> coverageBitmaps <span class="hljs-symbol">=</span>
<a id="L644"></a><span class="ln"> 644</span>        data.<span class="hljs-title">CoverageEntries</span>
<a id="L645"></a><span class="ln"> 645</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L646"></a><span class="ln"> 646</span>          <span class="hljs-keyword">let</span> tid <span class="hljs-symbol">=</span> <span class="hljs-title">TestId</span>.<span class="hljs-title">TestId</span> e.<span class="hljs-title">TestId</span>
<a id="L647"></a><span class="ln"> 647</span>          <span class="hljs-keyword">let</span> bm <span class="hljs-symbol">:</span> <span class="hljs-title">CoverageBitmap</span> <span class="hljs-symbol">=</span> {
<a id="L648"></a><span class="ln"> 648</span>            <span class="hljs-title">Bits</span> <span class="hljs-symbol">=</span> e.<span class="hljs-title">BitmapWords</span>
<a id="L649"></a><span class="ln"> 649</span>            <span class="hljs-title">Count</span> <span class="hljs-symbol">=</span> int e.<span class="hljs-title">BitmapWordCount</span> <span class="hljs-symbol">*</span> <span class="hljs-number">64</span>
<a id="L650"></a><span class="ln"> 650</span>          }
<a id="L651"></a><span class="ln"> 651</span>          tid, bm)
<a id="L652"></a><span class="ln"> 652</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofList
<a id="L653"></a><span class="ln"> 653</span>  
<a id="L654"></a><span class="ln"> 654</span>      <span class="hljs-keyword">let</span> lastResults <span class="hljs-symbol">=</span>
<a id="L655"></a><span class="ln"> 655</span>        data.<span class="hljs-title">ResultEntries</span>
<a id="L656"></a><span class="ln"> 656</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L657"></a><span class="ln"> 657</span>          <span class="hljs-keyword">let</span> tid <span class="hljs-symbol">=</span> <span class="hljs-title">TestId</span>.<span class="hljs-title">TestId</span> e.<span class="hljs-title">TestId</span>
<a id="L658"></a><span class="ln"> 658</span>          <span class="hljs-keyword">let</span> duration <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(float e.<span class="hljs-title">DurationMs</span>)
<a id="L659"></a><span class="ln"> 659</span>          <span class="hljs-keyword">let</span> result <span class="hljs-symbol">=</span>
<a id="L660"></a><span class="ln"> 660</span>            <span class="hljs-keyword">match</span> e.<span class="hljs-title">Outcome</span> <span class="hljs-keyword">with</span>
<a id="L661"></a><span class="ln"> 661</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Outcome</span>.<span class="hljs-title">Pass</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">Passed</span> duration
<a id="L662"></a><span class="ln"> 662</span>            <span class="hljs-comment">// STC v1 byte — Fail was the only failure code and every v1 writer</span>
<a id="L663"></a><span class="ln"> 663</span>            <span class="hljs-comment">// produced AssertionFailed, so legacy files decode exactly as written.</span>
<a id="L664"></a><span class="ln"> 664</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Outcome</span>.<span class="hljs-title">Fail</span> <span class="hljs-symbol">-&gt;</span>
<a id="L665"></a><span class="ln"> 665</span>              <span class="hljs-keyword">let</span> msg <span class="hljs-symbol">=</span> e.<span class="hljs-title">Message</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;Unknown failure&quot;</span>
<a id="L666"></a><span class="ln"> 666</span>              <span class="hljs-title">TestResult</span>.<span class="hljs-title">Failed</span> (<span class="hljs-title">TestFailure</span>.<span class="hljs-title">AssertionFailed</span> msg, duration)
<a id="L667"></a><span class="ln"> 667</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Outcome</span>.<span class="hljs-title">AssertionFailed</span> <span class="hljs-symbol">-&gt;</span>
<a id="L668"></a><span class="ln"> 668</span>              <span class="hljs-keyword">let</span> msg <span class="hljs-symbol">=</span> e.<span class="hljs-title">Message</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;Unknown failure&quot;</span>
<a id="L669"></a><span class="ln"> 669</span>              <span class="hljs-title">TestResult</span>.<span class="hljs-title">Failed</span> (<span class="hljs-title">TestFailure</span>.<span class="hljs-title">AssertionFailed</span> msg, duration)
<a id="L670"></a><span class="ln"> 670</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Outcome</span>.<span class="hljs-title">ExceptionThrown</span> <span class="hljs-symbol">-&gt;</span>
<a id="L671"></a><span class="ln"> 671</span>              <span class="hljs-keyword">let</span> msg <span class="hljs-symbol">=</span> e.<span class="hljs-title">Message</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;Unknown exception&quot;</span>
<a id="L672"></a><span class="ln"> 672</span>              <span class="hljs-title">TestResult</span>.<span class="hljs-title">Failed</span> (<span class="hljs-title">TestFailure</span>.<span class="hljs-title">ExceptionThrown</span> (msg, <span class="hljs-string">&quot;&quot;</span>), duration)
<a id="L673"></a><span class="ln"> 673</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Outcome</span>.<span class="hljs-title">TimedOut</span> <span class="hljs-symbol">-&gt;</span>
<a id="L674"></a><span class="ln"> 674</span>              <span class="hljs-comment">// v2 writers stored the original timeout span in the message</span>
<a id="L675"></a><span class="ln"> 675</span>              <span class="hljs-comment">// (&quot;Timed out after &lt;N&gt;s&quot;) so the kind round-trips losslessly even</span>
<a id="L676"></a><span class="ln"> 676</span>              <span class="hljs-comment">// though the wire carries only one string.</span>
<a id="L677"></a><span class="ln"> 677</span>              <span class="hljs-keyword">let</span> after <span class="hljs-symbol">=</span>
<a id="L678"></a><span class="ln"> 678</span>                e.<span class="hljs-title">Message</span>
<a id="L679"></a><span class="ln"> 679</span>                <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.bind tryParseTimedOutMessage
<a id="L680"></a><span class="ln"> 680</span>                <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue duration
<a id="L681"></a><span class="ln"> 681</span>              <span class="hljs-title">TestResult</span>.<span class="hljs-title">Failed</span> (<span class="hljs-title">TestFailure</span>.<span class="hljs-title">TimedOut</span> after, duration)
<a id="L682"></a><span class="ln"> 682</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Outcome</span>.<span class="hljs-title">Skip</span> <span class="hljs-symbol">-&gt;</span>
<a id="L683"></a><span class="ln"> 683</span>              <span class="hljs-keyword">let</span> reason <span class="hljs-symbol">=</span> e.<span class="hljs-title">Message</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;Skipped&quot;</span>
<a id="L684"></a><span class="ln"> 684</span>              <span class="hljs-title">TestResult</span>.<span class="hljs-title">Skipped</span> reason
<a id="L685"></a><span class="ln"> 685</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Outcome</span>.<span class="hljs-title">NotRun</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">NotRun</span>
<a id="L686"></a><span class="ln"> 686</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Outcome</span>.<span class="hljs-title">Error</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">NotRun</span>  <span class="hljs-comment">// legacy code 3; never written by current writers</span>
<a id="L687"></a><span class="ln"> 687</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TestResult</span>.<span class="hljs-title">NotRun</span>  <span class="hljs-comment">// unknown enum value — treat as not run, never crash</span>
<a id="L688"></a><span class="ln"> 688</span>          <span class="hljs-keyword">let</span> runResult <span class="hljs-symbol">:</span> <span class="hljs-title">TestRunResult</span> <span class="hljs-symbol">=</span> {
<a id="L689"></a><span class="ln"> 689</span>            <span class="hljs-title">TestId</span> <span class="hljs-symbol">=</span> tid
<a id="L690"></a><span class="ln"> 690</span>            <span class="hljs-title">TestName</span> <span class="hljs-symbol">=</span> e.<span class="hljs-title">TestId</span>
<a id="L691"></a><span class="ln"> 691</span>            <span class="hljs-title">Result</span> <span class="hljs-symbol">=</span> result
<a id="L692"></a><span class="ln"> 692</span>            <span class="hljs-title">Timestamp</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">UtcNow</span>
<a id="L693"></a><span class="ln"> 693</span>            <span class="hljs-title">Output</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L694"></a><span class="ln"> 694</span>          }
<a id="L695"></a><span class="ln"> 695</span>          tid, runResult)
<a id="L696"></a><span class="ln"> 696</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofList
<a id="L697"></a><span class="ln"> 697</span>  
<a id="L698"></a><span class="ln"> 698</span>      <span class="hljs-keyword">let</span> gen <span class="hljs-symbol">=</span> <span class="hljs-title">RunGeneration</span> (int data.<span class="hljs-title">ImapGeneration</span>)
<a id="L699"></a><span class="ln"> 699</span>      { <span class="hljs-title">LiveTestState</span>.empty <span class="hljs-keyword">with</span>
<a id="L700"></a><span class="ln"> 700</span>          <span class="hljs-title">TestCoverageBitmaps</span> <span class="hljs-symbol">=</span> coverageBitmaps
<a id="L701"></a><span class="ln"> 701</span>          <span class="hljs-title">LastResults</span> <span class="hljs-symbol">=</span> lastResults
<a id="L702"></a><span class="ln"> 702</span>          <span class="hljs-title">LastGeneration</span> <span class="hljs-symbol">=</span> gen
<a id="L703"></a><span class="ln"> 703</span>          <span class="hljs-title">FlakyHistory</span> <span class="hljs-symbol">=</span> flakyHistoryOf data.<span class="hljs-title">FlakyEntries</span>
<a id="L704"></a><span class="ln"> 704</span>          <span class="hljs-title">Quarantined</span> <span class="hljs-symbol">=</span>
<a id="L705"></a><span class="ln"> 705</span>            data.<span class="hljs-title">QuarantineEntries</span>
<a id="L706"></a><span class="ln"> 706</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L707"></a><span class="ln"> 707</span>              <span class="hljs-title">TestId</span>.<span class="hljs-title">TestId</span> e.<span class="hljs-title">TestId</span>, <span class="hljs-title">EnvironmentalFlaky</span> (int e.<span class="hljs-title">FlipCount</span>, <span class="hljs-title">DateTimeOffset</span>.<span class="hljs-title">FromUnixTimeMilliseconds</span> e.<span class="hljs-title">DetectedAtMs</span>))
<a id="L708"></a><span class="ln"> 708</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofList }
<a id="L709"></a><span class="ln"> 709</span>  
<a id="L710"></a><span class="ln"> 710</span>  
<a id="L711"></a><span class="ln"> 711</span>  <span class="hljs-comment">/// File I/O for .sagetc binary cache files.</span>
<a id="L712"></a><span class="ln"> 712</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">TestCacheFile</span> <span class="hljs-symbol">=</span>
<a id="L713"></a><span class="ln"> 713</span>    <span class="hljs-keyword">open</span> <span class="hljs-title">TestCacheTypes</span>
<a id="L714"></a><span class="ln"> 714</span>  
<a id="L715"></a><span class="ln"> 715</span>    <span class="hljs-comment">/// Get the cache directory, creating it if needed.</span>
<a id="L716"></a><span class="ln"> 716</span>    <span class="hljs-keyword">let</span> cacheDir (sageFsDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L717"></a><span class="ln"> 717</span>      <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> <span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(sageFsDir, <span class="hljs-string">&quot;cache&quot;</span>)
<a id="L718"></a><span class="ln"> 718</span>      <span class="hljs-title">IO</span>.<span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span>(dir) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L719"></a><span class="ln"> 719</span>      dir
<a id="L720"></a><span class="ln"> 720</span>  
<a id="L721"></a><span class="ln"> 721</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> cachePath sageFsDir (projectHash<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L722"></a><span class="ln"> 722</span>      <span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(cacheDir sageFsDir, sprintf <span class="hljs-string">&quot;%s.sagetc&quot;</span> projectHash)
<a id="L723"></a><span class="ln"> 723</span>  
<a id="L724"></a><span class="ln"> 724</span>    <span class="hljs-comment">/// Save StcData to a .sagetc file with atomic write.</span>
<a id="L725"></a><span class="ln"> 725</span>    <span class="hljs-keyword">let</span> save (sageFsDir<span class="hljs-symbol">:</span> string) (projectHash<span class="hljs-symbol">:</span> string) (data<span class="hljs-symbol">:</span> <span class="hljs-title">StcData</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L726"></a><span class="ln"> 726</span>      <span class="hljs-keyword">try</span>
<a id="L727"></a><span class="ln"> 727</span>        <span class="hljs-keyword">let</span> path <span class="hljs-symbol">=</span> cachePath sageFsDir projectHash
<a id="L728"></a><span class="ln"> 728</span>        <span class="hljs-keyword">let</span> tmpPath <span class="hljs-symbol">=</span> path <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.tmp&quot;</span>
<a id="L729"></a><span class="ln"> 729</span>        <span class="hljs-keyword">let</span> bytes <span class="hljs-symbol">=</span> <span class="hljs-title">TestCacheWriter</span>.write data
<a id="L730"></a><span class="ln"> 730</span>        <span class="hljs-title">IO</span>.<span class="hljs-title">File</span>.<span class="hljs-title">WriteAllBytes</span>(tmpPath, bytes)
<a id="L731"></a><span class="ln"> 731</span>        <span class="hljs-title">IO</span>.<span class="hljs-title">File</span>.<span class="hljs-title">Move</span>(tmpPath, path, overwrite <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>)
<a id="L732"></a><span class="ln"> 732</span>        <span class="hljs-title">Ok</span> path
<a id="L733"></a><span class="ln"> 733</span>      <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L734"></a><span class="ln"> 734</span>        <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;Failed to save test cache: %s&quot;</span> ex.<span class="hljs-title">Message</span>)
<a id="L735"></a><span class="ln"> 735</span>  
<a id="L736"></a><span class="ln"> 736</span>    <span class="hljs-comment">/// Load StcData from a .sagetc file.</span>
<a id="L737"></a><span class="ln"> 737</span>    <span class="hljs-keyword">let</span> load (sageFsDir<span class="hljs-symbol">:</span> string) (projectHash<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">StcData</span>, string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L738"></a><span class="ln"> 738</span>      <span class="hljs-keyword">let</span> path <span class="hljs-symbol">=</span> cachePath sageFsDir projectHash
<a id="L739"></a><span class="ln"> 739</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">IO</span>.<span class="hljs-title">File</span>.<span class="hljs-title">Exists</span>(path) <span class="hljs-keyword">with</span>
<a id="L740"></a><span class="ln"> 740</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-string">&quot;No cache file found&quot;</span>
<a id="L741"></a><span class="ln"> 741</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L742"></a><span class="ln"> 742</span>        <span class="hljs-keyword">try</span>
<a id="L743"></a><span class="ln"> 743</span>          <span class="hljs-keyword">let</span> bytes <span class="hljs-symbol">=</span> <span class="hljs-title">IO</span>.<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllBytes</span>(path)
<a id="L744"></a><span class="ln"> 744</span>          <span class="hljs-title">TestCacheReader</span>.read bytes
<a id="L745"></a><span class="ln"> 745</span>        <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L746"></a><span class="ln"> 746</span>          <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;Failed to read test cache: %s&quot;</span> ex.<span class="hljs-title">Message</span>)
<a id="L747"></a><span class="ln"> 747</span>  
<a id="L748"></a><span class="ln"> 748</span>    <span class="hljs-comment">/// Remove orphaned .sagetc.tmp files left by interrupted writes.</span>
<a id="L749"></a><span class="ln"> 749</span>    <span class="hljs-keyword">let</span> cleanupOrphanedTmpFiles (sageFsDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L750"></a><span class="ln"> 750</span>      <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> <span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(sageFsDir, <span class="hljs-string">&quot;cache&quot;</span>)
<a id="L751"></a><span class="ln"> 751</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">IO</span>.<span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span>(dir) <span class="hljs-keyword">with</span>
<a id="L752"></a><span class="ln"> 752</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span>
<a id="L753"></a><span class="ln"> 753</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L754"></a><span class="ln"> 754</span>        <span class="hljs-keyword">let</span> tmpFiles <span class="hljs-symbol">=</span> <span class="hljs-title">IO</span>.<span class="hljs-title">Directory</span>.<span class="hljs-title">GetFiles</span>(dir, <span class="hljs-string">&quot;*.sagetc.tmp&quot;</span>)
<a id="L755"></a><span class="ln"> 755</span>        tmpFiles <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.iter (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">try</span> <span class="hljs-title">IO</span>.<span class="hljs-title">File</span>.<span class="hljs-title">Delete</span>(f) <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ())
<a id="L756"></a><span class="ln"> 756</span>        tmpFiles.<span class="hljs-title">Length</span>
<a id="L757"></a><span class="ln"> 757</span>  
</pre></body></html>