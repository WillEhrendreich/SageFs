<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/SessionAccess.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/SessionAccess.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Affordances</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">MemberTable</span>
<a id="L5"></a><span class="ln">   5</span>  
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">// ── Who may do a harmful thing: three lists, one decision each ───────────────────────────────────────────</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">//</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">// This comment is the one place that says how the three fit together.</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">//</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">//   `Affordances.destructiveTools`    Information. Published on `tools/list` as MCP&#39;s `destructiveHint`, so a client</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">//                                     knows what it is holding and may keep a prompt of its own. It decides nothing here.</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">//   `Affordances.confirmationLosses`  The one prompt. A tool in it asks a person, naming what it takes away. Only</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">//                                     `manage_local_data` is in it, because it acts on no session and an agent has no</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">//                                     reason to call it mid-task (`ConfirmationPolicy.decide`).</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">//   `SessionAccess` (this file)       The one refusal. The five calls that stop or restart a session (`SessionAction`)</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">//                                     are refused to a bound member that did not make the session, unless it is the</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">//                                     conductor of the cohort the session sits in or the operator. Nobody is asked.</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-comment">//</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">// A tool that is in `destructiveTools` and in neither of the other two is only labelled. `SessionAccessTests` holds</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">// every `SessionAction`&#39;s tool to `destructiveTools`, so the refusal never guards a tool the client was not told about.</span>
<a id="L21"></a><span class="ln">  21</span>  
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// Who is asking to act on a session, as far as one decision needs to know.</span>
<a id="L23"></a><span class="ln">  23</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SessionCaller</span> <span class="hljs-symbol">=</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-comment">/// The daemon&#39;s operator credential is on the request.</span>
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Operator</span>
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-comment">/// The conductor of the cohort the session sits in.</span>
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Conductor</span> <span class="hljs-keyword">of</span> <span class="hljs-title">MemberId</span>
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-comment">/// A bound member (a token, a client key or a connection) that holds no seat of authority over the session.</span>
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Member</span> <span class="hljs-keyword">of</span> <span class="hljs-title">MemberId</span>
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-comment">/// The call is on no bound identity: the dashboard, an editor over HTTP, the CLI, a test.</span>
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Unbound</span>
<a id="L33"></a><span class="ln">  33</span>  
<a id="L34"></a><span class="ln">  34</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SessionCaller</span> <span class="hljs-symbol">=</span>
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-comment">/// Pure: who is calling, from whether the operator credential is on the request, the identity the call is bound to</span>
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-comment">/// (None when it is bound to none), and that identity&#39;s authority in the cohort the session sits in. Only the</span>
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-comment">/// conductor&#39;s own id makes a caller the conductor: a bound member that is not in the cohort is an ordinary member.</span>
<a id="L38"></a><span class="ln">  38</span>    <span class="hljs-keyword">let</span> resolve (operator<span class="hljs-symbol">:</span> bool) (bound<span class="hljs-symbol">:</span> <span class="hljs-title">MemberId</span> option) (authority<span class="hljs-symbol">:</span> <span class="hljs-title">Cohort</span>.<span class="hljs-title">Authority</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SessionCaller</span> <span class="hljs-symbol">=</span>
<a id="L39"></a><span class="ln">  39</span>      <span class="hljs-keyword">match</span> operator, bound <span class="hljs-keyword">with</span>
<a id="L40"></a><span class="ln">  40</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionCaller</span>.<span class="hljs-title">Operator</span>
<a id="L41"></a><span class="ln">  41</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionCaller</span>.<span class="hljs-title">Unbound</span>
<a id="L42"></a><span class="ln">  42</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-title">Some</span> who <span class="hljs-symbol">-&gt;</span>
<a id="L43"></a><span class="ln">  43</span>        <span class="hljs-keyword">match</span> authority <span class="hljs-keyword">with</span>
<a id="L44"></a><span class="ln">  44</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Cohort</span>.<span class="hljs-title">Authority</span>.<span class="hljs-title">Conductor</span> conductor <span class="hljs-keyword">when</span> conductor <span class="hljs-symbol">=</span> who <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionCaller</span>.<span class="hljs-title">Conductor</span> who
<a id="L45"></a><span class="ln">  45</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Cohort</span>.<span class="hljs-title">Authority</span>.<span class="hljs-title">Conductor</span> _
<a id="L46"></a><span class="ln">  46</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Cohort</span>.<span class="hljs-title">Authority</span>.<span class="hljs-title">Member</span> _
<a id="L47"></a><span class="ln">  47</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Cohort</span>.<span class="hljs-title">Authority</span>.<span class="hljs-title">Anonymous</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionCaller</span>.<span class="hljs-title">Member</span> who
<a id="L48"></a><span class="ln">  48</span>  
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-comment">/// Who made a session, as far as the daemon remembers. The record lives in memory, so a session made from the dashboard</span>
<a id="L50"></a><span class="ln">  50</span>  <span class="hljs-comment">/// or the CLI has none, and neither has one a restarted daemon resumed.</span>
<a id="L51"></a><span class="ln">  51</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SessionMaker</span> <span class="hljs-symbol">=</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">MadeBy</span> <span class="hljs-keyword">of</span> <span class="hljs-title">MemberId</span>
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoRecord</span>
<a id="L55"></a><span class="ln">  55</span>  
<a id="L56"></a><span class="ln">  56</span>  <span class="hljs-comment">/// Why a call may act, so a test (and a log line) can tell the reasons apart.</span>
<a id="L57"></a><span class="ln">  57</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L58"></a><span class="ln">  58</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">AccessReason</span> <span class="hljs-symbol">=</span>
<a id="L59"></a><span class="ln">  59</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ByOperator</span>
<a id="L60"></a><span class="ln">  60</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ByConductor</span>
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ByMaker</span>
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-comment">/// The daemon has no record of a maker, so no other member&#39;s session is at stake.</span>
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoMakerOnRecord</span>
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-comment">/// The call is on no bound identity, so there is no member to compare.</span>
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NotOnAConnection</span>
<a id="L66"></a><span class="ln">  66</span>  
<a id="L67"></a><span class="ln">  67</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L68"></a><span class="ln">  68</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SessionAccess</span> <span class="hljs-symbol">=</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Allowed</span> <span class="hljs-keyword">of</span> <span class="hljs-title">AccessReason</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-comment">/// A bound member that is not the maker, the conductor or the operator. Carries the maker, so the refusal can name it.</span>
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Refused</span> <span class="hljs-keyword">of</span> maker<span class="hljs-symbol">:</span> <span class="hljs-title">MemberId</span>
<a id="L72"></a><span class="ln">  72</span>  
<a id="L73"></a><span class="ln">  73</span>  <span class="hljs-comment">/// The calls the rule guards: the ones that stop or restart a session someone else may be working in.</span>
<a id="L74"></a><span class="ln">  74</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L75"></a><span class="ln">  75</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SessionAction</span> <span class="hljs-symbol">=</span>
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Stop</span>
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Reset</span>
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HardReset</span>
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SwitchWorkflow</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">StopApp</span>
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SessionAction</span> <span class="hljs-symbol">=</span>
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-keyword">let</span> all <span class="hljs-symbol">:</span> <span class="hljs-title">SessionAction</span> list <span class="hljs-symbol">=</span>
<a id="L84"></a><span class="ln">  84</span>      [ <span class="hljs-title">SessionAction</span>.<span class="hljs-title">Stop</span>; <span class="hljs-title">SessionAction</span>.<span class="hljs-title">Reset</span>; <span class="hljs-title">SessionAction</span>.<span class="hljs-title">HardReset</span>; <span class="hljs-title">SessionAction</span>.<span class="hljs-title">SwitchWorkflow</span>; <span class="hljs-title">SessionAction</span>.<span class="hljs-title">StopApp</span> ]
<a id="L85"></a><span class="ln">  85</span>  
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-comment">/// The MCP tool each action is. One exhaustive function, so a new action cannot be added without naming its tool.</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-keyword">let</span> toolName (action<span class="hljs-symbol">:</span> <span class="hljs-title">SessionAction</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">ToolName</span> <span class="hljs-symbol">=</span>
<a id="L88"></a><span class="ln">  88</span>      <span class="hljs-keyword">match</span> action <span class="hljs-keyword">with</span>
<a id="L89"></a><span class="ln">  89</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionAction</span>.<span class="hljs-title">Stop</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ToolName</span>.<span class="hljs-title">StopSession</span>
<a id="L90"></a><span class="ln">  90</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionAction</span>.<span class="hljs-title">Reset</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ToolName</span>.<span class="hljs-title">ResetFsiSession</span>
<a id="L91"></a><span class="ln">  91</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionAction</span>.<span class="hljs-title">HardReset</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ToolName</span>.<span class="hljs-title">HardResetFsiSession</span>
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionAction</span>.<span class="hljs-title">SwitchWorkflow</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ToolName</span>.<span class="hljs-title">SwitchWorkflow</span>
<a id="L93"></a><span class="ln">  93</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionAction</span>.<span class="hljs-title">StopApp</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ToolName</span>.<span class="hljs-title">StopApp</span>
<a id="L94"></a><span class="ln">  94</span>  
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-comment">/// The guarded action a tool is, or None for every other tool.</span>
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-keyword">let</span> ofTool (tool<span class="hljs-symbol">:</span> <span class="hljs-title">ToolName</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SessionAction</span> option <span class="hljs-symbol">=</span> all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> action <span class="hljs-symbol">-&gt;</span> toolName action <span class="hljs-symbol">=</span> tool)
<a id="L97"></a><span class="ln">  97</span>  
<a id="L98"></a><span class="ln">  98</span>    <span class="hljs-comment">/// What the caller was trying to do, in a verb phrase that ends in the session.</span>
<a id="L99"></a><span class="ln">  99</span>    <span class="hljs-keyword">let</span> verb (action<span class="hljs-symbol">:</span> <span class="hljs-title">SessionAction</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-keyword">match</span> action <span class="hljs-keyword">with</span>
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionAction</span>.<span class="hljs-title">Stop</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;stop&quot;</span>
<a id="L102"></a><span class="ln"> 102</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionAction</span>.<span class="hljs-title">Reset</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;reset&quot;</span>
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionAction</span>.<span class="hljs-title">HardReset</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;hard-reset&quot;</span>
<a id="L104"></a><span class="ln"> 104</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionAction</span>.<span class="hljs-title">SwitchWorkflow</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;switch the workflow of&quot;</span>
<a id="L105"></a><span class="ln"> 105</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionAction</span>.<span class="hljs-title">StopApp</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;stop the app of&quot;</span>
<a id="L106"></a><span class="ln"> 106</span>  
<a id="L107"></a><span class="ln"> 107</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SessionAccess</span> <span class="hljs-symbol">=</span>
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-comment">/// The status a refused HTTP call answers with: the caller is known and not allowed.</span>
<a id="L109"></a><span class="ln"> 109</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">ForbiddenStatus</span> <span class="hljs-symbol">=</span> <span class="hljs-number">403</span>
<a id="L111"></a><span class="ln"> 111</span>  
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-comment">/// The rule, in one place. The operator may always act, and so may a call on no bound identity (the dashboard and the</span>
<a id="L113"></a><span class="ln"> 113</span>    <span class="hljs-comment">/// CLI have no member to compare). A session with no maker on record is nobody else&#39;s. Past those, the conductor of</span>
<a id="L114"></a><span class="ln"> 114</span>    <span class="hljs-comment">/// the cohort and the maker may act, and a different bound member may not.</span>
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-keyword">let</span> decide (maker<span class="hljs-symbol">:</span> <span class="hljs-title">SessionMaker</span>) (caller<span class="hljs-symbol">:</span> <span class="hljs-title">SessionCaller</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SessionAccess</span> <span class="hljs-symbol">=</span>
<a id="L116"></a><span class="ln"> 116</span>      <span class="hljs-keyword">match</span> caller, maker <span class="hljs-keyword">with</span>
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionCaller</span>.<span class="hljs-title">Operator</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionAccess</span>.<span class="hljs-title">Allowed</span> <span class="hljs-title">AccessReason</span>.<span class="hljs-title">ByOperator</span>
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionCaller</span>.<span class="hljs-title">Unbound</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionAccess</span>.<span class="hljs-title">Allowed</span> <span class="hljs-title">AccessReason</span>.<span class="hljs-title">NotOnAConnection</span>
<a id="L119"></a><span class="ln"> 119</span>      <span class="hljs-symbol">|</span> _, <span class="hljs-title">SessionMaker</span>.<span class="hljs-title">NoRecord</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionAccess</span>.<span class="hljs-title">Allowed</span> <span class="hljs-title">AccessReason</span>.<span class="hljs-title">NoMakerOnRecord</span>
<a id="L120"></a><span class="ln"> 120</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionCaller</span>.<span class="hljs-title">Conductor</span> _, <span class="hljs-title">SessionMaker</span>.<span class="hljs-title">MadeBy</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionAccess</span>.<span class="hljs-title">Allowed</span> <span class="hljs-title">AccessReason</span>.<span class="hljs-title">ByConductor</span>
<a id="L121"></a><span class="ln"> 121</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionCaller</span>.<span class="hljs-title">Member</span> who, <span class="hljs-title">SessionMaker</span>.<span class="hljs-title">MadeBy</span> owner <span class="hljs-keyword">when</span> who <span class="hljs-symbol">=</span> owner <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionAccess</span>.<span class="hljs-title">Allowed</span> <span class="hljs-title">AccessReason</span>.<span class="hljs-title">ByMaker</span>
<a id="L122"></a><span class="ln"> 122</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionCaller</span>.<span class="hljs-title">Member</span> _, <span class="hljs-title">SessionMaker</span>.<span class="hljs-title">MadeBy</span> owner <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SessionAccess</span>.<span class="hljs-title">Refused</span> owner
<a id="L123"></a><span class="ln"> 123</span>  
<a id="L124"></a><span class="ln"> 124</span>    <span class="hljs-comment">/// What a refusal says happened, and what the caller can do next: the three people who may act, and a session of the</span>
<a id="L125"></a><span class="ln"> 125</span>    <span class="hljs-comment">/// caller&#39;s own. It is the same error `RouteGate` and `ToolAuthorityGate` refuse with (an authority refusal: a reason</span>
<a id="L126"></a><span class="ln"> 126</span>    <span class="hljs-comment">/// and a next action), so every client that reads those reads this one.</span>
<a id="L127"></a><span class="ln"> 127</span>    <span class="hljs-keyword">let</span> refusal (action<span class="hljs-symbol">:</span> <span class="hljs-title">SessionAction</span>) (sessionId<span class="hljs-symbol">:</span> string) (maker<span class="hljs-symbol">:</span> <span class="hljs-title">MemberId</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">SageFsError</span> <span class="hljs-symbol">=</span>
<a id="L128"></a><span class="ln"> 128</span>      <span class="hljs-keyword">let</span> reason <span class="hljs-symbol">=</span>
<a id="L129"></a><span class="ln"> 129</span>        sprintf
<a id="L130"></a><span class="ln"> 130</span>          <span class="hljs-string">&quot;session &#39;%s&#39; was made by another member (%s). Only its maker, the conductor of its cohort or the operator may %s it.&quot;</span>
<a id="L131"></a><span class="ln"> 131</span>          sessionId
<a id="L132"></a><span class="ln"> 132</span>          (<span class="hljs-title">MemberId</span>.display maker)
<a id="L133"></a><span class="ln"> 133</span>          (<span class="hljs-title">SessionAction</span>.verb action)
<a id="L134"></a><span class="ln"> 134</span>      <span class="hljs-keyword">let</span> next <span class="hljs-symbol">=</span>
<a id="L135"></a><span class="ln"> 135</span>        sprintf
<a id="L136"></a><span class="ln"> 136</span>          <span class="hljs-string">&quot;Ask the maker (%s) to do it, ask the cohort conductor to, or have the operator call it with the operator credential (SAGEFS_OPERATOR_TOKEN). To work on your own, create a session with create_project_session and use that one.&quot;</span>
<a id="L137"></a><span class="ln"> 137</span>          (<span class="hljs-title">MemberId</span>.display maker)
<a id="L138"></a><span class="ln"> 138</span>      <span class="hljs-title">SageFsError</span>.<span class="hljs-title">CohortActionFailed</span>(reason, next)
<a id="L139"></a><span class="ln"> 139</span>  
</pre></body></html>