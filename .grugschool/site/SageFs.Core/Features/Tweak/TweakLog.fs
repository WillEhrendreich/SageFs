<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/Features/Tweak/TweakLog.fs</title>
<link rel="stylesheet" href="../../../grug.css">
<link rel="stylesheet" href="../../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../../index.html">back to the school</a></p>
<h1>SageFs.Core/Features/Tweak/TweakLog.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// Event-sourced history for tweaks: an append-only, never-mutated event</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// stream per session, with pure folds for the current source, the dirty</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// set and the undo cursor, plus a rollback OPERATION built on top that</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// never guesses when something changed underneath it.</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">///</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// This is deliberately NOT a resurrection of the per-session event sourcing</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// the roast found removed (`Replay.fs`, called by nothing). That decision</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// stands. This is the one place the pattern earns its keep: a tuning</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// session&#39;s own history, which nothing else in the product already covers.</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">///</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// The git-projection layer (private refs, `hash-object`/`write-tree`</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// plumbing, `git merge-file` three-way rollback) is IO and stays out of</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// this module on purpose. What&#39;s here are the two seams it plugs into:</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// `SegmentIO` (persist a compaction plan; a real implementation writes the</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// new segment, syncs, then deletes the old one atomically) and</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// `ThreeWayMerge` (what a file-level rollback falls back to when the</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// structural inverse can&#39;t apply). Both are function-shaped placeholders,</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// nothing in this file calls them, so nothing here does IO.</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">///</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// Two things are configurable, both bundled on `TweakLogSettings`, both</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// with an explicit default rather than a value picked at the call site:</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">///   * `CompactionMode` defaults to `OnSessionClose`: a live session stays</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">///     fully event-sourced, whatever it costs in bytes, and only folds down</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">///     to a `Snapshot` when the session actually closes. `LiveOnBudget` is</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">///     the other option, compacting mid-session the moment the log crosses</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">///     its byte/count budget, at the cost of a live session no longer being</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">///     the full history.</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">///   * `ReplayScope` defaults to `SageFsWritesOnly`: `replay`/`replayWholeFile`</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">///     only ever promise to reproduce the ranges SageFs itself wrote, a</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">///     user&#39;s own edits and reformats are observed but their bytes never</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">///     stored. `EverythingAsDiffs` is the other option, and it&#39;s the one</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">///     that costs real bytes: every `UserEditObserved`/`ReformatObserved`</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-comment">///     then carries a `FileContent.Recorded` snapshot of the whole file, so</span>
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-comment">///     `replayWholeFile` can reproduce it byte for byte, bytes SageFs never</span>
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">///     wrote included.</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">/// Nothing here stores an `Option` or a `bool` to mean &quot;state, but I forgot</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">/// why&quot;: absence is always a named DU case (`FileContent.NotRecorded of</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// scope`, `KnownFileHash.FileHashUnknown`, `UndoCursor.Compacted`, `Snapshot`&#39;s</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-comment">/// own `Origins` carrying the full triple an undo/redo needs, not just half</span>
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-comment">/// of it), never a bare `None` a reader has to go re-derive the reason for.</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-comment">///</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-comment">/// Compaction never costs correctness: `rollback` (so `performUndo`/</span>
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">/// `performRedo` too) and `whyKept` both resolve through the SAME</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-comment">/// `effectOf`, which falls back to `Snapshot.Origins` for anything the</span>
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-comment">/// current tail no longer holds, however many compaction rounds moved it</span>
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-comment">/// there. Undo/redo of a compacted op, and compaction&#39;s own must-keep</span>
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-comment">/// check, give the identical answer whether the log has been compacted</span>
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-comment">/// zero times or a dozen.</span>
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">Tweak</span>.<span class="hljs-title">TweakLog</span>
<a id="L50"></a><span class="ln">  50</span>  
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">Tweak</span>.<span class="hljs-title">TweakAddress</span>
<a id="L55"></a><span class="ln">  55</span>  
<a id="L56"></a><span class="ln">  56</span>  <span class="hljs-comment">// ── bounded growth: named limits, Timeouts.fs-style ──</span>
<a id="L57"></a><span class="ln">  57</span>  
<a id="L58"></a><span class="ln">  58</span>  <span class="hljs-comment">/// Every number this module compares a log against, named and in one place</span>
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-comment">/// rather than scattered as literals. A real deployment can make these</span>
<a id="L60"></a><span class="ln">  60</span>  <span class="hljs-comment">/// settable later the way `Timeouts` reads environment overrides; nothing</span>
<a id="L61"></a><span class="ln">  61</span>  <span class="hljs-comment">/// here depends on that, so it isn&#39;t built until something needs it.</span>
<a id="L62"></a><span class="ln">  62</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">TweakLogLimits</span> <span class="hljs-symbol">=</span>
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-comment">/// Sim-clock ticks a scrubbed value must sit still (no new tick on that</span>
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-comment">/// address) before it settles into one `TweakApplied` without an explicit</span>
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-comment">/// release. Time here is always the caller&#39;s clock, a virtual sim clock</span>
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-comment">/// in tests, never `DateTime.Now`, so this is a tick COUNT, not a real</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-comment">/// duration.</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-keyword">let</span> scrubSettleIdleTicks <span class="hljs-symbol">=</span> <span class="hljs-number">3L</span>
<a id="L70"></a><span class="ln">  70</span>  
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-comment">/// How many of the most recent undoable operations (`TweakApplied` /</span>
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-comment">/// `TweakSaved`) compaction always keeps raw, regardless of dirtiness.</span>
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-keyword">let</span> undoWindow <span class="hljs-symbol">=</span> <span class="hljs-number">200</span>
<a id="L74"></a><span class="ln">  74</span>  
<a id="L75"></a><span class="ln">  75</span>    <span class="hljs-comment">/// Per-session ceiling on event COUNT before compaction is due.</span>
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-keyword">let</span> maxEventsPerSession <span class="hljs-symbol">=</span> <span class="hljs-number">5000</span>
<a id="L77"></a><span class="ln">  77</span>  
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-comment">/// Per-session ceiling on the log&#39;s encoded BYTE size before compaction</span>
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-comment">/// is due.</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-keyword">let</span> maxBytesPerSession <span class="hljs-symbol">=</span> <span class="hljs-number">4L</span> <span class="hljs-symbol">*</span> <span class="hljs-number">1024L</span> <span class="hljs-symbol">*</span> <span class="hljs-number">1024L</span>
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-comment">/// A soft, informational ceiling across every session&#39;s log combined.</span>
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-comment">/// Nothing in this module enforces it across sessions (a log only ever</span>
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-comment">/// knows about itself), it exists so a caller wiring several sessions&#39;</span>
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-comment">/// logs together has a named number to check against instead of picking</span>
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-comment">/// one on the spot.</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-keyword">let</span> maxTotalBytesAcrossSessions <span class="hljs-symbol">=</span> <span class="hljs-number">64L</span> <span class="hljs-symbol">*</span> <span class="hljs-number">1024L</span> <span class="hljs-symbol">*</span> <span class="hljs-number">1024L</span>
<a id="L88"></a><span class="ln">  88</span>  
<a id="L89"></a><span class="ln">  89</span>  <span class="hljs-comment">// ── fingerprints: is a log/snapshot even readable by THIS build? ──</span>
<a id="L90"></a><span class="ln">  90</span>  
<a id="L91"></a><span class="ln">  91</span>  <span class="hljs-comment">/// How much a stored fingerprint can be trusted, the same three-way split</span>
<a id="L92"></a><span class="ln">  92</span>  <span class="hljs-comment">/// Elm&#39;s time-travel debugger uses when it imports an old session:</span>
<a id="L93"></a><span class="ln">  93</span>  <span class="hljs-comment">/// structurally readable and about the same target (`Fine`), structurally</span>
<a id="L94"></a><span class="ln">  94</span>  <span class="hljs-comment">/// readable but something else has moved (`Risky`, proceed with a</span>
<a id="L95"></a><span class="ln">  95</span>  <span class="hljs-comment">/// caveat), or not safely decodable at all (`Impossible`, never folded).</span>
<a id="L96"></a><span class="ln">  96</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L97"></a><span class="ln">  97</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">LogGrade</span> <span class="hljs-symbol">=</span>
<a id="L98"></a><span class="ln">  98</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Fine</span>
<a id="L99"></a><span class="ln">  99</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Risky</span>
<a id="L100"></a><span class="ln"> 100</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Impossible</span>
<a id="L101"></a><span class="ln"> 101</span>  
<a id="L102"></a><span class="ln"> 102</span>  <span class="hljs-comment">/// Stamped on every log segment and every snapshot. `SchemaVersion` names</span>
<a id="L103"></a><span class="ln"> 103</span>  <span class="hljs-comment">/// the BYTE LAYOUT (bump it and old bytes may not even parse safely).</span>
<a id="L104"></a><span class="ln"> 104</span>  <span class="hljs-comment">/// `FoldVersion` names the FOLD SEMANTICS over that layout (bump it when</span>
<a id="L105"></a><span class="ln"> 105</span>  <span class="hljs-comment">/// `foldEvents`&#39;s rules change meaning without the bytes themselves</span>
<a id="L106"></a><span class="ln"> 106</span>  <span class="hljs-comment">/// changing shape). `TargetHash` names the file/binding this log is</span>
<a id="L107"></a><span class="ln"> 107</span>  <span class="hljs-comment">/// actually about, so a log surviving from a DIFFERENT version of the</span>
<a id="L108"></a><span class="ln"> 108</span>  <span class="hljs-comment">/// target file is caught even when the bytes and the fold both still</span>
<a id="L109"></a><span class="ln"> 109</span>  <span class="hljs-comment">/// agree perfectly with each other.</span>
<a id="L110"></a><span class="ln"> 110</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Fingerprint</span> <span class="hljs-symbol">=</span>
<a id="L111"></a><span class="ln"> 111</span>    { <span class="hljs-title">SchemaVersion</span><span class="hljs-symbol">:</span> int
<a id="L112"></a><span class="ln"> 112</span>      <span class="hljs-title">FoldVersion</span><span class="hljs-symbol">:</span> int
<a id="L113"></a><span class="ln"> 113</span>      <span class="hljs-title">TargetHash</span><span class="hljs-symbol">:</span> string }
<a id="L114"></a><span class="ln"> 114</span>  
<a id="L115"></a><span class="ln"> 115</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L116"></a><span class="ln"> 116</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Fingerprint</span> <span class="hljs-symbol">=</span>
<a id="L117"></a><span class="ln"> 117</span>    <span class="hljs-comment">/// Bump on a byte-layout change to `TweakLogFormat`. At 2: the</span>
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-comment">/// UserEditObserved/ReformatObserved snapshot field went from a</span>
<a id="L119"></a><span class="ln"> 119</span>    <span class="hljs-comment">/// `writeLpStringOption`-shaped `string option` to `writeFileContent`&#39;s</span>
<a id="L120"></a><span class="ln"> 120</span>    <span class="hljs-comment">/// tagged `FileContent` (0/1 = NotRecorded of each scope, 2 = Recorded</span>
<a id="L121"></a><span class="ln"> 121</span>    <span class="hljs-comment">/// text), so bytes written under schema 1 no longer decode correctly.</span>
<a id="L122"></a><span class="ln"> 122</span>    <span class="hljs-keyword">let</span> schemaVersion <span class="hljs-symbol">=</span> <span class="hljs-number">2</span>
<a id="L123"></a><span class="ln"> 123</span>  
<a id="L124"></a><span class="ln"> 124</span>    <span class="hljs-comment">/// Bump on a change to what `foldEvents`&#39;s rules MEAN, even if no byte</span>
<a id="L125"></a><span class="ln"> 125</span>    <span class="hljs-comment">/// layout changed (the UserEditObserved dirty-preserving rule earlier in</span>
<a id="L126"></a><span class="ln"> 126</span>    <span class="hljs-comment">/// this file is exactly the kind of change that would deserve a bump).</span>
<a id="L127"></a><span class="ln"> 127</span>    <span class="hljs-keyword">let</span> foldVersion <span class="hljs-symbol">=</span> <span class="hljs-number">1</span>
<a id="L128"></a><span class="ln"> 128</span>  
<a id="L129"></a><span class="ln"> 129</span>    <span class="hljs-keyword">let</span> current (targetHash<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Fingerprint</span> <span class="hljs-symbol">=</span>
<a id="L130"></a><span class="ln"> 130</span>      { <span class="hljs-title">SchemaVersion</span> <span class="hljs-symbol">=</span> schemaVersion; <span class="hljs-title">FoldVersion</span> <span class="hljs-symbol">=</span> foldVersion; <span class="hljs-title">TargetHash</span> <span class="hljs-symbol">=</span> targetHash }
<a id="L131"></a><span class="ln"> 131</span>  
<a id="L132"></a><span class="ln"> 132</span>    <span class="hljs-comment">/// How much a stored fingerprint can be trusted against what THIS build</span>
<a id="L133"></a><span class="ln"> 133</span>    <span class="hljs-comment">/// understands, in the order Elm&#39;s debugger import check uses: the byte</span>
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-comment">/// layout is either readable or it isn&#39;t (there is no partial credit for</span>
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-comment">/// schema), and everything else is a &quot;proceed with the caveat shown&quot;</span>
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-comment">/// grade rather than an outright refusal.</span>
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-keyword">let</span> grade (current<span class="hljs-symbol">:</span> <span class="hljs-title">Fingerprint</span>) (stored<span class="hljs-symbol">:</span> <span class="hljs-title">Fingerprint</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">LogGrade</span> <span class="hljs-symbol">=</span>
<a id="L138"></a><span class="ln"> 138</span>      <span class="hljs-keyword">match</span> stored.<span class="hljs-title">SchemaVersion</span> <span class="hljs-symbol">=</span> current.<span class="hljs-title">SchemaVersion</span> <span class="hljs-keyword">with</span>
<a id="L139"></a><span class="ln"> 139</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LogGrade</span>.<span class="hljs-title">Impossible</span>
<a id="L140"></a><span class="ln"> 140</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L141"></a><span class="ln"> 141</span>        <span class="hljs-keyword">match</span> stored.<span class="hljs-title">FoldVersion</span> <span class="hljs-symbol">=</span> current.<span class="hljs-title">FoldVersion</span> <span class="hljs-symbol">&amp;&amp;</span> stored.<span class="hljs-title">TargetHash</span> <span class="hljs-symbol">=</span> current.<span class="hljs-title">TargetHash</span> <span class="hljs-keyword">with</span>
<a id="L142"></a><span class="ln"> 142</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LogGrade</span>.<span class="hljs-title">Fine</span>
<a id="L143"></a><span class="ln"> 143</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LogGrade</span>.<span class="hljs-title">Risky</span>
<a id="L144"></a><span class="ln"> 144</span>  
<a id="L145"></a><span class="ln"> 145</span>  <span class="hljs-comment">// ── replay scope: what `replay`/`replayWholeFile` promise to reproduce ──</span>
<a id="L146"></a><span class="ln"> 146</span>  
<a id="L147"></a><span class="ln"> 147</span>  <span class="hljs-comment">/// What `replay` promises. `SageFsWritesOnly` (the default): replay</span>
<a id="L148"></a><span class="ln"> 148</span>  <span class="hljs-comment">/// reproduces exactly every range SageFs itself wrote; a user&#39;s own edits</span>
<a id="L149"></a><span class="ln"> 149</span>  <span class="hljs-comment">/// and reformats are observed (their hashes, and any conflict they cause)</span>
<a id="L150"></a><span class="ln"> 150</span>  <span class="hljs-comment">/// but their bytes are never stored, so the log stays small and never</span>
<a id="L151"></a><span class="ln"> 151</span>  <span class="hljs-comment">/// records a change SageFs didn&#39;t make. `EverythingAsDiffs`: `UserEditObserved`/</span>
<a id="L152"></a><span class="ln"> 152</span>  <span class="hljs-comment">/// `ReformatObserved` also carry the file&#39;s full text at that point, so</span>
<a id="L153"></a><span class="ln"> 153</span>  <span class="hljs-comment">/// replay can reproduce the WHOLE file byte for byte, at the cost of those</span>
<a id="L154"></a><span class="ln"> 154</span>  <span class="hljs-comment">/// events counting their full size toward the byte budget like anything</span>
<a id="L155"></a><span class="ln"> 155</span>  <span class="hljs-comment">/// else. Set on `TweakLogSettings.ReplayScope`; see `TweakLogSettings.defaults`.</span>
<a id="L156"></a><span class="ln"> 156</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L157"></a><span class="ln"> 157</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ReplayScope</span> <span class="hljs-symbol">=</span>
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFsWritesOnly</span>
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">EverythingAsDiffs</span>
<a id="L160"></a><span class="ln"> 160</span>  
<a id="L161"></a><span class="ln"> 161</span>  <span class="hljs-comment">/// Whether a `UserEditObserved`/`ReformatObserved` event carries the whole</span>
<a id="L162"></a><span class="ln"> 162</span>  <span class="hljs-comment">/// file&#39;s text at the moment it was observed. Not a `string option`: an</span>
<a id="L163"></a><span class="ln"> 163</span>  <span class="hljs-comment">/// unrecorded snapshot is not an absent value, it&#39;s a FACT about which</span>
<a id="L164"></a><span class="ln"> 164</span>  <span class="hljs-comment">/// `ReplayScope` was active, worth keeping on the case itself rather than a</span>
<a id="L165"></a><span class="ln"> 165</span>  <span class="hljs-comment">/// bare `None` a reader has to go cross-reference `TweakLogSettings` to</span>
<a id="L166"></a><span class="ln"> 166</span>  <span class="hljs-comment">/// explain. Under the default (`ReplayScope.SageFsWritesOnly`),</span>
<a id="L167"></a><span class="ln"> 167</span>  <span class="hljs-comment">/// `observeUserEdit`/`observeReformat` always produce `NotRecorded</span>
<a id="L168"></a><span class="ln"> 168</span>  <span class="hljs-comment">/// SageFsWritesOnly`; only `ReplayScope.EverythingAsDiffs` ever produces</span>
<a id="L169"></a><span class="ln"> 169</span>  <span class="hljs-comment">/// `Recorded`.</span>
<a id="L170"></a><span class="ln"> 170</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L171"></a><span class="ln"> 171</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FileContent</span> <span class="hljs-symbol">=</span>
<a id="L172"></a><span class="ln"> 172</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotRecorded</span> <span class="hljs-keyword">of</span> scope<span class="hljs-symbol">:</span> <span class="hljs-title">ReplayScope</span>
<a id="L173"></a><span class="ln"> 173</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Recorded</span> <span class="hljs-keyword">of</span> text<span class="hljs-symbol">:</span> string
<a id="L174"></a><span class="ln"> 174</span>  
<a id="L175"></a><span class="ln"> 175</span>  <span class="hljs-comment">// ── the events ──</span>
<a id="L176"></a><span class="ln"> 176</span>  
<a id="L177"></a><span class="ln"> 177</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L178"></a><span class="ln"> 178</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">TweakLogEvent</span> <span class="hljs-symbol">=</span>
<a id="L179"></a><span class="ln"> 179</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TweakApplied</span> <span class="hljs-keyword">of</span> address<span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span> <span class="hljs-symbol">*</span> textBefore<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> textAfter<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> hashAfter<span class="hljs-symbol">:</span> string
<a id="L180"></a><span class="ln"> 180</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TweakSaved</span> <span class="hljs-keyword">of</span> address<span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span> <span class="hljs-symbol">*</span> textBefore<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> textAfter<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> hashAfter<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> fileHashBefore<span class="hljs-symbol">:</span> string
<a id="L181"></a><span class="ln"> 181</span>    <span class="hljs-comment">/// `fileContent` is `FileContent.NotRecorded ReplayScope.SageFsWritesOnly`</span>
<a id="L182"></a><span class="ln"> 182</span>    <span class="hljs-comment">/// under the default scope: only the edited ADDRESS&#39;s own new text and</span>
<a id="L183"></a><span class="ln"> 183</span>    <span class="hljs-comment">/// hash are known, never the whole file. Under `EverythingAsDiffs` it&#39;s</span>
<a id="L184"></a><span class="ln"> 184</span>    <span class="hljs-comment">/// `FileContent.Recorded` of the whole file&#39;s text at this point, which</span>
<a id="L185"></a><span class="ln"> 185</span>    <span class="hljs-comment">/// `replayWholeFile` needs to reproduce bytes SageFs itself never wrote.</span>
<a id="L186"></a><span class="ln"> 186</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UserEditObserved</span> <span class="hljs-keyword">of</span> address<span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span> <span class="hljs-symbol">*</span> textNow<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> hashNow<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> fileContent<span class="hljs-symbol">:</span> <span class="hljs-title">FileContent</span>
<a id="L187"></a><span class="ln"> 187</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ReformatObserved</span> <span class="hljs-keyword">of</span> fileHashBefore<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> fileHashAfter<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> fileContent<span class="hljs-symbol">:</span> <span class="hljs-title">FileContent</span>
<a id="L188"></a><span class="ln"> 188</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HotReloadObserved</span> <span class="hljs-keyword">of</span> fileHashBefore<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> fileHashAfter<span class="hljs-symbol">:</span> string
<a id="L189"></a><span class="ln"> 189</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ConflictRaised</span> <span class="hljs-keyword">of</span> address<span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span> <span class="hljs-symbol">*</span> wrote<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> now<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> before<span class="hljs-symbol">:</span> string
<a id="L190"></a><span class="ln"> 190</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ConflictResolved</span> <span class="hljs-keyword">of</span> address<span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span>
<a id="L191"></a><span class="ln"> 191</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">RolledBack</span> <span class="hljs-keyword">of</span> eventId<span class="hljs-symbol">:</span> int
<a id="L192"></a><span class="ln"> 192</span>  
<a id="L193"></a><span class="ln"> 193</span>  <span class="hljs-comment">/// One event, stamped with its own id (unique, ascending) and the sim</span>
<a id="L194"></a><span class="ln"> 194</span>  <span class="hljs-comment">/// clock&#39;s reading when it was appended.</span>
<a id="L195"></a><span class="ln"> 195</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">LoggedEvent</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Id</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">At</span><span class="hljs-symbol">:</span> int64; <span class="hljs-title">Event</span><span class="hljs-symbol">:</span> <span class="hljs-title">TweakLogEvent</span> }
<a id="L196"></a><span class="ln"> 196</span>  
<a id="L197"></a><span class="ln"> 197</span>  <span class="hljs-comment">/// Ascending by `Id`, oldest first. Append-only: nothing in this module</span>
<a id="L198"></a><span class="ln"> 198</span>  <span class="hljs-comment">/// offers a way to remove or edit an entry once it&#39;s in `Events`, the</span>
<a id="L199"></a><span class="ln"> 199</span>  <span class="hljs-comment">/// closest thing to deletion is compaction, which MOVES entries into a</span>
<a id="L200"></a><span class="ln"> 200</span>  <span class="hljs-comment">/// snapshot, never drops what they said.</span>
<a id="L201"></a><span class="ln"> 201</span>  <span class="hljs-comment">///</span>
<a id="L202"></a><span class="ln"> 202</span>  <span class="hljs-comment">/// `NextId` is carried explicitly, separately from `Events`, because</span>
<a id="L203"></a><span class="ln"> 203</span>  <span class="hljs-comment">/// `Events` can get SHORTER after compaction (its oldest entries move into a</span>
<a id="L204"></a><span class="ln"> 204</span>  <span class="hljs-comment">/// `Snapshot`) while ids must keep counting up regardless, deriving the</span>
<a id="L205"></a><span class="ln"> 205</span>  <span class="hljs-comment">/// next id from `Events`&#39;s own tail would hand out an id already used by a</span>
<a id="L206"></a><span class="ln"> 206</span>  <span class="hljs-comment">/// now-compacted-away entry the moment the tail is empty or short.</span>
<a id="L207"></a><span class="ln"> 207</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">EventLog</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Events</span><span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> list; <span class="hljs-title">NextId</span><span class="hljs-symbol">:</span> int }
<a id="L208"></a><span class="ln"> 208</span>  
<a id="L209"></a><span class="ln"> 209</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L210"></a><span class="ln"> 210</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">EventLog</span> <span class="hljs-symbol">=</span>
<a id="L211"></a><span class="ln"> 211</span>    <span class="hljs-keyword">let</span> empty <span class="hljs-symbol">=</span> { <span class="hljs-title">Events</span> <span class="hljs-symbol">=</span> []; <span class="hljs-title">NextId</span> <span class="hljs-symbol">=</span> <span class="hljs-number">1</span> }
<a id="L212"></a><span class="ln"> 212</span>  
<a id="L213"></a><span class="ln"> 213</span>    <span class="hljs-keyword">let</span> append (log<span class="hljs-symbol">:</span> <span class="hljs-title">EventLog</span>) (at<span class="hljs-symbol">:</span> int64) (event<span class="hljs-symbol">:</span> <span class="hljs-title">TweakLogEvent</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">EventLog</span> <span class="hljs-symbol">*</span> <span class="hljs-title">LoggedEvent</span> <span class="hljs-symbol">=</span>
<a id="L214"></a><span class="ln"> 214</span>      <span class="hljs-keyword">let</span> logged <span class="hljs-symbol">=</span> { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> log.<span class="hljs-title">NextId</span>; <span class="hljs-title">At</span> <span class="hljs-symbol">=</span> at; <span class="hljs-title">Event</span> <span class="hljs-symbol">=</span> event }
<a id="L215"></a><span class="ln"> 215</span>      { log <span class="hljs-keyword">with</span> <span class="hljs-title">Events</span> <span class="hljs-symbol">=</span> log.<span class="hljs-title">Events</span> <span class="hljs-symbol">@</span> [ logged ]; <span class="hljs-title">NextId</span> <span class="hljs-symbol">=</span> log.<span class="hljs-title">NextId</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1</span> }, logged
<a id="L216"></a><span class="ln"> 216</span>  
<a id="L217"></a><span class="ln"> 217</span>  <span class="hljs-comment">// ── scrub coalescing: a stream of drag ticks on one address becomes ONE</span>
<a id="L218"></a><span class="ln"> 218</span>  <span class="hljs-comment">//    TweakApplied when it settles. Ticks themselves are never logged. ──</span>
<a id="L219"></a><span class="ln"> 219</span>  
<a id="L220"></a><span class="ln"> 220</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ScrubState</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Value</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L221"></a><span class="ln"> 221</span>    { <span class="hljs-title">Address</span><span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span>
<a id="L222"></a><span class="ln"> 222</span>      <span class="hljs-title">TextBefore</span><span class="hljs-symbol">:</span> string
<a id="L223"></a><span class="ln"> 223</span>      <span class="hljs-title">Latest</span><span class="hljs-symbol">:</span> &#39;<span class="hljs-title">Value</span>
<a id="L224"></a><span class="ln"> 224</span>      <span class="hljs-title">LatestText</span><span class="hljs-symbol">:</span> string
<a id="L225"></a><span class="ln"> 225</span>      <span class="hljs-title">LastTickAt</span><span class="hljs-symbol">:</span> int64 }
<a id="L226"></a><span class="ln"> 226</span>  
<a id="L227"></a><span class="ln"> 227</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L228"></a><span class="ln"> 228</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">ScrubCoalescer</span> <span class="hljs-symbol">=</span>
<a id="L229"></a><span class="ln"> 229</span>    <span class="hljs-comment">/// Start (or restart, on a fresh drag) coalescing scrub ticks for one</span>
<a id="L230"></a><span class="ln"> 230</span>    <span class="hljs-comment">/// address.</span>
<a id="L231"></a><span class="ln"> 231</span>    <span class="hljs-keyword">let</span> start (address<span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span>) (textBefore<span class="hljs-symbol">:</span> string) (at<span class="hljs-symbol">:</span> int64) (value<span class="hljs-symbol">:</span> &#39;<span class="hljs-title">Value</span>) (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">ScrubState</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Value</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L232"></a><span class="ln"> 232</span>      { <span class="hljs-title">Address</span> <span class="hljs-symbol">=</span> address; <span class="hljs-title">TextBefore</span> <span class="hljs-symbol">=</span> textBefore; <span class="hljs-title">Latest</span> <span class="hljs-symbol">=</span> value; <span class="hljs-title">LatestText</span> <span class="hljs-symbol">=</span> text; <span class="hljs-title">LastTickAt</span> <span class="hljs-symbol">=</span> at }
<a id="L233"></a><span class="ln"> 233</span>  
<a id="L234"></a><span class="ln"> 234</span>    <span class="hljs-comment">/// One more tick on the SAME address while still dragging: latest wins,</span>
<a id="L235"></a><span class="ln"> 235</span>    <span class="hljs-comment">/// nothing is logged yet.</span>
<a id="L236"></a><span class="ln"> 236</span>    <span class="hljs-keyword">let</span> tick (s<span class="hljs-symbol">:</span> <span class="hljs-title">ScrubState</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Value</span><span class="hljs-symbol">&gt;</span>) (at<span class="hljs-symbol">:</span> int64) (value<span class="hljs-symbol">:</span> &#39;<span class="hljs-title">Value</span>) (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">ScrubState</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Value</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L237"></a><span class="ln"> 237</span>      { s <span class="hljs-keyword">with</span> <span class="hljs-title">Latest</span> <span class="hljs-symbol">=</span> value; <span class="hljs-title">LatestText</span> <span class="hljs-symbol">=</span> text; <span class="hljs-title">LastTickAt</span> <span class="hljs-symbol">=</span> at }
<a id="L238"></a><span class="ln"> 238</span>  
<a id="L239"></a><span class="ln"> 239</span>    <span class="hljs-comment">/// The value has sat still since `at`, for at least the settle threshold.</span>
<a id="L240"></a><span class="ln"> 240</span>    <span class="hljs-keyword">let</span> isIdleAt (s<span class="hljs-symbol">:</span> <span class="hljs-title">ScrubState</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Value</span><span class="hljs-symbol">&gt;</span>) (at<span class="hljs-symbol">:</span> int64) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L241"></a><span class="ln"> 241</span>      at <span class="hljs-symbol">-</span> s.<span class="hljs-title">LastTickAt</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-title">TweakLogLimits</span>.scrubSettleIdleTicks
<a id="L242"></a><span class="ln"> 242</span>  
<a id="L243"></a><span class="ln"> 243</span>    <span class="hljs-comment">/// Turn the coalesced drag into the one event it becomes, whether it</span>
<a id="L244"></a><span class="ln"> 244</span>    <span class="hljs-comment">/// settled by going idle or by an explicit release (letting go of the</span>
<a id="L245"></a><span class="ln"> 245</span>    <span class="hljs-comment">/// knob). Either way, this is the only place a scrub produces a</span>
<a id="L246"></a><span class="ln"> 246</span>    <span class="hljs-comment">/// `TweakLogEvent`, every intermediate tick stays out of the log.</span>
<a id="L247"></a><span class="ln"> 247</span>    <span class="hljs-keyword">let</span> settle (s<span class="hljs-symbol">:</span> <span class="hljs-title">ScrubState</span><span class="hljs-symbol">&lt;</span>&#39;<span class="hljs-title">Value</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">TweakLogEvent</span> <span class="hljs-symbol">=</span>
<a id="L248"></a><span class="ln"> 248</span>      <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakApplied</span>(s.<span class="hljs-title">Address</span>, s.<span class="hljs-title">TextBefore</span>, s.<span class="hljs-title">LatestText</span>, contentHash s.<span class="hljs-title">LatestText</span>)
<a id="L249"></a><span class="ln"> 249</span>  
<a id="L250"></a><span class="ln"> 250</span>  <span class="hljs-comment">// ── projections: pure folds over the stream ──</span>
<a id="L251"></a><span class="ln"> 251</span>  
<a id="L252"></a><span class="ln"> 252</span>  <span class="hljs-comment">/// Whether the projection has seen a `ReformatObserved`/`HotReloadObserved`</span>
<a id="L253"></a><span class="ln"> 253</span>  <span class="hljs-comment">/// yet. Not a `string option`: nothing here means &quot;the file has no hash&quot;,</span>
<a id="L254"></a><span class="ln"> 254</span>  <span class="hljs-comment">/// it means &quot;this projection hasn&#39;t observed one yet&quot;, a genuinely</span>
<a id="L255"></a><span class="ln"> 255</span>  <span class="hljs-comment">/// different fact a bare `None` would flatten into the same bit as &quot;checked</span>
<a id="L256"></a><span class="ln"> 256</span>  <span class="hljs-comment">/// and there&#39;s nothing there&quot;.</span>
<a id="L257"></a><span class="ln"> 257</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L258"></a><span class="ln"> 258</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">KnownFileHash</span> <span class="hljs-symbol">=</span>
<a id="L259"></a><span class="ln"> 259</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FileHashUnknown</span>
<a id="L260"></a><span class="ln"> 260</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">FileHashKnown</span> <span class="hljs-keyword">of</span> hash<span class="hljs-symbol">:</span> string
<a id="L261"></a><span class="ln"> 261</span>  
<a id="L262"></a><span class="ln"> 262</span>  <span class="hljs-comment">/// What every projection tracks per address: the text the log currently</span>
<a id="L263"></a><span class="ln"> 263</span>  <span class="hljs-comment">/// believes is live, and the text last confirmed durable on disk. Dirty is</span>
<a id="L264"></a><span class="ln"> 264</span>  <span class="hljs-comment">/// derived (`Known &lt;&gt; Saved`), never stored as its own flag, so it can never</span>
<a id="L265"></a><span class="ln"> 265</span>  <span class="hljs-comment">/// drift out of sync with the two texts it&#39;s about.</span>
<a id="L266"></a><span class="ln"> 266</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Projection</span> <span class="hljs-symbol">=</span>
<a id="L267"></a><span class="ln"> 267</span>    { <span class="hljs-title">Known</span><span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TweakAddress</span>, string<span class="hljs-symbol">&gt;</span>
<a id="L268"></a><span class="ln"> 268</span>      <span class="hljs-title">Saved</span><span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TweakAddress</span>, string<span class="hljs-symbol">&gt;</span>
<a id="L269"></a><span class="ln"> 269</span>      <span class="hljs-title">OpenConflicts</span><span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TweakAddress</span><span class="hljs-symbol">&gt;</span>
<a id="L270"></a><span class="ln"> 270</span>      <span class="hljs-title">LastFileHash</span><span class="hljs-symbol">:</span> <span class="hljs-title">KnownFileHash</span> }
<a id="L271"></a><span class="ln"> 271</span>  
<a id="L272"></a><span class="ln"> 272</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L273"></a><span class="ln"> 273</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Projection</span> <span class="hljs-symbol">=</span>
<a id="L274"></a><span class="ln"> 274</span>    <span class="hljs-keyword">let</span> empty <span class="hljs-symbol">=</span>
<a id="L275"></a><span class="ln"> 275</span>      { <span class="hljs-title">Known</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.empty; <span class="hljs-title">Saved</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.empty; <span class="hljs-title">OpenConflicts</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.empty; <span class="hljs-title">LastFileHash</span> <span class="hljs-symbol">=</span> <span class="hljs-title">KnownFileHash</span>.<span class="hljs-title">FileHashUnknown</span> }
<a id="L276"></a><span class="ln"> 276</span>  
<a id="L277"></a><span class="ln"> 277</span>    <span class="hljs-keyword">let</span> dirtySet (p<span class="hljs-symbol">:</span> <span class="hljs-title">Projection</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TweakAddress</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L278"></a><span class="ln"> 278</span>      p.<span class="hljs-title">Known</span>
<a id="L279"></a><span class="ln"> 279</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L280"></a><span class="ln"> 280</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> (addr, known) <span class="hljs-symbol">-&gt;</span>
<a id="L281"></a><span class="ln"> 281</span>        <span class="hljs-keyword">match</span> p.<span class="hljs-title">Saved</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind addr <span class="hljs-keyword">with</span>
<a id="L282"></a><span class="ln"> 282</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> saved <span class="hljs-keyword">when</span> saved <span class="hljs-symbol">=</span> known <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L283"></a><span class="ln"> 283</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> addr)
<a id="L284"></a><span class="ln"> 284</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofList
<a id="L285"></a><span class="ln"> 285</span>  
<a id="L286"></a><span class="ln"> 286</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> addressOf (e<span class="hljs-symbol">:</span> <span class="hljs-title">TweakLogEvent</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span> option <span class="hljs-symbol">=</span>
<a id="L287"></a><span class="ln"> 287</span>    <span class="hljs-keyword">match</span> e <span class="hljs-keyword">with</span>
<a id="L288"></a><span class="ln"> 288</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakApplied</span>(addr, _, _, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> addr
<a id="L289"></a><span class="ln"> 289</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakSaved</span>(addr, _, _, _, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> addr
<a id="L290"></a><span class="ln"> 290</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">UserEditObserved</span>(addr, _, _, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> addr
<a id="L291"></a><span class="ln"> 291</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ConflictRaised</span>(addr, _, _, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> addr
<a id="L292"></a><span class="ln"> 292</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ConflictResolved</span> addr <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> addr
<a id="L293"></a><span class="ln"> 293</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ReformatObserved</span> _
<a id="L294"></a><span class="ln"> 294</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">HotReloadObserved</span> _
<a id="L295"></a><span class="ln"> 295</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">RolledBack</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L296"></a><span class="ln"> 296</span>  
<a id="L297"></a><span class="ln"> 297</span>  <span class="hljs-comment">/// The address, before and after of any mutating event, resolved by id,</span>
<a id="L298"></a><span class="ln"> 298</span>  <span class="hljs-comment">/// RECURSIVELY: a `RolledBack targetId` is itself a state transition (it</span>
<a id="L299"></a><span class="ln"> 299</span>  <span class="hljs-comment">/// moved the address from the target&#39;s `after` back to its `before`), so</span>
<a id="L300"></a><span class="ln"> 300</span>  <span class="hljs-comment">/// its own effect is the target&#39;s effect FLIPPED. This is what makes redo</span>
<a id="L301"></a><span class="ln"> 301</span>  <span class="hljs-comment">/// possible with no new event case: redoing an undo is rolling back the</span>
<a id="L302"></a><span class="ln"> 302</span>  <span class="hljs-comment">/// ROLLBACK, and `effectOf` tells `rollback` what that means without it</span>
<a id="L303"></a><span class="ln"> 303</span>  <span class="hljs-comment">/// needing to know how many levels of undo/redo came before.</span>
<a id="L304"></a><span class="ln"> 304</span>  <span class="hljs-comment">///</span>
<a id="L305"></a><span class="ln"> 305</span>  <span class="hljs-comment">/// `id` not found in `events` falls back to `fallback`, which is how this</span>
<a id="L306"></a><span class="ln"> 306</span>  <span class="hljs-comment">/// ONE function serves every caller that used to need two: given</span>
<a id="L307"></a><span class="ln"> 307</span>  <span class="hljs-comment">/// `log.Events` and `Snapshot.Origins.TryFind` as the fallback, a target</span>
<a id="L308"></a><span class="ln"> 308</span>  <span class="hljs-comment">/// that crossed the compaction boundary resolves exactly the way one still</span>
<a id="L309"></a><span class="ln"> 309</span>  <span class="hljs-comment">/// living in the tail does, recursively, however many `RolledBack` levels</span>
<a id="L310"></a><span class="ln"> 310</span>  <span class="hljs-comment">/// and however many compaction rounds separate the two. Called with the</span>
<a id="L311"></a><span class="ln"> 311</span>  <span class="hljs-comment">/// full in-memory log and `fun _ -&gt; None` (nothing to fall back to, there</span>
<a id="L312"></a><span class="ln"> 312</span>  <span class="hljs-comment">/// is no snapshot), it&#39;s the same function `project` always used.</span>
<a id="L313"></a><span class="ln"> 313</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> <span class="hljs-keyword">private</span> effectOf
<a id="L314"></a><span class="ln"> 314</span>    (fallback<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> (<span class="hljs-title">TweakAddress</span> <span class="hljs-symbol">*</span> string <span class="hljs-symbol">*</span> string) option)
<a id="L315"></a><span class="ln"> 315</span>    (events<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> list)
<a id="L316"></a><span class="ln"> 316</span>    (id<span class="hljs-symbol">:</span> int)
<a id="L317"></a><span class="ln"> 317</span>    <span class="hljs-symbol">:</span> (<span class="hljs-title">TweakAddress</span> <span class="hljs-symbol">*</span> string <span class="hljs-symbol">*</span> string) option <span class="hljs-symbol">=</span>
<a id="L318"></a><span class="ln"> 318</span>    <span class="hljs-keyword">match</span> events <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> e.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> id) <span class="hljs-keyword">with</span>
<a id="L319"></a><span class="ln"> 319</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L320"></a><span class="ln"> 320</span>      <span class="hljs-keyword">match</span> e.<span class="hljs-title">Event</span> <span class="hljs-keyword">with</span>
<a id="L321"></a><span class="ln"> 321</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakApplied</span>(addr, before, after, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(addr, before, after)
<a id="L322"></a><span class="ln"> 322</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakSaved</span>(addr, before, after, _, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(addr, before, after)
<a id="L323"></a><span class="ln"> 323</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">RolledBack</span> targetId <span class="hljs-symbol">-&gt;</span>
<a id="L324"></a><span class="ln"> 324</span>        effectOf fallback events targetId <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> (addr, before, after) <span class="hljs-symbol">-&gt;</span> addr, after, before)
<a id="L325"></a><span class="ln"> 325</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L326"></a><span class="ln"> 326</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> fallback id
<a id="L327"></a><span class="ln"> 327</span>  
<a id="L328"></a><span class="ln"> 328</span>  <span class="hljs-comment">/// Fold `events` onto `seed`, resolving a `RolledBack eventId` by asking</span>
<a id="L329"></a><span class="ln"> 329</span>  <span class="hljs-comment">/// `lookupEffect`, which lets the SAME fold serve both a full-history</span>
<a id="L330"></a><span class="ln"> 330</span>  <span class="hljs-comment">/// projection (look the id up in the whole log, no fallback) and a</span>
<a id="L331"></a><span class="ln"> 331</span>  <span class="hljs-comment">/// snapshot+tail projection (look it up in the tail first, falling back to</span>
<a id="L332"></a><span class="ln"> 332</span>  <span class="hljs-comment">/// the snapshot&#39;s own `Origins`, via `effectOf`).</span>
<a id="L333"></a><span class="ln"> 333</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> foldEvents
<a id="L334"></a><span class="ln"> 334</span>    (lookupEffect<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> (<span class="hljs-title">TweakAddress</span> <span class="hljs-symbol">*</span> string <span class="hljs-symbol">*</span> string) option)
<a id="L335"></a><span class="ln"> 335</span>    (seed<span class="hljs-symbol">:</span> <span class="hljs-title">Projection</span>)
<a id="L336"></a><span class="ln"> 336</span>    (events<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> list)
<a id="L337"></a><span class="ln"> 337</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Projection</span> <span class="hljs-symbol">=</span>
<a id="L338"></a><span class="ln"> 338</span>    events
<a id="L339"></a><span class="ln"> 339</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold
<a id="L340"></a><span class="ln"> 340</span>      (<span class="hljs-keyword">fun</span> p e <span class="hljs-symbol">-&gt;</span>
<a id="L341"></a><span class="ln"> 341</span>        <span class="hljs-keyword">match</span> e.<span class="hljs-title">Event</span> <span class="hljs-keyword">with</span>
<a id="L342"></a><span class="ln"> 342</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakApplied</span>(addr, _before, after, _hash) <span class="hljs-symbol">-&gt;</span> { p <span class="hljs-keyword">with</span> <span class="hljs-title">Known</span> <span class="hljs-symbol">=</span> p.<span class="hljs-title">Known</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add addr after }
<a id="L343"></a><span class="ln"> 343</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakSaved</span>(addr, _before, after, _hash, _fileHashBefore) <span class="hljs-symbol">-&gt;</span>
<a id="L344"></a><span class="ln"> 344</span>          { p <span class="hljs-keyword">with</span> <span class="hljs-title">Known</span> <span class="hljs-symbol">=</span> p.<span class="hljs-title">Known</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add addr after; <span class="hljs-title">Saved</span> <span class="hljs-symbol">=</span> p.<span class="hljs-title">Saved</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add addr after }
<a id="L345"></a><span class="ln"> 345</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">UserEditObserved</span>(addr, textNow, _hash, _fileContent) <span class="hljs-symbol">-&gt;</span>
<a id="L346"></a><span class="ln"> 346</span>          <span class="hljs-comment">// A direct edit to the file always moves disk truth (`Saved`). Its</span>
<a id="L347"></a><span class="ln"> 347</span>          <span class="hljs-comment">// effect on `Known` (the log&#39;s belief about the LIVE app value)</span>
<a id="L348"></a><span class="ln"> 348</span>          <span class="hljs-comment">// depends on whether there was a pending tweak to protect:</span>
<a id="L349"></a><span class="ln"> 349</span>          <span class="hljs-comment">//   * nothing pending (Known already = Saved, or the address was</span>
<a id="L350"></a><span class="ln"> 350</span>          <span class="hljs-comment">//     never tweaked at all): the edit becomes the new agreed</span>
<a id="L351"></a><span class="ln"> 351</span>          <span class="hljs-comment">//     baseline for BOTH, same as any other external change to a</span>
<a id="L352"></a><span class="ln"> 352</span>          <span class="hljs-comment">//     clean file.</span>
<a id="L353"></a><span class="ln"> 353</span>          <span class="hljs-comment">//   * something pending (a tweak was Applied but never Saved):</span>
<a id="L354"></a><span class="ln"> 354</span>          <span class="hljs-comment">//     the edit must NOT launder that pending tweak into looking</span>
<a id="L355"></a><span class="ln"> 355</span>          <span class="hljs-comment">//     clean. Only `Saved` moves, so `Known` keeps diverging from</span>
<a id="L356"></a><span class="ln"> 356</span>          <span class="hljs-comment">//     it, `dirtySet` still says &quot;you have something unsaved&quot;,</span>
<a id="L357"></a><span class="ln"> 357</span>          <span class="hljs-comment">//     which is now also genuinely true of the file itself.</span>
<a id="L358"></a><span class="ln"> 358</span>          <span class="hljs-keyword">let</span> wasDirty <span class="hljs-symbol">=</span>
<a id="L359"></a><span class="ln"> 359</span>            <span class="hljs-keyword">match</span> p.<span class="hljs-title">Known</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind addr, p.<span class="hljs-title">Saved</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind addr <span class="hljs-keyword">with</span>
<a id="L360"></a><span class="ln"> 360</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> k, <span class="hljs-title">Some</span> s <span class="hljs-symbol">-&gt;</span> k <span class="hljs-symbol">&lt;&gt;</span> s
<a id="L361"></a><span class="ln"> 361</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L362"></a><span class="ln"> 362</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L363"></a><span class="ln"> 363</span>          <span class="hljs-keyword">match</span> wasDirty <span class="hljs-keyword">with</span>
<a id="L364"></a><span class="ln"> 364</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> { p <span class="hljs-keyword">with</span> <span class="hljs-title">Saved</span> <span class="hljs-symbol">=</span> p.<span class="hljs-title">Saved</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add addr textNow }
<a id="L365"></a><span class="ln"> 365</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> { p <span class="hljs-keyword">with</span> <span class="hljs-title">Known</span> <span class="hljs-symbol">=</span> p.<span class="hljs-title">Known</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add addr textNow; <span class="hljs-title">Saved</span> <span class="hljs-symbol">=</span> p.<span class="hljs-title">Saved</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add addr textNow }
<a id="L366"></a><span class="ln"> 366</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ReformatObserved</span>(_, afterHash, _fileContent) <span class="hljs-symbol">-&gt;</span> { p <span class="hljs-keyword">with</span> <span class="hljs-title">LastFileHash</span> <span class="hljs-symbol">=</span> <span class="hljs-title">KnownFileHash</span>.<span class="hljs-title">FileHashKnown</span> afterHash }
<a id="L367"></a><span class="ln"> 367</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">HotReloadObserved</span>(_, afterHash) <span class="hljs-symbol">-&gt;</span> { p <span class="hljs-keyword">with</span> <span class="hljs-title">LastFileHash</span> <span class="hljs-symbol">=</span> <span class="hljs-title">KnownFileHash</span>.<span class="hljs-title">FileHashKnown</span> afterHash }
<a id="L368"></a><span class="ln"> 368</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ConflictRaised</span>(addr, _, _, _) <span class="hljs-symbol">-&gt;</span> { p <span class="hljs-keyword">with</span> <span class="hljs-title">OpenConflicts</span> <span class="hljs-symbol">=</span> p.<span class="hljs-title">OpenConflicts</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.add addr }
<a id="L369"></a><span class="ln"> 369</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ConflictResolved</span> addr <span class="hljs-symbol">-&gt;</span> { p <span class="hljs-keyword">with</span> <span class="hljs-title">OpenConflicts</span> <span class="hljs-symbol">=</span> p.<span class="hljs-title">OpenConflicts</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.remove addr }
<a id="L370"></a><span class="ln"> 370</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">RolledBack</span> targetId <span class="hljs-symbol">-&gt;</span>
<a id="L371"></a><span class="ln"> 371</span>          <span class="hljs-keyword">match</span> lookupEffect targetId <span class="hljs-keyword">with</span>
<a id="L372"></a><span class="ln"> 372</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(addr, before, _after) <span class="hljs-symbol">-&gt;</span> { p <span class="hljs-keyword">with</span> <span class="hljs-title">Known</span> <span class="hljs-symbol">=</span> p.<span class="hljs-title">Known</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add addr before; <span class="hljs-title">Saved</span> <span class="hljs-symbol">=</span> p.<span class="hljs-title">Saved</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.add addr before }
<a id="L373"></a><span class="ln"> 373</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> p)
<a id="L374"></a><span class="ln"> 374</span>      seed
<a id="L375"></a><span class="ln"> 375</span>  
<a id="L376"></a><span class="ln"> 376</span>  <span class="hljs-comment">/// The full-history projection: every event, folded from empty. No</span>
<a id="L377"></a><span class="ln"> 377</span>  <span class="hljs-comment">/// fallback: `log.Events` is the whole history, there is nothing beyond it</span>
<a id="L378"></a><span class="ln"> 378</span>  <span class="hljs-comment">/// to consult.</span>
<a id="L379"></a><span class="ln"> 379</span>  <span class="hljs-keyword">let</span> project (log<span class="hljs-symbol">:</span> <span class="hljs-title">EventLog</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Projection</span> <span class="hljs-symbol">=</span>
<a id="L380"></a><span class="ln"> 380</span>    <span class="hljs-keyword">let</span> lookup id <span class="hljs-symbol">=</span> effectOf (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>) log.<span class="hljs-title">Events</span> id
<a id="L381"></a><span class="ln"> 381</span>    foldEvents lookup <span class="hljs-title">Projection</span>.empty log.<span class="hljs-title">Events</span>
<a id="L382"></a><span class="ln"> 382</span>  
<a id="L383"></a><span class="ln"> 383</span>  <span class="hljs-keyword">let</span> dirtySet (log<span class="hljs-symbol">:</span> <span class="hljs-title">EventLog</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TweakAddress</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> project log <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Projection</span>.dirtySet
<a id="L384"></a><span class="ln"> 384</span>  
<a id="L385"></a><span class="ln"> 385</span>  <span class="hljs-comment">/// One tweak a crash left unsaved, worth offering to re-apply. Pure data,</span>
<a id="L386"></a><span class="ln"> 386</span>  <span class="hljs-comment">/// same shape the log already carries, nothing re-derived by guessing.</span>
<a id="L387"></a><span class="ln"> 387</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">RecoverableTweak</span> <span class="hljs-symbol">=</span>
<a id="L388"></a><span class="ln"> 388</span>    { <span class="hljs-title">EventId</span><span class="hljs-symbol">:</span> int
<a id="L389"></a><span class="ln"> 389</span>      <span class="hljs-title">Address</span><span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span>
<a id="L390"></a><span class="ln"> 390</span>      <span class="hljs-title">TextBefore</span><span class="hljs-symbol">:</span> string
<a id="L391"></a><span class="ln"> 391</span>      <span class="hljs-title">TextAfter</span><span class="hljs-symbol">:</span> string
<a id="L392"></a><span class="ln"> 392</span>      <span class="hljs-comment">/// True for exactly one entry (if any exist at all): the single most</span>
<a id="L393"></a><span class="ln"> 393</span>      <span class="hljs-comment">/// recent unsaved tweak in the log, the one that was live and unsaved</span>
<a id="L394"></a><span class="ln"> 394</span>      <span class="hljs-comment">/// at the moment the process died. Offered UNCHECKED by default,</span>
<a id="L395"></a><span class="ln"> 395</span>      <span class="hljs-comment">/// because it&#39;s the one least sure to still be what the user wanted;</span>
<a id="L396"></a><span class="ln"> 396</span>      <span class="hljs-comment">/// everything else here defaults to checked.</span>
<a id="L397"></a><span class="ln"> 397</span>      <span class="hljs-title">WasInFlightAtCrash</span><span class="hljs-symbol">:</span> bool }
<a id="L398"></a><span class="ln"> 398</span>  
<a id="L399"></a><span class="ln"> 399</span>  <span class="hljs-comment">/// A pure function from the log to an ordered (log order) list of</span>
<a id="L400"></a><span class="ln"> 400</span>  <span class="hljs-comment">/// recoverable tweaks, exactly what `dirtySet` already tracks, restated</span>
<a id="L401"></a><span class="ln"> 401</span>  <span class="hljs-comment">/// as an offer instead of a set. Uses the SAME projection/fold path</span>
<a id="L402"></a><span class="ln"> 402</span>  <span class="hljs-comment">/// everything else in this module does; there is no separate &quot;recovery&quot;</span>
<a id="L403"></a><span class="ln"> 403</span>  <span class="hljs-comment">/// logic to drift from replay or the dirty-set query. An unsettled drag is</span>
<a id="L404"></a><span class="ln"> 404</span>  <span class="hljs-comment">/// never a candidate here, because `ScrubCoalescer` never journals one:</span>
<a id="L405"></a><span class="ln"> 405</span>  <span class="hljs-comment">/// only `settle`&#39;s single `TweakApplied` reaches the log at all.</span>
<a id="L406"></a><span class="ln"> 406</span>  <span class="hljs-keyword">let</span> recoveryOffer (log<span class="hljs-symbol">:</span> <span class="hljs-title">EventLog</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">RecoverableTweak</span> list <span class="hljs-symbol">=</span>
<a id="L407"></a><span class="ln"> 407</span>    <span class="hljs-keyword">let</span> dirty <span class="hljs-symbol">=</span> dirtySet log
<a id="L408"></a><span class="ln"> 408</span>    <span class="hljs-keyword">let</span> latestUnsavedPerAddress <span class="hljs-symbol">=</span>
<a id="L409"></a><span class="ln"> 409</span>      log.<span class="hljs-title">Events</span>
<a id="L410"></a><span class="ln"> 410</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L411"></a><span class="ln"> 411</span>        <span class="hljs-keyword">match</span> e.<span class="hljs-title">Event</span> <span class="hljs-keyword">with</span>
<a id="L412"></a><span class="ln"> 412</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakApplied</span>(addr, before, after, _) <span class="hljs-keyword">when</span> dirty.<span class="hljs-title">Contains</span> addr <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(e.<span class="hljs-title">Id</span>, addr, before, after)
<a id="L413"></a><span class="ln"> 413</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L414"></a><span class="ln"> 414</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.groupBy (<span class="hljs-keyword">fun</span> (_, addr, _, _) <span class="hljs-symbol">-&gt;</span> addr)
<a id="L415"></a><span class="ln"> 415</span>      <span class="hljs-comment">// The LATEST Applied per address is the only one still relevant, an</span>
<a id="L416"></a><span class="ln"> 416</span>      <span class="hljs-comment">// earlier one for the same address was superseded before the crash,</span>
<a id="L417"></a><span class="ln"> 417</span>      <span class="hljs-comment">// not independently recoverable.</span>
<a id="L418"></a><span class="ln"> 418</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (_, xs) <span class="hljs-symbol">-&gt;</span> xs <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.maxBy (<span class="hljs-keyword">fun</span> (id, _, _, _) <span class="hljs-symbol">-&gt;</span> id))
<a id="L419"></a><span class="ln"> 419</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortBy (<span class="hljs-keyword">fun</span> (id, _, _, _) <span class="hljs-symbol">-&gt;</span> id)
<a id="L420"></a><span class="ln"> 420</span>    <span class="hljs-keyword">let</span> mostRecentId <span class="hljs-symbol">=</span>
<a id="L421"></a><span class="ln"> 421</span>      <span class="hljs-keyword">match</span> latestUnsavedPerAddress <span class="hljs-keyword">with</span>
<a id="L422"></a><span class="ln"> 422</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L423"></a><span class="ln"> 423</span>      <span class="hljs-symbol">|</span> xs <span class="hljs-symbol">-&gt;</span> xs <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (id, _, _, _) <span class="hljs-symbol">-&gt;</span> id) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.max <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Some</span>
<a id="L424"></a><span class="ln"> 424</span>    latestUnsavedPerAddress
<a id="L425"></a><span class="ln"> 425</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (id, addr, before, after) <span class="hljs-symbol">-&gt;</span>
<a id="L426"></a><span class="ln"> 426</span>      { <span class="hljs-title">EventId</span> <span class="hljs-symbol">=</span> id; <span class="hljs-title">Address</span> <span class="hljs-symbol">=</span> addr; <span class="hljs-title">TextBefore</span> <span class="hljs-symbol">=</span> before; <span class="hljs-title">TextAfter</span> <span class="hljs-symbol">=</span> after; <span class="hljs-title">WasInFlightAtCrash</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> id <span class="hljs-symbol">=</span> mostRecentId })
<a id="L427"></a><span class="ln"> 427</span>  
<a id="L428"></a><span class="ln"> 428</span>  <span class="hljs-comment">/// Is there an unresolved `ConflictRaised` on this address right now? An</span>
<a id="L429"></a><span class="ln"> 429</span>  <span class="hljs-comment">/// open conflict is exclusive: it blocks further saves and rollbacks on</span>
<a id="L430"></a><span class="ln"> 430</span>  <span class="hljs-comment">/// THAT address until a `ConflictResolved` closes it, so two</span>
<a id="L431"></a><span class="ln"> 431</span>  <span class="hljs-comment">/// half-understood decisions never stack on top of each other.</span>
<a id="L432"></a><span class="ln"> 432</span>  <span class="hljs-keyword">let</span> hasOpenConflict (log<span class="hljs-symbol">:</span> <span class="hljs-title">EventLog</span>) (address<span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L433"></a><span class="ln"> 433</span>    (project log).<span class="hljs-title">OpenConflicts</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.contains address
<a id="L434"></a><span class="ln"> 434</span>  
<a id="L435"></a><span class="ln"> 435</span>  <span class="hljs-comment">/// The newest event that moved an address&#39;s text, and what it moved it from</span>
<a id="L436"></a><span class="ln"> 436</span>  <span class="hljs-comment">/// and to. A `RolledBack` reports its target&#39;s effect flipped, the same way</span>
<a id="L437"></a><span class="ln"> 437</span>  <span class="hljs-comment">/// `project` reads it. This is what a caller that journals BEFORE it writes a</span>
<a id="L438"></a><span class="ln"> 438</span>  <span class="hljs-comment">/// file asks after a crash: &quot;what did the last record say the file now holds?&quot;</span>
<a id="L439"></a><span class="ln"> 439</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L440"></a><span class="ln"> 440</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">LastEffect</span> <span class="hljs-symbol">=</span>
<a id="L441"></a><span class="ln"> 441</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoEffects</span>
<a id="L442"></a><span class="ln"> 442</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Effect</span> <span class="hljs-keyword">of</span> eventId<span class="hljs-symbol">:</span> int <span class="hljs-symbol">*</span> address<span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span> <span class="hljs-symbol">*</span> before<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> after<span class="hljs-symbol">:</span> string
<a id="L443"></a><span class="ln"> 443</span>  
<a id="L444"></a><span class="ln"> 444</span>  <span class="hljs-keyword">let</span> lastEffectOf (log<span class="hljs-symbol">:</span> <span class="hljs-title">EventLog</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">LastEffect</span> <span class="hljs-symbol">=</span>
<a id="L445"></a><span class="ln"> 445</span>    <span class="hljs-keyword">let</span> lookup id <span class="hljs-symbol">=</span> effectOf (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>) log.<span class="hljs-title">Events</span> id
<a id="L446"></a><span class="ln"> 446</span>    log.<span class="hljs-title">Events</span>
<a id="L447"></a><span class="ln"> 447</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.rev
<a id="L448"></a><span class="ln"> 448</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryPick (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L449"></a><span class="ln"> 449</span>      <span class="hljs-keyword">match</span> lookup e.<span class="hljs-title">Id</span> <span class="hljs-keyword">with</span>
<a id="L450"></a><span class="ln"> 450</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(address, before, after) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(<span class="hljs-title">LastEffect</span>.<span class="hljs-title">Effect</span>(e.<span class="hljs-title">Id</span>, address, before, after))
<a id="L451"></a><span class="ln"> 451</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L452"></a><span class="ln"> 452</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-title">LastEffect</span>.<span class="hljs-title">NoEffects</span>
<a id="L453"></a><span class="ln"> 453</span>  
<a id="L454"></a><span class="ln"> 454</span>  <span class="hljs-comment">// ── the snapshot: what compaction folds a prefix of events into ──</span>
<a id="L455"></a><span class="ln"> 455</span>  
<a id="L456"></a><span class="ln"> 456</span>  <span class="hljs-comment">/// Versioned like an event, not a disposable cache: once compaction has</span>
<a id="L457"></a><span class="ln"> 457</span>  <span class="hljs-comment">/// run, `Snapshot` PLUS whatever tail follows it IS the truth for</span>
<a id="L458"></a><span class="ln"> 458</span>  <span class="hljs-comment">/// everything before the tail, not merely a speed-up over replaying from</span>
<a id="L459"></a><span class="ln"> 459</span>  <span class="hljs-comment">/// scratch. `Fingerprint` is what makes it upcastable, a caller can grade a</span>
<a id="L460"></a><span class="ln"> 460</span>  <span class="hljs-comment">/// persisted snapshot the exact same way it grades a log segment before</span>
<a id="L461"></a><span class="ln"> 461</span>  <span class="hljs-comment">/// trusting it. Defined ahead of `rollback` (rather than down by `compact`,</span>
<a id="L462"></a><span class="ln"> 462</span>  <span class="hljs-comment">/// where it&#39;s used) because `rollback`/`performUndo`/`performRedo` all take</span>
<a id="L463"></a><span class="ln"> 463</span>  <span class="hljs-comment">/// one now too, to resolve a target that crossed the compaction boundary.</span>
<a id="L464"></a><span class="ln"> 464</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Snapshot</span> <span class="hljs-symbol">=</span>
<a id="L465"></a><span class="ln"> 465</span>    { <span class="hljs-title">UpToEventId</span><span class="hljs-symbol">:</span> int
<a id="L466"></a><span class="ln"> 466</span>      <span class="hljs-title">Fingerprint</span><span class="hljs-symbol">:</span> <span class="hljs-title">Fingerprint</span>
<a id="L467"></a><span class="ln"> 467</span>      <span class="hljs-title">Projection</span><span class="hljs-symbol">:</span> <span class="hljs-title">Projection</span>
<a id="L468"></a><span class="ln"> 468</span>      <span class="hljs-comment">/// The full (address, textBefore, textAfter) EFFECT of every compacted</span>
<a id="L469"></a><span class="ln"> 469</span>      <span class="hljs-comment">/// event `effectOf` can resolve one, TweakApplied/TweakSaved directly</span>
<a id="L470"></a><span class="ln"> 470</span>      <span class="hljs-comment">/// and RolledBack via its own flipped recursion, at the moment it was</span>
<a id="L471"></a><span class="ln"> 471</span>      <span class="hljs-comment">/// folded away. The `after` half is what makes this the actual fix for</span>
<a id="L472"></a><span class="ln"> 472</span>      <span class="hljs-comment">/// `rollback`/`performUndo`/`performRedo` on a compacted target: an</span>
<a id="L473"></a><span class="ln"> 473</span>      <span class="hljs-comment">/// (address, before) pair alone can restore a projection&#39;s belief about</span>
<a id="L474"></a><span class="ln"> 474</span>      <span class="hljs-comment">/// `Known`/`Saved`, but it cannot tell a rollback whether the address</span>
<a id="L475"></a><span class="ln"> 475</span>      <span class="hljs-comment">/// STILL hashes to what that operation wrote, only the full triple can.</span>
<a id="L476"></a><span class="ln"> 476</span>      <span class="hljs-comment">/// Accretive across every compaction round (`compact` only ever adds to</span>
<a id="L477"></a><span class="ln"> 477</span>      <span class="hljs-comment">/// this map, never drops an entry), so an id resolves here forever once</span>
<a id="L478"></a><span class="ln"> 478</span>      <span class="hljs-comment">/// it&#39;s ever been compacted, however many rounds later a caller asks.</span>
<a id="L479"></a><span class="ln"> 479</span>      <span class="hljs-title">Origins</span><span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>int, <span class="hljs-title">TweakAddress</span> <span class="hljs-symbol">*</span> string <span class="hljs-symbol">*</span> string<span class="hljs-symbol">&gt;</span> }
<a id="L480"></a><span class="ln"> 480</span>  
<a id="L481"></a><span class="ln"> 481</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L482"></a><span class="ln"> 482</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Snapshot</span> <span class="hljs-symbol">=</span>
<a id="L483"></a><span class="ln"> 483</span>    <span class="hljs-comment">/// The starting snapshot before any compaction has happened. Its</span>
<a id="L484"></a><span class="ln"> 484</span>    <span class="hljs-comment">/// fingerprint is never graded (nothing has decoded it from bytes), so</span>
<a id="L485"></a><span class="ln"> 485</span>    <span class="hljs-comment">/// an empty target hash is a safe placeholder, not a real claim about</span>
<a id="L486"></a><span class="ln"> 486</span>    <span class="hljs-comment">/// any file.</span>
<a id="L487"></a><span class="ln"> 487</span>    <span class="hljs-keyword">let</span> empty <span class="hljs-symbol">=</span> { <span class="hljs-title">UpToEventId</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>; <span class="hljs-title">Fingerprint</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Fingerprint</span>.current <span class="hljs-string">&quot;&quot;</span>; <span class="hljs-title">Projection</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Projection</span>.empty; <span class="hljs-title">Origins</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.empty }
<a id="L488"></a><span class="ln"> 488</span>  
<a id="L489"></a><span class="ln"> 489</span>  <span class="hljs-comment">// ── rollback: an operation on top of the log, not itself an event ──</span>
<a id="L490"></a><span class="ln"> 490</span>  
<a id="L491"></a><span class="ln"> 491</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L492"></a><span class="ln"> 492</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">RollbackOutcome</span> <span class="hljs-symbol">=</span>
<a id="L493"></a><span class="ln"> 493</span>    <span class="hljs-comment">/// The address still hashed to what the target op wrote, the rollback</span>
<a id="L494"></a><span class="ln"> 494</span>    <span class="hljs-comment">/// applied cleanly. `Source` is the new file text; the caller appends a</span>
<a id="L495"></a><span class="ln"> 495</span>    <span class="hljs-comment">/// `RolledBack` event for it (this function never mutates the log).</span>
<a id="L496"></a><span class="ln"> 496</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Applied</span> <span class="hljs-keyword">of</span> source<span class="hljs-symbol">:</span> string
<a id="L497"></a><span class="ln"> 497</span>    <span class="hljs-comment">/// It changed since. Nothing is guessed or overwritten: the three</span>
<a id="L498"></a><span class="ln"> 498</span>    <span class="hljs-comment">/// versions in play, so the caller can show them side by side.</span>
<a id="L499"></a><span class="ln"> 499</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Conflict</span> <span class="hljs-keyword">of</span> wrote<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> now<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> before<span class="hljs-symbol">:</span> string
<a id="L500"></a><span class="ln"> 500</span>  
<a id="L501"></a><span class="ln"> 501</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L502"></a><span class="ln"> 502</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">RollbackError</span> <span class="hljs-symbol">=</span>
<a id="L503"></a><span class="ln"> 503</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoSuchOperation</span> <span class="hljs-keyword">of</span> eventId<span class="hljs-symbol">:</span> int
<a id="L504"></a><span class="ln"> 504</span>    <span class="hljs-comment">/// The target event exists but isn&#39;t a save/apply (nothing to invert).</span>
<a id="L505"></a><span class="ln"> 505</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotAnOperation</span> <span class="hljs-keyword">of</span> eventId<span class="hljs-symbol">:</span> int
<a id="L506"></a><span class="ln"> 506</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AddressGone</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ResolveError</span>
<a id="L507"></a><span class="ln"> 507</span>    <span class="hljs-comment">/// This address already has an unresolved conflict open. Resolve that</span>
<a id="L508"></a><span class="ln"> 508</span>    <span class="hljs-comment">/// one first, rather than layering a second decision on top of it.</span>
<a id="L509"></a><span class="ln"> 509</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">BlockedByOpenConflict</span> <span class="hljs-keyword">of</span> address<span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span>
<a id="L510"></a><span class="ln"> 510</span>  
<a id="L511"></a><span class="ln"> 511</span>  <span class="hljs-comment">/// Roll back the write `opId` made, against `currentSource` as it is RIGHT</span>
<a id="L512"></a><span class="ln"> 512</span>  <span class="hljs-comment">/// NOW. Only ever applies (or reports a conflict), never guesses, and</span>
<a id="L513"></a><span class="ln"> 513</span>  <span class="hljs-comment">/// refuses outright when the target address already has an open conflict.</span>
<a id="L514"></a><span class="ln"> 514</span>  <span class="hljs-comment">/// Rolls back whatever `opId` did, a `TweakApplied`/`TweakSaved` (an</span>
<a id="L515"></a><span class="ln"> 515</span>  <span class="hljs-comment">/// ordinary undo), OR a `RolledBack` (rolling back a rollback IS redo,</span>
<a id="L516"></a><span class="ln"> 516</span>  <span class="hljs-comment">/// `effectOf` already flips its before/after, so this function does not</span>
<a id="L517"></a><span class="ln"> 517</span>  <span class="hljs-comment">/// need to know which case it&#39;s looking at).</span>
<a id="L518"></a><span class="ln"> 518</span>  <span class="hljs-comment">///</span>
<a id="L519"></a><span class="ln"> 519</span>  <span class="hljs-comment">/// `snapshot` is what makes this sound across a compaction boundary: `opId`</span>
<a id="L520"></a><span class="ln"> 520</span>  <span class="hljs-comment">/// (or, for a redo, the id a `RolledBack` in the tail targets) no longer</span>
<a id="L521"></a><span class="ln"> 521</span>  <span class="hljs-comment">/// needs to still be sitting in `log.Events`, `effectOf` falls back to</span>
<a id="L522"></a><span class="ln"> 522</span>  <span class="hljs-comment">/// `snapshot.Origins` and resolves it exactly the same way, however many</span>
<a id="L523"></a><span class="ln"> 523</span>  <span class="hljs-comment">/// compaction rounds moved it there. This can never resolve WRONGLY: it</span>
<a id="L524"></a><span class="ln"> 524</span>  <span class="hljs-comment">/// either finds the real (address, before, after) an operation recorded,</span>
<a id="L525"></a><span class="ln"> 525</span>  <span class="hljs-comment">/// wherever that&#39;s now kept, or it refuses honestly (`NoSuchOperation`/</span>
<a id="L526"></a><span class="ln"> 526</span>  <span class="hljs-comment">/// `NotAnOperation`), it never guesses at a stand-in answer.</span>
<a id="L527"></a><span class="ln"> 527</span>  <span class="hljs-keyword">let</span> rollback (log<span class="hljs-symbol">:</span> <span class="hljs-title">EventLog</span>) (snapshot<span class="hljs-symbol">:</span> <span class="hljs-title">Snapshot</span>) (opId<span class="hljs-symbol">:</span> int) (currentSource<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">RollbackOutcome</span>, <span class="hljs-title">RollbackError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L528"></a><span class="ln"> 528</span>    <span class="hljs-keyword">let</span> fallback id <span class="hljs-symbol">=</span> snapshot.<span class="hljs-title">Origins</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind id
<a id="L529"></a><span class="ln"> 529</span>    <span class="hljs-keyword">match</span> effectOf fallback log.<span class="hljs-title">Events</span> opId <span class="hljs-keyword">with</span>
<a id="L530"></a><span class="ln"> 530</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(addr, before, after) <span class="hljs-symbol">-&gt;</span>
<a id="L531"></a><span class="ln"> 531</span>      <span class="hljs-keyword">match</span> hasOpenConflict log addr <span class="hljs-keyword">with</span>
<a id="L532"></a><span class="ln"> 532</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">RollbackError</span>.<span class="hljs-title">BlockedByOpenConflict</span> addr)
<a id="L533"></a><span class="ln"> 533</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L534"></a><span class="ln"> 534</span>        <span class="hljs-keyword">match</span> resolve currentSource addr <span class="hljs-keyword">with</span>
<a id="L535"></a><span class="ln"> 535</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">RollbackError</span>.<span class="hljs-title">AddressGone</span> e)
<a id="L536"></a><span class="ln"> 536</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> resolved <span class="hljs-keyword">when</span> resolved.<span class="hljs-title">Hash</span> <span class="hljs-symbol">=</span> contentHash after <span class="hljs-symbol">-&gt;</span>
<a id="L537"></a><span class="ln"> 537</span>          <span class="hljs-title">Ok</span>(<span class="hljs-title">RollbackOutcome</span>.<span class="hljs-title">Applied</span>(replaceRange currentSource resolved.<span class="hljs-title">Range</span> before))
<a id="L538"></a><span class="ln"> 538</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> resolved <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(<span class="hljs-title">RollbackOutcome</span>.<span class="hljs-title">Conflict</span>(after, resolved.<span class="hljs-title">Text</span>, before))
<a id="L539"></a><span class="ln"> 539</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L540"></a><span class="ln"> 540</span>      <span class="hljs-comment">// Not resolvable anywhere, tail or snapshot: either this id was never</span>
<a id="L541"></a><span class="ln"> 541</span>      <span class="hljs-comment">// issued at all, or it names a real, still-visible event that just</span>
<a id="L542"></a><span class="ln"> 542</span>      <span class="hljs-comment">// isn&#39;t an operation (a ConflictRaised/ConflictResolved/etc., nothing</span>
<a id="L543"></a><span class="ln"> 543</span>      <span class="hljs-comment">// to invert). Both are honest refusals, never a guess.</span>
<a id="L544"></a><span class="ln"> 544</span>      <span class="hljs-keyword">match</span> log.<span class="hljs-title">Events</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> e.<span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> opId) <span class="hljs-keyword">with</span>
<a id="L545"></a><span class="ln"> 545</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">RollbackError</span>.<span class="hljs-title">NotAnOperation</span> opId)
<a id="L546"></a><span class="ln"> 546</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">RollbackError</span>.<span class="hljs-title">NoSuchOperation</span> opId)
<a id="L547"></a><span class="ln"> 547</span>  
<a id="L548"></a><span class="ln"> 548</span>  <span class="hljs-comment">/// The guard a save has to consult before it writes a `TweakSaved`: refused</span>
<a id="L549"></a><span class="ln"> 549</span>  <span class="hljs-comment">/// while the address has an open, unresolved conflict.</span>
<a id="L550"></a><span class="ln"> 550</span>  <span class="hljs-keyword">let</span> canSave (log<span class="hljs-symbol">:</span> <span class="hljs-title">EventLog</span>) (address<span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">RollbackError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L551"></a><span class="ln"> 551</span>    <span class="hljs-keyword">match</span> hasOpenConflict log address <span class="hljs-keyword">with</span>
<a id="L552"></a><span class="ln"> 552</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">RollbackError</span>.<span class="hljs-title">BlockedByOpenConflict</span> address)
<a id="L553"></a><span class="ln"> 553</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>()
<a id="L554"></a><span class="ln"> 554</span>  
<a id="L555"></a><span class="ln"> 555</span>  <span class="hljs-comment">/// Reproduce a file from `baseSource` by replaying an ordered list of</span>
<a id="L556"></a><span class="ln"> 556</span>  <span class="hljs-comment">/// (address, textAfter) writes, exactly the shape `TweakApplied`/</span>
<a id="L557"></a><span class="ln"> 557</span>  <span class="hljs-comment">/// `TweakSaved` carry. Re-resolves the address at each step against the</span>
<a id="L558"></a><span class="ln"> 558</span>  <span class="hljs-comment">/// EVOLVING source, so a write that landed after a reformat still finds its</span>
<a id="L559"></a><span class="ln"> 559</span>  <span class="hljs-comment">/// target the same way the real save did.</span>
<a id="L560"></a><span class="ln"> 560</span>  <span class="hljs-keyword">let</span> replay (baseSource<span class="hljs-symbol">:</span> string) (ops<span class="hljs-symbol">:</span> (<span class="hljs-title">TweakAddress</span> <span class="hljs-symbol">*</span> string) list) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">ResolveError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L561"></a><span class="ln"> 561</span>    ops
<a id="L562"></a><span class="ln"> 562</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold
<a id="L563"></a><span class="ln"> 563</span>      (<span class="hljs-keyword">fun</span> acc (addr, after) <span class="hljs-symbol">-&gt;</span>
<a id="L564"></a><span class="ln"> 564</span>        acc
<a id="L565"></a><span class="ln"> 565</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.bind (<span class="hljs-keyword">fun</span> src <span class="hljs-symbol">-&gt;</span>
<a id="L566"></a><span class="ln"> 566</span>          <span class="hljs-keyword">match</span> resolve src addr <span class="hljs-keyword">with</span>
<a id="L567"></a><span class="ln"> 567</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> e
<a id="L568"></a><span class="ln"> 568</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> resolved <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(replaceRange src resolved.<span class="hljs-title">Range</span> after)))
<a id="L569"></a><span class="ln"> 569</span>      (<span class="hljs-title">Ok</span> baseSource)
<a id="L570"></a><span class="ln"> 570</span>  
<a id="L571"></a><span class="ln"> 571</span>  <span class="hljs-comment">// ── undo / redo cursor ──</span>
<a id="L572"></a><span class="ln"> 572</span>  
<a id="L573"></a><span class="ln"> 573</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L574"></a><span class="ln"> 574</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">UndoCursor</span> <span class="hljs-symbol">=</span>
<a id="L575"></a><span class="ln"> 575</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AtHead</span>
<a id="L576"></a><span class="ln"> 576</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">At</span> <span class="hljs-keyword">of</span> eventId<span class="hljs-symbol">:</span> int
<a id="L577"></a><span class="ln"> 577</span>    <span class="hljs-comment">/// Asked to go further back than compaction kept. Named honestly instead</span>
<a id="L578"></a><span class="ln"> 578</span>    <span class="hljs-comment">/// of clamping to a value that would be wrong.</span>
<a id="L579"></a><span class="ln"> 579</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Compacted</span> <span class="hljs-keyword">of</span> oldestAvailable<span class="hljs-symbol">:</span> int
<a id="L580"></a><span class="ln"> 580</span>  
<a id="L581"></a><span class="ln"> 581</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L582"></a><span class="ln"> 582</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">UndoCursor</span> <span class="hljs-symbol">=</span>
<a id="L583"></a><span class="ln"> 583</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> undoableIds (events<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> list) <span class="hljs-symbol">:</span> int list <span class="hljs-symbol">=</span>
<a id="L584"></a><span class="ln"> 584</span>      events
<a id="L585"></a><span class="ln"> 585</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L586"></a><span class="ln"> 586</span>        <span class="hljs-keyword">match</span> e.<span class="hljs-title">Event</span> <span class="hljs-keyword">with</span>
<a id="L587"></a><span class="ln"> 587</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakApplied</span> _
<a id="L588"></a><span class="ln"> 588</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakSaved</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> e.<span class="hljs-title">Id</span>
<a id="L589"></a><span class="ln"> 589</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L590"></a><span class="ln"> 590</span>  
<a id="L591"></a><span class="ln"> 591</span>    <span class="hljs-comment">/// Move one step further into the past: from `AtHead`, the most recent</span>
<a id="L592"></a><span class="ln"> 592</span>    <span class="hljs-comment">/// op; from `At id`, the op just BEFORE `id`; from the oldest op (or</span>
<a id="L593"></a><span class="ln"> 593</span>    <span class="hljs-comment">/// already `Compacted`), report the boundary honestly rather than</span>
<a id="L594"></a><span class="ln"> 594</span>    <span class="hljs-comment">/// pretending there&#39;s somewhere further to go.</span>
<a id="L595"></a><span class="ln"> 595</span>    <span class="hljs-keyword">let</span> undo (log<span class="hljs-symbol">:</span> <span class="hljs-title">EventLog</span>) (cursor<span class="hljs-symbol">:</span> <span class="hljs-title">UndoCursor</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">UndoCursor</span> <span class="hljs-symbol">=</span>
<a id="L596"></a><span class="ln"> 596</span>      <span class="hljs-keyword">let</span> ids <span class="hljs-symbol">=</span> undoableIds log.<span class="hljs-title">Events</span>
<a id="L597"></a><span class="ln"> 597</span>      <span class="hljs-keyword">match</span> cursor <span class="hljs-keyword">with</span>
<a id="L598"></a><span class="ln"> 598</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">UndoCursor</span>.<span class="hljs-title">Compacted</span> oldest <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UndoCursor</span>.<span class="hljs-title">Compacted</span> oldest
<a id="L599"></a><span class="ln"> 599</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">UndoCursor</span>.<span class="hljs-title">AtHead</span> <span class="hljs-symbol">-&gt;</span>
<a id="L600"></a><span class="ln"> 600</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">List</span>.tryLast ids <span class="hljs-keyword">with</span>
<a id="L601"></a><span class="ln"> 601</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> last <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UndoCursor</span>.<span class="hljs-title">At</span> last
<a id="L602"></a><span class="ln"> 602</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UndoCursor</span>.<span class="hljs-title">AtHead</span>
<a id="L603"></a><span class="ln"> 603</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">UndoCursor</span>.<span class="hljs-title">At</span> id <span class="hljs-symbol">-&gt;</span>
<a id="L604"></a><span class="ln"> 604</span>        <span class="hljs-keyword">match</span> ids <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFindIndex ((<span class="hljs-symbol">=</span>) id) <span class="hljs-keyword">with</span>
<a id="L605"></a><span class="ln"> 605</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UndoCursor</span>.<span class="hljs-title">Compacted</span> ids.[<span class="hljs-number">0</span>]
<a id="L606"></a><span class="ln"> 606</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> i <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UndoCursor</span>.<span class="hljs-title">At</span> ids.[i <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>]
<a id="L607"></a><span class="ln"> 607</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UndoCursor</span>.<span class="hljs-title">AtHead</span>
<a id="L608"></a><span class="ln"> 608</span>  
<a id="L609"></a><span class="ln"> 609</span>    <span class="hljs-keyword">let</span> redo (log<span class="hljs-symbol">:</span> <span class="hljs-title">EventLog</span>) (cursor<span class="hljs-symbol">:</span> <span class="hljs-title">UndoCursor</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">UndoCursor</span> <span class="hljs-symbol">=</span>
<a id="L610"></a><span class="ln"> 610</span>      <span class="hljs-keyword">let</span> ids <span class="hljs-symbol">=</span> undoableIds log.<span class="hljs-title">Events</span>
<a id="L611"></a><span class="ln"> 611</span>      <span class="hljs-keyword">match</span> cursor <span class="hljs-keyword">with</span>
<a id="L612"></a><span class="ln"> 612</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">UndoCursor</span>.<span class="hljs-title">At</span> id <span class="hljs-symbol">-&gt;</span>
<a id="L613"></a><span class="ln"> 613</span>        <span class="hljs-keyword">match</span> ids <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFindIndex ((<span class="hljs-symbol">=</span>) id) <span class="hljs-keyword">with</span>
<a id="L614"></a><span class="ln"> 614</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> i <span class="hljs-keyword">when</span> i <span class="hljs-symbol">+</span> <span class="hljs-number">1</span> <span class="hljs-symbol">&lt;</span> ids.<span class="hljs-title">Length</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UndoCursor</span>.<span class="hljs-title">At</span> ids.[i <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>]
<a id="L615"></a><span class="ln"> 615</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UndoCursor</span>.<span class="hljs-title">AtHead</span>
<a id="L616"></a><span class="ln"> 616</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> cursor
<a id="L617"></a><span class="ln"> 617</span>  
<a id="L618"></a><span class="ln"> 618</span>  <span class="hljs-comment">/// Why `performUndo`/`performRedo` couldn&#39;t move.</span>
<a id="L619"></a><span class="ln"> 619</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L620"></a><span class="ln"> 620</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">HistoryMoveError</span> <span class="hljs-symbol">=</span>
<a id="L621"></a><span class="ln"> 621</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NothingToUndo</span>
<a id="L622"></a><span class="ln"> 622</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NothingToRedo</span>
<a id="L623"></a><span class="ln"> 623</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">PastRetentionWindow</span> <span class="hljs-keyword">of</span> oldestAvailable<span class="hljs-symbol">:</span> int
<a id="L624"></a><span class="ln"> 624</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Blocked</span> <span class="hljs-keyword">of</span> <span class="hljs-title">RollbackError</span>
<a id="L625"></a><span class="ln"> 625</span>    <span class="hljs-comment">/// The address changed since the op this move targets, the same</span>
<a id="L626"></a><span class="ln"> 626</span>    <span class="hljs-comment">/// three-version shape `RollbackOutcome.Conflict` carries.</span>
<a id="L627"></a><span class="ln"> 627</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Diverged</span> <span class="hljs-keyword">of</span> wrote<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> now<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> before<span class="hljs-symbol">:</span> string
<a id="L628"></a><span class="ln"> 628</span>  
<a id="L629"></a><span class="ln"> 629</span>  <span class="hljs-comment">/// Move the cursor back one step AND perform the real rollback: the</span>
<a id="L630"></a><span class="ln"> 630</span>  <span class="hljs-comment">/// compound action Ctrl+Z is, in one call. Storage stays append-only,</span>
<a id="L631"></a><span class="ln"> 631</span>  <span class="hljs-comment">/// this appends exactly one `RolledBack` event, it never rewrites</span>
<a id="L632"></a><span class="ln"> 632</span>  <span class="hljs-comment">/// anything already in the log.</span>
<a id="L633"></a><span class="ln"> 633</span>  <span class="hljs-keyword">let</span> performUndo
<a id="L634"></a><span class="ln"> 634</span>    (log<span class="hljs-symbol">:</span> <span class="hljs-title">EventLog</span>)
<a id="L635"></a><span class="ln"> 635</span>    (snapshot<span class="hljs-symbol">:</span> <span class="hljs-title">Snapshot</span>)
<a id="L636"></a><span class="ln"> 636</span>    (cursor<span class="hljs-symbol">:</span> <span class="hljs-title">UndoCursor</span>)
<a id="L637"></a><span class="ln"> 637</span>    (currentSource<span class="hljs-symbol">:</span> string)
<a id="L638"></a><span class="ln"> 638</span>    (at<span class="hljs-symbol">:</span> int64)
<a id="L639"></a><span class="ln"> 639</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">EventLog</span> <span class="hljs-symbol">*</span> <span class="hljs-title">UndoCursor</span> <span class="hljs-symbol">*</span> string, <span class="hljs-title">HistoryMoveError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L640"></a><span class="ln"> 640</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">UndoCursor</span>.undo log cursor <span class="hljs-keyword">with</span>
<a id="L641"></a><span class="ln"> 641</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UndoCursor</span>.<span class="hljs-title">AtHead</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-title">HistoryMoveError</span>.<span class="hljs-title">NothingToUndo</span>
<a id="L642"></a><span class="ln"> 642</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UndoCursor</span>.<span class="hljs-title">Compacted</span> oldest <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">HistoryMoveError</span>.<span class="hljs-title">PastRetentionWindow</span> oldest)
<a id="L643"></a><span class="ln"> 643</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UndoCursor</span>.<span class="hljs-title">At</span> id <span class="hljs-keyword">as</span> newCursor <span class="hljs-symbol">-&gt;</span>
<a id="L644"></a><span class="ln"> 644</span>      <span class="hljs-keyword">match</span> rollback log snapshot id currentSource <span class="hljs-keyword">with</span>
<a id="L645"></a><span class="ln"> 645</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">HistoryMoveError</span>.<span class="hljs-title">Blocked</span> e)
<a id="L646"></a><span class="ln"> 646</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>(<span class="hljs-title">RollbackOutcome</span>.<span class="hljs-title">Conflict</span>(wrote, now, before)) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">HistoryMoveError</span>.<span class="hljs-title">Diverged</span>(wrote, now, before))
<a id="L647"></a><span class="ln"> 647</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>(<span class="hljs-title">RollbackOutcome</span>.<span class="hljs-title">Applied</span> newSource) <span class="hljs-symbol">-&gt;</span>
<a id="L648"></a><span class="ln"> 648</span>        <span class="hljs-keyword">let</span> log&#39;, _ <span class="hljs-symbol">=</span> <span class="hljs-title">EventLog</span>.append log at (<span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">RolledBack</span> id)
<a id="L649"></a><span class="ln"> 649</span>        <span class="hljs-title">Ok</span>(log&#39;, newCursor, newSource)
<a id="L650"></a><span class="ln"> 650</span>  
<a id="L651"></a><span class="ln"> 651</span>  <span class="hljs-comment">/// Move the cursor forward one step AND perform the reapply: the compound</span>
<a id="L652"></a><span class="ln"> 652</span>  <span class="hljs-comment">/// action redo is. Implemented as rolling back the MOST RECENT</span>
<a id="L653"></a><span class="ln"> 653</span>  <span class="hljs-comment">/// `RolledBack` that targeted the op the cursor is currently sitting on,</span>
<a id="L654"></a><span class="ln"> 654</span>  <span class="hljs-comment">/// `effectOf` flips that rollback&#39;s own before/after, so &quot;rolling back a</span>
<a id="L655"></a><span class="ln"> 655</span>  <span class="hljs-comment">/// rollback&quot; already means &quot;put the tweak back&quot;. Still append-only: this</span>
<a id="L656"></a><span class="ln"> 656</span>  <span class="hljs-comment">/// appends a SECOND `RolledBack`, on top of the first, never edits it.</span>
<a id="L657"></a><span class="ln"> 657</span>  <span class="hljs-keyword">let</span> performRedo
<a id="L658"></a><span class="ln"> 658</span>    (log<span class="hljs-symbol">:</span> <span class="hljs-title">EventLog</span>)
<a id="L659"></a><span class="ln"> 659</span>    (snapshot<span class="hljs-symbol">:</span> <span class="hljs-title">Snapshot</span>)
<a id="L660"></a><span class="ln"> 660</span>    (cursor<span class="hljs-symbol">:</span> <span class="hljs-title">UndoCursor</span>)
<a id="L661"></a><span class="ln"> 661</span>    (currentSource<span class="hljs-symbol">:</span> string)
<a id="L662"></a><span class="ln"> 662</span>    (at<span class="hljs-symbol">:</span> int64)
<a id="L663"></a><span class="ln"> 663</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">EventLog</span> <span class="hljs-symbol">*</span> <span class="hljs-title">UndoCursor</span> <span class="hljs-symbol">*</span> string, <span class="hljs-title">HistoryMoveError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L664"></a><span class="ln"> 664</span>    <span class="hljs-keyword">match</span> cursor <span class="hljs-keyword">with</span>
<a id="L665"></a><span class="ln"> 665</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UndoCursor</span>.<span class="hljs-title">At</span> undoneId <span class="hljs-symbol">-&gt;</span>
<a id="L666"></a><span class="ln"> 666</span>      <span class="hljs-keyword">let</span> mostRecentUndoOfIt <span class="hljs-symbol">=</span>
<a id="L667"></a><span class="ln"> 667</span>        log.<span class="hljs-title">Events</span>
<a id="L668"></a><span class="ln"> 668</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">match</span> e.<span class="hljs-title">Event</span> <span class="hljs-keyword">with</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">RolledBack</span> t <span class="hljs-symbol">-&gt;</span> t <span class="hljs-symbol">=</span> undoneId <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>)
<a id="L669"></a><span class="ln"> 669</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryLast
<a id="L670"></a><span class="ln"> 670</span>      <span class="hljs-keyword">match</span> mostRecentUndoOfIt <span class="hljs-keyword">with</span>
<a id="L671"></a><span class="ln"> 671</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-title">HistoryMoveError</span>.<span class="hljs-title">NothingToRedo</span>
<a id="L672"></a><span class="ln"> 672</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> rolledBackEvent <span class="hljs-symbol">-&gt;</span>
<a id="L673"></a><span class="ln"> 673</span>        <span class="hljs-keyword">match</span> rollback log snapshot rolledBackEvent.<span class="hljs-title">Id</span> currentSource <span class="hljs-keyword">with</span>
<a id="L674"></a><span class="ln"> 674</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">HistoryMoveError</span>.<span class="hljs-title">Blocked</span> e)
<a id="L675"></a><span class="ln"> 675</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>(<span class="hljs-title">RollbackOutcome</span>.<span class="hljs-title">Conflict</span>(wrote, now, before)) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">HistoryMoveError</span>.<span class="hljs-title">Diverged</span>(wrote, now, before))
<a id="L676"></a><span class="ln"> 676</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span>(<span class="hljs-title">RollbackOutcome</span>.<span class="hljs-title">Applied</span> newSource) <span class="hljs-symbol">-&gt;</span>
<a id="L677"></a><span class="ln"> 677</span>          <span class="hljs-keyword">let</span> log&#39;, _ <span class="hljs-symbol">=</span> <span class="hljs-title">EventLog</span>.append log at (<span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">RolledBack</span> rolledBackEvent.<span class="hljs-title">Id</span>)
<a id="L678"></a><span class="ln"> 678</span>          <span class="hljs-title">Ok</span>(log&#39;, <span class="hljs-title">UndoCursor</span>.redo log&#39; cursor, newSource)
<a id="L679"></a><span class="ln"> 679</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> <span class="hljs-title">HistoryMoveError</span>.<span class="hljs-title">NothingToRedo</span>
<a id="L680"></a><span class="ln"> 680</span>  
<a id="L681"></a><span class="ln"> 681</span>  <span class="hljs-comment">// ── compaction: bounded growth ──</span>
<a id="L682"></a><span class="ln"> 682</span>  
<a id="L683"></a><span class="ln"> 683</span>  <span class="hljs-comment">/// The projection from a snapshot plus whatever tail comes after it, must</span>
<a id="L684"></a><span class="ln"> 684</span>  <span class="hljs-comment">/// equal `project` over the full, uncompacted stream for every address the</span>
<a id="L685"></a><span class="ln"> 685</span>  <span class="hljs-comment">/// snapshot+tail can still answer for.</span>
<a id="L686"></a><span class="ln"> 686</span>  <span class="hljs-keyword">let</span> projectFromSnapshot (snapshot<span class="hljs-symbol">:</span> <span class="hljs-title">Snapshot</span>) (tail<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">Projection</span> <span class="hljs-symbol">=</span>
<a id="L687"></a><span class="ln"> 687</span>    <span class="hljs-keyword">let</span> lookup id <span class="hljs-symbol">=</span> effectOf (<span class="hljs-keyword">fun</span> oid <span class="hljs-symbol">-&gt;</span> snapshot.<span class="hljs-title">Origins</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind oid) tail id
<a id="L688"></a><span class="ln"> 688</span>    foldEvents lookup snapshot.<span class="hljs-title">Projection</span> tail
<a id="L689"></a><span class="ln"> 689</span>  
<a id="L690"></a><span class="ln"> 690</span>  <span class="hljs-comment">/// Named retention rules, as data, see `whyKept` for the query that</span>
<a id="L691"></a><span class="ln"> 691</span>  <span class="hljs-comment">/// explains, per event, which rule (if any) is protecting it.</span>
<a id="L692"></a><span class="ln"> 692</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">RetentionPolicy</span> <span class="hljs-symbol">=</span>
<a id="L693"></a><span class="ln"> 693</span>    { <span class="hljs-title">UndoWindow</span><span class="hljs-symbol">:</span> int
<a id="L694"></a><span class="ln"> 694</span>      <span class="hljs-title">MaxEvents</span><span class="hljs-symbol">:</span> int
<a id="L695"></a><span class="ln"> 695</span>      <span class="hljs-title">MaxBytes</span><span class="hljs-symbol">:</span> int64 }
<a id="L696"></a><span class="ln"> 696</span>  
<a id="L697"></a><span class="ln"> 697</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L698"></a><span class="ln"> 698</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">RetentionPolicy</span> <span class="hljs-symbol">=</span>
<a id="L699"></a><span class="ln"> 699</span>    <span class="hljs-keyword">let</span> defaults <span class="hljs-symbol">:</span> <span class="hljs-title">RetentionPolicy</span> <span class="hljs-symbol">=</span>
<a id="L700"></a><span class="ln"> 700</span>      { <span class="hljs-title">UndoWindow</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TweakLogLimits</span>.undoWindow
<a id="L701"></a><span class="ln"> 701</span>        <span class="hljs-title">MaxEvents</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TweakLogLimits</span>.maxEventsPerSession
<a id="L702"></a><span class="ln"> 702</span>        <span class="hljs-title">MaxBytes</span> <span class="hljs-symbol">=</span> <span class="hljs-title">TweakLogLimits</span>.maxBytesPerSession }
<a id="L703"></a><span class="ln"> 703</span>  
<a id="L704"></a><span class="ln"> 704</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L705"></a><span class="ln"> 705</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">KeepReason</span> <span class="hljs-symbol">=</span>
<a id="L706"></a><span class="ln"> 706</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WithinUndoWindow</span>
<a id="L707"></a><span class="ln"> 707</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OpenConflict</span>
<a id="L708"></a><span class="ln"> 708</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UnsavedTweak</span>
<a id="L709"></a><span class="ln"> 709</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NamedPreset</span>
<a id="L710"></a><span class="ln"> 710</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Compactable</span>
<a id="L711"></a><span class="ln"> 711</span>  
<a id="L712"></a><span class="ln"> 712</span>  <span class="hljs-comment">/// Why compaction would (or wouldn&#39;t) fold this specific event into the</span>
<a id="L713"></a><span class="ln"> 713</span>  <span class="hljs-comment">/// snapshot right now, given the CURRENT projection. A pure query, nothing</span>
<a id="L714"></a><span class="ln"> 714</span>  <span class="hljs-comment">/// here mutates anything, so a caller (or a test) can ask &quot;why is this</span>
<a id="L715"></a><span class="ln"> 715</span>  <span class="hljs-comment">/// still here?&quot; without re-deriving compaction&#39;s own logic.</span>
<a id="L716"></a><span class="ln"> 716</span>  <span class="hljs-comment">///</span>
<a id="L717"></a><span class="ln"> 717</span>  <span class="hljs-comment">/// Sees across any number of compaction rounds: the dirty/conflict check</span>
<a id="L718"></a><span class="ln"> 718</span>  <span class="hljs-comment">/// folds `fullEvents` (whatever tail THIS round is looking at) starting</span>
<a id="L719"></a><span class="ln"> 719</span>  <span class="hljs-comment">/// from `snapshot.Projection`, not from empty, so an address&#39;s state from</span>
<a id="L720"></a><span class="ln"> 720</span>  <span class="hljs-comment">/// every EARLIER round is already baked into the seed. And a `RolledBack`</span>
<a id="L721"></a><span class="ln"> 721</span>  <span class="hljs-comment">/// in `fullEvents` whose target crossed an earlier round&#39;s boundary</span>
<a id="L722"></a><span class="ln"> 722</span>  <span class="hljs-comment">/// resolves through the same `effectOf` fallback to `snapshot.Origins`</span>
<a id="L723"></a><span class="ln"> 723</span>  <span class="hljs-comment">/// every other resolution in this module uses, so a rollback that</span>
<a id="L724"></a><span class="ln"> 724</span>  <span class="hljs-comment">/// genuinely cleaned an address (however many rounds ago its target was</span>
<a id="L725"></a><span class="ln"> 725</span>  <span class="hljs-comment">/// compacted) is never mistaken for a no-op. `compact` and this diagnostic</span>
<a id="L726"></a><span class="ln"> 726</span>  <span class="hljs-comment">/// query agree by construction now, both go through the identical</span>
<a id="L727"></a><span class="ln"> 727</span>  <span class="hljs-comment">/// `effectOf fallback` resolution.</span>
<a id="L728"></a><span class="ln"> 728</span>  <span class="hljs-keyword">let</span> whyKept
<a id="L729"></a><span class="ln"> 729</span>    (policy<span class="hljs-symbol">:</span> <span class="hljs-title">RetentionPolicy</span>)
<a id="L730"></a><span class="ln"> 730</span>    (snapshot<span class="hljs-symbol">:</span> <span class="hljs-title">Snapshot</span>)
<a id="L731"></a><span class="ln"> 731</span>    (fullEvents<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> list)
<a id="L732"></a><span class="ln"> 732</span>    (presetAddresses<span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TweakAddress</span><span class="hljs-symbol">&gt;</span>)
<a id="L733"></a><span class="ln"> 733</span>    (e<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span>)
<a id="L734"></a><span class="ln"> 734</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">KeepReason</span> <span class="hljs-symbol">=</span>
<a id="L735"></a><span class="ln"> 735</span>    <span class="hljs-keyword">let</span> undoRetained <span class="hljs-symbol">=</span>
<a id="L736"></a><span class="ln"> 736</span>      fullEvents
<a id="L737"></a><span class="ln"> 737</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> ev <span class="hljs-symbol">-&gt;</span>
<a id="L738"></a><span class="ln"> 738</span>        <span class="hljs-keyword">match</span> ev.<span class="hljs-title">Event</span> <span class="hljs-keyword">with</span>
<a id="L739"></a><span class="ln"> 739</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakApplied</span> _
<a id="L740"></a><span class="ln"> 740</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakSaved</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> ev.<span class="hljs-title">Id</span>
<a id="L741"></a><span class="ln"> 741</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L742"></a><span class="ln"> 742</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.rev
<a id="L743"></a><span class="ln"> 743</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.truncate policy.<span class="hljs-title">UndoWindow</span>
<a id="L744"></a><span class="ln"> 744</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofList
<a id="L745"></a><span class="ln"> 745</span>    <span class="hljs-keyword">match</span> undoRetained.<span class="hljs-title">Contains</span> e.<span class="hljs-title">Id</span> <span class="hljs-keyword">with</span>
<a id="L746"></a><span class="ln"> 746</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">KeepReason</span>.<span class="hljs-title">WithinUndoWindow</span>
<a id="L747"></a><span class="ln"> 747</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L748"></a><span class="ln"> 748</span>      <span class="hljs-keyword">let</span> lookup id <span class="hljs-symbol">=</span> effectOf (<span class="hljs-keyword">fun</span> oid <span class="hljs-symbol">-&gt;</span> snapshot.<span class="hljs-title">Origins</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind oid) fullEvents id
<a id="L749"></a><span class="ln"> 749</span>      <span class="hljs-keyword">let</span> p <span class="hljs-symbol">=</span> foldEvents lookup snapshot.<span class="hljs-title">Projection</span> fullEvents
<a id="L750"></a><span class="ln"> 750</span>      <span class="hljs-keyword">match</span> addressOf e.<span class="hljs-title">Event</span> <span class="hljs-keyword">with</span>
<a id="L751"></a><span class="ln"> 751</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> a <span class="hljs-keyword">when</span> p.<span class="hljs-title">OpenConflicts</span>.<span class="hljs-title">Contains</span> a <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">KeepReason</span>.<span class="hljs-title">OpenConflict</span>
<a id="L752"></a><span class="ln"> 752</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> a <span class="hljs-keyword">when</span> (<span class="hljs-title">Projection</span>.dirtySet p).<span class="hljs-title">Contains</span> a <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">KeepReason</span>.<span class="hljs-title">UnsavedTweak</span>
<a id="L753"></a><span class="ln"> 753</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> a <span class="hljs-keyword">when</span> presetAddresses.<span class="hljs-title">Contains</span> a <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">KeepReason</span>.<span class="hljs-title">NamedPreset</span>
<a id="L754"></a><span class="ln"> 754</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">KeepReason</span>.<span class="hljs-title">Compactable</span>
<a id="L755"></a><span class="ln"> 755</span>  
<a id="L756"></a><span class="ln"> 756</span>  <span class="hljs-comment">/// Fold the longest PREFIX of `events` that&#39;s safe to compact into</span>
<a id="L757"></a><span class="ln"> 757</span>  <span class="hljs-comment">/// `snapshot`, stopping at the first event `whyKept` says must stay,</span>
<a id="L758"></a><span class="ln"> 758</span>  <span class="hljs-comment">/// never past it, so compaction can never drop something it must keep</span>
<a id="L759"></a><span class="ln"> 759</span>  <span class="hljs-comment">/// while leaving an earlier, less-important copy of it compacted away.</span>
<a id="L760"></a><span class="ln"> 760</span>  <span class="hljs-comment">/// Returns the advanced snapshot and the retained tail (everything from</span>
<a id="L761"></a><span class="ln"> 761</span>  <span class="hljs-comment">/// the first must-keep event onward, unchanged).</span>
<a id="L762"></a><span class="ln"> 762</span>  <span class="hljs-keyword">let</span> compact
<a id="L763"></a><span class="ln"> 763</span>    (snapshot<span class="hljs-symbol">:</span> <span class="hljs-title">Snapshot</span>)
<a id="L764"></a><span class="ln"> 764</span>    (events<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> list)
<a id="L765"></a><span class="ln"> 765</span>    (policy<span class="hljs-symbol">:</span> <span class="hljs-title">RetentionPolicy</span>)
<a id="L766"></a><span class="ln"> 766</span>    (presetAddresses<span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TweakAddress</span><span class="hljs-symbol">&gt;</span>)
<a id="L767"></a><span class="ln"> 767</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Snapshot</span> <span class="hljs-symbol">*</span> <span class="hljs-title">LoggedEvent</span> list <span class="hljs-symbol">=</span>
<a id="L768"></a><span class="ln"> 768</span>    <span class="hljs-keyword">let</span> mustKeep (e<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span>) <span class="hljs-symbol">=</span> whyKept policy snapshot events presetAddresses e <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-title">KeepReason</span>.<span class="hljs-title">Compactable</span>
<a id="L769"></a><span class="ln"> 769</span>    <span class="hljs-keyword">let</span> splitIndex <span class="hljs-symbol">=</span> events <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFindIndex mustKeep <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue events.<span class="hljs-title">Length</span>
<a id="L770"></a><span class="ln"> 770</span>    <span class="hljs-keyword">match</span> splitIndex <span class="hljs-keyword">with</span>
<a id="L771"></a><span class="ln"> 771</span>    <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> snapshot, events
<a id="L772"></a><span class="ln"> 772</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L773"></a><span class="ln"> 773</span>      <span class="hljs-keyword">let</span> compactedAway, tail <span class="hljs-symbol">=</span> events <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.splitAt splitIndex
<a id="L774"></a><span class="ln"> 774</span>      <span class="hljs-keyword">let</span> fallback id <span class="hljs-symbol">=</span> snapshot.<span class="hljs-title">Origins</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind id
<a id="L775"></a><span class="ln"> 775</span>      <span class="hljs-keyword">let</span> lookup id <span class="hljs-symbol">=</span> effectOf fallback compactedAway id
<a id="L776"></a><span class="ln"> 776</span>      <span class="hljs-keyword">let</span> newProjection <span class="hljs-symbol">=</span> foldEvents lookup snapshot.<span class="hljs-title">Projection</span> compactedAway
<a id="L777"></a><span class="ln"> 777</span>      <span class="hljs-keyword">let</span> newOrigins <span class="hljs-symbol">=</span>
<a id="L778"></a><span class="ln"> 778</span>        compactedAway
<a id="L779"></a><span class="ln"> 779</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> effectOf fallback compactedAway e.<span class="hljs-title">Id</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> o <span class="hljs-symbol">-&gt;</span> e.<span class="hljs-title">Id</span>, o))
<a id="L780"></a><span class="ln"> 780</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold (<span class="hljs-keyword">fun</span> m (id, o) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Map</span>.add id o m) snapshot.<span class="hljs-title">Origins</span>
<a id="L781"></a><span class="ln"> 781</span>      <span class="hljs-keyword">let</span> newUpTo <span class="hljs-symbol">=</span> compactedAway <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.last <span class="hljs-symbol">|&gt;</span> _.<span class="hljs-title">Id</span>
<a id="L782"></a><span class="ln"> 782</span>      { <span class="hljs-title">UpToEventId</span> <span class="hljs-symbol">=</span> newUpTo; <span class="hljs-title">Fingerprint</span> <span class="hljs-symbol">=</span> snapshot.<span class="hljs-title">Fingerprint</span>; <span class="hljs-title">Projection</span> <span class="hljs-symbol">=</span> newProjection; <span class="hljs-title">Origins</span> <span class="hljs-symbol">=</span> newOrigins }, tail
<a id="L783"></a><span class="ln"> 783</span>  
<a id="L784"></a><span class="ln"> 784</span>  <span class="hljs-comment">/// When compaction is even allowed to run. `OnSessionClose` (the default):</span>
<a id="L785"></a><span class="ln"> 785</span>  <span class="hljs-comment">/// while a session is live, the events are the only truth, and it</span>
<a id="L786"></a><span class="ln"> 786</span>  <span class="hljs-comment">/// compacts to a versioned snapshot only when the session closes.</span>
<a id="L787"></a><span class="ln"> 787</span>  <span class="hljs-comment">/// `LiveOnBudget`: today&#39;s behavior, compacts as soon as the budget is</span>
<a id="L788"></a><span class="ln"> 788</span>  <span class="hljs-comment">/// crossed, even mid-session.</span>
<a id="L789"></a><span class="ln"> 789</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L790"></a><span class="ln"> 790</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">CompactionMode</span> <span class="hljs-symbol">=</span>
<a id="L791"></a><span class="ln"> 791</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OnSessionClose</span>
<a id="L792"></a><span class="ln"> 792</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">LiveOnBudget</span>
<a id="L793"></a><span class="ln"> 793</span>  
<a id="L794"></a><span class="ln"> 794</span>  <span class="hljs-comment">/// One named place for every tunable this module reads, instead of a</span>
<a id="L795"></a><span class="ln"> 795</span>  <span class="hljs-comment">/// value picked on the spot at each call site.</span>
<a id="L796"></a><span class="ln"> 796</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">TweakLogSettings</span> <span class="hljs-symbol">=</span>
<a id="L797"></a><span class="ln"> 797</span>    { <span class="hljs-title">CompactionMode</span><span class="hljs-symbol">:</span> <span class="hljs-title">CompactionMode</span>
<a id="L798"></a><span class="ln"> 798</span>      <span class="hljs-title">ReplayScope</span><span class="hljs-symbol">:</span> <span class="hljs-title">ReplayScope</span>
<a id="L799"></a><span class="ln"> 799</span>      <span class="hljs-title">Retention</span><span class="hljs-symbol">:</span> <span class="hljs-title">RetentionPolicy</span> }
<a id="L800"></a><span class="ln"> 800</span>  
<a id="L801"></a><span class="ln"> 801</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L802"></a><span class="ln"> 802</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">TweakLogSettings</span> <span class="hljs-symbol">=</span>
<a id="L803"></a><span class="ln"> 803</span>    <span class="hljs-keyword">let</span> defaults <span class="hljs-symbol">:</span> <span class="hljs-title">TweakLogSettings</span> <span class="hljs-symbol">=</span>
<a id="L804"></a><span class="ln"> 804</span>      { <span class="hljs-title">CompactionMode</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CompactionMode</span>.<span class="hljs-title">OnSessionClose</span>
<a id="L805"></a><span class="ln"> 805</span>        <span class="hljs-title">ReplayScope</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ReplayScope</span>.<span class="hljs-title">SageFsWritesOnly</span>
<a id="L806"></a><span class="ln"> 806</span>        <span class="hljs-title">Retention</span> <span class="hljs-symbol">=</span> <span class="hljs-title">RetentionPolicy</span>.defaults }
<a id="L807"></a><span class="ln"> 807</span>  
<a id="L808"></a><span class="ln"> 808</span>  <span class="hljs-comment">/// Whether THIS instant is due for a compaction pass, given `settings`.</span>
<a id="L809"></a><span class="ln"> 809</span>  <span class="hljs-comment">/// `OnSessionClose` never says yes, however far over budget the log is,</span>
<a id="L810"></a><span class="ln"> 810</span>  <span class="hljs-comment">/// a live session stays fully event-sourced by design; only</span>
<a id="L811"></a><span class="ln"> 811</span>  <span class="hljs-comment">/// `closeSession` ever compacts it. `LiveOnBudget` is the budget check</span>
<a id="L812"></a><span class="ln"> 812</span>  <span class="hljs-comment">/// this module always had.</span>
<a id="L813"></a><span class="ln"> 813</span>  <span class="hljs-keyword">let</span> shouldCompact (settings<span class="hljs-symbol">:</span> <span class="hljs-title">TweakLogSettings</span>) (encodedBytes<span class="hljs-symbol">:</span> int64) (eventCount<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L814"></a><span class="ln"> 814</span>    <span class="hljs-keyword">match</span> settings.<span class="hljs-title">CompactionMode</span> <span class="hljs-keyword">with</span>
<a id="L815"></a><span class="ln"> 815</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CompactionMode</span>.<span class="hljs-title">OnSessionClose</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L816"></a><span class="ln"> 816</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">CompactionMode</span>.<span class="hljs-title">LiveOnBudget</span> <span class="hljs-symbol">-&gt;</span> eventCount <span class="hljs-symbol">&gt;</span> settings.<span class="hljs-title">Retention</span>.<span class="hljs-title">MaxEvents</span> <span class="hljs-symbol">||</span> encodedBytes <span class="hljs-symbol">&gt;</span> settings.<span class="hljs-title">Retention</span>.<span class="hljs-title">MaxBytes</span>
<a id="L817"></a><span class="ln"> 817</span>  
<a id="L818"></a><span class="ln"> 818</span>  <span class="hljs-comment">/// Compact unconditionally, whatever `settings.CompactionMode` says, the</span>
<a id="L819"></a><span class="ln"> 819</span>  <span class="hljs-comment">/// one moment truth always becomes snapshot-plus-tail, a session ending.</span>
<a id="L820"></a><span class="ln"> 820</span>  <span class="hljs-keyword">let</span> closeSession
<a id="L821"></a><span class="ln"> 821</span>    (snapshot<span class="hljs-symbol">:</span> <span class="hljs-title">Snapshot</span>)
<a id="L822"></a><span class="ln"> 822</span>    (events<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> list)
<a id="L823"></a><span class="ln"> 823</span>    (settings<span class="hljs-symbol">:</span> <span class="hljs-title">TweakLogSettings</span>)
<a id="L824"></a><span class="ln"> 824</span>    (presetAddresses<span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TweakAddress</span><span class="hljs-symbol">&gt;</span>)
<a id="L825"></a><span class="ln"> 825</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">Snapshot</span> <span class="hljs-symbol">*</span> <span class="hljs-title">LoggedEvent</span> list <span class="hljs-symbol">=</span>
<a id="L826"></a><span class="ln"> 826</span>    compact snapshot events settings.<span class="hljs-title">Retention</span> presetAddresses
<a id="L827"></a><span class="ln"> 827</span>  
<a id="L828"></a><span class="ln"> 828</span>  <span class="hljs-comment">// ── observing a change outside SageFs&#39;s own writes, scope-aware ──</span>
<a id="L829"></a><span class="ln"> 829</span>  
<a id="L830"></a><span class="ln"> 830</span>  <span class="hljs-comment">/// Build the `UserEditObserved` event for a direct edit at `address`,</span>
<a id="L831"></a><span class="ln"> 831</span>  <span class="hljs-comment">/// carrying a whole-file snapshot only when `settings.ReplayScope` asks</span>
<a id="L832"></a><span class="ln"> 832</span>  <span class="hljs-comment">/// for one. Callers never branch on the scope themselves.</span>
<a id="L833"></a><span class="ln"> 833</span>  <span class="hljs-keyword">let</span> observeUserEdit
<a id="L834"></a><span class="ln"> 834</span>    (settings<span class="hljs-symbol">:</span> <span class="hljs-title">TweakLogSettings</span>)
<a id="L835"></a><span class="ln"> 835</span>    (_fileBefore<span class="hljs-symbol">:</span> string)
<a id="L836"></a><span class="ln"> 836</span>    (fileAfter<span class="hljs-symbol">:</span> string)
<a id="L837"></a><span class="ln"> 837</span>    (address<span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span>)
<a id="L838"></a><span class="ln"> 838</span>    (textNow<span class="hljs-symbol">:</span> string)
<a id="L839"></a><span class="ln"> 839</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">TweakLogEvent</span> <span class="hljs-symbol">=</span>
<a id="L840"></a><span class="ln"> 840</span>    <span class="hljs-keyword">let</span> content <span class="hljs-symbol">=</span>
<a id="L841"></a><span class="ln"> 841</span>      <span class="hljs-keyword">match</span> settings.<span class="hljs-title">ReplayScope</span> <span class="hljs-keyword">with</span>
<a id="L842"></a><span class="ln"> 842</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReplayScope</span>.<span class="hljs-title">SageFsWritesOnly</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FileContent</span>.<span class="hljs-title">NotRecorded</span> <span class="hljs-title">ReplayScope</span>.<span class="hljs-title">SageFsWritesOnly</span>
<a id="L843"></a><span class="ln"> 843</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReplayScope</span>.<span class="hljs-title">EverythingAsDiffs</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FileContent</span>.<span class="hljs-title">Recorded</span> fileAfter
<a id="L844"></a><span class="ln"> 844</span>    <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">UserEditObserved</span>(address, textNow, contentHash textNow, content)
<a id="L845"></a><span class="ln"> 845</span>  
<a id="L846"></a><span class="ln"> 846</span>  <span class="hljs-comment">/// A whole file as it was and as it is now.</span>
<a id="L847"></a><span class="ln"> 847</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">FileChange</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">FileBefore</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">FileAfter</span><span class="hljs-symbol">:</span> string }
<a id="L848"></a><span class="ln"> 848</span>  
<a id="L849"></a><span class="ln"> 849</span>  <span class="hljs-comment">/// Build the `ReformatObserved` event for a whitespace/comment-only</span>
<a id="L850"></a><span class="ln"> 850</span>  <span class="hljs-comment">/// change, carrying a whole-file snapshot only under `EverythingAsDiffs`.</span>
<a id="L851"></a><span class="ln"> 851</span>  <span class="hljs-keyword">let</span> observeReformat (settings<span class="hljs-symbol">:</span> <span class="hljs-title">TweakLogSettings</span>) (change<span class="hljs-symbol">:</span> <span class="hljs-title">FileChange</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">TweakLogEvent</span> <span class="hljs-symbol">=</span>
<a id="L852"></a><span class="ln"> 852</span>    <span class="hljs-keyword">let</span> content <span class="hljs-symbol">=</span>
<a id="L853"></a><span class="ln"> 853</span>      <span class="hljs-keyword">match</span> settings.<span class="hljs-title">ReplayScope</span> <span class="hljs-keyword">with</span>
<a id="L854"></a><span class="ln"> 854</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReplayScope</span>.<span class="hljs-title">SageFsWritesOnly</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FileContent</span>.<span class="hljs-title">NotRecorded</span> <span class="hljs-title">ReplayScope</span>.<span class="hljs-title">SageFsWritesOnly</span>
<a id="L855"></a><span class="ln"> 855</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReplayScope</span>.<span class="hljs-title">EverythingAsDiffs</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FileContent</span>.<span class="hljs-title">Recorded</span> change.<span class="hljs-title">FileAfter</span>
<a id="L856"></a><span class="ln"> 856</span>    <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ReformatObserved</span>(contentHash change.<span class="hljs-title">FileBefore</span>, contentHash change.<span class="hljs-title">FileAfter</span>, content)
<a id="L857"></a><span class="ln"> 857</span>  
<a id="L858"></a><span class="ln"> 858</span>  <span class="hljs-comment">/// Reproduces the WHOLE file, byte for byte, replaying every mutating</span>
<a id="L859"></a><span class="ln"> 859</span>  <span class="hljs-comment">/// event in order, only available under `ReplayScope.EverythingAsDiffs`:</span>
<a id="L860"></a><span class="ln"> 860</span>  <span class="hljs-comment">/// `TweakApplied`/`TweakSaved` replay the same way `replay` does (re-</span>
<a id="L861"></a><span class="ln"> 861</span>  <span class="hljs-comment">/// resolve the address, splice `after` in), and `UserEditObserved`/</span>
<a id="L862"></a><span class="ln"> 862</span>  <span class="hljs-comment">/// `ReformatObserved` replace the whole file with their carried</span>
<a id="L863"></a><span class="ln"> 863</span>  <span class="hljs-comment">/// `fileSnapshot` outright. Refuses, never guesses, the moment it meets</span>
<a id="L864"></a><span class="ln"> 864</span>  <span class="hljs-comment">/// an event with no snapshot to replay from (the `SageFsWritesOnly` shape).</span>
<a id="L865"></a><span class="ln"> 865</span>  <span class="hljs-comment">/// Why `replayWholeFile` couldn&#39;t reproduce the file.</span>
<a id="L866"></a><span class="ln"> 866</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L867"></a><span class="ln"> 867</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">WholeFileReplayError</span> <span class="hljs-symbol">=</span>
<a id="L868"></a><span class="ln"> 868</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AddressGone</span> <span class="hljs-keyword">of</span> address<span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span> <span class="hljs-symbol">*</span> reason<span class="hljs-symbol">:</span> <span class="hljs-title">ResolveError</span>
<a id="L869"></a><span class="ln"> 869</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">UnresolvableRollback</span> <span class="hljs-keyword">of</span> eventId<span class="hljs-symbol">:</span> int
<a id="L870"></a><span class="ln"> 870</span>    <span class="hljs-comment">/// The event was observed under `ReplayScope.SageFsWritesOnly`, so it</span>
<a id="L871"></a><span class="ln"> 871</span>    <span class="hljs-comment">/// carries no whole-file snapshot to replay from.</span>
<a id="L872"></a><span class="ln"> 872</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoSnapshot</span> <span class="hljs-keyword">of</span> address<span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span> option
<a id="L873"></a><span class="ln"> 873</span>  
<a id="L874"></a><span class="ln"> 874</span>  <span class="hljs-keyword">let</span> replayWholeFile (baseSource<span class="hljs-symbol">:</span> string) (events<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">WholeFileReplayError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L875"></a><span class="ln"> 875</span>    events
<a id="L876"></a><span class="ln"> 876</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold
<a id="L877"></a><span class="ln"> 877</span>      (<span class="hljs-keyword">fun</span> acc e <span class="hljs-symbol">-&gt;</span>
<a id="L878"></a><span class="ln"> 878</span>        acc
<a id="L879"></a><span class="ln"> 879</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.bind (<span class="hljs-keyword">fun</span> src <span class="hljs-symbol">-&gt;</span>
<a id="L880"></a><span class="ln"> 880</span>          <span class="hljs-keyword">match</span> e.<span class="hljs-title">Event</span> <span class="hljs-keyword">with</span>
<a id="L881"></a><span class="ln"> 881</span>          <span class="hljs-comment">// TweakApplied moves the LIVE value only, never the file, so it is</span>
<a id="L882"></a><span class="ln"> 882</span>          <span class="hljs-comment">// NOT replayed here on purpose: replaying it would write to disk</span>
<a id="L883"></a><span class="ln"> 883</span>          <span class="hljs-comment">// something that, in the real run, only ever lived in memory until</span>
<a id="L884"></a><span class="ln"> 884</span>          <span class="hljs-comment">// (if ever) a later TweakSaved actually wrote it. Only TweakSaved</span>
<a id="L885"></a><span class="ln"> 885</span>          <span class="hljs-comment">// and a rollback that legitimately touched disk (its hash check</span>
<a id="L886"></a><span class="ln"> 886</span>          <span class="hljs-comment">// already proved that) are file-affecting.</span>
<a id="L887"></a><span class="ln"> 887</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakApplied</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> src
<a id="L888"></a><span class="ln"> 888</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakSaved</span>(addr, _before, after, _, _) <span class="hljs-symbol">-&gt;</span>
<a id="L889"></a><span class="ln"> 889</span>            <span class="hljs-keyword">match</span> resolve src addr <span class="hljs-keyword">with</span>
<a id="L890"></a><span class="ln"> 890</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">WholeFileReplayError</span>.<span class="hljs-title">AddressGone</span>(addr, err))
<a id="L891"></a><span class="ln"> 891</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> resolved <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(replaceRange src resolved.<span class="hljs-title">Range</span> after)
<a id="L892"></a><span class="ln"> 892</span>          <span class="hljs-comment">// A rollback (an undo OR a redo, effectOf already flips the</span>
<a id="L893"></a><span class="ln"> 893</span>          <span class="hljs-comment">// direction) is itself a write, at THIS address, to THIS &quot;after&quot;,</span>
<a id="L894"></a><span class="ln"> 894</span>          <span class="hljs-comment">// replayed the same way an ordinary saved tweak&#39;s write is.</span>
<a id="L895"></a><span class="ln"> 895</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">RolledBack</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L896"></a><span class="ln"> 896</span>            <span class="hljs-keyword">match</span> effectOf (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>) events e.<span class="hljs-title">Id</span> <span class="hljs-keyword">with</span>
<a id="L897"></a><span class="ln"> 897</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">WholeFileReplayError</span>.<span class="hljs-title">UnresolvableRollback</span> e.<span class="hljs-title">Id</span>)
<a id="L898"></a><span class="ln"> 898</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span>(addr, _before, after) <span class="hljs-symbol">-&gt;</span>
<a id="L899"></a><span class="ln"> 899</span>              <span class="hljs-keyword">match</span> resolve src addr <span class="hljs-keyword">with</span>
<a id="L900"></a><span class="ln"> 900</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">WholeFileReplayError</span>.<span class="hljs-title">AddressGone</span>(addr, err))
<a id="L901"></a><span class="ln"> 901</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> resolved <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span>(replaceRange src resolved.<span class="hljs-title">Range</span> after)
<a id="L902"></a><span class="ln"> 902</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">UserEditObserved</span>(_, _, _, <span class="hljs-title">FileContent</span>.<span class="hljs-title">Recorded</span> fileAfter) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> fileAfter
<a id="L903"></a><span class="ln"> 903</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ReformatObserved</span>(_, _, <span class="hljs-title">FileContent</span>.<span class="hljs-title">Recorded</span> fileAfter) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> fileAfter
<a id="L904"></a><span class="ln"> 904</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">UserEditObserved</span>(addr, _, _, <span class="hljs-title">FileContent</span>.<span class="hljs-title">NotRecorded</span> _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">WholeFileReplayError</span>.<span class="hljs-title">NoSnapshot</span>(<span class="hljs-title">Some</span> addr))
<a id="L905"></a><span class="ln"> 905</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ReformatObserved</span>(_, _, <span class="hljs-title">FileContent</span>.<span class="hljs-title">NotRecorded</span> _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">WholeFileReplayError</span>.<span class="hljs-title">NoSnapshot</span> <span class="hljs-title">None</span>)
<a id="L906"></a><span class="ln"> 906</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> src))
<a id="L907"></a><span class="ln"> 907</span>      (<span class="hljs-title">Ok</span> baseSource)
<a id="L908"></a><span class="ln"> 908</span>  
<a id="L909"></a><span class="ln"> 909</span>  <span class="hljs-comment">// ── segment model: WHAT to write/delete. Real file IO plugs in behind this. ──</span>
<a id="L910"></a><span class="ln"> 910</span>  
<a id="L911"></a><span class="ln"> 911</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L912"></a><span class="ln"> 912</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SegmentOp</span> <span class="hljs-symbol">=</span>
<a id="L913"></a><span class="ln"> 913</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WriteSnapshot</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Snapshot</span>
<a id="L914"></a><span class="ln"> 914</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WriteTail</span> <span class="hljs-keyword">of</span> <span class="hljs-title">LoggedEvent</span> list
<a id="L915"></a><span class="ln"> 915</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DeleteSegment</span> <span class="hljs-keyword">of</span> label<span class="hljs-symbol">:</span> string
<a id="L916"></a><span class="ln"> 916</span>  
<a id="L917"></a><span class="ln"> 917</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">CompactionPlan</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Ops</span><span class="hljs-symbol">:</span> <span class="hljs-title">SegmentOp</span> list }
<a id="L918"></a><span class="ln"> 918</span>  
<a id="L919"></a><span class="ln"> 919</span>  <span class="hljs-comment">/// Compact, and describe it as a plan of segments to write/delete. Applying</span>
<a id="L920"></a><span class="ln"> 920</span>  <span class="hljs-comment">/// the plan (writing the new snapshot+tail segments, THEN deleting the old</span>
<a id="L921"></a><span class="ln"> 921</span>  <span class="hljs-comment">/// ones) is IO and lives behind `SegmentIO` below, this function only ever</span>
<a id="L922"></a><span class="ln"> 922</span>  <span class="hljs-comment">/// decides WHAT should happen.</span>
<a id="L923"></a><span class="ln"> 923</span>  <span class="hljs-keyword">let</span> planCompaction
<a id="L924"></a><span class="ln"> 924</span>    (snapshot<span class="hljs-symbol">:</span> <span class="hljs-title">Snapshot</span>)
<a id="L925"></a><span class="ln"> 925</span>    (events<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> list)
<a id="L926"></a><span class="ln"> 926</span>    (policy<span class="hljs-symbol">:</span> <span class="hljs-title">RetentionPolicy</span>)
<a id="L927"></a><span class="ln"> 927</span>    (presetAddresses<span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TweakAddress</span><span class="hljs-symbol">&gt;</span>)
<a id="L928"></a><span class="ln"> 928</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">CompactionPlan</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Snapshot</span> <span class="hljs-symbol">*</span> <span class="hljs-title">LoggedEvent</span> list <span class="hljs-symbol">=</span>
<a id="L929"></a><span class="ln"> 929</span>    <span class="hljs-keyword">let</span> newSnapshot, tail <span class="hljs-symbol">=</span> compact snapshot events policy presetAddresses
<a id="L930"></a><span class="ln"> 930</span>    <span class="hljs-keyword">let</span> plan <span class="hljs-symbol">=</span>
<a id="L931"></a><span class="ln"> 931</span>      { <span class="hljs-title">Ops</span> <span class="hljs-symbol">=</span>
<a id="L932"></a><span class="ln"> 932</span>          [ <span class="hljs-title">SegmentOp</span>.<span class="hljs-title">WriteSnapshot</span> newSnapshot
<a id="L933"></a><span class="ln"> 933</span>            <span class="hljs-title">SegmentOp</span>.<span class="hljs-title">WriteTail</span> tail
<a id="L934"></a><span class="ln"> 934</span>            <span class="hljs-title">SegmentOp</span>.<span class="hljs-title">DeleteSegment</span> <span class="hljs-string">&quot;old-snapshot-and-tail&quot;</span> ] }
<a id="L935"></a><span class="ln"> 935</span>    plan, newSnapshot, tail
<a id="L936"></a><span class="ln"> 936</span>  
<a id="L937"></a><span class="ln"> 937</span>  <span class="hljs-comment">/// The IO seam a real persistence layer plugs into: apply a plan&#39;s writes</span>
<a id="L938"></a><span class="ln"> 938</span>  <span class="hljs-comment">/// and deletes, reporting whether it committed as a whole. A real</span>
<a id="L939"></a><span class="ln"> 939</span>  <span class="hljs-comment">/// implementation writes the new segments, fsyncs, then deletes the old</span>
<a id="L940"></a><span class="ln"> 940</span>  <span class="hljs-comment">/// ones, so a crash mid-plan leaves either the pre-plan segments (nothing</span>
<a id="L941"></a><span class="ln"> 941</span>  <span class="hljs-comment">/// written yet, or a write in progress that never got renamed in) or the</span>
<a id="L942"></a><span class="ln"> 942</span>  <span class="hljs-comment">/// fully-written post-plan segments, never a mix. Nothing in this module</span>
<a id="L943"></a><span class="ln"> 943</span>  <span class="hljs-comment">/// calls it; it exists so that layer has a typed shape to implement against.</span>
<a id="L944"></a><span class="ln"> 944</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SegmentIO</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CompactionPlan</span> <span class="hljs-symbol">-&gt;</span> bool
<a id="L945"></a><span class="ln"> 945</span>  
<a id="L946"></a><span class="ln"> 946</span>  <span class="hljs-comment">/// The IO seam a file-level rollback falls back to when the structural</span>
<a id="L947"></a><span class="ln"> 947</span>  <span class="hljs-comment">/// inverse can&#39;t apply cleanly: a three-way merge of &quot;undo this change&quot;</span>
<a id="L948"></a><span class="ln"> 948</span>  <span class="hljs-comment">/// onto the file as it stands now, given the common ancestor</span>
<a id="L949"></a><span class="ln"> 949</span>  <span class="hljs-comment">/// (ours -&gt; theirs -&gt; baseText -&gt; merged-or-conflict). Real implementation</span>
<a id="L950"></a><span class="ln"> 950</span>  <span class="hljs-comment">/// is `git merge-file`; this module never calls it.</span>
<a id="L951"></a><span class="ln"> 951</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">MergeConflict</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">ConflictMarkers</span><span class="hljs-symbol">:</span> string }
<a id="L952"></a><span class="ln"> 952</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ThreeWayMerge</span> <span class="hljs-symbol">=</span> string <span class="hljs-symbol">-&gt;</span> string <span class="hljs-symbol">-&gt;</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">MergeConflict</span><span class="hljs-symbol">&gt;</span>
<a id="L953"></a><span class="ln"> 953</span>  
<a id="L954"></a><span class="ln"> 954</span>  <span class="hljs-comment">// ── binary encoding: length-prefixed, versioned, CRC per record ──</span>
<a id="L955"></a><span class="ln"> 955</span>  <span class="hljs-comment">//</span>
<a id="L956"></a><span class="ln"> 956</span>  <span class="hljs-comment">// Reuses SageFs.BinaryPrimitives/Crc32, the same machinery `.sagefm` uses,</span>
<a id="L957"></a><span class="ln"> 957</span>  <span class="hljs-comment">// rather than inventing a second wire format. Pure over byte arrays: nothing</span>
<a id="L958"></a><span class="ln"> 958</span>  <span class="hljs-comment">// here opens a file.</span>
<a id="L959"></a><span class="ln"> 959</span>  
<a id="L960"></a><span class="ln"> 960</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L961"></a><span class="ln"> 961</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">TweakLogFormat</span> <span class="hljs-symbol">=</span>
<a id="L962"></a><span class="ln"> 962</span>  
<a id="L963"></a><span class="ln"> 963</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> formatVersion <span class="hljs-symbol">=</span> <span class="hljs-number">1uy</span>
<a id="L964"></a><span class="ln"> 964</span>  
<a id="L965"></a><span class="ln"> 965</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> pathStepTag <span class="hljs-symbol">=</span>
<a id="L966"></a><span class="ln"> 966</span>      <span class="hljs-keyword">function</span>
<a id="L967"></a><span class="ln"> 967</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">RecordField</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0uy</span>
<a id="L968"></a><span class="ln"> 968</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">TupleItem</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1uy</span>
<a id="L969"></a><span class="ln"> 969</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">ListItem</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">2uy</span>
<a id="L970"></a><span class="ln"> 970</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">AppArg</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">3uy</span>
<a id="L971"></a><span class="ln"> 971</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">IfCond</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">4uy</span>
<a id="L972"></a><span class="ln"> 972</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">IfThen</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">5uy</span>
<a id="L973"></a><span class="ln"> 973</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">IfElse</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">6uy</span>
<a id="L974"></a><span class="ln"> 974</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">BinOpLeft</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">7uy</span>
<a id="L975"></a><span class="ln"> 975</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">BinOpRight</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">8uy</span>
<a id="L976"></a><span class="ln"> 976</span>  
<a id="L977"></a><span class="ln"> 977</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> writePathStep (bw<span class="hljs-symbol">:</span> <span class="hljs-title">BinaryWriter</span>) (step<span class="hljs-symbol">:</span> <span class="hljs-title">PathStep</span>) <span class="hljs-symbol">=</span>
<a id="L978"></a><span class="ln"> 978</span>      <span class="hljs-title">BinaryPrimitives</span>.writeU8 bw (pathStepTag step)
<a id="L979"></a><span class="ln"> 979</span>      <span class="hljs-keyword">match</span> step <span class="hljs-keyword">with</span>
<a id="L980"></a><span class="ln"> 980</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">RecordField</span> name <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw name
<a id="L981"></a><span class="ln"> 981</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">TupleItem</span> i
<a id="L982"></a><span class="ln"> 982</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">ListItem</span> i
<a id="L983"></a><span class="ln"> 983</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">AppArg</span> i <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">BinaryPrimitives</span>.writeU32 bw (uint32 i)
<a id="L984"></a><span class="ln"> 984</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">IfCond</span>
<a id="L985"></a><span class="ln"> 985</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">IfThen</span>
<a id="L986"></a><span class="ln"> 986</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">IfElse</span>
<a id="L987"></a><span class="ln"> 987</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">BinOpLeft</span>
<a id="L988"></a><span class="ln"> 988</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">BinOpRight</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L989"></a><span class="ln"> 989</span>  
<a id="L990"></a><span class="ln"> 990</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> readPathStep (br<span class="hljs-symbol">:</span> <span class="hljs-title">BinaryReader</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">PathStep</span> <span class="hljs-symbol">=</span>
<a id="L991"></a><span class="ln"> 991</span>      <span class="hljs-keyword">match</span> br.<span class="hljs-title">ReadByte</span>() <span class="hljs-keyword">with</span>
<a id="L992"></a><span class="ln"> 992</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0uy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">RecordField</span>(<span class="hljs-title">BinaryPrimitives</span>.readLpString br)
<a id="L993"></a><span class="ln"> 993</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">1uy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">TupleItem</span>(int (br.<span class="hljs-title">ReadUInt32</span>()))
<a id="L994"></a><span class="ln"> 994</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">2uy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">ListItem</span>(int (br.<span class="hljs-title">ReadUInt32</span>()))
<a id="L995"></a><span class="ln"> 995</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">3uy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">AppArg</span>(int (br.<span class="hljs-title">ReadUInt32</span>()))
<a id="L996"></a><span class="ln"> 996</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">4uy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">IfCond</span>
<a id="L997"></a><span class="ln"> 997</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">5uy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">IfThen</span>
<a id="L998"></a><span class="ln"> 998</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">6uy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">IfElse</span>
<a id="L999"></a><span class="ln"> 999</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">7uy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">BinOpLeft</span>
<a id="L1000"></a><span class="ln">1000</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">8uy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PathStep</span>.<span class="hljs-title">BinOpRight</span>
<a id="L1001"></a><span class="ln">1001</span>      <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;unknown PathStep tag %d&quot;</span> other
<a id="L1002"></a><span class="ln">1002</span>  
<a id="L1003"></a><span class="ln">1003</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> writeStringList (bw<span class="hljs-symbol">:</span> <span class="hljs-title">BinaryWriter</span>) (xs<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">=</span>
<a id="L1004"></a><span class="ln">1004</span>      <span class="hljs-title">BinaryPrimitives</span>.writeU32 bw (uint32 xs.<span class="hljs-title">Length</span>)
<a id="L1005"></a><span class="ln">1005</span>      <span class="hljs-keyword">for</span> x <span class="hljs-keyword">in</span> xs <span class="hljs-keyword">do</span> <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw x
<a id="L1006"></a><span class="ln">1006</span>  
<a id="L1007"></a><span class="ln">1007</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> readStringList (br<span class="hljs-symbol">:</span> <span class="hljs-title">BinaryReader</span>) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L1008"></a><span class="ln">1008</span>      <span class="hljs-keyword">let</span> n <span class="hljs-symbol">=</span> int (br.<span class="hljs-title">ReadUInt32</span>())
<a id="L1009"></a><span class="ln">1009</span>      [ <span class="hljs-keyword">for</span> _ <span class="hljs-keyword">in</span> <span class="hljs-number">1</span> .. n <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br ]
<a id="L1010"></a><span class="ln">1010</span>  
<a id="L1011"></a><span class="ln">1011</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> writeAddress (bw<span class="hljs-symbol">:</span> <span class="hljs-title">BinaryWriter</span>) (a<span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span>) <span class="hljs-symbol">=</span>
<a id="L1012"></a><span class="ln">1012</span>      writeStringList bw a.<span class="hljs-title">ModulePath</span>
<a id="L1013"></a><span class="ln">1013</span>      <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw a.<span class="hljs-title">BindingName</span>
<a id="L1014"></a><span class="ln">1014</span>      <span class="hljs-title">BinaryPrimitives</span>.writeU32 bw (uint32 a.<span class="hljs-title">Path</span>.<span class="hljs-title">Length</span>)
<a id="L1015"></a><span class="ln">1015</span>      <span class="hljs-keyword">for</span> step <span class="hljs-keyword">in</span> a.<span class="hljs-title">Path</span> <span class="hljs-keyword">do</span> writePathStep bw step
<a id="L1016"></a><span class="ln">1016</span>  
<a id="L1017"></a><span class="ln">1017</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> readAddress (br<span class="hljs-symbol">:</span> <span class="hljs-title">BinaryReader</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">TweakAddress</span> <span class="hljs-symbol">=</span>
<a id="L1018"></a><span class="ln">1018</span>      <span class="hljs-keyword">let</span> modulePath <span class="hljs-symbol">=</span> readStringList br
<a id="L1019"></a><span class="ln">1019</span>      <span class="hljs-keyword">let</span> bindingName <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br
<a id="L1020"></a><span class="ln">1020</span>      <span class="hljs-keyword">let</span> n <span class="hljs-symbol">=</span> int (br.<span class="hljs-title">ReadUInt32</span>())
<a id="L1021"></a><span class="ln">1021</span>      <span class="hljs-keyword">let</span> path <span class="hljs-symbol">=</span> [ <span class="hljs-keyword">for</span> _ <span class="hljs-keyword">in</span> <span class="hljs-number">1</span> .. n <span class="hljs-symbol">-&gt;</span> readPathStep br ]
<a id="L1022"></a><span class="ln">1022</span>      { <span class="hljs-title">ModulePath</span> <span class="hljs-symbol">=</span> modulePath; <span class="hljs-title">BindingName</span> <span class="hljs-symbol">=</span> bindingName; <span class="hljs-title">Path</span> <span class="hljs-symbol">=</span> path }
<a id="L1023"></a><span class="ln">1023</span>  
<a id="L1024"></a><span class="ln">1024</span>    <span class="hljs-comment">/// [tag][text if Recorded]. 0 = NotRecorded SageFsWritesOnly, 1 =</span>
<a id="L1025"></a><span class="ln">1025</span>    <span class="hljs-comment">/// NotRecorded EverythingAsDiffs, 2 = Recorded (a length-prefixed string</span>
<a id="L1026"></a><span class="ln">1026</span>    <span class="hljs-comment">/// follows). Both NotRecorded cases round-trip with no string payload;</span>
<a id="L1027"></a><span class="ln">1027</span>    <span class="hljs-comment">/// the scope itself is the only information they ever carried.</span>
<a id="L1028"></a><span class="ln">1028</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> writeFileContent (bw<span class="hljs-symbol">:</span> <span class="hljs-title">BinaryWriter</span>) (fc<span class="hljs-symbol">:</span> <span class="hljs-title">FileContent</span>) <span class="hljs-symbol">=</span>
<a id="L1029"></a><span class="ln">1029</span>      <span class="hljs-keyword">match</span> fc <span class="hljs-keyword">with</span>
<a id="L1030"></a><span class="ln">1030</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FileContent</span>.<span class="hljs-title">NotRecorded</span> <span class="hljs-title">ReplayScope</span>.<span class="hljs-title">SageFsWritesOnly</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">BinaryPrimitives</span>.writeU8 bw <span class="hljs-number">0uy</span>
<a id="L1031"></a><span class="ln">1031</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FileContent</span>.<span class="hljs-title">NotRecorded</span> <span class="hljs-title">ReplayScope</span>.<span class="hljs-title">EverythingAsDiffs</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">BinaryPrimitives</span>.writeU8 bw <span class="hljs-number">1uy</span>
<a id="L1032"></a><span class="ln">1032</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FileContent</span>.<span class="hljs-title">Recorded</span> text <span class="hljs-symbol">-&gt;</span>
<a id="L1033"></a><span class="ln">1033</span>        <span class="hljs-title">BinaryPrimitives</span>.writeU8 bw <span class="hljs-number">2uy</span>
<a id="L1034"></a><span class="ln">1034</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw text
<a id="L1035"></a><span class="ln">1035</span>  
<a id="L1036"></a><span class="ln">1036</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> readFileContent (br<span class="hljs-symbol">:</span> <span class="hljs-title">BinaryReader</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">FileContent</span> <span class="hljs-symbol">=</span>
<a id="L1037"></a><span class="ln">1037</span>      <span class="hljs-keyword">match</span> br.<span class="hljs-title">ReadByte</span>() <span class="hljs-keyword">with</span>
<a id="L1038"></a><span class="ln">1038</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0uy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FileContent</span>.<span class="hljs-title">NotRecorded</span> <span class="hljs-title">ReplayScope</span>.<span class="hljs-title">SageFsWritesOnly</span>
<a id="L1039"></a><span class="ln">1039</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">1uy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FileContent</span>.<span class="hljs-title">NotRecorded</span> <span class="hljs-title">ReplayScope</span>.<span class="hljs-title">EverythingAsDiffs</span>
<a id="L1040"></a><span class="ln">1040</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">2uy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FileContent</span>.<span class="hljs-title">Recorded</span>(<span class="hljs-title">BinaryPrimitives</span>.readLpString br)
<a id="L1041"></a><span class="ln">1041</span>      <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;unknown FileContent tag %d&quot;</span> other
<a id="L1042"></a><span class="ln">1042</span>  
<a id="L1043"></a><span class="ln">1043</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> eventTag <span class="hljs-symbol">=</span>
<a id="L1044"></a><span class="ln">1044</span>      <span class="hljs-keyword">function</span>
<a id="L1045"></a><span class="ln">1045</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakApplied</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0uy</span>
<a id="L1046"></a><span class="ln">1046</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakSaved</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1uy</span>
<a id="L1047"></a><span class="ln">1047</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">UserEditObserved</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">2uy</span>
<a id="L1048"></a><span class="ln">1048</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ReformatObserved</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">3uy</span>
<a id="L1049"></a><span class="ln">1049</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">HotReloadObserved</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">4uy</span>
<a id="L1050"></a><span class="ln">1050</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ConflictRaised</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">5uy</span>
<a id="L1051"></a><span class="ln">1051</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ConflictResolved</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">6uy</span>
<a id="L1052"></a><span class="ln">1052</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">RolledBack</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">7uy</span>
<a id="L1053"></a><span class="ln">1053</span>  
<a id="L1054"></a><span class="ln">1054</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> writeEvent (bw<span class="hljs-symbol">:</span> <span class="hljs-title">BinaryWriter</span>) (e<span class="hljs-symbol">:</span> <span class="hljs-title">TweakLogEvent</span>) <span class="hljs-symbol">=</span>
<a id="L1055"></a><span class="ln">1055</span>      <span class="hljs-title">BinaryPrimitives</span>.writeU8 bw (eventTag e)
<a id="L1056"></a><span class="ln">1056</span>      <span class="hljs-keyword">match</span> e <span class="hljs-keyword">with</span>
<a id="L1057"></a><span class="ln">1057</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakApplied</span>(addr, before, after, hash) <span class="hljs-symbol">-&gt;</span>
<a id="L1058"></a><span class="ln">1058</span>        writeAddress bw addr
<a id="L1059"></a><span class="ln">1059</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw before
<a id="L1060"></a><span class="ln">1060</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw after
<a id="L1061"></a><span class="ln">1061</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw hash
<a id="L1062"></a><span class="ln">1062</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakSaved</span>(addr, before, after, hash, fileHashBefore) <span class="hljs-symbol">-&gt;</span>
<a id="L1063"></a><span class="ln">1063</span>        writeAddress bw addr
<a id="L1064"></a><span class="ln">1064</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw before
<a id="L1065"></a><span class="ln">1065</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw after
<a id="L1066"></a><span class="ln">1066</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw hash
<a id="L1067"></a><span class="ln">1067</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw fileHashBefore
<a id="L1068"></a><span class="ln">1068</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">UserEditObserved</span>(addr, textNow, hashNow, fileContent) <span class="hljs-symbol">-&gt;</span>
<a id="L1069"></a><span class="ln">1069</span>        writeAddress bw addr
<a id="L1070"></a><span class="ln">1070</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw textNow
<a id="L1071"></a><span class="ln">1071</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw hashNow
<a id="L1072"></a><span class="ln">1072</span>        writeFileContent bw fileContent
<a id="L1073"></a><span class="ln">1073</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ReformatObserved</span>(before, after, fileContent) <span class="hljs-symbol">-&gt;</span>
<a id="L1074"></a><span class="ln">1074</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw before
<a id="L1075"></a><span class="ln">1075</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw after
<a id="L1076"></a><span class="ln">1076</span>        writeFileContent bw fileContent
<a id="L1077"></a><span class="ln">1077</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">HotReloadObserved</span>(before, after) <span class="hljs-symbol">-&gt;</span>
<a id="L1078"></a><span class="ln">1078</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw before
<a id="L1079"></a><span class="ln">1079</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw after
<a id="L1080"></a><span class="ln">1080</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ConflictRaised</span>(addr, wrote, now, before) <span class="hljs-symbol">-&gt;</span>
<a id="L1081"></a><span class="ln">1081</span>        writeAddress bw addr
<a id="L1082"></a><span class="ln">1082</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw wrote
<a id="L1083"></a><span class="ln">1083</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw now
<a id="L1084"></a><span class="ln">1084</span>        <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw before
<a id="L1085"></a><span class="ln">1085</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ConflictResolved</span> addr <span class="hljs-symbol">-&gt;</span> writeAddress bw addr
<a id="L1086"></a><span class="ln">1086</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">RolledBack</span> eventId <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">BinaryPrimitives</span>.writeU32 bw (uint32 eventId)
<a id="L1087"></a><span class="ln">1087</span>  
<a id="L1088"></a><span class="ln">1088</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> readEvent (br<span class="hljs-symbol">:</span> <span class="hljs-title">BinaryReader</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">TweakLogEvent</span> <span class="hljs-symbol">=</span>
<a id="L1089"></a><span class="ln">1089</span>      <span class="hljs-keyword">match</span> br.<span class="hljs-title">ReadByte</span>() <span class="hljs-keyword">with</span>
<a id="L1090"></a><span class="ln">1090</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0uy</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1091"></a><span class="ln">1091</span>        <span class="hljs-keyword">let</span> addr <span class="hljs-symbol">=</span> readAddress br
<a id="L1092"></a><span class="ln">1092</span>        <span class="hljs-keyword">let</span> before <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br
<a id="L1093"></a><span class="ln">1093</span>        <span class="hljs-keyword">let</span> after <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br
<a id="L1094"></a><span class="ln">1094</span>        <span class="hljs-keyword">let</span> hash <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br
<a id="L1095"></a><span class="ln">1095</span>        <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakApplied</span>(addr, before, after, hash)
<a id="L1096"></a><span class="ln">1096</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">1uy</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1097"></a><span class="ln">1097</span>        <span class="hljs-keyword">let</span> addr <span class="hljs-symbol">=</span> readAddress br
<a id="L1098"></a><span class="ln">1098</span>        <span class="hljs-keyword">let</span> before <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br
<a id="L1099"></a><span class="ln">1099</span>        <span class="hljs-keyword">let</span> after <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br
<a id="L1100"></a><span class="ln">1100</span>        <span class="hljs-keyword">let</span> hash <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br
<a id="L1101"></a><span class="ln">1101</span>        <span class="hljs-keyword">let</span> fileHashBefore <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br
<a id="L1102"></a><span class="ln">1102</span>        <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">TweakSaved</span>(addr, before, after, hash, fileHashBefore)
<a id="L1103"></a><span class="ln">1103</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">2uy</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1104"></a><span class="ln">1104</span>        <span class="hljs-keyword">let</span> addr <span class="hljs-symbol">=</span> readAddress br
<a id="L1105"></a><span class="ln">1105</span>        <span class="hljs-keyword">let</span> textNow <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br
<a id="L1106"></a><span class="ln">1106</span>        <span class="hljs-keyword">let</span> hashNow <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br
<a id="L1107"></a><span class="ln">1107</span>        <span class="hljs-keyword">let</span> fileContent <span class="hljs-symbol">=</span> readFileContent br
<a id="L1108"></a><span class="ln">1108</span>        <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">UserEditObserved</span>(addr, textNow, hashNow, fileContent)
<a id="L1109"></a><span class="ln">1109</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">3uy</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1110"></a><span class="ln">1110</span>        <span class="hljs-keyword">let</span> before <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br
<a id="L1111"></a><span class="ln">1111</span>        <span class="hljs-keyword">let</span> after <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br
<a id="L1112"></a><span class="ln">1112</span>        <span class="hljs-keyword">let</span> fileContent <span class="hljs-symbol">=</span> readFileContent br
<a id="L1113"></a><span class="ln">1113</span>        <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ReformatObserved</span>(before, after, fileContent)
<a id="L1114"></a><span class="ln">1114</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">4uy</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1115"></a><span class="ln">1115</span>        <span class="hljs-keyword">let</span> before <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br
<a id="L1116"></a><span class="ln">1116</span>        <span class="hljs-keyword">let</span> after <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br
<a id="L1117"></a><span class="ln">1117</span>        <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">HotReloadObserved</span>(before, after)
<a id="L1118"></a><span class="ln">1118</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">5uy</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1119"></a><span class="ln">1119</span>        <span class="hljs-keyword">let</span> addr <span class="hljs-symbol">=</span> readAddress br
<a id="L1120"></a><span class="ln">1120</span>        <span class="hljs-keyword">let</span> wrote <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br
<a id="L1121"></a><span class="ln">1121</span>        <span class="hljs-keyword">let</span> now <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br
<a id="L1122"></a><span class="ln">1122</span>        <span class="hljs-keyword">let</span> before <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br
<a id="L1123"></a><span class="ln">1123</span>        <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ConflictRaised</span>(addr, wrote, now, before)
<a id="L1124"></a><span class="ln">1124</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">6uy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">ConflictResolved</span>(readAddress br)
<a id="L1125"></a><span class="ln">1125</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">7uy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TweakLogEvent</span>.<span class="hljs-title">RolledBack</span>(int (br.<span class="hljs-title">ReadUInt32</span>()))
<a id="L1126"></a><span class="ln">1126</span>      <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;unknown TweakLogEvent tag %d&quot;</span> other
<a id="L1127"></a><span class="ln">1127</span>  
<a id="L1128"></a><span class="ln">1128</span>    <span class="hljs-comment">/// One record&#39;s PAYLOAD bytes (version, id, at, then the event), without</span>
<a id="L1129"></a><span class="ln">1129</span>    <span class="hljs-comment">/// the outer length prefix or CRC, which `encodeStream` adds per record.</span>
<a id="L1130"></a><span class="ln">1130</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> encodePayload (e<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span>) <span class="hljs-symbol">:</span> byte[] <span class="hljs-symbol">=</span>
<a id="L1131"></a><span class="ln">1131</span>      <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>()
<a id="L1132"></a><span class="ln">1132</span>      <span class="hljs-keyword">use</span> bw <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryWriter</span>(ms)
<a id="L1133"></a><span class="ln">1133</span>      <span class="hljs-title">BinaryPrimitives</span>.writeU8 bw formatVersion
<a id="L1134"></a><span class="ln">1134</span>      <span class="hljs-title">BinaryPrimitives</span>.writeU32 bw (uint32 e.<span class="hljs-title">Id</span>)
<a id="L1135"></a><span class="ln">1135</span>      <span class="hljs-title">BinaryPrimitives</span>.writeI64 bw e.<span class="hljs-title">At</span>
<a id="L1136"></a><span class="ln">1136</span>      writeEvent bw e.<span class="hljs-title">Event</span>
<a id="L1137"></a><span class="ln">1137</span>      ms.<span class="hljs-title">ToArray</span>()
<a id="L1138"></a><span class="ln">1138</span>  
<a id="L1139"></a><span class="ln">1139</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> decodePayload (bytes<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> <span class="hljs-symbol">=</span>
<a id="L1140"></a><span class="ln">1140</span>      <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>(bytes)
<a id="L1141"></a><span class="ln">1141</span>      <span class="hljs-keyword">use</span> br <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryReader</span>(ms)
<a id="L1142"></a><span class="ln">1142</span>      <span class="hljs-keyword">let</span> version <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadByte</span>()
<a id="L1143"></a><span class="ln">1143</span>      <span class="hljs-keyword">match</span> version <span class="hljs-keyword">with</span>
<a id="L1144"></a><span class="ln">1144</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">1uy</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1145"></a><span class="ln">1145</span>        <span class="hljs-keyword">let</span> id <span class="hljs-symbol">=</span> int (br.<span class="hljs-title">ReadUInt32</span>())
<a id="L1146"></a><span class="ln">1146</span>        <span class="hljs-keyword">let</span> at <span class="hljs-symbol">=</span> br.<span class="hljs-title">ReadInt64</span>()
<a id="L1147"></a><span class="ln">1147</span>        <span class="hljs-keyword">let</span> ev <span class="hljs-symbol">=</span> readEvent br
<a id="L1148"></a><span class="ln">1148</span>        { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> id; <span class="hljs-title">At</span> <span class="hljs-symbol">=</span> at; <span class="hljs-title">Event</span> <span class="hljs-symbol">=</span> ev }
<a id="L1149"></a><span class="ln">1149</span>      <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;unsupported TweakLog record version %d&quot;</span> other
<a id="L1150"></a><span class="ln">1150</span>  
<a id="L1151"></a><span class="ln">1151</span>    <span class="hljs-comment">/// [u32 payload length][payload][u32 crc32-of-payload], one record.</span>
<a id="L1152"></a><span class="ln">1152</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> encodeRecord (e<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span>) <span class="hljs-symbol">:</span> byte[] <span class="hljs-symbol">=</span>
<a id="L1153"></a><span class="ln">1153</span>      <span class="hljs-keyword">let</span> payload <span class="hljs-symbol">=</span> encodePayload e
<a id="L1154"></a><span class="ln">1154</span>      <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>()
<a id="L1155"></a><span class="ln">1155</span>      <span class="hljs-keyword">use</span> bw <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryWriter</span>(ms)
<a id="L1156"></a><span class="ln">1156</span>      <span class="hljs-title">BinaryPrimitives</span>.writeU32 bw (uint32 payload.<span class="hljs-title">Length</span>)
<a id="L1157"></a><span class="ln">1157</span>      bw.<span class="hljs-title">Write</span> payload
<a id="L1158"></a><span class="ln">1158</span>      <span class="hljs-title">BinaryPrimitives</span>.writeU32 bw (<span class="hljs-title">Crc32</span>.computeAll payload)
<a id="L1159"></a><span class="ln">1159</span>      ms.<span class="hljs-title">ToArray</span>()
<a id="L1160"></a><span class="ln">1160</span>  
<a id="L1161"></a><span class="ln">1161</span>    <span class="hljs-comment">/// Every event, concatenated as records, the exact bytes a crash-safe</span>
<a id="L1162"></a><span class="ln">1162</span>    <span class="hljs-comment">/// append-only file holds.</span>
<a id="L1163"></a><span class="ln">1163</span>    <span class="hljs-keyword">let</span> encodeStream (events<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> list) <span class="hljs-symbol">:</span> byte[] <span class="hljs-symbol">=</span>
<a id="L1164"></a><span class="ln">1164</span>      <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>()
<a id="L1165"></a><span class="ln">1165</span>      <span class="hljs-keyword">for</span> e <span class="hljs-keyword">in</span> events <span class="hljs-keyword">do</span>
<a id="L1166"></a><span class="ln">1166</span>        <span class="hljs-keyword">let</span> record <span class="hljs-symbol">=</span> encodeRecord e
<a id="L1167"></a><span class="ln">1167</span>        ms.<span class="hljs-title">Write</span>(record, <span class="hljs-number">0</span>, record.<span class="hljs-title">Length</span>)
<a id="L1168"></a><span class="ln">1168</span>      ms.<span class="hljs-title">ToArray</span>()
<a id="L1169"></a><span class="ln">1169</span>  
<a id="L1170"></a><span class="ln">1170</span>    <span class="hljs-comment">/// Decode as many whole, CRC-valid records as `bytes` holds, stopping the</span>
<a id="L1171"></a><span class="ln">1171</span>    <span class="hljs-comment">/// instant one can&#39;t be fully formed or its CRC doesn&#39;t match, that</span>
<a id="L1172"></a><span class="ln">1172</span>    <span class="hljs-comment">/// remainder is a torn tail (a crash mid-append), and it is NEVER</span>
<a id="L1173"></a><span class="ln">1173</span>    <span class="hljs-comment">/// partially decoded into a corrupt event. Returns the decoded events plus</span>
<a id="L1174"></a><span class="ln">1174</span>    <span class="hljs-comment">/// whether a tail was torn off.</span>
<a id="L1175"></a><span class="ln">1175</span>    <span class="hljs-keyword">let</span> decodeStream (bytes<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> list <span class="hljs-symbol">*</span> bool <span class="hljs-symbol">=</span>
<a id="L1176"></a><span class="ln">1176</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> loop (offset<span class="hljs-symbol">:</span> int) (acc<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> list) <span class="hljs-symbol">=</span>
<a id="L1177"></a><span class="ln">1177</span>        <span class="hljs-keyword">match</span> bytes.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> offset <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">4</span> <span class="hljs-keyword">with</span>
<a id="L1178"></a><span class="ln">1178</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">List</span>.rev acc, offset <span class="hljs-symbol">&lt;</span> bytes.<span class="hljs-title">Length</span>
<a id="L1179"></a><span class="ln">1179</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1180"></a><span class="ln">1180</span>          <span class="hljs-keyword">let</span> payloadLen <span class="hljs-symbol">=</span> <span class="hljs-title">BitConverter</span>.<span class="hljs-title">ToUInt32</span>(bytes, offset) <span class="hljs-symbol">|&gt;</span> int
<a id="L1181"></a><span class="ln">1181</span>          <span class="hljs-keyword">let</span> recordLen <span class="hljs-symbol">=</span> <span class="hljs-number">4</span> <span class="hljs-symbol">+</span> payloadLen <span class="hljs-symbol">+</span> <span class="hljs-number">4</span>
<a id="L1182"></a><span class="ln">1182</span>          <span class="hljs-keyword">match</span> payloadLen <span class="hljs-symbol">&lt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">||</span> offset <span class="hljs-symbol">+</span> recordLen <span class="hljs-symbol">&gt;</span> bytes.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L1183"></a><span class="ln">1183</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">List</span>.rev acc, <span class="hljs-literal">true</span>
<a id="L1184"></a><span class="ln">1184</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1185"></a><span class="ln">1185</span>            <span class="hljs-keyword">let</span> payload <span class="hljs-symbol">=</span> bytes.[offset <span class="hljs-symbol">+</span> <span class="hljs-number">4</span> .. offset <span class="hljs-symbol">+</span> <span class="hljs-number">4</span> <span class="hljs-symbol">+</span> payloadLen <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>]
<a id="L1186"></a><span class="ln">1186</span>            <span class="hljs-keyword">let</span> storedCrc <span class="hljs-symbol">=</span> <span class="hljs-title">BitConverter</span>.<span class="hljs-title">ToUInt32</span>(bytes, offset <span class="hljs-symbol">+</span> <span class="hljs-number">4</span> <span class="hljs-symbol">+</span> payloadLen)
<a id="L1187"></a><span class="ln">1187</span>            <span class="hljs-keyword">match</span> storedCrc <span class="hljs-symbol">=</span> <span class="hljs-title">Crc32</span>.computeAll payload <span class="hljs-keyword">with</span>
<a id="L1188"></a><span class="ln">1188</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">List</span>.rev acc, <span class="hljs-literal">true</span>
<a id="L1189"></a><span class="ln">1189</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1190"></a><span class="ln">1190</span>              <span class="hljs-keyword">let</span> decoded <span class="hljs-symbol">=</span> <span class="hljs-keyword">try</span> <span class="hljs-title">Some</span>(decodePayload payload) <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L1191"></a><span class="ln">1191</span>              <span class="hljs-keyword">match</span> decoded <span class="hljs-keyword">with</span>
<a id="L1192"></a><span class="ln">1192</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> e <span class="hljs-symbol">-&gt;</span> loop (offset <span class="hljs-symbol">+</span> recordLen) (e <span class="hljs-symbol">::</span> acc)
<a id="L1193"></a><span class="ln">1193</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">List</span>.rev acc, <span class="hljs-literal">true</span>
<a id="L1194"></a><span class="ln">1194</span>      loop <span class="hljs-number">0</span> []
<a id="L1195"></a><span class="ln">1195</span>  
<a id="L1196"></a><span class="ln">1196</span>    <span class="hljs-comment">// ── segments: a fingerprint header in front of the event stream ──</span>
<a id="L1197"></a><span class="ln">1197</span>  
<a id="L1198"></a><span class="ln">1198</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> writeFingerprint (bw<span class="hljs-symbol">:</span> <span class="hljs-title">BinaryWriter</span>) (fp<span class="hljs-symbol">:</span> <span class="hljs-title">Fingerprint</span>) <span class="hljs-symbol">=</span>
<a id="L1199"></a><span class="ln">1199</span>      <span class="hljs-title">BinaryPrimitives</span>.writeU32 bw (uint32 fp.<span class="hljs-title">SchemaVersion</span>)
<a id="L1200"></a><span class="ln">1200</span>      <span class="hljs-title">BinaryPrimitives</span>.writeU32 bw (uint32 fp.<span class="hljs-title">FoldVersion</span>)
<a id="L1201"></a><span class="ln">1201</span>      <span class="hljs-title">BinaryPrimitives</span>.writeLpString bw fp.<span class="hljs-title">TargetHash</span>
<a id="L1202"></a><span class="ln">1202</span>  
<a id="L1203"></a><span class="ln">1203</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> readFingerprint (br<span class="hljs-symbol">:</span> <span class="hljs-title">BinaryReader</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Fingerprint</span> <span class="hljs-symbol">=</span>
<a id="L1204"></a><span class="ln">1204</span>      { <span class="hljs-title">SchemaVersion</span> <span class="hljs-symbol">=</span> int (br.<span class="hljs-title">ReadUInt32</span>())
<a id="L1205"></a><span class="ln">1205</span>        <span class="hljs-title">FoldVersion</span> <span class="hljs-symbol">=</span> int (br.<span class="hljs-title">ReadUInt32</span>())
<a id="L1206"></a><span class="ln">1206</span>        <span class="hljs-title">TargetHash</span> <span class="hljs-symbol">=</span> <span class="hljs-title">BinaryPrimitives</span>.readLpString br }
<a id="L1207"></a><span class="ln">1207</span>  
<a id="L1208"></a><span class="ln">1208</span>    <span class="hljs-comment">/// A fingerprint header, then the event stream, exactly what a real</span>
<a id="L1209"></a><span class="ln">1209</span>    <span class="hljs-comment">/// `.SageFs/tweaks/&lt;session&gt;.events` file holds on disk.</span>
<a id="L1210"></a><span class="ln">1210</span>    <span class="hljs-keyword">let</span> encodeSegment (fingerprint<span class="hljs-symbol">:</span> <span class="hljs-title">Fingerprint</span>) (events<span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> list) <span class="hljs-symbol">:</span> byte[] <span class="hljs-symbol">=</span>
<a id="L1211"></a><span class="ln">1211</span>      <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>()
<a id="L1212"></a><span class="ln">1212</span>      <span class="hljs-keyword">use</span> bw <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryWriter</span>(ms)
<a id="L1213"></a><span class="ln">1213</span>      writeFingerprint bw fingerprint
<a id="L1214"></a><span class="ln">1214</span>      bw.<span class="hljs-title">Flush</span>()
<a id="L1215"></a><span class="ln">1215</span>      <span class="hljs-keyword">let</span> header <span class="hljs-symbol">=</span> ms.<span class="hljs-title">ToArray</span>()
<a id="L1216"></a><span class="ln">1216</span>      <span class="hljs-title">Array</span>.append header (encodeStream events)
<a id="L1217"></a><span class="ln">1217</span>  
<a id="L1218"></a><span class="ln">1218</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">DecodedSegment</span> <span class="hljs-symbol">=</span>
<a id="L1219"></a><span class="ln">1219</span>      { <span class="hljs-title">Grade</span><span class="hljs-symbol">:</span> <span class="hljs-title">LogGrade</span>
<a id="L1220"></a><span class="ln">1220</span>        <span class="hljs-title">Fingerprint</span><span class="hljs-symbol">:</span> <span class="hljs-title">Fingerprint</span>
<a id="L1221"></a><span class="ln">1221</span>        <span class="hljs-title">Events</span><span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> list
<a id="L1222"></a><span class="ln">1222</span>        <span class="hljs-title">TornTail</span><span class="hljs-symbol">:</span> bool }
<a id="L1223"></a><span class="ln">1223</span>  
<a id="L1224"></a><span class="ln">1224</span>    <span class="hljs-comment">/// Read the fingerprint header first and grade it against `current`</span>
<a id="L1225"></a><span class="ln">1225</span>    <span class="hljs-comment">/// before touching a single event byte. An `Impossible` grade is NEVER</span>
<a id="L1226"></a><span class="ln">1226</span>    <span class="hljs-comment">/// folded: the header still decodes (so the grade itself is always</span>
<a id="L1227"></a><span class="ln">1227</span>    <span class="hljs-comment">/// knowable, even for a totally foreign schema), but `Events` comes back</span>
<a id="L1228"></a><span class="ln">1228</span>    <span class="hljs-comment">/// empty rather than risking a decode of bytes this build doesn&#39;t</span>
<a id="L1229"></a><span class="ln">1229</span>    <span class="hljs-comment">/// understand the layout of.</span>
<a id="L1230"></a><span class="ln">1230</span>    <span class="hljs-comment">/// The header itself couldn&#39;t be read at all (not enough bytes, not a</span>
<a id="L1231"></a><span class="ln">1231</span>    <span class="hljs-comment">/// fingerprint-shaped prefix), distinct from a low `LogGrade`: a graded</span>
<a id="L1232"></a><span class="ln">1232</span>    <span class="hljs-comment">/// result always decodes the header successfully first.</span>
<a id="L1233"></a><span class="ln">1233</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">SegmentDecodeError</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">CorruptionReason</span><span class="hljs-symbol">:</span> string }
<a id="L1234"></a><span class="ln">1234</span>  
<a id="L1235"></a><span class="ln">1235</span>    <span class="hljs-keyword">let</span> decodeSegment (current<span class="hljs-symbol">:</span> <span class="hljs-title">Fingerprint</span>) (bytes<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DecodedSegment</span>, <span class="hljs-title">SegmentDecodeError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L1236"></a><span class="ln">1236</span>      <span class="hljs-keyword">try</span>
<a id="L1237"></a><span class="ln">1237</span>        <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>(bytes)
<a id="L1238"></a><span class="ln">1238</span>        <span class="hljs-keyword">use</span> br <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryReader</span>(ms)
<a id="L1239"></a><span class="ln">1239</span>        <span class="hljs-keyword">let</span> fp <span class="hljs-symbol">=</span> readFingerprint br
<a id="L1240"></a><span class="ln">1240</span>        <span class="hljs-keyword">let</span> grade <span class="hljs-symbol">=</span> <span class="hljs-title">Fingerprint</span>.grade current fp
<a id="L1241"></a><span class="ln">1241</span>        <span class="hljs-keyword">match</span> grade <span class="hljs-keyword">with</span>
<a id="L1242"></a><span class="ln">1242</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LogGrade</span>.<span class="hljs-title">Impossible</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> { <span class="hljs-title">Grade</span> <span class="hljs-symbol">=</span> grade; <span class="hljs-title">Fingerprint</span> <span class="hljs-symbol">=</span> fp; <span class="hljs-title">Events</span> <span class="hljs-symbol">=</span> []; <span class="hljs-title">TornTail</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span> }
<a id="L1243"></a><span class="ln">1243</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LogGrade</span>.<span class="hljs-title">Fine</span>
<a id="L1244"></a><span class="ln">1244</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">LogGrade</span>.<span class="hljs-title">Risky</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1245"></a><span class="ln">1245</span>          <span class="hljs-keyword">let</span> headerLength <span class="hljs-symbol">=</span> int ms.<span class="hljs-title">Position</span>
<a id="L1246"></a><span class="ln">1246</span>          <span class="hljs-keyword">let</span> events, tornTail <span class="hljs-symbol">=</span> decodeStream bytes.[headerLength ..]
<a id="L1247"></a><span class="ln">1247</span>          <span class="hljs-title">Ok</span> { <span class="hljs-title">Grade</span> <span class="hljs-symbol">=</span> grade; <span class="hljs-title">Fingerprint</span> <span class="hljs-symbol">=</span> fp; <span class="hljs-title">Events</span> <span class="hljs-symbol">=</span> events; <span class="hljs-title">TornTail</span> <span class="hljs-symbol">=</span> tornTail }
<a id="L1248"></a><span class="ln">1248</span>      <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> { <span class="hljs-title">CorruptionReason</span> <span class="hljs-symbol">=</span> ex.<span class="hljs-title">Message</span> }
<a id="L1249"></a><span class="ln">1249</span>  
<a id="L1250"></a><span class="ln">1250</span>    <span class="hljs-comment">/// TWIN: never wired into any production path. Skips the fingerprint</span>
<a id="L1251"></a><span class="ln">1251</span>    <span class="hljs-comment">/// header the same way `decodeSegment` does, but decodes the event</span>
<a id="L1252"></a><span class="ln">1252</span>    <span class="hljs-comment">/// stream regardless of grade: exactly the bug &quot;Impossible is never</span>
<a id="L1253"></a><span class="ln">1253</span>    <span class="hljs-comment">/// folded&quot; exists to prevent. Kept only so a DST invariant can be shown</span>
<a id="L1254"></a><span class="ln">1254</span>    <span class="hljs-comment">/// to catch a regression back to it.</span>
<a id="L1255"></a><span class="ln">1255</span>    <span class="hljs-keyword">let</span> decodeSegmentIgnoringGradeTwin (bytes<span class="hljs-symbol">:</span> byte[]) <span class="hljs-symbol">:</span> <span class="hljs-title">LoggedEvent</span> list <span class="hljs-symbol">=</span>
<a id="L1256"></a><span class="ln">1256</span>      <span class="hljs-keyword">try</span>
<a id="L1257"></a><span class="ln">1257</span>        <span class="hljs-keyword">use</span> ms <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">MemoryStream</span>(bytes)
<a id="L1258"></a><span class="ln">1258</span>        <span class="hljs-keyword">use</span> br <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">BinaryReader</span>(ms)
<a id="L1259"></a><span class="ln">1259</span>        readFingerprint br <span class="hljs-symbol">|&gt;</span> ignore
<a id="L1260"></a><span class="ln">1260</span>        <span class="hljs-keyword">let</span> headerLength <span class="hljs-symbol">=</span> int ms.<span class="hljs-title">Position</span>
<a id="L1261"></a><span class="ln">1261</span>        <span class="hljs-keyword">let</span> events, _tornTail <span class="hljs-symbol">=</span> decodeStream bytes.[headerLength ..]
<a id="L1262"></a><span class="ln">1262</span>        events
<a id="L1263"></a><span class="ln">1263</span>      <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> []
<a id="L1264"></a><span class="ln">1264</span>  
</pre></body></html>