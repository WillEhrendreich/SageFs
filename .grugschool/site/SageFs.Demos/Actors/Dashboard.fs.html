<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Demos/Actors/Dashboard.fs</title>
<link rel="stylesheet" href="../../grug.css">
<link rel="stylesheet" href="../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../index.html">back to the school</a></p>
<h1>SageFs.Demos/Actors/Dashboard.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// The Dashboard actor (demo-gif-plan.md &#167;4.4): launches the bundled</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// Playwright Chromium in `--app=` kiosk mode (&#167;4.12 — required so page pixel</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// coordinates equal screen coordinates, since libXtst clicks a screen</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// point) against the daemon&#39;s own dashboard, resolves `DashboardId` targets</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// to `ScreenRect`s via a real `BoundingBoxAsync()` read (&#167;3: &quot;a</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// `ResolvedTarget` is a screen rect that came from a live actor, never a</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// guess&quot;), and observes `Expectation`s through the DOM — the semantic API</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// that proves a demo is truthful (&#167;4.7 layer 1), not a pixel guess.</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Demos</span>.<span class="hljs-title">Actors</span>.<span class="hljs-title">Dashboard</span>
<a id="L10"></a><span class="ln">  10</span>  
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Microsoft</span>.<span class="hljs-title">Playwright</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Demos</span>.<span class="hljs-title">Domain</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Demos</span>.<span class="hljs-title">Actors</span>.<span class="hljs-title">Actor</span>
<a id="L14"></a><span class="ln">  14</span>  
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">Handle</span> <span class="hljs-symbol">=</span>
<a id="L16"></a><span class="ln">  16</span>    { <span class="hljs-title">Playwright</span><span class="hljs-symbol">:</span> <span class="hljs-title">IPlaywright</span>
<a id="L17"></a><span class="ln">  17</span>      <span class="hljs-title">Context</span><span class="hljs-symbol">:</span> <span class="hljs-title">IBrowserContext</span>
<a id="L18"></a><span class="ln">  18</span>      <span class="hljs-title">Page</span><span class="hljs-symbol">:</span> <span class="hljs-title">IPage</span> }
<a id="L19"></a><span class="ln">  19</span>  
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> testIdSelector (id<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardId</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;[data-testid=%s]&quot;</span> (<span class="hljs-title">DashboardId</span>.testId id)
<a id="L21"></a><span class="ln">  21</span>  
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// Xvfb runs `-nocursor` (&#167;4.3, `Runtime.fs`), which suppresses the X11</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// hardware cursor — but not Chromium&#39;s own CSS-drawn cursor (the hand over</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-comment">/// `cursor: pointer` elements, the I-beam over text). The synthetic-cursor</span>
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// design (&#167;4.3: &quot;the cursor is synthetic ... the capture is not polluted by</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">/// a tiny grey arrow&quot;) requires the CAPTURED frame to have zero real cursors</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">/// of any kind, so every page this actor drives gets `cursor: none` forced</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// on every element before anything is recorded.</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> hideRealCursor (page<span class="hljs-symbol">:</span> <span class="hljs-title">IPage</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L30"></a><span class="ln">  30</span>    async {
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> page.<span class="hljs-title">AddStyleTagAsync</span>(<span class="hljs-title">PageAddStyleTagOptions</span>(<span class="hljs-title">Content</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;*, *::before, *::after { cursor: none !important; }&quot;</span>)) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L32"></a><span class="ln">  32</span>      ()
<a id="L33"></a><span class="ln">  33</span>    }
<a id="L34"></a><span class="ln">  34</span>  
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">/// Launches Chromium `--app=&lt;pageUrl&gt;` placed at `rect`. &#167;4.12: waits on</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">/// `LoadState.Load`, NEVER `LoadState.NetworkIdle` — the dashboard holds a</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">/// long-lived SSE `EventSource` open for the life of the page by design, so</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// the network is never idle and `NetworkIdle` would time out on every single</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-comment">/// scenario that uses this actor (the Phase-0 spike&#39;s Stage-4 finding).</span>
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-keyword">let</span> launch (chromePath<span class="hljs-symbol">:</span> string) (userDataDir<span class="hljs-symbol">:</span> string) (rect<span class="hljs-symbol">:</span> <span class="hljs-title">Rect</span>) (pageUrl<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">Handle</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L41"></a><span class="ln">  41</span>    async {
<a id="L42"></a><span class="ln">  42</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> playwright <span class="hljs-symbol">=</span> <span class="hljs-title">Playwright</span>.<span class="hljs-title">CreateAsync</span>() <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L43"></a><span class="ln">  43</span>      <span class="hljs-keyword">let</span> options <span class="hljs-symbol">=</span> <span class="hljs-title">BrowserTypeLaunchPersistentContextOptions</span>()
<a id="L44"></a><span class="ln">  44</span>      options.<span class="hljs-title">ExecutablePath</span> <span class="hljs-symbol">&lt;-</span> chromePath
<a id="L45"></a><span class="ln">  45</span>      options.<span class="hljs-title">Headless</span> <span class="hljs-symbol">&lt;-</span> <span class="hljs-literal">false</span>
<a id="L46"></a><span class="ln">  46</span>  
<a id="L47"></a><span class="ln">  47</span>      options.<span class="hljs-title">Args</span> <span class="hljs-symbol">&lt;-</span>
<a id="L48"></a><span class="ln">  48</span>        <span class="hljs-title">ResizeArray</span>
<a id="L49"></a><span class="ln">  49</span>          [ <span class="hljs-string">&quot;--no-sandbox&quot;</span>
<a id="L50"></a><span class="ln">  50</span>            <span class="hljs-string">&quot;--disable-gpu&quot;</span>
<a id="L51"></a><span class="ln">  51</span>            <span class="hljs-string">&quot;--ozone-platform=x11&quot;</span>
<a id="L52"></a><span class="ln">  52</span>            sprintf <span class="hljs-string">&quot;--window-position=%d,%d&quot;</span> rect.<span class="hljs-title">X</span> rect.<span class="hljs-title">Y</span>
<a id="L53"></a><span class="ln">  53</span>            sprintf <span class="hljs-string">&quot;--window-size=%d,%d&quot;</span> rect.<span class="hljs-title">W</span> rect.<span class="hljs-title">H</span>
<a id="L54"></a><span class="ln">  54</span>            <span class="hljs-string">&quot;--no-first-run&quot;</span>
<a id="L55"></a><span class="ln">  55</span>            <span class="hljs-string">&quot;--disable-features=Translate&quot;</span>
<a id="L56"></a><span class="ln">  56</span>            <span class="hljs-string">&quot;--disable-extensions&quot;</span>
<a id="L57"></a><span class="ln">  57</span>            <span class="hljs-string">&quot;--disable-infobars&quot;</span>
<a id="L58"></a><span class="ln">  58</span>            <span class="hljs-string">&quot;--no-default-browser-check&quot;</span>
<a id="L59"></a><span class="ln">  59</span>            sprintf <span class="hljs-string">&quot;--app=%s&quot;</span> pageUrl ]
<a id="L60"></a><span class="ln">  60</span>  
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> context <span class="hljs-symbol">=</span> playwright.<span class="hljs-title">Chromium</span>.<span class="hljs-title">LaunchPersistentContextAsync</span>(userDataDir, options) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> <span class="hljs-title">Async</span>.<span class="hljs-title">Sleep</span> <span class="hljs-number">1000</span>
<a id="L63"></a><span class="ln">  63</span>  
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-keyword">let</span> page <span class="hljs-symbol">=</span>
<a id="L65"></a><span class="ln">  65</span>        <span class="hljs-keyword">if</span> context.<span class="hljs-title">Pages</span>.<span class="hljs-title">Count</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span>
<a id="L66"></a><span class="ln">  66</span>          context.<span class="hljs-title">Pages</span>.[<span class="hljs-number">0</span>]
<a id="L67"></a><span class="ln">  67</span>        <span class="hljs-keyword">else</span>
<a id="L68"></a><span class="ln">  68</span>          context.<span class="hljs-title">WaitForPageAsync</span>() <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">RunSynchronously</span>
<a id="L69"></a><span class="ln">  69</span>  
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> page.<span class="hljs-title">WaitForLoadStateAsync</span>(<span class="hljs-title">LoadState</span>.<span class="hljs-title">Load</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> hideRealCursor page
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-keyword">return</span> { <span class="hljs-title">Playwright</span> <span class="hljs-symbol">=</span> playwright; <span class="hljs-title">Context</span> <span class="hljs-symbol">=</span> context; <span class="hljs-title">Page</span> <span class="hljs-symbol">=</span> page }
<a id="L73"></a><span class="ln">  73</span>    }
<a id="L74"></a><span class="ln">  74</span>  
<a id="L75"></a><span class="ln">  75</span>  <span class="hljs-comment">/// Resolves a `DashboardElement` target to the `ScreenRect` Playwright itself</span>
<a id="L76"></a><span class="ln">  76</span>  <span class="hljs-comment">/// measured. `--app` mode has no browser chrome, so page coordinates equal</span>
<a id="L77"></a><span class="ln">  77</span>  <span class="hljs-comment">/// screen coordinates at the window&#39;s placed origin (&#167;4.4, &#167;4.12).</span>
<a id="L78"></a><span class="ln">  78</span>  <span class="hljs-keyword">let</span> resolve (handle<span class="hljs-symbol">:</span> <span class="hljs-title">Handle</span>) (dashboardId<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardId</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ScreenRect</span> option<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L79"></a><span class="ln">  79</span>    async {
<a id="L80"></a><span class="ln">  80</span>      <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> box <span class="hljs-symbol">=</span> handle.<span class="hljs-title">Page</span>.<span class="hljs-title">Locator</span>(testIdSelector dashboardId).<span class="hljs-title">BoundingBoxAsync</span>() <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>      <span class="hljs-keyword">return</span>
<a id="L83"></a><span class="ln">  83</span>        <span class="hljs-keyword">match</span> box <span class="hljs-keyword">with</span>
<a id="L84"></a><span class="ln">  84</span>        <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L85"></a><span class="ln">  85</span>        <span class="hljs-symbol">|</span> b <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> { <span class="hljs-title">X</span> <span class="hljs-symbol">=</span> int b.<span class="hljs-title">X</span>; <span class="hljs-title">Y</span> <span class="hljs-symbol">=</span> int b.<span class="hljs-title">Y</span>; <span class="hljs-title">W</span> <span class="hljs-symbol">=</span> int b.<span class="hljs-title">Width</span>; <span class="hljs-title">H</span> <span class="hljs-symbol">=</span> int b.<span class="hljs-title">Height</span> }
<a id="L86"></a><span class="ln">  86</span>    }
<a id="L87"></a><span class="ln">  87</span>  
<a id="L88"></a><span class="ln">  88</span>  <span class="hljs-comment">/// Observes an `Expectation` through the DOM (&#167;4.7 layer 1: the semantic API</span>
<a id="L89"></a><span class="ln">  89</span>  <span class="hljs-comment">/// that proves the UI-driven action actually worked, not a pixel guess).</span>
<a id="L90"></a><span class="ln">  90</span>  <span class="hljs-comment">/// Only the case `hello-dashboard` needs (`PageShows`) is wired to a real</span>
<a id="L91"></a><span class="ln">  91</span>  <span class="hljs-comment">/// check today; every other case name-matches the plan&#39;s own vocabulary so a</span>
<a id="L92"></a><span class="ln">  92</span>  <span class="hljs-comment">/// future scenario extends this one function rather than inventing a second</span>
<a id="L93"></a><span class="ln">  93</span>  <span class="hljs-comment">/// observation mechanism.</span>
<a id="L94"></a><span class="ln">  94</span>  <span class="hljs-keyword">let</span> observe (handle<span class="hljs-symbol">:</span> <span class="hljs-title">Handle</span>) (expectation<span class="hljs-symbol">:</span> <span class="hljs-title">Expectation</span>) (timeoutMs<span class="hljs-symbol">:</span> float) <span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>bool<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L95"></a><span class="ln">  95</span>    async {
<a id="L96"></a><span class="ln">  96</span>      <span class="hljs-keyword">match</span> expectation <span class="hljs-keyword">with</span>
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Expectation</span>.<span class="hljs-title">PageShows</span>(dashboardId, _text) <span class="hljs-symbol">-&gt;</span>
<a id="L98"></a><span class="ln">  98</span>        <span class="hljs-keyword">try</span>
<a id="L99"></a><span class="ln">  99</span>          <span class="hljs-keyword">let</span> opts <span class="hljs-symbol">=</span> <span class="hljs-title">PageWaitForSelectorOptions</span>(<span class="hljs-title">Timeout</span> <span class="hljs-symbol">=</span> float32 timeoutMs)
<a id="L100"></a><span class="ln"> 100</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> handle.<span class="hljs-title">Page</span>.<span class="hljs-title">WaitForSelectorAsync</span>(testIdSelector dashboardId, opts) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L101"></a><span class="ln"> 101</span>          <span class="hljs-keyword">return</span> <span class="hljs-literal">true</span>
<a id="L102"></a><span class="ln"> 102</span>        <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L103"></a><span class="ln"> 103</span>          <span class="hljs-keyword">return</span> <span class="hljs-literal">false</span>
<a id="L104"></a><span class="ln"> 104</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">return</span> <span class="hljs-literal">false</span>
<a id="L105"></a><span class="ln"> 105</span>    }
<a id="L106"></a><span class="ln"> 106</span>  
<a id="L107"></a><span class="ln"> 107</span>  <span class="hljs-comment">/// Runs a non-input client command. The only token this actor understands</span>
<a id="L108"></a><span class="ln"> 108</span>  <span class="hljs-comment">/// today is `&quot;select-session&quot;` (`CellAgent.fs`&#39;s `runStep`, right after an</span>
<a id="L109"></a><span class="ln"> 109</span>  <span class="hljs-comment">/// editor client&#39;s own real `create-session*` command succeeds): the</span>
<a id="L110"></a><span class="ln"> 110</span>  <span class="hljs-comment">/// product&#39;s OWN doctrine is that creating a session never switches the</span>
<a id="L111"></a><span class="ln"> 111</span>  <span class="hljs-comment">/// dashboard&#39;s main panel away from the &quot;Start a Session&quot; picker — only</span>
<a id="L112"></a><span class="ln"> 112</span>  <span class="hljs-comment">/// CLICKING a session card does (`Scenarios.fs`&#39;s `helloDashboard` step 2</span>
<a id="L113"></a><span class="ln"> 113</span>  <span class="hljs-comment">/// comment, and its own dashboard-client scenarios all drive that click as</span>
<a id="L114"></a><span class="ln"> 114</span>  <span class="hljs-comment">/// a real filmed step). An editor client&#39;s session is created through the</span>
<a id="L115"></a><span class="ln"> 115</span>  <span class="hljs-comment">/// daemon API/plugin command directly — no click ever reaches this</span>
<a id="L116"></a><span class="ln"> 116</span>  <span class="hljs-comment">/// narrator pane — so without this, the pane sits on the picker forever</span>
<a id="L117"></a><span class="ln"> 117</span>  <span class="hljs-comment">/// and `#session-output`/`#session-status` never render for it. This waits</span>
<a id="L118"></a><span class="ln"> 118</span>  <span class="hljs-comment">/// for the newly-created session&#39;s own sidebar card to appear (the daemon</span>
<a id="L119"></a><span class="ln"> 119</span>  <span class="hljs-comment">/// pushes it over SSE the moment `/api/sessions/create` returns, well</span>
<a id="L120"></a><span class="ln"> 120</span>  <span class="hljs-comment">/// before warmup finishes) and clicks it — the SAME real click a Dashboard-</span>
<a id="L121"></a><span class="ln"> 121</span>  <span class="hljs-comment">/// client scenario&#39;s own `Action.Click(Target.DashboardElement</span>
<a id="L122"></a><span class="ln"> 122</span>  <span class="hljs-comment">/// DashboardId.SessionCard)` step performs, just dispatched by this actor</span>
<a id="L123"></a><span class="ln"> 123</span>  <span class="hljs-comment">/// itself instead of through XTest, since the narrator is an observation</span>
<a id="L124"></a><span class="ln"> 124</span>  <span class="hljs-comment">/// pane, not the on-camera actor a scenario is filming input for.</span>
<a id="L125"></a><span class="ln"> 125</span>  <span class="hljs-keyword">let</span> command (handle<span class="hljs-symbol">:</span> <span class="hljs-title">Handle</span>) (token<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L126"></a><span class="ln"> 126</span>    async {
<a id="L127"></a><span class="ln"> 127</span>      <span class="hljs-keyword">if</span> token <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;select-session&quot;</span> <span class="hljs-keyword">then</span>
<a id="L128"></a><span class="ln"> 128</span>        <span class="hljs-keyword">try</span>
<a id="L129"></a><span class="ln"> 129</span>          <span class="hljs-keyword">let</span> card <span class="hljs-symbol">=</span> handle.<span class="hljs-title">Page</span>.<span class="hljs-title">Locator</span>(testIdSelector <span class="hljs-title">DashboardId</span>.<span class="hljs-title">SessionCard</span>).<span class="hljs-title">First</span>
<a id="L130"></a><span class="ln"> 130</span>          <span class="hljs-keyword">let</span> waitOpts <span class="hljs-symbol">=</span> <span class="hljs-title">LocatorWaitForOptions</span>(<span class="hljs-title">Timeout</span> <span class="hljs-symbol">=</span> <span class="hljs-number">30000.0f</span>)
<a id="L131"></a><span class="ln"> 131</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> card.<span class="hljs-title">WaitForAsync</span>(waitOpts) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L132"></a><span class="ln"> 132</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> card.<span class="hljs-title">ClickAsync</span>() <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L133"></a><span class="ln"> 133</span>        <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L134"></a><span class="ln"> 134</span>          <span class="hljs-comment">// A real, honest failure here surfaces the same way every other</span>
<a id="L135"></a><span class="ln"> 135</span>          <span class="hljs-comment">// missing/failed observation does — through the step&#39;s own</span>
<a id="L136"></a><span class="ln"> 136</span>          <span class="hljs-comment">// `Expect` never resolving on `#session-output`/`#session-status`,</span>
<a id="L137"></a><span class="ln"> 137</span>          <span class="hljs-comment">// never a swallowed exception pretending the narrator caught up.</span>
<a id="L138"></a><span class="ln"> 138</span>          ()
<a id="L139"></a><span class="ln"> 139</span>      <span class="hljs-keyword">else</span>
<a id="L140"></a><span class="ln"> 140</span>        ()
<a id="L141"></a><span class="ln"> 141</span>    }
<a id="L142"></a><span class="ln"> 142</span>  
<a id="L143"></a><span class="ln"> 143</span>  <span class="hljs-keyword">let</span> close (handle<span class="hljs-symbol">:</span> <span class="hljs-title">Handle</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>unit<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L144"></a><span class="ln"> 144</span>    async {
<a id="L145"></a><span class="ln"> 145</span>      <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> handle.<span class="hljs-title">Context</span>.<span class="hljs-title">CloseAsync</span>() <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L146"></a><span class="ln"> 146</span>      handle.<span class="hljs-title">Playwright</span>.<span class="hljs-title">Dispose</span>()
<a id="L147"></a><span class="ln"> 147</span>    }
<a id="L148"></a><span class="ln"> 148</span>  
<a id="L149"></a><span class="ln"> 149</span>  <span class="hljs-comment">/// Wraps this actor behind the cell-agent&#39;s actor-dispatch seam (Island F,</span>
<a id="L150"></a><span class="ln"> 150</span>  <span class="hljs-comment">/// demo-actors-plan.md &#167;1.2/&#167;1.3): the ONLY product change the seam requires</span>
<a id="L151"></a><span class="ln"> 151</span>  <span class="hljs-comment">/// of Dashboard is exposing its existing launch/resolve/observe/close shape</span>
<a id="L152"></a><span class="ln"> 152</span>  <span class="hljs-comment">/// through the shared `LiveActor` record instead of `CellAgent.fs` hard-</span>
<a id="L153"></a><span class="ln"> 153</span>  <span class="hljs-comment">/// calling `Dashboard.*` by name. `ResolveRect`/`Observe` below are moved</span>
<a id="L154"></a><span class="ln"> 154</span>  <span class="hljs-comment">/// here VERBATIM from the pre-seam cell-agent&#39;s own private `resolveRect`/</span>
<a id="L155"></a><span class="ln"> 155</span>  <span class="hljs-comment">/// expectation-wait logic (scroll-into-view before a 10s bounding-box read;</span>
<a id="L156"></a><span class="ln"> 156</span>  <span class="hljs-comment">/// a 90s-capped `WaitForSelectorAsync` for expectations, since a real</span>
<a id="L157"></a><span class="ln"> 157</span>  <span class="hljs-comment">/// session warmup can genuinely take longer than a UI-click ever needed to)</span>
<a id="L158"></a><span class="ln"> 158</span>  <span class="hljs-comment">/// — behavior-identical, just reachable through the seam instead of inline</span>
<a id="L159"></a><span class="ln"> 159</span>  <span class="hljs-comment">/// in the cell-agent. `Command` runs this module&#39;s own `command` above —</span>
<a id="L160"></a><span class="ln"> 160</span>  <span class="hljs-comment">/// the ONE token it understands is `&quot;select-session&quot;`, dispatched by</span>
<a id="L161"></a><span class="ln"> 161</span>  <span class="hljs-comment">/// `CellAgent.fs`&#39;s `runStep` right after an editor client&#39;s real</span>
<a id="L162"></a><span class="ln"> 162</span>  <span class="hljs-comment">/// create-session command succeeds, so the narrator pane always ends up</span>
<a id="L163"></a><span class="ln"> 163</span>  <span class="hljs-comment">/// looking at the session that client just created.</span>
<a id="L164"></a><span class="ln"> 164</span>  <span class="hljs-keyword">let</span> toLiveActor (handle<span class="hljs-symbol">:</span> <span class="hljs-title">Handle</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">LiveActor</span> <span class="hljs-symbol">=</span>
<a id="L165"></a><span class="ln"> 165</span>    <span class="hljs-keyword">let</span> resolveRect (selector<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ScreenRect</span> option<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L166"></a><span class="ln"> 166</span>      async {
<a id="L167"></a><span class="ln"> 167</span>        <span class="hljs-keyword">try</span>
<a id="L168"></a><span class="ln"> 168</span>          <span class="hljs-keyword">let</span> locator <span class="hljs-symbol">=</span> handle.<span class="hljs-title">Page</span>.<span class="hljs-title">Locator</span>(selector)
<a id="L169"></a><span class="ln"> 169</span>          <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> locator.<span class="hljs-title">ScrollIntoViewIfNeededAsync</span>() <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L170"></a><span class="ln"> 170</span>          <span class="hljs-keyword">let</span> opts <span class="hljs-symbol">=</span> <span class="hljs-title">LocatorBoundingBoxOptions</span>(<span class="hljs-title">Timeout</span> <span class="hljs-symbol">=</span> <span class="hljs-number">10000.0f</span>)
<a id="L171"></a><span class="ln"> 171</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> box <span class="hljs-symbol">=</span> locator.<span class="hljs-title">BoundingBoxAsync</span>(opts) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L172"></a><span class="ln"> 172</span>  
<a id="L173"></a><span class="ln"> 173</span>          <span class="hljs-keyword">return</span>
<a id="L174"></a><span class="ln"> 174</span>            <span class="hljs-keyword">match</span> box <span class="hljs-keyword">with</span>
<a id="L175"></a><span class="ln"> 175</span>            <span class="hljs-symbol">|</span> <span class="hljs-keyword">null</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L176"></a><span class="ln"> 176</span>            <span class="hljs-symbol">|</span> b <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> { <span class="hljs-title">X</span> <span class="hljs-symbol">=</span> int b.<span class="hljs-title">X</span>; <span class="hljs-title">Y</span> <span class="hljs-symbol">=</span> int b.<span class="hljs-title">Y</span>; <span class="hljs-title">W</span> <span class="hljs-symbol">=</span> int b.<span class="hljs-title">Width</span>; <span class="hljs-title">H</span> <span class="hljs-symbol">=</span> int b.<span class="hljs-title">Height</span> }
<a id="L177"></a><span class="ln"> 177</span>        <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L178"></a><span class="ln"> 178</span>          <span class="hljs-keyword">return</span> <span class="hljs-title">None</span>
<a id="L179"></a><span class="ln"> 179</span>      }
<a id="L180"></a><span class="ln"> 180</span>  
<a id="L181"></a><span class="ln"> 181</span>    <span class="hljs-keyword">let</span> observeSelector (selector<span class="hljs-symbol">:</span> string) (timeoutMs<span class="hljs-symbol">:</span> float) <span class="hljs-symbol">:</span> <span class="hljs-title">Async</span><span class="hljs-symbol">&lt;</span>bool<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L182"></a><span class="ln"> 182</span>      async {
<a id="L183"></a><span class="ln"> 183</span>        <span class="hljs-keyword">try</span>
<a id="L184"></a><span class="ln"> 184</span>          <span class="hljs-keyword">let</span> opts <span class="hljs-symbol">=</span> <span class="hljs-title">PageWaitForSelectorOptions</span>(<span class="hljs-title">Timeout</span> <span class="hljs-symbol">=</span> float32 timeoutMs)
<a id="L185"></a><span class="ln"> 185</span>          <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> _ <span class="hljs-symbol">=</span> handle.<span class="hljs-title">Page</span>.<span class="hljs-title">WaitForSelectorAsync</span>(selector, opts) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Async</span>.<span class="hljs-title">AwaitTask</span>
<a id="L186"></a><span class="ln"> 186</span>          <span class="hljs-keyword">return</span> <span class="hljs-literal">true</span>
<a id="L187"></a><span class="ln"> 187</span>        <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L188"></a><span class="ln"> 188</span>          <span class="hljs-keyword">return</span> <span class="hljs-literal">false</span>
<a id="L189"></a><span class="ln"> 189</span>      }
<a id="L190"></a><span class="ln"> 190</span>  
<a id="L191"></a><span class="ln"> 191</span>    { <span class="hljs-title">Id</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ActorId</span>.<span class="hljs-title">Dashboard</span>
<a id="L192"></a><span class="ln"> 192</span>      <span class="hljs-title">ResolveRect</span> <span class="hljs-symbol">=</span> resolveRect
<a id="L193"></a><span class="ln"> 193</span>      <span class="hljs-title">Observe</span> <span class="hljs-symbol">=</span> observeSelector
<a id="L194"></a><span class="ln"> 194</span>      <span class="hljs-title">Command</span> <span class="hljs-symbol">=</span> command handle
<a id="L195"></a><span class="ln"> 195</span>      <span class="hljs-title">Close</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> close handle }
<a id="L196"></a><span class="ln"> 196</span>  
</pre></body></html>