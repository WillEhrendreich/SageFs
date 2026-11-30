<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/EndpointContracts.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Core/EndpointContracts.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// Daemon endpoint contracts: machine-readable definitions of all HTTP endpoints</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// the daemon exposes, used for contract testing against editor plugins.</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">EndpointContracts</span> <span class="hljs-symbol">=</span>
<a id="L6"></a><span class="ln">   6</span>  
<a id="L7"></a><span class="ln">   7</span>    <span class="hljs-comment">/// HTTP method for an endpoint.</span>
<a id="L8"></a><span class="ln">   8</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">HttpMethod</span> <span class="hljs-symbol">=</span> <span class="hljs-title">GET</span> <span class="hljs-symbol">|</span> <span class="hljs-title">POST</span>
<a id="L9"></a><span class="ln">   9</span>  
<a id="L10"></a><span class="ln">  10</span>    <span class="hljs-comment">/// An endpoint definition with method, path template, description, and who the edge lets call it.</span>
<a id="L11"></a><span class="ln">  11</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Endpoint</span> <span class="hljs-symbol">=</span> {
<a id="L12"></a><span class="ln">  12</span>      method<span class="hljs-symbol">:</span> <span class="hljs-title">HttpMethod</span>
<a id="L13"></a><span class="ln">  13</span>      path<span class="hljs-symbol">:</span> string
<a id="L14"></a><span class="ln">  14</span>      description<span class="hljs-symbol">:</span> string
<a id="L15"></a><span class="ln">  15</span>      category<span class="hljs-symbol">:</span> string
<a id="L16"></a><span class="ln">  16</span>      access<span class="hljs-symbol">:</span> <span class="hljs-title">EdgeCredential</span>.<span class="hljs-title">EdgeAccess</span>
<a id="L17"></a><span class="ln">  17</span>    }
<a id="L18"></a><span class="ln">  18</span>  
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Endpoint</span> <span class="hljs-symbol">=</span>
<a id="L20"></a><span class="ln">  20</span>      <span class="hljs-comment">/// A route every caller may use, as every route was before the operator credential. A ratchet counts these.</span>
<a id="L21"></a><span class="ln">  21</span>      <span class="hljs-keyword">let</span> create method path category description <span class="hljs-symbol">=</span> {
<a id="L22"></a><span class="ln">  22</span>        method <span class="hljs-symbol">=</span> method
<a id="L23"></a><span class="ln">  23</span>        path <span class="hljs-symbol">=</span> path
<a id="L24"></a><span class="ln">  24</span>        description <span class="hljs-symbol">=</span> description
<a id="L25"></a><span class="ln">  25</span>        category <span class="hljs-symbol">=</span> category
<a id="L26"></a><span class="ln">  26</span>        access <span class="hljs-symbol">=</span> <span class="hljs-title">EdgeCredential</span>.<span class="hljs-title">EdgeAccess</span>.<span class="hljs-title">Open</span>
<a id="L27"></a><span class="ln">  27</span>      }
<a id="L28"></a><span class="ln">  28</span>  
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-comment">/// A route that needs the operator credential (`Authorization: Bearer sfo_...`).</span>
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-keyword">let</span> createOperatorOnly method path category description <span class="hljs-symbol">=</span>
<a id="L31"></a><span class="ln">  31</span>        { create method path category description <span class="hljs-keyword">with</span> access <span class="hljs-symbol">=</span> <span class="hljs-title">EdgeCredential</span>.<span class="hljs-title">EdgeAccess</span>.<span class="hljs-title">OperatorOnly</span> }
<a id="L32"></a><span class="ln">  32</span>  
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-comment">/// API contract version. Increment when endpoints are added, removed, or</span>
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-comment">/// have breaking changes to request/response shapes. Plugins can check this</span>
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-comment">/// against their minimum required version to detect incompatibility.</span>
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-comment">/// 4: `GET /api/dependency-graph` answers for one session (a `session` parameter, a `State` in the reply, and a 400</span>
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-comment">/// when several sessions are open and none is named).</span>
<a id="L38"></a><span class="ln">  38</span>    <span class="hljs-comment">/// 5: `POST /exec` carries `writeBack` as a field, so an editor can say whether the file changed without</span>
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-comment">/// reading a verdict out of the result text. A `plan=true` request on the same route returns the</span>
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-comment">/// chunks a submission would write, for editor pickers, without evaluating or writing anything.</span>
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-keyword">let</span> apiVersion <span class="hljs-symbol">=</span> <span class="hljs-number">5</span>
<a id="L42"></a><span class="ln">  42</span>  
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-comment">/// All daemon endpoints grouped by category.</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-keyword">let</span> coreEndpoints <span class="hljs-symbol">=</span> [
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/exec&quot;</span> <span class="hljs-string">&quot;Execution&quot;</span> <span class="hljs-string">&quot;Execute F# code in session&quot;</span>
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/reset&quot;</span> <span class="hljs-string">&quot;Session&quot;</span> <span class="hljs-string">&quot;Reset FSI session (soft)&quot;</span>
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/hard-reset&quot;</span> <span class="hljs-string">&quot;Session&quot;</span> <span class="hljs-string">&quot;Hard reset FSI session&quot;</span>
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/cancel&quot;</span> <span class="hljs-string">&quot;Execution&quot;</span> <span class="hljs-string">&quot;Cancel ongoing evaluation&quot;</span>
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/load-script&quot;</span> <span class="hljs-string">&quot;Execution&quot;</span> <span class="hljs-string">&quot;Load an F# script file&quot;</span>
<a id="L50"></a><span class="ln">  50</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/health&quot;</span> <span class="hljs-string">&quot;Health&quot;</span> <span class="hljs-string">&quot;Health check&quot;</span>
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/version&quot;</span> <span class="hljs-string">&quot;Health&quot;</span> <span class="hljs-string">&quot;Get daemon version&quot;</span>
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/events&quot;</span> <span class="hljs-string">&quot;SSE&quot;</span> <span class="hljs-string">&quot;SSE stream for state changes&quot;</span>
<a id="L53"></a><span class="ln">  53</span>    ]
<a id="L54"></a><span class="ln">  54</span>  
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-keyword">let</span> sessionEndpoints <span class="hljs-symbol">=</span> [
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/api/sessions&quot;</span> <span class="hljs-string">&quot;Sessions&quot;</span> <span class="hljs-string">&quot;List all sessions&quot;</span>
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/create&quot;</span> <span class="hljs-string">&quot;Sessions&quot;</span> <span class="hljs-string">&quot;Create new session&quot;</span>
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/switch&quot;</span> <span class="hljs-string">&quot;Sessions&quot;</span> <span class="hljs-string">&quot;Switch active session&quot;</span>
<a id="L59"></a><span class="ln">  59</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/stop&quot;</span> <span class="hljs-string">&quot;Sessions&quot;</span> <span class="hljs-string">&quot;Stop a session&quot;</span>
<a id="L60"></a><span class="ln">  60</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/{sid}/buffer-changed&quot;</span> <span class="hljs-string">&quot;Sessions&quot;</span> <span class="hljs-string">&quot;Submit unsaved editor buffer content&quot;</span>
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/api/sessions/{sid}/export-fsx&quot;</span> <span class="hljs-string">&quot;Sessions&quot;</span> <span class="hljs-string">&quot;Export session as .fsx&quot;</span>
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/api/sessions/{sid}/warmup-context&quot;</span> <span class="hljs-string">&quot;Sessions&quot;</span> <span class="hljs-string">&quot;Get warmup context&quot;</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/{sid}/run-app&quot;</span> <span class="hljs-string">&quot;Sessions&quot;</span> <span class="hljs-string">&quot;Run a session&#39;s app&quot;</span>
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/{sid}/stop-app&quot;</span> <span class="hljs-string">&quot;Sessions&quot;</span> <span class="hljs-string">&quot;Stop a session&#39;s app&quot;</span>
<a id="L65"></a><span class="ln">  65</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/{sid}/live-values/evaluate&quot;</span> <span class="hljs-string">&quot;Sessions&quot;</span> <span class="hljs-string">&quot;Run one not-evaluated getter of the live bindings on a thread under a syscall filter&quot;</span>
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/{sid}/live-values/mode&quot;</span> <span class="hljs-string">&quot;Sessions&quot;</span> <span class="hljs-string">&quot;Choose how much of a class the live bindings walk may run&quot;</span>
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/api/sessions/{sid}/live-values/mode&quot;</span> <span class="hljs-string">&quot;Sessions&quot;</span> <span class="hljs-string">&quot;Read the live bindings walk mode and the last click&#39;s containment&quot;</span>
<a id="L68"></a><span class="ln">  68</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/{sid}/workflow&quot;</span> <span class="hljs-string">&quot;Sessions&quot;</span> <span class="hljs-string">&quot;Switch a session&#39;s workflow by replacing its worker&quot;</span>
<a id="L69"></a><span class="ln">  69</span>    ]
<a id="L70"></a><span class="ln">  70</span>  
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-comment">/// The expensive-work lease: ask before spending memory on a build, a test run or an app, and give it back.</span>
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-keyword">let</span> leaseEndpoints <span class="hljs-symbol">=</span> [
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/lease/request&quot;</span> <span class="hljs-string">&quot;Leases&quot;</span> <span class="hljs-string">&quot;Ask for permission to run expensive work&quot;</span>
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/lease/release&quot;</span> <span class="hljs-string">&quot;Leases&quot;</span> <span class="hljs-string">&quot;Give a lease back&quot;</span>
<a id="L75"></a><span class="ln">  75</span>    ]
<a id="L76"></a><span class="ln">  76</span>  
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-comment">/// What only the person who runs the daemon does, from outside an MCP connection: mint a member token (for a launcher</span>
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-comment">/// they trust) and look at or fill a cohort&#39;s conductor seat. No tool and no member token reaches either.</span>
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-keyword">let</span> memberEndpoints <span class="hljs-symbol">=</span> [
<a id="L80"></a><span class="ln">  80</span>      <span class="hljs-title">Endpoint</span>.createOperatorOnly <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/members/mint&quot;</span> <span class="hljs-string">&quot;Members&quot;</span> <span class="hljs-string">&quot;Mint a member token with the operator credential (sagefs member mint)&quot;</span>
<a id="L81"></a><span class="ln">  81</span>      <span class="hljs-title">Endpoint</span>.createOperatorOnly <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/api/cohort/seat&quot;</span> <span class="hljs-string">&quot;Members&quot;</span> <span class="hljs-string">&quot;Read a cohort&#39;s conductor seat and the members present (sagefs cohort seat)&quot;</span>
<a id="L82"></a><span class="ln">  82</span>      <span class="hljs-title">Endpoint</span>.createOperatorOnly <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/cohort/seat&quot;</span> <span class="hljs-string">&quot;Members&quot;</span> <span class="hljs-string">&quot;Seat a present member in an empty conductor seat (sagefs cohort seat &lt;member id&gt;)&quot;</span>
<a id="L83"></a><span class="ln">  83</span>    ]
<a id="L84"></a><span class="ln">  84</span>  
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-comment">/// The escape hatch&#39;s count: the agent hook reports each dotnet build, test, run or fsi it let through, and get_daemon_status reads the count.</span>
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-keyword">let</span> hatchEndpoints <span class="hljs-symbol">=</span> [
<a id="L87"></a><span class="ln">  87</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/hatch/record&quot;</span> <span class="hljs-string">&quot;Hatch&quot;</span> <span class="hljs-string">&quot;Count one use of the dotnet escape hatch, as the agent hook reports it&quot;</span>
<a id="L88"></a><span class="ln">  88</span>    ]
<a id="L89"></a><span class="ln">  89</span>  
<a id="L90"></a><span class="ln">  90</span>    <span class="hljs-comment">/// The daemon&#39;s own client API, kept for the retained legacy TUI source.</span>
<a id="L91"></a><span class="ln">  91</span>    <span class="hljs-keyword">let</span> clientStateEndpoints <span class="hljs-symbol">=</span> [
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/api/state&quot;</span> <span class="hljs-string">&quot;ClientState&quot;</span> <span class="hljs-string">&quot;Read the daemon&#39;s model for a client&quot;</span>
<a id="L93"></a><span class="ln">  93</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/dispatch&quot;</span> <span class="hljs-string">&quot;ClientState&quot;</span> <span class="hljs-string">&quot;Dispatch a message into the daemon&#39;s update loop&quot;</span>
<a id="L94"></a><span class="ln">  94</span>    ]
<a id="L95"></a><span class="ln">  95</span>  
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-keyword">let</span> liveTestingEndpoints <span class="hljs-symbol">=</span> [
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/live-testing/enable&quot;</span> <span class="hljs-string">&quot;Testing&quot;</span> <span class="hljs-string">&quot;Enable live testing&quot;</span>
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/live-testing/disable&quot;</span> <span class="hljs-string">&quot;Testing&quot;</span> <span class="hljs-string">&quot;Disable live testing&quot;</span>
<a id="L99"></a><span class="ln">  99</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/live-testing/policy&quot;</span> <span class="hljs-string">&quot;Testing&quot;</span> <span class="hljs-string">&quot;Set testing policy&quot;</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/live-testing/pause&quot;</span> <span class="hljs-string">&quot;Testing&quot;</span> <span class="hljs-string">&quot;Pause automatic test runs for a session&quot;</span>
<a id="L101"></a><span class="ln"> 101</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/live-testing/resume&quot;</span> <span class="hljs-string">&quot;Testing&quot;</span> <span class="hljs-string">&quot;Resume automatic test runs for a session&quot;</span>
<a id="L102"></a><span class="ln"> 102</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/live-testing/scope&quot;</span> <span class="hljs-string">&quot;Testing&quot;</span> <span class="hljs-string">&quot;Narrow which tests automatic runs may touch&quot;</span>
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/live-testing/mark-all-stale&quot;</span> <span class="hljs-string">&quot;Testing&quot;</span> <span class="hljs-string">&quot;Mark every test stale so the next run re-runs them&quot;</span>
<a id="L104"></a><span class="ln"> 104</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/live-testing/run&quot;</span> <span class="hljs-string">&quot;Testing&quot;</span> <span class="hljs-string">&quot;Run tests&quot;</span>
<a id="L105"></a><span class="ln"> 105</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/live-testing/debug&quot;</span> <span class="hljs-string">&quot;Testing&quot;</span> <span class="hljs-string">&quot;Hold one test for a debugger; answers the process to attach to&quot;</span>
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/live-testing/debug/continue&quot;</span> <span class="hljs-string">&quot;Testing&quot;</span> <span class="hljs-string">&quot;Release the held test once the debugger is attached, and wait for it to finish&quot;</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/api/live-testing/status&quot;</span> <span class="hljs-string">&quot;Testing&quot;</span> <span class="hljs-string">&quot;Get testing status&quot;</span>
<a id="L108"></a><span class="ln"> 108</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/api/live-testing/entries&quot;</span> <span class="hljs-string">&quot;Testing&quot;</span> <span class="hljs-string">&quot;Get the test list a batch frame no longer carries&quot;</span>
<a id="L109"></a><span class="ln"> 109</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/api/live-testing/file-annotations&quot;</span> <span class="hljs-string">&quot;Testing&quot;</span> <span class="hljs-string">&quot;Get gutter annotations&quot;</span>
<a id="L110"></a><span class="ln"> 110</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/api/live-testing/test-trace&quot;</span> <span class="hljs-string">&quot;Testing&quot;</span> <span class="hljs-string">&quot;Get test execution trace&quot;</span>
<a id="L111"></a><span class="ln"> 111</span>    ]
<a id="L112"></a><span class="ln"> 112</span>  
<a id="L113"></a><span class="ln"> 113</span>    <span class="hljs-keyword">let</span> diagnosticEndpoints <span class="hljs-symbol">=</span> [
<a id="L114"></a><span class="ln"> 114</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/diagnostics&quot;</span> <span class="hljs-string">&quot;Diagnostics&quot;</span> <span class="hljs-string">&quot;Get diagnostics&quot;</span>
<a id="L115"></a><span class="ln"> 115</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/diagnostics&quot;</span> <span class="hljs-string">&quot;Diagnostics&quot;</span> <span class="hljs-string">&quot;Submit code for a type check; the diagnostics arrive on the stream&quot;</span>
<a id="L116"></a><span class="ln"> 116</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/api/status&quot;</span> <span class="hljs-string">&quot;Diagnostics&quot;</span> <span class="hljs-string">&quot;Get API status&quot;</span>
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/api/system/status&quot;</span> <span class="hljs-string">&quot;Diagnostics&quot;</span> <span class="hljs-string">&quot;Daemon version, pid, uptime, whether it is supervised, and its ports&quot;</span>
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/api/daemon-info&quot;</span> <span class="hljs-string">&quot;Diagnostics&quot;</span> <span class="hljs-string">&quot;Daemon identity for client discovery&quot;</span>
<a id="L119"></a><span class="ln"> 119</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/shutdown&quot;</span> <span class="hljs-string">&quot;Diagnostics&quot;</span> <span class="hljs-string">&quot;Ask the daemon to shut down gracefully&quot;</span>
<a id="L120"></a><span class="ln"> 120</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/api/recent-events&quot;</span> <span class="hljs-string">&quot;Diagnostics&quot;</span> <span class="hljs-string">&quot;Get recent events&quot;</span>
<a id="L121"></a><span class="ln"> 121</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/cancel-eval&quot;</span> <span class="hljs-string">&quot;Diagnostics&quot;</span> <span class="hljs-string">&quot;Cancel current eval&quot;</span>
<a id="L122"></a><span class="ln"> 122</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/diag/threadpool&quot;</span> <span class="hljs-string">&quot;Diagnostics&quot;</span> <span class="hljs-string">&quot;Thread pool diagnostics&quot;</span>
<a id="L123"></a><span class="ln"> 123</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/api/local-data&quot;</span> <span class="hljs-string">&quot;Diagnostics&quot;</span> <span class="hljs-string">&quot;What SageFs stores locally, how big it is, and how long it is kept&quot;</span>
<a id="L124"></a><span class="ln"> 124</span>      <span class="hljs-title">Endpoint</span>.createOperatorOnly <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/local-data/clear&quot;</span> <span class="hljs-string">&quot;Diagnostics&quot;</span> <span class="hljs-string">&quot;Clear locally stored friction data or a finished cohort ledger with the operator credential (sagefs data clear)&quot;</span>
<a id="L125"></a><span class="ln"> 125</span>    ]
<a id="L126"></a><span class="ln"> 126</span>  
<a id="L127"></a><span class="ln"> 127</span>    <span class="hljs-keyword">let</span> hotReloadEndpoints <span class="hljs-symbol">=</span> [
<a id="L128"></a><span class="ln"> 128</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/api/sessions/{sid}/hotreload&quot;</span> <span class="hljs-string">&quot;HotReload&quot;</span> <span class="hljs-string">&quot;Get hotreload state&quot;</span>
<a id="L129"></a><span class="ln"> 129</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/{sid}/hotreload/toggle&quot;</span> <span class="hljs-string">&quot;HotReload&quot;</span> <span class="hljs-string">&quot;Toggle file watching&quot;</span>
<a id="L130"></a><span class="ln"> 130</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/{sid}/hotreload/watch-all&quot;</span> <span class="hljs-string">&quot;HotReload&quot;</span> <span class="hljs-string">&quot;Watch all files&quot;</span>
<a id="L131"></a><span class="ln"> 131</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/{sid}/hotreload/unwatch-all&quot;</span> <span class="hljs-string">&quot;HotReload&quot;</span> <span class="hljs-string">&quot;Unwatch all files&quot;</span>
<a id="L132"></a><span class="ln"> 132</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/{sid}/hotreload/watch-project&quot;</span> <span class="hljs-string">&quot;HotReload&quot;</span> <span class="hljs-string">&quot;Watch one project&#39;s files&quot;</span>
<a id="L133"></a><span class="ln"> 133</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/{sid}/hotreload/unwatch-project&quot;</span> <span class="hljs-string">&quot;HotReload&quot;</span> <span class="hljs-string">&quot;Unwatch one project&#39;s files&quot;</span>
<a id="L134"></a><span class="ln"> 134</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/{sid}/hotreload/watch-directory&quot;</span> <span class="hljs-string">&quot;HotReload&quot;</span> <span class="hljs-string">&quot;Watch the files under a directory&quot;</span>
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/{sid}/hotreload/unwatch-directory&quot;</span> <span class="hljs-string">&quot;HotReload&quot;</span> <span class="hljs-string">&quot;Unwatch the files under a directory&quot;</span>
<a id="L136"></a><span class="ln"> 136</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/{sid}/hotreload/reset-state&quot;</span> <span class="hljs-string">&quot;HotReload&quot;</span> <span class="hljs-string">&quot;Run the new initializer of a value a save kept&quot;</span>
<a id="L137"></a><span class="ln"> 137</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/sessions/{sid}/hotreload/reflection-mode&quot;</span> <span class="hljs-string">&quot;HotReload&quot;</span> <span class="hljs-string">&quot;Switch the running app&#39;s reflection read mode&quot;</span>
<a id="L138"></a><span class="ln"> 138</span>    ]
<a id="L139"></a><span class="ln"> 139</span>  
<a id="L140"></a><span class="ln"> 140</span>    <span class="hljs-keyword">let</span> codeAnalysisEndpoints <span class="hljs-symbol">=</span> [
<a id="L141"></a><span class="ln"> 141</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/explore&quot;</span> <span class="hljs-string">&quot;Analysis&quot;</span> <span class="hljs-string">&quot;Code exploration&quot;</span>
<a id="L142"></a><span class="ln"> 142</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">POST</span> <span class="hljs-string">&quot;/api/completions&quot;</span> <span class="hljs-string">&quot;Analysis&quot;</span> <span class="hljs-string">&quot;Code completions&quot;</span>
<a id="L143"></a><span class="ln"> 143</span>      <span class="hljs-title">Endpoint</span>.create <span class="hljs-title">GET</span> <span class="hljs-string">&quot;/api/dependency-graph&quot;</span> <span class="hljs-string">&quot;Analysis&quot;</span> <span class="hljs-string">&quot;Tests covering a symbol, for one session&quot;</span>
<a id="L144"></a><span class="ln"> 144</span>    ]
<a id="L145"></a><span class="ln"> 145</span>  
<a id="L146"></a><span class="ln"> 146</span>    <span class="hljs-comment">/// All daemon endpoints.</span>
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-keyword">let</span> all <span class="hljs-symbol">=</span>
<a id="L148"></a><span class="ln"> 148</span>      coreEndpoints
<a id="L149"></a><span class="ln"> 149</span>      <span class="hljs-symbol">@</span> sessionEndpoints
<a id="L150"></a><span class="ln"> 150</span>      <span class="hljs-symbol">@</span> leaseEndpoints
<a id="L151"></a><span class="ln"> 151</span>      <span class="hljs-symbol">@</span> memberEndpoints
<a id="L152"></a><span class="ln"> 152</span>      <span class="hljs-symbol">@</span> hatchEndpoints
<a id="L153"></a><span class="ln"> 153</span>      <span class="hljs-symbol">@</span> clientStateEndpoints
<a id="L154"></a><span class="ln"> 154</span>      <span class="hljs-symbol">@</span> liveTestingEndpoints
<a id="L155"></a><span class="ln"> 155</span>      <span class="hljs-symbol">@</span> diagnosticEndpoints
<a id="L156"></a><span class="ln"> 156</span>      <span class="hljs-symbol">@</span> hotReloadEndpoints
<a id="L157"></a><span class="ln"> 157</span>      <span class="hljs-symbol">@</span> codeAnalysisEndpoints
<a id="L158"></a><span class="ln"> 158</span>  
<a id="L159"></a><span class="ln"> 159</span>    <span class="hljs-comment">/// Endpoints expected by the Neovim plugin (sagefs.nvim).</span>
<a id="L160"></a><span class="ln"> 160</span>    <span class="hljs-comment">/// This is the contract surface that must not break without updating the plugin.</span>
<a id="L161"></a><span class="ln"> 161</span>    <span class="hljs-keyword">let</span> neovimContract <span class="hljs-symbol">=</span> [
<a id="L162"></a><span class="ln"> 162</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/exec&quot;</span>
<a id="L163"></a><span class="ln"> 163</span>      <span class="hljs-title">GET</span>, <span class="hljs-string">&quot;/health&quot;</span>
<a id="L164"></a><span class="ln"> 164</span>      <span class="hljs-title">GET</span>, <span class="hljs-string">&quot;/events&quot;</span>
<a id="L165"></a><span class="ln"> 165</span>      <span class="hljs-title">GET</span>, <span class="hljs-string">&quot;/api/sessions&quot;</span>
<a id="L166"></a><span class="ln"> 166</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/sessions/create&quot;</span>
<a id="L167"></a><span class="ln"> 167</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/sessions/switch&quot;</span>
<a id="L168"></a><span class="ln"> 168</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/sessions/stop&quot;</span>
<a id="L169"></a><span class="ln"> 169</span>      <span class="hljs-title">GET</span>, <span class="hljs-string">&quot;/api/sessions/{sid}/export-fsx&quot;</span>
<a id="L170"></a><span class="ln"> 170</span>      <span class="hljs-title">GET</span>, <span class="hljs-string">&quot;/api/sessions/{sid}/warmup-context&quot;</span>
<a id="L171"></a><span class="ln"> 171</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/live-testing/run&quot;</span>
<a id="L172"></a><span class="ln"> 172</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/live-testing/enable&quot;</span>
<a id="L173"></a><span class="ln"> 173</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/live-testing/disable&quot;</span>
<a id="L174"></a><span class="ln"> 174</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/live-testing/policy&quot;</span>
<a id="L175"></a><span class="ln"> 175</span>      <span class="hljs-title">GET</span>, <span class="hljs-string">&quot;/api/status&quot;</span>
<a id="L176"></a><span class="ln"> 176</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/cancel-eval&quot;</span>
<a id="L177"></a><span class="ln"> 177</span>      <span class="hljs-title">GET</span>, <span class="hljs-string">&quot;/api/sessions/{sid}/hotreload&quot;</span>
<a id="L178"></a><span class="ln"> 178</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/sessions/{sid}/hotreload/toggle&quot;</span>
<a id="L179"></a><span class="ln"> 179</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/sessions/{sid}/hotreload/watch-all&quot;</span>
<a id="L180"></a><span class="ln"> 180</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/sessions/{sid}/hotreload/unwatch-all&quot;</span>
<a id="L181"></a><span class="ln"> 181</span>    ]
<a id="L182"></a><span class="ln"> 182</span>  
<a id="L183"></a><span class="ln"> 183</span>    <span class="hljs-comment">/// Endpoints expected by the VS Code extension (sagefs-vscode).</span>
<a id="L184"></a><span class="ln"> 184</span>    <span class="hljs-keyword">let</span> vscodeContract <span class="hljs-symbol">=</span> [
<a id="L185"></a><span class="ln"> 185</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/exec&quot;</span>
<a id="L186"></a><span class="ln"> 186</span>      <span class="hljs-title">GET</span>, <span class="hljs-string">&quot;/health&quot;</span>
<a id="L187"></a><span class="ln"> 187</span>      <span class="hljs-title">GET</span>, <span class="hljs-string">&quot;/events&quot;</span>
<a id="L188"></a><span class="ln"> 188</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/reset&quot;</span>
<a id="L189"></a><span class="ln"> 189</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/hard-reset&quot;</span>
<a id="L190"></a><span class="ln"> 190</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/load-script&quot;</span>
<a id="L191"></a><span class="ln"> 191</span>      <span class="hljs-title">GET</span>, <span class="hljs-string">&quot;/api/sessions&quot;</span>
<a id="L192"></a><span class="ln"> 192</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/sessions/create&quot;</span>
<a id="L193"></a><span class="ln"> 193</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/sessions/switch&quot;</span>
<a id="L194"></a><span class="ln"> 194</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/sessions/stop&quot;</span>
<a id="L195"></a><span class="ln"> 195</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/sessions/{sid}/run-app&quot;</span>
<a id="L196"></a><span class="ln"> 196</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/sessions/{sid}/stop-app&quot;</span>
<a id="L197"></a><span class="ln"> 197</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/live-testing/enable&quot;</span>
<a id="L198"></a><span class="ln"> 198</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/live-testing/disable&quot;</span>
<a id="L199"></a><span class="ln"> 199</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/live-testing/debug&quot;</span>
<a id="L200"></a><span class="ln"> 200</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/live-testing/debug/continue&quot;</span>
<a id="L201"></a><span class="ln"> 201</span>      <span class="hljs-title">POST</span>, <span class="hljs-string">&quot;/api/completions&quot;</span>
<a id="L202"></a><span class="ln"> 202</span>    ]
<a id="L203"></a><span class="ln"> 203</span>  
<a id="L204"></a><span class="ln"> 204</span>    <span class="hljs-comment">/// Normalize path template for comparison (strip {sid} placeholders).</span>
<a id="L205"></a><span class="ln"> 205</span>    <span class="hljs-keyword">let</span> normalizePath (p<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L206"></a><span class="ln"> 206</span>      <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>.<span class="hljs-title">Regex</span>.<span class="hljs-title">Replace</span>(p, <span class="hljs-string">@&quot;\{[^}]+\}&quot;</span>, <span class="hljs-string">&quot;{id}&quot;</span>)
<a id="L207"></a><span class="ln"> 207</span>  
<a id="L208"></a><span class="ln"> 208</span>    <span class="hljs-comment">/// Check if a contract endpoint exists in the daemon&#39;s all-endpoints list.</span>
<a id="L209"></a><span class="ln"> 209</span>    <span class="hljs-keyword">let</span> validateContract (contract<span class="hljs-symbol">:</span> (<span class="hljs-title">HttpMethod</span> <span class="hljs-symbol">*</span> string) list) <span class="hljs-symbol">=</span>
<a id="L210"></a><span class="ln"> 210</span>      contract
<a id="L211"></a><span class="ln"> 211</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (m, p) <span class="hljs-symbol">-&gt;</span>
<a id="L212"></a><span class="ln"> 212</span>        <span class="hljs-keyword">let</span> np <span class="hljs-symbol">=</span> normalizePath p
<a id="L213"></a><span class="ln"> 213</span>        <span class="hljs-keyword">let</span> found <span class="hljs-symbol">=</span>
<a id="L214"></a><span class="ln"> 214</span>          all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">fun</span> ep <span class="hljs-symbol">-&gt;</span>
<a id="L215"></a><span class="ln"> 215</span>            ep.method <span class="hljs-symbol">=</span> m <span class="hljs-symbol">&amp;&amp;</span> normalizePath ep.path <span class="hljs-symbol">=</span> np)
<a id="L216"></a><span class="ln"> 216</span>        (m, p, found))
<a id="L217"></a><span class="ln"> 217</span>  
<a id="L218"></a><span class="ln"> 218</span>    <span class="hljs-comment">/// Get endpoints in the contract that are NOT in the daemon&#39;s endpoint list.</span>
<a id="L219"></a><span class="ln"> 219</span>    <span class="hljs-keyword">let</span> missingEndpoints (contract<span class="hljs-symbol">:</span> (<span class="hljs-title">HttpMethod</span> <span class="hljs-symbol">*</span> string) list) <span class="hljs-symbol">=</span>
<a id="L220"></a><span class="ln"> 220</span>      validateContract contract
<a id="L221"></a><span class="ln"> 221</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (_, _, found) <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> found)
<a id="L222"></a><span class="ln"> 222</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (m, p, _) <span class="hljs-symbol">-&gt;</span> (m, p))
<a id="L223"></a><span class="ln"> 223</span>  
<a id="L224"></a><span class="ln"> 224</span>    <span class="hljs-comment">/// Get daemon endpoints NOT covered by any contract.</span>
<a id="L225"></a><span class="ln"> 225</span>    <span class="hljs-keyword">let</span> uncoveredEndpoints (contracts<span class="hljs-symbol">:</span> (<span class="hljs-title">HttpMethod</span> <span class="hljs-symbol">*</span> string) list list) <span class="hljs-symbol">=</span>
<a id="L226"></a><span class="ln"> 226</span>      <span class="hljs-keyword">let</span> allContracted <span class="hljs-symbol">=</span>
<a id="L227"></a><span class="ln"> 227</span>        contracts
<a id="L228"></a><span class="ln"> 228</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.concat
<a id="L229"></a><span class="ln"> 229</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (m, p) <span class="hljs-symbol">-&gt;</span> (m, normalizePath p))
<a id="L230"></a><span class="ln"> 230</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofList
<a id="L231"></a><span class="ln"> 231</span>      all
<a id="L232"></a><span class="ln"> 232</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> ep <span class="hljs-symbol">-&gt;</span>
<a id="L233"></a><span class="ln"> 233</span>        <span class="hljs-title">Set</span>.contains (ep.method, normalizePath ep.path) allContracted <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">not</span>)
<a id="L234"></a><span class="ln"> 234</span>  
</pre></body></html>