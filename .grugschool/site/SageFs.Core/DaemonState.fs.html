<!doctype html><html lang="en" data-theme="day"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/DaemonState.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'night' ? 'night' : 'day'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/DaemonState.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Globalization</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">Json</span>
<a id="L7"></a><span class="ln">   7</span>  
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// Why a daemon gave no start time. Each case says which, so a reader can tell &quot;no daemon here&quot; from</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// &quot;a daemon that will not say&quot;, and so the reason survives to the command output instead of being dropped.</span>
<a id="L10"></a><span class="ln">  10</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">UnreportedStart</span> <span class="hljs-symbol">=</span>
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-comment">/// The daemon-info page answered, but the daemon is too old to send the field.</span>
<a id="L13"></a><span class="ln">  13</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoField</span>
<a id="L14"></a><span class="ln">  14</span>    <span class="hljs-comment">/// The field was there and would not parse.</span>
<a id="L15"></a><span class="ln">  15</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Unparseable</span> <span class="hljs-keyword">of</span> raw<span class="hljs-symbol">:</span> string
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-comment">/// There was no daemon-info document at all, so nothing could be read from it.</span>
<a id="L17"></a><span class="ln">  17</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoDocument</span>
<a id="L18"></a><span class="ln">  18</span>  
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// When the daemon process started, as it reported it. The daemon is a persistent identity: the stdio bridge</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// scopes the sessions it holds to the incarnation that minted them, and that identity is the pid plus this</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// start time. So an unknown start has to be SAID to be unknown rather than filled in with the reader&#39;s own</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// clock — a synthesized &quot;now&quot; makes the same daemon read as a new process on every read.</span>
<a id="L23"></a><span class="ln">  23</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DaemonStart</span> <span class="hljs-symbol">=</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-comment">/// The daemon sent a start time and it parsed.</span>
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Reported</span> <span class="hljs-keyword">of</span> at<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-comment">/// The daemon predates the field, sent something that did not parse, or there was no document to read.</span>
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotReported</span> <span class="hljs-keyword">of</span> <span class="hljs-title">UnreportedStart</span>
<a id="L29"></a><span class="ln">  29</span>  
<a id="L30"></a><span class="ln">  30</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DaemonStart</span> <span class="hljs-symbol">=</span>
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-comment">/// One line for a person: the time, or the reason there is none.</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-keyword">let</span> describe (start<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonStart</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-keyword">match</span> start <span class="hljs-keyword">with</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonStart</span>.<span class="hljs-title">Reported</span> at <span class="hljs-symbol">-&gt;</span> at.<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;o&quot;</span>)
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonStart</span>.<span class="hljs-title">NotReported</span> <span class="hljs-title">UnreportedStart</span>.<span class="hljs-title">NoField</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;unknown (the daemon did not report a start time)&quot;</span>
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonStart</span>.<span class="hljs-title">NotReported</span>(<span class="hljs-title">UnreportedStart</span>.<span class="hljs-title">Unparseable</span> raw) <span class="hljs-symbol">-&gt;</span>
<a id="L38"></a><span class="ln">  38</span>        <span class="hljs-comment">// %A quotes and escapes it: the value is whatever the daemon sent, and it must not reshape the line.</span>
<a id="L39"></a><span class="ln">  39</span>        sprintf <span class="hljs-string">&quot;unknown (&#39;startedAt&#39; %A did not parse as a date)&quot;</span> raw
<a id="L40"></a><span class="ln">  40</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonStart</span>.<span class="hljs-title">NotReported</span> <span class="hljs-title">UnreportedStart</span>.<span class="hljs-title">NoDocument</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;unknown (no daemon-info document was readable)&quot;</span>
<a id="L41"></a><span class="ln">  41</span>  
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DaemonInfo</span> <span class="hljs-symbol">=</span> {
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-title">Pid</span><span class="hljs-symbol">:</span> int
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-title">Port</span><span class="hljs-symbol">:</span> int
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-title">DashboardPort</span><span class="hljs-symbol">:</span> int
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-comment">/// When the daemon process started, as it reported it. `NotReported` when</span>
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-comment">/// the daemon sent nothing usable: an unknown start is said to be unknown,</span>
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-comment">/// never filled in with the reader&#39;s own clock, because that makes the same</span>
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-comment">/// daemon look like a new process on every read.</span>
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-title">StartedAt</span><span class="hljs-symbol">:</span> <span class="hljs-title">DaemonStart</span>
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-title">WorkingDirectory</span><span class="hljs-symbol">:</span> string
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-title">Version</span><span class="hljs-symbol">:</span> string
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-title">ApiVersion</span><span class="hljs-symbol">:</span> int option
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-title">SessionCount</span><span class="hljs-symbol">:</span> int option
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-comment">// Mirrors DaemonInfoContract.ComponentFailures (the field `/api/daemon-info`</span>
<a id="L56"></a><span class="ln">  56</span>    <span class="hljs-comment">// actually sends): non-empty means a component the daemon depends on</span>
<a id="L57"></a><span class="ln">  57</span>    <span class="hljs-comment">// (most commonly the MCP server itself) failed, even though this probe</span>
<a id="L58"></a><span class="ln">  58</span>    <span class="hljs-comment">// succeeded — see that type&#39;s doc comment for why the split matters.</span>
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-comment">// Defaults to `[]` for daemons predating this field.</span>
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-title">ComponentFailures</span><span class="hljs-symbol">:</span> string list
<a id="L61"></a><span class="ln">  61</span>  }
<a id="L62"></a><span class="ln">  62</span>  
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-comment">/// The three states a port can be in, not two. An HTTP probe that gets no</span>
<a id="L64"></a><span class="ln">  64</span>  <span class="hljs-comment">/// answer used to mean &quot;no daemon running&quot; unconditionally — but a daemon</span>
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-comment">/// whose process is alive and holding the port, just not answering (stuck</span>
<a id="L66"></a><span class="ln">  66</span>  <span class="hljs-comment">/// warmup, a deadlocked request pipeline, whatever), reads identically over</span>
<a id="L67"></a><span class="ln">  67</span>  <span class="hljs-comment">/// HTTP to nobody being there at all. `sagefs stop` then printed &quot;No daemon</span>
<a id="L68"></a><span class="ln">  68</span>  <span class="hljs-comment">/// running&quot; while the old process kept the port, and starting a fresh</span>
<a id="L69"></a><span class="ln">  69</span>  <span class="hljs-comment">/// daemon failed to bind right after — the incident this type exists to</span>
<a id="L70"></a><span class="ln">  70</span>  <span class="hljs-comment">/// stop reading as a mystery. `Wedged` carries the pid because that pid is</span>
<a id="L71"></a><span class="ln">  71</span>  <span class="hljs-comment">/// the recovery: it is what `sagefs stop` kills directly once it can no</span>
<a id="L72"></a><span class="ln">  72</span>  <span class="hljs-comment">/// longer expect a graceful HTTP shutdown to work.</span>
<a id="L73"></a><span class="ln">  73</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L74"></a><span class="ln">  74</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DaemonPresence</span> <span class="hljs-symbol">=</span>
<a id="L75"></a><span class="ln">  75</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotRunning</span>
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Running</span> <span class="hljs-keyword">of</span> <span class="hljs-title">DaemonInfo</span>
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Wedged</span> <span class="hljs-keyword">of</span> pid<span class="hljs-symbol">:</span> int
<a id="L78"></a><span class="ln">  78</span>  
<a id="L79"></a><span class="ln">  79</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DaemonPresence</span> <span class="hljs-symbol">=</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-comment">/// A successful HTTP probe always wins. Otherwise, a locally-recorded pid</span>
<a id="L81"></a><span class="ln">  81</span>    <span class="hljs-comment">/// for this exact port (see `DaemonOwnership.DaemonInfoFile`) — valid only</span>
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-comment">/// while that process is still alive — means &quot;wedged&quot;, never &quot;not</span>
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-comment">/// running&quot;. No local pid at all means nobody is here.</span>
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-keyword">let</span> classify (httpProbe<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonInfo</span> option) (wedgedPid<span class="hljs-symbol">:</span> int option) <span class="hljs-symbol">:</span> <span class="hljs-title">DaemonPresence</span> <span class="hljs-symbol">=</span>
<a id="L85"></a><span class="ln">  85</span>      <span class="hljs-keyword">match</span> httpProbe, wedgedPid <span class="hljs-keyword">with</span>
<a id="L86"></a><span class="ln">  86</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> info, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">Running</span> info
<a id="L87"></a><span class="ln">  87</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">Some</span> pid <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">Wedged</span> pid
<a id="L88"></a><span class="ln">  88</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">NotRunning</span>
<a id="L89"></a><span class="ln">  89</span>  
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-comment">/// What `sagefs status` says when there is no daemon to report on, one line each, and what any command that needs</span>
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-comment">/// the daemon (`sagefs call`) says in its place: the same words, so a person is told one thing. Empty for a daemon</span>
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-comment">/// that is running, which has nothing to say about itself being absent.</span>
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-keyword">let</span> unreachableLines (port<span class="hljs-symbol">:</span> int) (presence<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonPresence</span>) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-keyword">match</span> presence <span class="hljs-keyword">with</span>
<a id="L95"></a><span class="ln">  95</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">Running</span> _ <span class="hljs-symbol">-&gt;</span> []
<a id="L96"></a><span class="ln">  96</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">Wedged</span> pid <span class="hljs-symbol">-&gt;</span>
<a id="L97"></a><span class="ln">  97</span>        [ <span class="hljs-string">&quot;SageFs daemon is wedged&quot;</span>
<a id="L98"></a><span class="ln">  98</span>          sprintf <span class="hljs-string">&quot;  PID:        %d&quot;</span> pid
<a id="L99"></a><span class="ln">  99</span>          sprintf <span class="hljs-string">&quot;  Port:       %d&quot;</span> port
<a id="L100"></a><span class="ln"> 100</span>          <span class="hljs-string">&quot;  It is holding the port but has not answered a request.&quot;</span>
<a id="L101"></a><span class="ln"> 101</span>          sprintf <span class="hljs-string">&quot;  Recover it with: sagefs stop --mcp-port %d&quot;</span> port ]
<a id="L102"></a><span class="ln"> 102</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">NotRunning</span> <span class="hljs-symbol">-&gt;</span>
<a id="L103"></a><span class="ln"> 103</span>        [ <span class="hljs-string">&quot;No daemon running&quot;</span>
<a id="L104"></a><span class="ln"> 104</span>          <span class="hljs-string">&quot;&quot;</span>
<a id="L105"></a><span class="ln"> 105</span>          <span class="hljs-string">&quot;  To start one, run `sagefs` in a terminal and leave it there.&quot;</span>
<a id="L106"></a><span class="ln"> 106</span>          <span class="hljs-string">&quot;  Or register it with an agent and let the agent start it:&quot;</span>
<a id="L107"></a><span class="ln"> 107</span>          <span class="hljs-string">&quot;    claude mcp add sagefs -- sagefs mcp&quot;</span>
<a id="L108"></a><span class="ln"> 108</span>          <span class="hljs-string">&quot;  That is local scope (this project only). Add -s user to make it global.&quot;</span>
<a id="L109"></a><span class="ln"> 109</span>          <span class="hljs-string">&quot;  A daemon an agent starts exits when that agent does. More in docs/mcp-tools.md.&quot;</span> ]
<a id="L110"></a><span class="ln"> 110</span>  
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-keyword">let</span> describe <span class="hljs-symbol">=</span>
<a id="L112"></a><span class="ln"> 112</span>      <span class="hljs-keyword">function</span>
<a id="L113"></a><span class="ln"> 113</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">NotRunning</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;no daemon running&quot;</span>
<a id="L114"></a><span class="ln"> 114</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">Running</span> info <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;daemon running (PID %d, port %d)&quot;</span> info.<span class="hljs-title">Pid</span> info.<span class="hljs-title">Port</span>
<a id="L115"></a><span class="ln"> 115</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DaemonPresence</span>.<span class="hljs-title">Wedged</span> pid <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;daemon process %d is holding the port but not answering — it is wedged&quot;</span> pid
<a id="L116"></a><span class="ln"> 116</span>  
<a id="L117"></a><span class="ln"> 117</span>  <span class="hljs-comment">/// How much log a daemon may keep. Finite by construction: a chatty day costs</span>
<a id="L118"></a><span class="ln"> 118</span>  <span class="hljs-comment">/// at most `MaxFileBytes` per file and `RetainedFiles` files in total.</span>
<a id="L119"></a><span class="ln"> 119</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">LogBounds</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">MaxFileBytes</span><span class="hljs-symbol">:</span> int64; <span class="hljs-title">RetainedFiles</span><span class="hljs-symbol">:</span> int }
<a id="L120"></a><span class="ln"> 120</span>  
<a id="L121"></a><span class="ln"> 121</span>  <span class="hljs-comment">/// Where the daemon&#39;s log file lives, and what it is called. Pure: the sink</span>
<a id="L122"></a><span class="ln"> 122</span>  <span class="hljs-comment">/// inserts the date before the extension, and `fileOn` says what that yields,</span>
<a id="L123"></a><span class="ln"> 123</span>  <span class="hljs-comment">/// so the path we print is the file that exists.</span>
<a id="L124"></a><span class="ln"> 124</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DaemonLog</span> <span class="hljs-symbol">=</span>
<a id="L125"></a><span class="ln"> 125</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L126"></a><span class="ln"> 126</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> fileStem <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;mcp-server&quot;</span>
<a id="L127"></a><span class="ln"> 127</span>  
<a id="L128"></a><span class="ln"> 128</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L129"></a><span class="ln"> 129</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> fileExtension <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;.log&quot;</span>
<a id="L130"></a><span class="ln"> 130</span>  
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-comment">/// 50 MB a file, 7 files: at most 350 MB, where the library default was</span>
<a id="L132"></a><span class="ln"> 132</span>    <span class="hljs-comment">/// 1 GiB a day for 31 days.</span>
<a id="L133"></a><span class="ln"> 133</span>    <span class="hljs-keyword">let</span> defaultBounds <span class="hljs-symbol">:</span> <span class="hljs-title">LogBounds</span> <span class="hljs-symbol">=</span>
<a id="L134"></a><span class="ln"> 134</span>      { <span class="hljs-title">MaxFileBytes</span> <span class="hljs-symbol">=</span> <span class="hljs-number">50L</span> <span class="hljs-symbol">*</span> <span class="hljs-number">1024L</span> <span class="hljs-symbol">*</span> <span class="hljs-number">1024L</span>
<a id="L135"></a><span class="ln"> 135</span>        <span class="hljs-title">RetainedFiles</span> <span class="hljs-symbol">=</span> <span class="hljs-number">7</span> }
<a id="L136"></a><span class="ln"> 136</span>  
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-comment">/// Where a non-isolated daemon has always logged, kept so existing users&#39;</span>
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-comment">/// logs stay where they look for them.</span>
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-keyword">let</span> userLogDirectory () <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L140"></a><span class="ln"> 140</span>      <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(<span class="hljs-title">Environment</span>.<span class="hljs-title">GetFolderPath</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">SpecialFolder</span>.<span class="hljs-title">LocalApplicationData</span>, <span class="hljs-string">&quot;SageFs&quot;</span>)
<a id="L141"></a><span class="ln"> 141</span>  
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-comment">/// An isolated daemon logs inside its own data dir, never the user&#39;s.</span>
<a id="L143"></a><span class="ln"> 143</span>    <span class="hljs-keyword">let</span> directory (choice<span class="hljs-symbol">:</span> <span class="hljs-title">DataDirChoice</span>) (userLogDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L144"></a><span class="ln"> 144</span>      <span class="hljs-keyword">match</span> choice <span class="hljs-keyword">with</span>
<a id="L145"></a><span class="ln"> 145</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DataDirChoice</span>.<span class="hljs-title">Isolated</span> dir <span class="hljs-symbol">-&gt;</span> dir
<a id="L146"></a><span class="ln"> 146</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DataDirChoice</span>.<span class="hljs-title">UserDefault</span> <span class="hljs-symbol">-&gt;</span> userLogDir
<a id="L147"></a><span class="ln"> 147</span>  
<a id="L148"></a><span class="ln"> 148</span>    <span class="hljs-comment">/// The path handed to the file sink.</span>
<a id="L149"></a><span class="ln"> 149</span>    <span class="hljs-keyword">let</span> sinkPath (dir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L150"></a><span class="ln"> 150</span>      <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, fileStem <span class="hljs-symbol">+</span> fileExtension)
<a id="L151"></a><span class="ln"> 151</span>  
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-comment">/// The file the sink writes on `day`. A day that outgrows `MaxFileBytes`</span>
<a id="L153"></a><span class="ln"> 153</span>    <span class="hljs-comment">/// rolls to `_001`, `_002`, ... beside it.</span>
<a id="L154"></a><span class="ln"> 154</span>    <span class="hljs-keyword">let</span> fileOn (dir<span class="hljs-symbol">:</span> string) (day<span class="hljs-symbol">:</span> <span class="hljs-title">DateOnly</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L155"></a><span class="ln"> 155</span>      <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, fileStem <span class="hljs-symbol">+</span> day.<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;yyyyMMdd&quot;</span>) <span class="hljs-symbol">+</span> fileExtension)
<a id="L156"></a><span class="ln"> 156</span>  
<a id="L157"></a><span class="ln"> 157</span>    <span class="hljs-comment">/// The roll sequence `name` has on `day`: 0 for the day&#39;s first file, N for</span>
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-comment">/// `_NNN`, and None for anything that is not one of that day&#39;s log files.</span>
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> rollOf (day<span class="hljs-symbol">:</span> <span class="hljs-title">DateOnly</span>) (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> int option <span class="hljs-symbol">=</span>
<a id="L160"></a><span class="ln"> 160</span>      <span class="hljs-keyword">let</span> prefix <span class="hljs-symbol">=</span> fileStem <span class="hljs-symbol">+</span> day.<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;yyyyMMdd&quot;</span>)
<a id="L161"></a><span class="ln"> 161</span>      <span class="hljs-keyword">match</span> name <span class="hljs-symbol">=</span> prefix <span class="hljs-symbol">+</span> fileExtension <span class="hljs-keyword">with</span>
<a id="L162"></a><span class="ln"> 162</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-number">0</span>
<a id="L163"></a><span class="ln"> 163</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L164"></a><span class="ln"> 164</span>        <span class="hljs-keyword">match</span> name.<span class="hljs-title">StartsWith</span>(prefix <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;_&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">&amp;&amp;</span> name.<span class="hljs-title">EndsWith</span>(fileExtension, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-keyword">with</span>
<a id="L165"></a><span class="ln"> 165</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L166"></a><span class="ln"> 166</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L167"></a><span class="ln"> 167</span>          <span class="hljs-keyword">let</span> digits <span class="hljs-symbol">=</span> name.<span class="hljs-title">Substring</span>(prefix.<span class="hljs-title">Length</span> <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>, name.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> prefix.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-</span> fileExtension.<span class="hljs-title">Length</span>)
<a id="L168"></a><span class="ln"> 168</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span> digits <span class="hljs-keyword">with</span>
<a id="L169"></a><span class="ln"> 169</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, n <span class="hljs-keyword">when</span> digits.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">Seq</span>.forall <span class="hljs-title">Char</span>.<span class="hljs-title">IsDigit</span> digits <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> n
<a id="L170"></a><span class="ln"> 170</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L171"></a><span class="ln"> 171</span>  
<a id="L172"></a><span class="ln"> 172</span>    <span class="hljs-comment">/// The file the sink is writing on `day`, given the file names in `dir`: the</span>
<a id="L173"></a><span class="ln"> 173</span>    <span class="hljs-comment">/// highest roll. A day whose first file is already over `MaxFileBytes` (an</span>
<a id="L174"></a><span class="ln"> 174</span>    <span class="hljs-comment">/// upgrade from the unbounded logger leaves exactly that) rolls at startup,</span>
<a id="L175"></a><span class="ln"> 175</span>    <span class="hljs-comment">/// so `fileOn` alone names a file nothing is writing to. With no file for the</span>
<a id="L176"></a><span class="ln"> 176</span>    <span class="hljs-comment">/// day yet, the day&#39;s first, which is where the sink starts.</span>
<a id="L177"></a><span class="ln"> 177</span>    <span class="hljs-keyword">let</span> activeFileOn (dir<span class="hljs-symbol">:</span> string) (day<span class="hljs-symbol">:</span> <span class="hljs-title">DateOnly</span>) (existing<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L178"></a><span class="ln"> 178</span>      <span class="hljs-keyword">match</span> existing <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> name <span class="hljs-symbol">-&gt;</span> rollOf day name <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> roll <span class="hljs-symbol">-&gt;</span> roll, name)) <span class="hljs-keyword">with</span>
<a id="L179"></a><span class="ln"> 179</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> fileOn dir day
<a id="L180"></a><span class="ln"> 180</span>      <span class="hljs-symbol">|</span> rolls <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, rolls <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.maxBy fst <span class="hljs-symbol">|&gt;</span> snd)
<a id="L181"></a><span class="ln"> 181</span>  
<a id="L182"></a><span class="ln"> 182</span>    <span class="hljs-comment">/// This process&#39;s log directory, from SAGEFS_DATA_DIR or the user default.</span>
<a id="L183"></a><span class="ln"> 183</span>    <span class="hljs-keyword">let</span> currentDirectory () <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L184"></a><span class="ln"> 184</span>      directory (<span class="hljs-title">DataDirChoice</span>.current ()) (userLogDirectory ())
<a id="L185"></a><span class="ln"> 185</span>  
<a id="L186"></a><span class="ln"> 186</span>    <span class="hljs-comment">/// The file this process is writing today, as it is on disk right now.</span>
<a id="L187"></a><span class="ln"> 187</span>    <span class="hljs-keyword">let</span> currentFile () <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L188"></a><span class="ln"> 188</span>      <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> currentDirectory ()
<a id="L189"></a><span class="ln"> 189</span>      <span class="hljs-keyword">let</span> names <span class="hljs-symbol">=</span>
<a id="L190"></a><span class="ln"> 190</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span> dir <span class="hljs-keyword">with</span>
<a id="L191"></a><span class="ln"> 191</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">GetFiles</span> dir <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L192"></a><span class="ln"> 192</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L193"></a><span class="ln"> 193</span>      activeFileOn dir (<span class="hljs-title">DateOnly</span>.<span class="hljs-title">FromDateTime</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">Now</span>) names
<a id="L194"></a><span class="ln"> 194</span>  
<a id="L195"></a><span class="ln"> 195</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DaemonState</span> <span class="hljs-symbol">=</span>
<a id="L196"></a><span class="ln"> 196</span>  
<a id="L197"></a><span class="ln"> 197</span>    <span class="hljs-comment">// SAGEFS_DATA_DIR isolates the daemon&#39;s persisted state (manifest, test</span>
<a id="L198"></a><span class="ln"> 198</span>    <span class="hljs-comment">// cache, themes, friction store). Tests use it to avoid polluting and</span>
<a id="L199"></a><span class="ln"> 199</span>    <span class="hljs-comment">// being polluted by the real ~/.SageFs state.</span>
<a id="L200"></a><span class="ln"> 200</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">SageFsDir</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DataDirChoice</span>.dataDirectory ()
<a id="L201"></a><span class="ln"> 201</span>  
<a id="L202"></a><span class="ln"> 202</span>    <span class="hljs-comment">/// Ensure the data dir exists and is owner-only on Unix (roast-9 &#167;8: it held</span>
<a id="L203"></a><span class="ln"> 203</span>    <span class="hljs-comment">/// manifests, the friction db, and cohort ledger under the default umask,</span>
<a id="L204"></a><span class="ln"> 204</span>    <span class="hljs-comment">/// world-readable on a shared machine). Chmods an existing dir too, so a dir</span>
<a id="L205"></a><span class="ln"> 205</span>    <span class="hljs-comment">/// created loosely by any writer is tightened. Best-effort: a failed chmod</span>
<a id="L206"></a><span class="ln"> 206</span>    <span class="hljs-comment">/// never blocks startup.</span>
<a id="L207"></a><span class="ln"> 207</span>    <span class="hljs-keyword">let</span> ensureDataDir () <span class="hljs-symbol">=</span>
<a id="L208"></a><span class="ln"> 208</span>      <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> <span class="hljs-title">SageFsDir</span>
<a id="L209"></a><span class="ln"> 209</span>      <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span> dir <span class="hljs-symbol">|&gt;</span> ignore
<a id="L210"></a><span class="ln"> 210</span>      <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> (<span class="hljs-title">OperatingSystem</span>.<span class="hljs-title">IsWindows</span>()) <span class="hljs-keyword">then</span>
<a id="L211"></a><span class="ln"> 211</span>        <span class="hljs-keyword">try</span>
<a id="L212"></a><span class="ln"> 212</span>          <span class="hljs-title">File</span>.<span class="hljs-title">SetUnixFileMode</span>(dir, <span class="hljs-title">UnixFileMode</span>.<span class="hljs-title">UserRead</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">UnixFileMode</span>.<span class="hljs-title">UserWrite</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">UnixFileMode</span>.<span class="hljs-title">UserExecute</span>)
<a id="L213"></a><span class="ln"> 213</span>        <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L214"></a><span class="ln"> 214</span>  
<a id="L215"></a><span class="ln"> 215</span>    <span class="hljs-keyword">let</span> defaultMcpPort <span class="hljs-symbol">=</span> <span class="hljs-number">37749</span>
<a id="L216"></a><span class="ln"> 216</span>  
<a id="L217"></a><span class="ln"> 217</span>    <span class="hljs-keyword">let</span> isProcessAlive (pid<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L218"></a><span class="ln"> 218</span>      <span class="hljs-keyword">try</span>
<a id="L219"></a><span class="ln"> 219</span>        <span class="hljs-keyword">let</span> p <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Diagnostics</span>.<span class="hljs-title">Process</span>.<span class="hljs-title">GetProcessById</span>(pid)
<a id="L220"></a><span class="ln"> 220</span>        <span class="hljs-keyword">not</span> p.<span class="hljs-title">HasExited</span>
<a id="L221"></a><span class="ln"> 221</span>      <span class="hljs-keyword">with</span>
<a id="L222"></a><span class="ln"> 222</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">ArgumentException</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L223"></a><span class="ln"> 223</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">InvalidOperationException</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L224"></a><span class="ln"> 224</span>  
<a id="L225"></a><span class="ln"> 225</span>    <span class="hljs-keyword">let</span> httpClient <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>.<span class="hljs-title">Http</span>.<span class="hljs-title">HttpClient</span>(<span class="hljs-title">Timeout</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.healthCheck)
<a id="L226"></a><span class="ln"> 226</span>  
<a id="L227"></a><span class="ln"> 227</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> tryGetIntProperty (name<span class="hljs-symbol">:</span> string) (root<span class="hljs-symbol">:</span> <span class="hljs-title">JsonElement</span>) <span class="hljs-symbol">=</span>
<a id="L228"></a><span class="ln"> 228</span>      <span class="hljs-keyword">match</span> root.<span class="hljs-title">TryGetProperty</span>(name) <span class="hljs-keyword">with</span>
<a id="L229"></a><span class="ln"> 229</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, value <span class="hljs-keyword">when</span> value.<span class="hljs-title">ValueKind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">JsonValueKind</span>.<span class="hljs-title">Number</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (value.<span class="hljs-title">GetInt32</span>())
<a id="L230"></a><span class="ln"> 230</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L231"></a><span class="ln"> 231</span>  
<a id="L232"></a><span class="ln"> 232</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> tryGetStringProperty (name<span class="hljs-symbol">:</span> string) (root<span class="hljs-symbol">:</span> <span class="hljs-title">JsonElement</span>) <span class="hljs-symbol">=</span>
<a id="L233"></a><span class="ln"> 233</span>      <span class="hljs-keyword">match</span> root.<span class="hljs-title">TryGetProperty</span>(name) <span class="hljs-keyword">with</span>
<a id="L234"></a><span class="ln"> 234</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, value <span class="hljs-keyword">when</span> value.<span class="hljs-title">ValueKind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">JsonValueKind</span>.<span class="hljs-title">String</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (value.<span class="hljs-title">GetString</span>())
<a id="L235"></a><span class="ln"> 235</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L236"></a><span class="ln"> 236</span>  
<a id="L237"></a><span class="ln"> 237</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> parseStartedAt (root<span class="hljs-symbol">:</span> <span class="hljs-title">JsonElement</span>) <span class="hljs-symbol">=</span>
<a id="L238"></a><span class="ln"> 238</span>      <span class="hljs-keyword">match</span> tryGetStringProperty <span class="hljs-string">&quot;startedAt&quot;</span> root <span class="hljs-keyword">with</span>
<a id="L239"></a><span class="ln"> 239</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> value <span class="hljs-symbol">-&gt;</span>
<a id="L240"></a><span class="ln"> 240</span>        <span class="hljs-comment">// The daemon writes this with the round-trip &quot;o&quot; format, so parse it the same way regardless of the</span>
<a id="L241"></a><span class="ln"> 241</span>        <span class="hljs-comment">// machine&#39;s culture (a comma decimal separator must not turn a valid timestamp into &quot;unknown&quot;).</span>
<a id="L242"></a><span class="ln"> 242</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">TryParse</span>(value, <span class="hljs-title">CultureInfo</span>.<span class="hljs-title">InvariantCulture</span>, <span class="hljs-title">DateTimeStyles</span>.<span class="hljs-title">RoundtripKind</span>) <span class="hljs-keyword">with</span>
<a id="L243"></a><span class="ln"> 243</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, dt <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DaemonStart</span>.<span class="hljs-title">Reported</span>(dt.<span class="hljs-title">ToUniversalTime</span>())
<a id="L244"></a><span class="ln"> 244</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DaemonStart</span>.<span class="hljs-title">NotReported</span>(<span class="hljs-title">UnreportedStart</span>.<span class="hljs-title">Unparseable</span> value)
<a id="L245"></a><span class="ln"> 245</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DaemonStart</span>.<span class="hljs-title">NotReported</span> <span class="hljs-title">UnreportedStart</span>.<span class="hljs-title">NoField</span>
<a id="L246"></a><span class="ln"> 246</span>  
<a id="L247"></a><span class="ln"> 247</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> fallbackInfo mcpPort dashboardPort <span class="hljs-symbol">=</span>
<a id="L248"></a><span class="ln"> 248</span>      { <span class="hljs-title">Pid</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L249"></a><span class="ln"> 249</span>        <span class="hljs-title">Port</span> <span class="hljs-symbol">=</span> mcpPort
<a id="L250"></a><span class="ln"> 250</span>        <span class="hljs-title">DashboardPort</span> <span class="hljs-symbol">=</span> dashboardPort
<a id="L251"></a><span class="ln"> 251</span>        <span class="hljs-title">StartedAt</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DaemonStart</span>.<span class="hljs-title">NotReported</span> <span class="hljs-title">UnreportedStart</span>.<span class="hljs-title">NoDocument</span>
<a id="L252"></a><span class="ln"> 252</span>        <span class="hljs-title">WorkingDirectory</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">CurrentDirectory</span>
<a id="L253"></a><span class="ln"> 253</span>        <span class="hljs-title">Version</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;unknown&quot;</span>
<a id="L254"></a><span class="ln"> 254</span>        <span class="hljs-title">ApiVersion</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L255"></a><span class="ln"> 255</span>        <span class="hljs-title">SessionCount</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L256"></a><span class="ln"> 256</span>        <span class="hljs-title">ComponentFailures</span> <span class="hljs-symbol">=</span> [] }
<a id="L257"></a><span class="ln"> 257</span>  
<a id="L258"></a><span class="ln"> 258</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> tryGetStringArrayProperty (name<span class="hljs-symbol">:</span> string) (root<span class="hljs-symbol">:</span> <span class="hljs-title">JsonElement</span>) <span class="hljs-symbol">:</span> string list <span class="hljs-symbol">=</span>
<a id="L259"></a><span class="ln"> 259</span>      <span class="hljs-keyword">match</span> root.<span class="hljs-title">TryGetProperty</span>(name) <span class="hljs-keyword">with</span>
<a id="L260"></a><span class="ln"> 260</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, value <span class="hljs-keyword">when</span> value.<span class="hljs-title">ValueKind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">JsonValueKind</span>.<span class="hljs-title">Array</span> <span class="hljs-symbol">-&gt;</span>
<a id="L261"></a><span class="ln"> 261</span>        value.<span class="hljs-title">EnumerateArray</span>()
<a id="L262"></a><span class="ln"> 262</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.choose (<span class="hljs-keyword">fun</span> el <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">if</span> el.<span class="hljs-title">ValueKind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">JsonValueKind</span>.<span class="hljs-title">String</span> <span class="hljs-keyword">then</span> <span class="hljs-title">Some</span> (el.<span class="hljs-title">GetString</span>()) <span class="hljs-keyword">else</span> <span class="hljs-title">None</span>)
<a id="L263"></a><span class="ln"> 263</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.ofSeq
<a id="L264"></a><span class="ln"> 264</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> []
<a id="L265"></a><span class="ln"> 265</span>  
<a id="L266"></a><span class="ln"> 266</span>    <span class="hljs-keyword">let</span> tryParseDaemonInfoJson (mcpPort<span class="hljs-symbol">:</span> int) (json<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">DaemonInfo</span> option <span class="hljs-symbol">=</span>
<a id="L267"></a><span class="ln"> 267</span>      <span class="hljs-keyword">try</span>
<a id="L268"></a><span class="ln"> 268</span>        <span class="hljs-keyword">use</span> doc <span class="hljs-symbol">=</span> <span class="hljs-title">JsonDocument</span>.<span class="hljs-title">Parse</span>(json)
<a id="L269"></a><span class="ln"> 269</span>        <span class="hljs-keyword">let</span> root <span class="hljs-symbol">=</span> doc.<span class="hljs-title">RootElement</span>
<a id="L270"></a><span class="ln"> 270</span>        <span class="hljs-keyword">let</span> port <span class="hljs-symbol">=</span>
<a id="L271"></a><span class="ln"> 271</span>          tryGetIntProperty <span class="hljs-string">&quot;mcpPort&quot;</span> root
<a id="L272"></a><span class="ln"> 272</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.orElseWith (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> tryGetIntProperty <span class="hljs-string">&quot;port&quot;</span> root)
<a id="L273"></a><span class="ln"> 273</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue mcpPort
<a id="L274"></a><span class="ln"> 274</span>        <span class="hljs-keyword">let</span> dashboardPort <span class="hljs-symbol">=</span>
<a id="L275"></a><span class="ln"> 275</span>          tryGetIntProperty <span class="hljs-string">&quot;dashboardPort&quot;</span> root
<a id="L276"></a><span class="ln"> 276</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue (port <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>)
<a id="L277"></a><span class="ln"> 277</span>        <span class="hljs-title">Some</span> {
<a id="L278"></a><span class="ln"> 278</span>          <span class="hljs-title">Pid</span> <span class="hljs-symbol">=</span> tryGetIntProperty <span class="hljs-string">&quot;pid&quot;</span> root <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-number">0</span>
<a id="L279"></a><span class="ln"> 279</span>          <span class="hljs-title">Port</span> <span class="hljs-symbol">=</span> port
<a id="L280"></a><span class="ln"> 280</span>          <span class="hljs-title">DashboardPort</span> <span class="hljs-symbol">=</span> dashboardPort
<a id="L281"></a><span class="ln"> 281</span>          <span class="hljs-title">StartedAt</span> <span class="hljs-symbol">=</span> parseStartedAt root
<a id="L282"></a><span class="ln"> 282</span>          <span class="hljs-title">WorkingDirectory</span> <span class="hljs-symbol">=</span> tryGetStringProperty <span class="hljs-string">&quot;workingDirectory&quot;</span> root <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-title">Environment</span>.<span class="hljs-title">CurrentDirectory</span>
<a id="L283"></a><span class="ln"> 283</span>          <span class="hljs-title">Version</span> <span class="hljs-symbol">=</span> tryGetStringProperty <span class="hljs-string">&quot;version&quot;</span> root <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;unknown&quot;</span>
<a id="L284"></a><span class="ln"> 284</span>          <span class="hljs-title">ApiVersion</span> <span class="hljs-symbol">=</span> tryGetIntProperty <span class="hljs-string">&quot;apiVersion&quot;</span> root
<a id="L285"></a><span class="ln"> 285</span>          <span class="hljs-title">SessionCount</span> <span class="hljs-symbol">=</span> tryGetIntProperty <span class="hljs-string">&quot;sessionCount&quot;</span> root
<a id="L286"></a><span class="ln"> 286</span>          <span class="hljs-title">ComponentFailures</span> <span class="hljs-symbol">=</span> tryGetStringArrayProperty <span class="hljs-string">&quot;componentFailures&quot;</span> root
<a id="L287"></a><span class="ln"> 287</span>        }
<a id="L288"></a><span class="ln"> 288</span>      <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L289"></a><span class="ln"> 289</span>        <span class="hljs-title">None</span>
<a id="L290"></a><span class="ln"> 290</span>  
<a id="L291"></a><span class="ln"> 291</span>    <span class="hljs-comment">/// Why a probe of the daemon&#39;s port threw. A refused connection is the</span>
<a id="L292"></a><span class="ln"> 292</span>    <span class="hljs-comment">/// expected answer to &quot;is it running&quot; when it is not, so it is a case of its</span>
<a id="L293"></a><span class="ln"> 293</span>    <span class="hljs-comment">/// own rather than a string to sniff.</span>
<a id="L294"></a><span class="ln"> 294</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L295"></a><span class="ln"> 295</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ProbeFailure</span> <span class="hljs-symbol">=</span>
<a id="L296"></a><span class="ln"> 296</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Refused</span>
<a id="L297"></a><span class="ln"> 297</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unexpected</span> <span class="hljs-keyword">of</span> message<span class="hljs-symbol">:</span> string
<a id="L298"></a><span class="ln"> 298</span>  
<a id="L299"></a><span class="ln"> 299</span>    <span class="hljs-keyword">let</span> classifyProbeFailure (ex<span class="hljs-symbol">:</span> exn) <span class="hljs-symbol">:</span> <span class="hljs-title">ProbeFailure</span> <span class="hljs-symbol">=</span>
<a id="L300"></a><span class="ln"> 300</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> refused (e<span class="hljs-symbol">:</span> exn) <span class="hljs-symbol">=</span>
<a id="L301"></a><span class="ln"> 301</span>        <span class="hljs-keyword">match</span> isNull e <span class="hljs-keyword">with</span>
<a id="L302"></a><span class="ln"> 302</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L303"></a><span class="ln"> 303</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L304"></a><span class="ln"> 304</span>          <span class="hljs-keyword">match</span> e <span class="hljs-keyword">with</span>
<a id="L305"></a><span class="ln"> 305</span>          <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>.<span class="hljs-title">Sockets</span>.<span class="hljs-title">SocketException</span> <span class="hljs-keyword">as</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L306"></a><span class="ln"> 306</span>            s.<span class="hljs-title">SocketErrorCode</span> <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>.<span class="hljs-title">Sockets</span>.<span class="hljs-title">SocketError</span>.<span class="hljs-title">ConnectionRefused</span>
<a id="L307"></a><span class="ln"> 307</span>          <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">AggregateException</span> <span class="hljs-keyword">as</span> a <span class="hljs-symbol">-&gt;</span> a.<span class="hljs-title">InnerExceptions</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.exists refused
<a id="L308"></a><span class="ln"> 308</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> refused e.<span class="hljs-title">InnerException</span>
<a id="L309"></a><span class="ln"> 309</span>      <span class="hljs-keyword">match</span> refused ex <span class="hljs-keyword">with</span>
<a id="L310"></a><span class="ln"> 310</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ProbeFailure</span>.<span class="hljs-title">Refused</span>
<a id="L311"></a><span class="ln"> 311</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ProbeFailure</span>.<span class="hljs-title">Unexpected</span> ex.<span class="hljs-title">Message</span>
<a id="L312"></a><span class="ln"> 312</span>  
<a id="L313"></a><span class="ln"> 313</span>    <span class="hljs-comment">/// What one GET to the daemon said: whether the status was a success, and how to read the body (only the</span>
<a id="L314"></a><span class="ln"> 314</span>    <span class="hljs-comment">/// daemon-info page&#39;s body is ever read).</span>
<a id="L315"></a><span class="ln"> 315</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ProbeReply</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Success</span><span class="hljs-symbol">:</span> bool; <span class="hljs-title">ReadBody</span><span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> }
<a id="L316"></a><span class="ln"> 316</span>  
<a id="L317"></a><span class="ln"> 317</span>    <span class="hljs-comment">/// The real transport: `httpClient`, whose deadline is `Timeouts.healthCheck`.</span>
<a id="L318"></a><span class="ln"> 318</span>    <span class="hljs-keyword">let</span> httpGet (url<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ProbeReply</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> async {
<a id="L319"></a><span class="ln"> 319</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> resp <span class="hljs-symbol">=</span> httpClient.<span class="hljs-title">GetAsync</span> url <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L320"></a><span class="ln"> 320</span>      <span class="hljs-keyword">return</span> { <span class="hljs-title">Success</span> <span class="hljs-symbol">=</span> resp.<span class="hljs-title">IsSuccessStatusCode</span>; <span class="hljs-title">ReadBody</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> resp.<span class="hljs-title">Content</span>.<span class="hljs-title">ReadAsStringAsync</span>() <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span> }
<a id="L321"></a><span class="ln"> 321</span>    }
<a id="L322"></a><span class="ln"> 322</span>  
<a id="L323"></a><span class="ln"> 323</span>    <span class="hljs-comment">/// Probe the daemon&#39;s /api/daemon-info endpoint on the dashboard port.</span>
<a id="L324"></a><span class="ln"> 324</span>    <span class="hljs-comment">/// Falls back to probing /dashboard if /api/daemon-info isn&#39;t available</span>
<a id="L325"></a><span class="ln"> 325</span>    <span class="hljs-comment">/// (e.g. older daemon versions).</span>
<a id="L326"></a><span class="ln"> 326</span>    <span class="hljs-comment">///</span>
<a id="L327"></a><span class="ln"> 327</span>    <span class="hljs-comment">/// The transport is an argument so the decisions below (which page to ask, when a failure is final, when to</span>
<a id="L328"></a><span class="ln"> 328</span>    <span class="hljs-comment">/// fall back) can be proven without a socket. A test that stands up a listener and reads it back through</span>
<a id="L329"></a><span class="ln"> 329</span>    <span class="hljs-comment">/// `httpClient` is racing `Timeouts.healthCheck` against whatever else its process is running.</span>
<a id="L330"></a><span class="ln"> 330</span>    <span class="hljs-keyword">let</span> probeDaemonWith (get<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ProbeReply</span><span class="hljs-symbol">&gt;</span>) (mcpPort<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DaemonInfo</span> option<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> async {
<a id="L331"></a><span class="ln"> 331</span>      <span class="hljs-keyword">let</span> dashboardPort <span class="hljs-symbol">=</span> mcpPort <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L332"></a><span class="ln"> 332</span>      <span class="hljs-keyword">try</span>
<a id="L333"></a><span class="ln"> 333</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> resp <span class="hljs-symbol">=</span> get (sprintf <span class="hljs-string">&quot;http://localhost:%d/api/daemon-info&quot;</span> dashboardPort)
<a id="L334"></a><span class="ln"> 334</span>        <span class="hljs-keyword">match</span> resp.<span class="hljs-title">Success</span> <span class="hljs-keyword">with</span>
<a id="L335"></a><span class="ln"> 335</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L336"></a><span class="ln"> 336</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> json <span class="hljs-symbol">=</span> resp.<span class="hljs-title">ReadBody</span> ()
<a id="L337"></a><span class="ln"> 337</span>          <span class="hljs-keyword">return</span> tryParseDaemonInfoJson mcpPort json
<a id="L338"></a><span class="ln"> 338</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L339"></a><span class="ln"> 339</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> fallbackResp <span class="hljs-symbol">=</span> get (sprintf <span class="hljs-string">&quot;http://localhost:%d/dashboard&quot;</span> dashboardPort)
<a id="L340"></a><span class="ln"> 340</span>          <span class="hljs-keyword">match</span> fallbackResp.<span class="hljs-title">Success</span> <span class="hljs-keyword">with</span>
<a id="L341"></a><span class="ln"> 341</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L342"></a><span class="ln"> 342</span>            <span class="hljs-keyword">return</span> <span class="hljs-title">Some</span> (fallbackInfo mcpPort dashboardPort)
<a id="L343"></a><span class="ln"> 343</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">None</span>
<a id="L344"></a><span class="ln"> 344</span>      <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L345"></a><span class="ln"> 345</span>        <span class="hljs-keyword">match</span> classifyProbeFailure ex <span class="hljs-keyword">with</span>
<a id="L346"></a><span class="ln"> 346</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ProbeFailure</span>.<span class="hljs-title">Refused</span> <span class="hljs-symbol">-&gt;</span>
<a id="L347"></a><span class="ln"> 347</span>          <span class="hljs-comment">// Nothing is listening. That is the answer, not a fault, and the</span>
<a id="L348"></a><span class="ln"> 348</span>          <span class="hljs-comment">// fallback would knock on the same port and get the same answer.</span>
<a id="L349"></a><span class="ln"> 349</span>          <span class="hljs-keyword">return</span> <span class="hljs-title">None</span>
<a id="L350"></a><span class="ln"> 350</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ProbeFailure</span>.<span class="hljs-title">Unexpected</span> message <span class="hljs-symbol">-&gt;</span>
<a id="L351"></a><span class="ln"> 351</span>          <span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[DaemonState] MCP status probe failed on port %d: %s&quot;</span> mcpPort message
<a id="L352"></a><span class="ln"> 352</span>          <span class="hljs-keyword">try</span>
<a id="L353"></a><span class="ln"> 353</span>            <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> fallbackResp <span class="hljs-symbol">=</span> get (sprintf <span class="hljs-string">&quot;http://localhost:%d/dashboard&quot;</span> dashboardPort)
<a id="L354"></a><span class="ln"> 354</span>            <span class="hljs-keyword">match</span> fallbackResp.<span class="hljs-title">Success</span> <span class="hljs-keyword">with</span>
<a id="L355"></a><span class="ln"> 355</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L356"></a><span class="ln"> 356</span>              <span class="hljs-keyword">return</span> <span class="hljs-title">Some</span> (fallbackInfo mcpPort dashboardPort)
<a id="L357"></a><span class="ln"> 357</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">None</span>
<a id="L358"></a><span class="ln"> 358</span>          <span class="hljs-keyword">with</span> ex2 <span class="hljs-symbol">-&gt;</span>
<a id="L359"></a><span class="ln"> 359</span>            <span class="hljs-keyword">match</span> classifyProbeFailure ex2 <span class="hljs-keyword">with</span>
<a id="L360"></a><span class="ln"> 360</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ProbeFailure</span>.<span class="hljs-title">Refused</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-title">None</span>
<a id="L361"></a><span class="ln"> 361</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">ProbeFailure</span>.<span class="hljs-title">Unexpected</span> message2 <span class="hljs-symbol">-&gt;</span>
<a id="L362"></a><span class="ln"> 362</span>              <span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[DaemonState] Dashboard fallback also failed on port %d: %s&quot;</span> dashboardPort message2
<a id="L363"></a><span class="ln"> 363</span>              <span class="hljs-keyword">return</span> <span class="hljs-title">None</span>
<a id="L364"></a><span class="ln"> 364</span>    }
<a id="L365"></a><span class="ln"> 365</span>  
<a id="L366"></a><span class="ln"> 366</span>    <span class="hljs-keyword">let</span> probeDaemonHttpAsync (mcpPort<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DaemonInfo</span> option<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> probeDaemonWith httpGet mcpPort
<a id="L367"></a><span class="ln"> 367</span>  
<a id="L368"></a><span class="ln"> 368</span>    <span class="hljs-comment">/// Synchronous wrapper for the CLI commands, whose `main` has nothing else running on the pool to starve; the daemon</span>
<a id="L369"></a><span class="ln"> 369</span>    <span class="hljs-comment">/// and every other async caller use `probeDaemonHttpAsync`.</span>
<a id="L370"></a><span class="ln"> 370</span>    <span class="hljs-keyword">let</span> probeDaemonHttp (mcpPort<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">DaemonInfo</span> option <span class="hljs-symbol">=</span>
<a id="L371"></a><span class="ln"> 371</span>      probeDaemonHttpAsync mcpPort <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">RunSynchronously</span>
<a id="L372"></a><span class="ln"> 372</span>  
<a id="L373"></a><span class="ln"> 373</span>    <span class="hljs-comment">/// Detect a running daemon by probing the default port via HTTP.</span>
<a id="L374"></a><span class="ln"> 374</span>    <span class="hljs-keyword">let</span> readAsync () <span class="hljs-symbol">=</span> probeDaemonHttpAsync defaultMcpPort
<a id="L375"></a><span class="ln"> 375</span>    <span class="hljs-keyword">let</span> read () <span class="hljs-symbol">=</span> probeDaemonHttp defaultMcpPort
<a id="L376"></a><span class="ln"> 376</span>  
<a id="L377"></a><span class="ln"> 377</span>    <span class="hljs-comment">/// Detect a running daemon on a specific MCP port.</span>
<a id="L378"></a><span class="ln"> 378</span>    <span class="hljs-keyword">let</span> readOnPort (mcpPort<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span> probeDaemonHttp mcpPort
<a id="L379"></a><span class="ln"> 379</span>  
<a id="L380"></a><span class="ln"> 380</span>    <span class="hljs-comment">/// Request graceful shutdown via the dashboard API.</span>
<a id="L381"></a><span class="ln"> 381</span>    <span class="hljs-keyword">let</span> shutdownClient <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">System</span>.<span class="hljs-title">Net</span>.<span class="hljs-title">Http</span>.<span class="hljs-title">HttpClient</span>(<span class="hljs-title">Timeout</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Timeouts</span>.shutdownHttpClient)
<a id="L382"></a><span class="ln"> 382</span>  
<a id="L383"></a><span class="ln"> 383</span>    <span class="hljs-keyword">let</span> requestShutdownAsync (mcpPort<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span> async {
<a id="L384"></a><span class="ln"> 384</span>      <span class="hljs-keyword">let</span> dashboardPort <span class="hljs-symbol">=</span> mcpPort <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L385"></a><span class="ln"> 385</span>      <span class="hljs-keyword">try</span>
<a id="L386"></a><span class="ln"> 386</span>        <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> resp <span class="hljs-symbol">=</span>
<a id="L387"></a><span class="ln"> 387</span>          shutdownClient.<span class="hljs-title">PostAsync</span>(sprintf <span class="hljs-string">&quot;http://localhost:%d/api/shutdown&quot;</span> dashboardPort, <span class="hljs-keyword">null</span>)
<a id="L388"></a><span class="ln"> 388</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L389"></a><span class="ln"> 389</span>        <span class="hljs-keyword">return</span> resp.<span class="hljs-title">IsSuccessStatusCode</span>
<a id="L390"></a><span class="ln"> 390</span>      <span class="hljs-keyword">with</span> ex <span class="hljs-symbol">-&gt;</span>
<a id="L391"></a><span class="ln"> 391</span>        <span class="hljs-title">Utils</span>.<span class="hljs-title">Log</span>.warn <span class="hljs-string">&quot;[DaemonState] Shutdown request to port %d failed: %s&quot;</span> mcpPort ex.<span class="hljs-title">Message</span>
<a id="L392"></a><span class="ln"> 392</span>        <span class="hljs-keyword">return</span> <span class="hljs-literal">false</span>
<a id="L393"></a><span class="ln"> 393</span>    }
<a id="L394"></a><span class="ln"> 394</span>  
<a id="L395"></a><span class="ln"> 395</span>    <span class="hljs-comment">/// Synchronous for `sagefs stop`, a CLI `main` with nothing else on the pool to starve.</span>
<a id="L396"></a><span class="ln"> 396</span>    <span class="hljs-keyword">let</span> requestShutdown (mcpPort<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L397"></a><span class="ln"> 397</span>      requestShutdownAsync mcpPort <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">RunSynchronously</span>
<a id="L398"></a><span class="ln"> 398</span>  
</pre></body></html>