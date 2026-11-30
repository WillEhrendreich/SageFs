<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/Timeouts.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/Timeouts.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>
<a id="L5"></a><span class="ln">   5</span>  
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// Validated timeout value — enforces 1s–10min range at construction.</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ValidTimeout</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> <span class="hljs-title">ValidTimeout</span> <span class="hljs-keyword">of</span> <span class="hljs-title">TimeSpan</span>
<a id="L8"></a><span class="ln">   8</span>  
<a id="L9"></a><span class="ln">   9</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">ValidTimeout</span> <span class="hljs-symbol">=</span>
<a id="L11"></a><span class="ln">  11</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> minTimeout <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">1.0</span>)
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> maxTimeout <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">10.0</span>)
<a id="L13"></a><span class="ln">  13</span>  
<a id="L14"></a><span class="ln">  14</span>    <span class="hljs-keyword">let</span> create (t<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">=</span>
<a id="L15"></a><span class="ln">  15</span>      <span class="hljs-keyword">match</span> t <span class="hljs-symbol">&gt;=</span> minTimeout <span class="hljs-symbol">&amp;&amp;</span> t <span class="hljs-symbol">&lt;=</span> maxTimeout <span class="hljs-keyword">with</span>
<a id="L16"></a><span class="ln">  16</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> (<span class="hljs-title">ValidTimeout</span> t)
<a id="L17"></a><span class="ln">  17</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span> (sprintf <span class="hljs-string">&quot;Timeout must be between 1s and 10min, got %A&quot;</span> t)
<a id="L18"></a><span class="ln">  18</span>  
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-comment">/// The nearest legal timeout to `t`. Total, so a built-in default needs no &quot;this cannot fail&quot; refusal.</span>
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-keyword">let</span> clamped (t<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">ValidTimeout</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ValidTimeout</span> (max minTimeout (min maxTimeout t))
<a id="L21"></a><span class="ln">  21</span>  
<a id="L22"></a><span class="ln">  22</span>    <span class="hljs-keyword">let</span> value (<span class="hljs-title">ValidTimeout</span> t) <span class="hljs-symbol">=</span> t
<a id="L23"></a><span class="ln">  23</span>  
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">/// Centralized timeout and interval constants.</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// All timeouts in one place for discoverability. Most waits are derived: a wait for the machine is its value on a</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// `Fast` machine scaled by the machine tier, and everything else is one fixed number. Only the short list a person</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">/// plausibly sets has an override (`envOrDefault*`, read once at startup through `SettingsInForce`); each override has</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// a Settings row, and a setting that lost its override is in `RetiredSettings`.</span>
<a id="L29"></a><span class="ln">  29</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Timeouts</span> <span class="hljs-symbol">=</span>
<a id="L31"></a><span class="ln">  31</span>  
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-comment">// -- Reading a setting&#39;s variable --</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-comment">// Every override is read through `SettingsInForce.read`: the snapshot the daemon resolved at start (saved values and</span>
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-comment">// the machine tier), then the process environment. Nothing here reads the environment itself, so a saved value</span>
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-comment">// never has to be written into it.</span>
<a id="L36"></a><span class="ln">  36</span>  
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> envOrDefault (varName<span class="hljs-symbol">:</span> string) (defaultSeconds<span class="hljs-symbol">:</span> float) <span class="hljs-symbol">=</span>
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">SettingsInForce</span>.read varName <span class="hljs-keyword">with</span>
<a id="L39"></a><span class="ln">  39</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(defaultSeconds)
<a id="L40"></a><span class="ln">  40</span>      <span class="hljs-symbol">|</span> value <span class="hljs-symbol">-&gt;</span>
<a id="L41"></a><span class="ln">  41</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Double</span>.<span class="hljs-title">TryParse</span>(value) <span class="hljs-keyword">with</span>
<a id="L42"></a><span class="ln">  42</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-keyword">when</span> v <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0.0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(v)
<a id="L43"></a><span class="ln">  43</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(defaultSeconds)
<a id="L44"></a><span class="ln">  44</span>  
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> envOrDefaultMinutes (varName<span class="hljs-symbol">:</span> string) (defaultMinutes<span class="hljs-symbol">:</span> float) <span class="hljs-symbol">=</span>
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">SettingsInForce</span>.read varName <span class="hljs-keyword">with</span>
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(defaultMinutes)
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-symbol">|</span> value <span class="hljs-symbol">-&gt;</span>
<a id="L49"></a><span class="ln">  49</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Double</span>.<span class="hljs-title">TryParse</span>(value) <span class="hljs-keyword">with</span>
<a id="L50"></a><span class="ln">  50</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-keyword">when</span> v <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0.0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(v)
<a id="L51"></a><span class="ln">  51</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(defaultMinutes)
<a id="L52"></a><span class="ln">  52</span>  
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-comment">/// Hours, where `0` is a real answer and means &quot;off&quot;. A value that is not a number, or is negative, is ignored and the</span>
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-comment">/// default is used, as for the other variables. Zero comes back as `TimeSpan.Zero`; the caller turns that into</span>
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-comment">/// `SessionReaper.Bound.Disabled` at once, so no zero span travels through the domain.</span>
<a id="L56"></a><span class="ln">  56</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> envOrDefaultHoursOrOff (varName<span class="hljs-symbol">:</span> string) (defaultHours<span class="hljs-symbol">:</span> float) <span class="hljs-symbol">=</span>
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">SettingsInForce</span>.read varName <span class="hljs-keyword">with</span>
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromHours</span>(defaultHours)
<a id="L59"></a><span class="ln">  59</span>      <span class="hljs-symbol">|</span> value <span class="hljs-symbol">-&gt;</span>
<a id="L60"></a><span class="ln">  60</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Double</span>.<span class="hljs-title">TryParse</span>(value) <span class="hljs-keyword">with</span>
<a id="L61"></a><span class="ln">  61</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-keyword">when</span> v <span class="hljs-symbol">=</span> <span class="hljs-number">0.0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span>
<a id="L62"></a><span class="ln">  62</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-keyword">when</span> v <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0.0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromHours</span>(v)
<a id="L63"></a><span class="ln">  63</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromHours</span>(defaultHours)
<a id="L64"></a><span class="ln">  64</span>  
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-comment">// -- Scaling by the machine --</span>
<a id="L66"></a><span class="ln">  66</span>    <span class="hljs-comment">// A duration is one of two kinds, and which one is written where it is declared.</span>
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-comment">//   * A WAIT FOR THE MACHINE (a start, a build, a warm-up, a ready state, a restart, an exit, a probe</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-comment">//     of a local process) takes longer on a slower machine, so its value here is what it is on a</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-comment">//     `Fast` one and it is scaled by `MachineTier.factor` for the tier in force. It is declared with</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-comment">//     `forMachine`, `envOrDefaultMachine` or `envOrDefaultMachineMinutes`.</span>
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-comment">//   * Anything else stays as written: a pause tuned to a person typing, a poll, a debounce, a</span>
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-comment">//     presence window, a lease or a retention period, a network budget, a protocol constant, a</span>
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-comment">//     test&#39;s own deadline. It is declared with a bare `TimeSpan.From...` or `envOrDefault`.</span>
<a id="L74"></a><span class="ln">  74</span>    <span class="hljs-comment">//   * A bound before a KILL (how long a process gets to exit on its own, how long to wait for it to be gone,</span>
<a id="L75"></a><span class="ln">  75</span>    <span class="hljs-comment">//     how long to drain its pipes) is not scaled either: when the bound is spent the caller kills the process,</span>
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-comment">//     so a longer bound only delays the kill. Measured on 0.6.875, `stop_session` costs 5.1 to 5.7 seconds on</span>
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-comment">//     every machine tried, from a 16 thread desktop to a 2009 four core with a spinning disk: the worker never</span>
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-comment">//     leaves inside the 2 + 3 seconds it is given, so those seconds are always spent in full and scaling them</span>
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-comment">//     would only make every stop on a slow machine 2.5 to 6 times longer.</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-comment">// An environment variable always wins over the scaled value: the person who set it chose a number. Only the waits</span>
<a id="L81"></a><span class="ln">  81</span>    <span class="hljs-comment">// that have a Settings row can be set; the others are derived and have no variable.</span>
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-comment">// `TimeoutScalingTests` holds the list of which is which, and fails on a duration that is in neither.</span>
<a id="L83"></a><span class="ln">  83</span>  
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-comment">/// The tier in force for this process, read once from `SAGEFS_MACHINE_TIER` through `SettingsInForce`. Unset</span>
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-comment">/// means `Fast`, the values as written here. The daemon works the tier out (MachineProfile.fs) and puts it in</span>
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-comment">/// its snapshot before anything reads this, and hands the snapshot to every worker it starts.</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-keyword">let</span> machineTier <span class="hljs-symbol">:</span> <span class="hljs-title">MachineTier</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MachineTier</span>.current ()
<a id="L88"></a><span class="ln">  88</span>  
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-comment">/// No wait for the machine is scaled past this: beyond an hour a wait is a hang, not a slow machine. A</span>
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-comment">/// wait that is already longer as written is kept as written, never shortened.</span>
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-keyword">let</span> scaledWaitCeiling <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromHours</span>(<span class="hljs-number">1.0</span>)
<a id="L92"></a><span class="ln">  92</span>  
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-comment">/// A wait for the machine whose value `baseline` is for a `Fast` machine.</span>
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> forMachine (baseline<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">=</span> <span class="hljs-title">MachineTier</span>.scaleWait scaledWaitCeiling machineTier baseline
<a id="L95"></a><span class="ln">  95</span>  
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> envIsSet (varName<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">SettingsInForce</span>.read varName <span class="hljs-keyword">with</span>
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-symbol">|</span> value <span class="hljs-symbol">-&gt;</span>
<a id="L100"></a><span class="ln"> 100</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Double</span>.<span class="hljs-title">TryParse</span>(value) <span class="hljs-keyword">with</span>
<a id="L101"></a><span class="ln"> 101</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-keyword">when</span> v <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0.0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L102"></a><span class="ln"> 102</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L103"></a><span class="ln"> 103</span>  
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> envOrDefaultMachine (varName<span class="hljs-symbol">:</span> string) (defaultSeconds<span class="hljs-symbol">:</span> float) <span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">=</span>
<a id="L105"></a><span class="ln"> 105</span>      <span class="hljs-keyword">match</span> envIsSet varName <span class="hljs-keyword">with</span>
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> envOrDefault varName defaultSeconds
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(defaultSeconds))
<a id="L108"></a><span class="ln"> 108</span>  
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> envOrDefaultMachineMinutes (varName<span class="hljs-symbol">:</span> string) (defaultMinutes<span class="hljs-symbol">:</span> float) <span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">=</span>
<a id="L110"></a><span class="ln"> 110</span>      <span class="hljs-keyword">match</span> envIsSet varName <span class="hljs-keyword">with</span>
<a id="L111"></a><span class="ln"> 111</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> envOrDefaultMinutes varName defaultMinutes
<a id="L112"></a><span class="ln"> 112</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(defaultMinutes))
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>    <span class="hljs-comment">// -- The bounds of a wait the Settings page accepts --</span>
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-comment">// Literals, so reading one runs no static initialiser: the start-up import of saved settings has to finish before</span>
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-comment">// this module is first read.</span>
<a id="L117"></a><span class="ln"> 117</span>  
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-comment">/// The shortest: a second.</span>
<a id="L119"></a><span class="ln"> 119</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L120"></a><span class="ln"> 120</span>    <span class="hljs-keyword">let</span> settingWaitShortestSeconds <span class="hljs-symbol">=</span> <span class="hljs-number">1.0</span>
<a id="L121"></a><span class="ln"> 121</span>    <span class="hljs-comment">/// The longest: a day. Past that a wait is a hang, and a number that large overflows `TimeSpan` long before.</span>
<a id="L122"></a><span class="ln"> 122</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L123"></a><span class="ln"> 123</span>    <span class="hljs-keyword">let</span> settingWaitLongestHours <span class="hljs-symbol">=</span> <span class="hljs-number">24.0</span>
<a id="L124"></a><span class="ln"> 124</span>  
<a id="L125"></a><span class="ln"> 125</span>    <span class="hljs-comment">/// The longest an age the Settings page accepts may be: ten years.</span>
<a id="L126"></a><span class="ln"> 126</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L127"></a><span class="ln"> 127</span>    <span class="hljs-keyword">let</span> settingAgeLongestDays <span class="hljs-symbol">=</span> <span class="hljs-number">3650.0</span>
<a id="L128"></a><span class="ln"> 128</span>    <span class="hljs-comment">/// The largest whole number a count row accepts.</span>
<a id="L129"></a><span class="ln"> 129</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-keyword">let</span> settingCountLargest <span class="hljs-symbol">=</span> <span class="hljs-number">1000000</span>
<a id="L131"></a><span class="ln"> 131</span>  
<a id="L132"></a><span class="ln"> 132</span>    <span class="hljs-comment">// -- Build &amp; Warmup --</span>
<a id="L133"></a><span class="ln"> 133</span>    <span class="hljs-keyword">let</span> warmupAbsoluteMax <span class="hljs-symbol">=</span> envOrDefaultMachineMinutes <span class="hljs-string">&quot;SAGEFS_WARMUP_MAX_MINUTES&quot;</span> <span class="hljs-number">10.0</span>
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-keyword">let</span> warmupInactivityLimit <span class="hljs-symbol">=</span> envOrDefaultMachine <span class="hljs-string">&quot;SAGEFS_WARMUP_INACTIVITY_SECONDS&quot;</span> <span class="hljs-number">30.0</span>
<a id="L135"></a><span class="ln"> 135</span>    <span class="hljs-keyword">let</span> softResetCancellation <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">5.0</span>))
<a id="L136"></a><span class="ln"> 136</span>    <span class="hljs-keyword">let</span> initSessionCancellation <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">5.0</span>))
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-comment">/// How long a started FSI host process has to finish its startup handshake</span>
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-comment">/// (the one-shot config host in ConfigHost and the isolated session host in</span>
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-comment">/// IsolatedFsiSession) before the start is given up as failed. No recorded</span>
<a id="L140"></a><span class="ln"> 140</span>    <span class="hljs-comment">/// reason for 120s.</span>
<a id="L141"></a><span class="ln"> 141</span>    <span class="hljs-keyword">let</span> fsiHostStartup <span class="hljs-symbol">=</span> envOrDefaultMachine <span class="hljs-string">&quot;SAGEFS_FSI_HOST_STARTUP_SECONDS&quot;</span> <span class="hljs-number">120.0</span>
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-comment">/// The default of the superseded `SAGEFS_WORKER_STARTUP_TIMEOUT_MS`</span>
<a id="L143"></a><span class="ln"> 143</span>    <span class="hljs-comment">/// (`SageFsConfig.WorkerStartupTimeoutMs`). Nothing waits on it any more:</span>
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-comment">/// `warmupInactivityLimit` and `warmupAbsoluteMax` replaced a flat bound. It</span>
<a id="L145"></a><span class="ln"> 145</span>    <span class="hljs-comment">/// stays only so a value someone has already set keeps parsing.</span>
<a id="L146"></a><span class="ln"> 146</span>    <span class="hljs-keyword">let</span> legacyWorkerStartup <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">120.0</span>)
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-comment">/// How long a build that failed on a locked DLL waits, after forcing a GC to</span>
<a id="L148"></a><span class="ln"> 148</span>    <span class="hljs-comment">/// drop in-process file handles, before it builds once more. No recorded</span>
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-comment">/// reason for 500ms.</span>
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-keyword">let</span> dllLockRetryDelay <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">500.0</span>)
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-comment">/// How long `dotnet --version` and `dotnet --list-sdks` may each take while</span>
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-comment">/// FsiHostBuild picks the SDK to build the FSI host with. They answer from</span>
<a id="L153"></a><span class="ln"> 153</span>    <span class="hljs-comment">/// disk, so a wait this long means a hung muxer. No recorded reason for 30s.</span>
<a id="L154"></a><span class="ln"> 154</span>    <span class="hljs-keyword">let</span> dotnetSdkQuery <span class="hljs-symbol">=</span> envOrDefaultMachine <span class="hljs-string">&quot;SAGEFS_DOTNET_SDK_QUERY_SECONDS&quot;</span> <span class="hljs-number">30.0</span>
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-comment">/// How long ProjectLoading&#39;s `dotnet --version` pre-check may take before it</span>
<a id="L156"></a><span class="ln"> 156</span>    <span class="hljs-comment">/// is killed. A hung probe must never hang a warmup, so this is shorter than</span>
<a id="L157"></a><span class="ln"> 157</span>    <span class="hljs-comment">/// `dotnetSdkQuery`; a failure just means the normal in-process load runs as</span>
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-comment">/// before. No recorded reason for 15s.</span>
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-keyword">let</span> ambientSdkProbe <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">15.0</span>))
<a id="L160"></a><span class="ln"> 160</span>    <span class="hljs-comment">/// How long `dotnet msbuild -getProperty:TargetFramework` may take when a project file does not</span>
<a id="L161"></a><span class="ln"> 161</span>    <span class="hljs-comment">/// name its target framework (a Directory.Build.props sets it), before the daemon gives up asking</span>
<a id="L162"></a><span class="ln"> 162</span>    <span class="hljs-comment">/// and lets the worker&#39;s own evaluation decide. It loads MSBuild once, which takes seconds on a</span>
<a id="L163"></a><span class="ln"> 163</span>    <span class="hljs-comment">/// cold machine and nothing more. No recorded reason for 60s.</span>
<a id="L164"></a><span class="ln"> 164</span>    <span class="hljs-keyword">let</span> targetFrameworkEvaluation <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">60.0</span>))
<a id="L165"></a><span class="ln"> 165</span>    <span class="hljs-comment">/// How long one `dotnet-gcdump collect` may run. On a process this large it</span>
<a id="L166"></a><span class="ln"> 166</span>    <span class="hljs-comment">/// can take tens of seconds; this is generous without being an unbounded</span>
<a id="L167"></a><span class="ln"> 167</span>    <span class="hljs-comment">/// hang on a machine that is already struggling. No recorded reason for 120s.</span>
<a id="L168"></a><span class="ln"> 168</span>    <span class="hljs-keyword">let</span> gcDumpCapture <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">120.0</span>))
<a id="L169"></a><span class="ln"> 169</span>    <span class="hljs-comment">/// How long the environment check lets a `dotnet fsi --exec` probe run before</span>
<a id="L170"></a><span class="ln"> 170</span>    <span class="hljs-comment">/// it kills it and reports fsi as hung. No recorded reason for 3s.</span>
<a id="L171"></a><span class="ln"> 171</span>    <span class="hljs-keyword">let</span> fsiAvailabilityProbe <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">3.0</span>))
<a id="L172"></a><span class="ln"> 172</span>    <span class="hljs-comment">/// How long `sagefs stop` waits for the daemon&#39;s process to exit after the</span>
<a id="L173"></a><span class="ln"> 173</span>    <span class="hljs-comment">/// shutdown request, which gives a normal graceful shutdown (manifest save,</span>
<a id="L174"></a><span class="ln"> 174</span>    <span class="hljs-comment">/// stopping workers) room before the fallback kill.</span>
<a id="L175"></a><span class="ln"> 175</span>    <span class="hljs-keyword">let</span> stopGracefulExit <span class="hljs-symbol">=</span> envOrDefaultMachine <span class="hljs-string">&quot;SAGEFS_STOP_GRACEFUL_SECONDS&quot;</span> <span class="hljs-number">30.0</span>
<a id="L176"></a><span class="ln"> 176</span>    <span class="hljs-comment">/// How long `sagefs stop` waits for the process to be gone after it killed it.</span>
<a id="L177"></a><span class="ln"> 177</span>    <span class="hljs-comment">/// `processKillVerify` serves the same purpose in SessionManager at 2s; this</span>
<a id="L178"></a><span class="ln"> 178</span>    <span class="hljs-comment">/// site had 3s and keeps it.</span>
<a id="L179"></a><span class="ln"> 179</span>    <span class="hljs-keyword">let</span> stopKillExit <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">3.0</span>)
<a id="L180"></a><span class="ln"> 180</span>  
<a id="L181"></a><span class="ln"> 181</span>    <span class="hljs-comment">// -- HTTP / Worker Communication --</span>
<a id="L182"></a><span class="ln"> 182</span>    <span class="hljs-keyword">let</span> workerHttpRead <span class="hljs-symbol">=</span> envOrDefaultMachine <span class="hljs-string">&quot;SAGEFS_WORKER_HTTP_READ_SECONDS&quot;</span> <span class="hljs-number">30.0</span>
<a id="L183"></a><span class="ln"> 183</span>    <span class="hljs-comment">/// Bounded request timeout for worker HTTP calls (eval/check/typecheck/</span>
<a id="L184"></a><span class="ln"> 184</span>    <span class="hljs-comment">/// reset/etc). An eval that hangs in the worker must not hang the caller</span>
<a id="L185"></a><span class="ln"> 185</span>    <span class="hljs-comment">/// forever; 10 minutes matches the ValidTimeout max and the build cap, so</span>
<a id="L186"></a><span class="ln"> 186</span>    <span class="hljs-comment">/// legitimately long evals still complete while a wedged worker eventually</span>
<a id="L187"></a><span class="ln"> 187</span>    <span class="hljs-comment">/// surfaces as a timeout error instead of an infinite hang.</span>
<a id="L188"></a><span class="ln"> 188</span>    <span class="hljs-keyword">let</span> workerHttpRequest <span class="hljs-symbol">=</span> envOrDefaultMachineMinutes <span class="hljs-string">&quot;SAGEFS_WORKER_HTTP_REQUEST_MINUTES&quot;</span> <span class="hljs-number">10.0</span>
<a id="L189"></a><span class="ln"> 189</span>    <span class="hljs-comment">/// How long the tool-call gate waits for a worker&#39;s /status answer before it</span>
<a id="L190"></a><span class="ln"> 190</span>    <span class="hljs-comment">/// refuses the call. The worker answers status while it evaluates, so a probe</span>
<a id="L191"></a><span class="ln"> 191</span>    <span class="hljs-comment">/// that takes this long means a hung or starved worker, and the caller should</span>
<a id="L192"></a><span class="ln"> 192</span>    <span class="hljs-comment">/// hear that now, not after workerHttpRequest&#39;s ten minutes.</span>
<a id="L193"></a><span class="ln"> 193</span>    <span class="hljs-keyword">let</span> gateStatusProbe <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>))
<a id="L194"></a><span class="ln"> 194</span>    <span class="hljs-comment">/// How long `send_fsharp_code` waits for its eval when the caller names no `timeout_seconds`. Past it the eval is</span>
<a id="L195"></a><span class="ln"> 195</span>    <span class="hljs-comment">/// cancelled and the caller is told so, instead of waiting out `workerHttpRequest`. 120 seconds is what an agent</span>
<a id="L196"></a><span class="ln"> 196</span>    <span class="hljs-comment">/// using FsiMcp is used to, long enough for a restore or a test run from the REPL and short enough that an agent</span>
<a id="L197"></a><span class="ln"> 197</span>    <span class="hljs-comment">/// stuck behind a loop finds out within one tool call.</span>
<a id="L198"></a><span class="ln"> 198</span>    <span class="hljs-keyword">let</span> evalCall <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">120.0</span>)
<a id="L199"></a><span class="ln"> 199</span>    <span class="hljs-comment">/// The most a caller may ask `timeout_seconds` for: the worker&#39;s own bound on an eval, which is also what the</span>
<a id="L200"></a><span class="ln"> 200</span>    <span class="hljs-comment">/// worker&#39;s call to a session is cut at, so a larger value could not be honoured.</span>
<a id="L201"></a><span class="ln"> 201</span>    <span class="hljs-keyword">let</span> evalCallCap <span class="hljs-symbol">=</span> workerHttpRequest
<a id="L202"></a><span class="ln"> 202</span>    <span class="hljs-comment">/// How long an FSI host gets, after its eval was cancelled, to say the eval has stopped before SageFs kills the host.</span>
<a id="L203"></a><span class="ln"> 203</span>    <span class="hljs-comment">/// Cancelling frees a wait in milliseconds. An eval still running this long after is in a tight loop, a native call</span>
<a id="L204"></a><span class="ln"> 204</span>    <span class="hljs-comment">/// that nothing can interrupt, or a deep unwind, and waiting longer only leaves the session stuck in Cancelling.</span>
<a id="L205"></a><span class="ln"> 205</span>    <span class="hljs-keyword">let</span> evalCancelGrace <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">10.0</span>)
<a id="L206"></a><span class="ln"> 206</span>    <span class="hljs-comment">/// How long the profile recorder (`dotnet-trace`) gets to attach to the host, and then to stop, write the trace and convert</span>
<a id="L207"></a><span class="ln"> 207</span>    <span class="hljs-comment">/// it, before it is killed and the profile is refused. Measured 2026-11-10 on this machine: it attaches in under a second and</span>
<a id="L208"></a><span class="ln"> 208</span>    <span class="hljs-comment">/// stops, writes and converts a 16 MB trace in about 2 seconds, so a minute is long past anything it does when it works.</span>
<a id="L209"></a><span class="ln"> 209</span>    <span class="hljs-keyword">let</span> profileRecorderWait <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">60.0</span>)
<a id="L210"></a><span class="ln"> 210</span>    <span class="hljs-comment">/// How long a confirmation prompt waits for the person at the client to answer</span>
<a id="L211"></a><span class="ln"> 211</span>    <span class="hljs-comment">/// before the call is refused. This is a person reading a sentence, not a</span>
<a id="L212"></a><span class="ln"> 212</span>    <span class="hljs-comment">/// process starting, so it is NOT scaled by machine tier; it takes an override</span>
<a id="L213"></a><span class="ln"> 213</span>    <span class="hljs-comment">/// because a slow reader is exactly who would need to raise it. Running out is</span>
<a id="L214"></a><span class="ln"> 214</span>    <span class="hljs-comment">/// refused rather than waved through, since a prompt that gave up and let the</span>
<a id="L215"></a><span class="ln"> 215</span>    <span class="hljs-comment">/// call run would protect nobody, and the refusal says the answer never came.</span>
<a id="L216"></a><span class="ln"> 216</span>    <span class="hljs-keyword">let</span> confirmationAnswer <span class="hljs-symbol">=</span> envOrDefault <span class="hljs-string">&quot;SAGEFS_CONFIRM_ANSWER_SECONDS&quot;</span> <span class="hljs-number">60.0</span>
<a id="L217"></a><span class="ln"> 217</span>    <span class="hljs-comment">/// How long a nudge waits for another nudge to the same source file to finish. A nudge reads one file, appends</span>
<a id="L218"></a><span class="ln"> 218</span>    <span class="hljs-comment">/// one journal record and renames one file, which is milliseconds, so a wait this long means the holder is</span>
<a id="L219"></a><span class="ln"> 219</span>    <span class="hljs-comment">/// stuck. The caller is refused with `FileBusy` and told to retry, rather than parked behind it.</span>
<a id="L220"></a><span class="ln"> 220</span>    <span class="hljs-keyword">let</span> nudgeFileLock <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">10.0</span>)
<a id="L221"></a><span class="ln"> 221</span>    <span class="hljs-comment">/// The longest `wait_seconds` get_session_status will park a caller for.</span>
<a id="L222"></a><span class="ln"> 222</span>    <span class="hljs-comment">/// A larger request is clamped to this, never refused.</span>
<a id="L223"></a><span class="ln"> 223</span>    <span class="hljs-keyword">let</span> statusWaitCap <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">60.0</span>)
<a id="L224"></a><span class="ln"> 224</span>    <span class="hljs-keyword">let</span> healthCheck <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">2.0</span>))
<a id="L225"></a><span class="ln"> 225</span>    <span class="hljs-keyword">let</span> shutdownHttpClient <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>))
<a id="L226"></a><span class="ln"> 226</span>  
<a id="L227"></a><span class="ln"> 227</span>    <span class="hljs-comment">/// The longest `sagefs member mint` waits for the daemon. A mint reads the cohort, seats the member and answers,</span>
<a id="L228"></a><span class="ln"> 228</span>    <span class="hljs-comment">/// which takes well under a second, so a daemon silent for this long is not coming back for this call.</span>
<a id="L229"></a><span class="ln"> 229</span>    <span class="hljs-keyword">let</span> memberMintRequest <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">30.0</span>))
<a id="L230"></a><span class="ln"> 230</span>    <span class="hljs-comment">/// The longest `sagefs call` waits for the daemon to answer `initialize` or `tools/list`. Both are answered from</span>
<a id="L231"></a><span class="ln"> 231</span>    <span class="hljs-comment">/// memory, so a daemon silent this long is wedged and the caller should hear it now, not after</span>
<a id="L232"></a><span class="ln"> 232</span>    <span class="hljs-comment">/// `workerHttpRequest`&#39;s ten minutes, which the tool call itself (a test run, a build) may need.</span>
<a id="L233"></a><span class="ln"> 233</span>    <span class="hljs-keyword">let</span> callHandshakeRequest <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">30.0</span>))
<a id="L234"></a><span class="ln"> 234</span>    <span class="hljs-keyword">let</span> sseKeepAlive <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromHours</span>(<span class="hljs-number">24.0</span>)
<a id="L235"></a><span class="ln"> 235</span>    <span class="hljs-comment">/// How long a broadcast waits for one MCP notification (a log line or a resource update) to reach a connected</span>
<a id="L236"></a><span class="ln"> 236</span>    <span class="hljs-comment">/// client before it judges the connection by its backlog instead (`McpFanout`, `FanoutPolicy`). It is not a</span>
<a id="L237"></a><span class="ln"> 237</span>    <span class="hljs-comment">/// deadline: a send still going after it is left to finish, because a starved thread pool made a fixed half second</span>
<a id="L238"></a><span class="ln"> 238</span>    <span class="hljs-comment">/// drop clients that were reading, and cutting a write off leaves its bytes in the SDK&#39;s buffer anyway. What drops a</span>
<a id="L239"></a><span class="ln"> 239</span>    <span class="hljs-comment">/// connection is a failed send, or more unfinished bytes than `FanoutPolicy.StandardMaxBufferedBytes`: a client that</span>
<a id="L240"></a><span class="ln"> 240</span>    <span class="hljs-comment">/// stopped reading (a bridge blocked on its own stderr pipe, a stopped process) leaves the SDK&#39;s per-connection write</span>
<a id="L241"></a><span class="ln"> 241</span>    <span class="hljs-comment">/// buffer holding every notification sent since, and on 2026-11-07 311 such connections held 25 GB.</span>
<a id="L242"></a><span class="ln"> 242</span>    <span class="hljs-keyword">let</span> mcpNotificationSend <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">500.0</span>)
<a id="L243"></a><span class="ln"> 243</span>    <span class="hljs-comment">/// How long dropping a stuck MCP connection may take before the daemon stops waiting for it. The drop</span>
<a id="L244"></a><span class="ln"> 244</span>    <span class="hljs-comment">/// disposes the connection, which waits on the lock the stuck write released a moment ago.</span>
<a id="L245"></a><span class="ln"> 245</span>    <span class="hljs-keyword">let</span> mcpConnectionRelease <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>)
<a id="L246"></a><span class="ln"> 246</span>    <span class="hljs-comment">/// How long an `/events` connection may sit idle before a keepalive comment is written, and the</span>
<a id="L247"></a><span class="ln"> 247</span>    <span class="hljs-comment">/// reconnect delay a client is told to wait (`retry:`). A half-open socket or a proxy that drops idle</span>
<a id="L248"></a><span class="ln"> 248</span>    <span class="hljs-comment">/// connections is noticed within about this long, and a comment line every 15 seconds costs nothing.</span>
<a id="L249"></a><span class="ln"> 249</span>    <span class="hljs-keyword">let</span> sseHeartbeat <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">15.0</span>)
<a id="L250"></a><span class="ln"> 250</span>  
<a id="L251"></a><span class="ln"> 251</span>    <span class="hljs-comment">/// Hard timeout on a short GET to the local daemon&#39;s `/api/sessions` from the</span>
<a id="L252"></a><span class="ln"> 252</span>    <span class="hljs-comment">/// CLI (`sagefs status` and the environment check). The daemon is on this</span>
<a id="L253"></a><span class="ln"> 253</span>    <span class="hljs-comment">/// machine, so a probe that takes this long means it is wedged, and the caller</span>
<a id="L254"></a><span class="ln"> 254</span>    <span class="hljs-comment">/// reports that instead of waiting. Shorter than `workerHttpRead`.</span>
<a id="L255"></a><span class="ln"> 255</span>    <span class="hljs-keyword">let</span> daemonSessionsProbe <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">3.0</span>))
<a id="L256"></a><span class="ln"> 256</span>    <span class="hljs-comment">/// Request timeout for posting a friction report to the configured endpoint.</span>
<a id="L257"></a><span class="ln"> 257</span>    <span class="hljs-comment">/// The post is user-initiated and the dashboard shows the failure, so this is</span>
<a id="L258"></a><span class="ln"> 258</span>    <span class="hljs-comment">/// a network budget with no recorded reason for 15s.</span>
<a id="L259"></a><span class="ln"> 259</span>    <span class="hljs-keyword">let</span> frictionReportPost <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">15.0</span>)
<a id="L260"></a><span class="ln"> 260</span>  
<a id="L261"></a><span class="ln"> 261</span>    <span class="hljs-comment">// -- Update / staleness check (issue #136) --</span>
<a id="L262"></a><span class="ln"> 262</span>    <span class="hljs-comment">/// Hard timeout on the NuGet flat-container GET. Any failure (including a</span>
<a id="L263"></a><span class="ln"> 263</span>    <span class="hljs-comment">/// timeout) must be swallowed by the caller into `CheckFailed`, never</span>
<a id="L264"></a><span class="ln"> 264</span>    <span class="hljs-comment">/// block daemon startup, and never slow a session.</span>
<a id="L265"></a><span class="ln"> 265</span>    <span class="hljs-keyword">let</span> updateCheckFetch <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">3.0</span>)
<a id="L266"></a><span class="ln"> 266</span>    <span class="hljs-comment">/// How often the daemon re-asks NuGet whether a newer version exists.</span>
<a id="L267"></a><span class="ln"> 267</span>    <span class="hljs-comment">/// Checked once on daemon start (if the on-disk cache is older than this)</span>
<a id="L268"></a><span class="ln"> 268</span>    <span class="hljs-comment">/// and re-checked on this cadence for the lifetime of a long-running</span>
<a id="L269"></a><span class="ln"> 269</span>    <span class="hljs-comment">/// daemon — the whole point being to catch a daemon that has been up long</span>
<a id="L270"></a><span class="ln"> 270</span>    <span class="hljs-comment">/// enough to go stale without anyone restarting it.</span>
<a id="L271"></a><span class="ln"> 271</span>    <span class="hljs-keyword">let</span> updateCheckInterval <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromHours</span>(<span class="hljs-number">6.0</span>)
<a id="L272"></a><span class="ln"> 272</span>  
<a id="L273"></a><span class="ln"> 273</span>    <span class="hljs-comment">// -- Live Testing (configurable at runtime via MCP, thread-safe) --</span>
<a id="L274"></a><span class="ln"> 274</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> _perTestLock <span class="hljs-symbol">=</span> obj ()
<a id="L275"></a><span class="ln"> 275</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> _stallWindowLock <span class="hljs-symbol">=</span> obj ()
<a id="L276"></a><span class="ln"> 276</span>    <span class="hljs-comment">/// The per-test timeout when neither the environment nor a setting says</span>
<a id="L277"></a><span class="ln"> 277</span>    <span class="hljs-comment">/// otherwise. Also the value `SettingsCatalog` falls back to if a requested</span>
<a id="L278"></a><span class="ln"> 278</span>    <span class="hljs-comment">/// per-test timeout is outside ValidTimeout&#39;s range. No recorded reason for 5s.</span>
<a id="L279"></a><span class="ln"> 279</span>    <span class="hljs-keyword">let</span> perTestTimeoutFallback <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>))
<a id="L280"></a><span class="ln"> 280</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> <span class="hljs-keyword">private</span> _perTestDefault <span class="hljs-symbol">=</span>
<a id="L281"></a><span class="ln"> 281</span>      envOrDefault <span class="hljs-string">&quot;SAGEFS_PER_TEST_TIMEOUT_SECONDS&quot;</span> perTestTimeoutFallback.<span class="hljs-title">TotalSeconds</span>
<a id="L282"></a><span class="ln"> 282</span>    <span class="hljs-comment">/// How long a test run may go with no test reporting before it is called stalled and cancelled (`RunStall`). A run that keeps</span>
<a id="L283"></a><span class="ln"> 283</span>    <span class="hljs-comment">/// reporting is never cut, however long it takes in all: this replaced a wall-clock cap (`globalTestRun`, 2 minutes from the</span>
<a id="L284"></a><span class="ln"> 284</span>    <span class="hljs-comment">/// start of the run) that cut a 19067-test run after 538 had reported. A run is judged by at least twice the per-test timeout</span>
<a id="L285"></a><span class="ln"> 285</span>    <span class="hljs-comment">/// (`RunStall.effectiveWindow`), since a test may take that long to report. The 2 minutes are the old cap&#39;s value, kept as the</span>
<a id="L286"></a><span class="ln"> 286</span>    <span class="hljs-comment">/// quiet a run is allowed; there is no recorded reason for it beyond that. Scaled for the machine.</span>
<a id="L287"></a><span class="ln"> 287</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> <span class="hljs-keyword">private</span> _testRunStallWindow <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">2.0</span>))
<a id="L288"></a><span class="ln"> 288</span>    <span class="hljs-keyword">let</span> perTestDefault () <span class="hljs-symbol">=</span> lock _perTestLock (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> _perTestDefault)
<a id="L289"></a><span class="ln"> 289</span>    <span class="hljs-keyword">let</span> testRunStallWindow () <span class="hljs-symbol">=</span> lock _stallWindowLock (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> _testRunStallWindow)
<a id="L290"></a><span class="ln"> 290</span>  
<a id="L291"></a><span class="ln"> 291</span>    <span class="hljs-keyword">let</span> setPerTestTimeout (t<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">=</span>
<a id="L292"></a><span class="ln"> 292</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">ValidTimeout</span>.create t <span class="hljs-keyword">with</span>
<a id="L293"></a><span class="ln"> 293</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> _ <span class="hljs-symbol">-&gt;</span> lock _perTestLock (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> _perTestDefault <span class="hljs-symbol">&lt;-</span> t)
<a id="L294"></a><span class="ln"> 294</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L295"></a><span class="ln"> 295</span>  
<a id="L296"></a><span class="ln"> 296</span>    <span class="hljs-keyword">let</span> setTestRunStallWindow (t<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">=</span>
<a id="L297"></a><span class="ln"> 297</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">ValidTimeout</span>.create t <span class="hljs-keyword">with</span>
<a id="L298"></a><span class="ln"> 298</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> _ <span class="hljs-symbol">-&gt;</span> lock _stallWindowLock (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> _testRunStallWindow <span class="hljs-symbol">&lt;-</span> t)
<a id="L299"></a><span class="ln"> 299</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L300"></a><span class="ln"> 300</span>  
<a id="L301"></a><span class="ln"> 301</span>    <span class="hljs-comment">// -- Live testing as you type --</span>
<a id="L302"></a><span class="ln"> 302</span>    <span class="hljs-comment">/// How long typing must pause before the tree-sitter pass re-reads the</span>
<a id="L303"></a><span class="ln"> 303</span>    <span class="hljs-comment">/// buffer for the as-you-type test feedback. Short, because tree-sitter is</span>
<a id="L304"></a><span class="ln"> 304</span>    <span class="hljs-comment">/// cheap. No recorded reason for 50ms.</span>
<a id="L305"></a><span class="ln"> 305</span>    <span class="hljs-keyword">let</span> liveTestTreeSitterDebounce <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">50.0</span>)
<a id="L306"></a><span class="ln"> 306</span>    <span class="hljs-comment">/// The pause before the FCS typecheck pass starts after typing stops, before</span>
<a id="L307"></a><span class="ln"> 307</span>    <span class="hljs-comment">/// any backoff. No recorded reason for 300ms.</span>
<a id="L308"></a><span class="ln"> 308</span>    <span class="hljs-keyword">let</span> liveTestFcsDebounce <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">300.0</span>)
<a id="L309"></a><span class="ln"> 309</span>    <span class="hljs-comment">/// The ceiling the FCS pause backs off to when typechecks keep being</span>
<a id="L310"></a><span class="ln"> 310</span>    <span class="hljs-comment">/// cancelled by further typing. No recorded reason for 2s.</span>
<a id="L311"></a><span class="ln"> 311</span>    <span class="hljs-keyword">let</span> liveTestFcsDebounceMax <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">2000.0</span>)
<a id="L312"></a><span class="ln"> 312</span>    <span class="hljs-comment">/// How often the daemon&#39;s test cycle timer fires while a debounce is</span>
<a id="L313"></a><span class="ln"> 313</span>    <span class="hljs-comment">/// pending. It only has to be well under `liveTestTreeSitterDebounce`, so the</span>
<a id="L314"></a><span class="ln"> 314</span>    <span class="hljs-comment">/// feedback lands near the intended debounce and is not rounded up to a</span>
<a id="L315"></a><span class="ln"> 315</span>    <span class="hljs-comment">/// coarser tick.</span>
<a id="L316"></a><span class="ln"> 316</span>    <span class="hljs-keyword">let</span> liveTestTickActive <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">25.0</span>)
<a id="L317"></a><span class="ln"> 317</span>    <span class="hljs-comment">/// How often the test cycle timer fires when no debounce is pending. A model</span>
<a id="L318"></a><span class="ln"> 318</span>    <span class="hljs-comment">/// change that queues one wakes the timer at once, so a save is never held</span>
<a id="L319"></a><span class="ln"> 319</span>    <span class="hljs-comment">/// back by this. No recorded reason for 1s.</span>
<a id="L320"></a><span class="ln"> 320</span>    <span class="hljs-keyword">let</span> liveTestTickIdle <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">1.0</span>)
<a id="L321"></a><span class="ln"> 321</span>    <span class="hljs-comment">/// How long the editing must stay quiet after an evaluated run before a real build is spent confirming</span>
<a id="L322"></a><span class="ln"> 322</span>    <span class="hljs-comment">/// its verdicts. A build restarts the session&#39;s worker, so it must not start on a pause between two</span>
<a id="L323"></a><span class="ln"> 323</span>    <span class="hljs-comment">/// words that the next keystroke would throw away. Longer than the FCS pause, shorter than the time a</span>
<a id="L324"></a><span class="ln"> 324</span>    <span class="hljs-comment">/// person spends reading a result before changing the code again. No recorded reason for 2s beyond</span>
<a id="L325"></a><span class="ln"> 325</span>    <span class="hljs-comment">/// that: the measurement in the `--integration-lt` tier prints the real save-to-confirmed time.</span>
<a id="L326"></a><span class="ln"> 326</span>    <span class="hljs-keyword">let</span> liveTestConfirmationQuiet <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">2.0</span>)
<a id="L327"></a><span class="ln"> 327</span>    <span class="hljs-comment">/// How long a confirmation (the build, then the run against it) may take before its rows say the build</span>
<a id="L328"></a><span class="ln"> 328</span>    <span class="hljs-comment">/// did not answer. A cold build of a large project can take minutes; past this the verdicts stay</span>
<a id="L329"></a><span class="ln"> 329</span>    <span class="hljs-comment">/// evaluated and the rows say why they are not confirmed. No recorded reason for 3 minutes.</span>
<a id="L330"></a><span class="ln"> 330</span>    <span class="hljs-keyword">let</span> liveTestConfirmationDeadline <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">3.0</span>))
<a id="L331"></a><span class="ln"> 331</span>    <span class="hljs-comment">/// How long the live-values walk waits on one binding before it gives up on it. Walking a</span>
<a id="L332"></a><span class="ln"> 332</span>    <span class="hljs-comment">/// value runs the user&#39;s property getters on the session&#39;s one eval thread, so a getter that</span>
<a id="L333"></a><span class="ln"> 333</span>    <span class="hljs-comment">/// never returns would stall every later eval. Past this the binding shows as unreadable and is</span>
<a id="L334"></a><span class="ln"> 334</span>    <span class="hljs-comment">/// not walked again. A second is long for a getter that merely reads a field and short enough</span>
<a id="L335"></a><span class="ln"> 335</span>    <span class="hljs-comment">/// that one blocked getter costs the next eval a second, once. No recorded reason for 1s.</span>
<a id="L336"></a><span class="ln"> 336</span>    <span class="hljs-keyword">let</span> liveValueBindingBudget <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">1.0</span>))
<a id="L337"></a><span class="ln"> 337</span>    <span class="hljs-comment">/// How long a click on a &quot;not evaluated&quot; row lets the getter run. A click is the user asking for that value, so</span>
<a id="L338"></a><span class="ln"> 338</span>    <span class="hljs-comment">/// this is longer than the walk&#39;s budget, and short enough that a getter that never returns does not look like a</span>
<a id="L339"></a><span class="ln"> 339</span>    <span class="hljs-comment">/// hung pane. No recorded reason for 5s.</span>
<a id="L340"></a><span class="ln"> 340</span>    <span class="hljs-keyword">let</span> memberEvaluationDeadline <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>))
<a id="L341"></a><span class="ln"> 341</span>    <span class="hljs-comment">/// How long the daemon waits for a host to answer a live-binding click before the click says it has no answer yet.</span>
<a id="L342"></a><span class="ln"> 342</span>    <span class="hljs-comment">/// The host gives its own getter the deadline above and then the grace, so 15 s is three times what a host that is</span>
<a id="L343"></a><span class="ln"> 343</span>    <span class="hljs-comment">/// running the getter needs: past that the host is silent, not slow, and the click must not wait forever.</span>
<a id="L344"></a><span class="ln"> 344</span>    <span class="hljs-keyword">let</span> memberHostCeiling <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">15.0</span>))
<a id="L345"></a><span class="ln"> 345</span>    <span class="hljs-comment">/// How long a getter that was interrupted gets to leave its wait before its thread is given up on. An interrupt</span>
<a id="L346"></a><span class="ln"> 346</span>    <span class="hljs-comment">/// frees a blocked wait at once, so this only bounds a getter that ignores it. No recorded reason for 250ms.</span>
<a id="L347"></a><span class="ln"> 347</span>    <span class="hljs-keyword">let</span> memberEvaluationGrace <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">250.0</span>)
<a id="L348"></a><span class="ln"> 348</span>    <span class="hljs-comment">/// The longest the thread pool&#39;s limits stay held for one sandboxed getter (see `SandboxPool`). A click gives up on a getter</span>
<a id="L349"></a><span class="ln"> 349</span>    <span class="hljs-comment">/// after the deadline and the grace, so a call still running a second past that is an abandoned one, and holding the pool for</span>
<a id="L350"></a><span class="ln"> 350</span>    <span class="hljs-comment">/// it would freeze the host&#39;s pool for good. It must also stay under the 20 s after which an idle pool worker exits, because</span>
<a id="L351"></a><span class="ln"> 351</span>    <span class="hljs-comment">/// the hold is only safe while the workers it counted still exist, so a slow machine&#39;s scaled deadline cannot take it past 15 s.</span>
<a id="L352"></a><span class="ln"> 352</span>    <span class="hljs-comment">/// No recorded reason for a second of margin.</span>
<a id="L353"></a><span class="ln"> 353</span>    <span class="hljs-keyword">let</span> sandboxPoolHoldCeiling <span class="hljs-symbol">=</span>
<a id="L354"></a><span class="ln"> 354</span>      <span class="hljs-keyword">let</span> wanted <span class="hljs-symbol">=</span> memberEvaluationDeadline <span class="hljs-symbol">+</span> memberEvaluationGrace <span class="hljs-symbol">+</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">1.0</span>)
<a id="L355"></a><span class="ln"> 355</span>      <span class="hljs-keyword">let</span> cap <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">15.0</span>)
<a id="L356"></a><span class="ln"> 356</span>      <span class="hljs-keyword">match</span> wanted <span class="hljs-symbol">&gt;</span> cap <span class="hljs-keyword">with</span>
<a id="L357"></a><span class="ln"> 357</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> cap
<a id="L358"></a><span class="ln"> 358</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> wanted
<a id="L359"></a><span class="ln"> 359</span>    <span class="hljs-comment">/// How many clicked getters a host tolerates never returning. Each keeps its thread for the life of the process,</span>
<a id="L360"></a><span class="ln"> 360</span>    <span class="hljs-comment">/// so past this the host refuses more and says to restart. No recorded reason for 8.</span>
<a id="L361"></a><span class="ln"> 361</span>    <span class="hljs-keyword">let</span> maxAbandonedMembers <span class="hljs-symbol">=</span> <span class="hljs-number">8</span>
<a id="L362"></a><span class="ln"> 362</span>    <span class="hljs-comment">/// The debounce of the daemon&#39;s live-test file watcher: a burst of events</span>
<a id="L363"></a><span class="ln"> 363</span>    <span class="hljs-comment">/// from one save settles into one change. No recorded reason for 75ms.</span>
<a id="L364"></a><span class="ln"> 364</span>    <span class="hljs-keyword">let</span> liveTestWatcherDebounce <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">75.0</span>)
<a id="L365"></a><span class="ln"> 365</span>    <span class="hljs-comment">/// How long disposing the live-test file watcher waits for its mailbox to</span>
<a id="L366"></a><span class="ln"> 366</span>    <span class="hljs-comment">/// acknowledge Shutdown before it logs that it timed out. No recorded reason</span>
<a id="L367"></a><span class="ln"> 367</span>    <span class="hljs-comment">/// for 5s.</span>
<a id="L368"></a><span class="ln"> 368</span>    <span class="hljs-keyword">let</span> liveTestWatcherShutdown <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>))
<a id="L369"></a><span class="ln"> 369</span>    <span class="hljs-comment">/// The least time between two test-summary pushes to SSE subscribers while a</span>
<a id="L370"></a><span class="ln"> 370</span>    <span class="hljs-comment">/// run is in progress. A finished run always pushes at once. No recorded</span>
<a id="L371"></a><span class="ln"> 371</span>    <span class="hljs-comment">/// reason for 250ms.</span>
<a id="L372"></a><span class="ln"> 372</span>    <span class="hljs-keyword">let</span> testSseThrottle <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">250.0</span>)
<a id="L373"></a><span class="ln"> 373</span>    <span class="hljs-comment">/// A cell whose P95 eval time is over this is no longer acceptable on</span>
<a id="L374"></a><span class="ln"> 374</span>    <span class="hljs-comment">/// latency alone (ImpactForecast): the recommendation is Investigate. No</span>
<a id="L375"></a><span class="ln"> 375</span>    <span class="hljs-comment">/// recorded reason for 500ms.</span>
<a id="L376"></a><span class="ln"> 376</span>    <span class="hljs-keyword">let</span> impactP95Acceptable <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">500.0</span>)
<a id="L377"></a><span class="ln"> 377</span>    <span class="hljs-comment">/// A cell whose P95 eval time is over this is recommended for Refactor</span>
<a id="L378"></a><span class="ln"> 378</span>    <span class="hljs-comment">/// (ImpactForecast). No recorded reason for 2s.</span>
<a id="L379"></a><span class="ln"> 379</span>    <span class="hljs-keyword">let</span> impactP95Investigate <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">2000.0</span>)
<a id="L380"></a><span class="ln"> 380</span>    <span class="hljs-comment">/// How long after a rebuild restart the live-testing pipeline waits for the</span>
<a id="L381"></a><span class="ln"> 381</span>    <span class="hljs-comment">/// session manager to say the session is Ready (which is also when its</span>
<a id="L382"></a><span class="ln"> 382</span>    <span class="hljs-comment">/// streaming test proxy exists) before it reports the rebuild as failed. It</span>
<a id="L383"></a><span class="ln"> 383</span>    <span class="hljs-comment">/// is the one timer in that wait. No recorded reason for 30s.</span>
<a id="L384"></a><span class="ln"> 384</span>    <span class="hljs-keyword">let</span> rebuildReadyWait <span class="hljs-symbol">=</span> envOrDefaultMachine <span class="hljs-string">&quot;SAGEFS_REBUILD_READY_SECONDS&quot;</span> <span class="hljs-number">30.0</span>
<a id="L385"></a><span class="ln"> 385</span>  
<a id="L386"></a><span class="ln"> 386</span>    <span class="hljs-comment">// -- Process Management --</span>
<a id="L387"></a><span class="ln"> 387</span>    <span class="hljs-comment">/// How long a `dotnet build` run by a session start or rebuild may take before</span>
<a id="L388"></a><span class="ln"> 388</span>    <span class="hljs-comment">/// SessionBuild kills it and the session faults with `BuildFailure.TimedOut`.</span>
<a id="L389"></a><span class="ln"> 389</span>    <span class="hljs-comment">/// Large repos need minutes; 10 matches the ValidTimeout max.</span>
<a id="L390"></a><span class="ln"> 390</span>    <span class="hljs-keyword">let</span> buildCompletion <span class="hljs-symbol">=</span> envOrDefaultMachineMinutes <span class="hljs-string">&quot;SAGEFS_BUILD_TIMEOUT_MINUTES&quot;</span> <span class="hljs-number">10.0</span>
<a id="L391"></a><span class="ln"> 391</span>    <span class="hljs-comment">/// How long a process that was asked to stop (a worker after its Shutdown</span>
<a id="L392"></a><span class="ln"> 392</span>    <span class="hljs-comment">/// message, the daemon during its own stop) gets to exit on its own before</span>
<a id="L393"></a><span class="ln"> 393</span>    <span class="hljs-comment">/// the caller kills it. No recorded reason for 3s.</span>
<a id="L394"></a><span class="ln"> 394</span>    <span class="hljs-keyword">let</span> processNormalExit <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">3.0</span>)
<a id="L395"></a><span class="ln"> 395</span>    <span class="hljs-comment">/// How long a process that was just killed gets to be gone before the caller</span>
<a id="L396"></a><span class="ln"> 396</span>    <span class="hljs-comment">/// logs that it is not and carries on. No recorded reason for 2s.</span>
<a id="L397"></a><span class="ln"> 397</span>    <span class="hljs-keyword">let</span> processKillVerify <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">2.0</span>)
<a id="L398"></a><span class="ln"> 398</span>    <span class="hljs-comment">/// How long the failure path waits for a worker&#39;s stderr reader to reach EOF</span>
<a id="L399"></a><span class="ln"> 399</span>    <span class="hljs-comment">/// once stdout has closed. stderr closes with the process, so this normally</span>
<a id="L400"></a><span class="ln"> 400</span>    <span class="hljs-comment">/// costs nothing; the bound only matters when a grandchild holds the pipe</span>
<a id="L401"></a><span class="ln"> 401</span>    <span class="hljs-comment">/// open. No recorded reason for 2s.</span>
<a id="L402"></a><span class="ln"> 402</span>    <span class="hljs-keyword">let</span> stderrDrainGrace <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">2.0</span>)
<a id="L403"></a><span class="ln"> 403</span>    <span class="hljs-comment">/// How long the client waits, after the FSI host&#39;s connection closes, for the</span>
<a id="L404"></a><span class="ln"> 404</span>    <span class="hljs-comment">/// process to report its exit code. The code arrives right behind the close, so</span>
<a id="L405"></a><span class="ln"> 405</span>    <span class="hljs-comment">/// this normally costs nothing; if it never comes the end is reported as a</span>
<a id="L406"></a><span class="ln"> 406</span>    <span class="hljs-comment">/// closed connection instead. Was a bare 2000 ms, kept at that.</span>
<a id="L407"></a><span class="ln"> 407</span>    <span class="hljs-keyword">let</span> fsiHostExitReport <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">2.0</span>)
<a id="L408"></a><span class="ln"> 408</span>    <span class="hljs-comment">/// How long disposing an FSI host session waits for the host to exit after the</span>
<a id="L409"></a><span class="ln"> 409</span>    <span class="hljs-comment">/// shutdown request before it kills the process. Was a bare 5000 ms, kept at that.</span>
<a id="L410"></a><span class="ln"> 410</span>    <span class="hljs-keyword">let</span> fsiHostShutdownGrace <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>)
<a id="L411"></a><span class="ln"> 411</span>    <span class="hljs-comment">/// How long an eval has to run before its reply ends with a cost line (`EvalCost.line`). Under half a</span>
<a id="L412"></a><span class="ln"> 412</span>    <span class="hljs-comment">/// second an agent does not need to be told the time, and a line on every reply would cost tokens on all</span>
<a id="L413"></a><span class="ln"> 413</span>    <span class="hljs-comment">/// of them. FsiMcp 0.3.0 uses the same 0.5 s; it is a first guess until `get_eval_timeline` history says</span>
<a id="L414"></a><span class="ln"> 414</span>    <span class="hljs-comment">/// what share of real evals it marks (docs/plans/eval-cost-line.md).</span>
<a id="L415"></a><span class="ln"> 415</span>    <span class="hljs-keyword">let</span> evalCostSlow <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">0.5</span>)
<a id="L416"></a><span class="ln"> 416</span>    <span class="hljs-comment">/// How long a caller waits for its eval&#39;s own answer once the eval was cancelled at its `timeout_seconds`. The answer</span>
<a id="L417"></a><span class="ln"> 417</span>    <span class="hljs-comment">/// arrives when the host confirms the stop, or when `evalCancelGrace` ran out and the host was killed and reported,</span>
<a id="L418"></a><span class="ln"> 418</span>    <span class="hljs-comment">/// so this is that grace, plus the time to report the death, plus one status probe&#39;s worth of slack.</span>
<a id="L419"></a><span class="ln"> 419</span>    <span class="hljs-keyword">let</span> evalCancelAnswer <span class="hljs-symbol">=</span> evalCancelGrace <span class="hljs-symbol">+</span> fsiHostExitReport <span class="hljs-symbol">+</span> stderrDrainGrace <span class="hljs-symbol">+</span> gateStatusProbe
<a id="L420"></a><span class="ln"> 420</span>    <span class="hljs-comment">/// How long the `dotnet build` of the FSI host (a cold build, once per host</span>
<a id="L421"></a><span class="ln"> 421</span>    <span class="hljs-comment">/// version and SDK) may run before FsiHostBuild gives up. No recorded reason</span>
<a id="L422"></a><span class="ln"> 422</span>    <span class="hljs-comment">/// for 5 minutes.</span>
<a id="L423"></a><span class="ln"> 423</span>    <span class="hljs-keyword">let</span> hostBuildRun <span class="hljs-symbol">=</span> envOrDefaultMachineMinutes <span class="hljs-string">&quot;SAGEFS_HOST_BUILD_MINUTES&quot;</span> <span class="hljs-number">5.0</span>
<a id="L424"></a><span class="ln"> 424</span>    <span class="hljs-comment">/// How long a session start waits for another process&#39;s build of the same FSI</span>
<a id="L425"></a><span class="ln"> 425</span>    <span class="hljs-comment">/// host to finish (the cross-process build lock in FsiHostBuild). The lock is</span>
<a id="L426"></a><span class="ln"> 426</span>    <span class="hljs-comment">/// held for the whole build, so a waiter waits as long as the holder&#39;s build</span>
<a id="L427"></a><span class="ln"> 427</span>    <span class="hljs-comment">/// may run.</span>
<a id="L428"></a><span class="ln"> 428</span>    <span class="hljs-keyword">let</span> hostBuildLockWait <span class="hljs-symbol">=</span> hostBuildRun
<a id="L429"></a><span class="ln"> 429</span>    <span class="hljs-comment">/// How often the host build lock is retried while another process holds it.</span>
<a id="L430"></a><span class="ln"> 430</span>    <span class="hljs-comment">/// This is a poll; the lock is a file handle with no way to wait on it.</span>
<a id="L431"></a><span class="ln"> 431</span>    <span class="hljs-keyword">let</span> hostBuildLockPoll <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">200.0</span>)
<a id="L432"></a><span class="ln"> 432</span>    <span class="hljs-comment">/// Request timeout for a workflow switch (HotReload and back) sent to the</span>
<a id="L433"></a><span class="ln"> 433</span>    <span class="hljs-comment">/// daemon. A switch can rebuild the target project before the new worker is</span>
<a id="L434"></a><span class="ln"> 434</span>    <span class="hljs-comment">/// ready, so it matches the build kill timer rather than an eval-style timeout.</span>
<a id="L435"></a><span class="ln"> 435</span>    <span class="hljs-keyword">let</span> workflowSwitchRequest <span class="hljs-symbol">=</span> buildCompletion
<a id="L436"></a><span class="ln"> 436</span>    <span class="hljs-comment">// Budgets for the git subprocesses the cohort landing gate runs (CohortGit).</span>
<a id="L437"></a><span class="ln"> 437</span>    <span class="hljs-comment">// Each kills the process tree on timeout and returns an error. They are</span>
<a id="L438"></a><span class="ln"> 438</span>    <span class="hljs-comment">// separate from `buildCompletion`: a different operation with a different cost.</span>
<a id="L439"></a><span class="ln"> 439</span>    <span class="hljs-comment">/// Plumbing commands (rev-parse, diff, update-ref, worktree remove).</span>
<a id="L440"></a><span class="ln"> 440</span>    <span class="hljs-keyword">let</span> gitQuick <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">30.0</span>))
<a id="L441"></a><span class="ln"> 441</span>    <span class="hljs-comment">/// How long a workspace hygiene scan may run before the panel calls it failed and offers &quot;Scan again&quot;. A scan asks</span>
<a id="L442"></a><span class="ln"> 442</span>    <span class="hljs-comment">/// git a few dozen questions, each bounded by `gitQuick`, so a healthy one is seconds; this is for the one that is</span>
<a id="L443"></a><span class="ln"> 443</span>    <span class="hljs-comment">/// not, so the button never sits on &quot;Scanning...&quot; with nothing able to end it. Scaled for the machine like the waits around it.</span>
<a id="L444"></a><span class="ln"> 444</span>    <span class="hljs-keyword">let</span> hygieneScan <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">2.0</span>))
<a id="L445"></a><span class="ln"> 445</span>    <span class="hljs-comment">/// A rebase, which may run hooks and touch many commits.</span>
<a id="L446"></a><span class="ln"> 446</span>    <span class="hljs-keyword">let</span> gitRebase <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">5.0</span>))
<a id="L447"></a><span class="ln"> 447</span>    <span class="hljs-comment">/// `git worktree add`, which checks out a whole tree.</span>
<a id="L448"></a><span class="ln"> 448</span>    <span class="hljs-keyword">let</span> gitWorktreeAdd <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">2.0</span>))
<a id="L449"></a><span class="ln"> 449</span>  
<a id="L450"></a><span class="ln"> 450</span>    <span class="hljs-comment">// -- State owners --</span>
<a id="L451"></a><span class="ln"> 451</span>    <span class="hljs-comment">/// The longest a caller waits for a state owner (the cohort owner, the manifest owner, the trunk-follow owner) to answer one</span>
<a id="L452"></a><span class="ln"> 452</span>    <span class="hljs-comment">/// command. An owner&#39;s step is an append to a SQLite ledger or one atomic file write, which takes milliseconds, so an answer</span>
<a id="L453"></a><span class="ln"> 453</span>    <span class="hljs-comment">/// that has not come in this long means the owner is stuck on a step that never returns. The caller then gets a typed</span>
<a id="L454"></a><span class="ln"> 454</span>    <span class="hljs-comment">/// &quot;the owner did not answer&quot; instead of waiting forever. It is long enough to cover a command queued behind a slow disk</span>
<a id="L455"></a><span class="ln"> 455</span>    <span class="hljs-comment">/// and short enough that an agent&#39;s tool call is not left hanging. Scaled for the machine.</span>
<a id="L456"></a><span class="ln"> 456</span>    <span class="hljs-keyword">let</span> ownerReply <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">30.0</span>))
<a id="L457"></a><span class="ln"> 457</span>  
<a id="L458"></a><span class="ln"> 458</span>    <span class="hljs-comment">// -- Cohort landing gate --</span>
<a id="L459"></a><span class="ln"> 459</span>    <span class="hljs-comment">/// How long the trunk follower waits for a session that works in the trunk checkout to settle after the checkout moved to a</span>
<a id="L460"></a><span class="ln"> 460</span>    <span class="hljs-comment">/// landed commit, and how long the cohort dogfood journey waits for a landing to reach a landed sha. The landing gate&#39;s own</span>
<a id="L461"></a><span class="ln"> 461</span>    <span class="hljs-comment">/// wait on the integration session has no deadline: see `cohortIntegrationStallWindow`. Derived from the machine tier.</span>
<a id="L462"></a><span class="ln"> 462</span>    <span class="hljs-keyword">let</span> cohortIntegrationSettle <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">120.0</span>))
<a id="L463"></a><span class="ln"> 463</span>    <span class="hljs-comment">/// How long the integration session may sit in ONE phase (restarting, starting up, building, the same progress text) before the</span>
<a id="L464"></a><span class="ln"> 464</span>    <span class="hljs-comment">/// landing gate calls it stuck and Blocks the landing with the phase it stuck in. The gate parks on the session&#39;s ready</span>
<a id="L465"></a><span class="ln"> 465</span>    <span class="hljs-comment">/// signal in slices this long and looks at the phase after each, so a restart that changes phase is waited for however long</span>
<a id="L466"></a><span class="ln"> 466</span>    <span class="hljs-comment">/// it takes (a restart of the integration session loads the whole test project: minutes when eighteen builds share a machine),</span>
<a id="L467"></a><span class="ln"> 467</span>    <span class="hljs-comment">/// and the same phase at two looks in a row ends the wait, between one and two windows after the worker went quiet. The</span>
<a id="L468"></a><span class="ln"> 468</span>    <span class="hljs-comment">/// session manager faults a silent warmup at `warmupInactivityLimit` (30 s) itself, so this is the second look, twice that,</span>
<a id="L469"></a><span class="ln"> 469</span>    <span class="hljs-comment">/// for the phases the manager does not watch. A rebuild in flight is not judged by it: the build runner bounds that with</span>
<a id="L470"></a><span class="ln"> 470</span>    <span class="hljs-comment">/// `buildCompletion`. Scaled for the machine.</span>
<a id="L471"></a><span class="ln"> 471</span>    <span class="hljs-keyword">let</span> cohortIntegrationStallWindow <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">60.0</span>))
<a id="L472"></a><span class="ln"> 472</span>    <span class="hljs-comment">// `cohortRediscover` (a shared-generation settle-window ceiling) retired by</span>
<a id="L473"></a><span class="ln"> 473</span>    <span class="hljs-comment">// the F17 attributable-settle close: `rediscoverRebasedFiles`</span>
<a id="L474"></a><span class="ln"> 474</span>    <span class="hljs-comment">// (SageFs/DaemonMode.fs) no longer waits on a generation counter that</span>
<a id="L475"></a><span class="ln"> 475</span>    <span class="hljs-comment">// might never move — it directly awaits each rebased file&#39;s own re-eval</span>
<a id="L476"></a><span class="ln"> 476</span>    <span class="hljs-comment">// RPC, then the conservative verification run&#39;s own attributable</span>
<a id="L477"></a><span class="ln"> 477</span>    <span class="hljs-comment">// generation via `CohortLandingVerify.runTestsInSession`, which waits on</span>
<a id="L478"></a><span class="ln"> 478</span>    <span class="hljs-comment">// the run&#39;s progress (`CohortLandingVerify.stallWindow()`) instead.</span>
<a id="L479"></a><span class="ln"> 479</span>    <span class="hljs-comment">/// Poll cadence while waiting on the settle / rediscovery generation signals.</span>
<a id="L480"></a><span class="ln"> 480</span>    <span class="hljs-keyword">let</span> cohortLandingPoll <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">200.0</span>)
<a id="L481"></a><span class="ln"> 481</span>    <span class="hljs-comment">/// Added to `testRunStallWindow` for the landing gate&#39;s own look at a run: the worker cancels a run that went quiet for</span>
<a id="L482"></a><span class="ln"> 482</span>    <span class="hljs-comment">/// `testRunStallWindow`, and this is room for daemon-side dispatch latency and result aggregation, so the gate never</span>
<a id="L483"></a><span class="ln"> 483</span>    <span class="hljs-comment">/// calls a run stalled a moment before the worker&#39;s own cancel reaches it. No recorded reason for 30s.</span>
<a id="L484"></a><span class="ln"> 484</span>    <span class="hljs-keyword">let</span> testRunAwaitSlack <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">30.0</span>))
<a id="L485"></a><span class="ln"> 485</span>    <span class="hljs-comment">/// How long a cohort member may be silent before the reaper departs it and</span>
<a id="L486"></a><span class="ln"> 486</span>    <span class="hljs-comment">/// orphans its claims. Silence, not busyness, costs a seat, so this is</span>
<a id="L487"></a><span class="ln"> 487</span>    <span class="hljs-comment">/// generous. No recorded reason for 30 minutes.</span>
<a id="L488"></a><span class="ln"> 488</span>    <span class="hljs-comment">///</span>
<a id="L489"></a><span class="ln"> 489</span>    <span class="hljs-comment">/// What counts as &quot;not silent&quot; (measured on 2026-11-07, then fixed). The</span>
<a id="L490"></a><span class="ln"> 490</span>    <span class="hljs-comment">/// reaper (`SageFs/DaemonMode.fs`&#39;s `cohortReaperCallback`) renews a Present</span>
<a id="L491"></a><span class="ln"> 491</span>    <span class="hljs-comment">/// member that is there: one that evaluated inside `agentActivityFresh`, one</span>
<a id="L492"></a><span class="ln"> 492</span>    <span class="hljs-comment">/// that made an admitted tool call inside it, or one holding an open push</span>
<a id="L493"></a><span class="ln"> 493</span>    <span class="hljs-comment">/// stream (`MemberLiveness`, written by the HTTP edge and the call filter in</span>
<a id="L494"></a><span class="ln"> 494</span>    <span class="hljs-comment">/// `SageFs/McpServer.fs`). Before that only an eval renewed a lease: a member</span>
<a id="L495"></a><span class="ln"> 495</span>    <span class="hljs-comment">/// that joined, claimed, landed and read status without evaluating was</span>
<a id="L496"></a><span class="ln"> 496</span>    <span class="hljs-comment">/// departed `cohortLeaseWindow` after it joined, and so was an LLM conductor</span>
<a id="L497"></a><span class="ln"> 497</span>    <span class="hljs-comment">/// that waited on its agents (finding C5). A stdio bridge keeps its stream</span>
<a id="L498"></a><span class="ln"> 498</span>    <span class="hljs-comment">/// open for as long as its client lives, so a connected conductor is never</span>
<a id="L499"></a><span class="ln"> 499</span>    <span class="hljs-comment">/// silent. A member with no stream and no call for the window still lapses;</span>
<a id="L500"></a><span class="ln"> 500</span>    <span class="hljs-comment">/// `SageFs.Tests/CohortLeaseRenewalTests.fs` holds that half of the property</span>
<a id="L501"></a><span class="ln"> 501</span>    <span class="hljs-comment">/// and `SageFs.Tests/BridgeIdentitySimTests.fs` the other. A member that</span>
<a id="L502"></a><span class="ln"> 502</span>    <span class="hljs-comment">/// presents a token has the token&#39;s own lease, which the stream does not</span>
<a id="L503"></a><span class="ln"> 503</span>    <span class="hljs-comment">/// renew. The window itself is unchanged.</span>
<a id="L504"></a><span class="ln"> 504</span>    <span class="hljs-keyword">let</span> cohortLeaseWindow <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">30.0</span>)
<a id="L505"></a><span class="ln"> 505</span>    <span class="hljs-comment">/// How long settled cohort history (orphaned and released claims, departed</span>
<a id="L506"></a><span class="ln"> 506</span>    <span class="hljs-comment">/// members, settled landings) stays before the sweep removes it. The same</span>
<a id="L507"></a><span class="ln"> 507</span>    <span class="hljs-comment">/// window as `cohortLeaseWindow` on purpose: a member&#39;s seat and the claims</span>
<a id="L508"></a><span class="ln"> 508</span>    <span class="hljs-comment">/// that name it age out together.</span>
<a id="L509"></a><span class="ln"> 509</span>    <span class="hljs-keyword">let</span> cohortSettledRetention <span class="hljs-symbol">=</span> cohortLeaseWindow
<a id="L510"></a><span class="ln"> 510</span>    <span class="hljs-comment">/// How long a dashboard Seat button&#39;s one-use ticket is good. Long enough for a person to read that the seat is empty</span>
<a id="L511"></a><span class="ln"> 511</span>    <span class="hljs-comment">/// and decide, short enough that a page left open overnight cannot seat anyone. The page renders a fresh one once the</span>
<a id="L512"></a><span class="ln"> 512</span>    <span class="hljs-comment">/// old one is half spent, so a page that is being updated never carries a ticket close to its end.</span>
<a id="L513"></a><span class="ln"> 513</span>    <span class="hljs-keyword">let</span> dashboardSeatNonceLifetime <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">30.0</span>)
<a id="L514"></a><span class="ln"> 514</span>    <span class="hljs-comment">/// How long a minted member token lives when the conductor does not say: one</span>
<a id="L515"></a><span class="ln"> 515</span>    <span class="hljs-comment">/// agent run. The token also lapses on its own after `cohortLeaseWindow` of not</span>
<a id="L516"></a><span class="ln"> 516</span>    <span class="hljs-comment">/// being used, the way a silent member&#39;s seat does, so this is the ceiling of a</span>
<a id="L517"></a><span class="ln"> 517</span>    <span class="hljs-comment">/// busy run and not how long an idle one is trusted.</span>
<a id="L518"></a><span class="ln"> 518</span>    <span class="hljs-keyword">let</span> capabilityDefaultLifetime <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromHours</span>(<span class="hljs-number">2.0</span>)
<a id="L519"></a><span class="ln"> 519</span>    <span class="hljs-comment">/// The longest a minted member token may live. A credential that outlives a</span>
<a id="L520"></a><span class="ln"> 520</span>    <span class="hljs-comment">/// working day is one nobody remembers to revoke; the orchestrator mints a new</span>
<a id="L521"></a><span class="ln"> 521</span>    <span class="hljs-comment">/// one for the next run instead. No recorded reason for 8 hours beyond that.</span>
<a id="L522"></a><span class="ln"> 522</span>    <span class="hljs-keyword">let</span> capabilityMaxLifetime <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromHours</span>(<span class="hljs-number">8.0</span>)
<a id="L523"></a><span class="ln"> 523</span>    <span class="hljs-keyword">let</span> stdioFlush <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>)
<a id="L524"></a><span class="ln"> 524</span>  
<a id="L525"></a><span class="ln"> 525</span>    <span class="hljs-comment">// -- Agent presence --</span>
<a id="L526"></a><span class="ln"> 526</span>    <span class="hljs-comment">/// How long an agent may go without a tool call before it is treated as gone:</span>
<a id="L527"></a><span class="ln"> 527</span>    <span class="hljs-comment">/// the activity tracker&#39;s periodic sweep evicts it, and SessionMap occupancy</span>
<a id="L528"></a><span class="ln"> 528</span>    <span class="hljs-comment">/// claims older than this are dropped. No recorded reason for 5 minutes.</span>
<a id="L529"></a><span class="ln"> 529</span>    <span class="hljs-keyword">let</span> agentPresenceEviction <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">5.0</span>)
<a id="L530"></a><span class="ln"> 530</span>    <span class="hljs-comment">/// How recently an agent must have been active to count as present right now:</span>
<a id="L531"></a><span class="ln"> 531</span>    <span class="hljs-comment">/// a fresh (not stale) dashboard badge, a cohort lease renewal by the reaper,</span>
<a id="L532"></a><span class="ln"> 532</span>    <span class="hljs-comment">/// and the &quot;is any client still around&quot; window for daemon idle shutdown.</span>
<a id="L533"></a><span class="ln"> 533</span>    <span class="hljs-comment">/// Shorter than `agentPresenceEviction`, so an active member is renewed before</span>
<a id="L534"></a><span class="ln"> 534</span>    <span class="hljs-comment">/// its presence is evicted.</span>
<a id="L535"></a><span class="ln"> 535</span>    <span class="hljs-keyword">let</span> agentActivityFresh <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">2.0</span>)
<a id="L536"></a><span class="ln"> 536</span>  
<a id="L537"></a><span class="ln"> 537</span>    <span class="hljs-comment">// -- File and process time tolerances --</span>
<a id="L538"></a><span class="ln"> 538</span>    <span class="hljs-comment">/// Slack when comparing a started process&#39;s start time to a recorded one. PID</span>
<a id="L539"></a><span class="ln"> 539</span>    <span class="hljs-comment">/// reuse needs a process started seconds to hours later, so this sits far</span>
<a id="L540"></a><span class="ln"> 540</span>    <span class="hljs-comment">/// above the read jitter and far below any realistic reuse gap. Protocol</span>
<a id="L541"></a><span class="ln"> 541</span>    <span class="hljs-comment">/// constant, not tunable.</span>
<a id="L542"></a><span class="ln"> 542</span>    <span class="hljs-keyword">let</span> processStartTimeTolerance <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">2.0</span>)
<a id="L543"></a><span class="ln"> 543</span>    <span class="hljs-comment">/// Slack when comparing file write times: copy and build pipelines can move a</span>
<a id="L544"></a><span class="ln"> 544</span>    <span class="hljs-comment">/// timestamp by a few hundred ms without the bytes changing, and a same-version</span>
<a id="L545"></a><span class="ln"> 545</span>    <span class="hljs-comment">/// build must not be flagged stale from clock noise. Protocol constant, not</span>
<a id="L546"></a><span class="ln"> 546</span>    <span class="hljs-comment">/// tunable.</span>
<a id="L547"></a><span class="ln"> 547</span>    <span class="hljs-keyword">let</span> fileWriteTimeTolerance <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">2.0</span>)
<a id="L548"></a><span class="ln"> 548</span>  
<a id="L549"></a><span class="ln"> 549</span>    <span class="hljs-comment">// -- Memory pressure --</span>
<a id="L550"></a><span class="ln"> 550</span>    <span class="hljs-comment">/// How long a session may go without activity before the memory supervisor</span>
<a id="L551"></a><span class="ln"> 551</span>    <span class="hljs-comment">/// may shed it under pressure. No recorded reason for 30 minutes.</span>
<a id="L552"></a><span class="ln"> 552</span>    <span class="hljs-keyword">let</span> memoryIdleShedAfter <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">30.0</span>)
<a id="L553"></a><span class="ln"> 553</span>  
<a id="L554"></a><span class="ln"> 554</span>    <span class="hljs-comment">// -- Expensive-work leases (ExpensiveWorkLease) --</span>
<a id="L555"></a><span class="ln"> 555</span>    <span class="hljs-comment">// A lease TTL is how long a granted lease is good for before it is reclaimed</span>
<a id="L556"></a><span class="ln"> 556</span>    <span class="hljs-comment">// as abandoned; it should exceed the work it guards.</span>
<a id="L557"></a><span class="ln"> 557</span>    <span class="hljs-comment">/// Session create or warmup lease. No recorded reason for 5 minutes.</span>
<a id="L558"></a><span class="ln"> 558</span>    <span class="hljs-keyword">let</span> leaseTtlSessionCreate <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">5.0</span>))
<a id="L559"></a><span class="ln"> 559</span>    <span class="hljs-comment">/// Rebuild lease: the build kill timer, so a lease outlives a build exactly as</span>
<a id="L560"></a><span class="ln"> 560</span>    <span class="hljs-comment">/// long as the build itself is allowed to run.</span>
<a id="L561"></a><span class="ln"> 561</span>    <span class="hljs-keyword">let</span> leaseTtlRebuild <span class="hljs-symbol">=</span> buildCompletion
<a id="L562"></a><span class="ln"> 562</span>    <span class="hljs-comment">/// Full `dotnet build` lease: the build kill timer, as for `leaseTtlRebuild`.</span>
<a id="L563"></a><span class="ln"> 563</span>    <span class="hljs-keyword">let</span> leaseTtlFullBuild <span class="hljs-symbol">=</span> buildCompletion
<a id="L564"></a><span class="ln"> 564</span>    <span class="hljs-comment">/// Test-suite run lease. No recorded reason for 15 minutes.</span>
<a id="L565"></a><span class="ln"> 565</span>    <span class="hljs-keyword">let</span> leaseTtlTestSuite <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">15.0</span>))
<a id="L566"></a><span class="ln"> 566</span>    <span class="hljs-comment">/// run_app lease. An app runs until stopped, so this is a long cap rather than</span>
<a id="L567"></a><span class="ln"> 567</span>    <span class="hljs-comment">/// a work estimate. No recorded reason for 4 hours.</span>
<a id="L568"></a><span class="ln"> 568</span>    <span class="hljs-keyword">let</span> leaseTtlRunApp <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromHours</span>(<span class="hljs-number">4.0</span>)
<a id="L569"></a><span class="ln"> 569</span>    <span class="hljs-comment">// How long a refused lease request is told to wait before asking again, by</span>
<a id="L570"></a><span class="ln"> 570</span>    <span class="hljs-comment">// memory pressure, before queue-position scaling and jitter.</span>
<a id="L571"></a><span class="ln"> 571</span>    <span class="hljs-comment">/// Retry-after under normal memory pressure.</span>
<a id="L572"></a><span class="ln"> 572</span>    <span class="hljs-keyword">let</span> leaseRetryAfterNormal <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">3.0</span>)
<a id="L573"></a><span class="ln"> 573</span>    <span class="hljs-comment">/// Retry-after under tight memory pressure.</span>
<a id="L574"></a><span class="ln"> 574</span>    <span class="hljs-keyword">let</span> leaseRetryAfterTight <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">10.0</span>)
<a id="L575"></a><span class="ln"> 575</span>    <span class="hljs-comment">/// Retry-after under critical memory pressure.</span>
<a id="L576"></a><span class="ln"> 576</span>    <span class="hljs-keyword">let</span> leaseRetryAfterCritical <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">30.0</span>)
<a id="L577"></a><span class="ln"> 577</span>    <span class="hljs-comment">/// Floor on the jittered retry-after, so jitter near zero never reads as</span>
<a id="L578"></a><span class="ln"> 578</span>    <span class="hljs-comment">/// &quot;retry immediately&quot;.</span>
<a id="L579"></a><span class="ln"> 579</span>    <span class="hljs-keyword">let</span> leaseMinRetryAfter <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">200.0</span>)
<a id="L580"></a><span class="ln"> 580</span>    <span class="hljs-comment">/// How long a queued lease ask stays in line without being repeated. A</span>
<a id="L581"></a><span class="ln"> 581</span>    <span class="hljs-comment">/// refused caller is told to ask again within 30 seconds at the longest</span>
<a id="L582"></a><span class="ln"> 582</span>    <span class="hljs-comment">/// (`leaseRetryAfterCritical`) plus a few seconds per place in line, so an</span>
<a id="L583"></a><span class="ln"> 583</span>    <span class="hljs-comment">/// ask that has not come back in 5 minutes belongs to an agent that is gone,</span>
<a id="L584"></a><span class="ln"> 584</span>    <span class="hljs-comment">/// and keeping its place would hold up everyone queued behind it.</span>
<a id="L585"></a><span class="ln"> 585</span>    <span class="hljs-keyword">let</span> leaseAskStaleAfter <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">5.0</span>)
<a id="L586"></a><span class="ln"> 586</span>  
<a id="L587"></a><span class="ln"> 587</span>    <span class="hljs-comment">// -- Friction detectors (ObservedFrictionTypes.DetectorConfig) --</span>
<a id="L588"></a><span class="ln"> 588</span>    <span class="hljs-comment">/// Window in which repeated session resets count as thrash. No recorded</span>
<a id="L589"></a><span class="ln"> 589</span>    <span class="hljs-comment">/// reason for 60s.</span>
<a id="L590"></a><span class="ln"> 590</span>    <span class="hljs-keyword">let</span> frictionResetThrashWindow <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">60.0</span>)
<a id="L591"></a><span class="ln"> 591</span>    <span class="hljs-comment">/// A hard reset this soon after a session was created is a friction signal.</span>
<a id="L592"></a><span class="ln"> 592</span>    <span class="hljs-comment">/// No recorded reason for 30s.</span>
<a id="L593"></a><span class="ln"> 593</span>    <span class="hljs-keyword">let</span> frictionHardResetAfterCreateWindow <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">30.0</span>)
<a id="L594"></a><span class="ln"> 594</span>    <span class="hljs-comment">/// A first success later than this after session create is slow. Described in</span>
<a id="L595"></a><span class="ln"> 595</span>    <span class="hljs-comment">/// the detector config as the warmup budget; it is not derived from</span>
<a id="L596"></a><span class="ln"> 596</span>    <span class="hljs-comment">/// `warmupInactivityLimit` (30s) or `warmupAbsoluteMax` (10 minutes).</span>
<a id="L597"></a><span class="ln"> 597</span>    <span class="hljs-keyword">let</span> frictionSlowFirstSuccess <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">45.0</span>))
<a id="L598"></a><span class="ln"> 598</span>  
<a id="L599"></a><span class="ln"> 599</span>    <span class="hljs-comment">// -- Hot reload --</span>
<a id="L600"></a><span class="ln"> 600</span>    <span class="hljs-comment">/// The window in which a thousand reflective reads of one module value count</span>
<a id="L601"></a><span class="ln"> 601</span>    <span class="hljs-comment">/// as a hot loop (ValueReads.HotLoopThreshold.standard). The count is 1000</span>
<a id="L602"></a><span class="ln"> 602</span>    <span class="hljs-comment">/// there; no recorded reason for 1s.</span>
<a id="L603"></a><span class="ln"> 603</span>    <span class="hljs-keyword">let</span> hotLoopWindow <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">1.0</span>)
<a id="L604"></a><span class="ln"> 604</span>    <span class="hljs-comment">/// How long a patched function may go without its new body running before the</span>
<a id="L605"></a><span class="ln"> 605</span>    <span class="hljs-comment">/// save reports it as never entered. A page that refreshes on the pending</span>
<a id="L606"></a><span class="ln"> 606</span>    <span class="hljs-comment">/// report usually runs the function within a second; a function nothing</span>
<a id="L607"></a><span class="ln"> 607</span>    <span class="hljs-comment">/// calls (an idle app, or a caller that kept its own copy of the old body)</span>
<a id="L608"></a><span class="ln"> 608</span>    <span class="hljs-comment">/// reads the same, so the report says &quot;unconfirmed, exercise it&quot;.</span>
<a id="L609"></a><span class="ln"> 609</span>    <span class="hljs-keyword">let</span> patchConfirmation <span class="hljs-symbol">=</span> envOrDefault <span class="hljs-string">&quot;SAGEFS_PATCH_CONFIRM_SECONDS&quot;</span> <span class="hljs-number">10.0</span>
<a id="L610"></a><span class="ln"> 610</span>    <span class="hljs-comment">// The values `DevReload.DevReloadConfig.defaults` is built from. The record</span>
<a id="L611"></a><span class="ln"> 611</span>    <span class="hljs-comment">// keeps its `...Ms` fields because the browser script and the file watcher</span>
<a id="L612"></a><span class="ln"> 612</span>    <span class="hljs-comment">// read them in milliseconds.</span>
<a id="L613"></a><span class="ln"> 613</span>    <span class="hljs-comment">/// How long a burst of file system events settles before the watcher reports</span>
<a id="L614"></a><span class="ln"> 614</span>    <span class="hljs-comment">/// one change (the default watch config and `DevReloadConfig`). An editor</span>
<a id="L615"></a><span class="ln"> 615</span>    <span class="hljs-comment">/// writes a save as several events. No recorded reason for 200ms.</span>
<a id="L616"></a><span class="ln"> 616</span>    <span class="hljs-keyword">let</span> fileWatchDebounce <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">200.0</span>)
<a id="L617"></a><span class="ln"> 617</span>    <span class="hljs-comment">/// A change to a file within this window of that file&#39;s last compile is</span>
<a id="L618"></a><span class="ln"> 618</span>    <span class="hljs-comment">/// dropped as the watcher&#39;s duplicate event for one save, not a new edit.</span>
<a id="L619"></a><span class="ln"> 619</span>    <span class="hljs-comment">/// No recorded reason for 500ms.</span>
<a id="L620"></a><span class="ln"> 620</span>    <span class="hljs-keyword">let</span> doubleCompileGuard <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">500.0</span>)
<a id="L621"></a><span class="ln"> 621</span>    <span class="hljs-comment">/// How long the browser&#39;s reload script waits for the hot reload event stream</span>
<a id="L622"></a><span class="ln"> 622</span>    <span class="hljs-comment">/// to connect before it warns that it did not. No recorded reason for 3s.</span>
<a id="L623"></a><span class="ln"> 623</span>    <span class="hljs-keyword">let</span> reloadConnectTimeout <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">3000.0</span>)
<a id="L624"></a><span class="ln"> 624</span>    <span class="hljs-comment">/// How long after a reload the browser&#39;s reload script keeps counting</span>
<a id="L625"></a><span class="ln"> 625</span>    <span class="hljs-comment">/// reloads toward its reload-loop guard before it resets the count. No</span>
<a id="L626"></a><span class="ln"> 626</span>    <span class="hljs-comment">/// recorded reason for 5s.</span>
<a id="L627"></a><span class="ln"> 627</span>    <span class="hljs-keyword">let</span> reloadCountResetWindow <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">5000.0</span>)
<a id="L628"></a><span class="ln"> 628</span>    <span class="hljs-comment">/// How often the browser&#39;s compile timer redraws while a compile runs. No</span>
<a id="L629"></a><span class="ln"> 629</span>    <span class="hljs-comment">/// recorded reason for 200ms.</span>
<a id="L630"></a><span class="ln"> 630</span>    <span class="hljs-keyword">let</span> compileTimerRedraw <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">200.0</span>)
<a id="L631"></a><span class="ln"> 631</span>    <span class="hljs-comment">/// A compile that takes longer than this shows &quot;click to reload&quot; instead of</span>
<a id="L632"></a><span class="ln"> 632</span>    <span class="hljs-comment">/// reloading the page by itself, so a long compile cannot throw away work in</span>
<a id="L633"></a><span class="ln"> 633</span>    <span class="hljs-comment">/// progress. No recorded reason for 3s.</span>
<a id="L634"></a><span class="ln"> 634</span>    <span class="hljs-keyword">let</span> autoReloadThreshold <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">3000.0</span>)
<a id="L635"></a><span class="ln"> 635</span>    <span class="hljs-comment">/// The browser&#39;s compile timer turns amber once a compile has run this long.</span>
<a id="L636"></a><span class="ln"> 636</span>    <span class="hljs-comment">/// No recorded reason for 5s.</span>
<a id="L637"></a><span class="ln"> 637</span>    <span class="hljs-keyword">let</span> longCompileWarning <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">5000.0</span>)
<a id="L638"></a><span class="ln"> 638</span>    <span class="hljs-comment">/// How long one save waits for the previous save&#39;s compile before it gives up</span>
<a id="L639"></a><span class="ln"> 639</span>    <span class="hljs-comment">/// and reports that it did. The wait used to be unbounded, which let one</span>
<a id="L640"></a><span class="ln"> 640</span>    <span class="hljs-comment">/// wedged eval silently disable hot reload for every other file; bounded, a</span>
<a id="L641"></a><span class="ln"> 641</span>    <span class="hljs-comment">/// stuck compiler shows up. No recorded reason for 60s.</span>
<a id="L642"></a><span class="ln"> 642</span>    <span class="hljs-keyword">let</span> compileQueueWait <span class="hljs-symbol">=</span> envOrDefaultMachine <span class="hljs-string">&quot;SAGEFS_HOT_RELOAD_COMPILE_QUEUE_SECONDS&quot;</span> <span class="hljs-number">60.0</span>
<a id="L643"></a><span class="ln"> 643</span>    <span class="hljs-comment">/// Ceiling on one save&#39;s re-evaluation. The eval is posted with a token</span>
<a id="L644"></a><span class="ln"> 644</span>    <span class="hljs-comment">/// nothing else cancels, so without a deadline one wedged submission owns the</span>
<a id="L645"></a><span class="ln"> 645</span>    <span class="hljs-comment">/// compiler forever; with one the compiler is always handed back and the</span>
<a id="L646"></a><span class="ln"> 646</span>    <span class="hljs-comment">/// next save goes through. No recorded reason for 5 minutes.</span>
<a id="L647"></a><span class="ln"> 647</span>    <span class="hljs-keyword">let</span> compileBudget <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">5.0</span>))
<a id="L648"></a><span class="ln"> 648</span>    <span class="hljs-comment">/// How long the standalone FCS check that reload planning runs on a source</span>
<a id="L649"></a><span class="ln"> 649</span>    <span class="hljs-comment">/// text may take, for each of its two steps (the script project options and</span>
<a id="L650"></a><span class="ln"> 650</span>    <span class="hljs-comment">/// the type check). No recorded reason for 10s.</span>
<a id="L651"></a><span class="ln"> 651</span>    <span class="hljs-keyword">let</span> reloadPlanningCheck <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">10.0</span>))
<a id="L652"></a><span class="ln"> 652</span>    <span class="hljs-comment">/// How long the whole-project compiler check that finds the callers of a re-signed or removed function may take</span>
<a id="L653"></a><span class="ln"> 653</span>    <span class="hljs-comment">/// (`CallerCheck.callersAsync`). It checks every file of the project, not one, so it gets more than the single-file</span>
<a id="L654"></a><span class="ln"> 654</span>    <span class="hljs-comment">/// check; a save that re-signs a function waits this long at most, and past it the callers are matched by name and the</span>
<a id="L655"></a><span class="ln"> 655</span>    <span class="hljs-comment">/// report says the compiler timed out. Three single-file checks: it is the same compiler over every file of the project</span>
<a id="L656"></a><span class="ln"> 656</span>    <span class="hljs-comment">/// instead of one, and it scales through `reloadPlanningCheck` with the machine. No recorded reason for the three.</span>
<a id="L657"></a><span class="ln"> 657</span>    <span class="hljs-keyword">let</span> callerCheck <span class="hljs-symbol">=</span> reloadPlanningCheck <span class="hljs-symbol">*</span> <span class="hljs-number">3.0</span>
<a id="L658"></a><span class="ln"> 658</span>    <span class="hljs-comment">/// How long the compiler checks behind `list_references` may take, ALL the session&#39;s projects together. One</span>
<a id="L659"></a><span class="ln"> 659</span>    <span class="hljs-comment">/// budget covers the whole question, so the cost of a reply is bounded whatever the project count: a project that</span>
<a id="L660"></a><span class="ln"> 660</span>    <span class="hljs-comment">/// starts with nothing left is skipped and named as not checked, and the reply&#39;s scope line says so. Longer than</span>
<a id="L661"></a><span class="ln"> 661</span>    <span class="hljs-comment">/// `callerCheck` because a person asked for this answer and is waiting for it, where a save only wants to say who</span>
<a id="L662"></a><span class="ln"> 662</span>    <span class="hljs-comment">/// is stranded. An operator on a very large solution can raise it.</span>
<a id="L663"></a><span class="ln"> 663</span>    <span class="hljs-keyword">let</span> referencesCheck <span class="hljs-symbol">=</span> envOrDefaultMachine <span class="hljs-string">&quot;SAGEFS_REFERENCES_CHECK_SECONDS&quot;</span> <span class="hljs-number">60.0</span>
<a id="L664"></a><span class="ln"> 664</span>    <span class="hljs-comment">/// How long the compiler&#39;s cache behind `list_references` is kept with nobody asking. The cache holds gigabytes on a</span>
<a id="L665"></a><span class="ln"> 665</span>    <span class="hljs-comment">/// large session, so it goes once the questions stop. Ten minutes covers a burst of questions while someone plans a</span>
<a id="L666"></a><span class="ln"> 666</span>    <span class="hljs-comment">/// change, and is far longer than one ask (`referencesCheck`), so the cache is never dropped between two projects of</span>
<a id="L667"></a><span class="ln"> 667</span>    <span class="hljs-comment">/// the same question. Not scaled by the machine tier: it is a wait for a person and not for the machine.</span>
<a id="L668"></a><span class="ln"> 668</span>    <span class="hljs-keyword">let</span> referencesCacheRetention <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">600.0</span>)
<a id="L669"></a><span class="ln"> 669</span>    <span class="hljs-comment">/// How often the worker looks at whether the cache behind `list_references` has outlived its retention. A sweep reads</span>
<a id="L670"></a><span class="ln"> 670</span>    <span class="hljs-comment">/// one number and decides, so the cost of looking is nothing; the interval is the most a cache can outlive its</span>
<a id="L671"></a><span class="ln"> 671</span>    <span class="hljs-comment">/// retention by.</span>
<a id="L672"></a><span class="ln"> 672</span>    <span class="hljs-keyword">let</span> referencesCacheSweep <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">30.0</span>)
<a id="L673"></a><span class="ln"> 673</span>  
<a id="L674"></a><span class="ln"> 674</span>    <span class="hljs-comment">// -- Checking a whole project (check_project) --</span>
<a id="L675"></a><span class="ln"> 675</span>    <span class="hljs-comment">/// How long the design-time MSBuild run that reads a project&#39;s compiler arguments may take, for each project (the</span>
<a id="L676"></a><span class="ln"> 676</span>    <span class="hljs-comment">/// project and each one it references). It evaluates the project and resolves its references and builds nothing, so it is</span>
<a id="L677"></a><span class="ln"> 677</span>    <span class="hljs-comment">/// seconds on a quiet machine and a large solution&#39;s evaluation is most of it. No recorded reason for 2 minutes.</span>
<a id="L678"></a><span class="ln"> 678</span>    <span class="hljs-keyword">let</span> projectArgumentsRun <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">2.0</span>))
<a id="L679"></a><span class="ln"> 679</span>    <span class="hljs-comment">/// How long one referenced project that is behind its sources may take to build before the check gives up on it. A</span>
<a id="L680"></a><span class="ln"> 680</span>    <span class="hljs-comment">/// project build is the expensive step of the check and the one it exists to avoid for the project itself, so the wait is</span>
<a id="L681"></a><span class="ln"> 681</span>    <span class="hljs-comment">/// the length of a project build on a loaded machine, not of a design-time run. No recorded reason for 10 minutes.</span>
<a id="L682"></a><span class="ln"> 682</span>    <span class="hljs-keyword">let</span> projectReferenceBuild <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">10.0</span>))
<a id="L683"></a><span class="ln"> 683</span>    <span class="hljs-comment">/// How long the compiler may take to check every file of the project with the overlays in place. A person or an agent is</span>
<a id="L684"></a><span class="ln"> 684</span>    <span class="hljs-comment">/// waiting for this answer, and a cold check of a large project reads every reference assembly first, so it is longer</span>
<a id="L685"></a><span class="ln"> 685</span>    <span class="hljs-comment">/// than `referencesCheck`, which has the compiler&#39;s cache warm from the last ask. No recorded reason for 3 minutes.</span>
<a id="L686"></a><span class="ln"> 686</span>    <span class="hljs-keyword">let</span> projectCheck <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">3.0</span>))
<a id="L687"></a><span class="ln"> 687</span>  
<a id="L688"></a><span class="ln"> 688</span>    <span class="hljs-comment">// -- Running an app (run_app) --</span>
<a id="L689"></a><span class="ln"> 689</span>    <span class="hljs-comment">/// How long an app&#39;s entry point may run before it builds a host. If it has not by then,</span>
<a id="L690"></a><span class="ln"> 690</span>    <span class="hljs-comment">/// the app is treated as a console app with no server. The wait ends the moment a host</span>
<a id="L691"></a><span class="ln"> 691</span>    <span class="hljs-comment">/// appears, so a generous value costs a web app nothing; it is the delay a console app</span>
<a id="L692"></a><span class="ln"> 692</span>    <span class="hljs-comment">/// pays before it is recognised as one. A cold ASP.NET host build on a loaded machine</span>
<a id="L693"></a><span class="ln"> 693</span>    <span class="hljs-comment">/// takes seconds, which is why this is not sub-second.</span>
<a id="L694"></a><span class="ln"> 694</span>    <span class="hljs-keyword">let</span> appHostAppearGrace <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">10.0</span>))
<a id="L695"></a><span class="ln"> 695</span>    <span class="hljs-comment">/// How long a host that has been built may take to start listening.</span>
<a id="L696"></a><span class="ln"> 696</span>    <span class="hljs-keyword">let</span> appHostStart <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">90.0</span>))
<a id="L697"></a><span class="ln"> 697</span>    <span class="hljs-comment">/// How long stopping an app&#39;s host may take before the stop gives up and logs</span>
<a id="L698"></a><span class="ln"> 698</span>    <span class="hljs-comment">/// that it failed. No recorded reason for 10s.</span>
<a id="L699"></a><span class="ln"> 699</span>    <span class="hljs-keyword">let</span> appHostStop <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">10.0</span>))
<a id="L700"></a><span class="ln"> 700</span>    <span class="hljs-comment">/// How long, after an app&#39;s host has stopped, its entry point (`main`) gets to</span>
<a id="L701"></a><span class="ln"> 701</span>    <span class="hljs-comment">/// return before the run is reported as ended with exit code 0. `main` can</span>
<a id="L702"></a><span class="ln"> 702</span>    <span class="hljs-comment">/// return early after a fire-and-forget RunAsync, so a host stop is the</span>
<a id="L703"></a><span class="ln"> 703</span>    <span class="hljs-comment">/// authority and the entry point only gets this grace. No recorded reason for</span>
<a id="L704"></a><span class="ln"> 704</span>    <span class="hljs-comment">/// 5s.</span>
<a id="L705"></a><span class="ln"> 705</span>    <span class="hljs-keyword">let</span> appEntryFinishGrace <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>))
<a id="L706"></a><span class="ln"> 706</span>    <span class="hljs-comment">/// How long one `AwaitAppChange` request parks the worker for. At the end of</span>
<a id="L707"></a><span class="ln"> 707</span>    <span class="hljs-comment">/// it the request returns the app&#39;s state at that moment, so a caller that</span>
<a id="L708"></a><span class="ln"> 708</span>    <span class="hljs-comment">/// wants to keep watching asks again. No recorded reason for 5 minutes.</span>
<a id="L709"></a><span class="ln"> 709</span>    <span class="hljs-keyword">let</span> appChangeAwait <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">5.0</span>)
<a id="L710"></a><span class="ln"> 710</span>    <span class="hljs-comment">/// How long disposing the app runner waits for its agent to acknowledge</span>
<a id="L711"></a><span class="ln"> 711</span>    <span class="hljs-comment">/// Shutdown, which stops a running host first. If it passes, the dispose logs</span>
<a id="L712"></a><span class="ln"> 712</span>    <span class="hljs-comment">/// that it timed out and goes on. No recorded reason for 15s.</span>
<a id="L713"></a><span class="ln"> 713</span>    <span class="hljs-keyword">let</span> appRunnerShutdown <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">15.0</span>))
<a id="L714"></a><span class="ln"> 714</span>  
<a id="L715"></a><span class="ln"> 715</span>    <span class="hljs-comment">// -- Leveling the REPL --</span>
<a id="L716"></a><span class="ln"> 716</span>    <span class="hljs-comment">/// The longest a host reset may have taken for the session to level the REPL by itself the next time. A level replaces the FSI</span>
<a id="L717"></a><span class="ln"> 717</span>    <span class="hljs-comment">/// host, and while it runs the eval actor serves nothing else (an eval sent meanwhile waits for it). The cost scales with the</span>
<a id="L718"></a><span class="ln"> 718</span>    <span class="hljs-comment">/// project and nothing else is known about it ahead of time, so the session records how long its last reset took and holds</span>
<a id="L719"></a><span class="ln"> 719</span>    <span class="hljs-comment">/// the automatic level to that. Measured 2026-11-07 on a machine with a load average of 24 to 37 on 16 cores: the small run_app</span>
<a id="L720"></a><span class="ln"> 720</span>    <span class="hljs-comment">/// fixture took 2.6 to 3.4 s, SageFs.Tests took 25.1 to 39.1 s (p50 26.1 s), and 14.9 to 19.7 s (p50 16.3 s) at a load average</span>
<a id="L721"></a><span class="ln"> 721</span>    <span class="hljs-comment">/// of 11 to 12. Ten seconds is three times the small project&#39;s worst, so a small project levels by itself even on a loaded</span>
<a id="L722"></a><span class="ln"> 722</span>    <span class="hljs-comment">/// machine, and under SageFs.Tests&#39; best, so a large one is left to the person, who chooses when to pay. It is not scaled by `forMachine`: the number it is compared with was measured</span>
<a id="L723"></a><span class="ln"> 723</span>    <span class="hljs-comment">/// on the same machine, which already carries the machine&#39;s speed.</span>
<a id="L724"></a><span class="ln"> 724</span>    <span class="hljs-keyword">let</span> replLevelCostBudget <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span> <span class="hljs-number">10.</span>
<a id="L725"></a><span class="ln"> 725</span>  
<a id="L726"></a><span class="ln"> 726</span>    <span class="hljs-comment">// -- Debugging a test --</span>
<a id="L727"></a><span class="ln"> 727</span>    <span class="hljs-comment">/// How long a host keeps a test held for a debugger. The client has to get the</span>
<a id="L728"></a><span class="ln"> 728</span>    <span class="hljs-comment">/// attach going (the C# debugger starts its adapter on first use, which takes a</span>
<a id="L729"></a><span class="ln"> 729</span>    <span class="hljs-comment">/// while) and then say it is attached; if it has not released the test by then the</span>
<a id="L730"></a><span class="ln"> 730</span>    <span class="hljs-comment">/// hold is dropped and the test never runs. Two minutes covers a cold adapter start</span>
<a id="L731"></a><span class="ln"> 731</span>    <span class="hljs-comment">/// with room to spare, and a stuck client does not keep a test parked for long.</span>
<a id="L732"></a><span class="ln"> 732</span>    <span class="hljs-keyword">let</span> debugHold <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">2.0</span>))
<a id="L733"></a><span class="ln"> 733</span>    <span class="hljs-comment">/// How long a host waits for a debugger that is still attaching, once the editor has released the test and</span>
<a id="L734"></a><span class="ln"> 734</span>    <span class="hljs-comment">/// none is attached yet. An editor that releases as soon as its attach request is accepted can be ahead of the</span>
<a id="L735"></a><span class="ln"> 735</span>    <span class="hljs-comment">/// debugger: netcoredbg took longer than 1.5 s to finish attaching to the FSI host after the editor&#39;s</span>
<a id="L736"></a><span class="ln"> 736</span>    <span class="hljs-comment">/// configurationDone. A debugger that arrives inside this wait runs the test, and one that does not is told it</span>
<a id="L737"></a><span class="ln"> 737</span>    <span class="hljs-comment">/// never came. Five seconds is over three times the 1.5 s that was already too short, a guess with no longer</span>
<a id="L738"></a><span class="ln"> 738</span>    <span class="hljs-comment">/// measurement behind it, and a person with no debugger at all waits that long once to be told so. It is a wait</span>
<a id="L739"></a><span class="ln"> 739</span>    <span class="hljs-comment">/// for the machine (a debugger process starting and attaching), so it scales with the tier.</span>
<a id="L740"></a><span class="ln"> 740</span>    <span class="hljs-keyword">let</span> debugAttachGrace <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>))
<a id="L741"></a><span class="ln"> 741</span>    <span class="hljs-comment">/// How often the host looks at whether a debugger has attached during `debugAttachGrace`. The runtime raises</span>
<a id="L742"></a><span class="ln"> 742</span>    <span class="hljs-comment">/// no event when a debugger attaches (only `Debugger.IsAttached` says), so this is the one look that has to be</span>
<a id="L743"></a><span class="ln"> 743</span>    <span class="hljs-comment">/// repeated; everything that reacts to the answer is an event.</span>
<a id="L744"></a><span class="ln"> 744</span>    <span class="hljs-keyword">let</span> debugAttachLook <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">50.0</span>)
<a id="L745"></a><span class="ln"> 745</span>    <span class="hljs-comment">/// How long one debug-continue request waits for the test to finish before it</span>
<a id="L746"></a><span class="ln"> 746</span>    <span class="hljs-comment">/// answers &quot;still running&quot; and the client asks again. A test stopped on a</span>
<a id="L747"></a><span class="ln"> 747</span>    <span class="hljs-comment">/// breakpoint can sit for as long as the person likes, so the wait is cut into</span>
<a id="L748"></a><span class="ln"> 748</span>    <span class="hljs-comment">/// pieces that stay well inside every HTTP bound between the editor and the host.</span>
<a id="L749"></a><span class="ln"> 749</span>    <span class="hljs-keyword">let</span> debugContinuePark <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">20.0</span>)
<a id="L750"></a><span class="ln"> 750</span>    <span class="hljs-comment">/// How long past what the host owes it (the park of a continue, nothing for a begin) the daemon&#39;s side of the host</span>
<a id="L751"></a><span class="ln"> 751</span>    <span class="hljs-comment">/// connection waits for an answer before it says the host is silent. A host answers a continue at the end of its park, so</span>
<a id="L752"></a><span class="ln"> 752</span>    <span class="hljs-comment">/// this covers the wire and the scheduling, and a collection pause on a busy machine. A host whose runtime a debugger or an</span>
<a id="L753"></a><span class="ln"> 753</span>    <span class="hljs-comment">/// inspector has stopped answers nothing at all, so a longer wait would only keep the person waiting for a verdict that</span>
<a id="L754"></a><span class="ln"> 754</span>    <span class="hljs-comment">/// does not come. A guess, with no measurement behind it. It is a wait for the machine, so it scales with the tier.</span>
<a id="L755"></a><span class="ln"> 755</span>    <span class="hljs-keyword">let</span> debugHostAnswerGrace <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>))
<a id="L756"></a><span class="ln"> 756</span>  
<a id="L757"></a><span class="ln"> 757</span>    <span class="hljs-comment">// -- Restart / Backoff --</span>
<a id="L758"></a><span class="ln"> 758</span>    <span class="hljs-comment">/// First delay before a crashed worker is restarted; later restarts double it</span>
<a id="L759"></a><span class="ln"> 759</span>    <span class="hljs-comment">/// (RestartPolicy.nextBackoff) up to `restartMaxBackoff`.</span>
<a id="L760"></a><span class="ln"> 760</span>    <span class="hljs-keyword">let</span> restartBaseBackoff <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">1.0</span>)
<a id="L761"></a><span class="ln"> 761</span>    <span class="hljs-comment">/// The base of the generic retry backoff (`RetryPolicy.defaults`): attempt n</span>
<a id="L762"></a><span class="ln"> 762</span>    <span class="hljs-comment">/// waits about n+1 times this, with jitter. No recorded reason for 50ms.</span>
<a id="L763"></a><span class="ln"> 763</span>    <span class="hljs-keyword">let</span> retryBaseDelay <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">50.0</span>)
<a id="L764"></a><span class="ln"> 764</span>    <span class="hljs-comment">/// Cap on the restart delay, so a worker that keeps crashing is retried at</span>
<a id="L765"></a><span class="ln"> 765</span>    <span class="hljs-comment">/// least this often until the policy gives up.</span>
<a id="L766"></a><span class="ln"> 766</span>    <span class="hljs-keyword">let</span> restartMaxBackoff <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">30.0</span>)
<a id="L767"></a><span class="ln"> 767</span>    <span class="hljs-comment">/// Restarts older than this are forgotten, so spaced-out transient failures</span>
<a id="L768"></a><span class="ln"> 768</span>    <span class="hljs-comment">/// never add up to a permanent give-up.</span>
<a id="L769"></a><span class="ln"> 769</span>    <span class="hljs-keyword">let</span> restartCountResetWindow <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">5.0</span>)
<a id="L770"></a><span class="ln"> 770</span>    <span class="hljs-comment">/// A crash this soon after the previous restart is a startup crash (the host</span>
<a id="L771"></a><span class="ln"> 771</span>    <span class="hljs-comment">/// is failing to come up), which backs off 4x and gives up at a lower ceiling.</span>
<a id="L772"></a><span class="ln"> 772</span>    <span class="hljs-comment">/// No recorded reason for 10s.</span>
<a id="L773"></a><span class="ln"> 773</span>    <span class="hljs-keyword">let</span> restartStartupCrashWindow <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">10.0</span>))
<a id="L774"></a><span class="ln"> 774</span>  
<a id="L775"></a><span class="ln"> 775</span>    <span class="hljs-comment">// -- Watchdog / Supervision --</span>
<a id="L776"></a><span class="ln"> 776</span>    <span class="hljs-keyword">let</span> watchdogInterval <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>)
<a id="L777"></a><span class="ln"> 777</span>    <span class="hljs-keyword">let</span> watchdogGracePeriod <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">30.0</span>))
<a id="L778"></a><span class="ln"> 778</span>    <span class="hljs-comment">/// How often an established (Ready) worker is probed for health.</span>
<a id="L779"></a><span class="ln"> 779</span>    <span class="hljs-keyword">let</span> workerHealthProbeInterval <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>)
<a id="L780"></a><span class="ln"> 780</span>    <span class="hljs-comment">/// How long one health probe round-trip gets to answer before it counts as</span>
<a id="L781"></a><span class="ln"> 781</span>    <span class="hljs-comment">/// missed. Three misses in a row restart the worker (`WorkerHealthProbe`).</span>
<a id="L782"></a><span class="ln"> 782</span>    <span class="hljs-keyword">let</span> workerHealthProbeTimeout <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">3.0</span>))
<a id="L783"></a><span class="ln"> 783</span>    <span class="hljs-comment">/// How often the watchdog asks a starting worker for its status until it is</span>
<a id="L784"></a><span class="ln"> 784</span>    <span class="hljs-comment">/// Ready. A poll: the worker reports Ready only by answering this question.</span>
<a id="L785"></a><span class="ln"> 785</span>    <span class="hljs-keyword">let</span> workerReadyPoll <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">1.0</span>)
<a id="L786"></a><span class="ln"> 786</span>    <span class="hljs-comment">/// How often a worker checks that the process that owns it is still alive,</span>
<a id="L787"></a><span class="ln"> 787</span>    <span class="hljs-comment">/// so a hard-killed owner cannot orphan it. A poll; a process exit has no</span>
<a id="L788"></a><span class="ln"> 788</span>    <span class="hljs-comment">/// portable event to wait on from a non-parent.</span>
<a id="L789"></a><span class="ln"> 789</span>    <span class="hljs-keyword">let</span> ownerLivenessPoll <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">2.0</span>)
<a id="L790"></a><span class="ln"> 790</span>    <span class="hljs-comment">/// How often the daemon evicts agents that have gone silent from the activity</span>
<a id="L791"></a><span class="ln"> 791</span>    <span class="hljs-comment">/// tracker. A timer, one run after the last finishes.</span>
<a id="L792"></a><span class="ln"> 792</span>    <span class="hljs-keyword">let</span> agentActivityCleanupInterval <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">60.0</span>)
<a id="L793"></a><span class="ln"> 793</span>    <span class="hljs-comment">/// How often the cohort reaper renews the lease of each active member and</span>
<a id="L794"></a><span class="ln"> 794</span>    <span class="hljs-comment">/// ticks the cohort so silent members depart. No recorded reason for 60s.</span>
<a id="L795"></a><span class="ln"> 795</span>    <span class="hljs-keyword">let</span> cohortReaperInterval <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">60.0</span>)
<a id="L796"></a><span class="ln"> 796</span>    <span class="hljs-comment">/// How long a conductor&#39;s lease may go without a renewal before the status text, the CLI and the dashboard call</span>
<a id="L797"></a><span class="ln"> 797</span>    <span class="hljs-comment">/// the holder silent. The reaper renews a member that holds an open stream or made a call lately on every pass, so</span>
<a id="L798"></a><span class="ln"> 798</span>    <span class="hljs-comment">/// a holder that was renewed less than two passes ago is only between ticks; one that was not is gone (no stream, no</span>
<a id="L799"></a><span class="ln"> 799</span>    <span class="hljs-comment">/// call). Two passes, so a renewal that is a tick late does not read as silence.</span>
<a id="L800"></a><span class="ln"> 800</span>    <span class="hljs-keyword">let</span> cohortHolderSilentAfter <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromTicks</span>(cohortReaperInterval.<span class="hljs-title">Ticks</span> <span class="hljs-symbol">*</span> <span class="hljs-number">2L</span>)
<a id="L801"></a><span class="ln"> 801</span>    <span class="hljs-comment">/// How often the daemon sweeps the OS temp directory for orphaned</span>
<a id="L802"></a><span class="ln"> 802</span>    <span class="hljs-comment">/// `sagefs-host-adopt-*` and `sagefs-test` directories left by processes that</span>
<a id="L803"></a><span class="ln"> 803</span>    <span class="hljs-comment">/// died. Generous, because the walk touches the temp directory and nearly</span>
<a id="L804"></a><span class="ln"> 804</span>    <span class="hljs-comment">/// every sweep finds nothing.</span>
<a id="L805"></a><span class="ln"> 805</span>    <span class="hljs-keyword">let</span> orphanTempDirSweepInterval <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">15.0</span>)
<a id="L806"></a><span class="ln"> 806</span>    <span class="hljs-comment">/// How often the daemon runs its workspace hygiene sweep: it saves uncommitted worktree files to a salvage branch, records</span>
<a id="L807"></a><span class="ln"> 807</span>    <span class="hljs-comment">/// what it saw in the hygiene ledger, and tidies what is provably safe. A finished agent&#39;s worktree is judged by a grace</span>
<a id="L808"></a><span class="ln"> 808</span>    <span class="hljs-comment">/// measured in hours, so a sweep every quarter of an hour finds anything new while it is still fresh and costs a few git</span>
<a id="L809"></a><span class="ln"> 809</span>    <span class="hljs-comment">/// questions per worktree. It also runs once at start and when a session stops.</span>
<a id="L810"></a><span class="ln"> 810</span>    <span class="hljs-keyword">let</span> hygieneSweepInterval <span class="hljs-symbol">=</span> envOrDefaultMinutes <span class="hljs-string">&quot;SAGEFS_HYGIENE_SWEEP_MINUTES&quot;</span> <span class="hljs-number">15.0</span>
<a id="L811"></a><span class="ln"> 811</span>    <span class="hljs-comment">/// How often the daemon makes sure every session has a file watcher and</span>
<a id="L812"></a><span class="ln"> 812</span>    <span class="hljs-comment">/// sweeps stale ones, in case a state change event was missed. A poll that</span>
<a id="L813"></a><span class="ln"> 813</span>    <span class="hljs-comment">/// the state change events already cover. No recorded reason for 5s.</span>
<a id="L814"></a><span class="ln"> 814</span>    <span class="hljs-keyword">let</span> sessionWatcherSyncInterval <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>)
<a id="L815"></a><span class="ln"> 815</span>    <span class="hljs-comment">/// The shortest the daemon&#39;s idle-TTL check interval is made.</span>
<a id="L816"></a><span class="ln"> 816</span>    <span class="hljs-keyword">let</span> ttlCheckFloor <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">1.0</span>)
<a id="L817"></a><span class="ln"> 817</span>    <span class="hljs-comment">/// The longest the daemon&#39;s idle-TTL check interval is made.</span>
<a id="L818"></a><span class="ln"> 818</span>    <span class="hljs-keyword">let</span> ttlCheckCeiling <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">30.0</span>)
<a id="L819"></a><span class="ln"> 819</span>    <span class="hljs-comment">/// The idle-TTL check runs this many times per TTL (the interval is the TTL</span>
<a id="L820"></a><span class="ln"> 820</span>    <span class="hljs-comment">/// divided by this, clamped to `ttlCheckFloor`..`ttlCheckCeiling`), so a</span>
<a id="L821"></a><span class="ln"> 821</span>    <span class="hljs-comment">/// daemon exits close to its deadline however long the TTL is.</span>
<a id="L822"></a><span class="ln"> 822</span>    <span class="hljs-keyword">let</span> ttlChecksPerTtl <span class="hljs-symbol">=</span> <span class="hljs-number">4.0</span>
<a id="L823"></a><span class="ln"> 823</span>  
<a id="L824"></a><span class="ln"> 824</span>    <span class="hljs-comment">// -- Dashboard / UI --</span>
<a id="L825"></a><span class="ln"> 825</span>    <span class="hljs-keyword">let</span> dashboardPollInterval <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">100.0</span>)
<a id="L826"></a><span class="ln"> 826</span>    <span class="hljs-keyword">let</span> sseEventInterval <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">1.0</span>)
<a id="L827"></a><span class="ln"> 827</span>    <span class="hljs-comment">/// Server SSE heartbeat cadence: the stream loop patches a heartbeat signal at</span>
<a id="L828"></a><span class="ln"> 828</span>    <span class="hljs-comment">/// least this often (even on no-change ticks) so the client can prove liveness.</span>
<a id="L829"></a><span class="ln"> 829</span>    <span class="hljs-keyword">let</span> dashboardHeartbeat <span class="hljs-symbol">=</span> envOrDefault <span class="hljs-string">&quot;SAGEFS_DASHBOARD_HEARTBEAT_SECONDS&quot;</span> <span class="hljs-number">5.0</span>
<a id="L830"></a><span class="ln"> 830</span>    <span class="hljs-comment">/// Client staleness budget: if no heartbeat arrives within this window the live stream is LATE, which</span>
<a id="L831"></a><span class="ln"> 831</span>    <span class="hljs-comment">/// is a suspicion and not a verdict. The page then asks the daemon directly (`dashboardProbe`) before</span>
<a id="L832"></a><span class="ln"> 832</span>    <span class="hljs-comment">/// it says anything about whether the daemon is running.</span>
<a id="L833"></a><span class="ln"> 833</span>    <span class="hljs-keyword">let</span> dashboardStaleAfter <span class="hljs-symbol">=</span> envOrDefault <span class="hljs-string">&quot;SAGEFS_DASHBOARD_STALE_AFTER_SECONDS&quot;</span> <span class="hljs-number">15.0</span>
<a id="L834"></a><span class="ln"> 834</span>    <span class="hljs-comment">/// How long the dashboard page waits for the daemon to answer its own &quot;are you there&quot; request before</span>
<a id="L835"></a><span class="ln"> 835</span>    <span class="hljs-comment">/// that attempt counts as unanswered. A refused connection fails at once and needs no wait; this bounds</span>
<a id="L836"></a><span class="ln"> 836</span>    <span class="hljs-comment">/// the case where the daemon accepts the connection but is too busy to reply, which is slow, not gone.</span>
<a id="L837"></a><span class="ln"> 837</span>    <span class="hljs-keyword">let</span> dashboardProbe <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">3.0</span>)
<a id="L838"></a><span class="ln"> 838</span>    <span class="hljs-comment">/// How long the dashboard reuses the last three worker fetches (eval stats,</span>
<a id="L839"></a><span class="ln"> 839</span>    <span class="hljs-comment">/// hot reload state, warmup context) for a session before it fetches them</span>
<a id="L840"></a><span class="ln"> 840</span>    <span class="hljs-comment">/// again. They are the dominant per-push cost. The render guard still morphs</span>
<a id="L841"></a><span class="ln"> 841</span>    <span class="hljs-comment">/// any tick whose output differs, so a reused fetch cannot send stale HTML.</span>
<a id="L842"></a><span class="ln"> 842</span>    <span class="hljs-comment">/// No recorded reason for 2s.</span>
<a id="L843"></a><span class="ln"> 843</span>    <span class="hljs-keyword">let</span> dashboardWorkerDataTtl <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">2.0</span>)
<a id="L844"></a><span class="ln"> 844</span>    <span class="hljs-comment">/// How long the legacy JSON state stream (the deprecated TUI client) may be</span>
<a id="L845"></a><span class="ln"> 845</span>    <span class="hljs-comment">/// idle before it writes an SSE keepalive comment. No recorded reason for 15s.</span>
<a id="L846"></a><span class="ln"> 846</span>    <span class="hljs-keyword">let</span> legacyStateStreamKeepAlive <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">15.0</span>)
<a id="L847"></a><span class="ln"> 847</span>    <span class="hljs-comment">/// How long the legacy JSON state stream waits after the first state change</span>
<a id="L848"></a><span class="ln"> 848</span>    <span class="hljs-comment">/// so a burst of changes becomes one push. No recorded reason for 100ms.</span>
<a id="L849"></a><span class="ln"> 849</span>    <span class="hljs-keyword">let</span> legacyStateStreamCoalesce <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">100.0</span>)
<a id="L850"></a><span class="ln"> 850</span>  
<a id="L851"></a><span class="ln"> 851</span>    <span class="hljs-comment">// -- Daemon / Server --</span>
<a id="L852"></a><span class="ln"> 852</span>    <span class="hljs-comment">/// How long a command line client (`sagefs mcp`, the stdio bridge, `sagefs status`) waits for a daemon it just</span>
<a id="L853"></a><span class="ln"> 853</span>    <span class="hljs-comment">/// started to answer, before it says the daemon did not become ready. Was 30 probes of 500 ms written out in</span>
<a id="L854"></a><span class="ln"> 854</span>    <span class="hljs-comment">/// two places; a daemon start is a wait for the machine (4.8 s on the 4 core machine measured, against 0.6 s on</span>
<a id="L855"></a><span class="ln"> 855</span>    <span class="hljs-comment">/// a fast one), so it scales with the tier.</span>
<a id="L856"></a><span class="ln"> 856</span>    <span class="hljs-keyword">let</span> daemonStartWait <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">15.0</span>))
<a id="L857"></a><span class="ln"> 857</span>    <span class="hljs-keyword">let</span> workerEndpointFetch <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">500.0</span>))
<a id="L858"></a><span class="ln"> 858</span>    <span class="hljs-comment">/// How long the daemon waits for a worker&#39;s `/warmup-context` answer when the</span>
<a id="L859"></a><span class="ln"> 859</span>    <span class="hljs-comment">/// Elm loop asks for a session&#39;s warmup context. A worker that is up answers</span>
<a id="L860"></a><span class="ln"> 860</span>    <span class="hljs-comment">/// from memory, so a wait this long means it is wedged. No recorded reason</span>
<a id="L861"></a><span class="ln"> 861</span>    <span class="hljs-comment">/// for 5s.</span>
<a id="L862"></a><span class="ln"> 862</span>    <span class="hljs-keyword">let</span> workerWarmupContextFetch <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>))
<a id="L863"></a><span class="ln"> 863</span>    <span class="hljs-comment">/// How long a dashboard action waits for the session&#39;s output buffer to commit</span>
<a id="L864"></a><span class="ln"> 864</span>    <span class="hljs-comment">/// the output it just dispatched, so the action&#39;s reply does not race the SSE</span>
<a id="L865"></a><span class="ln"> 865</span>    <span class="hljs-comment">/// stream&#39;s previous snapshot. If it passes, the action returns anyway (both</span>
<a id="L866"></a><span class="ln"> 866</span>    <span class="hljs-comment">/// callers ignore the &quot;committed&quot; result). No recorded reason for 2s.</span>
<a id="L867"></a><span class="ln"> 867</span>    <span class="hljs-keyword">let</span> outputCommitWait <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">2.0</span>))
<a id="L868"></a><span class="ln"> 868</span>    <span class="hljs-comment">/// Daemon shutdown bounds. After Ctrl+C the watchdog forces the process out if</span>
<a id="L869"></a><span class="ln"> 869</span>    <span class="hljs-comment">/// graceful shutdown has not finished.</span>
<a id="L870"></a><span class="ln"> 870</span>    <span class="hljs-keyword">let</span> gracefulShutdownWatchdog <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>))
<a id="L871"></a><span class="ln"> 871</span>    <span class="hljs-comment">/// How long shutdown waits for the owner to write the final manifest to disk</span>
<a id="L872"></a><span class="ln"> 872</span>    <span class="hljs-comment">/// before it logs that the shutdown may not be recorded and carries on.</span>
<a id="L873"></a><span class="ln"> 873</span>    <span class="hljs-keyword">let</span> shutdownManifestCommit <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">10.0</span>))
<a id="L874"></a><span class="ln"> 874</span>    <span class="hljs-comment">/// How long shutdown waits for an in-flight test cycle timer callback to</span>
<a id="L875"></a><span class="ln"> 875</span>    <span class="hljs-comment">/// return before it logs that the callback may still be running.</span>
<a id="L876"></a><span class="ln"> 876</span>    <span class="hljs-keyword">let</span> testCycleTimerStop <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">3.0</span>))
<a id="L877"></a><span class="ln"> 877</span>    <span class="hljs-comment">/// How long shutdown waits for an in-flight periodic manifest save to return,</span>
<a id="L878"></a><span class="ln"> 878</span>    <span class="hljs-comment">/// so a late save cannot overwrite the shutdown manifest&#39;s stopped stamps.</span>
<a id="L879"></a><span class="ln"> 879</span>    <span class="hljs-keyword">let</span> cacheSaveTimerStop <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>))
<a id="L880"></a><span class="ln"> 880</span>    <span class="hljs-comment">/// How long the worker&#39;s dev reload SSE stream (the one browser tabs connect</span>
<a id="L881"></a><span class="ln"> 881</span>    <span class="hljs-comment">/// to for hot reload notifications) waits for an event before it writes a</span>
<a id="L882"></a><span class="ln"> 882</span>    <span class="hljs-comment">/// heartbeat comment and waits again. No recorded reason for 15s.</span>
<a id="L883"></a><span class="ln"> 883</span>    <span class="hljs-keyword">let</span> reloadStreamHeartbeat <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">15.0</span>)
<a id="L884"></a><span class="ln"> 884</span>    <span class="hljs-comment">/// How long disposing a worker&#39;s HTTP server waits for it to stop before it</span>
<a id="L885"></a><span class="ln"> 885</span>    <span class="hljs-comment">/// gives up. No recorded reason for 5s.</span>
<a id="L886"></a><span class="ln"> 886</span>    <span class="hljs-keyword">let</span> workerHttpServerStop <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>))
<a id="L887"></a><span class="ln"> 887</span>    <span class="hljs-comment">/// How long the daemon waits before listening again after a worker&#39;s reload</span>
<a id="L888"></a><span class="ln"> 888</span>    <span class="hljs-comment">/// stream closed on its own (WorkerReloadRelay). A worker that&#39;s gone by then</span>
<a id="L889"></a><span class="ln"> 889</span>    <span class="hljs-comment">/// has no URL in the snapshot and the relay just stops.</span>
<a id="L890"></a><span class="ln"> 890</span>    <span class="hljs-keyword">let</span> workerReloadRelayRetry <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">1.0</span>)
<a id="L891"></a><span class="ln"> 891</span>    <span class="hljs-keyword">let</span> scheduledGraceDelay <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">5.0</span>)
<a id="L892"></a><span class="ln"> 892</span>    <span class="hljs-comment">/// Pause after the MCP and dashboard host tasks are started, to let them bind</span>
<a id="L893"></a><span class="ln"> 893</span>    <span class="hljs-comment">/// their ports before the daemon checks that neither has already failed.</span>
<a id="L894"></a><span class="ln"> 894</span>    <span class="hljs-keyword">let</span> startupDelay <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">200.0</span>))
<a id="L895"></a><span class="ln"> 895</span>    <span class="hljs-comment">/// How often the file log sink flushes to disk, so a crash loses seconds of</span>
<a id="L896"></a><span class="ln"> 896</span>    <span class="hljs-comment">/// log, not minutes. No recorded reason for 2s.</span>
<a id="L897"></a><span class="ln"> 897</span>    <span class="hljs-keyword">let</span> logFlushInterval <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">2.0</span>)
<a id="L898"></a><span class="ln"> 898</span>    <span class="hljs-comment">/// How often the `mcp-stdio` bridge asks whether the daemon it just started is</span>
<a id="L899"></a><span class="ln"> 899</span>    <span class="hljs-comment">/// up yet. A poll: there is nothing to wait on until the daemon listens.</span>
<a id="L900"></a><span class="ln"> 900</span>    <span class="hljs-keyword">let</span> stdioBridgeProbeInterval <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">500.0</span>)
<a id="L901"></a><span class="ln"> 901</span>    <span class="hljs-comment">/// How long a stdio bridge whose daemon went away keeps probing for it to come back before it starts one</span>
<a id="L902"></a><span class="ln"> 902</span>    <span class="hljs-comment">/// itself. An upgrade stops the daemon, installs the new tool and starts the daemon again, which takes</span>
<a id="L903"></a><span class="ln"> 903</span>    <span class="hljs-comment">/// seconds, and a bridge that starts its own daemon in that gap leaves two. A minute covers a slow install;</span>
<a id="L904"></a><span class="ln"> 904</span>    <span class="hljs-comment">/// a person who ran `sagefs stop` and left gets a daemon again after it.</span>
<a id="L905"></a><span class="ln"> 905</span>    <span class="hljs-keyword">let</span> stdioBridgeReconnectWait <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">60.0</span>))
<a id="L906"></a><span class="ln"> 906</span>    <span class="hljs-comment">/// The most messages a stdio bridge holds while it waits for the daemon (a cold start, an outage, or the</span>
<a id="L907"></a><span class="ln"> 907</span>    <span class="hljs-comment">/// re-handshake after one). A client sends a handful: the handshake, a notification, a tool list, the call it</span>
<a id="L908"></a><span class="ln"> 908</span>    <span class="hljs-comment">/// was in the middle of. A thousand is far beyond that and still small, and a message past it is answered with</span>
<a id="L909"></a><span class="ln"> 909</span>    <span class="hljs-comment">/// an error that says the queue was full instead of growing without bound behind a daemon that never returns.</span>
<a id="L910"></a><span class="ln"> 910</span>    <span class="hljs-keyword">let</span> stdioBridgeQueueCap <span class="hljs-symbol">=</span> <span class="hljs-number">1000</span>
<a id="L911"></a><span class="ln"> 911</span>    <span class="hljs-comment">/// How long a Jupyter kernel socket receive (shell, and the heartbeat echo)</span>
<a id="L912"></a><span class="ln"> 912</span>    <span class="hljs-comment">/// blocks before it rechecks for cancellation. A poll; it bounds how long</span>
<a id="L913"></a><span class="ln"> 913</span>    <span class="hljs-comment">/// kernel shutdown can wait on a quiet socket.</span>
<a id="L914"></a><span class="ln"> 914</span>    <span class="hljs-keyword">let</span> jupyterReceivePoll <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">100.0</span>)
<a id="L915"></a><span class="ln"> 915</span>    <span class="hljs-comment">/// How long the Jupyter kernel waits for a session it just created to</span>
<a id="L916"></a><span class="ln"> 916</span>    <span class="hljs-comment">/// finish warming up, before it retries the eval that was refused.</span>
<a id="L917"></a><span class="ln"> 917</span>    <span class="hljs-comment">///</span>
<a id="L918"></a><span class="ln"> 918</span>    <span class="hljs-comment">/// A session that has just been created is NOT ready: the worker starts,</span>
<a id="L919"></a><span class="ln"> 919</span>    <span class="hljs-comment">/// loads the project&#39;s assemblies, and only then says `Ready`. An eval</span>
<a id="L920"></a><span class="ln"> 920</span>    <span class="hljs-comment">/// sent into a warming-up session is refused by the daemon, so the kernel</span>
<a id="L921"></a><span class="ln"> 921</span>    <span class="hljs-comment">/// has to wait or the first evaluation of a fresh session can never</span>
<a id="L922"></a><span class="ln"> 922</span>    <span class="hljs-comment">/// succeed. The budget is the cold-build one a session&#39;s own warmup gets</span>
<a id="L923"></a><span class="ln"> 923</span>    <span class="hljs-comment">/// (a test project can take minutes to restore and compile), so this is</span>
<a id="L924"></a><span class="ln"> 924</span>    <span class="hljs-comment">/// generous on purpose — a kernel that gives up early reports that it</span>
<a id="L925"></a><span class="ln"> 925</span>    <span class="hljs-comment">/// gave up, which is honest, but it must not give up on a session that</span>
<a id="L926"></a><span class="ln"> 926</span>    <span class="hljs-comment">/// was merely slow.</span>
<a id="L927"></a><span class="ln"> 927</span>    <span class="hljs-keyword">let</span> jupyterSessionWarmup <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">600.0</span>))
<a id="L928"></a><span class="ln"> 928</span>    <span class="hljs-comment">/// How often the Jupyter kernel asks the daemon whether the session it just</span>
<a id="L929"></a><span class="ln"> 929</span>    <span class="hljs-comment">/// created is ready yet. A poll: there is nothing to wait on except the</span>
<a id="L930"></a><span class="ln"> 930</span>    <span class="hljs-comment">/// daemon&#39;s own answer, so this is how often it asks.</span>
<a id="L931"></a><span class="ln"> 931</span>    <span class="hljs-keyword">let</span> jupyterSessionWaitPoll <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">500.0</span>)
<a id="L932"></a><span class="ln"> 932</span>    <span class="hljs-comment">/// How often a running eval&#39;s heartbeat event (carrying elapsed time) is</span>
<a id="L933"></a><span class="ln"> 933</span>    <span class="hljs-comment">/// broadcast. It runs on its own thread so it keeps ticking when the eval is</span>
<a id="L934"></a><span class="ln"> 934</span>    <span class="hljs-comment">/// slow. No recorded reason for 500ms.</span>
<a id="L935"></a><span class="ln"> 935</span>    <span class="hljs-keyword">let</span> evalHeartbeatInterval <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">500.0</span>)
<a id="L936"></a><span class="ln"> 936</span>    <span class="hljs-keyword">let</span> workerShutdownDelay <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">2.0</span>)
<a id="L937"></a><span class="ln"> 937</span>    <span class="hljs-comment">/// Defense-in-depth bound on a `StopSession` mailbox round-trip</span>
<a id="L938"></a><span class="ln"> 938</span>    <span class="hljs-comment">/// (`DaemonMode.createSessionOps.StopSession`). `stopWorker` itself is</span>
<a id="L939"></a><span class="ln"> 939</span>    <span class="hljs-comment">/// already bounded (workerShutdownDelay + a WaitForExit + a Kill</span>
<a id="L940"></a><span class="ln"> 940</span>    <span class="hljs-comment">/// fallback), and the SessionManager mailbox loop is supervised</span>
<a id="L941"></a><span class="ln"> 941</span>    <span class="hljs-comment">/// (`superviseStep`/`supervise` in SessionManager.fs) so an unhandled</span>
<a id="L942"></a><span class="ln"> 942</span>    <span class="hljs-comment">/// exception replies with an error instead of dropping the caller. This</span>
<a id="L943"></a><span class="ln"> 943</span>    <span class="hljs-comment">/// timeout is the last line: if the reply STILL never arrives — a future</span>
<a id="L944"></a><span class="ln"> 944</span>    <span class="hljs-comment">/// regression, not a known path today — `stop_session` fails with a</span>
<a id="L945"></a><span class="ln"> 945</span>    <span class="hljs-comment">/// stated, actionable error at 20s instead of hanging until the MCP</span>
<a id="L946"></a><span class="ln"> 946</span>    <span class="hljs-comment">/// client&#39;s own external timeout (300s in the three fcs-onboarding-trial</span>
<a id="L947"></a><span class="ln"> 947</span>    <span class="hljs-comment">/// reports, 2026-09-22) makes the caller guess why. &quot;A stop always</span>
<a id="L948"></a><span class="ln"> 948</span>    <span class="hljs-comment">/// completes&quot; is an invariant this bound exists to guarantee even if</span>
<a id="L949"></a><span class="ln"> 949</span>    <span class="hljs-comment">/// everything upstream of it were somehow wrong.</span>
<a id="L950"></a><span class="ln"> 950</span>    <span class="hljs-keyword">let</span> stopSessionMailboxTimeout <span class="hljs-symbol">=</span> envOrDefaultMachine <span class="hljs-string">&quot;SAGEFS_STOP_SESSION_TIMEOUT_SECONDS&quot;</span> <span class="hljs-number">20.0</span>
<a id="L951"></a><span class="ln"> 951</span>    <span class="hljs-comment">/// How long one command may hold the session manager&#39;s loop before the</span>
<a id="L952"></a><span class="ln"> 952</span>    <span class="hljs-comment">/// supervisor calls it wedged. Above the slowest honest handler (a parallel</span>
<a id="L953"></a><span class="ln"> 953</span>    <span class="hljs-comment">/// stop of every session waits seconds) and below `stopSessionMailboxTimeout`</span>
<a id="L954"></a><span class="ln"> 954</span>    <span class="hljs-comment">/// doubled, so a wedge is named before callers give up on it.</span>
<a id="L955"></a><span class="ln"> 955</span>    <span class="hljs-keyword">let</span> supervisorWedgeAfter <span class="hljs-symbol">=</span> envOrDefaultMachine <span class="hljs-string">&quot;SAGEFS_SUPERVISOR_WEDGE_SECONDS&quot;</span> <span class="hljs-number">30.0</span>
<a id="L956"></a><span class="ln"> 956</span>    <span class="hljs-comment">/// How often the supervisor&#39;s watchdog thread looks at the loop.</span>
<a id="L957"></a><span class="ln"> 957</span>    <span class="hljs-keyword">let</span> supervisorCheckInterval <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">2.0</span>)
<a id="L958"></a><span class="ln"> 958</span>    <span class="hljs-comment">/// The idle TTL a daemon gets when it starts inside another checkout with no</span>
<a id="L959"></a><span class="ln"> 959</span>    <span class="hljs-comment">/// explicit owner and no explicit TTL, so it cannot run forever unowned (the</span>
<a id="L960"></a><span class="ln"> 960</span>    <span class="hljs-comment">/// leaked worktree-agent daemons). No recorded reason for 30 minutes.</span>
<a id="L961"></a><span class="ln"> 961</span>    <span class="hljs-keyword">let</span> nestedCheckoutDaemonTtl <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">30.0</span>)
<a id="L962"></a><span class="ln"> 962</span>  
<a id="L963"></a><span class="ln"> 963</span>    <span class="hljs-comment">// -- Persistence --</span>
<a id="L964"></a><span class="ln"> 964</span>    <span class="hljs-comment">/// Cadence of the daemon&#39;s periodic manifest save (`periodicManifestSave`,</span>
<a id="L965"></a><span class="ln"> 965</span>    <span class="hljs-comment">/// `DaemonMode.fs` — `cacheSaveTimer`): both the timer&#39;s initial due time</span>
<a id="L966"></a><span class="ln"> 966</span>    <span class="hljs-comment">/// and every reschedule use this value. Default stays 60s in production;</span>
<a id="L967"></a><span class="ln"> 967</span>    <span class="hljs-comment">/// tests that need the crash/resume durability boundary to arrive sooner</span>
<a id="L968"></a><span class="ln"> 968</span>    <span class="hljs-comment">/// (rather than waiting on a fixed 60s wall-clock tick) can shrink it via</span>
<a id="L969"></a><span class="ln"> 969</span>    <span class="hljs-comment">/// the env var. Env-overridable.</span>
<a id="L970"></a><span class="ln"> 970</span>    <span class="hljs-keyword">let</span> manifestSaveInterval <span class="hljs-symbol">=</span> envOrDefault <span class="hljs-string">&quot;SAGEFS_MANIFEST_SAVE_INTERVAL_SECONDS&quot;</span> <span class="hljs-number">60.0</span>
<a id="L971"></a><span class="ln"> 971</span>  
<a id="L972"></a><span class="ln"> 972</span>    <span class="hljs-comment">// -- Session Lifecycle --</span>
<a id="L973"></a><span class="ln"> 973</span>    <span class="hljs-keyword">let</span> sessionDispose <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">10.0</span>))
<a id="L974"></a><span class="ln"> 974</span>    <span class="hljs-comment">/// How long a Ready session can go untouched before the dashboard calls it</span>
<a id="L975"></a><span class="ln"> 975</span>    <span class="hljs-comment">/// idle instead of running. Only Ready is time-gated this way — Evaluating</span>
<a id="L976"></a><span class="ln"> 976</span>    <span class="hljs-comment">/// and Building are never idle regardless of age (see SessionDisplay.displayStatus).</span>
<a id="L977"></a><span class="ln"> 977</span>    <span class="hljs-comment">/// Env-overridable so an integration test can prove the boundary without</span>
<a id="L978"></a><span class="ln"> 978</span>    <span class="hljs-comment">/// waiting ten real minutes for it.</span>
<a id="L979"></a><span class="ln"> 979</span>    <span class="hljs-keyword">let</span> idleSessionThreshold <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(<span class="hljs-number">10.0</span>)
<a id="L980"></a><span class="ln"> 980</span>    <span class="hljs-comment">/// How long the connection that made an agent&#39;s session has to be gone, AND how long the session has to be idle, before</span>
<a id="L981"></a><span class="ln"> 981</span>    <span class="hljs-comment">/// the daemon stops it (`SessionReaper`). Both have to reach it. A session with no owner record, made from the dashboard,</span>
<a id="L982"></a><span class="ln"> 982</span>    <span class="hljs-comment">/// the CLI or an editor, is never stopped this way. Counted from no earlier than the daemon&#39;s own start, so a restart</span>
<a id="L983"></a><span class="ln"> 983</span>    <span class="hljs-comment">/// delays a stop and never brings one forward. Twelve hours is a night: an agent that comes back the next morning finds</span>
<a id="L984"></a><span class="ln"> 984</span>    <span class="hljs-comment">/// its session. Zero turns the reaper off.</span>
<a id="L985"></a><span class="ln"> 985</span>    <span class="hljs-keyword">let</span> abandonedSessionBound <span class="hljs-symbol">=</span> envOrDefaultHoursOrOff <span class="hljs-string">&quot;SAGEFS_ABANDONED_SESSION_HOURS&quot;</span> <span class="hljs-number">12.0</span>
<a id="L986"></a><span class="ln"> 986</span>    <span class="hljs-comment">/// Maximum time to poll a worker waiting for Ready status after spawn/restart.</span>
<a id="L987"></a><span class="ln"> 987</span>    <span class="hljs-comment">/// If exceeded, the session is faulted to prevent infinite WarmingUp states.</span>
<a id="L988"></a><span class="ln"> 988</span>    <span class="hljs-keyword">let</span> warmupReadyPollMax <span class="hljs-symbol">=</span> envOrDefaultMachine <span class="hljs-string">&quot;SAGEFS_WARMUP_READY_POLL_SECONDS&quot;</span> <span class="hljs-number">120.0</span>
<a id="L989"></a><span class="ln"> 989</span>  
<a id="L990"></a><span class="ln"> 990</span>    <span class="hljs-comment">// -- Waiting for a worker&#39;s test proxy (WorkerProxyWait) --</span>
<a id="L991"></a><span class="ln"> 991</span>    <span class="hljs-comment">/// The ceiling on how long a live-testing run waits for a worker to register</span>
<a id="L992"></a><span class="ln"> 992</span>    <span class="hljs-comment">/// its test proxy before it dispatches with none (every test then reports</span>
<a id="L993"></a><span class="ln"> 993</span>    <span class="hljs-comment">/// NotRun). Generous on purpose: the wait is only paid when the worker is</span>
<a id="L994"></a><span class="ln"> 994</span>    <span class="hljs-comment">/// absent, and cutting it short strands a real run: an earlier 750ms</span>
<a id="L995"></a><span class="ln"> 995</span>    <span class="hljs-comment">/// schedule failed every run under the load of the integration tier.</span>
<a id="L996"></a><span class="ln"> 996</span>    <span class="hljs-keyword">let</span> workerProxyRegister <span class="hljs-symbol">=</span> forMachine (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">15.0</span>))
<a id="L997"></a><span class="ln"> 997</span>    <span class="hljs-comment">/// The first delay of that wait. Small, so a worker that is already up is</span>
<a id="L998"></a><span class="ln"> 998</span>    <span class="hljs-comment">/// picked up at once; later delays double up to `workerProxyRegister`.</span>
<a id="L999"></a><span class="ln"> 999</span>    <span class="hljs-keyword">let</span> workerProxyFirstDelay <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(<span class="hljs-number">50.0</span>)
<a id="L1000"></a><span class="ln">1000</span>  
<a id="L1001"></a><span class="ln">1001</span>    <span class="hljs-comment">// -- No time --</span>
<a id="L1002"></a><span class="ln">1002</span>    <span class="hljs-comment">/// The elapsed time of work that did not run: an empty summary, a</span>
<a id="L1003"></a><span class="ln">1003</span>    <span class="hljs-comment">/// placeholder result, a failure that was never timed. Not a bound; nothing</span>
<a id="L1004"></a><span class="ln">1004</span>    <span class="hljs-comment">/// waits on it.</span>
<a id="L1005"></a><span class="ln">1005</span>    <span class="hljs-keyword">let</span> notRun <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span>
<a id="L1006"></a><span class="ln">1006</span>  
<a id="L1007"></a><span class="ln">1007</span>    <span class="hljs-comment">// -- Test harness / integration --</span>
<a id="L1008"></a><span class="ln">1008</span>    <span class="hljs-comment">/// Deadline for a spawned test daemon to reach a readable Ready state.</span>
<a id="L1009"></a><span class="ln">1009</span>    <span class="hljs-comment">/// Replaces the bare 120_000ms literals in the daemon integration tests.</span>
<a id="L1010"></a><span class="ln">1010</span>    <span class="hljs-keyword">let</span> integrationDaemonReady <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">120.0</span>)
<a id="L1011"></a><span class="ln">1011</span>    <span class="hljs-comment">/// Deadline for a killed worker to be restarted on a new pid in the</span>
<a id="L1012"></a><span class="ln">1012</span>    <span class="hljs-comment">/// crash/restart integration smoke. Replaces the bare 60_000L literal.</span>
<a id="L1013"></a><span class="ln">1013</span>    <span class="hljs-keyword">let</span> integrationWorkerRestart <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">60.0</span>)
<a id="L1014"></a><span class="ln">1014</span>    <span class="hljs-comment">/// Warmup deadline for a browser-journey dashboard session (cold Chromium +</span>
<a id="L1015"></a><span class="ln">1015</span>    <span class="hljs-comment">/// Release sample). Replaces the 300.0s literals in DashboardBrowserRunner.</span>
<a id="L1016"></a><span class="ln">1016</span>    <span class="hljs-keyword">let</span> browserJourneyWarmup <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">300.0</span>)
<a id="L1017"></a><span class="ln">1017</span>    <span class="hljs-comment">/// Build deadline for the web-app hot-reload verification sample.</span>
<a id="L1018"></a><span class="ln">1018</span>    <span class="hljs-comment">/// Replaces the 180000ms literal.</span>
<a id="L1019"></a><span class="ln">1019</span>    <span class="hljs-keyword">let</span> webAppHotReloadBuild <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">180.0</span>)
<a id="L1020"></a><span class="ln">1020</span>    <span class="hljs-comment">/// Deadline for the hot-reload web-app sample to bind its port and report</span>
<a id="L1021"></a><span class="ln">1021</span>    <span class="hljs-comment">/// ready. Replaces the 120.0s literal.</span>
<a id="L1022"></a><span class="ln">1022</span>    <span class="hljs-keyword">let</span> webAppPortReady <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span>(<span class="hljs-number">120.0</span>)
<a id="L1023"></a><span class="ln">1023</span>  
<a id="L1024"></a><span class="ln">1024</span>  <span class="hljs-comment">/// How long SageFs keeps the local data it writes under its data dir, and how</span>
<a id="L1025"></a><span class="ln">1025</span>  <span class="hljs-comment">/// much of it. Read once at startup; every value has an env var so a user (or</span>
<a id="L1026"></a><span class="ln">1026</span>  <span class="hljs-comment">/// a test) can change it without a rebuild. `LocalDataRetention` holds the</span>
<a id="L1027"></a><span class="ln">1027</span>  <span class="hljs-comment">/// decisions that use these.</span>
<a id="L1028"></a><span class="ln">1028</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L1029"></a><span class="ln">1029</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DataRetention</span> <span class="hljs-symbol">=</span>
<a id="L1030"></a><span class="ln">1030</span>  
<a id="L1031"></a><span class="ln">1031</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> envOrDefaultInt (varName<span class="hljs-symbol">:</span> string) (defaultValue<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L1032"></a><span class="ln">1032</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">SettingsInForce</span>.read varName <span class="hljs-keyword">with</span>
<a id="L1033"></a><span class="ln">1033</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> defaultValue
<a id="L1034"></a><span class="ln">1034</span>      <span class="hljs-symbol">|</span> value <span class="hljs-symbol">-&gt;</span>
<a id="L1035"></a><span class="ln">1035</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span>(value) <span class="hljs-keyword">with</span>
<a id="L1036"></a><span class="ln">1036</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-keyword">when</span> v <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> v
<a id="L1037"></a><span class="ln">1037</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> defaultValue
<a id="L1038"></a><span class="ln">1038</span>  
<a id="L1039"></a><span class="ln">1039</span>    <span class="hljs-comment">/// A grace period in days, from the text of an environment variable. Zero is an answer (no grace: what it holds back is</span>
<a id="L1040"></a><span class="ln">1040</span>    <span class="hljs-comment">/// released the moment it qualifies), so unlike every other age here it is accepted. Nothing set, text that is not a</span>
<a id="L1041"></a><span class="ln">1041</span>    <span class="hljs-comment">/// number, a negative number and one longer than `settingAgeLongestDays` all give `defaultDays`.</span>
<a id="L1042"></a><span class="ln">1042</span>    <span class="hljs-keyword">let</span> graceDaysOf (raw<span class="hljs-symbol">:</span> string) (defaultDays<span class="hljs-symbol">:</span> float) <span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">=</span>
<a id="L1043"></a><span class="ln">1043</span>      <span class="hljs-keyword">match</span> raw <span class="hljs-keyword">with</span>
<a id="L1044"></a><span class="ln">1044</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span>
<a id="L1045"></a><span class="ln">1045</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromDays</span> defaultDays
<a id="L1046"></a><span class="ln">1046</span>      <span class="hljs-symbol">|</span> value <span class="hljs-symbol">-&gt;</span>
<a id="L1047"></a><span class="ln">1047</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Double</span>.<span class="hljs-title">TryParse</span>(value, <span class="hljs-title">Globalization</span>.<span class="hljs-title">NumberStyles</span>.<span class="hljs-title">Float</span>, <span class="hljs-title">Globalization</span>.<span class="hljs-title">CultureInfo</span>.<span class="hljs-title">InvariantCulture</span>) <span class="hljs-keyword">with</span>
<a id="L1048"></a><span class="ln">1048</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, days <span class="hljs-keyword">when</span> <span class="hljs-title">Double</span>.<span class="hljs-title">IsFinite</span> days <span class="hljs-symbol">&amp;&amp;</span> days <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">0.0</span> <span class="hljs-symbol">&amp;&amp;</span> days <span class="hljs-symbol">&lt;=</span> <span class="hljs-title">Timeouts</span>.settingAgeLongestDays <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromDays</span> days
<a id="L1049"></a><span class="ln">1049</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromDays</span> defaultDays
<a id="L1050"></a><span class="ln">1050</span>  
<a id="L1051"></a><span class="ln">1051</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> envOrDefaultDays (varName<span class="hljs-symbol">:</span> string) (defaultDays<span class="hljs-symbol">:</span> float) <span class="hljs-symbol">=</span>
<a id="L1052"></a><span class="ln">1052</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">SettingsInForce</span>.read varName <span class="hljs-keyword">with</span>
<a id="L1053"></a><span class="ln">1053</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromDays</span>(defaultDays)
<a id="L1054"></a><span class="ln">1054</span>      <span class="hljs-symbol">|</span> value <span class="hljs-symbol">-&gt;</span>
<a id="L1055"></a><span class="ln">1055</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Double</span>.<span class="hljs-title">TryParse</span>(value) <span class="hljs-keyword">with</span>
<a id="L1056"></a><span class="ln">1056</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-keyword">when</span> v <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0.0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromDays</span>(v)
<a id="L1057"></a><span class="ln">1057</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromDays</span>(defaultDays)
<a id="L1058"></a><span class="ln">1058</span>  
<a id="L1059"></a><span class="ln">1059</span>    <span class="hljs-keyword">let</span> frictionMaxAgeEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_FRICTION_MAX_AGE_DAYS&quot;</span>
<a id="L1060"></a><span class="ln">1060</span>    <span class="hljs-keyword">let</span> frictionMaxRowsEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_FRICTION_MAX_ROWS&quot;</span>
<a id="L1061"></a><span class="ln">1061</span>    <span class="hljs-keyword">let</span> frictionMaxAggregateVersionsEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_FRICTION_MAX_AGGREGATE_VERSIONS&quot;</span>
<a id="L1062"></a><span class="ln">1062</span>    <span class="hljs-keyword">let</span> cohortLedgerRetentionEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_COHORT_LEDGER_RETENTION_DAYS&quot;</span>
<a id="L1063"></a><span class="ln">1063</span>    <span class="hljs-keyword">let</span> pruneIntervalEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_DATA_PRUNE_INTERVAL_MINUTES&quot;</span>
<a id="L1064"></a><span class="ln">1064</span>  
<a id="L1065"></a><span class="ln">1065</span>    <span class="hljs-comment">/// Friction rows older than this are rolled into the per-version aggregate</span>
<a id="L1066"></a><span class="ln">1066</span>    <span class="hljs-comment">/// and deleted.</span>
<a id="L1067"></a><span class="ln">1067</span>    <span class="hljs-keyword">let</span> frictionMaxAge <span class="hljs-symbol">=</span> envOrDefaultDays frictionMaxAgeEnvVar <span class="hljs-number">30.0</span>
<a id="L1068"></a><span class="ln">1068</span>    <span class="hljs-comment">/// Raw friction rows kept per table. The newest win.</span>
<a id="L1069"></a><span class="ln">1069</span>    <span class="hljs-keyword">let</span> frictionMaxRows <span class="hljs-symbol">=</span> envOrDefaultInt frictionMaxRowsEnvVar <span class="hljs-number">5_000</span>
<a id="L1070"></a><span class="ln">1070</span>    <span class="hljs-comment">/// How many SageFs versions keep their small aggregate (a count per kind).</span>
<a id="L1071"></a><span class="ln">1071</span>    <span class="hljs-keyword">let</span> frictionMaxAggregateVersions <span class="hljs-symbol">=</span> envOrDefaultInt frictionMaxAggregateVersionsEnvVar <span class="hljs-number">20</span>
<a id="L1072"></a><span class="ln">1072</span>    <span class="hljs-comment">/// A finished cohort&#39;s ledger rows are cleared once its last entry is older</span>
<a id="L1073"></a><span class="ln">1073</span>    <span class="hljs-comment">/// than this. An active cohort is never touched.</span>
<a id="L1074"></a><span class="ln">1074</span>    <span class="hljs-keyword">let</span> cohortLedgerRetention <span class="hljs-symbol">=</span> envOrDefaultDays cohortLedgerRetentionEnvVar <span class="hljs-number">7.0</span>
<a id="L1075"></a><span class="ln">1075</span>    <span class="hljs-comment">/// How often a running daemon prunes friction again (it also prunes on start).</span>
<a id="L1076"></a><span class="ln">1076</span>    <span class="hljs-keyword">let</span> pruneInterval <span class="hljs-symbol">=</span>
<a id="L1077"></a><span class="ln">1077</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">SettingsInForce</span>.read pruneIntervalEnvVar <span class="hljs-keyword">with</span>
<a id="L1078"></a><span class="ln">1078</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromHours</span>(<span class="hljs-number">1.0</span>)
<a id="L1079"></a><span class="ln">1079</span>      <span class="hljs-symbol">|</span> value <span class="hljs-symbol">-&gt;</span>
<a id="L1080"></a><span class="ln">1080</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Double</span>.<span class="hljs-title">TryParse</span>(value) <span class="hljs-keyword">with</span>
<a id="L1081"></a><span class="ln">1081</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, v <span class="hljs-keyword">when</span> v <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0.0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMinutes</span>(v)
<a id="L1082"></a><span class="ln">1082</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromHours</span>(<span class="hljs-number">1.0</span>)
<a id="L1083"></a><span class="ln">1083</span>  
<a id="L1084"></a><span class="ln">1084</span>    <span class="hljs-comment">// -- Workspace hygiene: how long what nobody owns is kept --</span>
<a id="L1085"></a><span class="ln">1085</span>  
<a id="L1086"></a><span class="ln">1086</span>    <span class="hljs-keyword">let</span> hostCacheMaxAgeEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_HOST_CACHE_MAX_AGE_DAYS&quot;</span>
<a id="L1087"></a><span class="ln">1087</span>    <span class="hljs-keyword">let</span> gateCheckoutRetentionEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_GATE_RETENTION_DAYS&quot;</span>
<a id="L1088"></a><span class="ln">1088</span>    <span class="hljs-keyword">let</span> tempRunMaxAgeEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_TEMP_RUN_MAX_AGE_DAYS&quot;</span>
<a id="L1089"></a><span class="ln">1089</span>    <span class="hljs-keyword">let</span> workerLogMaxAgeEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_WORKER_LOG_MAX_AGE_DAYS&quot;</span>
<a id="L1090"></a><span class="ln">1090</span>    <span class="hljs-keyword">let</span> finishedWorktreeGraceEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_FINISHED_WORKTREE_GRACE_DAYS&quot;</span>
<a id="L1091"></a><span class="ln">1091</span>    <span class="hljs-keyword">let</span> gatePassRecordsKeptEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_GATE_PASS_RECORDS_KEPT&quot;</span>
<a id="L1092"></a><span class="ln">1092</span>    <span class="hljs-keyword">let</span> gateLogsKeptEnvVar <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;SAGEFS_GATE_LOGS_KEPT&quot;</span>
<a id="L1093"></a><span class="ln">1093</span>  
<a id="L1094"></a><span class="ln">1094</span>    <span class="hljs-comment">/// A built FSI host that no session has used for this long is pruned by the daemon&#39;s housekeeping. A host</span>
<a id="L1095"></a><span class="ln">1095</span>    <span class="hljs-comment">/// rebuilds in a few minutes, so a month of disuse says that SDK and source combination is gone from daily</span>
<a id="L1096"></a><span class="ln">1096</span>    <span class="hljs-comment">/// use, and 3 GB of 55 hosts is what no pruning cost one machine.</span>
<a id="L1097"></a><span class="ln">1097</span>    <span class="hljs-keyword">let</span> hostCacheMaxAge <span class="hljs-symbol">=</span> envOrDefaultDays hostCacheMaxAgeEnvVar <span class="hljs-number">30.0</span>
<a id="L1098"></a><span class="ln">1098</span>    <span class="hljs-comment">/// A gate checkout or tier clone whose invoking repo is still there is kept this long after its last gate,</span>
<a id="L1099"></a><span class="ln">1099</span>    <span class="hljs-comment">/// so the next gate on the same repo stays warm. Past it the checkout is recreated in a few minutes.</span>
<a id="L1100"></a><span class="ln">1100</span>    <span class="hljs-keyword">let</span> gateCheckoutRetention <span class="hljs-symbol">=</span> envOrDefaultDays gateCheckoutRetentionEnvVar <span class="hljs-number">14.0</span>
<a id="L1101"></a><span class="ln">1101</span>    <span class="hljs-comment">/// A test runner&#39;s temp data dir (and any other `sagefs-*` temp entry nobody records an owner for) is</span>
<a id="L1102"></a><span class="ln">1102</span>    <span class="hljs-comment">/// reclaimable this long after it was last touched. A run takes minutes; two days leaves room for a</span>
<a id="L1103"></a><span class="ln">1103</span>    <span class="hljs-comment">/// debugging session that wants the leftovers of the run that just failed.</span>
<a id="L1104"></a><span class="ln">1104</span>    <span class="hljs-keyword">let</span> tempRunMaxAge <span class="hljs-symbol">=</span> envOrDefaultDays tempRunMaxAgeEnvVar <span class="hljs-number">2.0</span>
<a id="L1105"></a><span class="ln">1105</span>    <span class="hljs-comment">/// A worker&#39;s log is kept this long after its last write. Logs are what a person reads after a crash, and</span>
<a id="L1106"></a><span class="ln">1106</span>    <span class="hljs-comment">/// a crash is looked at within days.</span>
<a id="L1107"></a><span class="ln">1107</span>    <span class="hljs-keyword">let</span> workerLogMaxAge <span class="hljs-symbol">=</span> envOrDefaultDays workerLogMaxAgeEnvVar <span class="hljs-number">14.0</span>
<a id="L1108"></a><span class="ln">1108</span>    <span class="hljs-comment">/// A merged agent worktree is kept this long after it was last in use, because the agent that made it may be resumed:</span>
<a id="L1109"></a><span class="ln">1109</span>    <span class="hljs-comment">/// the release gate often finds a flake in what an agent wrote, and a resume needs the worktree it was in. A day covers a</span>
<a id="L1110"></a><span class="ln">1110</span>    <span class="hljs-comment">/// merge, a gate run and the fix that follows. 0 means no grace. Work that is not merged is never removed, whatever this says.</span>
<a id="L1111"></a><span class="ln">1111</span>    <span class="hljs-keyword">let</span> finishedWorktreeGrace <span class="hljs-symbol">=</span> graceDaysOf (<span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> finishedWorktreeGraceEnvVar) <span class="hljs-number">1.0</span>
<a id="L1112"></a><span class="ln">1112</span>    <span class="hljs-comment">/// How many of the local gate&#39;s pass records are kept, newest first. A record holds a commit&#39;s release bundle</span>
<a id="L1113"></a><span class="ln">1113</span>    <span class="hljs-comment">/// (about 270 MB each), and the pre-push hook only ever looks up the commit being pushed, so ten covers a day</span>
<a id="L1114"></a><span class="ln">1114</span>    <span class="hljs-comment">/// of shipping; 75 of them were 20 GB.</span>
<a id="L1115"></a><span class="ln">1115</span>    <span class="hljs-keyword">let</span> gatePassRecordsKept <span class="hljs-symbol">=</span> envOrDefaultInt gatePassRecordsKeptEnvVar <span class="hljs-number">10</span>
<a id="L1116"></a><span class="ln">1116</span>    <span class="hljs-comment">/// How many of the gate&#39;s logs are kept, newest first. They are what a person reads after a red gate, and a</span>
<a id="L1117"></a><span class="ln">1117</span>    <span class="hljs-comment">/// red gate is read within the hour; twenty is a few days of runs.</span>
<a id="L1118"></a><span class="ln">1118</span>    <span class="hljs-keyword">let</span> gateLogsKept <span class="hljs-symbol">=</span> envOrDefaultInt gateLogsKeptEnvVar <span class="hljs-number">20</span>
<a id="L1119"></a><span class="ln">1119</span>    <span class="hljs-comment">/// A salvage ref (uncommitted files the sweep saved from a worktree) whose worktree is gone is kept this long when the base</span>
<a id="L1120"></a><span class="ln">1120</span>    <span class="hljs-comment">/// branch does not have everything on it, so somebody who comes back for the work finds it. It is held in the repository&#39;s</span>
<a id="L1121"></a><span class="ln">1121</span>    <span class="hljs-comment">/// object store, possibly with a `.env` in it, so it does not stay for ever. A month covers a holiday.</span>
<a id="L1122"></a><span class="ln">1122</span>    <span class="hljs-keyword">let</span> salvageRetention <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromDays</span> <span class="hljs-number">30.</span>
<a id="L1123"></a><span class="ln">1123</span>  
</pre></body></html>