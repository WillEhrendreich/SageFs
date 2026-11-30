<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>scripts/lemmings/LemRun/Env.fs</title>
<link rel="stylesheet" href="../../../grug.css">
<link rel="stylesheet" href="../../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../../index.html">back to the school</a></p>
<h1>scripts/lemmings/LemRun/Env.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// Where things are, and the knobs the environment turns. One place reads the environment, so a</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// variable that changes behaviour is named here with its default and what it is for.</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">LemRun</span>.<span class="hljs-title">Env</span>
<a id="L4"></a><span class="ln">   4</span>  
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L7"></a><span class="ln">   7</span>  
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// A variable that is set and not empty (the bash `${NAME:-}` test).</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">let</span> var (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L10"></a><span class="ln">  10</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">GetEnvironmentVariable</span> name <span class="hljs-keyword">with</span>
<a id="L11"></a><span class="ln">  11</span>    <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-symbol">|</span> v <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> v
<a id="L13"></a><span class="ln">  13</span>  
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">let</span> isSet (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span> (var name).<span class="hljs-title">IsSome</span>
<a id="L15"></a><span class="ln">  15</span>  
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">let</span> varOr (name<span class="hljs-symbol">:</span> string) (fallback<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> var name <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue fallback
<a id="L17"></a><span class="ln">  17</span>  
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">let</span> intVarOr (name<span class="hljs-symbol">:</span> string) (fallback<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-keyword">match</span> var name <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map <span class="hljs-title">Int32</span>.<span class="hljs-title">TryParse</span> <span class="hljs-keyword">with</span>
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> (<span class="hljs-literal">true</span>, n) <span class="hljs-symbol">-&gt;</span> n
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> fallback
<a id="L22"></a><span class="ln">  22</span>  
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-keyword">let</span> home <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-keyword">match</span> var <span class="hljs-string">&quot;HOME&quot;</span> <span class="hljs-keyword">with</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> h <span class="hljs-symbol">-&gt;</span> h
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">GetFolderPath</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">SpecialFolder</span>.<span class="hljs-title">UserProfile</span>
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">// ---- the checkout -----------------------------------------------------------------------------</span>
<a id="L29"></a><span class="ln">  29</span>  
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">/// scripts/lemmings: the nearest directory above the binary that holds the fixtures and the tasks.</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">/// LEM_DIR overrides it (a test that runs from somewhere else). Empty when there is none, which the</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">/// entry point reports; reading it must never throw, because every module reads it when it loads.</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-keyword">let</span> lemDir <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> up (dir<span class="hljs-symbol">:</span> <span class="hljs-title">DirectoryInfo</span> <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span>) <span class="hljs-symbol">=</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-keyword">match</span> dir <span class="hljs-keyword">with</span>
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-symbol">|</span> d <span class="hljs-keyword">when</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(d.<span class="hljs-title">FullName</span>, <span class="hljs-string">&quot;fixtures&quot;</span>)) <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Exists</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(d.<span class="hljs-title">FullName</span>, <span class="hljs-string">&quot;tasks&quot;</span>)) <span class="hljs-symbol">-&gt;</span> d.<span class="hljs-title">FullName</span>
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-symbol">|</span> d <span class="hljs-symbol">-&gt;</span> up d.<span class="hljs-title">Parent</span>
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-keyword">match</span> var <span class="hljs-string">&quot;LEM_DIR&quot;</span> <span class="hljs-keyword">with</span>
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> d <span class="hljs-symbol">-&gt;</span> d
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> up (<span class="hljs-title">DirectoryInfo</span> <span class="hljs-title">AppContext</span>.<span class="hljs-title">BaseDirectory</span>)
<a id="L42"></a><span class="ln">  42</span>  
<a id="L43"></a><span class="ln">  43</span>  <span class="hljs-keyword">let</span> repoRoot <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFullPath</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(lemDir, <span class="hljs-string">&quot;..&quot;</span>, <span class="hljs-string">&quot;..&quot;</span>))
<a id="L44"></a><span class="ln">  44</span>  
<a id="L45"></a><span class="ln">  45</span>  <span class="hljs-comment">/// The checkout that owns this worktree (`git rev-parse --git-common-dir`, one level up), which is</span>
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-comment">/// where the dev build of SageFs lives. Falls back to ~/Work/SageFs when git cannot say.</span>
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-keyword">let</span> mainCheckout () <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-keyword">let</span> common <span class="hljs-symbol">=</span> <span class="hljs-title">Proc</span>.run (<span class="hljs-title">Proc</span>.spec <span class="hljs-string">&quot;git&quot;</span> [ <span class="hljs-string">&quot;-C&quot;</span>; lemDir; <span class="hljs-string">&quot;rev-parse&quot;</span>; <span class="hljs-string">&quot;--path-format=absolute&quot;</span>; <span class="hljs-string">&quot;--git-common-dir&quot;</span> ]) <span class="hljs-title">None</span>
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-keyword">match</span> common.<span class="hljs-title">ExitCode</span>, common.<span class="hljs-title">Stdout</span>.<span class="hljs-title">Trim</span>() <span class="hljs-keyword">with</span>
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-symbol">|</span> <span class="hljs-number">0</span>, path <span class="hljs-keyword">when</span> path <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> (<span class="hljs-keyword">match</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetDirectoryName</span> path <span class="hljs-keyword">with</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(home, <span class="hljs-string">&quot;Work&quot;</span>, <span class="hljs-string">&quot;SageFs&quot;</span>) <span class="hljs-symbol">|</span> d <span class="hljs-symbol">-&gt;</span> d)
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(home, <span class="hljs-string">&quot;Work&quot;</span>, <span class="hljs-string">&quot;SageFs&quot;</span>)
<a id="L52"></a><span class="ln">  52</span>  
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-comment">// ---- run roots --------------------------------------------------------------------------------</span>
<a id="L54"></a><span class="ln">  54</span>  
<a id="L55"></a><span class="ln">  55</span>  <span class="hljs-comment">/// The run root. Runs are named `&lt;model-short&gt;-&lt;task&gt;-&lt;nn&gt;` under it, and it is tmpfs on this</span>
<a id="L56"></a><span class="ln">  56</span>  <span class="hljs-comment">/// machine, so a run keeps only its evidence there (see Prune.slim).</span>
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-keyword">let</span> lemRoot <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> varOr <span class="hljs-string">&quot;LEM_ROOT&quot;</span> <span class="hljs-string">&quot;/tmp/lem&quot;</span>
<a id="L58"></a><span class="ln">  58</span>  
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-comment">/// Where the builds a run uses are kept once, off tmpfs: the SageFs build a lemming&#39;s MCP bridge</span>
<a id="L60"></a><span class="ln">  60</span>  <span class="hljs-comment">/// runs, and the editor driver. Read-only, keyed by what they are, shared by every run.</span>
<a id="L61"></a><span class="ln">  61</span>  <span class="hljs-keyword">let</span> storeRoot <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-keyword">match</span> var <span class="hljs-string">&quot;LEM_STORE&quot;</span> <span class="hljs-keyword">with</span>
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> s <span class="hljs-symbol">-&gt;</span> s
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(home, <span class="hljs-string">&quot;.local&quot;</span>, <span class="hljs-string">&quot;share&quot;</span>, <span class="hljs-string">&quot;sagefs-lemmings&quot;</span>)
<a id="L65"></a><span class="ln">  65</span>  
<a id="L66"></a><span class="ln">  66</span>  <span class="hljs-comment">// ---- named durations and limits -----------------------------------------------------------------</span>
<a id="L67"></a><span class="ln">  67</span>  
<a id="L68"></a><span class="ln">  68</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Limits</span> <span class="hljs-symbol">=</span>
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-comment">/// How long cmdc may run before `timeout(1)` ends it.</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-keyword">let</span> cmdcSeconds () <span class="hljs-symbol">=</span> intVarOr <span class="hljs-string">&quot;LEM_TIMEOUT_SECONDS&quot;</span> <span class="hljs-number">1500</span>
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-comment">/// After the limit, how long before `timeout(1)` sends KILL.</span>
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-keyword">let</span> killAfterSeconds <span class="hljs-symbol">=</span> <span class="hljs-number">30</span>
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-comment">/// How long the harness waits for the session watcher to see its stop file before ending it.</span>
<a id="L74"></a><span class="ln">  74</span>    <span class="hljs-keyword">let</span> watcherStop <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span> <span class="hljs-number">15.0</span>
<a id="L75"></a><span class="ln">  75</span>    <span class="hljs-comment">/// The whole oracle, which includes the lemming&#39;s test run in the sandbox.</span>
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-keyword">let</span> oracle <span class="hljs-symbol">=</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromSeconds</span> <span class="hljs-number">900.0</span>
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-comment">/// A test suite run for an oracle.</span>
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-keyword">let</span> suiteSeconds <span class="hljs-symbol">=</span> <span class="hljs-number">600</span>
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-comment">/// The RingBuffer oracle&#39;s build-and-run.</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-keyword">let</span> smallSuiteSeconds <span class="hljs-symbol">=</span> <span class="hljs-number">300</span>
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Names</span> <span class="hljs-symbol">=</span>
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-comment">/// The tag every run&#39;s working repository is born with, the state the lemming started from.</span>
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-keyword">let</span> baselineTag <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;lem-baseline&quot;</span>
<a id="L85"></a><span class="ln">  85</span>  
</pre></body></html>