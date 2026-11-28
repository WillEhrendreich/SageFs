<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/MemorySupervisor.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/MemorySupervisor.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// A pure policy for shedding load before the daemon starves the machine.</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// Twice in one night the daemon&#39;s own RSS grew past 50GB of a 62GB box,</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// pinned a core, stopped answering HTTP, and starved every other process on</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// the machine until someone killed it by hand — while every session read</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// Ready and nothing in SageFs noticed. `HealthWatch`/`HealthAnomaly` are the</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// half that notices. This is the half that acts.</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">///</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// Everything here is a pure function of a snapshot: the daemon&#39;s own RSS,</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// the machine&#39;s available memory, and what each session is doing right now.</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// The daemon (or a Simulation harness) supplies the snapshot and carries the</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// returned `MemoryPressure` forward as the next call&#39;s `current` — the only</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// state this module owns is that one enum, threaded by the caller exactly</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// like `HealthAnomaly.State` is. `MemoryPressure` is shared with job 5&#39;s</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// expensive-work lease (`ExpensiveWorkLease.fs`) — this module and that one</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// react to the identical reading, never two competing ones.</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">///</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// THREE LEVELS, ESCALATING, WITH HYSTERESIS:</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">///   - `Normal` — nothing to shed. Dead sessions are still reaped even here:</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">///     freeing a session that is already gone has no downside at any</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">///     pressure level, so reaping is not gated on `MemoryPressure` at all.</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">///   - `Tight` — on top of reaping, idle (never active-viewed) sessions are</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">///     stopped, oldest-idle first, until the level clears.</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">///   - `Critical` — on top of both, new sessions are refused with a reason a</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">///     caller can show a user or an agent.</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">/// Each tier&#39;s enter/exit thresholds are DIFFERENT (`ShedEnterFrac` &lt;</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">/// `ShedExitFrac`, `RefuseEnterFrac` &lt; `RefuseExitFrac`) — the same</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">/// breach/clear-with-a-dead-zone hysteresis `HealthAnomaly.fs` uses for its</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">/// CUSUM verdicts, for the same reason: a single threshold that available</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-comment">/// memory happens to hover around would flap the level (and the actions it</span>
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-comment">/// drives) every sample. Two thresholds per tier mean a value has to</span>
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">/// recover PAST the entry point, not just twitch above it, before the level</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">/// steps back down.</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">///</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// WHAT THIS MODULE NEVER DOES: it never proposes stopping a session the</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-comment">/// caller marks `IsUserActive` — the session currently being viewed or</span>
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-comment">/// evaluated. If every session is active, `Tight`/`Critical` still refuse</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-comment">/// new work and still reap the dead, but idle-shedding contributes nothing;</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-comment">/// the daemon degrades honestly (refusing new sessions, saying why) rather</span>
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">/// than silently killing the one thing the user is looking at.</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">MemorySupervisor</span> <span class="hljs-symbol">=</span>
<a id="L45"></a><span class="ln">  45</span>  
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-comment">/// Every fraction here is `available / total` machine memory — scale-free,</span>
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-comment">/// so the same thresholds apply whether the box has 16GB or 512GB.</span>
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Thresholds</span> <span class="hljs-symbol">=</span> {
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-comment">/// At or below this fraction, start shedding idle sessions.</span>
<a id="L50"></a><span class="ln">  50</span>      <span class="hljs-title">ShedEnterFrac</span><span class="hljs-symbol">:</span> float
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-comment">/// At or above this fraction, stop shedding — must exceed `ShedEnterFrac`.</span>
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-title">ShedExitFrac</span><span class="hljs-symbol">:</span> float
<a id="L53"></a><span class="ln">  53</span>      <span class="hljs-comment">/// At or below this fraction, refuse new sessions outright.</span>
<a id="L54"></a><span class="ln">  54</span>      <span class="hljs-title">RefuseEnterFrac</span><span class="hljs-symbol">:</span> float
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-comment">/// At or above this fraction, resume admitting — must exceed `RefuseEnterFrac`.</span>
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-title">RefuseExitFrac</span><span class="hljs-symbol">:</span> float
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-comment">/// A session counts as idle-shedding-eligible once it has gone this long</span>
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-comment">/// without activity.</span>
<a id="L59"></a><span class="ln">  59</span>      <span class="hljs-title">IdleAfter</span><span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L60"></a><span class="ln">  60</span>    }
<a id="L61"></a><span class="ln">  61</span>  
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-comment">/// 20%/30%/8%/15% available, 30 minutes idle. Conservative on the refusal</span>
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-comment">/// side deliberately: refusing a session is the most user-visible action</span>
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-comment">/// this policy takes, so it only fires once memory is genuinely tight</span>
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-comment">/// (under 8% available, and not resumed until back above 15%) — well</span>
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-comment">/// before a machine with real headroom would ever see it, but early</span>
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-comment">/// enough that the daemon degrades on its own terms instead of the OOM</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-comment">/// killer choosing for it.</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-keyword">let</span> defaultThresholds <span class="hljs-symbol">:</span> <span class="hljs-title">Thresholds</span> <span class="hljs-symbol">=</span> {
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-title">ShedEnterFrac</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0.20</span>
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-title">ShedExitFrac</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0.30</span>
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-title">RefuseEnterFrac</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0.08</span>
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-title">RefuseExitFrac</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0.15</span>
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-title">IdleAfter</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.memoryIdleShedAfter
<a id="L75"></a><span class="ln">  75</span>    }
<a id="L76"></a><span class="ln">  76</span>  
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-comment">/// Delegates to the shared `MemoryPressure.nextFromAvailableFrac` — the</span>
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-comment">/// SAME hysteresis job 5&#39;s expensive-work lease reads, just addressed by</span>
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-comment">/// this module&#39;s own field names (`ShedEnterFrac`/`RefuseEnterFrac`</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-comment">/// instead of `TightEnterFrac`/`CriticalEnterFrac`) so this module&#39;s</span>
<a id="L81"></a><span class="ln">  81</span>    <span class="hljs-comment">/// already-tuned, already-tested `Thresholds` record didn&#39;t need to change</span>
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-comment">/// shape for the shared type underneath it to change name.</span>
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-keyword">let</span> nextLevel (t<span class="hljs-symbol">:</span> <span class="hljs-title">Thresholds</span>) (current<span class="hljs-symbol">:</span> <span class="hljs-title">MemoryPressure</span>) (availableFrac<span class="hljs-symbol">:</span> float) <span class="hljs-symbol">:</span> <span class="hljs-title">MemoryPressure</span> <span class="hljs-symbol">=</span>
<a id="L84"></a><span class="ln">  84</span>      <span class="hljs-title">MemoryPressure</span>.nextFromAvailableFrac
<a id="L85"></a><span class="ln">  85</span>        { <span class="hljs-title">TightEnterFrac</span> <span class="hljs-symbol">=</span> t.<span class="hljs-title">ShedEnterFrac</span>
<a id="L86"></a><span class="ln">  86</span>          <span class="hljs-title">TightExitFrac</span> <span class="hljs-symbol">=</span> t.<span class="hljs-title">ShedExitFrac</span>
<a id="L87"></a><span class="ln">  87</span>          <span class="hljs-title">CriticalEnterFrac</span> <span class="hljs-symbol">=</span> t.<span class="hljs-title">RefuseEnterFrac</span>
<a id="L88"></a><span class="ln">  88</span>          <span class="hljs-title">CriticalExitFrac</span> <span class="hljs-symbol">=</span> t.<span class="hljs-title">RefuseExitFrac</span> }
<a id="L89"></a><span class="ln">  89</span>        current
<a id="L90"></a><span class="ln">  90</span>        availableFrac
<a id="L91"></a><span class="ln">  91</span>  
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-comment">/// What a session is doing, for shedding purposes only — NOT the full</span>
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-comment">/// `SessionLifecycleStatus`. `Dead` covers both `Faulted` and `Stopped`</span>
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-comment">/// (see `WorkerProtocol.SessionLifecycleStatus.isDead`): no live worker,</span>
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-comment">/// nothing coming back on its own, safe to reap regardless of pressure.</span>
<a id="L96"></a><span class="ln">  96</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">SessionMemoryStatus</span> <span class="hljs-symbol">=</span>
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Active</span>
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Idle</span> <span class="hljs-keyword">of</span> idleFor<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Dead</span>
<a id="L101"></a><span class="ln"> 101</span>  
<a id="L102"></a><span class="ln"> 102</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">SessionSnapshot</span> <span class="hljs-symbol">=</span> {
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-title">Id</span><span class="hljs-symbol">:</span> string
<a id="L104"></a><span class="ln"> 104</span>      <span class="hljs-title">Status</span><span class="hljs-symbol">:</span> <span class="hljs-title">SessionMemoryStatus</span>
<a id="L105"></a><span class="ln"> 105</span>      <span class="hljs-comment">/// True for the session currently being viewed or evaluated — never a</span>
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-comment">/// shedding target, at any pressure level. See the module doc comment.</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-title">IsUserActive</span><span class="hljs-symbol">:</span> bool
<a id="L108"></a><span class="ln"> 108</span>    }
<a id="L109"></a><span class="ln"> 109</span>  
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">MachineStats</span> <span class="hljs-symbol">=</span> {
<a id="L111"></a><span class="ln"> 111</span>      <span class="hljs-title">DaemonRssBytes</span><span class="hljs-symbol">:</span> int64
<a id="L112"></a><span class="ln"> 112</span>      <span class="hljs-title">MachineAvailableBytes</span><span class="hljs-symbol">:</span> int64
<a id="L113"></a><span class="ln"> 113</span>      <span class="hljs-title">MachineTotalBytes</span><span class="hljs-symbol">:</span> int64
<a id="L114"></a><span class="ln"> 114</span>    }
<a id="L115"></a><span class="ln"> 115</span>  
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-comment">/// One action this policy can prescribe. The caller executes these; this</span>
<a id="L117"></a><span class="ln"> 117</span>    <span class="hljs-comment">/// module only ever decides, never touches a process or a session itself.</span>
<a id="L118"></a><span class="ln"> 118</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L119"></a><span class="ln"> 119</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ShedAction</span> <span class="hljs-symbol">=</span>
<a id="L120"></a><span class="ln"> 120</span>      <span class="hljs-comment">/// Release retained state for sessions that are already gone — always</span>
<a id="L121"></a><span class="ln"> 121</span>      <span class="hljs-comment">/// safe, at any pressure level.</span>
<a id="L122"></a><span class="ln"> 122</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReapDeadSessions</span> <span class="hljs-keyword">of</span> ids<span class="hljs-symbol">:</span> string list
<a id="L123"></a><span class="ln"> 123</span>      <span class="hljs-comment">/// Stop these sessions, oldest-idle first — only ever non-active ones.</span>
<a id="L124"></a><span class="ln"> 124</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StopIdleSessions</span> <span class="hljs-keyword">of</span> ids<span class="hljs-symbol">:</span> string list
<a id="L125"></a><span class="ln"> 125</span>      <span class="hljs-comment">/// Refuse a new session outright, with a reason fit to show a user or an</span>
<a id="L126"></a><span class="ln"> 126</span>      <span class="hljs-comment">/// agent (this IS the &quot;clear reason&quot; every refusal must carry).</span>
<a id="L127"></a><span class="ln"> 127</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">RefuseNewSessions</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L128"></a><span class="ln"> 128</span>  
<a id="L129"></a><span class="ln"> 129</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Decision</span> <span class="hljs-symbol">=</span> {
<a id="L130"></a><span class="ln"> 130</span>      <span class="hljs-title">Level</span><span class="hljs-symbol">:</span> <span class="hljs-title">MemoryPressure</span>
<a id="L131"></a><span class="ln"> 131</span>      <span class="hljs-comment">/// In application order: reap, then stop, then refuse. Empty when there</span>
<a id="L132"></a><span class="ln"> 132</span>      <span class="hljs-comment">/// is nothing to do at all (no dead sessions, `Normal` level).</span>
<a id="L133"></a><span class="ln"> 133</span>      <span class="hljs-title">Actions</span><span class="hljs-symbol">:</span> <span class="hljs-title">ShedAction</span> list
<a id="L134"></a><span class="ln"> 134</span>      <span class="hljs-comment">/// Present exactly when `Actions` is non-empty — the evidence a health</span>
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-comment">/// payload or a log line should carry alongside any of them.</span>
<a id="L136"></a><span class="ln"> 136</span>      <span class="hljs-title">Reason</span><span class="hljs-symbol">:</span> string option
<a id="L137"></a><span class="ln"> 137</span>    }
<a id="L138"></a><span class="ln"> 138</span>  
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> availableFracOf (m<span class="hljs-symbol">:</span> <span class="hljs-title">MachineStats</span>) <span class="hljs-symbol">:</span> float <span class="hljs-symbol">=</span>
<a id="L140"></a><span class="ln"> 140</span>      <span class="hljs-keyword">match</span> m.<span class="hljs-title">MachineTotalBytes</span> <span class="hljs-keyword">with</span>
<a id="L141"></a><span class="ln"> 141</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0L</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1.0</span>
<a id="L142"></a><span class="ln"> 142</span>      <span class="hljs-symbol">|</span> total <span class="hljs-symbol">-&gt;</span> float m.<span class="hljs-title">MachineAvailableBytes</span> <span class="hljs-symbol">/</span> float total
<a id="L143"></a><span class="ln"> 143</span>  
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> idleDurationOf <span class="hljs-symbol">=</span>
<a id="L145"></a><span class="ln"> 145</span>      <span class="hljs-keyword">function</span>
<a id="L146"></a><span class="ln"> 146</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionMemoryStatus</span>.<span class="hljs-title">Idle</span> d <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> d
<a id="L147"></a><span class="ln"> 147</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionMemoryStatus</span>.<span class="hljs-title">Active</span>
<a id="L148"></a><span class="ln"> 148</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionMemoryStatus</span>.<span class="hljs-title">Dead</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L149"></a><span class="ln"> 149</span>  
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-comment">/// The one decision function. Pure: same `current`, `m`, `sessions` in,</span>
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-comment">/// same `Decision` out, every time — replayable and DST-able exactly like</span>
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-comment">/// `HealthAnomaly.step`.</span>
<a id="L153"></a><span class="ln"> 153</span>    <span class="hljs-comment">/// `step` with a floor under the level: what the daemon&#39;s OWN footprint says (`MemoryPressure.ofFootprint`) and why.</span>
<a id="L154"></a><span class="ln"> 154</span>    <span class="hljs-comment">/// The level is the worse of that and the machine&#39;s, so a daemon whose heap sits at the limit the GC may commit,</span>
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-comment">/// or whose heap is mostly swapped out, refuses new sessions with a reason while the machine still has room.</span>
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-keyword">let</span> stepWithFloor (t<span class="hljs-symbol">:</span> <span class="hljs-title">Thresholds</span>) (floor<span class="hljs-symbol">:</span> <span class="hljs-title">MemoryPressure</span>) (floorWhy<span class="hljs-symbol">:</span> string) (current<span class="hljs-symbol">:</span> <span class="hljs-title">MemoryPressure</span>) (m<span class="hljs-symbol">:</span> <span class="hljs-title">MachineStats</span>) (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">SessionSnapshot</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">Decision</span> <span class="hljs-symbol">=</span>
<a id="L157"></a><span class="ln"> 157</span>      <span class="hljs-keyword">let</span> availableFrac <span class="hljs-symbol">=</span> availableFracOf m
<a id="L158"></a><span class="ln"> 158</span>      <span class="hljs-keyword">let</span> machineLevel <span class="hljs-symbol">=</span> nextLevel t current availableFrac
<a id="L159"></a><span class="ln"> 159</span>      <span class="hljs-keyword">let</span> level <span class="hljs-symbol">=</span> <span class="hljs-title">MemoryPressure</span>.worseOf machineLevel floor
<a id="L160"></a><span class="ln"> 160</span>  
<a id="L161"></a><span class="ln"> 161</span>      <span class="hljs-comment">// Reaping is NOT gated on level: a dead session&#39;s retained state is</span>
<a id="L162"></a><span class="ln"> 162</span>      <span class="hljs-comment">// never worth keeping, whether the box is starving or has 90% free.</span>
<a id="L163"></a><span class="ln"> 163</span>      <span class="hljs-keyword">let</span> deadIds <span class="hljs-symbol">=</span>
<a id="L164"></a><span class="ln"> 164</span>        sessions
<a id="L165"></a><span class="ln"> 165</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SessionMemoryStatus</span>.<span class="hljs-title">Dead</span>)
<a id="L166"></a><span class="ln"> 166</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Id</span>)
<a id="L167"></a><span class="ln"> 167</span>      <span class="hljs-keyword">let</span> reap <span class="hljs-symbol">=</span>
<a id="L168"></a><span class="ln"> 168</span>        <span class="hljs-keyword">match</span> deadIds <span class="hljs-keyword">with</span>
<a id="L169"></a><span class="ln"> 169</span>        <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> []
<a id="L170"></a><span class="ln"> 170</span>        <span class="hljs-symbol">|</span> ids <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">ShedAction</span>.<span class="hljs-title">ReapDeadSessions</span> ids ]
<a id="L171"></a><span class="ln"> 171</span>  
<a id="L172"></a><span class="ln"> 172</span>      <span class="hljs-comment">// Oldest-idle-first, and never a session the caller marked active.</span>
<a id="L173"></a><span class="ln"> 173</span>      <span class="hljs-keyword">let</span> idleOldestFirst <span class="hljs-symbol">=</span>
<a id="L174"></a><span class="ln"> 174</span>        sessions
<a id="L175"></a><span class="ln"> 175</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> s.<span class="hljs-title">IsUserActive</span>)
<a id="L176"></a><span class="ln"> 176</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L177"></a><span class="ln"> 177</span>          idleDurationOf s.<span class="hljs-title">Status</span>
<a id="L178"></a><span class="ln"> 178</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.filter (<span class="hljs-keyword">fun</span> idleFor <span class="hljs-symbol">-&gt;</span> idleFor <span class="hljs-symbol">&gt;=</span> t.<span class="hljs-title">IdleAfter</span>)
<a id="L179"></a><span class="ln"> 179</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> idleFor <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Id</span>, idleFor))
<a id="L180"></a><span class="ln"> 180</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortByDescending snd
<a id="L181"></a><span class="ln"> 181</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map fst
<a id="L182"></a><span class="ln"> 182</span>  
<a id="L183"></a><span class="ln"> 183</span>      <span class="hljs-keyword">let</span> stop <span class="hljs-symbol">=</span>
<a id="L184"></a><span class="ln"> 184</span>        <span class="hljs-keyword">match</span> level <span class="hljs-keyword">with</span>
<a id="L185"></a><span class="ln"> 185</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">MemoryPressure</span>.<span class="hljs-title">Tight</span>
<a id="L186"></a><span class="ln"> 186</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">MemoryPressure</span>.<span class="hljs-title">Critical</span> <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> idleOldestFirst.<span class="hljs-title">IsEmpty</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">ShedAction</span>.<span class="hljs-title">StopIdleSessions</span> idleOldestFirst ]
<a id="L187"></a><span class="ln"> 187</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> []
<a id="L188"></a><span class="ln"> 188</span>  
<a id="L189"></a><span class="ln"> 189</span>      <span class="hljs-keyword">let</span> refuse <span class="hljs-symbol">=</span>
<a id="L190"></a><span class="ln"> 190</span>        <span class="hljs-keyword">match</span> level <span class="hljs-keyword">with</span>
<a id="L191"></a><span class="ln"> 191</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">MemoryPressure</span>.<span class="hljs-title">Critical</span> <span class="hljs-keyword">when</span> machineLevel <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-title">MemoryPressure</span>.<span class="hljs-title">Critical</span> <span class="hljs-symbol">-&gt;</span>
<a id="L192"></a><span class="ln"> 192</span>          [ <span class="hljs-title">ShedAction</span>.<span class="hljs-title">RefuseNewSessions</span>(sprintf <span class="hljs-string">&quot;%s — stop unused sessions, or restart the daemon once its work is saved, and retry&quot;</span> floorWhy) ]
<a id="L193"></a><span class="ln"> 193</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">MemoryPressure</span>.<span class="hljs-title">Critical</span> <span class="hljs-symbol">-&gt;</span>
<a id="L194"></a><span class="ln"> 194</span>          [ <span class="hljs-title">ShedAction</span>.<span class="hljs-title">RefuseNewSessions</span>(
<a id="L195"></a><span class="ln"> 195</span>              sprintf
<a id="L196"></a><span class="ln"> 196</span>                <span class="hljs-string">&quot;%.1f%% of machine memory available (at or below the %.0f%% floor) — wait for memory to free up or stop unused sessions and retry&quot;</span>
<a id="L197"></a><span class="ln"> 197</span>                (availableFrac <span class="hljs-symbol">*</span> <span class="hljs-number">100.0</span>)
<a id="L198"></a><span class="ln"> 198</span>                (t.<span class="hljs-title">RefuseEnterFrac</span> <span class="hljs-symbol">*</span> <span class="hljs-number">100.0</span>)
<a id="L199"></a><span class="ln"> 199</span>            ) ]
<a id="L200"></a><span class="ln"> 200</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> []
<a id="L201"></a><span class="ln"> 201</span>  
<a id="L202"></a><span class="ln"> 202</span>      <span class="hljs-keyword">let</span> actions <span class="hljs-symbol">=</span> reap <span class="hljs-symbol">@</span> stop <span class="hljs-symbol">@</span> refuse
<a id="L203"></a><span class="ln"> 203</span>      <span class="hljs-keyword">let</span> reason <span class="hljs-symbol">=</span>
<a id="L204"></a><span class="ln"> 204</span>        <span class="hljs-keyword">match</span> actions <span class="hljs-keyword">with</span>
<a id="L205"></a><span class="ln"> 205</span>        <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L206"></a><span class="ln"> 206</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(sprintf <span class="hljs-string">&quot;memory pressure level=%A, %.1f%% of machine memory available&quot;</span> level (availableFrac <span class="hljs-symbol">*</span> <span class="hljs-number">100.0</span>))
<a id="L207"></a><span class="ln"> 207</span>      { <span class="hljs-title">Level</span> <span class="hljs-symbol">=</span> level; <span class="hljs-title">Actions</span> <span class="hljs-symbol">=</span> actions; <span class="hljs-title">Reason</span> <span class="hljs-symbol">=</span> reason }
<a id="L208"></a><span class="ln"> 208</span>  
<a id="L209"></a><span class="ln"> 209</span>    <span class="hljs-comment">/// The machine-only decision: no floor from the daemon&#39;s own footprint.</span>
<a id="L210"></a><span class="ln"> 210</span>    <span class="hljs-keyword">let</span> step (t<span class="hljs-symbol">:</span> <span class="hljs-title">Thresholds</span>) (current<span class="hljs-symbol">:</span> <span class="hljs-title">MemoryPressure</span>) (m<span class="hljs-symbol">:</span> <span class="hljs-title">MachineStats</span>) (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">SessionSnapshot</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">Decision</span> <span class="hljs-symbol">=</span>
<a id="L211"></a><span class="ln"> 211</span>      stepWithFloor t <span class="hljs-title">MemoryPressure</span>.<span class="hljs-title">Normal</span> <span class="hljs-string">&quot;&quot;</span> current m sessions
<a id="L212"></a><span class="ln"> 212</span>  
</pre></body></html>