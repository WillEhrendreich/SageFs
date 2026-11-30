<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Host/Program.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Host/Program.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Host</span>.<span class="hljs-title">Program</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// Entry point for the SageFs.Host process — the minimal FSI host.</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">///</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// Spawned by the daemon&#39;s supervisor. Args: &lt;sessionId&gt; &lt;httpPort&gt; [&lt;settings snapshot&gt;]</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// (`SageFs.WorkerCommandLine`). The snapshot is the daemon&#39;s resolved settings (saved values and the machine</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// tier); it is established first, before anything reads `Timeouts`.</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// The project list, bare flag, and watch flag arrive via environment</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// variables (SAGEFS_SESSION_PROJECTS etc.), exactly as the worker received</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// them before the host extraction.</span>
<a id="L11"></a><span class="ln">  11</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">EntryPoint</span><span class="hljs-symbol">&gt;</span>]
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">let</span> main args <span class="hljs-symbol">=</span>
<a id="L13"></a><span class="ln">  13</span>    <span class="hljs-keyword">let</span> commandLine <span class="hljs-symbol">=</span>
<a id="L14"></a><span class="ln">  14</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WorkerCommandLine</span>.parse args <span class="hljs-keyword">with</span>
<a id="L15"></a><span class="ln">  15</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> line <span class="hljs-symbol">-&gt;</span> line
<a id="L16"></a><span class="ln">  16</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">MissingSessionId</span> <span class="hljs-symbol">-&gt;</span>
<a id="L17"></a><span class="ln">  17</span>        eprintfn <span class="hljs-string">&quot;SageFs.Host: missing sessionId argument&quot;</span>
<a id="L18"></a><span class="ln">  18</span>        exit <span class="hljs-number">2</span>
<a id="L19"></a><span class="ln">  19</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">MissingHttpPort</span> <span class="hljs-symbol">-&gt;</span>
<a id="L20"></a><span class="ln">  20</span>        eprintfn <span class="hljs-string">&quot;SageFs.Host: missing httpPort argument&quot;</span>
<a id="L21"></a><span class="ln">  21</span>        exit <span class="hljs-number">2</span>
<a id="L22"></a><span class="ln">  22</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> (<span class="hljs-title">SageFs</span>.<span class="hljs-title">InvalidHttpPort</span> text) <span class="hljs-symbol">-&gt;</span>
<a id="L23"></a><span class="ln">  23</span>        eprintfn <span class="hljs-string">&quot;SageFs.Host: invalid httpPort argument: %s&quot;</span> text
<a id="L24"></a><span class="ln">  24</span>        exit <span class="hljs-number">2</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> (<span class="hljs-title">SageFs</span>.<span class="hljs-title">InvalidSettings</span> why) <span class="hljs-symbol">-&gt;</span>
<a id="L26"></a><span class="ln">  26</span>        eprintfn <span class="hljs-string">&quot;SageFs.Host: the settings snapshot argument could not be read: %A&quot;</span> why
<a id="L27"></a><span class="ln">  27</span>        exit <span class="hljs-number">2</span>
<a id="L28"></a><span class="ln">  28</span>  
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">SettingsInForce</span>.establish commandLine.<span class="hljs-title">Settings</span> <span class="hljs-keyword">with</span>
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Establishment</span>.<span class="hljs-title">EstablishedAfterReads</span> <span class="hljs-symbol">-&gt;</span>
<a id="L31"></a><span class="ln">  31</span>      eprintfn <span class="hljs-string">&quot;SageFs.Host: a setting was read before the snapshot was established, so that value holds the environment&#39;s.&quot;</span>
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Establishment</span>.<span class="hljs-title">Established</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Establishment</span>.<span class="hljs-title">AlreadyEstablished</span>
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Establishment</span>.<span class="hljs-title">Conflicting</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L35"></a><span class="ln">  35</span>  
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-keyword">let</span> sessionId <span class="hljs-symbol">=</span> commandLine.<span class="hljs-title">SessionId</span>
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-keyword">let</span> httpPort <span class="hljs-symbol">=</span> commandLine.<span class="hljs-title">HttpPort</span>
<a id="L38"></a><span class="ln">  38</span>  
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-keyword">let</span> hostDir <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">AppContext</span>.<span class="hljs-title">BaseDirectory</span>
<a id="L40"></a><span class="ln">  40</span>  
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-comment">// Fail-closed: the host refuses to start if its own directory contains</span>
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-comment">// anything outside the vetted manifest. A mis-packaged host must never</span>
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-comment">// serve — it exits loudly so the supervisor can surface the reason.</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">HostManifest</span>.check hostDir <span class="hljs-keyword">with</span>
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> () <span class="hljs-symbol">-&gt;</span> ()
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> msg <span class="hljs-symbol">-&gt;</span>
<a id="L47"></a><span class="ln">  47</span>      eprintfn <span class="hljs-string">&quot;SageFs.Host: REFUSING TO START — %s&quot;</span> msg
<a id="L48"></a><span class="ln">  48</span>      exit <span class="hljs-number">3</span>
<a id="L49"></a><span class="ln">  49</span>  
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-comment">// Give `Log.*` a real destination before anything runs. The host has no</span>
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-comment">// ILogger provider, so without this every Log call after startup (project</span>
<a id="L52"></a><span class="ln">  52</span>    <span class="hljs-comment">// loading, hot reload, warmup) was dropped and a degraded session left no</span>
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-comment">// trace. Fail-open: a worker that cannot open its log still serves, and says</span>
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-comment">// why on stderr, which the daemon keeps a bounded tail of.</span>
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-keyword">use</span> _workerLog <span class="hljs-symbol">=</span>
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WorkerLogFile</span>.tryInstall <span class="hljs-title">SageFs</span>.<span class="hljs-title">DaemonState</span>.<span class="hljs-title">SageFsDir</span> sessionId <span class="hljs-keyword">with</span>
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> writer <span class="hljs-symbol">-&gt;</span> writer <span class="hljs-symbol">:&gt;</span> <span class="hljs-title">System</span>.<span class="hljs-title">IDisposable</span>
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span>
<a id="L59"></a><span class="ln">  59</span>        eprintfn <span class="hljs-string">&quot;SageFs.Host: worker log file unavailable, Log goes to stderr only: %A&quot;</span> err
<a id="L60"></a><span class="ln">  60</span>        { <span class="hljs-keyword">new</span> <span class="hljs-title">System</span>.<span class="hljs-title">IDisposable</span> <span class="hljs-keyword">with</span> <span class="hljs-keyword">member</span> _.<span class="hljs-title">Dispose</span>() <span class="hljs-symbol">=</span> () }
<a id="L61"></a><span class="ln">  61</span>  
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-comment">// The process entry point: `main` has to wait for the worker to finish, and nothing else is waiting on the pool.</span>
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">WorkerMain</span>.run sessionId httpPort
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">RunSynchronously</span>
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-number">0</span>
<a id="L66"></a><span class="ln">  66</span>  
</pre></body></html>