<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/LiveTestWatcherCore.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/LiveTestWatcherCore.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// Pure single-owner decision core for the live-test file watcher (roast-9</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// #10). This module contains no IO: it only decides, given the current</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// state and an incoming message, what the new state is and which effects</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// the impure shell (LiveTestWatcherManager in SageFs/DaemonMode.fs) must</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// carry out. One MailboxProcessor owns the state and runs the effects, so</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// every message is processed FIFO by a single owner — no lock, no</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// ConcurrentDictionary, no epoch/generation counter.</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">///</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// Why the old epoch/stale-event guard (LiveTestWatcherStaleGuard) is gone:</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// with a single-owner mailbox, a FileSaved message posted by a watcher that</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// is later torn down always sits BEHIND the RemoveDirectory/StopWatch</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// message that tore it down (FIFO on one owner). By the time DebounceElapsed</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// drains that path, `sessionsForPath` is evaluated against the CURRENT</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// DirSessions, which no longer has a claim for it — so the stale reload is</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// dropped by construction, not by a race-prone epoch comparison.</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">///</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// Top-level module (not nested) so FSI / REPL consumers can resolve</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// `LiveTestWatcherCore.apply` etc. by name.</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">LiveTestWatcherCore</span> <span class="hljs-symbol">=</span>
<a id="L22"></a><span class="ln">  22</span>  
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-keyword">open</span> <span class="hljs-title">WorkerProtocol</span>
<a id="L24"></a><span class="ln">  24</span>  
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-comment">/// Everything that can change watcher state arrives as one of these.</span>
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Msg</span> <span class="hljs-symbol">=</span>
<a id="L27"></a><span class="ln">  27</span>      <span class="hljs-comment">/// A session claims a directory should be watched.</span>
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AddDirectory</span> <span class="hljs-keyword">of</span> dir<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> sessionId<span class="hljs-symbol">:</span> <span class="hljs-title">SessionId</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-comment">/// A session drops its claim on a directory.</span>
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RemoveDirectory</span> <span class="hljs-keyword">of</span> dir<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> sessionId<span class="hljs-symbol">:</span> <span class="hljs-title">SessionId</span>
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-comment">/// Replace all session claims with exactly this (sessionId, dir) list —</span>
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-comment">/// used on a daemon tick to reconcile watched dirs to the live session set.</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SyncToSessions</span> <span class="hljs-keyword">of</span> sessions<span class="hljs-symbol">:</span> (<span class="hljs-title">SessionId</span> <span class="hljs-symbol">*</span> string) list
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-comment">/// A watched file changed (posted by a FileSystemWatcher callback, already</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-comment">/// filtered by the shell for watched-extension / not-nested-checkout).</span>
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FileSaved</span> <span class="hljs-keyword">of</span> path<span class="hljs-symbol">:</span> string
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-comment">/// The debounce window elapsed — drain whatever paths are pending.</span>
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebounceElapsed</span>
<a id="L39"></a><span class="ln">  39</span>  
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-comment">/// What the shell must actually do as a result of applying a message.</span>
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-comment">/// StartWatch/StopWatch are directory-level (create/dispose a</span>
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-comment">/// FileSystemWatcher); ArmDebounce (re)starts the debounce timer;</span>
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-comment">/// DrainPending hands the shell the coalesced path set to resolve and read.</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Effect</span> <span class="hljs-symbol">=</span>
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StartWatch</span> <span class="hljs-keyword">of</span> dir<span class="hljs-symbol">:</span> string
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StopWatch</span> <span class="hljs-keyword">of</span> dir<span class="hljs-symbol">:</span> string
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ArmDebounce</span>
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DrainPending</span> <span class="hljs-keyword">of</span> paths<span class="hljs-symbol">:</span> string list
<a id="L49"></a><span class="ln">  49</span>  
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-comment">/// DirSessions: dir -&gt; the session IDs that claim it (empty/absent = no</span>
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-comment">/// claim). Pending: paths saved since the last debounce drain. Watched: the</span>
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-comment">/// dirs the core currently believes are (or should be) watched — this is</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-comment">/// recomputed by `reconcile` and always equals `neededDirs fallback DirSessions`</span>
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-comment">/// after any message is applied.</span>
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">State</span> <span class="hljs-symbol">=</span>
<a id="L56"></a><span class="ln">  56</span>      { <span class="hljs-title">DirSessions</span><span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">SessionId</span> list<span class="hljs-symbol">&gt;</span>
<a id="L57"></a><span class="ln">  57</span>        <span class="hljs-title">Pending</span><span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span>
<a id="L58"></a><span class="ln">  58</span>        <span class="hljs-title">Watched</span><span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> }
<a id="L59"></a><span class="ln">  59</span>  
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-keyword">let</span> empty<span class="hljs-symbol">:</span> <span class="hljs-title">State</span> <span class="hljs-symbol">=</span>
<a id="L61"></a><span class="ln">  61</span>      { <span class="hljs-title">DirSessions</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.empty
<a id="L62"></a><span class="ln">  62</span>        <span class="hljs-title">Pending</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.empty
<a id="L63"></a><span class="ln">  63</span>        <span class="hljs-title">Watched</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.empty }
<a id="L64"></a><span class="ln">  64</span>  
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-comment">/// The set of directories that must be watched: the fallback dir (if any)</span>
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-comment">/// plus every dir with at least one real session claim.</span>
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-keyword">let</span> neededDirs (fallbackDir<span class="hljs-symbol">:</span> string option) (dirSessions<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">SessionId</span> list<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L68"></a><span class="ln">  68</span>      <span class="hljs-keyword">let</span> claimed <span class="hljs-symbol">=</span>
<a id="L69"></a><span class="ln">  69</span>        dirSessions
<a id="L70"></a><span class="ln">  70</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toSeq
<a id="L71"></a><span class="ln">  71</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.filter (<span class="hljs-keyword">fun</span> (_, claims) <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">List</span>.isEmpty claims))
<a id="L72"></a><span class="ln">  72</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map fst
<a id="L73"></a><span class="ln">  73</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofSeq
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-keyword">match</span> fallbackDir <span class="hljs-keyword">with</span>
<a id="L75"></a><span class="ln">  75</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> f <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Set</span>.add f claimed
<a id="L76"></a><span class="ln">  76</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> claimed
<a id="L77"></a><span class="ln">  77</span>  
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-comment">/// Recompute Watched from DirSessions and emit Start/Stop effects for the</span>
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-comment">/// diff against the previous Watched set. Called after every message that</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-comment">/// can change which dirs are needed.</span>
<a id="L81"></a><span class="ln">  81</span>    <span class="hljs-keyword">let</span> reconcile (fallbackDir<span class="hljs-symbol">:</span> string option) (state<span class="hljs-symbol">:</span> <span class="hljs-title">State</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">State</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Effect</span> list <span class="hljs-symbol">=</span>
<a id="L82"></a><span class="ln">  82</span>      <span class="hljs-keyword">let</span> needed <span class="hljs-symbol">=</span> neededDirs fallbackDir state.<span class="hljs-title">DirSessions</span>
<a id="L83"></a><span class="ln">  83</span>      <span class="hljs-keyword">let</span> effects <span class="hljs-symbol">=</span>
<a id="L84"></a><span class="ln">  84</span>        [ <span class="hljs-keyword">for</span> d <span class="hljs-keyword">in</span> <span class="hljs-title">Set</span>.difference needed state.<span class="hljs-title">Watched</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">StartWatch</span> d ]
<a id="L85"></a><span class="ln">  85</span>        <span class="hljs-symbol">@</span> [ <span class="hljs-keyword">for</span> d <span class="hljs-keyword">in</span> <span class="hljs-title">Set</span>.difference state.<span class="hljs-title">Watched</span> needed <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">StopWatch</span> d ]
<a id="L86"></a><span class="ln">  86</span>      { state <span class="hljs-keyword">with</span> <span class="hljs-title">Watched</span> <span class="hljs-symbol">=</span> needed }, effects
<a id="L87"></a><span class="ln">  87</span>  
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-comment">/// The pure decision: (fallbackDir, state, msg) -&gt; (newState, effects).</span>
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-comment">/// No IO happens here — the shell runs the returned effects.</span>
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-keyword">let</span> apply (fallbackDir<span class="hljs-symbol">:</span> string option) (state<span class="hljs-symbol">:</span> <span class="hljs-title">State</span>) (msg<span class="hljs-symbol">:</span> <span class="hljs-title">Msg</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">State</span> <span class="hljs-symbol">*</span> <span class="hljs-title">Effect</span> list <span class="hljs-symbol">=</span>
<a id="L91"></a><span class="ln">  91</span>      <span class="hljs-keyword">match</span> msg <span class="hljs-keyword">with</span>
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">AddDirectory</span>(dir, sessionId) <span class="hljs-symbol">-&gt;</span>
<a id="L93"></a><span class="ln">  93</span>        <span class="hljs-keyword">let</span> existing <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.tryFind dir state.<span class="hljs-title">DirSessions</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue []
<a id="L94"></a><span class="ln">  94</span>        <span class="hljs-keyword">let</span> claims <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> <span class="hljs-title">List</span>.contains sessionId existing <span class="hljs-keyword">then</span> existing <span class="hljs-keyword">else</span> sessionId <span class="hljs-symbol">::</span> existing
<a id="L95"></a><span class="ln">  95</span>        reconcile fallbackDir { state <span class="hljs-keyword">with</span> <span class="hljs-title">DirSessions</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.add dir claims state.<span class="hljs-title">DirSessions</span> }
<a id="L96"></a><span class="ln">  96</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RemoveDirectory</span>(dir, sessionId) <span class="hljs-symbol">-&gt;</span>
<a id="L97"></a><span class="ln">  97</span>        <span class="hljs-keyword">let</span> existing <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.tryFind dir state.<span class="hljs-title">DirSessions</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue []
<a id="L98"></a><span class="ln">  98</span>        <span class="hljs-keyword">let</span> dirSessions <span class="hljs-symbol">=</span>
<a id="L99"></a><span class="ln">  99</span>          <span class="hljs-keyword">match</span> existing <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s <span class="hljs-symbol">&lt;&gt;</span> sessionId) <span class="hljs-keyword">with</span>
<a id="L100"></a><span class="ln"> 100</span>          <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Map</span>.remove dir state.<span class="hljs-title">DirSessions</span>
<a id="L101"></a><span class="ln"> 101</span>          <span class="hljs-symbol">|</span> remaining <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Map</span>.add dir remaining state.<span class="hljs-title">DirSessions</span>
<a id="L102"></a><span class="ln"> 102</span>        reconcile fallbackDir { state <span class="hljs-keyword">with</span> <span class="hljs-title">DirSessions</span> <span class="hljs-symbol">=</span> dirSessions }
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SyncToSessions</span> sessions <span class="hljs-symbol">-&gt;</span>
<a id="L104"></a><span class="ln"> 104</span>        <span class="hljs-keyword">let</span> desired <span class="hljs-symbol">=</span> sessions <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map snd <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofList
<a id="L105"></a><span class="ln"> 105</span>        <span class="hljs-keyword">let</span> added <span class="hljs-symbol">=</span>
<a id="L106"></a><span class="ln"> 106</span>          sessions
<a id="L107"></a><span class="ln"> 107</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.fold
<a id="L108"></a><span class="ln"> 108</span>            (<span class="hljs-keyword">fun</span> m (sessionId, dir) <span class="hljs-symbol">-&gt;</span>
<a id="L109"></a><span class="ln"> 109</span>              <span class="hljs-keyword">let</span> existing <span class="hljs-symbol">=</span> <span class="hljs-title">Map</span>.tryFind dir m <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue []
<a id="L110"></a><span class="ln"> 110</span>              <span class="hljs-keyword">let</span> claims <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> <span class="hljs-title">List</span>.contains sessionId existing <span class="hljs-keyword">then</span> existing <span class="hljs-keyword">else</span> sessionId <span class="hljs-symbol">::</span> existing
<a id="L111"></a><span class="ln"> 111</span>              <span class="hljs-title">Map</span>.add dir claims m)
<a id="L112"></a><span class="ln"> 112</span>            state.<span class="hljs-title">DirSessions</span>
<a id="L113"></a><span class="ln"> 113</span>        <span class="hljs-keyword">let</span> kept <span class="hljs-symbol">=</span> added <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.filter (<span class="hljs-keyword">fun</span> dir _ <span class="hljs-symbol">-&gt;</span> desired.<span class="hljs-title">Contains</span> dir)
<a id="L114"></a><span class="ln"> 114</span>        reconcile fallbackDir { state <span class="hljs-keyword">with</span> <span class="hljs-title">DirSessions</span> <span class="hljs-symbol">=</span> kept }
<a id="L115"></a><span class="ln"> 115</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FileSaved</span> path <span class="hljs-symbol">-&gt;</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Pending</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.add path state.<span class="hljs-title">Pending</span> }, [ <span class="hljs-title">ArmDebounce</span> ]
<a id="L116"></a><span class="ln"> 116</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DebounceElapsed</span> <span class="hljs-symbol">-&gt;</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Pending</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Set</span>.empty }, [ <span class="hljs-title">DrainPending</span>(<span class="hljs-title">Set</span>.toList state.<span class="hljs-title">Pending</span>) ]
<a id="L117"></a><span class="ln"> 117</span>  
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-comment">/// Session ID(s) owning the dir that contains `path` (the deepest containing</span>
<a id="L119"></a><span class="ln"> 119</span>    <span class="hljs-comment">/// dir wins; the fallback dir claims no session and is not in DirSessions,</span>
<a id="L120"></a><span class="ln"> 120</span>    <span class="hljs-comment">/// so a path under only the fallback dir resolves to []).</span>
<a id="L121"></a><span class="ln"> 121</span>    <span class="hljs-comment">/// &quot;Contains&quot; is `PathContainment.isWithin`, the one definition: whole path</span>
<a id="L122"></a><span class="ln"> 122</span>    <span class="hljs-comment">/// segments after the platform resolves `.`, `..` and a trailing separator,</span>
<a id="L123"></a><span class="ln"> 123</span>    <span class="hljs-comment">/// compared with the platform&#39;s case rule. `/a/repo2/x.fs` is not inside</span>
<a id="L124"></a><span class="ln"> 124</span>    <span class="hljs-comment">/// `/a/repo`; a text prefix test said it was.</span>
<a id="L125"></a><span class="ln"> 125</span>    <span class="hljs-comment">///</span>
<a id="L126"></a><span class="ln"> 126</span>    <span class="hljs-comment">/// Every save in a watched tree asks this. The path is split once and each directory once, and the walk keeps the</span>
<a id="L127"></a><span class="ln"> 127</span>    <span class="hljs-comment">/// deepest match as it goes: it used to split the path again for every directory, split each match again to sort by</span>
<a id="L128"></a><span class="ln"> 128</span>    <span class="hljs-comment">/// depth, and build a sequence. Two spellings of one directory are the same depth, and the first in the map&#39;s order</span>
<a id="L129"></a><span class="ln"> 129</span>    <span class="hljs-comment">/// keeps the path (the sort was stable).</span>
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-keyword">let</span> sessionsForPath (dirSessions<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">SessionId</span> list<span class="hljs-symbol">&gt;</span>) (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">SessionId</span> list <span class="hljs-symbol">=</span>
<a id="L131"></a><span class="ln"> 131</span>      <span class="hljs-keyword">let</span> pathCase <span class="hljs-symbol">=</span> <span class="hljs-title">PathContainment</span>.<span class="hljs-title">PathCase</span>.ofCurrentOs ()
<a id="L132"></a><span class="ln"> 132</span>      <span class="hljs-keyword">let</span> pathSegments <span class="hljs-symbol">=</span> <span class="hljs-title">PathContainment</span>.fullSegments path
<a id="L133"></a><span class="ln"> 133</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">struct</span> (_, owners) <span class="hljs-symbol">=</span>
<a id="L134"></a><span class="ln"> 134</span>        dirSessions
<a id="L135"></a><span class="ln"> 135</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.fold
<a id="L136"></a><span class="ln"> 136</span>          (<span class="hljs-keyword">fun</span> (<span class="hljs-keyword">struct</span> (deepest, _) <span class="hljs-keyword">as</span> best) dir sessions <span class="hljs-symbol">-&gt;</span>
<a id="L137"></a><span class="ln"> 137</span>            <span class="hljs-keyword">let</span> rootSegments <span class="hljs-symbol">=</span> <span class="hljs-title">PathContainment</span>.fullSegments dir
<a id="L138"></a><span class="ln"> 138</span>            <span class="hljs-keyword">let</span> depth <span class="hljs-symbol">=</span> <span class="hljs-title">List</span>.length rootSegments
<a id="L139"></a><span class="ln"> 139</span>            <span class="hljs-keyword">match</span> depth <span class="hljs-symbol">&gt;</span> deepest <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">PathContainment</span>.segmentsWithin pathCase rootSegments pathSegments <span class="hljs-keyword">with</span>
<a id="L140"></a><span class="ln"> 140</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">struct</span> (depth, sessions)
<a id="L141"></a><span class="ln"> 141</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> best)
<a id="L142"></a><span class="ln"> 142</span>          (<span class="hljs-keyword">struct</span> (<span class="hljs-symbol">-</span><span class="hljs-number">1</span>, []))
<a id="L143"></a><span class="ln"> 143</span>      owners
<a id="L144"></a><span class="ln"> 144</span>  
<a id="L145"></a><span class="ln"> 145</span>    <span class="hljs-comment">/// Whether `path` is under a directory that is CURRENTLY watched (a claimed</span>
<a id="L146"></a><span class="ln"> 146</span>    <span class="hljs-comment">/// session dir OR the session-less fallback dir). The shell uses this, not</span>
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-comment">/// `sessionsForPath`, to decide whether to fire FileContentChanged on a drain:</span>
<a id="L148"></a><span class="ln"> 148</span>    <span class="hljs-comment">/// a file under the fallback dir fires FileContentChanged with no session</span>
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-comment">/// (the fallback contract), while a save queued before its dir was removed</span>
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-comment">/// resolves to a dir no longer in `Watched` and is dropped (the stale case).</span>
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-keyword">let</span> isUnderWatchedDir (watched<span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span>) (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L152"></a><span class="ln"> 152</span>      <span class="hljs-keyword">let</span> pathCase <span class="hljs-symbol">=</span> <span class="hljs-title">PathContainment</span>.<span class="hljs-title">PathCase</span>.ofCurrentOs ()
<a id="L153"></a><span class="ln"> 153</span>      watched <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.exists (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PathContainment</span>.isWithin pathCase dir path)
<a id="L154"></a><span class="ln"> 154</span>  
<a id="L155"></a><span class="ln"> 155</span>  <span class="hljs-comment">/// What the live-test watcher does with a file that is not F# source: a project file, props, targets, a lock file, the</span>
<a id="L156"></a><span class="ln"> 156</span>  <span class="hljs-comment">/// SDK pin, or a data file in the project&#39;s folder. The watcher used to see `.fs` and `.fsx` only, so a changed package</span>
<a id="L157"></a><span class="ln"> 157</span>  <span class="hljs-comment">/// version or fixture never reached live testing and the status stayed green over a build that no longer matched it.</span>
<a id="L158"></a><span class="ln"> 158</span>  <span class="hljs-comment">///</span>
<a id="L159"></a><span class="ln"> 159</span>  <span class="hljs-comment">/// The rule is the landing gate&#39;s (`ProjectFileChange.select`, see docs/decisions.md): an edit that only changes a</span>
<a id="L160"></a><span class="ln"> 160</span>  <span class="hljs-comment">/// project&#39;s compile list runs the tests that cover the files at and after the first difference, and any other change to a</span>
<a id="L161"></a><span class="ln"> 161</span>  <span class="hljs-comment">/// build input runs the whole suite. Either way the session is rebuilt first, since only a build reads these files.</span>
<a id="L162"></a><span class="ln"> 162</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">LiveTestBuildInput</span> <span class="hljs-symbol">=</span>
<a id="L163"></a><span class="ln"> 163</span>  
<a id="L164"></a><span class="ln"> 164</span>    <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>
<a id="L165"></a><span class="ln"> 165</span>    <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>
<a id="L166"></a><span class="ln"> 166</span>  
<a id="L167"></a><span class="ln"> 167</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L168"></a><span class="ln"> 168</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">BuildInputKind</span> <span class="hljs-symbol">=</span>
<a id="L169"></a><span class="ln"> 169</span>      <span class="hljs-comment">/// A `.fsproj`, `.csproj` or `.vbproj`: its text is diffed against the text the watcher saw last.</span>
<a id="L170"></a><span class="ln"> 170</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ProjectFile</span>
<a id="L171"></a><span class="ln"> 171</span>      <span class="hljs-comment">/// Anything else a build reads: props, targets, a lock file, the SDK pin, a resource or data file. Any change to its</span>
<a id="L172"></a><span class="ln"> 172</span>      <span class="hljs-comment">/// content can reach any test.</span>
<a id="L173"></a><span class="ln"> 173</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OtherInput</span>
<a id="L174"></a><span class="ln"> 174</span>  
<a id="L175"></a><span class="ln"> 175</span>    <span class="hljs-comment">/// What a changed file under a watched directory is to live testing.</span>
<a id="L176"></a><span class="ln"> 176</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L177"></a><span class="ln"> 177</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">WatchedFile</span> <span class="hljs-symbol">=</span>
<a id="L178"></a><span class="ln"> 178</span>      <span class="hljs-comment">/// `.fs` or `.fsx`: the source save path, unchanged.</span>
<a id="L179"></a><span class="ln"> 179</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Source</span>
<a id="L180"></a><span class="ln"> 180</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">BuildInput</span> <span class="hljs-keyword">of</span> <span class="hljs-title">BuildInputKind</span>
<a id="L181"></a><span class="ln"> 181</span>      <span class="hljs-comment">/// Nothing to run: an editor&#39;s scratch file, a test run&#39;s own output, or a file no build reads.</span>
<a id="L182"></a><span class="ln"> 182</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ignored</span> <span class="hljs-keyword">of</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FileWatcher</span>.<span class="hljs-title">WatchDrop</span>
<a id="L183"></a><span class="ln"> 183</span>  
<a id="L184"></a><span class="ln"> 184</span>    <span class="hljs-comment">/// File names an editor or a test run writes next to real files while saving or failing: vim&#39;s `name~`, `.name.swp` and</span>
<a id="L185"></a><span class="ln"> 185</span>    <span class="hljs-comment">/// its `4913` write probe, Emacs&#39; `.#name`, `~name` and `name.tmp`, and Verify&#39;s `name.received.ext`. A run that wrote</span>
<a id="L186"></a><span class="ln"> 186</span>    <span class="hljs-comment">/// a received file and was then woken by it would never stop.</span>
<a id="L187"></a><span class="ln"> 187</span>    <span class="hljs-keyword">let</span> isScratchName (fileName<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L188"></a><span class="ln"> 188</span>      <span class="hljs-keyword">let</span> lower <span class="hljs-symbol">=</span> fileName.<span class="hljs-title">ToLowerInvariant</span>()
<a id="L189"></a><span class="ln"> 189</span>      lower.<span class="hljs-title">StartsWith</span> <span class="hljs-string">&quot;~&quot;</span>
<a id="L190"></a><span class="ln"> 190</span>      <span class="hljs-symbol">||</span> lower.<span class="hljs-title">StartsWith</span> <span class="hljs-string">&quot;.#&quot;</span>
<a id="L191"></a><span class="ln"> 191</span>      <span class="hljs-symbol">||</span> lower.<span class="hljs-title">EndsWith</span> <span class="hljs-string">&quot;~&quot;</span>
<a id="L192"></a><span class="ln"> 192</span>      <span class="hljs-symbol">||</span> lower.<span class="hljs-title">EndsWith</span> <span class="hljs-string">&quot;.tmp&quot;</span>
<a id="L193"></a><span class="ln"> 193</span>      <span class="hljs-symbol">||</span> lower.<span class="hljs-title">EndsWith</span> <span class="hljs-string">&quot;.swp&quot;</span>
<a id="L194"></a><span class="ln"> 194</span>      <span class="hljs-symbol">||</span> lower.<span class="hljs-title">EndsWith</span> <span class="hljs-string">&quot;.swo&quot;</span>
<a id="L195"></a><span class="ln"> 195</span>      <span class="hljs-symbol">||</span> lower.<span class="hljs-title">EndsWith</span> <span class="hljs-string">&quot;.swx&quot;</span>
<a id="L196"></a><span class="ln"> 196</span>      <span class="hljs-symbol">||</span> lower <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;4913&quot;</span>
<a id="L197"></a><span class="ln"> 197</span>      <span class="hljs-symbol">||</span> lower.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;.received.&quot;</span>
<a id="L198"></a><span class="ln"> 198</span>  
<a id="L199"></a><span class="ln"> 199</span>    <span class="hljs-keyword">let</span> classify (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">WatchedFile</span> <span class="hljs-symbol">=</span>
<a id="L200"></a><span class="ln"> 200</span>      <span class="hljs-keyword">let</span> normalized <span class="hljs-symbol">=</span> path.<span class="hljs-title">Replace</span>(&#39;\\&#39;, &#39;<span class="hljs-symbol">/</span>&#39;)
<a id="L201"></a><span class="ln"> 201</span>      <span class="hljs-keyword">let</span> fileName <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span> normalized
<a id="L202"></a><span class="ln"> 202</span>      <span class="hljs-keyword">let</span> lower <span class="hljs-symbol">=</span> fileName.<span class="hljs-title">ToLowerInvariant</span>()
<a id="L203"></a><span class="ln"> 203</span>      <span class="hljs-comment">// The daemon writes its own state under &lt;session&gt;/.SageFs (warmup replay cache, manifests, friction DB).</span>
<a id="L204"></a><span class="ln"> 204</span>      <span class="hljs-comment">// Reading that as a build input makes every state write rebuild the session that wrote it, which writes</span>
<a id="L205"></a><span class="ln"> 205</span>      <span class="hljs-comment">// state again — a loop that leaves every row Stale/BuildDisagrees and never settles.</span>
<a id="L206"></a><span class="ln"> 206</span>      <span class="hljs-keyword">match</span> normalized.<span class="hljs-title">Split</span>(&#39;<span class="hljs-symbol">/</span>&#39;) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.exists (<span class="hljs-keyword">fun</span> part <span class="hljs-symbol">-&gt;</span> part <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;.SageFs&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L207"></a><span class="ln"> 207</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WatchedFile</span>.<span class="hljs-title">Ignored</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FileWatcher</span>.<span class="hljs-title">WatchDrop</span>.<span class="hljs-title">UnwatchedExtension</span>
<a id="L208"></a><span class="ln"> 208</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L209"></a><span class="ln"> 209</span>        <span class="hljs-keyword">match</span> isScratchName fileName <span class="hljs-keyword">with</span>
<a id="L210"></a><span class="ln"> 210</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WatchedFile</span>.<span class="hljs-title">Ignored</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FileWatcher</span>.<span class="hljs-title">WatchDrop</span>.<span class="hljs-title">TemporaryFile</span>
<a id="L211"></a><span class="ln"> 211</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L212"></a><span class="ln"> 212</span>          <span class="hljs-keyword">match</span> lower.<span class="hljs-title">EndsWith</span> <span class="hljs-string">&quot;.fs&quot;</span> <span class="hljs-symbol">||</span> lower.<span class="hljs-title">EndsWith</span> <span class="hljs-string">&quot;.fsx&quot;</span> <span class="hljs-keyword">with</span>
<a id="L213"></a><span class="ln"> 213</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WatchedFile</span>.<span class="hljs-title">Source</span>
<a id="L214"></a><span class="ln"> 214</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L215"></a><span class="ln"> 215</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">CohortLandingPlan</span>.kindByName path <span class="hljs-keyword">with</span>
<a id="L216"></a><span class="ln"> 216</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">CohortLandingPlan</span>.<span class="hljs-title">FileByName</span>.<span class="hljs-title">ProjectFile</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WatchedFile</span>.<span class="hljs-title">BuildInput</span> <span class="hljs-title">BuildInputKind</span>.<span class="hljs-title">ProjectFile</span>
<a id="L217"></a><span class="ln"> 217</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">CohortLandingPlan</span>.<span class="hljs-title">FileByName</span>.<span class="hljs-title">BuildInputByName</span>
<a id="L218"></a><span class="ln"> 218</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">CohortLandingPlan</span>.<span class="hljs-title">FileByName</span>.<span class="hljs-title">CompiledSource</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WatchedFile</span>.<span class="hljs-title">BuildInput</span> <span class="hljs-title">BuildInputKind</span>.<span class="hljs-title">OtherInput</span>
<a id="L219"></a><span class="ln"> 219</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">CohortLandingPlan</span>.<span class="hljs-title">FileByName</span>.<span class="hljs-title">Inert</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WatchedFile</span>.<span class="hljs-title">Ignored</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FileWatcher</span>.<span class="hljs-title">WatchDrop</span>.<span class="hljs-title">UnwatchedExtension</span>
<a id="L220"></a><span class="ln"> 220</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">CohortLandingPlan</span>.<span class="hljs-title">FileByName</span>.<span class="hljs-title">Content</span> <span class="hljs-symbol">-&gt;</span>
<a id="L221"></a><span class="ln"> 221</span>              <span class="hljs-comment">// A dotfile (.editorconfig, .DS_Store, .gitattributes) is tooling state, not something a test reads.</span>
<a id="L222"></a><span class="ln"> 222</span>              <span class="hljs-keyword">match</span> fileName.<span class="hljs-title">StartsWith</span> <span class="hljs-string">&quot;.&quot;</span> <span class="hljs-keyword">with</span>
<a id="L223"></a><span class="ln"> 223</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WatchedFile</span>.<span class="hljs-title">Ignored</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FileWatcher</span>.<span class="hljs-title">WatchDrop</span>.<span class="hljs-title">UnwatchedExtension</span>
<a id="L224"></a><span class="ln"> 224</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WatchedFile</span>.<span class="hljs-title">BuildInput</span> <span class="hljs-title">BuildInputKind</span>.<span class="hljs-title">OtherInput</span>
<a id="L225"></a><span class="ln"> 225</span>  
<a id="L226"></a><span class="ln"> 226</span>    <span class="hljs-comment">/// Why the live-test watcher drops an event, or `None` when it queues it. Source keeps the `.fs`/`.fsx` filter it</span>
<a id="L227"></a><span class="ln"> 227</span>    <span class="hljs-comment">/// always had; a build input passes the same bin/obj and pattern checks with its own extension; a scratch file or a</span>
<a id="L228"></a><span class="ln"> 228</span>    <span class="hljs-comment">/// document is dropped by name. `config.Extensions` is ignored: the kind of file decides it.</span>
<a id="L229"></a><span class="ln"> 229</span>    <span class="hljs-keyword">let</span> dropReason (config<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FileWatcher</span>.<span class="hljs-title">WatchConfig</span>) (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FileWatcher</span>.<span class="hljs-title">WatchDrop</span> option <span class="hljs-symbol">=</span>
<a id="L230"></a><span class="ln"> 230</span>      <span class="hljs-keyword">let</span> watchedAs (extensions<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FileWatcher</span>.dropReason { config <span class="hljs-keyword">with</span> <span class="hljs-title">Extensions</span> <span class="hljs-symbol">=</span> extensions } path
<a id="L231"></a><span class="ln"> 231</span>      <span class="hljs-keyword">match</span> classify path <span class="hljs-keyword">with</span>
<a id="L232"></a><span class="ln"> 232</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WatchedFile</span>.<span class="hljs-title">Ignored</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> reason
<a id="L233"></a><span class="ln"> 233</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WatchedFile</span>.<span class="hljs-title">Source</span> <span class="hljs-symbol">-&gt;</span> watchedAs [ <span class="hljs-string">&quot;.fs&quot;</span>; <span class="hljs-string">&quot;.fsx&quot;</span> ]
<a id="L234"></a><span class="ln"> 234</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WatchedFile</span>.<span class="hljs-title">BuildInput</span> _ <span class="hljs-symbol">-&gt;</span> watchedAs [ <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">GetExtension</span>(path).<span class="hljs-title">ToLowerInvariant</span>() ]
<a id="L235"></a><span class="ln"> 235</span>  
<a id="L236"></a><span class="ln"> 236</span>    <span class="hljs-comment">/// What a change to a build input asks of live testing.</span>
<a id="L237"></a><span class="ln"> 237</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L238"></a><span class="ln"> 238</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Action</span> <span class="hljs-symbol">=</span>
<a id="L239"></a><span class="ln"> 239</span>      <span class="hljs-comment">/// The file states what it stated before (a save with no change, whitespace or a comment in a project file).</span>
<a id="L240"></a><span class="ln"> 240</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unchanged</span>
<a id="L241"></a><span class="ln"> 241</span>      <span class="hljs-comment">/// Rebuild, then run this selection.</span>
<a id="L242"></a><span class="ln"> 242</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Run</span> <span class="hljs-keyword">of</span> <span class="hljs-title">ProjectFileChange</span>.<span class="hljs-title">Selection</span>
<a id="L243"></a><span class="ln"> 243</span>  
<a id="L244"></a><span class="ln"> 244</span>    <span class="hljs-comment">/// The decision for one changed build input. `relativePath` is the file&#39;s path under the session&#39;s directory, so the</span>
<a id="L245"></a><span class="ln"> 245</span>    <span class="hljs-comment">/// compile list resolves the way the landing gate resolves it; `readText` reads a source file by that same kind of path.</span>
<a id="L246"></a><span class="ln"> 246</span>    <span class="hljs-comment">/// For a project file `before` and `after` are its texts (`None` for a side that did not exist). For any other input</span>
<a id="L247"></a><span class="ln"> 247</span>    <span class="hljs-comment">/// they are fingerprints of its content.</span>
<a id="L248"></a><span class="ln"> 248</span>    <span class="hljs-keyword">let</span> decide
<a id="L249"></a><span class="ln"> 249</span>      (readText<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> string option)
<a id="L250"></a><span class="ln"> 250</span>      (relativePath<span class="hljs-symbol">:</span> string)
<a id="L251"></a><span class="ln"> 251</span>      (kind<span class="hljs-symbol">:</span> <span class="hljs-title">BuildInputKind</span>)
<a id="L252"></a><span class="ln"> 252</span>      (before<span class="hljs-symbol">:</span> string option)
<a id="L253"></a><span class="ln"> 253</span>      (after<span class="hljs-symbol">:</span> string option)
<a id="L254"></a><span class="ln"> 254</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">Action</span> <span class="hljs-symbol">=</span>
<a id="L255"></a><span class="ln"> 255</span>      <span class="hljs-keyword">match</span> kind <span class="hljs-keyword">with</span>
<a id="L256"></a><span class="ln"> 256</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">BuildInputKind</span>.<span class="hljs-title">ProjectFile</span> <span class="hljs-symbol">-&gt;</span>
<a id="L257"></a><span class="ln"> 257</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">ProjectFileChange</span>.diff relativePath before after <span class="hljs-keyword">with</span>
<a id="L258"></a><span class="ln"> 258</span>        <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Action</span>.<span class="hljs-title">Unchanged</span>
<a id="L259"></a><span class="ln"> 259</span>        <span class="hljs-symbol">|</span> changes <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Action</span>.<span class="hljs-title">Run</span> (<span class="hljs-title">ProjectFileChange</span>.<span class="hljs-keyword">select</span> readText changes)
<a id="L260"></a><span class="ln"> 260</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">BuildInputKind</span>.<span class="hljs-title">OtherInput</span> <span class="hljs-symbol">-&gt;</span>
<a id="L261"></a><span class="ln"> 261</span>        <span class="hljs-keyword">match</span> before <span class="hljs-symbol">=</span> after <span class="hljs-keyword">with</span>
<a id="L262"></a><span class="ln"> 262</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Action</span>.<span class="hljs-title">Unchanged</span>
<a id="L263"></a><span class="ln"> 263</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Action</span>.<span class="hljs-title">Run</span> (<span class="hljs-title">ProjectFileChange</span>.<span class="hljs-title">Selection</span>.<span class="hljs-title">WholeSuite</span> [ <span class="hljs-title">ProjectFileChange</span>.<span class="hljs-title">Change</span>.<span class="hljs-title">OtherBuildInput</span> relativePath ])
<a id="L264"></a><span class="ln"> 264</span>  
<a id="L265"></a><span class="ln"> 265</span>    <span class="hljs-comment">/// Each test&#39;s covered files from the session&#39;s coverage, the way the landing gate reads them: `None` for a test whose</span>
<a id="L266"></a><span class="ln"> 266</span>    <span class="hljs-comment">/// coverage cannot be trusted (no instrumentation, or a bitmap of another size), so the selection keeps it.</span>
<a id="L267"></a><span class="ln"> 267</span>    <span class="hljs-keyword">let</span> coveredFilesOf
<a id="L268"></a><span class="ln"> 268</span>      (blind<span class="hljs-symbol">:</span> string list)
<a id="L269"></a><span class="ln"> 269</span>      (maps<span class="hljs-symbol">:</span> <span class="hljs-title">InstrumentationMap</span> array)
<a id="L270"></a><span class="ln"> 270</span>      (bitmaps<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">TestId</span>, <span class="hljs-title">CoverageBitmap</span><span class="hljs-symbol">&gt;</span>)
<a id="L271"></a><span class="ln"> 271</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">TestId</span> <span class="hljs-symbol">-&gt;</span> string list option <span class="hljs-symbol">=</span>
<a id="L272"></a><span class="ln"> 272</span>      <span class="hljs-keyword">let</span> merged <span class="hljs-symbol">=</span> <span class="hljs-title">InstrumentationMap</span>.merge maps
<a id="L273"></a><span class="ln"> 273</span>      <span class="hljs-keyword">fun</span> testId <span class="hljs-symbol">-&gt;</span>
<a id="L274"></a><span class="ln"> 274</span>        <span class="hljs-keyword">match</span> merged.<span class="hljs-title">Slots</span>.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L275"></a><span class="ln"> 275</span>        <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L276"></a><span class="ln"> 276</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L277"></a><span class="ln"> 277</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Map</span>.tryFind testId bitmaps <span class="hljs-keyword">with</span>
<a id="L278"></a><span class="ln"> 278</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> bitmap <span class="hljs-keyword">when</span> bitmap.<span class="hljs-title">Count</span> <span class="hljs-symbol">=</span> merged.<span class="hljs-title">TotalProbes</span> <span class="hljs-symbol">&amp;&amp;</span> bitmap.<span class="hljs-title">Count</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span>
<a id="L279"></a><span class="ln"> 279</span>            <span class="hljs-title">Some</span> (<span class="hljs-title">InputHashCoverage</span>.selectionFiles blind merged bitmap)
<a id="L280"></a><span class="ln"> 280</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L281"></a><span class="ln"> 281</span>  
<a id="L282"></a><span class="ln"> 282</span>    <span class="hljs-comment">/// The tests a selection runs. A narrow that selects nothing runs the whole suite, the landing gate&#39;s floor: a build</span>
<a id="L283"></a><span class="ln"> 283</span>    <span class="hljs-comment">/// input changed, and a run of nothing would leave every result standing over a build it no longer describes.</span>
<a id="L284"></a><span class="ln"> 284</span>    <span class="hljs-keyword">let</span> testsFor
<a id="L285"></a><span class="ln"> 285</span>      (selection<span class="hljs-symbol">:</span> <span class="hljs-title">ProjectFileChange</span>.<span class="hljs-title">Selection</span>)
<a id="L286"></a><span class="ln"> 286</span>      (coveredFilesOf<span class="hljs-symbol">:</span> <span class="hljs-title">TestId</span> <span class="hljs-symbol">-&gt;</span> string list option)
<a id="L287"></a><span class="ln"> 287</span>      (tests<span class="hljs-symbol">:</span> <span class="hljs-title">TestCase</span> array)
<a id="L288"></a><span class="ln"> 288</span>      <span class="hljs-symbol">:</span> <span class="hljs-title">TestCase</span> array <span class="hljs-symbol">=</span>
<a id="L289"></a><span class="ln"> 289</span>      <span class="hljs-keyword">match</span> selection <span class="hljs-keyword">with</span>
<a id="L290"></a><span class="ln"> 290</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ProjectFileChange</span>.<span class="hljs-title">Selection</span>.<span class="hljs-title">WholeSuite</span> _ <span class="hljs-symbol">-&gt;</span> tests
<a id="L291"></a><span class="ln"> 291</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ProjectFileChange</span>.<span class="hljs-title">Selection</span>.<span class="hljs-title">NarrowToFiles</span> files <span class="hljs-symbol">-&gt;</span>
<a id="L292"></a><span class="ln"> 292</span>        <span class="hljs-keyword">let</span> chosen <span class="hljs-symbol">=</span>
<a id="L293"></a><span class="ln"> 293</span>          <span class="hljs-title">AffectedTests</span>.affected files coveredFilesOf (tests <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> test <span class="hljs-symbol">-&gt;</span> test.<span class="hljs-title">Id</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofList
<a id="L294"></a><span class="ln"> 294</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Set</span>.isEmpty chosen <span class="hljs-keyword">with</span>
<a id="L295"></a><span class="ln"> 295</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> tests
<a id="L296"></a><span class="ln"> 296</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> tests <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> test <span class="hljs-symbol">-&gt;</span> chosen.<span class="hljs-title">Contains</span> test.<span class="hljs-title">Id</span>)
<a id="L297"></a><span class="ln"> 297</span>  
<a id="L298"></a><span class="ln"> 298</span>    <span class="hljs-comment">/// A build input&#39;s content as the watcher compares it: a project file&#39;s text, any other input&#39;s SHA-256. `None` when</span>
<a id="L299"></a><span class="ln"> 299</span>    <span class="hljs-comment">/// the file is gone or cannot be read.</span>
<a id="L300"></a><span class="ln"> 300</span>    <span class="hljs-keyword">let</span> read (kind<span class="hljs-symbol">:</span> <span class="hljs-title">BuildInputKind</span>) (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L301"></a><span class="ln"> 301</span>      <span class="hljs-keyword">try</span>
<a id="L302"></a><span class="ln"> 302</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> path, kind <span class="hljs-keyword">with</span>
<a id="L303"></a><span class="ln"> 303</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L304"></a><span class="ln"> 304</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, <span class="hljs-title">BuildInputKind</span>.<span class="hljs-title">ProjectFile</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span> path)
<a id="L305"></a><span class="ln"> 305</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, <span class="hljs-title">BuildInputKind</span>.<span class="hljs-title">OtherInput</span> <span class="hljs-symbol">-&gt;</span>
<a id="L306"></a><span class="ln"> 306</span>          <span class="hljs-keyword">use</span> stream <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">File</span>.<span class="hljs-title">OpenRead</span> path
<a id="L307"></a><span class="ln"> 307</span>          <span class="hljs-title">Some</span> (<span class="hljs-title">System</span>.<span class="hljs-title">Convert</span>.<span class="hljs-title">ToHexString</span>(<span class="hljs-title">System</span>.<span class="hljs-title">Security</span>.<span class="hljs-title">Cryptography</span>.<span class="hljs-title">SHA256</span>.<span class="hljs-title">HashData</span> stream))
<a id="L308"></a><span class="ln"> 308</span>      <span class="hljs-keyword">with</span>
<a id="L309"></a><span class="ln"> 309</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span>
<a id="L310"></a><span class="ln"> 310</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">UnauthorizedAccessException</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L311"></a><span class="ln"> 311</span>  
<a id="L312"></a><span class="ln"> 312</span>    <span class="hljs-comment">/// What each build input under the watched directories said when the watcher last read it, and the decision for the</span>
<a id="L313"></a><span class="ln"> 313</span>    <span class="hljs-comment">/// next change against it. The impure edge of `decide`: it reads files. Owned by the watcher&#39;s mailbox loop, the</span>
<a id="L314"></a><span class="ln"> 314</span>    <span class="hljs-comment">/// only caller, so it takes no lock.</span>
<a id="L315"></a><span class="ln"> 315</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Store</span>() <span class="hljs-symbol">=</span>
<a id="L316"></a><span class="ln"> 316</span>      <span class="hljs-keyword">let</span> lastSeen <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">Dictionary</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span>()
<a id="L317"></a><span class="ln"> 317</span>  
<a id="L318"></a><span class="ln"> 318</span>      <span class="hljs-comment">/// Read every project file under `dir` (pruned the way the watcher prunes), so the first edit to one is diffed</span>
<a id="L319"></a><span class="ln"> 319</span>      <span class="hljs-comment">/// against the text it had and a compile-list edit narrows from the start. Other inputs are not read ahead: their</span>
<a id="L320"></a><span class="ln"> 320</span>      <span class="hljs-comment">/// first change runs the whole suite, which is what any change to them does.</span>
<a id="L321"></a><span class="ln"> 321</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">Seed</span>(dir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L322"></a><span class="ln"> 322</span>        <span class="hljs-keyword">for</span> watched <span class="hljs-keyword">in</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">FileWatcher</span>.watchableDirs dir <span class="hljs-title">SageFs</span>.<span class="hljs-title">FileWatcher</span>.hasCheckoutMarker <span class="hljs-keyword">do</span>
<a id="L323"></a><span class="ln"> 323</span>          <span class="hljs-keyword">try</span>
<a id="L324"></a><span class="ln"> 324</span>            <span class="hljs-keyword">for</span> file <span class="hljs-keyword">in</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">Directory</span>.<span class="hljs-title">EnumerateFiles</span> watched <span class="hljs-keyword">do</span>
<a id="L325"></a><span class="ln"> 325</span>              <span class="hljs-keyword">match</span> classify file <span class="hljs-keyword">with</span>
<a id="L326"></a><span class="ln"> 326</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">WatchedFile</span>.<span class="hljs-title">BuildInput</span> <span class="hljs-title">BuildInputKind</span>.<span class="hljs-title">ProjectFile</span> <span class="hljs-symbol">-&gt;</span>
<a id="L327"></a><span class="ln"> 327</span>                read <span class="hljs-title">BuildInputKind</span>.<span class="hljs-title">ProjectFile</span> file <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.iter (<span class="hljs-keyword">fun</span> text <span class="hljs-symbol">-&gt;</span> lastSeen[file] <span class="hljs-symbol">&lt;-</span> text)
<a id="L328"></a><span class="ln"> 328</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">WatchedFile</span>.<span class="hljs-title">BuildInput</span> <span class="hljs-title">BuildInputKind</span>.<span class="hljs-title">OtherInput</span>
<a id="L329"></a><span class="ln"> 329</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">WatchedFile</span>.<span class="hljs-title">Source</span>
<a id="L330"></a><span class="ln"> 330</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">WatchedFile</span>.<span class="hljs-title">Ignored</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L331"></a><span class="ln"> 331</span>          <span class="hljs-keyword">with</span>
<a id="L332"></a><span class="ln"> 332</span>          <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span>
<a id="L333"></a><span class="ln"> 333</span>          <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">UnauthorizedAccessException</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L334"></a><span class="ln"> 334</span>  
<a id="L335"></a><span class="ln"> 335</span>      <span class="hljs-comment">/// Decide a change to `path`, a build input under one of `watched`, and remember what it says now. The compile list</span>
<a id="L336"></a><span class="ln"> 336</span>      <span class="hljs-comment">/// resolves against the deepest watched directory holding the file, the way the landing gate resolves it against</span>
<a id="L337"></a><span class="ln"> 337</span>      <span class="hljs-comment">/// the repository root.</span>
<a id="L338"></a><span class="ln"> 338</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">Decide</span>(watched<span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span>, path<span class="hljs-symbol">:</span> string, kind<span class="hljs-symbol">:</span> <span class="hljs-title">BuildInputKind</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Action</span> <span class="hljs-symbol">=</span>
<a id="L339"></a><span class="ln"> 339</span>        <span class="hljs-keyword">let</span> pathCase <span class="hljs-symbol">=</span> <span class="hljs-title">PathContainment</span>.<span class="hljs-title">PathCase</span>.ofCurrentOs ()
<a id="L340"></a><span class="ln"> 340</span>        <span class="hljs-keyword">let</span> root <span class="hljs-symbol">=</span>
<a id="L341"></a><span class="ln"> 341</span>          watched
<a id="L342"></a><span class="ln"> 342</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.filter (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PathContainment</span>.isWithin pathCase dir path)
<a id="L343"></a><span class="ln"> 343</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.fold (<span class="hljs-keyword">fun</span> (best<span class="hljs-symbol">:</span> string) dir <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">match</span> dir.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> best.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> dir <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> best) <span class="hljs-string">&quot;&quot;</span>
<a id="L344"></a><span class="ln"> 344</span>        <span class="hljs-keyword">let</span> relative <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">GetRelativePath</span>(root, path).<span class="hljs-title">Replace</span>(&#39;\\&#39;, &#39;<span class="hljs-symbol">/</span>&#39;)
<a id="L345"></a><span class="ln"> 345</span>        <span class="hljs-keyword">let</span> readText (file<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L346"></a><span class="ln"> 346</span>          <span class="hljs-keyword">try</span> <span class="hljs-title">Some</span> (<span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span>(<span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(root, file)))
<a id="L347"></a><span class="ln"> 347</span>          <span class="hljs-keyword">with</span>
<a id="L348"></a><span class="ln"> 348</span>          <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">IOException</span>
<a id="L349"></a><span class="ln"> 349</span>          <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">UnauthorizedAccessException</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L350"></a><span class="ln"> 350</span>        <span class="hljs-keyword">let</span> before <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> lastSeen.<span class="hljs-title">TryGetValue</span> path <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, seen <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> seen <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L351"></a><span class="ln"> 351</span>        <span class="hljs-keyword">let</span> after <span class="hljs-symbol">=</span> read kind path
<a id="L352"></a><span class="ln"> 352</span>        <span class="hljs-keyword">match</span> after <span class="hljs-keyword">with</span>
<a id="L353"></a><span class="ln"> 353</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> now <span class="hljs-symbol">-&gt;</span> lastSeen[path] <span class="hljs-symbol">&lt;-</span> now
<a id="L354"></a><span class="ln"> 354</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> lastSeen.<span class="hljs-title">Remove</span> path <span class="hljs-symbol">|&gt;</span> ignore
<a id="L355"></a><span class="ln"> 355</span>        decide readText relative kind before after
<a id="L356"></a><span class="ln"> 356</span>  
</pre></body></html>