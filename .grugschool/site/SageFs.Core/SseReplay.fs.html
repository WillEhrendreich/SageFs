<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/SseReplay.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/SseReplay.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// Names one frame on one run of the daemon: `&lt;epoch&gt;:&lt;seq&gt;`. The epoch changes every time the</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// daemon starts, because seqs start again at 1 then. Without it, a client holding `7` from the</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// last run would be told &quot;you have missed nothing&quot; by a daemon that is on its third frame.</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">EventId</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Epoch</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">Seq</span><span class="hljs-symbol">:</span> int64 }
<a id="L7"></a><span class="ln">   7</span>  
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// Why a `Last-Event-ID` header could not be read as an id.</span>
<a id="L9"></a><span class="ln">   9</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">EventIdRefusal</span> <span class="hljs-symbol">=</span>
<a id="L11"></a><span class="ln">  11</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Blank</span>
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-comment">/// Not `&lt;epoch&gt;:&lt;seq&gt;` with an epoch and a seq of 1 or more. Carries the raw text.</span>
<a id="L13"></a><span class="ln">  13</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotEpochColonSeq</span> <span class="hljs-keyword">of</span> raw<span class="hljs-symbol">:</span> string
<a id="L14"></a><span class="ln">  14</span>  
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">EventId</span> <span class="hljs-symbol">=</span>
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-keyword">let</span> toWire (id<span class="hljs-symbol">:</span> <span class="hljs-title">EventId</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;%s:%d&quot;</span> id.<span class="hljs-title">Epoch</span> id.<span class="hljs-title">Seq</span>
<a id="L17"></a><span class="ln">  17</span>  
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-comment">/// A frame with an id and no event: a client that reads it moves its last id and dispatches</span>
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-comment">/// nothing. The daemon writes one after a snapshot or a replay, so a client that is current</span>
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-comment">/// through seq N says so, whether or not a frame it may see had that number.</span>
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-keyword">let</span> toIdOnlyFrame (id<span class="hljs-symbol">:</span> <span class="hljs-title">EventId</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;id: %s\n\n&quot;</span> (toWire id)
<a id="L22"></a><span class="ln">  22</span>  
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-comment">/// The seq is whatever follows the LAST colon, so an epoch may contain colons itself.</span>
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-comment">/// Seqs start at 1, so `0` and negatives are refused: a client that has seen nothing sends no header.</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-keyword">let</span> tryParse (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">EventId</span>, <span class="hljs-title">EventIdRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> raw <span class="hljs-keyword">with</span>
<a id="L27"></a><span class="ln">  27</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> <span class="hljs-title">EventIdRefusal</span>.<span class="hljs-title">Blank</span>
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L29"></a><span class="ln">  29</span>        <span class="hljs-keyword">match</span> raw.<span class="hljs-title">LastIndexOf</span> &#39;<span class="hljs-symbol">:</span>&#39; <span class="hljs-keyword">with</span>
<a id="L30"></a><span class="ln">  30</span>        <span class="hljs-symbol">|</span> at <span class="hljs-keyword">when</span> at <span class="hljs-symbol">&lt;=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">||</span> at <span class="hljs-symbol">=</span> raw.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">EventIdRefusal</span>.<span class="hljs-title">NotEpochColonSeq</span> raw)
<a id="L31"></a><span class="ln">  31</span>        <span class="hljs-symbol">|</span> at <span class="hljs-symbol">-&gt;</span>
<a id="L32"></a><span class="ln">  32</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">Int64</span>.<span class="hljs-title">TryParse</span>(raw.<span class="hljs-title">Substring</span>(at <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>)) <span class="hljs-keyword">with</span>
<a id="L33"></a><span class="ln">  33</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, seq <span class="hljs-keyword">when</span> seq <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">1L</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> { <span class="hljs-title">Epoch</span> <span class="hljs-symbol">=</span> raw.<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, at); <span class="hljs-title">Seq</span> <span class="hljs-symbol">=</span> seq }
<a id="L34"></a><span class="ln">  34</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">EventIdRefusal</span>.<span class="hljs-title">NotEpochColonSeq</span> raw)
<a id="L35"></a><span class="ln">  35</span>  
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">/// A frame the buffer kept, with the id it was sent under and its size on the wire.</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Replayable</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Id</span><span class="hljs-symbol">:</span> <span class="hljs-title">EventId</span>; <span class="hljs-title">Frame</span><span class="hljs-symbol">:</span> <span class="hljs-title">SseFrame</span>; <span class="hljs-title">Bytes</span><span class="hljs-symbol">:</span> int }
<a id="L38"></a><span class="ln">  38</span>  
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Replayable</span> <span class="hljs-symbol">=</span>
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-comment">/// The text of each frame the log has handed out, built by the first connection that writes it. A frame is a</span>
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-comment">/// megabyte at times and every connection writes it, so one copy is shared. Keyed by the record&#39;s identity</span>
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-comment">/// (a copy of it under another id is another key) and held only as long as the record is.</span>
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-keyword">let</span> texts <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Runtime</span>.<span class="hljs-title">CompilerServices</span>.<span class="hljs-title">ConditionalWeakTable</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Replayable</span>, string<span class="hljs-symbol">&gt;</span>()
<a id="L44"></a><span class="ln">  44</span>  
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-keyword">let</span> build <span class="hljs-symbol">=</span>
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-title">System</span>.<span class="hljs-title">Runtime</span>.<span class="hljs-title">CompilerServices</span>.<span class="hljs-title">ConditionalWeakTable</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Replayable</span>, string<span class="hljs-symbol">&gt;</span>.<span class="hljs-title">CreateValueCallback</span>(<span class="hljs-keyword">fun</span> item <span class="hljs-symbol">-&gt;</span>
<a id="L47"></a><span class="ln">  47</span>        <span class="hljs-title">System</span>.<span class="hljs-title">String</span>.<span class="hljs-title">Concat</span>(<span class="hljs-string">&quot;id: &quot;</span>, <span class="hljs-title">EventId</span>.toWire item.<span class="hljs-title">Id</span>, <span class="hljs-string">&quot;\n&quot;</span>, item.<span class="hljs-title">Frame</span>.<span class="hljs-title">Wire</span>))
<a id="L48"></a><span class="ln">  48</span>  
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-comment">/// The frame as a client reads it: its id on the line before its own text, which the</span>
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-comment">/// EventSource format allows in any order and which leaves the frame&#39;s text whole. The same string for</span>
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-comment">/// every connection that writes this frame.</span>
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-keyword">let</span> toWire (item<span class="hljs-symbol">:</span> <span class="hljs-title">Replayable</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> texts.<span class="hljs-title">GetValue</span>(item, build)
<a id="L53"></a><span class="ln">  53</span>  
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-comment">/// How far the daemon&#39;s numbering has got, and the id to name it by.</span>
<a id="L55"></a><span class="ln">  55</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L56"></a><span class="ln">  56</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">LogPosition</span> <span class="hljs-symbol">=</span>
<a id="L57"></a><span class="ln">  57</span>    <span class="hljs-comment">/// No frame has been published on this run yet, so there is no id to name.</span>
<a id="L58"></a><span class="ln">  58</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Empty</span>
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-comment">/// The newest id issued.</span>
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">At</span> <span class="hljs-keyword">of</span> <span class="hljs-title">EventId</span>
<a id="L61"></a><span class="ln">  61</span>  
<a id="L62"></a><span class="ln">  62</span>  <span class="hljs-comment">/// How much history to keep. Both bounds apply: a frame can be a megabyte, so a count alone</span>
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-comment">/// would let a hundred of them hold a hundred megabytes.</span>
<a id="L64"></a><span class="ln">  64</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ReplayLimits</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">MaxFrames</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">MaxBytes</span><span class="hljs-symbol">:</span> int }
<a id="L65"></a><span class="ln">  65</span>  
<a id="L66"></a><span class="ln">  66</span>  <span class="hljs-comment">/// What a reconnecting client missed, as a pure function of what was recorded. The daemon</span>
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-comment">/// records every frame it sends, in the order it sends them; a client that comes back says the</span>
<a id="L68"></a><span class="ln">  68</span>  <span class="hljs-comment">/// last id it saw, and `catchUp` answers with the frames after it or with the reason it cannot.</span>
<a id="L69"></a><span class="ln">  69</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SseReplay</span> <span class="hljs-symbol">=</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Buffer</span> <span class="hljs-symbol">=</span>
<a id="L71"></a><span class="ln">  71</span>      { <span class="hljs-title">Epoch</span><span class="hljs-symbol">:</span> string
<a id="L72"></a><span class="ln">  72</span>        <span class="hljs-title">Limits</span><span class="hljs-symbol">:</span> <span class="hljs-title">ReplayLimits</span>
<a id="L73"></a><span class="ln">  73</span>        <span class="hljs-comment">/// Keyed by seq, so the oldest is first.</span>
<a id="L74"></a><span class="ln">  74</span>        <span class="hljs-title">Frames</span><span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>int64, <span class="hljs-title">Replayable</span><span class="hljs-symbol">&gt;</span>
<a id="L75"></a><span class="ln">  75</span>        <span class="hljs-comment">/// How many frames are kept. `Map.count` walks the whole tree, and `trim` asks on every record and</span>
<a id="L76"></a><span class="ln">  76</span>        <span class="hljs-comment">/// every eviction step while the log&#39;s lock is held.</span>
<a id="L77"></a><span class="ln">  77</span>        <span class="hljs-title">Count</span><span class="hljs-symbol">:</span> int
<a id="L78"></a><span class="ln">  78</span>        <span class="hljs-title">Bytes</span><span class="hljs-symbol">:</span> int
<a id="L79"></a><span class="ln">  79</span>        <span class="hljs-comment">/// The newest seq ever issued, kept or not.</span>
<a id="L80"></a><span class="ln">  80</span>        <span class="hljs-title">Latest</span><span class="hljs-symbol">:</span> int64 }
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ResyncReason</span> <span class="hljs-symbol">=</span>
<a id="L84"></a><span class="ln">  84</span>      <span class="hljs-comment">/// The request carried no `Last-Event-ID`.</span>
<a id="L85"></a><span class="ln">  85</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FirstConnection</span>
<a id="L86"></a><span class="ln">  86</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">IdUnreadable</span> <span class="hljs-keyword">of</span> <span class="hljs-title">EventIdRefusal</span>
<a id="L87"></a><span class="ln">  87</span>      <span class="hljs-comment">/// The id is from an earlier run of the daemon.</span>
<a id="L88"></a><span class="ln">  88</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonRestarted</span> <span class="hljs-keyword">of</span> theirs<span class="hljs-symbol">:</span> string
<a id="L89"></a><span class="ln">  89</span>      <span class="hljs-comment">/// The frame after their id has been dropped to stay inside the limits.</span>
<a id="L90"></a><span class="ln">  90</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Evicted</span> <span class="hljs-keyword">of</span> wanted<span class="hljs-symbol">:</span> int64 <span class="hljs-symbol">*</span> firstAvailable<span class="hljs-symbol">:</span> int64
<a id="L91"></a><span class="ln">  91</span>      <span class="hljs-comment">/// A seq this run has not issued yet.</span>
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AheadOfThisRun</span> <span class="hljs-keyword">of</span> theirs<span class="hljs-symbol">:</span> int64 <span class="hljs-symbol">*</span> latest<span class="hljs-symbol">:</span> int64
<a id="L93"></a><span class="ln">  93</span>  
<a id="L94"></a><span class="ln">  94</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">CatchUp</span> <span class="hljs-symbol">=</span>
<a id="L96"></a><span class="ln">  96</span>      <span class="hljs-comment">/// Everything after their id that this stream may see, oldest first. May be empty.</span>
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Replay</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Replayable</span> list
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-comment">/// Replay cannot be trusted, so send the snapshots the daemon has always sent on connect.</span>
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Resync</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ResyncReason</span>
<a id="L100"></a><span class="ln"> 100</span>  
<a id="L101"></a><span class="ln"> 101</span>    <span class="hljs-keyword">let</span> create (epoch<span class="hljs-symbol">:</span> string) (limits<span class="hljs-symbol">:</span> <span class="hljs-title">ReplayLimits</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Buffer</span> <span class="hljs-symbol">=</span>
<a id="L102"></a><span class="ln"> 102</span>      { <span class="hljs-title">Epoch</span> <span class="hljs-symbol">=</span> epoch; <span class="hljs-title">Limits</span> <span class="hljs-symbol">=</span> limits; <span class="hljs-title">Frames</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.empty; <span class="hljs-title">Count</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">Bytes</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">Latest</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0L</span> }
<a id="L103"></a><span class="ln"> 103</span>  
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> trim (buffer<span class="hljs-symbol">:</span> <span class="hljs-title">Buffer</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Buffer</span> <span class="hljs-symbol">=</span>
<a id="L105"></a><span class="ln"> 105</span>      <span class="hljs-keyword">let</span> over <span class="hljs-symbol">=</span> buffer.<span class="hljs-title">Count</span> <span class="hljs-symbol">&gt;</span> buffer.<span class="hljs-title">Limits</span>.<span class="hljs-title">MaxFrames</span> <span class="hljs-symbol">||</span> buffer.<span class="hljs-title">Bytes</span> <span class="hljs-symbol">&gt;</span> buffer.<span class="hljs-title">Limits</span>.<span class="hljs-title">MaxBytes</span>
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-keyword">match</span> over, <span class="hljs-title">Seq</span>.tryHead buffer.<span class="hljs-title">Frames</span> <span class="hljs-keyword">with</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, <span class="hljs-title">Some</span> oldest <span class="hljs-symbol">-&gt;</span>
<a id="L108"></a><span class="ln"> 108</span>        trim
<a id="L109"></a><span class="ln"> 109</span>          { buffer <span class="hljs-keyword">with</span>
<a id="L110"></a><span class="ln"> 110</span>              <span class="hljs-title">Frames</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.remove oldest.<span class="hljs-title">Key</span> buffer.<span class="hljs-title">Frames</span>
<a id="L111"></a><span class="ln"> 111</span>              <span class="hljs-title">Count</span> <span class="hljs-symbol">=</span> buffer.<span class="hljs-title">Count</span> <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>
<a id="L112"></a><span class="ln"> 112</span>              <span class="hljs-title">Bytes</span> <span class="hljs-symbol">=</span> buffer.<span class="hljs-title">Bytes</span> <span class="hljs-symbol">-</span> oldest.<span class="hljs-title">Value</span>.<span class="hljs-title">Bytes</span> }
<a id="L113"></a><span class="ln"> 113</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> buffer
<a id="L114"></a><span class="ln"> 114</span>  
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-comment">/// Spends the next seq on this frame and keeps it if the limits allow. A frame bigger than</span>
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-comment">/// the byte bound evicts itself, and its seq stays spent so a client that saw it is not lied to.</span>
<a id="L117"></a><span class="ln"> 117</span>    <span class="hljs-comment">///</span>
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-comment">/// `bytes` is the frame&#39;s size on the wire, measured by the caller: counting it walks the whole text, and a caller</span>
<a id="L119"></a><span class="ln"> 119</span>    <span class="hljs-comment">/// that holds a lock while it records measures before it takes the lock.</span>
<a id="L120"></a><span class="ln"> 120</span>    <span class="hljs-keyword">let</span> recordSized (bytes<span class="hljs-symbol">:</span> int) (frame<span class="hljs-symbol">:</span> <span class="hljs-title">SseFrame</span>) (buffer<span class="hljs-symbol">:</span> <span class="hljs-title">Buffer</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Replayable</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Buffer</span> <span class="hljs-symbol">=</span>
<a id="L121"></a><span class="ln"> 121</span>      <span class="hljs-keyword">let</span> seq <span class="hljs-symbol">=</span> buffer.<span class="hljs-title">Latest</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span>
<a id="L122"></a><span class="ln"> 122</span>      <span class="hljs-keyword">let</span> item <span class="hljs-symbol">=</span>
<a id="L123"></a><span class="ln"> 123</span>        { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Epoch</span> <span class="hljs-symbol">=</span> buffer.<span class="hljs-title">Epoch</span>; <span class="hljs-title">Seq</span> <span class="hljs-symbol">=</span> seq }
<a id="L124"></a><span class="ln"> 124</span>          <span class="hljs-title">Frame</span> <span class="hljs-symbol">=</span> frame
<a id="L125"></a><span class="ln"> 125</span>          <span class="hljs-title">Bytes</span> <span class="hljs-symbol">=</span> bytes }
<a id="L126"></a><span class="ln"> 126</span>      item,
<a id="L127"></a><span class="ln"> 127</span>      trim
<a id="L128"></a><span class="ln"> 128</span>        { buffer <span class="hljs-keyword">with</span>
<a id="L129"></a><span class="ln"> 129</span>            <span class="hljs-title">Frames</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add seq item buffer.<span class="hljs-title">Frames</span>
<a id="L130"></a><span class="ln"> 130</span>            <span class="hljs-title">Count</span> <span class="hljs-symbol">=</span> buffer.<span class="hljs-title">Count</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L131"></a><span class="ln"> 131</span>            <span class="hljs-title">Bytes</span> <span class="hljs-symbol">=</span> buffer.<span class="hljs-title">Bytes</span> <span class="hljs-symbol">+</span> item.<span class="hljs-title">Bytes</span>
<a id="L132"></a><span class="ln"> 132</span>            <span class="hljs-title">Latest</span> <span class="hljs-symbol">=</span> seq }
<a id="L133"></a><span class="ln"> 133</span>  
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-keyword">let</span> record (frame<span class="hljs-symbol">:</span> <span class="hljs-title">SseFrame</span>) (buffer<span class="hljs-symbol">:</span> <span class="hljs-title">Buffer</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Replayable</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Buffer</span> <span class="hljs-symbol">=</span>
<a id="L135"></a><span class="ln"> 135</span>      recordSized (<span class="hljs-title">SseFrame</span>.wireBytes frame) frame buffer
<a id="L136"></a><span class="ln"> 136</span>  
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-comment">/// The newest id issued, or `Empty` before the first frame.</span>
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-keyword">let</span> position (buffer<span class="hljs-symbol">:</span> <span class="hljs-title">Buffer</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">LogPosition</span> <span class="hljs-symbol">=</span>
<a id="L139"></a><span class="ln"> 139</span>      <span class="hljs-keyword">match</span> buffer.<span class="hljs-title">Latest</span> <span class="hljs-keyword">with</span>
<a id="L140"></a><span class="ln"> 140</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0L</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LogPosition</span>.<span class="hljs-title">Empty</span>
<a id="L141"></a><span class="ln"> 141</span>      <span class="hljs-symbol">|</span> latest <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LogPosition</span>.<span class="hljs-title">At</span> { <span class="hljs-title">Epoch</span> <span class="hljs-symbol">=</span> buffer.<span class="hljs-title">Epoch</span>; <span class="hljs-title">Seq</span> <span class="hljs-symbol">=</span> latest }
<a id="L142"></a><span class="ln"> 142</span>  
<a id="L143"></a><span class="ln"> 143</span>    <span class="hljs-comment">/// The oldest seq still held, or the next one to be issued when nothing is.</span>
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-keyword">let</span> firstAvailable (buffer<span class="hljs-symbol">:</span> <span class="hljs-title">Buffer</span>) <span class="hljs-symbol">:</span> int64 <span class="hljs-symbol">=</span>
<a id="L145"></a><span class="ln"> 145</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Seq</span>.tryHead buffer.<span class="hljs-title">Frames</span> <span class="hljs-keyword">with</span>
<a id="L146"></a><span class="ln"> 146</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> oldest <span class="hljs-symbol">-&gt;</span> oldest.<span class="hljs-title">Key</span>
<a id="L147"></a><span class="ln"> 147</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> buffer.<span class="hljs-title">Latest</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span>
<a id="L148"></a><span class="ln"> 148</span>  
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-keyword">let</span> catchUp (stream<span class="hljs-symbol">:</span> <span class="hljs-title">StreamScope</span>) (lastEventId<span class="hljs-symbol">:</span> string option) (buffer<span class="hljs-symbol">:</span> <span class="hljs-title">Buffer</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">CatchUp</span> <span class="hljs-symbol">=</span>
<a id="L150"></a><span class="ln"> 150</span>      <span class="hljs-keyword">match</span> lastEventId <span class="hljs-keyword">with</span>
<a id="L151"></a><span class="ln"> 151</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CatchUp</span>.<span class="hljs-title">Resync</span> <span class="hljs-title">ResyncReason</span>.<span class="hljs-title">FirstConnection</span>
<a id="L152"></a><span class="ln"> 152</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> raw <span class="hljs-symbol">-&gt;</span>
<a id="L153"></a><span class="ln"> 153</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">EventId</span>.tryParse raw <span class="hljs-keyword">with</span>
<a id="L154"></a><span class="ln"> 154</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> refusal <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CatchUp</span>.<span class="hljs-title">Resync</span> (<span class="hljs-title">ResyncReason</span>.<span class="hljs-title">IdUnreadable</span> refusal)
<a id="L155"></a><span class="ln"> 155</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> theirs <span class="hljs-keyword">when</span> theirs.<span class="hljs-title">Epoch</span> <span class="hljs-symbol">&lt;&gt;</span> buffer.<span class="hljs-title">Epoch</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CatchUp</span>.<span class="hljs-title">Resync</span> (<span class="hljs-title">ResyncReason</span>.<span class="hljs-title">DaemonRestarted</span> theirs.<span class="hljs-title">Epoch</span>)
<a id="L156"></a><span class="ln"> 156</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> theirs <span class="hljs-keyword">when</span> theirs.<span class="hljs-title">Seq</span> <span class="hljs-symbol">&gt;</span> buffer.<span class="hljs-title">Latest</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CatchUp</span>.<span class="hljs-title">Resync</span> (<span class="hljs-title">ResyncReason</span>.<span class="hljs-title">AheadOfThisRun</span> (theirs.<span class="hljs-title">Seq</span>, buffer.<span class="hljs-title">Latest</span>))
<a id="L157"></a><span class="ln"> 157</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> theirs <span class="hljs-symbol">-&gt;</span>
<a id="L158"></a><span class="ln"> 158</span>          <span class="hljs-keyword">let</span> wanted <span class="hljs-symbol">=</span> theirs.<span class="hljs-title">Seq</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span>
<a id="L159"></a><span class="ln"> 159</span>          <span class="hljs-keyword">let</span> first <span class="hljs-symbol">=</span> firstAvailable buffer
<a id="L160"></a><span class="ln"> 160</span>          <span class="hljs-keyword">match</span> wanted <span class="hljs-symbol">&lt;</span> first <span class="hljs-keyword">with</span>
<a id="L161"></a><span class="ln"> 161</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">CatchUp</span>.<span class="hljs-title">Resync</span> (<span class="hljs-title">ResyncReason</span>.<span class="hljs-title">Evicted</span> (wanted, first))
<a id="L162"></a><span class="ln"> 162</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L163"></a><span class="ln"> 163</span>            <span class="hljs-title">CatchUp</span>.<span class="hljs-title">Replay</span>
<a id="L164"></a><span class="ln"> 164</span>              [ <span class="hljs-keyword">for</span> entry <span class="hljs-keyword">in</span> buffer.<span class="hljs-title">Frames</span> <span class="hljs-keyword">do</span>
<a id="L165"></a><span class="ln"> 165</span>                  <span class="hljs-keyword">if</span> entry.<span class="hljs-title">Key</span> <span class="hljs-symbol">&gt;=</span> wanted <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">SseFrame</span>.visibleTo stream entry.<span class="hljs-title">Value</span>.<span class="hljs-title">Frame</span> <span class="hljs-keyword">then</span>
<a id="L166"></a><span class="ln"> 166</span>                    <span class="hljs-keyword">yield</span> entry.<span class="hljs-title">Value</span> ]
<a id="L167"></a><span class="ln"> 167</span>  
</pre></body></html>