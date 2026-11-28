<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/McpAmbientCaller.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/McpAmbientCaller.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// Who is calling a tool, as the request filter binds it before the tool body runs. AsyncLocal, not a parameter: it flows</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// through the same await chain `Activity.Current` already rides in this codebase (Instrumentation.fs), so the ~40 MCP tool</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// method signatures (whose only caller-supplied &quot;identity&quot; is `agentName`) never need touching to close the</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// identity-spoofing gap. Moved here from Mcp.fs, which sits at its line budget; `McpTools` re-exposes each of these under</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// its old name, so the request filter and the tests that bind an identity are unchanged.</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">McpAmbientCaller</span> <span class="hljs-symbol">=</span>
<a id="L9"></a><span class="ln">   9</span>  
<a id="L10"></a><span class="ln">  10</span>    <span class="hljs-comment">/// The MCP transport&#39;s per-connection identity, bound by the request filter (McpServer.createServerCaptureFilter) before a</span>
<a id="L11"></a><span class="ln">  11</span>    <span class="hljs-comment">/// tool body runs, never by the tool&#39;s self-declared `agentName` argument. None outside any bound connection (direct</span>
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-comment">/// in-process calls, and every Expecto unit test that calls these functions directly rather than through the ASP.NET Core</span>
<a id="L13"></a><span class="ln">  13</span>    <span class="hljs-comment">/// and MCP SDK pipeline), see `memberIdFor`.</span>
<a id="L14"></a><span class="ln">  14</span>    <span class="hljs-keyword">let</span> currentTransportSessionId <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">AsyncLocal</span><span class="hljs-symbol">&lt;</span>string option<span class="hljs-symbol">&gt;</span>()
<a id="L15"></a><span class="ln">  15</span>  
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-comment">/// The member token this call presented and that resolved, bound by the request filter exactly as</span>
<a id="L17"></a><span class="ln">  17</span>    <span class="hljs-comment">/// `currentTransportSessionId` is. A token outranks the connection: it is the member, and sub-agents sharing one</span>
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-comment">/// connection are as many members as they have tokens. None for a call that presented no token.</span>
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-keyword">let</span> currentCapability <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">AsyncLocal</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ResolvedCapability</span> option<span class="hljs-symbol">&gt;</span>()
<a id="L20"></a><span class="ln">  20</span>  
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-comment">/// The member a stdio bridge&#39;s client key names (`MemberTable.ClientKey`), bound by the request filter like the two above.</span>
<a id="L22"></a><span class="ln">  22</span>    <span class="hljs-keyword">let</span> currentClientKeyMember <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">AsyncLocal</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span> option<span class="hljs-symbol">&gt;</span>()
<a id="L23"></a><span class="ln">  23</span>  
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-comment">/// What the edge decided about the operator credential on this call, bound by the request filter like the three above.</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-comment">/// `Some Recognized` is the person who runs the daemon; None is a call that presented none.</span>
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-keyword">let</span> currentOperatorClaim <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">System</span>.<span class="hljs-title">Threading</span>.<span class="hljs-title">AsyncLocal</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">EdgeCredential</span>.<span class="hljs-title">OperatorClaim</span> option<span class="hljs-symbol">&gt;</span>()
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-comment">/// Resolve the BOUND identity for a self-declared agent name (sagefs-multiagent-vision.md &#167;4.1: &quot;identity is bound to the</span>
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-comment">/// connection, not declared&quot;). When a real MCP connection is bound, the ambient transport session id wins: a caller can</span>
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-comment">/// never spoof or evict another connection&#39;s presence just by choosing the same agentName, because the key is the</span>
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-comment">/// connection, not the name. With no bound connection (tests, direct calls), falls back to a Minted identity keyed on the</span>
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-comment">/// name itself, whose resolved key renders IDENTICAL to the plain name (MemberTable.MemberId.display), so every existing</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-comment">/// name-keyed test and call site keeps working unchanged.</span>
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-keyword">let</span> memberIdFor (agentName<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span> <span class="hljs-symbol">=</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-comment">// A token IS the member (a bad one never gets here: the request filter refuses it first), then a stdio bridge&#39;s</span>
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-comment">// client key (the same client across a reconnect or restart), then the session id. Each is a fingerprint, never the handle.</span>
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-title">MemberTable</span>.<span class="hljs-title">ConnectionIdentity</span>.resolve
<a id="L38"></a><span class="ln">  38</span>        (currentCapability.<span class="hljs-title">Value</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> capability <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Capability</span>.memberIdOf capability.<span class="hljs-title">Id</span>))
<a id="L39"></a><span class="ln">  39</span>        currentClientKeyMember.<span class="hljs-title">Value</span> currentTransportSessionId.<span class="hljs-title">Value</span> agentName
<a id="L40"></a><span class="ln">  40</span>  
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-comment">/// The identity this call is bound to: a token, a stdio bridge&#39;s client key or a connection. None for a call bound to none</span>
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-comment">/// of them (the dashboard, an editor over plain HTTP, the CLI), which has no member to compare with a session&#39;s maker.</span>
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-keyword">let</span> boundMemberOfCall () <span class="hljs-symbol">:</span> <span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span> option <span class="hljs-symbol">=</span>
<a id="L44"></a><span class="ln">  44</span>      <span class="hljs-keyword">match</span> currentCapability.<span class="hljs-title">Value</span>, currentClientKeyMember.<span class="hljs-title">Value</span>, currentTransportSessionId.<span class="hljs-title">Value</span> <span class="hljs-keyword">with</span>
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">None</span>, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _, _, _
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">Some</span> _, _
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">None</span>, <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span>(memberIdFor <span class="hljs-string">&quot;mcp&quot;</span>)
<a id="L49"></a><span class="ln">  49</span>  
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-comment">/// Whether the daemon recognized the operator credential on this call.</span>
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-keyword">let</span> operatorOnThisCall () <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-keyword">match</span> currentOperatorClaim.<span class="hljs-title">Value</span> <span class="hljs-keyword">with</span>
<a id="L53"></a><span class="ln">  53</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-title">EdgeCredential</span>.<span class="hljs-title">OperatorClaim</span>.<span class="hljs-title">Recognized</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L54"></a><span class="ln">  54</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> <span class="hljs-title">EdgeCredential</span>.<span class="hljs-title">OperatorClaim</span>.<span class="hljs-title">Refused</span>
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L56"></a><span class="ln">  56</span>  
</pre></body></html>