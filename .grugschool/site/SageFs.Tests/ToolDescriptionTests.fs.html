<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Tests/ToolDescriptionTests.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Tests/ToolDescriptionTests.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">ToolDescriptionTests</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Flip</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">VerifyExpecto</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">VerifyTests</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">ComponentModel</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Reflection</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">McpTools</span>
<a id="L12"></a><span class="ln">  12</span>  
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-keyword">let</span> verifyText name (value<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L14"></a><span class="ln">  14</span>    <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">TestInfrastructure</span>.<span class="hljs-title">Snapshots</span>.verify <span class="hljs-string">&quot;ToolDescriptionTests&quot;</span> name <span class="hljs-string">&quot;txt&quot;</span> value
<a id="L15"></a><span class="ln">  15</span>  
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// Extract all [&lt;Description&gt;] attributes from MCP tool methods</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-keyword">let</span> toolDescriptions <span class="hljs-symbol">=</span>
<a id="L18"></a><span class="ln">  18</span>    typeof<span class="hljs-symbol">&lt;</span><span class="hljs-title">SageFsTools</span><span class="hljs-symbol">&gt;</span>.<span class="hljs-title">GetMethods</span>(<span class="hljs-title">BindingFlags</span>.<span class="hljs-title">Instance</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">BindingFlags</span>.<span class="hljs-title">Public</span>)
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.choose (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span>
<a id="L20"></a><span class="ln">  20</span>      m.<span class="hljs-title">GetCustomAttribute</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DescriptionAttribute</span><span class="hljs-symbol">&gt;</span>()
<a id="L21"></a><span class="ln">  21</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.ofObj
<a id="L22"></a><span class="ln">  22</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> attr <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">Name</span>, attr.<span class="hljs-title">Description</span>))
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L24"></a><span class="ln">  24</span>  
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-keyword">let</span> registeredToolDescriptions <span class="hljs-symbol">=</span>
<a id="L26"></a><span class="ln">  26</span>    typeof<span class="hljs-symbol">&lt;</span><span class="hljs-title">SageFsTools</span><span class="hljs-symbol">&gt;</span>.<span class="hljs-title">GetMethods</span>(<span class="hljs-title">BindingFlags</span>.<span class="hljs-title">Instance</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">BindingFlags</span>.<span class="hljs-title">Public</span>)
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span>
<a id="L28"></a><span class="ln">  28</span>      m.<span class="hljs-title">GetCustomAttributes</span>(<span class="hljs-literal">true</span>)
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.exists (<span class="hljs-keyword">fun</span> attr <span class="hljs-symbol">-&gt;</span> attr.<span class="hljs-title">GetType</span>().<span class="hljs-title">Name</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;McpServerToolAttribute&quot;</span>))
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.choose (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span>
<a id="L31"></a><span class="ln">  31</span>      m.<span class="hljs-title">GetCustomAttribute</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DescriptionAttribute</span><span class="hljs-symbol">&gt;</span>()
<a id="L32"></a><span class="ln">  32</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.ofObj
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> attr <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">Name</span>, attr.<span class="hljs-title">Description</span>))
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L35"></a><span class="ln">  35</span>  
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">/// Registered MCP tool methods (those carrying [&lt;McpServerTool&gt;])</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-keyword">let</span> registeredToolMethods <span class="hljs-symbol">=</span>
<a id="L38"></a><span class="ln">  38</span>    typeof<span class="hljs-symbol">&lt;</span><span class="hljs-title">SageFsTools</span><span class="hljs-symbol">&gt;</span>.<span class="hljs-title">GetMethods</span>(<span class="hljs-title">BindingFlags</span>.<span class="hljs-title">Instance</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">BindingFlags</span>.<span class="hljs-title">Public</span>)
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span>
<a id="L40"></a><span class="ln">  40</span>      m.<span class="hljs-title">GetCustomAttributes</span>(<span class="hljs-literal">true</span>)
<a id="L41"></a><span class="ln">  41</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.exists (<span class="hljs-keyword">fun</span> attr <span class="hljs-symbol">-&gt;</span> attr.<span class="hljs-title">GetType</span>().<span class="hljs-title">Name</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;McpServerToolAttribute&quot;</span>))
<a id="L42"></a><span class="ln">  42</span>  
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-comment">/// Public SageFsTools members that carry a [&lt;Description&gt;] (i.e. are written</span>
<a id="L44"></a><span class="ln">  44</span>  <span class="hljs-comment">/// to look like MCP tools). Every one of them must also carry</span>
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-comment">/// [&lt;McpServerTool&gt;] — otherwise it is a write-only member that no agent can</span>
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-comment">/// ever call (roast-2 item 7: ~17 feature tools were unreachable because they</span>
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-comment">/// had a Description but no registration attribute).</span>
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-keyword">let</span> describedToolMethods <span class="hljs-symbol">=</span>
<a id="L49"></a><span class="ln">  49</span>    typeof<span class="hljs-symbol">&lt;</span><span class="hljs-title">SageFsTools</span><span class="hljs-symbol">&gt;</span>.<span class="hljs-title">GetMethods</span>(<span class="hljs-title">BindingFlags</span>.<span class="hljs-title">Instance</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">BindingFlags</span>.<span class="hljs-title">Public</span>)
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">GetCustomAttribute</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DescriptionAttribute</span><span class="hljs-symbol">&gt;</span>() <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.ofObj <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.isSome)
<a id="L51"></a><span class="ln">  51</span>  
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-comment">/// WHY — MCP SDK reflection marks every parameter WITHOUT a default value as</span>
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-comment">/// REQUIRED in the tool schema. A parameter whose handler tolerates absence but</span>
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-comment">/// whose signature lacks a default makes the schema lie to agents: omitting it</span>
<a id="L55"></a><span class="ln">  55</span>  <span class="hljs-comment">/// throws ArgumentException inside the marshaller instead of reaching the handler</span>
<a id="L56"></a><span class="ln">  56</span>  <span class="hljs-comment">/// (observed 2026-08: send_fsharp_code without block_start_line crashed the tool call).</span>
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-comment">/// Because — every parameter must either be genuinely required or carry a default,</span>
<a id="L58"></a><span class="ln">  58</span>  <span class="hljs-comment">/// so the reflected schema matches what handlers actually accept.</span>
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-keyword">let</span> requiredParamsByTool <span class="hljs-symbol">=</span>
<a id="L60"></a><span class="ln">  60</span>    [ <span class="hljs-string">&quot;send_fsharp_code&quot;</span>, set [<span class="hljs-string">&quot;agentName&quot;</span>; <span class="hljs-string">&quot;code&quot;</span>]
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-string">&quot;write_back&quot;</span>, set [<span class="hljs-string">&quot;agentName&quot;</span>; <span class="hljs-string">&quot;code&quot;</span>; <span class="hljs-string">&quot;file_path&quot;</span>; <span class="hljs-string">&quot;block_start_line&quot;</span>]
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-string">&quot;check_fsharp_code&quot;</span>, set [<span class="hljs-string">&quot;code&quot;</span>]
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-string">&quot;create_project_session&quot;</span>, set [<span class="hljs-string">&quot;project&quot;</span>; <span class="hljs-string">&quot;working_directory&quot;</span>]
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-string">&quot;create_solution_session&quot;</span>, set [<span class="hljs-string">&quot;solution&quot;</span>; <span class="hljs-string">&quot;working_directory&quot;</span>]
<a id="L65"></a><span class="ln">  65</span>      <span class="hljs-string">&quot;create_bare_session&quot;</span>, set [<span class="hljs-string">&quot;working_directory&quot;</span>]
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-string">&quot;release_work_lease&quot;</span>, set [<span class="hljs-string">&quot;lease_id&quot;</span>]
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-string">&quot;stop_session&quot;</span>, set [<span class="hljs-string">&quot;session_id&quot;</span>]
<a id="L68"></a><span class="ln">  68</span>      <span class="hljs-string">&quot;switch_session&quot;</span>, set [<span class="hljs-string">&quot;session_id&quot;</span>]
<a id="L69"></a><span class="ln">  69</span>      <span class="hljs-string">&quot;switch_workflow&quot;</span>, set [<span class="hljs-string">&quot;target&quot;</span>]
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-string">&quot;targeted_verify&quot;</span>, set [<span class="hljs-string">&quot;behavior&quot;</span>]
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-string">&quot;report_friction&quot;</span>, set [<span class="hljs-string">&quot;tool_name&quot;</span>; <span class="hljs-string">&quot;feedback_kind&quot;</span>; <span class="hljs-string">&quot;short_reason&quot;</span>]
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-string">&quot;explain_test_failure&quot;</span>, set [<span class="hljs-string">&quot;test_name&quot;</span>]
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-string">&quot;decompose_pipeline&quot;</span>, set [<span class="hljs-string">&quot;code&quot;</span>]
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-string">&quot;plan_ripple&quot;</span>, set [<span class="hljs-string">&quot;changed_cells&quot;</span>]
<a id="L75"></a><span class="ln">  75</span>      <span class="hljs-string">&quot;preview_what_if&quot;</span>, set [<span class="hljs-string">&quot;binding_name&quot;</span>; <span class="hljs-string">&quot;new_code&quot;</span>]
<a id="L76"></a><span class="ln">  76</span>      <span class="hljs-string">&quot;manage_scratch_pad&quot;</span>, set [<span class="hljs-string">&quot;action&quot;</span>]
<a id="L77"></a><span class="ln">  77</span>      <span class="hljs-string">&quot;suggest_repair&quot;</span>, set [<span class="hljs-string">&quot;test_name&quot;</span>]
<a id="L78"></a><span class="ln">  78</span>      <span class="hljs-comment">// Claims v1 cohort tools (cohort-integration-plan.md Slice 2) — every</span>
<a id="L79"></a><span class="ln">  79</span>      <span class="hljs-comment">// arg is required (v1 has no optional working_directory/session_id</span>
<a id="L80"></a><span class="ln">  80</span>      <span class="hljs-comment">// routing; cohort membership is daemon-scoped, not session-scoped).</span>
<a id="L81"></a><span class="ln">  81</span>      <span class="hljs-string">&quot;join_cohort&quot;</span>, set [<span class="hljs-string">&quot;agentName&quot;</span>; <span class="hljs-string">&quot;role&quot;</span>]
<a id="L82"></a><span class="ln">  82</span>      <span class="hljs-string">&quot;leave_cohort&quot;</span>, set [<span class="hljs-string">&quot;agentName&quot;</span>]
<a id="L83"></a><span class="ln">  83</span>      <span class="hljs-string">&quot;acquire_claim&quot;</span>, set [<span class="hljs-string">&quot;agentName&quot;</span>; <span class="hljs-string">&quot;scope&quot;</span>; <span class="hljs-string">&quot;purpose&quot;</span>]
<a id="L84"></a><span class="ln">  84</span>      <span class="hljs-string">&quot;release_claim&quot;</span>, set [<span class="hljs-string">&quot;agentName&quot;</span>; <span class="hljs-string">&quot;claimId&quot;</span>; <span class="hljs-string">&quot;fence&quot;</span>]
<a id="L85"></a><span class="ln">  85</span>      <span class="hljs-string">&quot;reassign_claim&quot;</span>, set [<span class="hljs-string">&quot;agentName&quot;</span>; <span class="hljs-string">&quot;claimId&quot;</span>; <span class="hljs-string">&quot;toMember&quot;</span>]
<a id="L86"></a><span class="ln">  86</span>      <span class="hljs-string">&quot;delegate_conductor&quot;</span>, set [<span class="hljs-string">&quot;agentName&quot;</span>; <span class="hljs-string">&quot;toMember&quot;</span>]
<a id="L87"></a><span class="ln">  87</span>      <span class="hljs-string">&quot;seat_conductor&quot;</span>, set [<span class="hljs-string">&quot;agentName&quot;</span>]
<a id="L88"></a><span class="ln">  88</span>      <span class="hljs-string">&quot;withdraw_landing&quot;</span>, set [<span class="hljs-string">&quot;agentName&quot;</span>; <span class="hljs-string">&quot;landingId&quot;</span>]
<a id="L89"></a><span class="ln">  89</span>      <span class="hljs-string">&quot;veto_landing&quot;</span>, set [<span class="hljs-string">&quot;agentName&quot;</span>; <span class="hljs-string">&quot;landingId&quot;</span>; <span class="hljs-string">&quot;reason&quot;</span>]
<a id="L90"></a><span class="ln">  90</span>      <span class="hljs-string">&quot;resolve_veto&quot;</span>, set [<span class="hljs-string">&quot;agentName&quot;</span>; <span class="hljs-string">&quot;landingId&quot;</span>]
<a id="L91"></a><span class="ln">  91</span>      <span class="hljs-string">&quot;request_landing&quot;</span>, set [<span class="hljs-string">&quot;agentName&quot;</span>; <span class="hljs-string">&quot;claims&quot;</span>; <span class="hljs-string">&quot;commits&quot;</span>; <span class="hljs-string">&quot;statement&quot;</span>]
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-comment">// Item 14c: both args required — v1 has no optional routing here either.</span>
<a id="L93"></a><span class="ln">  93</span>      <span class="hljs-string">&quot;set_integration_ref&quot;</span>, set [<span class="hljs-string">&quot;agentName&quot;</span>; <span class="hljs-string">&quot;integrationRef&quot;</span>]
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-comment">// Per-run member tokens (Capability.fs): who is minting and the role are required; scope, lifetime and</span>
<a id="L95"></a><span class="ln">  95</span>      <span class="hljs-comment">// checkout default to the whole repo, the default lifetime and no session. Revoking names the member.</span>
<a id="L96"></a><span class="ln">  96</span>      <span class="hljs-string">&quot;mint_member&quot;</span>, set [<span class="hljs-string">&quot;agentName&quot;</span>; <span class="hljs-string">&quot;role&quot;</span>]
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-string">&quot;revoke_member&quot;</span>, set [<span class="hljs-string">&quot;agentName&quot;</span>; <span class="hljs-string">&quot;member_id&quot;</span>]
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-comment">// The nudge door: every call says what it is doing; the file, address, hash and value depend on the action.</span>
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-string">&quot;nudge_value&quot;</span>, set [<span class="hljs-string">&quot;action&quot;</span>]
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-comment">// The symbol ladder&#39;s first rung: the name to list is required; the offset and the directory default.</span>
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-string">&quot;list_members&quot;</span>, set [<span class="hljs-string">&quot;qualified_name&quot;</span>]
<a id="L102"></a><span class="ln"> 102</span>      <span class="hljs-comment">// The rung below it: the name to find references to is required; the offset and the directory default.</span>
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-string">&quot;list_references&quot;</span>, set [<span class="hljs-string">&quot;qualified_name&quot;</span>]
<a id="L104"></a><span class="ln"> 104</span>      <span class="hljs-comment">// The profile tool: who is asking and the code are required; the mode and the routing default.</span>
<a id="L105"></a><span class="ln"> 105</span>      <span class="hljs-string">&quot;profile&quot;</span>, set [<span class="hljs-string">&quot;agentName&quot;</span>; <span class="hljs-string">&quot;code&quot;</span>]
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-comment">// The signature tool: the caret address is required; the routing defaults.</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-string">&quot;signature_at_caret&quot;</span>, set [<span class="hljs-string">&quot;file_path&quot;</span>; <span class="hljs-string">&quot;line&quot;</span>; <span class="hljs-string">&quot;column&quot;</span>] ]
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofList
<a id="L109"></a><span class="ln"> 109</span>  
<a id="L110"></a><span class="ln"> 110</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L111"></a><span class="ln"> 111</span>  <span class="hljs-keyword">let</span> toolSchemaHonestyTests <span class="hljs-symbol">=</span>
<a id="L112"></a><span class="ln"> 112</span>    testList <span class="hljs-string">&quot;MCP tool schema honesty&quot;</span> [
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>      testCase <span class="hljs-string">&quot;WHY — registered MCP tools — every non-defaulted parameter is intentionally required because reflection turns missing defaults into hard schema requirements that crash agent calls&quot;</span>
<a id="L115"></a><span class="ln"> 115</span>      <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L116"></a><span class="ln"> 116</span>        <span class="hljs-keyword">let</span> failures <span class="hljs-symbol">=</span>
<a id="L117"></a><span class="ln"> 117</span>          registeredToolMethods
<a id="L118"></a><span class="ln"> 118</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.collect (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span>
<a id="L119"></a><span class="ln"> 119</span>            <span class="hljs-keyword">let</span> expected <span class="hljs-symbol">=</span>
<a id="L120"></a><span class="ln"> 120</span>              requiredParamsByTool
<a id="L121"></a><span class="ln"> 121</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind m.<span class="hljs-title">Name</span>
<a id="L122"></a><span class="ln"> 122</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultWith (<span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Set</span>.empty)
<a id="L123"></a><span class="ln"> 123</span>            <span class="hljs-keyword">let</span> actualRequired <span class="hljs-symbol">=</span>
<a id="L124"></a><span class="ln"> 124</span>              m.<span class="hljs-title">GetParameters</span>()
<a id="L125"></a><span class="ln"> 125</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> p.<span class="hljs-title">HasDefaultValue</span>)
<a id="L126"></a><span class="ln"> 126</span>              <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> p.<span class="hljs-title">Name</span>)
<a id="L127"></a><span class="ln"> 127</span>              <span class="hljs-symbol">|&gt;</span> set
<a id="L128"></a><span class="ln"> 128</span>            <span class="hljs-keyword">if</span> actualRequired <span class="hljs-symbol">=</span> expected <span class="hljs-keyword">then</span> [<span class="hljs-symbol">||</span>]
<a id="L129"></a><span class="ln"> 129</span>            <span class="hljs-keyword">else</span> [<span class="hljs-symbol">|</span> sprintf <span class="hljs-string">&quot;%s: schema-required [%s] but design-required [%s]&quot;</span>
<a id="L130"></a><span class="ln"> 130</span>                      m.<span class="hljs-title">Name</span>
<a id="L131"></a><span class="ln"> 131</span>                      (actualRequired <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.toList <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span>)
<a id="L132"></a><span class="ln"> 132</span>                      (expected <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.toList <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span>) <span class="hljs-symbol">|</span>])
<a id="L133"></a><span class="ln"> 133</span>        failures
<a id="L134"></a><span class="ln"> 134</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L135"></a><span class="ln"> 135</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;every registered tool&#39;s required-parameter set must match its design&quot;</span> []
<a id="L136"></a><span class="ln"> 136</span>  
<a id="L137"></a><span class="ln"> 137</span>      testCase <span class="hljs-string">&quot;WHY — send_fsharp_code — optional args (eval_mode, block_start_line, intent, working_directory, file_path) are omitted by well-behaved agents because descriptions say so, so their absence must not throw&quot;</span>
<a id="L138"></a><span class="ln"> 138</span>      <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L139"></a><span class="ln"> 139</span>        <span class="hljs-keyword">let</span> m <span class="hljs-symbol">=</span> registeredToolMethods <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.find (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">Name</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;send_fsharp_code&quot;</span>)
<a id="L140"></a><span class="ln"> 140</span>        <span class="hljs-keyword">for</span> p <span class="hljs-keyword">in</span> m.<span class="hljs-title">GetParameters</span>() <span class="hljs-keyword">do</span>
<a id="L141"></a><span class="ln"> 141</span>          <span class="hljs-keyword">if</span> p.<span class="hljs-title">Name</span> <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-string">&quot;agentName&quot;</span> <span class="hljs-symbol">&amp;&amp;</span> p.<span class="hljs-title">Name</span> <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-string">&quot;code&quot;</span> <span class="hljs-keyword">then</span>
<a id="L142"></a><span class="ln"> 142</span>            p.<span class="hljs-title">HasDefaultValue</span>
<a id="L143"></a><span class="ln"> 143</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue (sprintf <span class="hljs-string">&quot;parameter &#39;%s&#39; should have a default value&quot;</span> p.<span class="hljs-title">Name</span>)
<a id="L144"></a><span class="ln"> 144</span>    ]
<a id="L145"></a><span class="ln"> 145</span>  
<a id="L146"></a><span class="ln"> 146</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L147"></a><span class="ln"> 147</span>  <span class="hljs-keyword">let</span> descriptionSnapshotTests <span class="hljs-symbol">=</span>
<a id="L148"></a><span class="ln"> 148</span>    testSequenced <span class="hljs-symbol">&lt;|</span> testList <span class="hljs-string">&quot;Tool description snapshots&quot;</span> [
<a id="L149"></a><span class="ln"> 149</span>  
<a id="L150"></a><span class="ln"> 150</span>      testTask <span class="hljs-string">&quot;send_fsharp_code description&quot;</span> {
<a id="L151"></a><span class="ln"> 151</span>        <span class="hljs-keyword">let</span> desc <span class="hljs-symbol">=</span>
<a id="L152"></a><span class="ln"> 152</span>          toolDescriptions
<a id="L153"></a><span class="ln"> 153</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.find (<span class="hljs-keyword">fun</span> (name, _) <span class="hljs-symbol">-&gt;</span> name <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;send_fsharp_code&quot;</span>)
<a id="L154"></a><span class="ln"> 154</span>          <span class="hljs-symbol">|&gt;</span> snd
<a id="L155"></a><span class="ln"> 155</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> verifyText <span class="hljs-string">&quot;send_fsharp_code_description&quot;</span> desc
<a id="L156"></a><span class="ln"> 156</span>      }
<a id="L157"></a><span class="ln"> 157</span>  
<a id="L158"></a><span class="ln"> 158</span>      testTask <span class="hljs-string">&quot;load_fsharp_script description&quot;</span> {
<a id="L159"></a><span class="ln"> 159</span>        <span class="hljs-keyword">let</span> desc <span class="hljs-symbol">=</span>
<a id="L160"></a><span class="ln"> 160</span>          toolDescriptions
<a id="L161"></a><span class="ln"> 161</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.find (<span class="hljs-keyword">fun</span> (name, _) <span class="hljs-symbol">-&gt;</span> name <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;load_fsharp_script&quot;</span>)
<a id="L162"></a><span class="ln"> 162</span>          <span class="hljs-symbol">|&gt;</span> snd
<a id="L163"></a><span class="ln"> 163</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> verifyText <span class="hljs-string">&quot;load_fsharp_script_description&quot;</span> desc
<a id="L164"></a><span class="ln"> 164</span>      }
<a id="L165"></a><span class="ln"> 165</span>  
<a id="L166"></a><span class="ln"> 166</span>      testTask <span class="hljs-string">&quot;get_daemon_status description&quot;</span> {
<a id="L167"></a><span class="ln"> 167</span>        <span class="hljs-keyword">let</span> desc <span class="hljs-symbol">=</span>
<a id="L168"></a><span class="ln"> 168</span>          toolDescriptions
<a id="L169"></a><span class="ln"> 169</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.find (<span class="hljs-keyword">fun</span> (name, _) <span class="hljs-symbol">-&gt;</span> name <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;get_daemon_status&quot;</span>)
<a id="L170"></a><span class="ln"> 170</span>          <span class="hljs-symbol">|&gt;</span> snd
<a id="L171"></a><span class="ln"> 171</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> verifyText <span class="hljs-string">&quot;get_daemon_status_description&quot;</span> desc
<a id="L172"></a><span class="ln"> 172</span>      }
<a id="L173"></a><span class="ln"> 173</span>  
<a id="L174"></a><span class="ln"> 174</span>      testTask <span class="hljs-string">&quot;get_session_status description&quot;</span> {
<a id="L175"></a><span class="ln"> 175</span>        <span class="hljs-keyword">let</span> desc <span class="hljs-symbol">=</span>
<a id="L176"></a><span class="ln"> 176</span>          toolDescriptions
<a id="L177"></a><span class="ln"> 177</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.find (<span class="hljs-keyword">fun</span> (name, _) <span class="hljs-symbol">-&gt;</span> name <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;get_session_status&quot;</span>)
<a id="L178"></a><span class="ln"> 178</span>          <span class="hljs-symbol">|&gt;</span> snd
<a id="L179"></a><span class="ln"> 179</span>        <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> verifyText <span class="hljs-string">&quot;get_session_status_description&quot;</span> desc
<a id="L180"></a><span class="ln"> 180</span>      }
<a id="L181"></a><span class="ln"> 181</span>    ]
<a id="L182"></a><span class="ln"> 182</span>  
<a id="L183"></a><span class="ln"> 183</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L184"></a><span class="ln"> 184</span>  <span class="hljs-keyword">let</span> descriptionPropertyTests <span class="hljs-symbol">=</span>
<a id="L185"></a><span class="ln"> 185</span>    testList <span class="hljs-string">&quot;Tool description properties&quot;</span> [
<a id="L186"></a><span class="ln"> 186</span>  
<a id="L187"></a><span class="ln"> 187</span>      testCase <span class="hljs-string">&quot;all MCP tools have substantive descriptions (&gt;= 30 chars)&quot;</span>
<a id="L188"></a><span class="ln"> 188</span>      <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L189"></a><span class="ln"> 189</span>        <span class="hljs-keyword">for</span> (name, desc) <span class="hljs-keyword">in</span> toolDescriptions <span class="hljs-keyword">do</span>
<a id="L190"></a><span class="ln"> 190</span>          <span class="hljs-title">Expect</span>.isTrue
<a id="L191"></a><span class="ln"> 191</span>            (sprintf <span class="hljs-string">&quot;Tool &#39;%s&#39; description should be &gt;= 30 chars but was %d&quot;</span> name desc.<span class="hljs-title">Length</span>)
<a id="L192"></a><span class="ln"> 192</span>            (desc.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">30</span>)
<a id="L193"></a><span class="ln"> 193</span>  
<a id="L194"></a><span class="ln"> 194</span>      testCase <span class="hljs-string">&quot;send_fsharp_code description teaches incremental usage&quot;</span>
<a id="L195"></a><span class="ln"> 195</span>      <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L196"></a><span class="ln"> 196</span>        <span class="hljs-keyword">let</span> desc <span class="hljs-symbol">=</span>
<a id="L197"></a><span class="ln"> 197</span>          toolDescriptions
<a id="L198"></a><span class="ln"> 198</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.find (<span class="hljs-keyword">fun</span> (name, _) <span class="hljs-symbol">-&gt;</span> name <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;send_fsharp_code&quot;</span>)
<a id="L199"></a><span class="ln"> 199</span>          <span class="hljs-symbol">|&gt;</span> snd
<a id="L200"></a><span class="ln"> 200</span>        desc
<a id="L201"></a><span class="ln"> 201</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains
<a id="L202"></a><span class="ln"> 202</span>          <span class="hljs-string">&quot;Should mention ;; as statement separator&quot;</span>
<a id="L203"></a><span class="ln"> 203</span>          <span class="hljs-string">&quot;;;&quot;</span>
<a id="L204"></a><span class="ln"> 204</span>  
<a id="L205"></a><span class="ln"> 205</span>      testCase <span class="hljs-string">&quot;send_fsharp_code description warns about large blocks&quot;</span>
<a id="L206"></a><span class="ln"> 206</span>      <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L207"></a><span class="ln"> 207</span>        <span class="hljs-keyword">let</span> desc <span class="hljs-symbol">=</span>
<a id="L208"></a><span class="ln"> 208</span>          toolDescriptions
<a id="L209"></a><span class="ln"> 209</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.find (<span class="hljs-keyword">fun</span> (name, _) <span class="hljs-symbol">-&gt;</span> name <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;send_fsharp_code&quot;</span>)
<a id="L210"></a><span class="ln"> 210</span>          <span class="hljs-symbol">|&gt;</span> snd
<a id="L211"></a><span class="ln"> 211</span>        <span class="hljs-keyword">let</span> mentionsIncremental <span class="hljs-symbol">=</span>
<a id="L212"></a><span class="ln"> 212</span>          desc.<span class="hljs-title">Contains</span>(<span class="hljs-string">&quot;incremental&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>)
<a id="L213"></a><span class="ln"> 213</span>          <span class="hljs-symbol">||</span> desc.<span class="hljs-title">Contains</span>(<span class="hljs-string">&quot;small&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>)
<a id="L214"></a><span class="ln"> 214</span>        mentionsIncremental
<a id="L215"></a><span class="ln"> 215</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue
<a id="L216"></a><span class="ln"> 216</span>          <span class="hljs-string">&quot;Should teach agents to submit small/incremental blocks&quot;</span>
<a id="L217"></a><span class="ln"> 217</span>  
<a id="L218"></a><span class="ln"> 218</span>      testCase <span class="hljs-string">&quot;send_fsharp_code description explains error recovery&quot;</span>
<a id="L219"></a><span class="ln"> 219</span>      <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L220"></a><span class="ln"> 220</span>        <span class="hljs-keyword">let</span> desc <span class="hljs-symbol">=</span>
<a id="L221"></a><span class="ln"> 221</span>          toolDescriptions
<a id="L222"></a><span class="ln"> 222</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.find (<span class="hljs-keyword">fun</span> (name, _) <span class="hljs-symbol">-&gt;</span> name <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;send_fsharp_code&quot;</span>)
<a id="L223"></a><span class="ln"> 223</span>          <span class="hljs-symbol">|&gt;</span> snd
<a id="L224"></a><span class="ln"> 224</span>        <span class="hljs-keyword">let</span> mentionsRecovery <span class="hljs-symbol">=</span>
<a id="L225"></a><span class="ln"> 225</span>          desc.<span class="hljs-title">Contains</span>(<span class="hljs-string">&quot;previous&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>)
<a id="L226"></a><span class="ln"> 226</span>          <span class="hljs-symbol">||</span> desc.<span class="hljs-title">Contains</span>(<span class="hljs-string">&quot;session&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>)
<a id="L227"></a><span class="ln"> 227</span>        mentionsRecovery
<a id="L228"></a><span class="ln"> 228</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue
<a id="L229"></a><span class="ln"> 229</span>          <span class="hljs-string">&quot;Should explain that errors don&#39;t corrupt session state&quot;</span>
<a id="L230"></a><span class="ln"> 230</span>  
<a id="L231"></a><span class="ln"> 231</span>      testCase <span class="hljs-string">&quot;get_session_status description stays focused on session readiness&quot;</span>
<a id="L232"></a><span class="ln"> 232</span>      <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L233"></a><span class="ln"> 233</span>        <span class="hljs-keyword">let</span> desc <span class="hljs-symbol">=</span>
<a id="L234"></a><span class="ln"> 234</span>          toolDescriptions
<a id="L235"></a><span class="ln"> 235</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.find (<span class="hljs-keyword">fun</span> (name, _) <span class="hljs-symbol">-&gt;</span> name <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;get_session_status&quot;</span>)
<a id="L236"></a><span class="ln"> 236</span>          <span class="hljs-symbol">|&gt;</span> snd
<a id="L237"></a><span class="ln"> 237</span>        desc.<span class="hljs-title">Contains</span>(<span class="hljs-string">&quot;get_live_test_status&quot;</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>)
<a id="L238"></a><span class="ln"> 238</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;get_session_status should not redirect MCP agents into live-testing tooling&quot;</span>
<a id="L239"></a><span class="ln"> 239</span>  
<a id="L240"></a><span class="ln"> 240</span>      testCase <span class="hljs-string">&quot;targeted_verify description teaches trust-first workflow&quot;</span>
<a id="L241"></a><span class="ln"> 241</span>      <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L242"></a><span class="ln"> 242</span>        <span class="hljs-keyword">let</span> desc <span class="hljs-symbol">=</span>
<a id="L243"></a><span class="ln"> 243</span>          toolDescriptions
<a id="L244"></a><span class="ln"> 244</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.find (<span class="hljs-keyword">fun</span> (name, _) <span class="hljs-symbol">-&gt;</span> name <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;targeted_verify&quot;</span>)
<a id="L245"></a><span class="ln"> 245</span>          <span class="hljs-symbol">|&gt;</span> snd
<a id="L246"></a><span class="ln"> 246</span>        desc <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;should mention snippet-first trust&quot;</span> <span class="hljs-string">&quot;local snippet-first proof&quot;</span>
<a id="L247"></a><span class="ln"> 247</span>  
<a id="L248"></a><span class="ln"> 248</span>      testCase <span class="hljs-string">&quot;reduced MCP surface keeps the tool count surgical&quot;</span>
<a id="L249"></a><span class="ln"> 249</span>      <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L250"></a><span class="ln"> 250</span>        <span class="hljs-comment">// 41 + the 7 Claims v1 cohort tools (cohort-integration-plan.md</span>
<a id="L251"></a><span class="ln"> 251</span>        <span class="hljs-comment">// Slice 2: join_cohort/leave_cohort/acquire_claim/release_claim/</span>
<a id="L252"></a><span class="ln"> 252</span>        <span class="hljs-comment">// reassign_claim/request_landing/get_cohort_status) + the 1 item-14c</span>
<a id="L253"></a><span class="ln"> 253</span>        <span class="hljs-comment">// cohort tool (set_integration_ref) + reset_hot_reload_state, the one</span>
<a id="L254"></a><span class="ln"> 254</span>        <span class="hljs-comment">// way an agent can see and reset live state a hot-reload save kept</span>
<a id="L255"></a><span class="ln"> 255</span>        <span class="hljs-comment">// (hot-reload-state-spec.md rule 3).</span>
<a id="L256"></a><span class="ln"> 256</span>        <span class="hljs-comment">// + manage_local_data, the one way to see and clear what SageFs keeps</span>
<a id="L257"></a><span class="ln"> 257</span>        <span class="hljs-comment">// under its data dir (friction.db, cohort.ledger.db).</span>
<a id="L258"></a><span class="ln"> 258</span>        <span class="hljs-comment">// + set_reflection_read_mode, the way an agent sees and answers rule 2&#39;s</span>
<a id="L259"></a><span class="ln"> 259</span>        <span class="hljs-comment">// reflection read question.</span>
<a id="L260"></a><span class="ln"> 260</span>        <span class="hljs-comment">// + get_workspace_hygiene and tidy_workspace: what agents left behind, and the plan that tidies it.</span>
<a id="L261"></a><span class="ln"> 261</span>        <span class="hljs-comment">// + mint_member and revoke_member: per-run member tokens (Capability.fs).</span>
<a id="L262"></a><span class="ln"> 262</span>        <span class="hljs-comment">// + nudge_value: the door onto the live-tweak engine.</span>
<a id="L263"></a><span class="ln"> 263</span>        <span class="hljs-comment">// + delegate_conductor, withdraw_landing, veto_landing and resolve_veto: the four cohort commands that</span>
<a id="L264"></a><span class="ln"> 264</span>        <span class="hljs-comment">// existed in the core with no tool to issue them.</span>
<a id="L265"></a><span class="ln"> 265</span>        <span class="hljs-comment">// + list_members: the progressive map&#39;s first rung (docs/progressive-map-research-2026-10-24.md).</span>
<a id="L266"></a><span class="ln"> 266</span>        <span class="hljs-comment">// + list_references: the rung below it, whose reply states its scope first.</span>
<a id="L267"></a><span class="ln"> 267</span>        <span class="hljs-comment">// + seat_conductor: a seated member asks, and a person&#39;s yes fills an empty conductor seat.</span>
<a id="L268"></a><span class="ln"> 268</span>        <span class="hljs-comment">// + profile: run F# under a recording of the session&#39;s host and report where the CPU time went.</span>
<a id="L269"></a><span class="ln"> 269</span>        registeredToolDescriptions.<span class="hljs-title">Length</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;tool count should stay intentionally small&quot;</span> <span class="hljs-number">76</span>
<a id="L270"></a><span class="ln"> 270</span>  
<a id="L271"></a><span class="ln"> 271</span>      testCase <span class="hljs-string">&quot;every tool-shaped member is registered — no write-only MCP surface&quot;</span>
<a id="L272"></a><span class="ln"> 272</span>      <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L273"></a><span class="ln"> 273</span>        <span class="hljs-comment">// A [&lt;Description&gt;] advertises a callable MCP tool to agents. If the</span>
<a id="L274"></a><span class="ln"> 274</span>        <span class="hljs-comment">// member lacks [&lt;McpServerTool&gt;], `.WithTools&lt;SageFsTools&gt;()` never</span>
<a id="L275"></a><span class="ln"> 275</span>        <span class="hljs-comment">// reflects it and the tool is unreachable dead surface (roast-2 item 7:</span>
<a id="L276"></a><span class="ln"> 276</span>        <span class="hljs-comment">// ~17 feature tools carried only [&lt;Description&gt;] and were never</span>
<a id="L277"></a><span class="ln"> 277</span>        <span class="hljs-comment">// callable). Registration must be structural: any future tool-shaped</span>
<a id="L278"></a><span class="ln"> 278</span>        <span class="hljs-comment">// member without the attribute fails this test.</span>
<a id="L279"></a><span class="ln"> 279</span>        <span class="hljs-comment">// The only tolerated exceptions are the legacy members deliberately</span>
<a id="L280"></a><span class="ln"> 280</span>        <span class="hljs-comment">// retired from the MCP surface in 3e73861 (&quot;reduce agent tool surface&quot;)</span>
<a id="L281"></a><span class="ln"> 281</span>        <span class="hljs-comment">// — they keep their Description but must never grow back a registration.</span>
<a id="L282"></a><span class="ln"> 282</span>        <span class="hljs-keyword">let</span> deliberatelyRetired <span class="hljs-symbol">=</span>
<a id="L283"></a><span class="ln"> 283</span>          set [
<a id="L284"></a><span class="ln"> 284</span>            <span class="hljs-string">&quot;load_fsharp_script&quot;</span>
<a id="L285"></a><span class="ln"> 285</span>            <span class="hljs-string">&quot;get_startup_info&quot;</span>
<a id="L286"></a><span class="ln"> 286</span>            <span class="hljs-string">&quot;switch_workflow&quot;</span>
<a id="L287"></a><span class="ln"> 287</span>            <span class="hljs-string">&quot;get_elm_state&quot;</span>
<a id="L288"></a><span class="ln"> 288</span>            <span class="hljs-string">&quot;explain_test_run&quot;</span>
<a id="L289"></a><span class="ln"> 289</span>          ]
<a id="L290"></a><span class="ln"> 290</span>        <span class="hljs-keyword">let</span> registered <span class="hljs-symbol">=</span>
<a id="L291"></a><span class="ln"> 291</span>          registeredToolMethods
<a id="L292"></a><span class="ln"> 292</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">Name</span>)
<a id="L293"></a><span class="ln"> 293</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofArray
<a id="L294"></a><span class="ln"> 294</span>        <span class="hljs-keyword">let</span> unregistered <span class="hljs-symbol">=</span>
<a id="L295"></a><span class="ln"> 295</span>          describedToolMethods
<a id="L296"></a><span class="ln"> 296</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span>
<a id="L297"></a><span class="ln"> 297</span>            <span class="hljs-title">Set</span>.contains m.<span class="hljs-title">Name</span> registered <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">not</span>
<a id="L298"></a><span class="ln"> 298</span>            <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">Set</span>.contains m.<span class="hljs-title">Name</span> deliberatelyRetired <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">not</span>)
<a id="L299"></a><span class="ln"> 299</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> m <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">Name</span>)
<a id="L300"></a><span class="ln"> 300</span>        unregistered
<a id="L301"></a><span class="ln"> 301</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L302"></a><span class="ln"> 302</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal
<a id="L303"></a><span class="ln"> 303</span>          <span class="hljs-string">&quot;every [&lt;Description&gt;]-attributed SageFsTools member must carry [&lt;McpServerTool&gt;] or be a known-retired legacy member&quot;</span> []
<a id="L304"></a><span class="ln"> 304</span>    ]
<a id="L305"></a><span class="ln"> 305</span>  
<a id="L306"></a><span class="ln"> 306</span>  <span class="hljs-comment">/// A tool that can change a file on disk says so where an agent reads about it. `send_fsharp_code` spliced the</span>
<a id="L307"></a><span class="ln"> 307</span>  <span class="hljs-comment">/// declaration it redefined back into the file once `file_path` and `block_start_line` were both given, and its</span>
<a id="L308"></a><span class="ln"> 308</span>  <span class="hljs-comment">/// description called those two arguments &quot;module detection&quot; and nothing else.</span>
<a id="L309"></a><span class="ln"> 309</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L310"></a><span class="ln"> 310</span>  <span class="hljs-keyword">let</span> evalWriteBackDescriptionTests <span class="hljs-symbol">=</span>
<a id="L311"></a><span class="ln"> 311</span>    <span class="hljs-keyword">let</span> sendMethod <span class="hljs-symbol">=</span> typeof<span class="hljs-symbol">&lt;</span><span class="hljs-title">SageFsTools</span><span class="hljs-symbol">&gt;</span>.<span class="hljs-title">GetMethod</span> <span class="hljs-string">&quot;send_fsharp_code&quot;</span>
<a id="L312"></a><span class="ln"> 312</span>    <span class="hljs-keyword">let</span> descriptionOfMember (m<span class="hljs-symbol">:</span> <span class="hljs-title">MemberInfo</span>) <span class="hljs-symbol">=</span> (m.<span class="hljs-title">GetCustomAttribute</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DescriptionAttribute</span><span class="hljs-symbol">&gt;</span>()).<span class="hljs-title">Description</span>
<a id="L313"></a><span class="ln"> 313</span>    <span class="hljs-keyword">let</span> parameterDescription name <span class="hljs-symbol">=</span>
<a id="L314"></a><span class="ln"> 314</span>      sendMethod.<span class="hljs-title">GetParameters</span>()
<a id="L315"></a><span class="ln"> 315</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.find (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> p.<span class="hljs-title">Name</span> <span class="hljs-symbol">=</span> name)
<a id="L316"></a><span class="ln"> 316</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> (p.<span class="hljs-title">GetCustomAttribute</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">DescriptionAttribute</span><span class="hljs-symbol">&gt;</span>()).<span class="hljs-title">Description</span>
<a id="L317"></a><span class="ln"> 317</span>    <span class="hljs-keyword">let</span> docsRow <span class="hljs-symbol">=</span>
<a id="L318"></a><span class="ln"> 318</span>      <span class="hljs-keyword">let</span> docs <span class="hljs-symbol">=</span> <span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(<span class="hljs-title">RepoPaths</span>.requireRepoRoot (), <span class="hljs-string">&quot;docs&quot;</span>, <span class="hljs-string">&quot;mcp-tools.md&quot;</span>))
<a id="L319"></a><span class="ln"> 319</span>      docs.<span class="hljs-title">Split</span>(&#39;\n&#39;) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.find (<span class="hljs-keyword">fun</span> l <span class="hljs-symbol">-&gt;</span> l.<span class="hljs-title">StartsWith</span> <span class="hljs-string">&quot;| `send_fsharp_code` |&quot;</span>)
<a id="L320"></a><span class="ln"> 320</span>  
<a id="L321"></a><span class="ln"> 321</span>    testList <span class="hljs-string">&quot;send_fsharp_code says it can write to a file&quot;</span> [
<a id="L322"></a><span class="ln"> 322</span>  
<a id="L323"></a><span class="ln"> 323</span>      testCase <span class="hljs-string">&quot;the tool description has a section on writing to the source file&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L324"></a><span class="ln"> 324</span>        <span class="hljs-keyword">let</span> description <span class="hljs-symbol">=</span> descriptionOfMember sendMethod
<a id="L325"></a><span class="ln"> 325</span>        description <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;it says the eval can change a file&quot;</span> <span class="hljs-string">&quot;written back&quot;</span>
<a id="L326"></a><span class="ln"> 326</span>        description <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;it says how to get the write undone&quot;</span> <span class="hljs-string">&quot;nudge_value&quot;</span>
<a id="L327"></a><span class="ln"> 327</span>        description <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;it says what the result carries&quot;</span> <span class="hljs-string">&quot;not persisted&quot;</span>
<a id="L328"></a><span class="ln"> 328</span>  
<a id="L329"></a><span class="ln"> 329</span>      testCase <span class="hljs-string">&quot;file_path says it asks for a write, not only module context&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L330"></a><span class="ln"> 330</span>        parameterDescription <span class="hljs-string">&quot;file_path&quot;</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;file_path names the write&quot;</span> <span class="hljs-string">&quot;write&quot;</span>
<a id="L331"></a><span class="ln"> 331</span>  
<a id="L332"></a><span class="ln"> 332</span>      testCase <span class="hljs-string">&quot;block_start_line says it locates the declaration that is replaced&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L333"></a><span class="ln"> 333</span>        parameterDescription <span class="hljs-string">&quot;block_start_line&quot;</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;block_start_line names the write&quot;</span> <span class="hljs-string">&quot;write&quot;</span>
<a id="L334"></a><span class="ln"> 334</span>  
<a id="L335"></a><span class="ln"> 335</span>      testCase <span class="hljs-string">&quot;docs/mcp-tools.md says the same in the send_fsharp_code row&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L336"></a><span class="ln"> 336</span>        docsRow <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;the row says the eval can write&quot;</span> <span class="hljs-string">&quot;written back&quot;</span>
<a id="L337"></a><span class="ln"> 337</span>        docsRow <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;the row says how to undo it&quot;</span> <span class="hljs-string">&quot;nudge_value&quot;</span>
<a id="L338"></a><span class="ln"> 338</span>    ]
<a id="L339"></a><span class="ln"> 339</span>  
</pre></body></html>