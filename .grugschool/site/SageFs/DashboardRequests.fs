<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/DashboardRequests.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/DashboardRequests.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// What the dashboard&#39;s page-level handlers decide before they touch a session: why an Evaluate click cannot run, what the</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// landing page says when it falls back, and what the HTML shell is drawn from. Pure values and sentences, so a test reads them</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// and `Dashboard.fs` (which is over its file-size budget) does not have to grow to hold them.</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardRequests</span>
<a id="L5"></a><span class="ln">   5</span>  
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Falco</span>.<span class="hljs-title">Markup</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L9"></a><span class="ln">   9</span>  
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// What the HTML shell is drawn from. `ShellNotice` sits outside #main, so the stream&#39;s morph of #main cannot wipe it.</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">ShellInputs</span> <span class="hljs-symbol">=</span>
<a id="L12"></a><span class="ln">  12</span>    { <span class="hljs-title">ShellVersion</span><span class="hljs-symbol">:</span> string
<a id="L13"></a><span class="ln">  13</span>      <span class="hljs-title">ShellClientId</span><span class="hljs-symbol">:</span> string
<a id="L14"></a><span class="ln">  14</span>      <span class="hljs-title">ShellInitialSessionId</span><span class="hljs-symbol">:</span> string
<a id="L15"></a><span class="ln">  15</span>      <span class="hljs-title">ShellDefaultWorkingDir</span><span class="hljs-symbol">:</span> string
<a id="L16"></a><span class="ln">  16</span>      <span class="hljs-title">ShellContent</span><span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span>
<a id="L17"></a><span class="ln">  17</span>      <span class="hljs-title">ShellNotice</span><span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> }
<a id="L18"></a><span class="ln">  18</span>  
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-comment">/// What the Evaluate click carried: the code box and the session the page believes it is viewing.</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">EvalSignals</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Code</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">ViewingSessionId</span><span class="hljs-symbol">:</span> string }
<a id="L21"></a><span class="ln">  21</span>  
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// Why an Evaluate click did not run. Each case has its own sentence (`EvalRefusal.describe`), so the box can keep the</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// person&#39;s code and the page can say what to do.</span>
<a id="L24"></a><span class="ln">  24</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">EvalRefusal</span> <span class="hljs-symbol">=</span>
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">BlankCode</span>
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoSessionInView</span>
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionIdInvalid</span> <span class="hljs-keyword">of</span> reason<span class="hljs-symbol">:</span> string
<a id="L29"></a><span class="ln">  29</span>  
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">EvalRefusal</span> <span class="hljs-symbol">=</span>
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-comment">/// The sentence the page shows. Every case says what happened, that nothing ran, and the next action.</span>
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-keyword">let</span> describe (refusal<span class="hljs-symbol">:</span> <span class="hljs-title">EvalRefusal</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-keyword">match</span> refusal <span class="hljs-keyword">with</span>
<a id="L34"></a><span class="ln">  34</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EvalRefusal</span>.<span class="hljs-title">BlankCode</span> <span class="hljs-symbol">-&gt;</span>
<a id="L35"></a><span class="ln">  35</span>        <span class="hljs-string">&quot;The code box is empty. Nothing was run. Type an expression, then press Eval.&quot;</span>
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EvalRefusal</span>.<span class="hljs-title">NoSessionInView</span> <span class="hljs-symbol">-&gt;</span>
<a id="L37"></a><span class="ln">  37</span>        <span class="hljs-string">&quot;No session is open to run this in. Nothing was run, and your code is still in the box. Start one with Quick Start or + New, then press Eval again.&quot;</span>
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">EvalRefusal</span>.<span class="hljs-title">SessionIdInvalid</span> reason <span class="hljs-symbol">-&gt;</span>
<a id="L39"></a><span class="ln">  39</span>        sprintf <span class="hljs-string">&quot;This page&#39;s session id was not accepted (%s). Nothing was run, and your code is still in the box. Pick a session in the sidebar to retarget the page, then press Eval again.&quot;</span> reason
<a id="L40"></a><span class="ln">  40</span>  
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">EvalRequest</span> <span class="hljs-symbol">=</span>
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-comment">/// Decide what an Evaluate click asks for: the typed session id and the code with its `;;` terminator, or the one</span>
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-comment">/// reason it cannot run.</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-keyword">let</span> decide (signals<span class="hljs-symbol">:</span> <span class="hljs-title">EvalSignals</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span> <span class="hljs-symbol">*</span> string, <span class="hljs-title">EvalRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> signals.<span class="hljs-title">Code</span> <span class="hljs-keyword">with</span>
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> <span class="hljs-title">EvalRefusal</span>.<span class="hljs-title">BlankCode</span>
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L48"></a><span class="ln">  48</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> signals.<span class="hljs-title">ViewingSessionId</span> <span class="hljs-keyword">with</span>
<a id="L49"></a><span class="ln">  49</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> <span class="hljs-title">EvalRefusal</span>.<span class="hljs-title">NoSessionInView</span>
<a id="L50"></a><span class="ln">  50</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L51"></a><span class="ln">  51</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.validate signals.<span class="hljs-title">ViewingSessionId</span> <span class="hljs-keyword">with</span>
<a id="L52"></a><span class="ln">  52</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> reason <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span>(<span class="hljs-title">EvalRefusal</span>.<span class="hljs-title">SessionIdInvalid</span> reason)
<a id="L53"></a><span class="ln">  53</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span> sessionId <span class="hljs-symbol">-&gt;</span>
<a id="L54"></a><span class="ln">  54</span>            <span class="hljs-keyword">let</span> trimmed <span class="hljs-symbol">=</span> signals.<span class="hljs-title">Code</span>.<span class="hljs-title">TrimEnd</span>()
<a id="L55"></a><span class="ln">  55</span>            <span class="hljs-keyword">match</span> trimmed.<span class="hljs-title">EndsWith</span>(<span class="hljs-string">&quot;;;&quot;</span>) <span class="hljs-keyword">with</span>
<a id="L56"></a><span class="ln">  56</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span>(sessionId, signals.<span class="hljs-title">Code</span>)
<a id="L57"></a><span class="ln">  57</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span>(sessionId, sprintf <span class="hljs-string">&quot;%s;;&quot;</span> trimmed)
<a id="L58"></a><span class="ln">  58</span>  
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-comment">/// What the landing page says when it fell back to the session picker because reading the session failed.</span>
<a id="L60"></a><span class="ln">  60</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">LandingFailure</span> <span class="hljs-symbol">=</span>
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-comment">/// The sentence: what failed, what the page shows instead, and the one thing to do. The full error is in the daemon log.</span>
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-keyword">let</span> sentence (reason<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L63"></a><span class="ln">  63</span>      sprintf
<a id="L64"></a><span class="ln">  64</span>        <span class="hljs-string">&quot;The dashboard could not read the running session (%s), so this page opened on the session picker. Reload the page to try again; the daemon log has the full error.&quot;</span>
<a id="L65"></a><span class="ln">  65</span>        reason
<a id="L66"></a><span class="ln">  66</span>  
</pre></body></html>