<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/Features/Tweak/NudgeIo.fs</title>
<link rel="stylesheet" href="../../../grug.css">
<link rel="stylesheet" href="../../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../../index.html">back to the school</a></p>
<h1>SageFs.Core/Features/Tweak/NudgeIo.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// How a nudge touches the disk, and nothing else. Every file operation the door</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// makes goes through `FileSteps`, a record of primitive steps, so the real</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// protocol (temp file, then rename; journal record, then fsync) is code that a</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// deterministic simulation can run against an in-memory disk that crashes</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// between any two steps. Production fills the steps with System.IO</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// (`NudgeFs.steps`); the simulation fills them with a fake that tears writes.</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">///</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// Two rules shape this file:</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">///  * The source file is only ever replaced by a RENAME, so a crash or a failed</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">///    write leaves the file byte-identical to what it was, never half written.</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">///  * The journal is append-only and every record carries a CRC, so a crash</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">///    mid-append leaves a torn tail that the next load detects and removes. A</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">///    torn tail is never read as an event.</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">Tweak</span>.<span class="hljs-title">NudgeIo</span>
<a id="L15"></a><span class="ln">  15</span>  
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">Tweak</span>.<span class="hljs-title">TweakAddress</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">Tweak</span>.<span class="hljs-title">TweakLog</span>
<a id="L20"></a><span class="ln">  20</span>  
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// Which step failed. A closed set, so a refusal can say &quot;the rename failed&quot;</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// without a string to parse.</span>
<a id="L23"></a><span class="ln">  23</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FileOperation</span> <span class="hljs-symbol">=</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Reading</span>
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Decoding</span>
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WritingTemp</span>
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Renaming</span>
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Appending</span>
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Discarding</span>
<a id="L31"></a><span class="ln">  31</span>  
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">/// A file step that did not work, with the path and the system&#39;s own words.</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FileFault</span> <span class="hljs-symbol">=</span>
<a id="L34"></a><span class="ln">  34</span>    { <span class="hljs-title">Operation</span><span class="hljs-symbol">:</span> <span class="hljs-title">FileOperation</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-title">Path</span><span class="hljs-symbol">:</span> string
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-title">Reason</span><span class="hljs-symbol">:</span> string }
<a id="L37"></a><span class="ln">  37</span>  
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// A fault in a sentence: the path, and the system&#39;s own words.</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-keyword">let</span> describeFault (fault<span class="hljs-symbol">:</span> <span class="hljs-title">FileFault</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;%s: %s&quot;</span> fault.<span class="hljs-title">Path</span> fault.<span class="hljs-title">Reason</span>
<a id="L40"></a><span class="ln">  40</span>  
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-comment">/// What is at a path. Ownership refuses a symbolic link (a rename over a link</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-comment">/// would replace the link, not the file it points at), and a missing journal is</span>
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">/// an empty one, not an error.</span>
<a id="L44"></a><span class="ln">  44</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FileKind</span> <span class="hljs-symbol">=</span>
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RegularFile</span>
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SymbolicLink</span>
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Missing</span>
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotAFile</span>
<a id="L50"></a><span class="ln">  50</span>  
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-comment">/// The primitive disk steps. `Append` is durable when it returns (fsync), and</span>
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-comment">/// `WriteTemp` leaves a durable temp file; `Rename` replaces atomically.</span>
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-comment">/// `Discard` removes a path and never throws: it is cleanup after a failure.</span>
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-comment">/// `MakeDirectory` makes a directory and the ones above it, and is not an error</span>
<a id="L55"></a><span class="ln">  55</span>  <span class="hljs-comment">/// when it is already there (the journal&#39;s folder, the first time).</span>
<a id="L56"></a><span class="ln">  56</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FileSteps</span> <span class="hljs-symbol">=</span>
<a id="L57"></a><span class="ln">  57</span>    { <span class="hljs-title">ReadBytes</span><span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>byte[], <span class="hljs-title">FileFault</span><span class="hljs-symbol">&gt;</span>
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-title">KindOf</span><span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FileKind</span>
<a id="L59"></a><span class="ln">  59</span>      <span class="hljs-title">MakeDirectory</span><span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">FileFault</span><span class="hljs-symbol">&gt;</span>
<a id="L60"></a><span class="ln">  60</span>      <span class="hljs-title">WriteTemp</span><span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> byte[] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">FileFault</span><span class="hljs-symbol">&gt;</span>
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-title">Rename</span><span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">FileFault</span><span class="hljs-symbol">&gt;</span>
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-title">Append</span><span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> byte[] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">FileFault</span><span class="hljs-symbol">&gt;</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-title">Discard</span><span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit }
<a id="L64"></a><span class="ln">  64</span>  
<a id="L65"></a><span class="ln">  65</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L66"></a><span class="ln">  66</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FileEncoding</span> <span class="hljs-symbol">=</span>
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Utf8</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Utf8WithBom</span>
<a id="L69"></a><span class="ln">  69</span>  
<a id="L70"></a><span class="ln">  70</span>  <span class="hljs-comment">/// A source file as the edit engine sees it: the text, plus the one thing the</span>
<a id="L71"></a><span class="ln">  71</span>  <span class="hljs-comment">/// text cannot carry, whether the bytes began with a UTF-8 byte-order mark.</span>
<a id="L72"></a><span class="ln">  72</span>  <span class="hljs-comment">/// Putting the mark back on write is what keeps &quot;the bytes outside the edited</span>
<a id="L73"></a><span class="ln">  73</span>  <span class="hljs-comment">/// range never change&quot; true for a file that has one.</span>
<a id="L74"></a><span class="ln">  74</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FileImage</span> <span class="hljs-symbol">=</span>
<a id="L75"></a><span class="ln">  75</span>    { <span class="hljs-title">Text</span><span class="hljs-symbol">:</span> string
<a id="L76"></a><span class="ln">  76</span>      <span class="hljs-title">Encoding</span><span class="hljs-symbol">:</span> <span class="hljs-title">FileEncoding</span> }
<a id="L77"></a><span class="ln">  77</span>  
<a id="L78"></a><span class="ln">  78</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L79"></a><span class="ln">  79</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">FileImage</span> <span class="hljs-symbol">=</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-keyword">let</span> byteOrderMark <span class="hljs-symbol">=</span> [<span class="hljs-symbol">|</span> <span class="hljs-number">0xEFuy</span>; <span class="hljs-number">0xBBuy</span>; <span class="hljs-number">0xBFuy</span> <span class="hljs-symbol">|</span>]
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-keyword">let</span> hasByteOrderMark (bytes<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L83"></a><span class="ln">  83</span>      bytes.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;=</span> byteOrderMark.<span class="hljs-title">Length</span> <span class="hljs-symbol">&amp;&amp;</span> bytes.[<span class="hljs-number">0</span>] <span class="hljs-symbol">=</span> byteOrderMark.[<span class="hljs-number">0</span>] <span class="hljs-symbol">&amp;&amp;</span> bytes.[<span class="hljs-number">1</span>] <span class="hljs-symbol">=</span> byteOrderMark.[<span class="hljs-number">1</span>] <span class="hljs-symbol">&amp;&amp;</span> bytes.[<span class="hljs-number">2</span>] <span class="hljs-symbol">=</span> byteOrderMark.[<span class="hljs-number">2</span>]
<a id="L84"></a><span class="ln">  84</span>  
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-comment">/// Strict UTF-8: bytes that are not valid UTF-8 are refused (`Decoding`), because</span>
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-comment">/// decoding them leniently would write replacement characters back over them.</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-keyword">let</span> decode (path<span class="hljs-symbol">:</span> string) (bytes<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">FileImage</span>, <span class="hljs-title">FileFault</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L88"></a><span class="ln">  88</span>      <span class="hljs-keyword">let</span> marked <span class="hljs-symbol">=</span> hasByteOrderMark bytes
<a id="L89"></a><span class="ln">  89</span>      <span class="hljs-keyword">let</span> body <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> marked <span class="hljs-keyword">then</span> bytes.[byteOrderMark.<span class="hljs-title">Length</span> ..] <span class="hljs-keyword">else</span> bytes
<a id="L90"></a><span class="ln">  90</span>      <span class="hljs-keyword">try</span>
<a id="L91"></a><span class="ln">  91</span>        <span class="hljs-keyword">let</span> text <span class="hljs-symbol">=</span> <span class="hljs-title">UTF8Encoding</span>(<span class="hljs-literal">false</span>, <span class="hljs-literal">true</span>).<span class="hljs-title">GetString</span> body
<a id="L92"></a><span class="ln">  92</span>        <span class="hljs-title">Ok</span> { <span class="hljs-title">Text</span> <span class="hljs-symbol">=</span> text; <span class="hljs-title">Encoding</span> <span class="hljs-symbol">=</span> (<span class="hljs-keyword">if</span> marked <span class="hljs-keyword">then</span> <span class="hljs-title">FileEncoding</span>.<span class="hljs-title">Utf8WithBom</span> <span class="hljs-keyword">else</span> <span class="hljs-title">FileEncoding</span>.<span class="hljs-title">Utf8</span>) }
<a id="L93"></a><span class="ln">  93</span>      <span class="hljs-keyword">with</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">DecoderFallbackException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L94"></a><span class="ln">  94</span>        <span class="hljs-title">Error</span> { <span class="hljs-title">Operation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">FileOperation</span>.<span class="hljs-title">Decoding</span>; <span class="hljs-title">Path</span> <span class="hljs-symbol">=</span> path; <span class="hljs-title">Reason</span> <span class="hljs-symbol">=</span> ex.<span class="hljs-title">Message</span> }
<a id="L95"></a><span class="ln">  95</span>  
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-comment">/// The exact bytes of an image. `encode (decode b) = b` for every valid UTF-8 `b`.</span>
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-keyword">let</span> encode (image<span class="hljs-symbol">:</span> <span class="hljs-title">FileImage</span>) <span class="hljs-symbol">:</span> byte[] <span class="hljs-symbol">=</span>
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-keyword">let</span> body <span class="hljs-symbol">=</span> <span class="hljs-title">UTF8Encoding</span>(<span class="hljs-literal">false</span>).<span class="hljs-title">GetBytes</span> image.<span class="hljs-title">Text</span>
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-keyword">match</span> image.<span class="hljs-title">Encoding</span> <span class="hljs-keyword">with</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FileEncoding</span>.<span class="hljs-title">Utf8WithBom</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Array</span>.append byteOrderMark body
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FileEncoding</span>.<span class="hljs-title">Utf8</span> <span class="hljs-symbol">-&gt;</span> body
<a id="L102"></a><span class="ln"> 102</span>  
<a id="L103"></a><span class="ln"> 103</span>  <span class="hljs-comment">/// Replace a file so that it is either wholly the old bytes or wholly the new.</span>
<a id="L104"></a><span class="ln"> 104</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L105"></a><span class="ln"> 105</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">AtomicWrite</span> <span class="hljs-symbol">=</span>
<a id="L106"></a><span class="ln"> 106</span>    <span class="hljs-comment">/// What a temp file&#39;s name ends in. It ends in `.tmp`, which the file watcher ignores.</span>
<a id="L107"></a><span class="ln"> 107</span>    <span class="hljs-keyword">let</span> tempSuffix <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;.sagefs-nudge.tmp&quot;</span>
<a id="L108"></a><span class="ln"> 108</span>  
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-comment">/// The temp file sits next to the target (a rename across directories is not</span>
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-comment">/// atomic) and ends in `.tmp`, which the file watcher ignores, so only the</span>
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-comment">/// rename is seen as the save.</span>
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-keyword">let</span> tempPathFor (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> path <span class="hljs-symbol">+</span> tempSuffix
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>    <span class="hljs-comment">/// Write the bytes to the temp file, then rename it over `path`. On any</span>
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-comment">/// failure the temp file is discarded and `path` is as it was.</span>
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-keyword">let</span> write (steps<span class="hljs-symbol">:</span> <span class="hljs-title">FileSteps</span>) (path<span class="hljs-symbol">:</span> string) (bytes<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">FileFault</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-keyword">let</span> temp <span class="hljs-symbol">=</span> tempPathFor path
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-keyword">match</span> steps.<span class="hljs-title">WriteTemp</span> temp bytes <span class="hljs-keyword">with</span>
<a id="L119"></a><span class="ln"> 119</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> fault <span class="hljs-symbol">-&gt;</span>
<a id="L120"></a><span class="ln"> 120</span>        steps.<span class="hljs-title">Discard</span> temp
<a id="L121"></a><span class="ln"> 121</span>        <span class="hljs-title">Error</span> fault
<a id="L122"></a><span class="ln"> 122</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>() <span class="hljs-symbol">-&gt;</span>
<a id="L123"></a><span class="ln"> 123</span>        <span class="hljs-keyword">match</span> steps.<span class="hljs-title">Rename</span> temp path <span class="hljs-keyword">with</span>
<a id="L124"></a><span class="ln"> 124</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> fault <span class="hljs-symbol">-&gt;</span>
<a id="L125"></a><span class="ln"> 125</span>          steps.<span class="hljs-title">Discard</span> temp
<a id="L126"></a><span class="ln"> 126</span>          <span class="hljs-title">Error</span> fault
<a id="L127"></a><span class="ln"> 127</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>() <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>()
<a id="L128"></a><span class="ln"> 128</span>  
<a id="L129"></a><span class="ln"> 129</span>    <span class="hljs-comment">/// TWIN: never wired into production. Writes straight to the target, which a</span>
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-comment">/// crash mid-write leaves torn. Kept so the simulation can show that its</span>
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-comment">/// &quot;the file is old or new, never partial&quot; invariant would catch it.</span>
<a id="L132"></a><span class="ln"> 132</span>    <span class="hljs-keyword">let</span> writeInPlaceTwin (steps<span class="hljs-symbol">:</span> <span class="hljs-title">FileSteps</span>) (path<span class="hljs-symbol">:</span> string) (bytes<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">FileFault</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L133"></a><span class="ln"> 133</span>      steps.<span class="hljs-title">WriteTemp</span> path bytes
<a id="L134"></a><span class="ln"> 134</span>  
<a id="L135"></a><span class="ln"> 135</span>  <span class="hljs-comment">/// Why a journal could not be used.</span>
<a id="L136"></a><span class="ln"> 136</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L137"></a><span class="ln"> 137</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">JournalFault</span> <span class="hljs-symbol">=</span>
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Io</span> <span class="hljs-keyword">of</span> <span class="hljs-title">FileFault</span>
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-comment">/// The header is not a fingerprint at all, so nothing in the file is trusted.</span>
<a id="L140"></a><span class="ln"> 140</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Unreadable</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L141"></a><span class="ln"> 141</span>    <span class="hljs-comment">/// Not a journal this build can trust for this file: another byte layout</span>
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-comment">/// (`LogGrade.Impossible`), or another fold version or target (`LogGrade.Risky`).</span>
<a id="L143"></a><span class="ln"> 143</span>    <span class="hljs-comment">/// It is never folded and never appended to. The door has no use for a caveat:</span>
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-comment">/// a write is only safe when the history it undoes from is the file&#39;s own.</span>
<a id="L145"></a><span class="ln"> 145</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Untrusted</span> <span class="hljs-keyword">of</span> grade<span class="hljs-symbol">:</span> <span class="hljs-title">LogGrade</span>
<a id="L146"></a><span class="ln"> 146</span>  
<a id="L147"></a><span class="ln"> 147</span>  <span class="hljs-comment">/// What loading the journal had to do before it could be trusted.</span>
<a id="L148"></a><span class="ln"> 148</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L149"></a><span class="ln"> 149</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">TailHealing</span> <span class="hljs-symbol">=</span>
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Intact</span>
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-comment">/// The last record was cut off by a crash. The file was rewritten without it.</span>
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TornTailRemoved</span>
<a id="L153"></a><span class="ln"> 153</span>  
<a id="L154"></a><span class="ln"> 154</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">LoadedJournal</span> <span class="hljs-symbol">=</span>
<a id="L155"></a><span class="ln"> 155</span>    { <span class="hljs-title">Log</span><span class="hljs-symbol">:</span> <span class="hljs-title">EventLog</span>
<a id="L156"></a><span class="ln"> 156</span>      <span class="hljs-title">Healing</span><span class="hljs-symbol">:</span> <span class="hljs-title">TailHealing</span> }
<a id="L157"></a><span class="ln"> 157</span>  
<a id="L158"></a><span class="ln"> 158</span>  <span class="hljs-comment">/// The per-file journal of what the door wrote: `TweakSaved` for each nudge,</span>
<a id="L159"></a><span class="ln"> 159</span>  <span class="hljs-comment">/// `RolledBack` for each undo and redo. Records are the engine&#39;s own</span>
<a id="L160"></a><span class="ln"> 160</span>  <span class="hljs-comment">/// (`TweakLogFormat`), so the same history the engine folds is what survives a</span>
<a id="L161"></a><span class="ln"> 161</span>  <span class="hljs-comment">/// restart.</span>
<a id="L162"></a><span class="ln"> 162</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L163"></a><span class="ln"> 163</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Journal</span> <span class="hljs-symbol">=</span>
<a id="L164"></a><span class="ln"> 164</span>    <span class="hljs-comment">/// The fingerprint a journal for `targetPath` carries. The target is the path</span>
<a id="L165"></a><span class="ln"> 165</span>    <span class="hljs-comment">/// of the source file, so a journal can never be folded against another file.</span>
<a id="L166"></a><span class="ln"> 166</span>    <span class="hljs-keyword">let</span> fingerprintFor (targetPath<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Fingerprint</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Fingerprint</span>.current (contentHash targetPath)
<a id="L167"></a><span class="ln"> 167</span>  
<a id="L168"></a><span class="ln"> 168</span>    <span class="hljs-keyword">let</span> notARegularFile (journalPath<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">JournalFault</span> <span class="hljs-symbol">=</span>
<a id="L169"></a><span class="ln"> 169</span>      <span class="hljs-title">JournalFault</span>.<span class="hljs-title">Io</span> { <span class="hljs-title">Operation</span> <span class="hljs-symbol">=</span> <span class="hljs-title">FileOperation</span>.<span class="hljs-title">Reading</span>; <span class="hljs-title">Path</span> <span class="hljs-symbol">=</span> journalPath; <span class="hljs-title">Reason</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;the journal path is not a regular file&quot;</span> }
<a id="L170"></a><span class="ln"> 170</span>  
<a id="L171"></a><span class="ln"> 171</span>    <span class="hljs-comment">/// The log an event list makes: ids keep counting past the newest one.</span>
<a id="L172"></a><span class="ln"> 172</span>    <span class="hljs-keyword">let</span> logOf (events<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">EventLog</span> <span class="hljs-symbol">=</span>
<a id="L173"></a><span class="ln"> 173</span>      { <span class="hljs-title">Events</span> <span class="hljs-symbol">=</span> events; <span class="hljs-title">NextId</span> <span class="hljs-symbol">=</span> (events <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold (<span class="hljs-keyword">fun</span> newest e <span class="hljs-symbol">-&gt;</span> max newest e.<span class="hljs-title">Id</span>) <span class="hljs-number">0</span>) <span class="hljs-symbol">+</span> <span class="hljs-number">1</span> }
<a id="L174"></a><span class="ln"> 174</span>  
<a id="L175"></a><span class="ln"> 175</span>    <span class="hljs-comment">/// Read the journal at `journalPath`. A missing file is an empty log. A torn</span>
<a id="L176"></a><span class="ln"> 176</span>    <span class="hljs-comment">/// tail is removed (the file is rewritten atomically without it) and reported.</span>
<a id="L177"></a><span class="ln"> 177</span>    <span class="hljs-keyword">let</span> load (steps<span class="hljs-symbol">:</span> <span class="hljs-title">FileSteps</span>) (targetPath<span class="hljs-symbol">:</span> string) (journalPath<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">LoadedJournal</span>, <span class="hljs-title">JournalFault</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L178"></a><span class="ln"> 178</span>      <span class="hljs-keyword">match</span> steps.<span class="hljs-title">KindOf</span> journalPath <span class="hljs-keyword">with</span>
<a id="L179"></a><span class="ln"> 179</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FileKind</span>.<span class="hljs-title">Missing</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> { <span class="hljs-title">Log</span> <span class="hljs-symbol">=</span> <span class="hljs-title">EventLog</span>.empty; <span class="hljs-title">Healing</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TailHealing</span>.<span class="hljs-title">Intact</span> }
<a id="L180"></a><span class="ln"> 180</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FileKind</span>.<span class="hljs-title">SymbolicLink</span>
<a id="L181"></a><span class="ln"> 181</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FileKind</span>.<span class="hljs-title">NotAFile</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(notARegularFile journalPath)
<a id="L182"></a><span class="ln"> 182</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FileKind</span>.<span class="hljs-title">RegularFile</span> <span class="hljs-symbol">-&gt;</span>
<a id="L183"></a><span class="ln"> 183</span>        <span class="hljs-keyword">match</span> steps.<span class="hljs-title">ReadBytes</span> journalPath <span class="hljs-keyword">with</span>
<a id="L184"></a><span class="ln"> 184</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> fault <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">JournalFault</span>.<span class="hljs-title">Io</span> fault)
<a id="L185"></a><span class="ln"> 185</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> bytes <span class="hljs-symbol">-&gt;</span>
<a id="L186"></a><span class="ln"> 186</span>          <span class="hljs-keyword">let</span> current <span class="hljs-symbol">=</span> fingerprintFor targetPath
<a id="L187"></a><span class="ln"> 187</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">TweakLogFormat</span>.decodeSegment current bytes <span class="hljs-keyword">with</span>
<a id="L188"></a><span class="ln"> 188</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> corrupt <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">JournalFault</span>.<span class="hljs-title">Unreadable</span> corrupt.<span class="hljs-title">CorruptionReason</span>)
<a id="L189"></a><span class="ln"> 189</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> decoded <span class="hljs-symbol">-&gt;</span>
<a id="L190"></a><span class="ln"> 190</span>            <span class="hljs-keyword">match</span> decoded.<span class="hljs-title">Grade</span> <span class="hljs-keyword">with</span>
<a id="L191"></a><span class="ln"> 191</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">LogGrade</span>.<span class="hljs-title">Fine</span> <span class="hljs-symbol">-&gt;</span>
<a id="L192"></a><span class="ln"> 192</span>              <span class="hljs-keyword">let</span> log <span class="hljs-symbol">=</span> logOf decoded.<span class="hljs-title">Events</span>
<a id="L193"></a><span class="ln"> 193</span>              <span class="hljs-keyword">match</span> decoded.<span class="hljs-title">TornTail</span> <span class="hljs-keyword">with</span>
<a id="L194"></a><span class="ln"> 194</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> { <span class="hljs-title">Log</span> <span class="hljs-symbol">=</span> log; <span class="hljs-title">Healing</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TailHealing</span>.<span class="hljs-title">Intact</span> }
<a id="L195"></a><span class="ln"> 195</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L196"></a><span class="ln"> 196</span>                <span class="hljs-keyword">match</span> <span class="hljs-title">AtomicWrite</span>.write steps journalPath (<span class="hljs-title">TweakLogFormat</span>.encodeSegment current decoded.<span class="hljs-title">Events</span>) <span class="hljs-keyword">with</span>
<a id="L197"></a><span class="ln"> 197</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>() <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> { <span class="hljs-title">Log</span> <span class="hljs-symbol">=</span> log; <span class="hljs-title">Healing</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TailHealing</span>.<span class="hljs-title">TornTailRemoved</span> }
<a id="L198"></a><span class="ln"> 198</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> fault <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">JournalFault</span>.<span class="hljs-title">Io</span> fault)
<a id="L199"></a><span class="ln"> 199</span>            <span class="hljs-symbol">|</span> grade <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">JournalFault</span>.<span class="hljs-title">Untrusted</span> grade)
<a id="L200"></a><span class="ln"> 200</span>  
<a id="L201"></a><span class="ln"> 201</span>    <span class="hljs-comment">/// The record&#39;s bytes, appended once the journal is known to be whole.</span>
<a id="L202"></a><span class="ln"> 202</span>    <span class="hljs-keyword">let</span> appendRecord (steps<span class="hljs-symbol">:</span> <span class="hljs-title">FileSteps</span>) (journalPath<span class="hljs-symbol">:</span> string) (event<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">JournalFault</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L203"></a><span class="ln"> 203</span>      steps.<span class="hljs-title">Append</span> journalPath (<span class="hljs-title">TweakLogFormat</span>.encodeStream [ event ]) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.mapError <span class="hljs-title">JournalFault</span>.<span class="hljs-title">Io</span>
<a id="L204"></a><span class="ln"> 204</span>  
<a id="L205"></a><span class="ln"> 205</span>    <span class="hljs-comment">/// Append one event, durably, creating the file with its header first when it</span>
<a id="L206"></a><span class="ln"> 206</span>    <span class="hljs-comment">/// is not there. When this returns Ok the record is on disk. An existing journal</span>
<a id="L207"></a><span class="ln"> 207</span>    <span class="hljs-comment">/// is loaded first, which checks it is this file&#39;s and heals a torn tail, so a</span>
<a id="L208"></a><span class="ln"> 208</span>    <span class="hljs-comment">/// record is never appended after bytes that cannot be read.</span>
<a id="L209"></a><span class="ln"> 209</span>    <span class="hljs-keyword">let</span> append (steps<span class="hljs-symbol">:</span> <span class="hljs-title">FileSteps</span>) (targetPath<span class="hljs-symbol">:</span> string) (journalPath<span class="hljs-symbol">:</span> string) (event<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">JournalFault</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L210"></a><span class="ln"> 210</span>      <span class="hljs-keyword">match</span> steps.<span class="hljs-title">KindOf</span> journalPath <span class="hljs-keyword">with</span>
<a id="L211"></a><span class="ln"> 211</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FileKind</span>.<span class="hljs-title">Missing</span> <span class="hljs-symbol">-&gt;</span>
<a id="L212"></a><span class="ln"> 212</span>        <span class="hljs-keyword">let</span> folderResult <span class="hljs-symbol">=</span>
<a id="L213"></a><span class="ln"> 213</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> journalPath <span class="hljs-keyword">with</span>
<a id="L214"></a><span class="ln"> 214</span>          <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span>
<a id="L215"></a><span class="ln"> 215</span>          <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>()
<a id="L216"></a><span class="ln"> 216</span>          <span class="hljs-symbol">|</span> folder <span class="hljs-symbol">-&gt;</span> steps.<span class="hljs-title">MakeDirectory</span> folder
<a id="L217"></a><span class="ln"> 217</span>        <span class="hljs-keyword">match</span> folderResult <span class="hljs-keyword">with</span>
<a id="L218"></a><span class="ln"> 218</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> fault <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">JournalFault</span>.<span class="hljs-title">Io</span> fault)
<a id="L219"></a><span class="ln"> 219</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>() <span class="hljs-symbol">-&gt;</span>
<a id="L220"></a><span class="ln"> 220</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">AtomicWrite</span>.write steps journalPath (<span class="hljs-title">TweakLogFormat</span>.encodeSegment (fingerprintFor targetPath) []) <span class="hljs-keyword">with</span>
<a id="L221"></a><span class="ln"> 221</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> fault <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">JournalFault</span>.<span class="hljs-title">Io</span> fault)
<a id="L222"></a><span class="ln"> 222</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>() <span class="hljs-symbol">-&gt;</span> appendRecord steps journalPath event
<a id="L223"></a><span class="ln"> 223</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L224"></a><span class="ln"> 224</span>        <span class="hljs-keyword">match</span> load steps targetPath journalPath <span class="hljs-keyword">with</span>
<a id="L225"></a><span class="ln"> 225</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> fault <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> fault
<a id="L226"></a><span class="ln"> 226</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> _ <span class="hljs-symbol">-&gt;</span> appendRecord steps journalPath event
<a id="L227"></a><span class="ln"> 227</span>  
</pre></body></html>