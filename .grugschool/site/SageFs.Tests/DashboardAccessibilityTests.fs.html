<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Tests/DashboardAccessibilityTests.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Tests/DashboardAccessibilityTests.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// The accessibility basics of the dashboard shell: enough contrast for the dim text the page uses for every secondary</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">/// line, a way for a person who asks their system for less motion to get it, and banners a screen reader is told about.</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">DashboardAccessibilityTests</span>
<a id="L4"></a><span class="ln">   4</span>  
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Flip</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Falco</span>.<span class="hljs-title">Markup</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>
<a id="L11"></a><span class="ln">  11</span>  
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// WCAG 2.x AA for normal-size text. The page sets its secondary lines at 0.65 to 0.75 rem, so the large-text allowance</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// (3:1) does not apply.</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> minimumContrast <span class="hljs-symbol">=</span> <span class="hljs-number">4.5</span>
<a id="L15"></a><span class="ln">  15</span>  
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// The `--name: #rrggbb` the stylesheet declares in its first (default theme) block.</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> declaredColour (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-keyword">let</span> m <span class="hljs-symbol">=</span> <span class="hljs-title">Regex</span>.<span class="hljs-title">Match</span>(<span class="hljs-title">Dashboard</span>.dashboardCss, sprintf <span class="hljs-string">@&quot;%s:\s*#([0-9a-fA-F]{6})&quot;</span> (<span class="hljs-title">Regex</span>.<span class="hljs-title">Escape</span> name))
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-keyword">match</span> m.<span class="hljs-title">Success</span> <span class="hljs-keyword">with</span>
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> m.<span class="hljs-title">Groups</span>.[<span class="hljs-number">1</span>].<span class="hljs-title">Value</span>
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;the stylesheet declares no %s&quot;</span> name
<a id="L22"></a><span class="ln">  22</span>  
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// Relative luminance of an sRGB colour, as WCAG defines it.</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> luminance (hex<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> float <span class="hljs-symbol">=</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-keyword">let</span> channel (offset<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-keyword">let</span> c <span class="hljs-symbol">=</span> float (<span class="hljs-title">Convert</span>.<span class="hljs-title">ToInt32</span>(hex.<span class="hljs-title">Substring</span>(offset, <span class="hljs-number">2</span>), <span class="hljs-number">16</span>)) <span class="hljs-symbol">/</span> <span class="hljs-number">255.0</span>
<a id="L27"></a><span class="ln">  27</span>      <span class="hljs-keyword">match</span> c <span class="hljs-symbol">&lt;=</span> <span class="hljs-number">0.03928</span> <span class="hljs-keyword">with</span>
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> c <span class="hljs-symbol">/</span> <span class="hljs-number">12.92</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Math</span>.<span class="hljs-title">Pow</span>((c <span class="hljs-symbol">+</span> <span class="hljs-number">0.055</span>) <span class="hljs-symbol">/</span> <span class="hljs-number">1.055</span>, <span class="hljs-number">2.4</span>)
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-number">0.2126</span> <span class="hljs-symbol">*</span> channel <span class="hljs-number">0</span> <span class="hljs-symbol">+</span> <span class="hljs-number">0.7152</span> <span class="hljs-symbol">*</span> channel <span class="hljs-number">2</span> <span class="hljs-symbol">+</span> <span class="hljs-number">0.0722</span> <span class="hljs-symbol">*</span> channel <span class="hljs-number">4</span>
<a id="L31"></a><span class="ln">  31</span>  
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> contrast (foreground<span class="hljs-symbol">:</span> string) (background<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> float <span class="hljs-symbol">=</span>
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-keyword">let</span> a, b <span class="hljs-symbol">=</span> luminance foreground, luminance background
<a id="L34"></a><span class="ln">  34</span>    (<span class="hljs-title">Math</span>.<span class="hljs-title">Max</span>(a, b) <span class="hljs-symbol">+</span> <span class="hljs-number">0.05</span>) <span class="hljs-symbol">/</span> (<span class="hljs-title">Math</span>.<span class="hljs-title">Min</span>(a, b) <span class="hljs-symbol">+</span> <span class="hljs-number">0.05</span>)
<a id="L35"></a><span class="ln">  35</span>  
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">/// The body of the first `@media (prefers-reduced-motion: reduce) { ... }` rule, braces matched.</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> reducedMotionBlock () <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L38"></a><span class="ln">  38</span>    <span class="hljs-keyword">let</span> css <span class="hljs-symbol">=</span> <span class="hljs-title">Dashboard</span>.dashboardCss
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-keyword">let</span> start <span class="hljs-symbol">=</span> css.<span class="hljs-title">IndexOf</span> <span class="hljs-string">&quot;@media (prefers-reduced-motion: reduce)&quot;</span>
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-keyword">match</span> start <span class="hljs-keyword">with</span>
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-symbol">|</span> <span class="hljs-symbol">-</span><span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L43"></a><span class="ln">  43</span>      <span class="hljs-keyword">let</span> open&#39; <span class="hljs-symbol">=</span> css.<span class="hljs-title">IndexOf</span>(&#39;{&#39;, start)
<a id="L44"></a><span class="ln">  44</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> depth <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> finish <span class="hljs-symbol">=</span> open&#39;
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> fin <span class="hljs-symbol">=</span> <span class="hljs-literal">false</span>
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-keyword">while</span> <span class="hljs-keyword">not</span> fin <span class="hljs-symbol">&amp;&amp;</span> finish <span class="hljs-symbol">&lt;</span> css.<span class="hljs-title">Length</span> <span class="hljs-keyword">do</span>
<a id="L48"></a><span class="ln">  48</span>        <span class="hljs-keyword">match</span> css.[finish] <span class="hljs-keyword">with</span>
<a id="L49"></a><span class="ln">  49</span>        <span class="hljs-symbol">|</span> &#39;{&#39; <span class="hljs-symbol">-&gt;</span> depth <span class="hljs-symbol">&lt;-</span> depth <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L50"></a><span class="ln">  50</span>        <span class="hljs-symbol">|</span> &#39;}&#39; <span class="hljs-symbol">-&gt;</span>
<a id="L51"></a><span class="ln">  51</span>          depth <span class="hljs-symbol">&lt;-</span> depth <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>
<a id="L52"></a><span class="ln">  52</span>          fin <span class="hljs-symbol">&lt;-</span> depth <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L53"></a><span class="ln">  53</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L54"></a><span class="ln">  54</span>        finish <span class="hljs-symbol">&lt;-</span> finish <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-title">Some</span> (css.<span class="hljs-title">Substring</span>(open&#39;, finish <span class="hljs-symbol">-</span> open&#39;))
<a id="L56"></a><span class="ln">  56</span>  
<a id="L57"></a><span class="ln">  57</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L58"></a><span class="ln">  58</span>  <span class="hljs-keyword">let</span> tests <span class="hljs-symbol">=</span>
<a id="L59"></a><span class="ln">  59</span>    testList <span class="hljs-string">&quot;Dashboard accessibility basics&quot;</span> [
<a id="L60"></a><span class="ln">  60</span>  
<a id="L61"></a><span class="ln">  61</span>      testCase <span class="hljs-string">&quot;the contrast helper has teeth: the old dim colour fails on the panel and white-on-black passes&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L62"></a><span class="ln">  62</span>        (contrast <span class="hljs-string">&quot;727169&quot;</span> <span class="hljs-string">&quot;2a2a37&quot;</span> <span class="hljs-symbol">&lt;</span> minimumContrast) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;#727169 on #2a2a37 is 2.88:1 and must be flagged&quot;</span>
<a id="L63"></a><span class="ln">  63</span>        (contrast <span class="hljs-string">&quot;ffffff&quot;</span> <span class="hljs-string">&quot;000000&quot;</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">20.0</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;the maximum contrast is 21:1&quot;</span>
<a id="L64"></a><span class="ln">  64</span>  
<a id="L65"></a><span class="ln">  65</span>      testCase <span class="hljs-string">&quot;WHY — --fg-dim reaches 4.5:1 on the page, the panel and the selection, because every secondary line is set in it at 0.65 to 0.75 rem&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L66"></a><span class="ln">  66</span>        <span class="hljs-keyword">let</span> dim <span class="hljs-symbol">=</span> declaredColour <span class="hljs-string">&quot;--fg-dim&quot;</span>
<a id="L67"></a><span class="ln">  67</span>        <span class="hljs-keyword">for</span> background <span class="hljs-keyword">in</span> [ <span class="hljs-string">&quot;--bg-default&quot;</span>; <span class="hljs-string">&quot;--bg-panel&quot;</span>; <span class="hljs-string">&quot;--bg-selection&quot;</span> ] <span class="hljs-keyword">do</span>
<a id="L68"></a><span class="ln">  68</span>          <span class="hljs-keyword">let</span> ratio <span class="hljs-symbol">=</span> contrast dim (declaredColour background)
<a id="L69"></a><span class="ln">  69</span>          (ratio <span class="hljs-symbol">&gt;=</span> minimumContrast)
<a id="L70"></a><span class="ln">  70</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue (sprintf <span class="hljs-string">&quot;#%s on %s is %.2f:1, below %.1f:1&quot;</span> dim background ratio minimumContrast)
<a id="L71"></a><span class="ln">  71</span>  
<a id="L72"></a><span class="ln">  72</span>      testCase <span class="hljs-string">&quot;WHY — --fg-dim stays dimmer than the body text, because lifting it to default would flatten the hierarchy the dim colour exists for&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L73"></a><span class="ln">  73</span>        <span class="hljs-keyword">let</span> dim, body <span class="hljs-symbol">=</span> luminance (declaredColour <span class="hljs-string">&quot;--fg-dim&quot;</span>), luminance (declaredColour <span class="hljs-string">&quot;--fg-default&quot;</span>)
<a id="L74"></a><span class="ln">  74</span>        (dim <span class="hljs-symbol">&lt;</span> body) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;dim text is still darker than default text&quot;</span>
<a id="L75"></a><span class="ln">  75</span>  
<a id="L76"></a><span class="ln">  76</span>      testCase <span class="hljs-string">&quot;WHY — every built-in theme&#39;s dim text reaches 4.5:1 on the page, the panel and the selection, because the running dashboard writes the theme&#39;s values over the stylesheet&#39;s fallback&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L77"></a><span class="ln">  77</span>        <span class="hljs-keyword">let</span> bare (hex<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> hex.<span class="hljs-title">TrimStart</span> &#39;#&#39;
<a id="L78"></a><span class="ln">  78</span>        <span class="hljs-keyword">let</span> below <span class="hljs-symbol">=</span>
<a id="L79"></a><span class="ln">  79</span>          [ <span class="hljs-keyword">for</span> (name, theme) <span class="hljs-keyword">in</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ThemePresets</span>.all <span class="hljs-keyword">do</span>
<a id="L80"></a><span class="ln">  80</span>              <span class="hljs-keyword">for</span> (surface, background) <span class="hljs-keyword">in</span> [ <span class="hljs-string">&quot;page&quot;</span>, theme.<span class="hljs-title">BgDefault</span>; <span class="hljs-string">&quot;panel&quot;</span>, theme.<span class="hljs-title">BgPanel</span>; <span class="hljs-string">&quot;selection&quot;</span>, theme.<span class="hljs-title">BgSelection</span> ] <span class="hljs-keyword">do</span>
<a id="L81"></a><span class="ln">  81</span>                <span class="hljs-keyword">let</span> ratio <span class="hljs-symbol">=</span> contrast (bare theme.<span class="hljs-title">FgDim</span>) (bare background)
<a id="L82"></a><span class="ln">  82</span>                <span class="hljs-keyword">if</span> ratio <span class="hljs-symbol">&lt;</span> minimumContrast <span class="hljs-keyword">then</span>
<a id="L83"></a><span class="ln">  83</span>                  <span class="hljs-keyword">yield</span> sprintf <span class="hljs-string">&quot;%s: dim %s on the %s (%s) is %.2f:1&quot;</span> name theme.<span class="hljs-title">FgDim</span> surface background ratio ]
<a id="L84"></a><span class="ln">  84</span>        below <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty (sprintf <span class="hljs-string">&quot;no theme may set dim text below %.1f:1, but %s&quot;</span> minimumContrast (<span class="hljs-title">String</span>.<span class="hljs-title">Join</span>(<span class="hljs-string">&quot;; &quot;</span>, below)))
<a id="L85"></a><span class="ln">  85</span>  
<a id="L86"></a><span class="ln">  86</span>      testCase <span class="hljs-string">&quot;WHY — every built-in theme keeps dim text dimmer than its body text, because lifting dim to default would flatten the hierarchy&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L87"></a><span class="ln">  87</span>        <span class="hljs-keyword">let</span> bare (hex<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> hex.<span class="hljs-title">TrimStart</span> &#39;#&#39;
<a id="L88"></a><span class="ln">  88</span>        <span class="hljs-keyword">let</span> flattened <span class="hljs-symbol">=</span>
<a id="L89"></a><span class="ln">  89</span>          [ <span class="hljs-keyword">for</span> (name, theme) <span class="hljs-keyword">in</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ThemePresets</span>.all <span class="hljs-keyword">do</span>
<a id="L90"></a><span class="ln">  90</span>              <span class="hljs-keyword">if</span> luminance (bare theme.<span class="hljs-title">FgDim</span>) <span class="hljs-symbol">&gt;=</span> luminance (bare theme.<span class="hljs-title">FgDefault</span>) <span class="hljs-keyword">then</span>
<a id="L91"></a><span class="ln">  91</span>                <span class="hljs-keyword">yield</span> sprintf <span class="hljs-string">&quot;%s: dim %s is not dimmer than default %s&quot;</span> name theme.<span class="hljs-title">FgDim</span> theme.<span class="hljs-title">FgDefault</span> ]
<a id="L92"></a><span class="ln">  92</span>        flattened <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isEmpty <span class="hljs-string">&quot;dim stays below default in every theme&quot;</span>
<a id="L93"></a><span class="ln">  93</span>  
<a id="L94"></a><span class="ln">  94</span>      testCase <span class="hljs-string">&quot;WHY — a reduced-motion preference stops every animation, because the connection pulse repeats for as long as the daemon is away&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L95"></a><span class="ln">  95</span>        <span class="hljs-keyword">match</span> reducedMotionBlock () <span class="hljs-keyword">with</span>
<a id="L96"></a><span class="ln">  96</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> failtest <span class="hljs-string">&quot;the stylesheet has no prefers-reduced-motion rule&quot;</span>
<a id="L97"></a><span class="ln">  97</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> block <span class="hljs-symbol">-&gt;</span>
<a id="L98"></a><span class="ln">  98</span>          block <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;it applies to every element&quot;</span> <span class="hljs-string">&quot;*&quot;</span>
<a id="L99"></a><span class="ln">  99</span>          <span class="hljs-comment">// Not `animation: none`: the tooltip fade-in ends on `forwards` at opacity 1, so removing it would leave every</span>
<a id="L100"></a><span class="ln"> 100</span>          <span class="hljs-comment">// tooltip invisible. A one-tick, one-iteration animation still lands on its end state.</span>
<a id="L101"></a><span class="ln"> 101</span>          block <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;an animation that repeats runs once&quot;</span> <span class="hljs-string">&quot;animation-iteration-count: 1 !important&quot;</span>
<a id="L102"></a><span class="ln"> 102</span>          block <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;and runs for one tick, still arriving at its end state&quot;</span> <span class="hljs-string">&quot;animation-duration: 0.01ms !important&quot;</span>
<a id="L103"></a><span class="ln"> 103</span>          block <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;without waiting to start&quot;</span> <span class="hljs-string">&quot;animation-delay: 0s !important&quot;</span>
<a id="L104"></a><span class="ln"> 104</span>          block <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;transitions are cut the same way&quot;</span> <span class="hljs-string">&quot;transition-duration: 0.01ms !important&quot;</span>
<a id="L105"></a><span class="ln"> 105</span>          block <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;and smooth scrolling is off&quot;</span> <span class="hljs-string">&quot;scroll-behavior: auto !important&quot;</span>
<a id="L106"></a><span class="ln"> 106</span>  
<a id="L107"></a><span class="ln"> 107</span>      testCase <span class="hljs-string">&quot;WHY — the hard banner is an alert, because a screen reader is otherwise never told the daemon went away&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L108"></a><span class="ln"> 108</span>        <span class="hljs-title">DashboardConnection</span>.hardBanner ()
<a id="L109"></a><span class="ln"> 109</span>        <span class="hljs-symbol">|&gt;</span> renderNode
<a id="L110"></a><span class="ln"> 110</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;the daemon-not-running banner announces itself assertively&quot;</span> <span class="hljs-string">&quot;role=\&quot;alert\&quot;&quot;</span>
<a id="L111"></a><span class="ln"> 111</span>  
<a id="L112"></a><span class="ln"> 112</span>      testCase <span class="hljs-string">&quot;WHY — the soft banner is a status, because paused live updates are worth saying but not worth interrupting for&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L113"></a><span class="ln"> 113</span>        <span class="hljs-title">DashboardConnection</span>.softBanner ()
<a id="L114"></a><span class="ln"> 114</span>        <span class="hljs-symbol">|&gt;</span> renderNode
<a id="L115"></a><span class="ln"> 115</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.stringContains <span class="hljs-string">&quot;the paused-updates banner announces itself politely&quot;</span> <span class="hljs-string">&quot;role=\&quot;status\&quot;&quot;</span>
<a id="L116"></a><span class="ln"> 116</span>    ]
<a id="L117"></a><span class="ln"> 117</span>  
</pre></body></html>