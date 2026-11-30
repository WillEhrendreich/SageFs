<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/DaemonOwnership.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/DaemonOwnership.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">DaemonOwnership</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L5"></a><span class="ln">   5</span>  
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// Ownership rule 2 (multi-agent vision &#167;3.1): every externally-spawned</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// daemon gets an owner or a TTL. `sagefs --owner-pid &lt;pid&gt; [--owner-start</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// &lt;ticks&gt;]` binds the daemon&#39;s lifetime to another process (the agent,</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// test, or demo runner that spawned it); `sagefs --ttl 30m` self-terminates</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// an unowned daemon once it has had no live sessions and no MCP/SSE</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// clients for that long. Rule 3: `sagefs sweep [--kill]` reaps a daemon</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// IFF its recorded owner is gone — never by process name, never by PPID.</span>
<a id="L13"></a><span class="ln">  13</span>  
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// The real, un-overridden `~/.SageFs` — deliberately ignoring</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// `SAGEFS_DATA_DIR` (which isolates a single daemon&#39;s own session/manifest</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// state, e.g. for tests). The sweep registry lives at one fixed, canonical</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// location regardless of where any individual daemon&#39;s own data lives, so</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">/// `sagefs sweep` can find every registered daemon without scanning the</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// filesystem.</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">let</span> realHomeSageFsDir () <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-keyword">let</span> home <span class="hljs-symbol">=</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">GetFolderPath</span>(<span class="hljs-title">Environment</span>.<span class="hljs-title">SpecialFolder</span>.<span class="hljs-title">UserProfile</span>)
<a id="L22"></a><span class="ln">  22</span>    <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(home, <span class="hljs-string">&quot;.SageFs&quot;</span>)
<a id="L23"></a><span class="ln">  23</span>  
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">// ─── CLI parsing ──────────────────────────────────────────────────────────</span>
<a id="L25"></a><span class="ln">  25</span>  
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// The three flags that say who owns a daemon or when it gives up. A closed set, so the</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">/// spelling of each lives in exactly one function.</span>
<a id="L28"></a><span class="ln">  28</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">OwnershipFlag</span> <span class="hljs-symbol">=</span>
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OwnerPid</span>
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OwnerStart</span>
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ttl</span>
<a id="L33"></a><span class="ln">  33</span>  
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">OwnershipFlag</span> <span class="hljs-symbol">=</span>
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-keyword">let</span> all <span class="hljs-symbol">:</span> <span class="hljs-title">OwnershipFlag</span> list <span class="hljs-symbol">=</span>
<a id="L36"></a><span class="ln">  36</span>      [ <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">OwnerPid</span>; <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">OwnerStart</span>; <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">Ttl</span> ]
<a id="L37"></a><span class="ln">  37</span>  
<a id="L38"></a><span class="ln">  38</span>    <span class="hljs-comment">/// The flag as typed on the command line.</span>
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-keyword">let</span> toString (flag<span class="hljs-symbol">:</span> <span class="hljs-title">OwnershipFlag</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L40"></a><span class="ln">  40</span>      <span class="hljs-keyword">match</span> flag <span class="hljs-keyword">with</span>
<a id="L41"></a><span class="ln">  41</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">OwnerPid</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;--owner-pid&quot;</span>
<a id="L42"></a><span class="ln">  42</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">OwnerStart</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;--owner-start&quot;</span>
<a id="L43"></a><span class="ln">  43</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">Ttl</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;--ttl&quot;</span>
<a id="L44"></a><span class="ln">  44</span>  
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-comment">/// A complete, valid use of the flag, for an error message to show.</span>
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-keyword">let</span> example (flag<span class="hljs-symbol">:</span> <span class="hljs-title">OwnershipFlag</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-keyword">match</span> flag <span class="hljs-keyword">with</span>
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">OwnerPid</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;--owner-pid 4242&quot;</span>
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">OwnerStart</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;--owner-start 638000000000000000&quot;</span>
<a id="L50"></a><span class="ln">  50</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">Ttl</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;--ttl 30m&quot;</span>
<a id="L51"></a><span class="ln">  51</span>  
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-comment">/// What a valid value for the flag looks like, in words.</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-keyword">let</span> validValue (flag<span class="hljs-symbol">:</span> <span class="hljs-title">OwnershipFlag</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L54"></a><span class="ln">  54</span>      <span class="hljs-keyword">match</span> flag <span class="hljs-keyword">with</span>
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">OwnerPid</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;a process id: a whole number above zero&quot;</span>
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">OwnerStart</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;the owner&#39;s start time in UTC ticks: a whole number above zero&quot;</span>
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">Ttl</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;a duration: a number with a unit (ms, s, m or h), or a bare number of seconds&quot;</span>
<a id="L58"></a><span class="ln">  58</span>  
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-comment">/// The flag a command-line token spells, if it spells one. This is the parse boundary: a token</span>
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-comment">/// that is not an ownership flag belongs to somebody else&#39;s parser and is left alone.</span>
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-keyword">let</span> tryOfToken (token<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">OwnershipFlag</span> option <span class="hljs-symbol">=</span>
<a id="L62"></a><span class="ln">  62</span>      all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> flag <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">String</span>.<span class="hljs-title">Equals</span>(toString flag, token, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>))
<a id="L63"></a><span class="ln">  63</span>  
<a id="L64"></a><span class="ln">  64</span>  <span class="hljs-comment">/// Why an ownership flag was refused. Every case names the flag, because the person reading it</span>
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-comment">/// is looking at a command line, not at this code.</span>
<a id="L66"></a><span class="ln">  66</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">OwnershipArgError</span> <span class="hljs-symbol">=</span>
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-comment">/// The flag was the last argument, or the next argument was another flag.</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">MissingValue</span> <span class="hljs-keyword">of</span> flag<span class="hljs-symbol">:</span> <span class="hljs-title">OwnershipFlag</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-comment">/// The flag had a value that is not one it accepts.</span>
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">InvalidValue</span> <span class="hljs-keyword">of</span> flag<span class="hljs-symbol">:</span> <span class="hljs-title">OwnershipFlag</span> <span class="hljs-symbol">*</span> raw<span class="hljs-symbol">:</span> string
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-comment">/// `--owner-start` fences an owner pid, and there was no `--owner-pid` to fence.</span>
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OwnerStartWithoutOwnerPid</span>
<a id="L74"></a><span class="ln">  74</span>  
<a id="L75"></a><span class="ln">  75</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">OwnershipArgError</span> <span class="hljs-symbol">=</span>
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-keyword">let</span> describe (error<span class="hljs-symbol">:</span> <span class="hljs-title">OwnershipArgError</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L77"></a><span class="ln">  77</span>      <span class="hljs-keyword">match</span> error <span class="hljs-keyword">with</span>
<a id="L78"></a><span class="ln">  78</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnershipArgError</span>.<span class="hljs-title">MissingValue</span> flag <span class="hljs-symbol">-&gt;</span>
<a id="L79"></a><span class="ln">  79</span>        sprintf <span class="hljs-string">&quot;%s needs a value, for example %s.&quot;</span> (<span class="hljs-title">OwnershipFlag</span>.toString flag) (<span class="hljs-title">OwnershipFlag</span>.example flag)
<a id="L80"></a><span class="ln">  80</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnershipArgError</span>.<span class="hljs-title">InvalidValue</span> (flag, raw) <span class="hljs-symbol">-&gt;</span>
<a id="L81"></a><span class="ln">  81</span>        sprintf <span class="hljs-string">&quot;%s %s is not valid. A value for %s is %s, for example %s.&quot;</span>
<a id="L82"></a><span class="ln">  82</span>          (<span class="hljs-title">OwnershipFlag</span>.toString flag) raw (<span class="hljs-title">OwnershipFlag</span>.toString flag)
<a id="L83"></a><span class="ln">  83</span>          (<span class="hljs-title">OwnershipFlag</span>.validValue flag) (<span class="hljs-title">OwnershipFlag</span>.example flag)
<a id="L84"></a><span class="ln">  84</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnershipArgError</span>.<span class="hljs-title">OwnerStartWithoutOwnerPid</span> <span class="hljs-symbol">-&gt;</span>
<a id="L85"></a><span class="ln">  85</span>        sprintf <span class="hljs-string">&quot;%s only fences %s, and there was no %s. Pass both, for example %s.&quot;</span>
<a id="L86"></a><span class="ln">  86</span>          (<span class="hljs-title">OwnershipFlag</span>.toString <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">OwnerStart</span>) (<span class="hljs-title">OwnershipFlag</span>.toString <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">OwnerPid</span>)
<a id="L87"></a><span class="ln">  87</span>          (<span class="hljs-title">OwnershipFlag</span>.toString <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">OwnerPid</span>)
<a id="L88"></a><span class="ln">  88</span>          (<span class="hljs-title">OwnershipFlag</span>.example <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">OwnerPid</span>)
<a id="L89"></a><span class="ln">  89</span>  
<a id="L90"></a><span class="ln">  90</span>  <span class="hljs-comment">/// Whether the owner&#39;s pid is pinned to one process. A pid alone can be recycled by the OS; the</span>
<a id="L91"></a><span class="ln">  91</span>  <span class="hljs-comment">/// owner&#39;s start time closes that race.</span>
<a id="L92"></a><span class="ln">  92</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L93"></a><span class="ln">  93</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">OwnerFence</span> <span class="hljs-symbol">=</span>
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Unfenced</span>
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">StartedAtTicks</span> <span class="hljs-keyword">of</span> int64
<a id="L96"></a><span class="ln">  96</span>  
<a id="L97"></a><span class="ln">  97</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">OwnerFence</span> <span class="hljs-symbol">=</span>
<a id="L98"></a><span class="ln">  98</span>    <span class="hljs-comment">/// The fence as the owner monitor and the daemon-info file carry it.</span>
<a id="L99"></a><span class="ln">  99</span>    <span class="hljs-keyword">let</span> toTicks (fence<span class="hljs-symbol">:</span> <span class="hljs-title">OwnerFence</span>) <span class="hljs-symbol">:</span> int64 option <span class="hljs-symbol">=</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-keyword">match</span> fence <span class="hljs-keyword">with</span>
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnerFence</span>.<span class="hljs-title">Unfenced</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L102"></a><span class="ln"> 102</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnerFence</span>.<span class="hljs-title">StartedAtTicks</span> ticks <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> ticks
<a id="L103"></a><span class="ln"> 103</span>  
<a id="L104"></a><span class="ln"> 104</span>  <span class="hljs-comment">/// The process whose death ends the daemon.</span>
<a id="L105"></a><span class="ln"> 105</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DaemonOwner</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Pid</span><span class="hljs-symbol">:</span> int; <span class="hljs-title">Fence</span><span class="hljs-symbol">:</span> <span class="hljs-title">OwnerFence</span> }
<a id="L106"></a><span class="ln"> 106</span>  
<a id="L107"></a><span class="ln"> 107</span>  <span class="hljs-comment">/// Where a daemon&#39;s time limit came from. The nested-checkout default is logged loudly, so the</span>
<a id="L108"></a><span class="ln"> 108</span>  <span class="hljs-comment">/// two have to be told apart by the value itself and not by a flag beside it.</span>
<a id="L109"></a><span class="ln"> 109</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L110"></a><span class="ln"> 110</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">TtlSource</span> <span class="hljs-symbol">=</span>
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Explicit</span>
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NestedCheckoutDefault</span>
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>  <span class="hljs-comment">/// Who owns a daemon, and when it gives up. Every case is a legal combination: there is no</span>
<a id="L115"></a><span class="ln"> 115</span>  <span class="hljs-comment">/// fence without a pid, and a time limit always says where it came from.</span>
<a id="L116"></a><span class="ln"> 116</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L117"></a><span class="ln"> 117</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Ownership</span> <span class="hljs-symbol">=</span>
<a id="L118"></a><span class="ln"> 118</span>    <span class="hljs-comment">/// Neither flag: runs until someone stops it.</span>
<a id="L119"></a><span class="ln"> 119</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Unowned</span>
<a id="L120"></a><span class="ln"> 120</span>    <span class="hljs-comment">/// Dies with its spawner.</span>
<a id="L121"></a><span class="ln"> 121</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OwnedByPid</span> <span class="hljs-keyword">of</span> owner<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonOwner</span>
<a id="L122"></a><span class="ln"> 122</span>    <span class="hljs-comment">/// Gives up after sitting idle this long.</span>
<a id="L123"></a><span class="ln"> 123</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ExpiresAfter</span> <span class="hljs-keyword">of</span> ttl<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">*</span> source<span class="hljs-symbol">:</span> <span class="hljs-title">TtlSource</span>
<a id="L124"></a><span class="ln"> 124</span>    <span class="hljs-comment">/// Both. The time limit was asked for, because the nested-checkout default only applies to an</span>
<a id="L125"></a><span class="ln"> 125</span>    <span class="hljs-comment">/// unowned daemon.</span>
<a id="L126"></a><span class="ln"> 126</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">OwnedAndExpiring</span> <span class="hljs-keyword">of</span> owner<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonOwner</span> <span class="hljs-symbol">*</span> ttl<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>
<a id="L127"></a><span class="ln"> 127</span>  
<a id="L128"></a><span class="ln"> 128</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Ownership</span> <span class="hljs-symbol">=</span>
<a id="L129"></a><span class="ln"> 129</span>    <span class="hljs-comment">/// The owner, for the edges that start the owner monitor and write the daemon-info file.</span>
<a id="L130"></a><span class="ln"> 130</span>    <span class="hljs-keyword">let</span> owner (ownership<span class="hljs-symbol">:</span> <span class="hljs-title">Ownership</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">DaemonOwner</span> option <span class="hljs-symbol">=</span>
<a id="L131"></a><span class="ln"> 131</span>      <span class="hljs-keyword">match</span> ownership <span class="hljs-keyword">with</span>
<a id="L132"></a><span class="ln"> 132</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ownership</span>.<span class="hljs-title">OwnedByPid</span> owner
<a id="L133"></a><span class="ln"> 133</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ownership</span>.<span class="hljs-title">OwnedAndExpiring</span> (owner, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> owner
<a id="L134"></a><span class="ln"> 134</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ownership</span>.<span class="hljs-title">Unowned</span>
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ownership</span>.<span class="hljs-title">ExpiresAfter</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L136"></a><span class="ln"> 136</span>  
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-comment">/// The owner as the owner monitor takes it: the pid, fenced by the start time when one was given. For the edge that</span>
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-comment">/// starts a monitor: the daemon&#39;s own, and the watchdog&#39;s above it.</span>
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-keyword">let</span> monitoredOwner (ownership<span class="hljs-symbol">:</span> <span class="hljs-title">Ownership</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">OwnerMonitor</span>.<span class="hljs-title">Owner</span> option <span class="hljs-symbol">=</span>
<a id="L140"></a><span class="ln"> 140</span>      owner ownership
<a id="L141"></a><span class="ln"> 141</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> o <span class="hljs-symbol">-&gt;</span> { <span class="hljs-title">OwnerMonitor</span>.<span class="hljs-title">Owner</span>.<span class="hljs-title">Pid</span> <span class="hljs-symbol">=</span> o.<span class="hljs-title">Pid</span>; <span class="hljs-title">StartTimeTicks</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OwnerFence</span>.toTicks o.<span class="hljs-title">Fence</span> })
<a id="L142"></a><span class="ln"> 142</span>  
<a id="L143"></a><span class="ln"> 143</span>    <span class="hljs-comment">/// The idle limit, for the edge that starts the idle timer.</span>
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-keyword">let</span> ttl (ownership<span class="hljs-symbol">:</span> <span class="hljs-title">Ownership</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> option <span class="hljs-symbol">=</span>
<a id="L145"></a><span class="ln"> 145</span>      <span class="hljs-keyword">match</span> ownership <span class="hljs-keyword">with</span>
<a id="L146"></a><span class="ln"> 146</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ownership</span>.<span class="hljs-title">ExpiresAfter</span> (ttl, _)
<a id="L147"></a><span class="ln"> 147</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ownership</span>.<span class="hljs-title">OwnedAndExpiring</span> (_, ttl) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> ttl
<a id="L148"></a><span class="ln"> 148</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ownership</span>.<span class="hljs-title">Unowned</span>
<a id="L149"></a><span class="ln"> 149</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ownership</span>.<span class="hljs-title">OwnedByPid</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L150"></a><span class="ln"> 150</span>  
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-comment">/// Parse a duration like &quot;30m&quot;, &quot;1s&quot;, &quot;500ms&quot;, &quot;2h&quot;, or a bare number of seconds. Anything else</span>
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-comment">/// is `None`: a number that is negative, not finite or too large for a `TimeSpan` included.</span>
<a id="L153"></a><span class="ln"> 153</span>    <span class="hljs-comment">/// `parse` turns that `None` into an `Error` that names `--ttl`.</span>
<a id="L154"></a><span class="ln"> 154</span>    <span class="hljs-keyword">let</span> tryParseTtl (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> option <span class="hljs-symbol">=</span>
<a id="L155"></a><span class="ln"> 155</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> raw <span class="hljs-keyword">with</span>
<a id="L156"></a><span class="ln"> 156</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L157"></a><span class="ln"> 157</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L158"></a><span class="ln"> 158</span>        <span class="hljs-keyword">let</span> s <span class="hljs-symbol">=</span> raw.<span class="hljs-title">Trim</span>()
<a id="L159"></a><span class="ln"> 159</span>        <span class="hljs-comment">// Order matters: &quot;ms&quot; must be tried before &quot;s&quot; (every &quot;Xms&quot; also ends with &quot;s&quot;).</span>
<a id="L160"></a><span class="ln"> 160</span>        <span class="hljs-keyword">let</span> units <span class="hljs-symbol">=</span>
<a id="L161"></a><span class="ln"> 161</span>          [ <span class="hljs-string">&quot;ms&quot;</span>, <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">TicksPerMillisecond</span>
<a id="L162"></a><span class="ln"> 162</span>            <span class="hljs-string">&quot;h&quot;</span>, <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">TicksPerHour</span>
<a id="L163"></a><span class="ln"> 163</span>            <span class="hljs-string">&quot;m&quot;</span>, <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">TicksPerMinute</span>
<a id="L164"></a><span class="ln"> 164</span>            <span class="hljs-string">&quot;s&quot;</span>, <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">TicksPerSecond</span> ]
<a id="L165"></a><span class="ln"> 165</span>        <span class="hljs-keyword">let</span> suffix, ticksPerUnit <span class="hljs-symbol">=</span>
<a id="L166"></a><span class="ln"> 166</span>          units
<a id="L167"></a><span class="ln"> 167</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> (suffix, _) <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">EndsWith</span>(suffix, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>))
<a id="L168"></a><span class="ln"> 168</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue (<span class="hljs-string">&quot;&quot;</span>, <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">TicksPerSecond</span>)
<a id="L169"></a><span class="ln"> 169</span>        <span class="hljs-keyword">let</span> numeric <span class="hljs-symbol">=</span> s.<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, s.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> suffix.<span class="hljs-title">Length</span>)
<a id="L170"></a><span class="ln"> 170</span>        <span class="hljs-comment">// The number parser&#39;s &quot;trailing white&quot; also takes a NUL and \n \v \f \r. A ttl allows spaces and tabs between the number and its</span>
<a id="L171"></a><span class="ln"> 171</span>        <span class="hljs-comment">// unit and nothing else, so the characters are checked before the number is read.</span>
<a id="L172"></a><span class="ln"> 172</span>        <span class="hljs-keyword">let</span> onlyDurationCharacters <span class="hljs-symbol">=</span> numeric <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.forall (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Char</span>.<span class="hljs-title">IsAsciiDigit</span> c <span class="hljs-symbol">||</span> c <span class="hljs-symbol">=</span> &#39;.&#39; <span class="hljs-symbol">||</span> c <span class="hljs-symbol">=</span> &#39; &#39; <span class="hljs-symbol">||</span> c <span class="hljs-symbol">=</span> &#39;\t&#39;)
<a id="L173"></a><span class="ln"> 173</span>        <span class="hljs-keyword">let</span> style <span class="hljs-symbol">=</span>
<a id="L174"></a><span class="ln"> 174</span>          <span class="hljs-title">Globalization</span>.<span class="hljs-title">NumberStyles</span>.<span class="hljs-title">AllowDecimalPoint</span>
<a id="L175"></a><span class="ln"> 175</span>          <span class="hljs-symbol">|||</span> <span class="hljs-title">Globalization</span>.<span class="hljs-title">NumberStyles</span>.<span class="hljs-title">AllowLeadingWhite</span>
<a id="L176"></a><span class="ln"> 176</span>          <span class="hljs-symbol">|||</span> <span class="hljs-title">Globalization</span>.<span class="hljs-title">NumberStyles</span>.<span class="hljs-title">AllowTrailingWhite</span>
<a id="L177"></a><span class="ln"> 177</span>        <span class="hljs-keyword">match</span> onlyDurationCharacters, <span class="hljs-title">Double</span>.<span class="hljs-title">TryParse</span>(numeric, style, <span class="hljs-title">Globalization</span>.<span class="hljs-title">CultureInfo</span>.<span class="hljs-title">InvariantCulture</span>) <span class="hljs-keyword">with</span>
<a id="L178"></a><span class="ln"> 178</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, (<span class="hljs-literal">true</span>, n) <span class="hljs-keyword">when</span> <span class="hljs-title">Double</span>.<span class="hljs-title">IsFinite</span> n <span class="hljs-symbol">&amp;&amp;</span> n <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">0.0</span> <span class="hljs-symbol">-&gt;</span>
<a id="L179"></a><span class="ln"> 179</span>          <span class="hljs-keyword">let</span> ticks <span class="hljs-symbol">=</span> n <span class="hljs-symbol">*</span> float ticksPerUnit
<a id="L180"></a><span class="ln"> 180</span>          <span class="hljs-keyword">match</span> ticks <span class="hljs-symbol">&lt;</span> float <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">MaxValue</span>.<span class="hljs-title">Ticks</span> <span class="hljs-keyword">with</span>
<a id="L181"></a><span class="ln"> 181</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromTicks</span> (int64 ticks))
<a id="L182"></a><span class="ln"> 182</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L183"></a><span class="ln"> 183</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L184"></a><span class="ln"> 184</span>  
<a id="L185"></a><span class="ln"> 185</span>    <span class="hljs-comment">/// A whole number above zero, digits only: no sign, no separators, no whitespace.</span>
<a id="L186"></a><span class="ln"> 186</span>    <span class="hljs-keyword">let</span> tryParsePositive (raw<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> int64 option <span class="hljs-symbol">=</span>
<a id="L187"></a><span class="ln"> 187</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Int64</span>.<span class="hljs-title">TryParse</span>(raw, <span class="hljs-title">Globalization</span>.<span class="hljs-title">NumberStyles</span>.<span class="hljs-title">None</span>, <span class="hljs-title">Globalization</span>.<span class="hljs-title">CultureInfo</span>.<span class="hljs-title">InvariantCulture</span>) <span class="hljs-keyword">with</span>
<a id="L188"></a><span class="ln"> 188</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, n <span class="hljs-keyword">when</span> n <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0L</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> n
<a id="L189"></a><span class="ln"> 189</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L190"></a><span class="ln"> 190</span>  
<a id="L191"></a><span class="ln"> 191</span>    <span class="hljs-comment">/// What `parse` has seen so far. The options are the parser&#39;s own bookkeeping (&quot;this flag has</span>
<a id="L192"></a><span class="ln"> 192</span>    <span class="hljs-comment">/// not appeared yet&quot;); none of them reaches the `Ownership` it builds.</span>
<a id="L193"></a><span class="ln"> 193</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ParseState</span> <span class="hljs-symbol">=</span>
<a id="L194"></a><span class="ln"> 194</span>      { <span class="hljs-title">Pid</span><span class="hljs-symbol">:</span> int option
<a id="L195"></a><span class="ln"> 195</span>        <span class="hljs-title">StartTicks</span><span class="hljs-symbol">:</span> int64 option
<a id="L196"></a><span class="ln"> 196</span>        <span class="hljs-title">Ttl</span><span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> option
<a id="L197"></a><span class="ln"> 197</span>        <span class="hljs-comment">/// Newest first.</span>
<a id="L198"></a><span class="ln"> 198</span>        <span class="hljs-title">Errors</span><span class="hljs-symbol">:</span> <span class="hljs-title">OwnershipArgError</span> list }
<a id="L199"></a><span class="ln"> 199</span>  
<a id="L200"></a><span class="ln"> 200</span>    <span class="hljs-keyword">let</span> emptyParseState <span class="hljs-symbol">=</span> { <span class="hljs-title">Pid</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>; <span class="hljs-title">StartTicks</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>; <span class="hljs-title">Ttl</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>; <span class="hljs-title">Errors</span> <span class="hljs-symbol">=</span> [] }
<a id="L201"></a><span class="ln"> 201</span>  
<a id="L202"></a><span class="ln"> 202</span>    <span class="hljs-keyword">let</span> applyFlag (flag<span class="hljs-symbol">:</span> <span class="hljs-title">OwnershipFlag</span>) (raw<span class="hljs-symbol">:</span> string) (state<span class="hljs-symbol">:</span> <span class="hljs-title">ParseState</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">ParseState</span> <span class="hljs-symbol">=</span>
<a id="L203"></a><span class="ln"> 203</span>      <span class="hljs-keyword">let</span> invalid <span class="hljs-symbol">=</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Errors</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OwnershipArgError</span>.<span class="hljs-title">InvalidValue</span> (flag, raw) <span class="hljs-symbol">::</span> state.<span class="hljs-title">Errors</span> }
<a id="L204"></a><span class="ln"> 204</span>      <span class="hljs-keyword">match</span> flag <span class="hljs-keyword">with</span>
<a id="L205"></a><span class="ln"> 205</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">OwnerPid</span> <span class="hljs-symbol">-&gt;</span>
<a id="L206"></a><span class="ln"> 206</span>        <span class="hljs-keyword">match</span> tryParsePositive raw <span class="hljs-keyword">with</span>
<a id="L207"></a><span class="ln"> 207</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> pid <span class="hljs-keyword">when</span> pid <span class="hljs-symbol">&lt;=</span> int64 <span class="hljs-title">Int32</span>.<span class="hljs-title">MaxValue</span> <span class="hljs-symbol">-&gt;</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Pid</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> (int pid) }
<a id="L208"></a><span class="ln"> 208</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> invalid
<a id="L209"></a><span class="ln"> 209</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">OwnerStart</span> <span class="hljs-symbol">-&gt;</span>
<a id="L210"></a><span class="ln"> 210</span>        <span class="hljs-keyword">match</span> tryParsePositive raw <span class="hljs-keyword">with</span>
<a id="L211"></a><span class="ln"> 211</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> ticks <span class="hljs-symbol">-&gt;</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">StartTicks</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> ticks }
<a id="L212"></a><span class="ln"> 212</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> invalid
<a id="L213"></a><span class="ln"> 213</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OwnershipFlag</span>.<span class="hljs-title">Ttl</span> <span class="hljs-symbol">-&gt;</span>
<a id="L214"></a><span class="ln"> 214</span>        <span class="hljs-keyword">match</span> tryParseTtl raw <span class="hljs-keyword">with</span>
<a id="L215"></a><span class="ln"> 215</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> ttl <span class="hljs-symbol">-&gt;</span> { state <span class="hljs-keyword">with</span> <span class="hljs-title">Ttl</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> ttl }
<a id="L216"></a><span class="ln"> 216</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> invalid
<a id="L217"></a><span class="ln"> 217</span>  
<a id="L218"></a><span class="ln"> 218</span>    <span class="hljs-comment">/// Parse `--owner-pid &lt;pid&gt;`, `--owner-start &lt;ticks&gt;`, `--ttl &lt;duration&gt;` out of a daemon&#39;s raw</span>
<a id="L219"></a><span class="ln"> 219</span>    <span class="hljs-comment">/// CLI args. A flag that is present and wrong is an `Error` naming it, never a daemon that</span>
<a id="L220"></a><span class="ln"> 220</span>    <span class="hljs-comment">/// quietly runs unowned: the flag exists to stop leaked daemons, so a typo in it must not</span>
<a id="L221"></a><span class="ln"> 221</span>    <span class="hljs-comment">/// produce one. Arguments that are not ownership flags are skipped; a repeated flag takes its</span>
<a id="L222"></a><span class="ln"> 222</span>    <span class="hljs-comment">/// last value.</span>
<a id="L223"></a><span class="ln"> 223</span>    <span class="hljs-keyword">let</span> parse (args<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Ownership</span>, <span class="hljs-title">OwnershipArgError</span> list<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L224"></a><span class="ln"> 224</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> loop (state<span class="hljs-symbol">:</span> <span class="hljs-title">ParseState</span>) (remaining<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> <span class="hljs-title">ParseState</span> <span class="hljs-symbol">=</span>
<a id="L225"></a><span class="ln"> 225</span>        <span class="hljs-keyword">match</span> remaining <span class="hljs-keyword">with</span>
<a id="L226"></a><span class="ln"> 226</span>        <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> state
<a id="L227"></a><span class="ln"> 227</span>        <span class="hljs-symbol">|</span> token <span class="hljs-symbol">::</span> rest <span class="hljs-symbol">-&gt;</span>
<a id="L228"></a><span class="ln"> 228</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">OwnershipFlag</span>.tryOfToken token <span class="hljs-keyword">with</span>
<a id="L229"></a><span class="ln"> 229</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> loop state rest
<a id="L230"></a><span class="ln"> 230</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> flag <span class="hljs-symbol">-&gt;</span>
<a id="L231"></a><span class="ln"> 231</span>            <span class="hljs-keyword">match</span> rest <span class="hljs-keyword">with</span>
<a id="L232"></a><span class="ln"> 232</span>            <span class="hljs-symbol">|</span> value <span class="hljs-symbol">::</span> afterValue <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> (value.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;--&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>)) <span class="hljs-symbol">-&gt;</span>
<a id="L233"></a><span class="ln"> 233</span>              loop (applyFlag flag value state) afterValue
<a id="L234"></a><span class="ln"> 234</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> loop { state <span class="hljs-keyword">with</span> <span class="hljs-title">Errors</span> <span class="hljs-symbol">=</span> <span class="hljs-title">OwnershipArgError</span>.<span class="hljs-title">MissingValue</span> flag <span class="hljs-symbol">::</span> state.<span class="hljs-title">Errors</span> } rest
<a id="L235"></a><span class="ln"> 235</span>      <span class="hljs-keyword">let</span> state <span class="hljs-symbol">=</span> loop emptyParseState args
<a id="L236"></a><span class="ln"> 236</span>      <span class="hljs-keyword">let</span> orphanedFence <span class="hljs-symbol">=</span>
<a id="L237"></a><span class="ln"> 237</span>        <span class="hljs-keyword">match</span> state.<span class="hljs-title">Pid</span>, state.<span class="hljs-title">StartTicks</span> <span class="hljs-keyword">with</span>
<a id="L238"></a><span class="ln"> 238</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">OwnershipArgError</span>.<span class="hljs-title">OwnerStartWithoutOwnerPid</span> ]
<a id="L239"></a><span class="ln"> 239</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> []
<a id="L240"></a><span class="ln"> 240</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">List</span>.rev state.<span class="hljs-title">Errors</span> <span class="hljs-symbol">@</span> orphanedFence <span class="hljs-keyword">with</span>
<a id="L241"></a><span class="ln"> 241</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">::</span> _ <span class="hljs-keyword">as</span> errors <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> errors
<a id="L242"></a><span class="ln"> 242</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L243"></a><span class="ln"> 243</span>        <span class="hljs-keyword">let</span> owner <span class="hljs-symbol">=</span>
<a id="L244"></a><span class="ln"> 244</span>          state.<span class="hljs-title">Pid</span>
<a id="L245"></a><span class="ln"> 245</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> pid <span class="hljs-symbol">-&gt;</span>
<a id="L246"></a><span class="ln"> 246</span>            { <span class="hljs-title">Pid</span> <span class="hljs-symbol">=</span> pid
<a id="L247"></a><span class="ln"> 247</span>              <span class="hljs-title">Fence</span> <span class="hljs-symbol">=</span>
<a id="L248"></a><span class="ln"> 248</span>                <span class="hljs-keyword">match</span> state.<span class="hljs-title">StartTicks</span> <span class="hljs-keyword">with</span>
<a id="L249"></a><span class="ln"> 249</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> ticks <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">OwnerFence</span>.<span class="hljs-title">StartedAtTicks</span> ticks
<a id="L250"></a><span class="ln"> 250</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">OwnerFence</span>.<span class="hljs-title">Unfenced</span> })
<a id="L251"></a><span class="ln"> 251</span>        <span class="hljs-keyword">match</span> owner, state.<span class="hljs-title">Ttl</span> <span class="hljs-keyword">with</span>
<a id="L252"></a><span class="ln"> 252</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> <span class="hljs-title">Ownership</span>.<span class="hljs-title">Unowned</span>
<a id="L253"></a><span class="ln"> 253</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> owner, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> (<span class="hljs-title">Ownership</span>.<span class="hljs-title">OwnedByPid</span> owner)
<a id="L254"></a><span class="ln"> 254</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">Some</span> ttl <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> (<span class="hljs-title">Ownership</span>.<span class="hljs-title">ExpiresAfter</span> (ttl, <span class="hljs-title">TtlSource</span>.<span class="hljs-title">Explicit</span>))
<a id="L255"></a><span class="ln"> 255</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> owner, <span class="hljs-title">Some</span> ttl <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> (<span class="hljs-title">Ownership</span>.<span class="hljs-title">OwnedAndExpiring</span> (owner, ttl))
<a id="L256"></a><span class="ln"> 256</span>  
<a id="L257"></a><span class="ln"> 257</span>  <span class="hljs-comment">// ─── Nested-checkout default ─────────────────────────────────────────────</span>
<a id="L258"></a><span class="ln"> 258</span>  
<a id="L259"></a><span class="ln"> 259</span>  <span class="hljs-comment">/// Whether `dir` sits inside ANOTHER checkout: walking upward from its</span>
<a id="L260"></a><span class="ln"> 260</span>  <span class="hljs-comment">/// PARENT (never `dir` itself — a worktree&#39;s own `.git` file marker does</span>
<a id="L261"></a><span class="ln"> 261</span>  <span class="hljs-comment">/// not count) finds a directory with a checkout marker. True for a daemon</span>
<a id="L262"></a><span class="ln"> 262</span>  <span class="hljs-comment">/// started inside `.claude/worktrees/agent-x`, which lives inside the main</span>
<a id="L263"></a><span class="ln"> 263</span>  <span class="hljs-comment">/// checkout&#39;s own directory tree.</span>
<a id="L264"></a><span class="ln"> 264</span>  <span class="hljs-keyword">let</span> isNestedCheckout (hasCheckoutMarker<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> bool) (dir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L265"></a><span class="ln"> 265</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> walk (d<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L266"></a><span class="ln"> 266</span>      <span class="hljs-keyword">match</span> d <span class="hljs-keyword">with</span>
<a id="L267"></a><span class="ln"> 267</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L268"></a><span class="ln"> 268</span>      <span class="hljs-symbol">|</span> d <span class="hljs-keyword">when</span> hasCheckoutMarker d <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L269"></a><span class="ln"> 269</span>      <span class="hljs-symbol">|</span> d <span class="hljs-symbol">-&gt;</span> walk (<span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> d)
<a id="L270"></a><span class="ln"> 270</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span> dir) <span class="hljs-keyword">with</span>
<a id="L271"></a><span class="ln"> 271</span>    <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L272"></a><span class="ln"> 272</span>    <span class="hljs-symbol">|</span> parent <span class="hljs-symbol">-&gt;</span> walk parent
<a id="L273"></a><span class="ln"> 273</span>  
<a id="L274"></a><span class="ln"> 274</span>  <span class="hljs-comment">/// The nested-checkout default: a daemon that starts inside another</span>
<a id="L275"></a><span class="ln"> 275</span>  <span class="hljs-comment">/// checkout, with no explicit owner and no explicit TTL, would otherwise</span>
<a id="L276"></a><span class="ln"> 276</span>  <span class="hljs-comment">/// run forever unowned — the exact shape of the leaked worktree-agent</span>
<a id="L277"></a><span class="ln"> 277</span>  <span class="hljs-comment">/// daemons this closes (&#167;2 seam S1). It defaults to a 30-minute TTL.</span>
<a id="L278"></a><span class="ln"> 278</span>  <span class="hljs-keyword">let</span> defaultTtlForNestedCheckout <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.nestedCheckoutDaemonTtl
<a id="L279"></a><span class="ln"> 279</span>  
<a id="L280"></a><span class="ln"> 280</span>  <span class="hljs-comment">/// An unowned daemon inside another checkout gets the default TTL, and says so with</span>
<a id="L281"></a><span class="ln"> 281</span>  <span class="hljs-comment">/// `TtlSource.NestedCheckoutDefault` so the caller can log it loudly. Anything that already has</span>
<a id="L282"></a><span class="ln"> 282</span>  <span class="hljs-comment">/// an owner or a TTL of its own is left exactly as asked.</span>
<a id="L283"></a><span class="ln"> 283</span>  <span class="hljs-keyword">let</span> applyNestedCheckoutDefault (isNested<span class="hljs-symbol">:</span> bool) (ownership<span class="hljs-symbol">:</span> <span class="hljs-title">Ownership</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Ownership</span> <span class="hljs-symbol">=</span>
<a id="L284"></a><span class="ln"> 284</span>    <span class="hljs-keyword">match</span> ownership, isNested <span class="hljs-keyword">with</span>
<a id="L285"></a><span class="ln"> 285</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ownership</span>.<span class="hljs-title">Unowned</span>, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L286"></a><span class="ln"> 286</span>      <span class="hljs-title">Ownership</span>.<span class="hljs-title">ExpiresAfter</span> (defaultTtlForNestedCheckout, <span class="hljs-title">TtlSource</span>.<span class="hljs-title">NestedCheckoutDefault</span>)
<a id="L287"></a><span class="ln"> 287</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ownership
<a id="L288"></a><span class="ln"> 288</span>  
<a id="L289"></a><span class="ln"> 289</span>  <span class="hljs-comment">// ─── TTL idle-check ───────────────────────────────────────────────────────</span>
<a id="L290"></a><span class="ln"> 290</span>  
<a id="L291"></a><span class="ln"> 291</span>  <span class="hljs-comment">/// Whether a TTL-governed daemon should self-terminate right now: no live</span>
<a id="L292"></a><span class="ln"> 292</span>  <span class="hljs-comment">/// sessions AND no MCP/SSE clients for at least `ttl` since `lastActiveAt`.</span>
<a id="L293"></a><span class="ln"> 293</span>  <span class="hljs-comment">/// Pure — the caller supplies `now`, the observed activity flags, and the</span>
<a id="L294"></a><span class="ln"> 294</span>  <span class="hljs-comment">/// timestamp of the last moment either flag was true.</span>
<a id="L295"></a><span class="ln"> 295</span>  <span class="hljs-keyword">let</span> shouldSelfTerminate
<a id="L296"></a><span class="ln"> 296</span>    (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>)
<a id="L297"></a><span class="ln"> 297</span>    (ttl<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>)
<a id="L298"></a><span class="ln"> 298</span>    (lastActiveAt<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>)
<a id="L299"></a><span class="ln"> 299</span>    (hasLiveSessions<span class="hljs-symbol">:</span> bool)
<a id="L300"></a><span class="ln"> 300</span>    (hasClients<span class="hljs-symbol">:</span> bool)
<a id="L301"></a><span class="ln"> 301</span>    <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L302"></a><span class="ln"> 302</span>    <span class="hljs-keyword">not</span> hasLiveSessions <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> hasClients <span class="hljs-symbol">&amp;&amp;</span> (now <span class="hljs-symbol">-</span> lastActiveAt) <span class="hljs-symbol">&gt;=</span> ttl
<a id="L303"></a><span class="ln"> 303</span>  
<a id="L304"></a><span class="ln"> 304</span>  <span class="hljs-comment">/// The window `hasClients` uses to decide &quot;is any MCP/SSE client still</span>
<a id="L305"></a><span class="ln"> 305</span>  <span class="hljs-comment">/// around&quot;. This must be a small, fixed span — never `ttl` itself. Using</span>
<a id="L306"></a><span class="ln"> 306</span>  <span class="hljs-comment">/// `ttl` as the freshness window (the bug this closes) means a SINGLE tool</span>
<a id="L307"></a><span class="ln"> 307</span>  <span class="hljs-comment">/// call stays &quot;fresh&quot; for a full `ttl` after it happened, and the idle-check</span>
<a id="L308"></a><span class="ln"> 308</span>  <span class="hljs-comment">/// callback re-stamps `lastActiveAt` to &quot;now&quot; on every tick while it does —</span>
<a id="L309"></a><span class="ln"> 309</span>  <span class="hljs-comment">/// so a daemon never goes idle in less than roughly 2&#215;`ttl` after its last</span>
<a id="L310"></a><span class="ln"> 310</span>  <span class="hljs-comment">/// real activity, and each subsequent call within that window pushes the</span>
<a id="L311"></a><span class="ln"> 311</span>  <span class="hljs-comment">/// goalposts out again. Capped at the same 2-minute convention already used</span>
<a id="L312"></a><span class="ln"> 312</span>  <span class="hljs-comment">/// for &quot;is this cohort member still around&quot; (`DaemonMode.cohortReaperRenewWindow`,</span>
<a id="L313"></a><span class="ln"> 313</span>  <span class="hljs-comment">/// itself kept under `AgentActivityTracker`&#39;s own 5-minute hard eviction) —</span>
<a id="L314"></a><span class="ln"> 314</span>  <span class="hljs-comment">/// and at `ttl` itself for a shorter custom TTL (e.g. tests), so the window</span>
<a id="L315"></a><span class="ln"> 315</span>  <span class="hljs-comment">/// can never exceed the bound it is meant to serve.</span>
<a id="L316"></a><span class="ln"> 316</span>  <span class="hljs-keyword">let</span> ttlClientActivityWindow (ttl<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span> <span class="hljs-symbol">=</span>
<a id="L317"></a><span class="ln"> 317</span>    min ttl <span class="hljs-title">Timeouts</span>.agentActivityFresh
<a id="L318"></a><span class="ln"> 318</span>  
<a id="L319"></a><span class="ln"> 319</span>  <span class="hljs-comment">/// Whether a session&#39;s own status still represents something genuinely</span>
<a id="L320"></a><span class="ln"> 320</span>  <span class="hljs-comment">/// usable — i.e. NOT a terminal, unusable state (`Faulted`: a worker that</span>
<a id="L321"></a><span class="ln"> 321</span>  <span class="hljs-comment">/// crashed and gave up retrying; `Stopped`). `SessionManager` keeps a</span>
<a id="L322"></a><span class="ln"> 322</span>  <span class="hljs-comment">/// `Faulted` tombstone registered (so a caller can see WHY a session died)</span>
<a id="L323"></a><span class="ln"> 323</span>  <span class="hljs-comment">/// rather than removing it outright, so counting ANY registered session as</span>
<a id="L324"></a><span class="ln"> 324</span>  <span class="hljs-comment">/// &quot;live&quot; would let one permanently-dead session block a TTL-governed</span>
<a id="L325"></a><span class="ln"> 325</span>  <span class="hljs-comment">/// daemon from ever going idle — the exact bug this closes. Exposed here</span>
<a id="L326"></a><span class="ln"> 326</span>  <span class="hljs-comment">/// (ownership rule 2&#39;s own concern) rather than in `SessionManager` so the</span>
<a id="L327"></a><span class="ln"> 327</span>  <span class="hljs-comment">/// TTL idle-check&#39;s notion of &quot;live&quot; stays independent of the session/worker</span>
<a id="L328"></a><span class="ln"> 328</span>  <span class="hljs-comment">/// model&#39;s internals.</span>
<a id="L329"></a><span class="ln"> 329</span>  <span class="hljs-keyword">let</span> isUsableSessionStatus (status<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L330"></a><span class="ln"> 330</span>    <span class="hljs-keyword">match</span> status <span class="hljs-keyword">with</span>
<a id="L331"></a><span class="ln"> 331</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Faulted</span> _
<a id="L332"></a><span class="ln"> 332</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionLifecycleStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L333"></a><span class="ln"> 333</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L334"></a><span class="ln"> 334</span>  
<a id="L335"></a><span class="ln"> 335</span>  <span class="hljs-comment">// ─── Daemon-info file ─────────────────────────────────────────────────────</span>
<a id="L336"></a><span class="ln"> 336</span>  
<a id="L337"></a><span class="ln"> 337</span>  <span class="hljs-comment">/// Written into a daemon&#39;s own `SAGEFS_DATA_DIR` at startup. The HTTP</span>
<a id="L338"></a><span class="ln"> 338</span>  <span class="hljs-comment">/// `/api/daemon-info` endpoint (`Dashboard.fs`) already serves the live</span>
<a id="L339"></a><span class="ln"> 339</span>  <span class="hljs-comment">/// equivalent over the network; this file is what a sweeper reads when the</span>
<a id="L340"></a><span class="ln"> 340</span>  <span class="hljs-comment">/// HTTP side is wedged, and what `sagefs sweep` reads for daemons it never</span>
<a id="L341"></a><span class="ln"> 341</span>  <span class="hljs-comment">/// talks to over HTTP at all.</span>
<a id="L342"></a><span class="ln"> 342</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DaemonInfoFile</span> <span class="hljs-symbol">=</span> {
<a id="L343"></a><span class="ln"> 343</span>    <span class="hljs-title">Pid</span><span class="hljs-symbol">:</span> int
<a id="L344"></a><span class="ln"> 344</span>    <span class="hljs-title">StartTime</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L345"></a><span class="ln"> 345</span>    <span class="hljs-title">OwnerPid</span><span class="hljs-symbol">:</span> int option
<a id="L346"></a><span class="ln"> 346</span>    <span class="hljs-title">OwnerStart</span><span class="hljs-symbol">:</span> int64 option
<a id="L347"></a><span class="ln"> 347</span>    <span class="hljs-title">McpPort</span><span class="hljs-symbol">:</span> int
<a id="L348"></a><span class="ln"> 348</span>    <span class="hljs-title">DashboardPort</span><span class="hljs-symbol">:</span> int
<a id="L349"></a><span class="ln"> 349</span>    <span class="hljs-title">DataDir</span><span class="hljs-symbol">:</span> string
<a id="L350"></a><span class="ln"> 350</span>  }
<a id="L351"></a><span class="ln"> 351</span>  
<a id="L352"></a><span class="ln"> 352</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DaemonInfoFile</span> <span class="hljs-symbol">=</span>
<a id="L353"></a><span class="ln"> 353</span>    <span class="hljs-comment">/// Indented, keys as written: a person reads this file when a daemon wedges.</span>
<a id="L354"></a><span class="ln"> 354</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> profile <span class="hljs-symbol">=</span> <span class="hljs-title">Json</span>.indented <span class="hljs-title">Json</span>.standard
<a id="L355"></a><span class="ln"> 355</span>  
<a id="L356"></a><span class="ln"> 356</span>    <span class="hljs-keyword">let</span> fileName <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;daemon-info.json&quot;</span>
<a id="L357"></a><span class="ln"> 357</span>  
<a id="L358"></a><span class="ln"> 358</span>    <span class="hljs-comment">/// Absolute path of the daemon-info file inside a data dir.</span>
<a id="L359"></a><span class="ln"> 359</span>    <span class="hljs-keyword">let</span> path (dataDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dataDir, fileName)
<a id="L360"></a><span class="ln"> 360</span>  
<a id="L361"></a><span class="ln"> 361</span>    <span class="hljs-comment">/// Serialize and write, atomically (write-then-move so a reader never</span>
<a id="L362"></a><span class="ln"> 362</span>    <span class="hljs-comment">/// observes a half-written file).</span>
<a id="L363"></a><span class="ln"> 363</span>    <span class="hljs-keyword">let</span> write (dataDir<span class="hljs-symbol">:</span> string) (info<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonInfoFile</span>) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L364"></a><span class="ln"> 364</span>      <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span>(dataDir) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L365"></a><span class="ln"> 365</span>      <span class="hljs-keyword">let</span> target <span class="hljs-symbol">=</span> path dataDir
<a id="L366"></a><span class="ln"> 366</span>      <span class="hljs-keyword">let</span> tmp <span class="hljs-symbol">=</span> target <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.tmp&quot;</span>
<a id="L367"></a><span class="ln"> 367</span>      <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(tmp, <span class="hljs-title">Json</span>.serialize profile info)
<a id="L368"></a><span class="ln"> 368</span>      <span class="hljs-title">File</span>.<span class="hljs-title">Move</span>(tmp, target, <span class="hljs-literal">true</span>)
<a id="L369"></a><span class="ln"> 369</span>  
<a id="L370"></a><span class="ln"> 370</span>    <span class="hljs-comment">/// The file&#39;s text for an info, for a registry entry that is the same document.</span>
<a id="L371"></a><span class="ln"> 371</span>    <span class="hljs-keyword">let</span> render (info<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonInfoFile</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">Json</span>.serialize profile info
<a id="L372"></a><span class="ln"> 372</span>  
<a id="L373"></a><span class="ln"> 373</span>    <span class="hljs-comment">/// Read one daemon-info document. A file that cannot be read or is not a daemon-info is an</span>
<a id="L374"></a><span class="ln"> 374</span>    <span class="hljs-comment">/// `Error` naming the file and why.</span>
<a id="L375"></a><span class="ln"> 375</span>    <span class="hljs-keyword">let</span> read (file<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DaemonInfoFile</span>, <span class="hljs-title">SageFsError</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L376"></a><span class="ln"> 376</span>      <span class="hljs-keyword">try</span>
<a id="L377"></a><span class="ln"> 377</span>        <span class="hljs-title">Json</span>.deserialize<span class="hljs-symbol">&lt;</span><span class="hljs-title">DaemonInfoFile</span><span class="hljs-symbol">&gt;</span> profile (<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span> file)
<a id="L378"></a><span class="ln"> 378</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.mapError (<span class="hljs-keyword">fun</span> error <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SageFsError</span>.<span class="hljs-title">JsonParseError</span>(file, <span class="hljs-title">JsonError</span>.describe error))
<a id="L379"></a><span class="ln"> 379</span>      <span class="hljs-keyword">with</span>
<a id="L380"></a><span class="ln"> 380</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">IOException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">SageFsError</span>.<span class="hljs-title">JsonParseError</span>(file, sprintf <span class="hljs-string">&quot;could not be read: %s&quot;</span> ex.<span class="hljs-title">Message</span>))
<a id="L381"></a><span class="ln"> 381</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">UnauthorizedAccessException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> (<span class="hljs-title">SageFsError</span>.<span class="hljs-title">JsonParseError</span>(file, sprintf <span class="hljs-string">&quot;could not be read: %s&quot;</span> ex.<span class="hljs-title">Message</span>))
<a id="L382"></a><span class="ln"> 382</span>  
<a id="L383"></a><span class="ln"> 383</span>    <span class="hljs-comment">/// `read`, for a caller that treats a file it cannot use as &quot;no daemon here&quot;. The reason goes to</span>
<a id="L384"></a><span class="ln"> 384</span>    <span class="hljs-comment">/// stderr so a skipped file is never silent.</span>
<a id="L385"></a><span class="ln"> 385</span>    <span class="hljs-keyword">let</span> tryReadFile (file<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">DaemonInfoFile</span> option <span class="hljs-symbol">=</span>
<a id="L386"></a><span class="ln"> 386</span>      <span class="hljs-keyword">match</span> read file <span class="hljs-keyword">with</span>
<a id="L387"></a><span class="ln"> 387</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> info <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> info
<a id="L388"></a><span class="ln"> 388</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> error <span class="hljs-symbol">-&gt;</span>
<a id="L389"></a><span class="ln"> 389</span>        eprintfn <span class="hljs-string">&quot;SageFs: skipping a daemon-info file: %s&quot;</span> (<span class="hljs-title">SageFsError</span>.describe error)
<a id="L390"></a><span class="ln"> 390</span>        <span class="hljs-title">None</span>
<a id="L391"></a><span class="ln"> 391</span>  
<a id="L392"></a><span class="ln"> 392</span>    <span class="hljs-keyword">let</span> tryRead (dataDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">DaemonInfoFile</span> option <span class="hljs-symbol">=</span>
<a id="L393"></a><span class="ln"> 393</span>      <span class="hljs-keyword">let</span> p <span class="hljs-symbol">=</span> path dataDir
<a id="L394"></a><span class="ln"> 394</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> p <span class="hljs-keyword">with</span>
<a id="L395"></a><span class="ln"> 395</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L396"></a><span class="ln"> 396</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> tryReadFile p
<a id="L397"></a><span class="ln"> 397</span>  
<a id="L398"></a><span class="ln"> 398</span>    <span class="hljs-keyword">let</span> delete (dataDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L399"></a><span class="ln"> 399</span>      <span class="hljs-keyword">try</span>
<a id="L400"></a><span class="ln"> 400</span>        <span class="hljs-keyword">let</span> p <span class="hljs-symbol">=</span> path dataDir
<a id="L401"></a><span class="ln"> 401</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> p <span class="hljs-keyword">with</span>
<a id="L402"></a><span class="ln"> 402</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">File</span>.<span class="hljs-title">Delete</span> p
<a id="L403"></a><span class="ln"> 403</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L404"></a><span class="ln"> 404</span>      <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L405"></a><span class="ln"> 405</span>  
<a id="L406"></a><span class="ln"> 406</span>  <span class="hljs-comment">// ─── The `~/.SageFs/spawned/` registry, for `sagefs sweep` ────────────────</span>
<a id="L407"></a><span class="ln"> 407</span>  
<a id="L408"></a><span class="ln"> 408</span>  <span class="hljs-comment">/// Directory (under the REAL, un-overridden `~/.SageFs`, not a test&#39;s</span>
<a id="L409"></a><span class="ln"> 409</span>  <span class="hljs-comment">/// isolated `SAGEFS_DATA_DIR`) that every externally-spawned daemon whose</span>
<a id="L410"></a><span class="ln"> 410</span>  <span class="hljs-comment">/// own data dir differs registers a copy of its daemon-info into, so</span>
<a id="L411"></a><span class="ln"> 411</span>  <span class="hljs-comment">/// `sagefs sweep` can find it without scanning the filesystem. Tests</span>
<a id="L412"></a><span class="ln"> 412</span>  <span class="hljs-comment">/// register theirs here by design (spec &#167;10 item 2) — it is how a leaked</span>
<a id="L413"></a><span class="ln"> 413</span>  <span class="hljs-comment">/// test/agent daemon becomes reapable at all.</span>
<a id="L414"></a><span class="ln"> 414</span>  <span class="hljs-keyword">let</span> registryDir (realSageFsDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(realSageFsDir, <span class="hljs-string">&quot;spawned&quot;</span>)
<a id="L415"></a><span class="ln"> 415</span>  
<a id="L416"></a><span class="ln"> 416</span>  <span class="hljs-comment">/// Register (or refresh) a spawned daemon&#39;s info in the shared registry.</span>
<a id="L417"></a><span class="ln"> 417</span>  <span class="hljs-comment">/// A daemon whose own data dir already IS the real `~/.SageFs` needs no</span>
<a id="L418"></a><span class="ln"> 418</span>  <span class="hljs-comment">/// registration — its own `daemon-info.json` is already found there.</span>
<a id="L419"></a><span class="ln"> 419</span>  <span class="hljs-keyword">let</span> registerSpawned (realSageFsDir<span class="hljs-symbol">:</span> string) (info<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonInfoFile</span>) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L420"></a><span class="ln"> 420</span>    <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> registryDir realSageFsDir
<a id="L421"></a><span class="ln"> 421</span>    <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span> dir <span class="hljs-symbol">|&gt;</span> ignore
<a id="L422"></a><span class="ln"> 422</span>    <span class="hljs-keyword">let</span> target <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, sprintf <span class="hljs-string">&quot;%d.json&quot;</span> info.<span class="hljs-title">Pid</span>)
<a id="L423"></a><span class="ln"> 423</span>    <span class="hljs-keyword">let</span> tmp <span class="hljs-symbol">=</span> target <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.tmp&quot;</span>
<a id="L424"></a><span class="ln"> 424</span>    <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllText</span>(tmp, <span class="hljs-title">DaemonInfoFile</span>.render info)
<a id="L425"></a><span class="ln"> 425</span>    <span class="hljs-title">File</span>.<span class="hljs-title">Move</span>(tmp, target, <span class="hljs-literal">true</span>)
<a id="L426"></a><span class="ln"> 426</span>  
<a id="L427"></a><span class="ln"> 427</span>  <span class="hljs-keyword">let</span> unregisterSpawned (realSageFsDir<span class="hljs-symbol">:</span> string) (pid<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L428"></a><span class="ln"> 428</span>    <span class="hljs-keyword">try</span>
<a id="L429"></a><span class="ln"> 429</span>      <span class="hljs-keyword">let</span> f <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(registryDir realSageFsDir, sprintf <span class="hljs-string">&quot;%d.json&quot;</span> pid)
<a id="L430"></a><span class="ln"> 430</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> f <span class="hljs-keyword">with</span>
<a id="L431"></a><span class="ln"> 431</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">File</span>.<span class="hljs-title">Delete</span> f
<a id="L432"></a><span class="ln"> 432</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L433"></a><span class="ln"> 433</span>    <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L434"></a><span class="ln"> 434</span>  
<a id="L435"></a><span class="ln"> 435</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> tryReadRegistryEntry (file<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">DaemonInfoFile</span> option <span class="hljs-symbol">=</span>
<a id="L436"></a><span class="ln"> 436</span>    <span class="hljs-title">DaemonInfoFile</span>.tryReadFile file
<a id="L437"></a><span class="ln"> 437</span>  
<a id="L438"></a><span class="ln"> 438</span>  <span class="hljs-comment">/// Every daemon-info known on this machine: the primary daemon&#39;s own</span>
<a id="L439"></a><span class="ln"> 439</span>  <span class="hljs-comment">/// (directly under `realSageFsDir`) plus every registered spawned daemon</span>
<a id="L440"></a><span class="ln"> 440</span>  <span class="hljs-comment">/// (under `realSageFsDir/spawned/`). Returns the source file path alongside</span>
<a id="L441"></a><span class="ln"> 441</span>  <span class="hljs-comment">/// each entry so a caller can delete/refresh it. Never touches process</span>
<a id="L442"></a><span class="ln"> 442</span>  <span class="hljs-comment">/// ancestry or scans arbitrary directories.</span>
<a id="L443"></a><span class="ln"> 443</span>  <span class="hljs-keyword">let</span> enumerateKnownDaemonInfos (realSageFsDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> <span class="hljs-title">DaemonInfoFile</span>) list <span class="hljs-symbol">=</span>
<a id="L444"></a><span class="ln"> 444</span>    <span class="hljs-keyword">let</span> primary <span class="hljs-symbol">=</span>
<a id="L445"></a><span class="ln"> 445</span>      <span class="hljs-title">DaemonInfoFile</span>.tryRead realSageFsDir
<a id="L446"></a><span class="ln"> 446</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> info <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DaemonInfoFile</span>.path realSageFsDir, info)
<a id="L447"></a><span class="ln"> 447</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.toList
<a id="L448"></a><span class="ln"> 448</span>    <span class="hljs-keyword">let</span> spawned <span class="hljs-symbol">=</span>
<a id="L449"></a><span class="ln"> 449</span>      <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> registryDir realSageFsDir
<a id="L450"></a><span class="ln"> 450</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> dir <span class="hljs-keyword">with</span>
<a id="L451"></a><span class="ln"> 451</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L452"></a><span class="ln"> 452</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L453"></a><span class="ln"> 453</span>        <span class="hljs-title">Directory</span>.<span class="hljs-title">GetFiles</span>(dir, <span class="hljs-string">&quot;*.json&quot;</span>)
<a id="L454"></a><span class="ln"> 454</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.choose (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span> tryReadRegistryEntry f <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> info <span class="hljs-symbol">-&gt;</span> f, info))
<a id="L455"></a><span class="ln"> 455</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L456"></a><span class="ln"> 456</span>    primary <span class="hljs-symbol">@</span> spawned
<a id="L457"></a><span class="ln"> 457</span>  
<a id="L458"></a><span class="ln"> 458</span>  <span class="hljs-comment">// ─── `sagefs sweep` ─────────────────────────────────────────────────────</span>
<a id="L459"></a><span class="ln"> 459</span>  
<a id="L460"></a><span class="ln"> 460</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L461"></a><span class="ln"> 461</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SweepVerdict</span> <span class="hljs-symbol">=</span>
<a id="L462"></a><span class="ln"> 462</span>    <span class="hljs-comment">/// The recorded owner is gone: this daemon is reapable.</span>
<a id="L463"></a><span class="ln"> 463</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Reap</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L464"></a><span class="ln"> 464</span>    <span class="hljs-comment">/// Never touch it — no owner was ever recorded, or the recorded owner is</span>
<a id="L465"></a><span class="ln"> 465</span>    <span class="hljs-comment">/// still alive.</span>
<a id="L466"></a><span class="ln"> 466</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Leave</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L467"></a><span class="ln"> 467</span>  
<a id="L468"></a><span class="ln"> 468</span>  <span class="hljs-comment">/// Pure sweep decision: a daemon is reapable IFF it has a recorded owner</span>
<a id="L469"></a><span class="ln"> 469</span>  <span class="hljs-comment">/// AND that owner is gone. A daemon with no recorded owner (TTL-only, or</span>
<a id="L470"></a><span class="ln"> 470</span>  <span class="hljs-comment">/// neither flag — an interactive `sagefs` a human is using) is never</span>
<a id="L471"></a><span class="ln"> 471</span>  <span class="hljs-comment">/// touched by sweep; that is what makes sweep safe to run unattended.</span>
<a id="L472"></a><span class="ln"> 472</span>  <span class="hljs-comment">/// `isOwnerAlive` is injected so this stays pure and testable — in</span>
<a id="L473"></a><span class="ln"> 473</span>  <span class="hljs-comment">/// production it is `OwnerMonitor.isAlive OwnerMonitor.getProcessById`.</span>
<a id="L474"></a><span class="ln"> 474</span>  <span class="hljs-keyword">let</span> decideSweep
<a id="L475"></a><span class="ln"> 475</span>    (isOwnerAlive<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> int64 option <span class="hljs-symbol">-&gt;</span> bool)
<a id="L476"></a><span class="ln"> 476</span>    (info<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonInfoFile</span>)
<a id="L477"></a><span class="ln"> 477</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">SweepVerdict</span> <span class="hljs-symbol">=</span>
<a id="L478"></a><span class="ln"> 478</span>    <span class="hljs-keyword">match</span> info.<span class="hljs-title">OwnerPid</span> <span class="hljs-keyword">with</span>
<a id="L479"></a><span class="ln"> 479</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SweepVerdict</span>.<span class="hljs-title">Leave</span> <span class="hljs-string">&quot;no recorded owner&quot;</span>
<a id="L480"></a><span class="ln"> 480</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> ownerPid <span class="hljs-symbol">-&gt;</span>
<a id="L481"></a><span class="ln"> 481</span>      <span class="hljs-keyword">match</span> isOwnerAlive ownerPid info.<span class="hljs-title">OwnerStart</span> <span class="hljs-keyword">with</span>
<a id="L482"></a><span class="ln"> 482</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SweepVerdict</span>.<span class="hljs-title">Leave</span> <span class="hljs-string">&quot;recorded owner is still alive&quot;</span>
<a id="L483"></a><span class="ln"> 483</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SweepVerdict</span>.<span class="hljs-title">Reap</span> (sprintf <span class="hljs-string">&quot;recorded owner (pid %d) is gone&quot;</span> ownerPid)
<a id="L484"></a><span class="ln"> 484</span>  
<a id="L485"></a><span class="ln"> 485</span>  <span class="hljs-comment">/// Sweep every known daemon-info and return a verdict for each, alongside</span>
<a id="L486"></a><span class="ln"> 486</span>  <span class="hljs-comment">/// the file it came from. Side effects (killing a process, deleting the</span>
<a id="L487"></a><span class="ln"> 487</span>  <span class="hljs-comment">/// stale file) are the caller&#39;s responsibility — this stays a pure read</span>
<a id="L488"></a><span class="ln"> 488</span>  <span class="hljs-comment">/// over already-loaded `DaemonInfoFile`s plus the injected liveness check.</span>
<a id="L489"></a><span class="ln"> 489</span>  <span class="hljs-keyword">let</span> sweep
<a id="L490"></a><span class="ln"> 490</span>    (isOwnerAlive<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> int64 option <span class="hljs-symbol">-&gt;</span> bool)
<a id="L491"></a><span class="ln"> 491</span>    (realSageFsDir<span class="hljs-symbol">:</span> string)
<a id="L492"></a><span class="ln"> 492</span>    <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> <span class="hljs-title">DaemonInfoFile</span> <span class="hljs-symbol">*</span> <span class="hljs-title">SweepVerdict</span>) list <span class="hljs-symbol">=</span>
<a id="L493"></a><span class="ln"> 493</span>    enumerateKnownDaemonInfos realSageFsDir
<a id="L494"></a><span class="ln"> 494</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (path, info) <span class="hljs-symbol">-&gt;</span> path, info, decideSweep isOwnerAlive info)
<a id="L495"></a><span class="ln"> 495</span>  
</pre></body></html>