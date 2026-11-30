<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/DashboardFragments.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/DashboardFragments.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardFragments</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Falco</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Falco</span>.<span class="hljs-title">Markup</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Falco</span>.<span class="hljs-title">Datastar</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">StarFederation</span>.<span class="hljs-title">Datastar</span>.<span class="hljs-title">FSharp</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Microsoft</span>.<span class="hljs-title">AspNetCore</span>.<span class="hljs-title">Http</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Measures</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">WarmUp</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Affordances</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ErrorMessages</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardPanelContext</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardTypes</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">TeardownRegistry</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardSinks</span>
<a id="L19"></a><span class="ln">  19</span>  
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-comment">/// Use renderNode + sseStringElements instead of sseHtmlElements</span>
<a id="L21"></a><span class="ln">  21</span>  <span class="hljs-comment">/// (which prepends DOCTYPE to every fragment, causing Datastar to choke).</span>
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-keyword">let</span> ssePatchNode (ctx<span class="hljs-symbol">:</span> <span class="hljs-title">HttpContext</span>) (node<span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span>) <span class="hljs-symbol">=</span>
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-title">Falco</span>.<span class="hljs-title">Datastar</span>.<span class="hljs-title">Response</span>.sseStringElements ctx (renderNode node)
<a id="L24"></a><span class="ln">  24</span>  
<a id="L25"></a><span class="ln">  25</span>  <span class="hljs-comment">/// Escape the five HTML-significant characters — &amp; &lt; &gt; &quot; &#39; — and nothing else.</span>
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-comment">///</span>
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">/// That set is exactly what can open a tag, close a quoted attribute, or start</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// an entity, so the result is inert in text content and in quoted attribute</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-comment">/// values. Everything else (&#183;, &#233;, emoji) passes through unchanged. (Falco&#39;s</span>
<a id="L30"></a><span class="ln">  30</span>  <span class="hljs-comment">/// `Text.enc`/WebUtility.HtmlEncode also entity-encodes every char &gt;= U+00A0,</span>
<a id="L31"></a><span class="ln">  31</span>  <span class="hljs-comment">/// which rewrites benign user-visible text into `&amp;#183;`/`&amp;#128994;` for no</span>
<a id="L32"></a><span class="ln">  32</span>  <span class="hljs-comment">/// security gain.) The encoding lives in `DashboardSinks.Encode.html`, which the attribute sinks share.</span>
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-keyword">let</span> htmlEscape (s<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">DashboardSinks</span>.<span class="hljs-title">Encode</span>.html s
<a id="L34"></a><span class="ln">  34</span>  
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">/// Text node for any runtime string (session ids, dirs, project names,</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-comment">/// messages, eval output). The ONE place a computed string reaches</span>
<a id="L37"></a><span class="ln">  37</span>  <span class="hljs-comment">/// `Text.raw` — every other `Text.raw` in the dashboard takes a string</span>
<a id="L38"></a><span class="ln">  38</span>  <span class="hljs-comment">/// literal, which DashboardEscapingTests enforces structurally.</span>
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-keyword">let</span> textEnc (s<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Text</span>.raw (htmlEscape s)
<a id="L40"></a><span class="ln">  40</span>  
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-comment">/// How many evaluations, as a person says it. &quot;evals&quot; was jargon to the three reviewers who read it.</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-keyword">let</span> evaluationsText (count<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-keyword">match</span> count <span class="hljs-keyword">with</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-symbol">|</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;1 evaluation&quot;</span>
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-symbol">|</span> n <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%d evaluations&quot;</span> n
<a id="L46"></a><span class="ln">  46</span>  
<a id="L47"></a><span class="ln">  47</span>  <span class="hljs-comment">/// The device&#39;s width at its natural scale. Without a viewport meta a phone lays a page out at about 980 px and shrinks it,</span>
<a id="L48"></a><span class="ln">  48</span>  <span class="hljs-comment">/// so the stylesheet&#39;s width media queries never match on the device they were written for.</span>
<a id="L49"></a><span class="ln">  49</span>  <span class="hljs-keyword">let</span> viewportContent <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;width=device-width, initial-scale=1&quot;</span>
<a id="L50"></a><span class="ln">  50</span>  
<a id="L51"></a><span class="ln">  51</span>  <span class="hljs-comment">/// What opens every dashboard page&#39;s head: the charset first (inside the bytes a browser sniffs), then the viewport.</span>
<a id="L52"></a><span class="ln">  52</span>  <span class="hljs-comment">/// Shared by the dashboard shell and the settings page so neither can forget one.</span>
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-keyword">let</span> pageHeadMetas <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> list <span class="hljs-symbol">=</span>
<a id="L54"></a><span class="ln">  54</span>    [ <span class="hljs-title">Elem</span>.meta [ <span class="hljs-title">Attr</span>.charset <span class="hljs-string">&quot;utf-8&quot;</span> ]
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-title">Elem</span>.meta [ <span class="hljs-title">Attr</span>.name <span class="hljs-string">&quot;viewport&quot;</span>; <span class="hljs-title">Attr</span>.content viewportContent ] ]
<a id="L56"></a><span class="ln">  56</span>  
<a id="L57"></a><span class="ln">  57</span>  <span class="hljs-comment">/// Encode a runtime string for use as an attribute VALUE. Falco.Markup emits</span>
<a id="L58"></a><span class="ln">  58</span>  <span class="hljs-comment">/// attribute values verbatim inside double quotes, so a `&quot;` in a working</span>
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-comment">/// directory, title, or path would otherwise break out of the attribute.</span>
<a id="L60"></a><span class="ln">  60</span>  <span class="hljs-comment">/// For the attribute helpers Falco names (`Attr.title`, `Attr.value`, `Attr.href`); `Attr.create` goes through `Sink.attr`.</span>
<a id="L61"></a><span class="ln">  61</span>  <span class="hljs-keyword">let</span> attrEnc (s<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> htmlEscape s
<a id="L62"></a><span class="ln">  62</span>  
<a id="L63"></a><span class="ln">  63</span>  <span class="hljs-comment">/// Stable automation hook for demo/E2E tooling. `name` is always a literal</span>
<a id="L64"></a><span class="ln">  64</span>  <span class="hljs-comment">/// from the fixed kebab-case vocabulary the demos tooling mirrors — never a</span>
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-comment">/// computed string — so a renamed control breaks a contract test, not a demo.</span>
<a id="L66"></a><span class="ln">  66</span>  <span class="hljs-keyword">let</span> testid (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;data-testid&quot;</span> (<span class="hljs-title">UserText</span>.ofString name)
<a id="L67"></a><span class="ln">  67</span>  
<a id="L68"></a><span class="ln">  68</span>  <span class="hljs-comment">/// What the main area says about a session that faulted: why, and what to do about it. The reason and the way out used to</span>
<a id="L69"></a><span class="ln">  69</span>  <span class="hljs-comment">/// be on a sidebar card only, so the place the person was reading said just &quot;Faulted&quot;. Nothing for any other session.</span>
<a id="L70"></a><span class="ln">  70</span>  <span class="hljs-comment">/// It is an alert: a session can fault while the person is looking elsewhere on the page.</span>
<a id="L71"></a><span class="ln">  71</span>  <span class="hljs-keyword">let</span> renderSessionFaultNotice (view<span class="hljs-symbol">:</span> <span class="hljs-title">SessionInView</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-keyword">match</span> view <span class="hljs-keyword">with</span>
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInView</span>.<span class="hljs-title">InPlay</span>(_, <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Faulted</span> reason, _) <span class="hljs-symbol">-&gt;</span>
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-title">Elem</span>.div
<a id="L75"></a><span class="ln">  75</span>        [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-fault-notice&quot;</span>
<a id="L76"></a><span class="ln">  76</span>          testid <span class="hljs-string">&quot;session-fault-notice&quot;</span>
<a id="L77"></a><span class="ln">  77</span>          <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;role&quot;</span> <span class="hljs-string">&quot;alert&quot;</span> ]
<a id="L78"></a><span class="ln">  78</span>        [ <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-fault-title&quot;</span> ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;This session faulted.&quot;</span> ]
<a id="L79"></a><span class="ln">  79</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-fault-reason&quot;</span> ] [ textEnc reason ]
<a id="L80"></a><span class="ln">  80</span>          <span class="hljs-title">Elem</span>.div
<a id="L81"></a><span class="ln">  81</span>            [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-fault-remedy&quot;</span> ]
<a id="L82"></a><span class="ln">  82</span>            [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Stop it with ■ on its card in the sidebar, then start a new session with +.&quot;</span> ] ]
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInView</span>.<span class="hljs-title">InPlay</span>(_, <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Running</span>, _)
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInView</span>.<span class="hljs-title">InPlay</span>(_, <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Starting</span>, _)
<a id="L85"></a><span class="ln">  85</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInView</span>.<span class="hljs-title">InPlay</span>(_, <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Restarting</span>, _)
<a id="L86"></a><span class="ln">  86</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInView</span>.<span class="hljs-title">InPlay</span>(_, <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Lost</span>, _)
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInView</span>.<span class="hljs-title">InPlay</span>(_, <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Stopped</span>, _)
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInView</span>.<span class="hljs-title">InPlay</span>(_, <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Idle</span>, _)
<a id="L89"></a><span class="ln">  89</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInView</span>.<span class="hljs-title">NoSessionInPlay</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;&quot;</span>
<a id="L90"></a><span class="ln">  90</span>  
<a id="L91"></a><span class="ln">  91</span>  <span class="hljs-keyword">let</span> renderKeyboardHelp () <span class="hljs-symbol">=</span>
<a id="L92"></a><span class="ln">  92</span>    <span class="hljs-keyword">let</span> shortcut key desc <span class="hljs-symbol">=</span>
<a id="L93"></a><span class="ln">  93</span>      <span class="hljs-title">Elem</span>.tr [] [
<a id="L94"></a><span class="ln">  94</span>        <span class="hljs-title">Elem</span>.td [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;padding: 2px 8px; font-family: monospace; color: var(--fg-blue);&quot;</span> ] [ textEnc key ]
<a id="L95"></a><span class="ln">  95</span>        <span class="hljs-title">Elem</span>.td [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;padding: 2px 8px;&quot;</span> ] [ textEnc desc ]
<a id="L96"></a><span class="ln">  96</span>      ]
<a id="L97"></a><span class="ln">  97</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">KeyboardHelp</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem;&quot;</span> ] [
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-title">Elem</span>.table [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; border-collapse: collapse;&quot;</span> ] [
<a id="L99"></a><span class="ln">  99</span>        shortcut <span class="hljs-title">EvaluatePopover</span>.<span class="hljs-title">OpenKey</span> <span class="hljs-string">&quot;Open Evaluate (a quick check; Esc closes it)&quot;</span>
<a id="L100"></a><span class="ln"> 100</span>        shortcut <span class="hljs-string">&quot;Alt+Enter&quot;</span> <span class="hljs-string">&quot;Evaluate code&quot;</span>
<a id="L101"></a><span class="ln"> 101</span>        shortcut <span class="hljs-string">&quot;Tab&quot;</span> <span class="hljs-string">&quot;Insert 2 spaces (in editor)&quot;</span>
<a id="L102"></a><span class="ln"> 102</span>        shortcut <span class="hljs-string">&quot;Ctrl+L&quot;</span> <span class="hljs-string">&quot;Clear output&quot;</span>
<a id="L103"></a><span class="ln"> 103</span>      ]
<a id="L104"></a><span class="ln"> 104</span>    ]
<a id="L105"></a><span class="ln"> 105</span>  
<a id="L106"></a><span class="ln"> 106</span>  <span class="hljs-comment">/// Generate a JS object literal mapping theme names → CSS variable strings.</span>
<a id="L107"></a><span class="ln"> 107</span>  <span class="hljs-comment">/// Render the completion dropdown as server-side HTML for Datastar morph.</span>
<a id="L108"></a><span class="ln"> 108</span>  <span class="hljs-comment">/// Each item has data-on-click that calls the client-side insertion utility.</span>
<a id="L109"></a><span class="ln"> 109</span>  <span class="hljs-keyword">let</span> renderCompletionDropdown (items<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionItem</span> list) (cursorPos<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-keyword">match</span> items <span class="hljs-keyword">with</span>
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L112"></a><span class="ln"> 112</span>      <span class="hljs-title">Elem</span>.div
<a id="L113"></a><span class="ln"> 113</span>        [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">CompletionDropdown</span>
<a id="L114"></a><span class="ln"> 114</span>          <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display:none; position:absolute; bottom:100%; left:0; max-height:200px; overflow-y:auto; background:var(--bg-default); border:1px solid var(--bg-selection); border-radius:0; z-index:100; min-width:200px; font-size:0.85em; box-shadow:0 -2px 8px rgba(0,0,0,0.3);&quot;</span> ]
<a id="L115"></a><span class="ln"> 115</span>        []
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-symbol">|</span> items <span class="hljs-symbol">-&gt;</span>
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-title">Elem</span>.div
<a id="L118"></a><span class="ln"> 118</span>        [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">CompletionDropdown</span>
<a id="L119"></a><span class="ln"> 119</span>          <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display:block; position:absolute; bottom:100%; left:0; max-height:200px; overflow-y:auto; background:var(--bg-default); border:1px solid var(--bg-selection); border-radius:0; z-index:100; min-width:200px; font-size:0.85em; box-shadow:0 -2px 8px rgba(0,0,0,0.3);&quot;</span> ]
<a id="L120"></a><span class="ln"> 120</span>        (items <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.mapi (<span class="hljs-keyword">fun</span> i item <span class="hljs-symbol">-&gt;</span>
<a id="L121"></a><span class="ln"> 121</span>          <span class="hljs-title">Elem</span>.div
<a id="L122"></a><span class="ln"> 122</span>            [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;comp-item&quot;</span>
<a id="L123"></a><span class="ln"> 123</span>              <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;padding:2px 6px;cursor:pointer;%s&quot;</span> (<span class="hljs-keyword">match</span> i <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;background:var(--bg-selection)&quot;</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>))
<a id="L124"></a><span class="ln"> 124</span>              <span class="hljs-title">Sink</span>.onEvent (<span class="hljs-title">DomEvent</span>.<span class="hljs-title">Click</span>, sprintf <span class="hljs-string">&quot;window._insertComp(%s,%d)&quot;</span> (<span class="hljs-title">Sink</span>.jsArg (<span class="hljs-title">UserText</span>.ofString item.<span class="hljs-title">ReplacementText</span>)) cursorPos) ]
<a id="L125"></a><span class="ln"> 125</span>            [ textEnc item.<span class="hljs-title">DisplayText</span>
<a id="L126"></a><span class="ln"> 126</span>              <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;opacity:0.5;font-size:0.857em;margin-left:4px;&quot;</span> ] [
<a id="L127"></a><span class="ln"> 127</span>                textEnc (sprintf <span class="hljs-string">&quot;(%s)&quot;</span> (<span class="hljs-title">Features</span>.<span class="hljs-title">AutoCompletion</span>.<span class="hljs-title">CompletionKind</span>.label item.<span class="hljs-title">Kind</span>))
<a id="L128"></a><span class="ln"> 128</span>              ]
<a id="L129"></a><span class="ln"> 129</span>            ]))
<a id="L130"></a><span class="ln"> 130</span>  
<a id="L131"></a><span class="ln"> 131</span>  <span class="hljs-comment">/// Render a &lt;style id=&quot;theme-vars&quot;&gt; element with CSS variables for the given theme.</span>
<a id="L132"></a><span class="ln"> 132</span>  <span class="hljs-comment">/// Pushed via SSE on session switch — Datastar morphs the existing style element.</span>
<a id="L133"></a><span class="ln"> 133</span>  <span class="hljs-keyword">let</span> renderThemeVars (themeName<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-keyword">let</span> config <span class="hljs-symbol">=</span>
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-title">ThemePresets</span>.all
<a id="L136"></a><span class="ln"> 136</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> (n, _) <span class="hljs-symbol">-&gt;</span> n <span class="hljs-symbol">=</span> themeName)
<a id="L137"></a><span class="ln"> 137</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map snd
<a id="L138"></a><span class="ln"> 138</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-title">Theme</span>.defaults
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-title">Elem</span>.style [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">ThemeVars</span> ] [
<a id="L140"></a><span class="ln"> 140</span>      <span class="hljs-title">Text</span>.raw (sprintf <span class="hljs-string">&quot;:root { %s }&quot;</span> (<span class="hljs-title">Theme</span>.toCssVariables config))
<a id="L141"></a><span class="ln"> 141</span>    ]
<a id="L142"></a><span class="ln"> 142</span>  
<a id="L143"></a><span class="ln"> 143</span>  <span class="hljs-comment">/// Render a &lt;select id=&quot;theme-picker&quot;&gt; with the correct option selected.</span>
<a id="L144"></a><span class="ln"> 144</span>  <span class="hljs-comment">/// Pushed via SSE on session switch — Datastar morphs the existing picker.</span>
<a id="L145"></a><span class="ln"> 145</span>  <span class="hljs-comment">/// Uses Ds.bind for two-way signal sync and Ds.onEvent to POST theme change.</span>
<a id="L146"></a><span class="ln"> 146</span>  <span class="hljs-keyword">let</span> renderThemePicker (selectedTheme<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-title">Elem</span>.<span class="hljs-keyword">select</span>
<a id="L148"></a><span class="ln"> 148</span>      [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">ThemePicker</span>
<a id="L149"></a><span class="ln"> 149</span>        <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;theme-select&quot;</span>
<a id="L150"></a><span class="ln"> 150</span>        <span class="hljs-comment">// Named, because the box shows only the current theme&#39;s name (&quot;Kanagawa&quot;) and three reviewers could not tell what it was.</span>
<a id="L151"></a><span class="ln"> 151</span>        <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;Theme&quot;</span>
<a id="L152"></a><span class="ln"> 152</span>        <span class="hljs-title">Attr</span>.title <span class="hljs-string">&quot;Colour theme for the dashboard&quot;</span>
<a id="L153"></a><span class="ln"> 153</span>        <span class="hljs-comment">// Seed the theme signal with the actual current theme so data-bind shows</span>
<a id="L154"></a><span class="ln"> 154</span>        <span class="hljs-comment">// it — otherwise the shell&#39;s empty &quot;&quot; default clobbers the server-rendered</span>
<a id="L155"></a><span class="ln"> 155</span>        <span class="hljs-comment">// &lt;option selected&gt;, and the picker never reflects the live theme.</span>
<a id="L156"></a><span class="ln"> 156</span>        <span class="hljs-title">Sink</span>.signal <span class="hljs-title">Signals</span>.<span class="hljs-title">Theme</span> (<span class="hljs-title">UserText</span>.ofString selectedTheme)
<a id="L157"></a><span class="ln"> 157</span>        <span class="hljs-title">Ds</span>.bind <span class="hljs-title">Signals</span>.<span class="hljs-title">Theme</span>
<a id="L158"></a><span class="ln"> 158</span>        <span class="hljs-comment">// Send the freshly-selected value (not the signal, which is updated</span>
<a id="L159"></a><span class="ln"> 159</span>        <span class="hljs-comment">// async by data-bind) by reading the select element at event time.</span>
<a id="L160"></a><span class="ln"> 160</span>        <span class="hljs-comment">// (event.target, not `this` — Datastar leaves `this` unbound.)</span>
<a id="L161"></a><span class="ln"> 161</span>        <span class="hljs-title">Ds</span>.onEvent (<span class="hljs-string">&quot;change&quot;</span>, <span class="hljs-string">&quot;var t=event.target.value; @post(&#39;/dashboard/set-theme&#39;, {theme: t})&quot;</span>) ]
<a id="L162"></a><span class="ln"> 162</span>      (<span class="hljs-title">ThemePresets</span>.all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (name, _) <span class="hljs-symbol">-&gt;</span>
<a id="L163"></a><span class="ln"> 163</span>        <span class="hljs-title">Elem</span>.option
<a id="L164"></a><span class="ln"> 164</span>          ([ <span class="hljs-title">Attr</span>.value (attrEnc name) ] <span class="hljs-symbol">@</span> (<span class="hljs-keyword">match</span> name <span class="hljs-symbol">=</span> selectedTheme <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;selected&quot;</span> <span class="hljs-string">&quot;selected&quot;</span> ] <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []))
<a id="L165"></a><span class="ln"> 165</span>          [ textEnc (<span class="hljs-string">&quot;Theme: &quot;</span> <span class="hljs-symbol">+</span> name) ]))
<a id="L166"></a><span class="ln"> 166</span>  
<a id="L167"></a><span class="ln"> 167</span>  <span class="hljs-comment">/// Render the workflow picker as a `&lt;select id=&quot;workflow-switcher&quot;&gt;` — the</span>
<a id="L168"></a><span class="ln"> 168</span>  <span class="hljs-comment">/// dashboard&#39;s answer to sagefs-ux-roast.md &#167;4.1/&#167;4.2/&#167;11 Island B item 4:</span>
<a id="L169"></a><span class="ln"> 169</span>  <span class="hljs-comment">/// the badge that used to say &quot;(read-only)&quot; (&quot;the dashboard cannot see the</span>
<a id="L170"></a><span class="ln"> 170</span>  <span class="hljs-comment">/// workflow at all&quot;) is now a real control. `currentLabel` is the viewed</span>
<a id="L171"></a><span class="ln"> 171</span>  <span class="hljs-comment">/// session&#39;s `WorkflowTypes.SessionWorkflow.label` — compared against each</span>
<a id="L172"></a><span class="ln"> 172</span>  <span class="hljs-comment">/// option&#39;s OWN label to decide which `&lt;option&gt;` is selected, so no raw</span>
<a id="L173"></a><span class="ln"> 173</span>  <span class="hljs-comment">/// `SessionWorkflow` value has to be threaded through `DashboardSnapshot`</span>
<a id="L174"></a><span class="ln"> 174</span>  <span class="hljs-comment">/// (which is constructed as a record literal across a dozen test files).</span>
<a id="L175"></a><span class="ln"> 175</span>  <span class="hljs-comment">/// Switching restarts the SAME session id (`SessionOps.SwitchWorkflow`,</span>
<a id="L176"></a><span class="ln"> 176</span>  <span class="hljs-comment">/// spawn-first — see `/dashboard/switch-workflow`), so the viewing session</span>
<a id="L177"></a><span class="ln"> 177</span>  <span class="hljs-comment">/// never changes across the switch and no retarget is needed.</span>
<a id="L178"></a><span class="ln"> 178</span>  <span class="hljs-keyword">let</span> renderWorkflowSwitcher (currentLabel<span class="hljs-symbol">:</span> string) (sessionId<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L179"></a><span class="ln"> 179</span>    <span class="hljs-keyword">match</span> sessionId.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L180"></a><span class="ln"> 180</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">WorkflowSwitcher</span> ] []
<a id="L181"></a><span class="ln"> 181</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L182"></a><span class="ln"> 182</span>      <span class="hljs-title">Elem</span>.<span class="hljs-keyword">select</span>
<a id="L183"></a><span class="ln"> 183</span>        [ <span class="hljs-title">Attr</span>.id (sprintf <span class="hljs-string">&quot;%s-%s&quot;</span> <span class="hljs-title">DomIds</span>.<span class="hljs-title">WorkflowSwitcher</span> sessionId)
<a id="L184"></a><span class="ln"> 184</span>          <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;badge workflow-select&quot;</span>
<a id="L185"></a><span class="ln"> 185</span>          <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size:0.857rem;margin-left:6px;&quot;</span>
<a id="L186"></a><span class="ln"> 186</span>          <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span> (<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;Workflow: %s — choose a workflow to switch (restarts the session)&quot;</span> currentLabel))
<a id="L187"></a><span class="ln"> 187</span>          <span class="hljs-title">Ds</span>.indicator <span class="hljs-title">Signals</span>.<span class="hljs-title">WorkflowSwitchLoading</span>
<a id="L188"></a><span class="ln"> 188</span>          <span class="hljs-title">Ds</span>.attr&#39; (<span class="hljs-string">&quot;disabled&quot;</span>, sprintf <span class="hljs-string">&quot;$%s&quot;</span> <span class="hljs-title">Signals</span>.<span class="hljs-title">WorkflowSwitchLoading</span>)
<a id="L189"></a><span class="ln"> 189</span>          <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">Signals</span>.<span class="hljs-title">WorkflowTarget</span>, <span class="hljs-string">&quot;&quot;</span>)
<a id="L190"></a><span class="ln"> 190</span>          <span class="hljs-comment">// event.target, not `this` — Datastar leaves `this` unbound (same</span>
<a id="L191"></a><span class="ln"> 191</span>          <span class="hljs-comment">// gotcha renderThemePicker&#39;s own onEvent comment documents above).</span>
<a id="L192"></a><span class="ln"> 192</span>          <span class="hljs-comment">// Set the SIGNAL, don&#39;t hand the value to @post as an options object</span>
<a id="L193"></a><span class="ln"> 193</span>          <span class="hljs-comment">// — @post&#39;s second argument is fetch-style request options</span>
<a id="L194"></a><span class="ln"> 194</span>          <span class="hljs-comment">// (payload/headers/contentType/...), not a body. An arbitrary key</span>
<a id="L195"></a><span class="ln"> 195</span>          <span class="hljs-comment">// there is silently dropped, which is the bug this control shipped</span>
<a id="L196"></a><span class="ln"> 196</span>          <span class="hljs-comment">// with: picking a workflow never told the server what was picked.</span>
<a id="L197"></a><span class="ln"> 197</span>          <span class="hljs-comment">// Setting `$workflowTarget` puts it in @post&#39;s default payload (the</span>
<a id="L198"></a><span class="ln"> 198</span>          <span class="hljs-comment">// current signal set), the same way the cursor tracker&#39;s</span>
<a id="L199"></a><span class="ln"> 199</span>          <span class="hljs-comment">// `$cursorPos = ...` already works.</span>
<a id="L200"></a><span class="ln"> 200</span>          <span class="hljs-title">Sink</span>.onEvent
<a id="L201"></a><span class="ln"> 201</span>            (<span class="hljs-title">DomEvent</span>.<span class="hljs-title">Change</span>,
<a id="L202"></a><span class="ln"> 202</span>             sprintf <span class="hljs-string">&quot;$%s = %s; $%s = event.target.value; @post(&#39;/dashboard/switch-workflow&#39;)&quot;</span>
<a id="L203"></a><span class="ln"> 203</span>               <span class="hljs-title">Signals</span>.<span class="hljs-title">ViewingSessionId</span> (<span class="hljs-title">Sink</span>.jsArg (<span class="hljs-title">UserText</span>.ofString sessionId)) <span class="hljs-title">Signals</span>.<span class="hljs-title">WorkflowTarget</span>) ]
<a id="L204"></a><span class="ln"> 204</span>        (<span class="hljs-title">WorkflowSwitch</span>.options <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> w <span class="hljs-symbol">-&gt;</span>
<a id="L205"></a><span class="ln"> 205</span>          <span class="hljs-keyword">let</span> lbl <span class="hljs-symbol">=</span> <span class="hljs-title">WorkflowTypes</span>.<span class="hljs-title">SessionWorkflow</span>.label w
<a id="L206"></a><span class="ln"> 206</span>          <span class="hljs-title">Elem</span>.option
<a id="L207"></a><span class="ln"> 207</span>            ([ <span class="hljs-title">Attr</span>.value (<span class="hljs-title">WorkflowSwitch</span>.requestValue w) ] <span class="hljs-symbol">@</span> (<span class="hljs-keyword">match</span> lbl <span class="hljs-symbol">=</span> currentLabel <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;selected&quot;</span> <span class="hljs-string">&quot;selected&quot;</span> ] <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []))
<a id="L208"></a><span class="ln"> 208</span>            [ textEnc (<span class="hljs-string">&quot;Mode: &quot;</span> <span class="hljs-symbol">+</span> lbl) ]))
<a id="L209"></a><span class="ln"> 209</span>  
<a id="L210"></a><span class="ln"> 210</span>  <span class="hljs-comment">/// The transient control shown the instant a switch is requested — the</span>
<a id="L211"></a><span class="ln"> 211</span>  <span class="hljs-comment">/// teardown path&#39;s `renderTeardownCard` pattern (roast UX-8: &quot;swap the card</span>
<a id="L212"></a><span class="ln"> 212</span>  <span class="hljs-comment">/// for a status message BEFORE awaiting&quot;) applied to the workflow switcher:</span>
<a id="L213"></a><span class="ln"> 213</span>  <span class="hljs-comment">/// this is pushed before the restart is awaited, not after it resolves.</span>
<a id="L214"></a><span class="ln"> 214</span>  <span class="hljs-keyword">let</span> renderWorkflowSwitcherPending (targetLabel<span class="hljs-symbol">:</span> string) (sessionId<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L215"></a><span class="ln"> 215</span>    <span class="hljs-title">Elem</span>.span
<a id="L216"></a><span class="ln"> 216</span>      [ <span class="hljs-title">Attr</span>.id (sprintf <span class="hljs-string">&quot;%s-%s&quot;</span> <span class="hljs-title">DomIds</span>.<span class="hljs-title">WorkflowSwitcher</span> (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId))
<a id="L217"></a><span class="ln"> 217</span>        <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;badge&quot;</span>
<a id="L218"></a><span class="ln"> 218</span>        <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size:0.857rem;margin-left:6px;&quot;</span>
<a id="L219"></a><span class="ln"> 219</span>        <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span> (<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;Switching workflow to %s…&quot;</span> targetLabel))
<a id="L220"></a><span class="ln"> 220</span>        <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;role&quot;</span> <span class="hljs-string">&quot;status&quot;</span> ]
<a id="L221"></a><span class="ln"> 221</span>      [ textEnc (sprintf <span class="hljs-string">&quot;%s %s…&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span>) targetLabel) ]
<a id="L222"></a><span class="ln"> 222</span>  
<a id="L223"></a><span class="ln"> 223</span>  <span class="hljs-comment">/// The directory-autocomplete datalist for the New Session working-dir input.</span>
<a id="L224"></a><span class="ln"> 224</span>  <span class="hljs-comment">/// Morphed by POST /dashboard/dir-suggest as the user types; the input binds to</span>
<a id="L225"></a><span class="ln"> 225</span>  <span class="hljs-comment">/// it via `list=&quot;dir-suggestions&quot;`, so the browser shows native suggestions.</span>
<a id="L226"></a><span class="ln"> 226</span>  <span class="hljs-keyword">let</span> renderDirSuggestions (dirs<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L227"></a><span class="ln"> 227</span>    <span class="hljs-title">Elem</span>.datalist [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">DirSuggestions</span> ]
<a id="L228"></a><span class="ln"> 228</span>      (dirs <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> d <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.option [ <span class="hljs-title">Attr</span>.value (attrEnc d) ] []))
<a id="L229"></a><span class="ln"> 229</span>  
<a id="L230"></a><span class="ln"> 230</span>  
<a id="L231"></a><span class="ln"> 231</span>  <span class="hljs-keyword">let</span> renderSessionStatus (sessionState<span class="hljs-symbol">:</span> <span class="hljs-title">SessionState</span>) (sessionId<span class="hljs-symbol">:</span> string) (workingDir<span class="hljs-symbol">:</span> string) (warmupProgress<span class="hljs-symbol">:</span> string) (workflowLabel<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L232"></a><span class="ln"> 232</span>    <span class="hljs-keyword">let</span> warmupNode <span class="hljs-symbol">=</span>
<a id="L233"></a><span class="ln"> 233</span>      <span class="hljs-keyword">match</span> warmupProgress.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L234"></a><span class="ln"> 234</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L235"></a><span class="ln"> 235</span>        [ <span class="hljs-title">Elem</span>.br []
<a id="L236"></a><span class="ln"> 236</span>          <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta warmup-progress&quot;</span> ] [
<a id="L237"></a><span class="ln"> 237</span>            textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span>)
<a id="L238"></a><span class="ln"> 238</span>            textEnc warmupProgress
<a id="L239"></a><span class="ln"> 239</span>          ] ]
<a id="L240"></a><span class="ln"> 240</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L241"></a><span class="ln"> 241</span>    <span class="hljs-keyword">let</span> workflowBadgeClass <span class="hljs-symbol">=</span>
<a id="L242"></a><span class="ln"> 242</span>      <span class="hljs-keyword">match</span> workflowLabel <span class="hljs-keyword">with</span>
<a id="L243"></a><span class="ln"> 243</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;Live&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;badge badge-live&quot;</span>
<a id="L244"></a><span class="ln"> 244</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;badge badge-workflow&quot;</span>
<a id="L245"></a><span class="ln"> 245</span>    <span class="hljs-keyword">let</span> workflowNode <span class="hljs-symbol">=</span>
<a id="L246"></a><span class="ln"> 246</span>      [ <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; workflowBadgeClass ] [
<a id="L247"></a><span class="ln"> 247</span>          textEnc workflowLabel
<a id="L248"></a><span class="ln"> 248</span>        ] ]
<a id="L249"></a><span class="ln"> 249</span>    <span class="hljs-comment">// The class comes from the display status every other surface uses, so an evaluating session is green here as it is in the</span>
<a id="L250"></a><span class="ln"> 250</span>    <span class="hljs-comment">// sidebar, and a session that has not started is not drawn as a failure.</span>
<a id="L251"></a><span class="ln"> 251</span>    <span class="hljs-keyword">let</span> statusClass <span class="hljs-symbol">=</span> sessionState <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">SessionDisplayStatus</span>.ofSessionState <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">SessionDisplayStatus</span>.cssClass
<a id="L252"></a><span class="ln"> 252</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">SessionStatus</span>; <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;data-working-dir&quot;</span> (<span class="hljs-title">UserText</span>.ofString workingDir) ] [
<a id="L253"></a><span class="ln"> 253</span>      <span class="hljs-keyword">yield</span> <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; (sprintf <span class="hljs-string">&quot;status %s&quot;</span> statusClass) ] [ textEnc (<span class="hljs-title">SessionState</span>.label sessionState) ]
<a id="L254"></a><span class="ln"> 254</span>      <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> workflowNode
<a id="L255"></a><span class="ln"> 255</span>      <span class="hljs-keyword">yield</span> <span class="hljs-title">Elem</span>.br []
<a id="L256"></a><span class="ln"> 256</span>      <span class="hljs-keyword">yield</span> <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span> ] [
<a id="L257"></a><span class="ln"> 257</span>        textEnc (sprintf <span class="hljs-string">&quot;Session: %s | CWD: %s&quot;</span> sessionId workingDir)
<a id="L258"></a><span class="ln"> 258</span>      ]
<a id="L259"></a><span class="ln"> 259</span>      <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> warmupNode
<a id="L260"></a><span class="ln"> 260</span>    ]
<a id="L261"></a><span class="ln"> 261</span>  
<a id="L262"></a><span class="ln"> 262</span>  <span class="hljs-comment">/// Render system alarm banner — visible when ElmLoop throws at any catch site.</span>
<a id="L263"></a><span class="ln"> 263</span>  <span class="hljs-comment">/// Empty list renders a hidden placeholder so Datastar can morph it away.</span>
<a id="L264"></a><span class="ln"> 264</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> disclosureSummaryStyle <span class="hljs-symbol">=</span>
<a id="L265"></a><span class="ln"> 265</span>    <span class="hljs-string">&quot;cursor: pointer; font-weight: bold; font-size: 0.9rem; user-select: none;&quot;</span>
<a id="L266"></a><span class="ln"> 266</span>  
<a id="L267"></a><span class="ln"> 267</span>  <span class="hljs-comment">/// A `&lt;details&gt;` accordion whose open/closed state lives in a Datastar signal</span>
<a id="L268"></a><span class="ln"> 268</span>  <span class="hljs-comment">/// instead of the DOM `open` attribute.</span>
<a id="L269"></a><span class="ln"> 269</span>  <span class="hljs-comment">///</span>
<a id="L270"></a><span class="ln"> 270</span>  <span class="hljs-comment">/// Any push of `#main` is a morph, and a morph replaces the element WITHOUT</span>
<a id="L271"></a><span class="ln"> 271</span>  <span class="hljs-comment">/// `open` — so a raw `&lt;details&gt;` snaps every open accordion shut whenever</span>
<a id="L272"></a><span class="ln"> 272</span>  <span class="hljs-comment">/// something real changes. (It used to be about once a second: a polling</span>
<a id="L273"></a><span class="ln"> 273</span>  <span class="hljs-comment">/// fallback, plus a ticking server-rendered uptime that defeated the</span>
<a id="L274"></a><span class="ln"> 274</span>  <span class="hljs-comment">/// no-change check. Both are gone — see `ElapsedClock` — but the morphs that</span>
<a id="L275"></a><span class="ln"> 275</span>  <span class="hljs-comment">/// real changes cause remain.)</span>
<a id="L276"></a><span class="ln"> 276</span>  <span class="hljs-comment">/// Signals live in Datastar&#39;s client-side store, not the DOM: binding `open`</span>
<a id="L277"></a><span class="ln"> 277</span>  <span class="hljs-comment">/// to `$signalName` means the surviving signal re-supplies `open` after every</span>
<a id="L278"></a><span class="ln"> 278</span>  <span class="hljs-comment">/// morph, and the `toggle` event keeps the signal in sync with what the user</span>
<a id="L279"></a><span class="ln"> 279</span>  <span class="hljs-comment">/// actually clicked (and, since Datastar sends signals with every `@post`,</span>
<a id="L280"></a><span class="ln"> 280</span>  <span class="hljs-comment">/// &quot;synced with the server&quot; — the server sees the current open state on the</span>
<a id="L281"></a><span class="ln"> 281</span>  <span class="hljs-comment">/// next action).</span>
<a id="L282"></a><span class="ln"> 282</span>  <span class="hljs-comment">///</span>
<a id="L283"></a><span class="ln"> 283</span>  <span class="hljs-comment">/// For a signal with a fixed, known name, declare its initial state once via</span>
<a id="L284"></a><span class="ln"> 284</span>  <span class="hljs-comment">/// `Ds.signal (name, initialOpen)` in the page&#39;s signal list (`Dashboard.fs`)</span>
<a id="L285"></a><span class="ln"> 285</span>  <span class="hljs-comment">/// so the GET render, the SSE stream, and every morph agree on the same</span>
<a id="L286"></a><span class="ln"> 286</span>  <span class="hljs-comment">/// starting value. A signal name computed per-item (one `&lt;details&gt;` per row</span>
<a id="L287"></a><span class="ln"> 287</span>  <span class="hljs-comment">/// in a dynamically-sized list, e.g. per session or per tree node) needs no</span>
<a id="L288"></a><span class="ln"> 288</span>  <span class="hljs-comment">/// separate declaration: until the user toggles it, `$name` reads as</span>
<a id="L289"></a><span class="ln"> 289</span>  <span class="hljs-comment">/// undefined (falsy) everywhere — GET, stream, and morph alike — which</span>
<a id="L290"></a><span class="ln"> 290</span>  <span class="hljs-comment">/// renders closed, and the first `toggle` creates the signal in the store.</span>
<a id="L291"></a><span class="ln"> 291</span>  <span class="hljs-comment">/// The few collapsible panels that start OPEN (mirrors their init signal in</span>
<a id="L292"></a><span class="ln"> 292</span>  <span class="hljs-comment">/// Dashboard.fs); every other panel starts collapsed.</span>
<a id="L293"></a><span class="ln"> 293</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> defaultOpenSignals <span class="hljs-symbol">:</span> <span class="hljs-title">Set</span><span class="hljs-symbol">&lt;</span>string<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L294"></a><span class="ln"> 294</span>    set [ <span class="hljs-title">Signals</span>.<span class="hljs-title">BindingsPanelOpen</span>; <span class="hljs-title">Signals</span>.<span class="hljs-title">SessionContextFailedOpensOpen</span> ]
<a id="L295"></a><span class="ln"> 295</span>  
<a id="L296"></a><span class="ln"> 296</span>  <span class="hljs-keyword">let</span> signalDetails (signalName<span class="hljs-symbol">:</span> string) (attrs<span class="hljs-symbol">:</span> <span class="hljs-title">XmlAttribute</span> list) (children<span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L297"></a><span class="ln"> 297</span>    <span class="hljs-comment">// Every collapsible panel gets a stable DOM id (the Datastar way — things are</span>
<a id="L298"></a><span class="ln"> 298</span>    <span class="hljs-comment">// targetable). Callers may pass their own id; otherwise derive one from the</span>
<a id="L299"></a><span class="ln"> 299</span>    <span class="hljs-comment">// signal name so no panel renders id-less.</span>
<a id="L300"></a><span class="ln"> 300</span>    <span class="hljs-keyword">let</span> hasId <span class="hljs-symbol">=</span> attrs <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">function</span> <span class="hljs-title">KeyValueAttr</span>(<span class="hljs-string">&quot;id&quot;</span>, _) <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>)
<a id="L301"></a><span class="ln"> 301</span>    <span class="hljs-keyword">let</span> idAttr <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> hasId <span class="hljs-keyword">then</span> [] <span class="hljs-keyword">else</span> [ <span class="hljs-title">Attr</span>.id signalName ]
<a id="L302"></a><span class="ln"> 302</span>    <span class="hljs-comment">// Open state is owned by the NATIVE &lt;details&gt; element and preserved across the</span>
<a id="L303"></a><span class="ln"> 303</span>    <span class="hljs-comment">// ~1s SSE-fallback morph by `data-preserve-attr=&quot;open&quot;`. The previous</span>
<a id="L304"></a><span class="ln"> 304</span>    <span class="hljs-comment">// `data-attr:open=&quot;$sig&quot;` + `data-on:toggle` pair fought a real summary click:</span>
<a id="L305"></a><span class="ln"> 305</span>    <span class="hljs-comment">// the reactive open&lt;-signal bind reverted the just-opened panel (the signal</span>
<a id="L306"></a><span class="ln"> 306</span>    <span class="hljs-comment">// stayed false because the toggle-writeback lost the race), so with panels</span>
<a id="L307"></a><span class="ln"> 307</span>    <span class="hljs-comment">// collapsed-by-default a click could not open them at all. Letting native</span>
<a id="L308"></a><span class="ln"> 308</span>    <span class="hljs-comment">// &lt;details&gt; own the click and only asking morph to keep the `open` attribute</span>
<a id="L309"></a><span class="ln"> 309</span>    <span class="hljs-comment">// makes the panels reliably clickable AND morph-safe. Panels that must start</span>
<a id="L310"></a><span class="ln"> 310</span>    <span class="hljs-comment">// open render `open` server-side (their first GET has no morph to preserve).</span>
<a id="L311"></a><span class="ln"> 311</span>    <span class="hljs-keyword">let</span> openAttr <span class="hljs-symbol">=</span>
<a id="L312"></a><span class="ln"> 312</span>      <span class="hljs-keyword">match</span> defaultOpenSignals.<span class="hljs-title">Contains</span> signalName <span class="hljs-keyword">with</span>
<a id="L313"></a><span class="ln"> 313</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;open&quot;</span> <span class="hljs-string">&quot;&quot;</span> ]
<a id="L314"></a><span class="ln"> 314</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L315"></a><span class="ln"> 315</span>    <span class="hljs-title">Elem</span>.details
<a id="L316"></a><span class="ln"> 316</span>      (idAttr <span class="hljs-symbol">@</span> attrs <span class="hljs-symbol">@</span> openAttr
<a id="L317"></a><span class="ln"> 317</span>       <span class="hljs-symbol">@</span> [ <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;data-preserve-attr&quot;</span> <span class="hljs-string">&quot;open&quot;</span> ])
<a id="L318"></a><span class="ln"> 318</span>      children
<a id="L319"></a><span class="ln"> 319</span>  
<a id="L320"></a><span class="ln"> 320</span>  <span class="hljs-comment">/// Reduce arbitrary (possibly FSI-derived) text to identifier characters, for</span>
<a id="L321"></a><span class="ln"> 321</span>  <span class="hljs-comment">/// splicing into a Datastar signal name inside an attribute expression.</span>
<a id="L322"></a><span class="ln"> 322</span>  <span class="hljs-keyword">let</span> signalIdent (s<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L323"></a><span class="ln"> 323</span>    s <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.map (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">match</span> <span class="hljs-title">Char</span>.<span class="hljs-title">IsAsciiLetterOrDigit</span> c <span class="hljs-symbol">||</span> c <span class="hljs-symbol">=</span> &#39;_&#39; <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> c <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> &#39;_&#39;)
<a id="L324"></a><span class="ln"> 324</span>  
<a id="L325"></a><span class="ln"> 325</span>  <span class="hljs-comment">/// The signal that says one held row&#39;s click is out: it disables that row&#39;s button and shows that row&#39;s evaluating mark.</span>
<a id="L326"></a><span class="ln"> 326</span>  <span class="hljs-comment">/// Each segment (the binding, then every label down to the getter) is written as lowercase hex and the segments are</span>
<a id="L327"></a><span class="ln"> 327</span>  <span class="hljs-comment">/// joined with an underscore, which hex never contains, so two different rows never share a signal. Joining readable</span>
<a id="L328"></a><span class="ln"> 328</span>  <span class="hljs-comment">/// names did: a/b_c, a_b/c and a-b/c all came out as the same name, and pressing one showed evaluating on the others.</span>
<a id="L329"></a><span class="ln"> 329</span>  <span class="hljs-keyword">let</span> liveEvaluatingSignal (binding<span class="hljs-symbol">:</span> string) (path<span class="hljs-symbol">:</span> string list) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L330"></a><span class="ln"> 330</span>    <span class="hljs-keyword">let</span> hexOf (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> <span class="hljs-title">Convert</span>.<span class="hljs-title">ToHexStringLower</span>(<span class="hljs-title">Text</span>.<span class="hljs-title">Encoding</span>.<span class="hljs-title">UTF8</span>.<span class="hljs-title">GetBytes</span> text)
<a id="L331"></a><span class="ln"> 331</span>    sprintf <span class="hljs-string">&quot;liveEvaluating_%s_%s&quot;</span> (hexOf binding) (path <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map hexOf <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;_&quot;</span>)
<a id="L332"></a><span class="ln"> 332</span>  
<a id="L333"></a><span class="ln"> 333</span>  <span class="hljs-keyword">let</span> renderAlarmBanner (alarms<span class="hljs-symbol">:</span> <span class="hljs-title">SystemAlarmEntry</span> list) <span class="hljs-symbol">=</span>
<a id="L334"></a><span class="ln"> 334</span>    <span class="hljs-keyword">match</span> alarms <span class="hljs-keyword">with</span>
<a id="L335"></a><span class="ln"> 335</span>    <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L336"></a><span class="ln"> 336</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">AlarmBanner</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display:none;&quot;</span> ] []
<a id="L337"></a><span class="ln"> 337</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L338"></a><span class="ln"> 338</span>      <span class="hljs-keyword">let</span> alarmCount <span class="hljs-symbol">=</span> alarms.<span class="hljs-title">Length</span>
<a id="L339"></a><span class="ln"> 339</span>      <span class="hljs-keyword">let</span> alarmCountLabel <span class="hljs-symbol">=</span>
<a id="L340"></a><span class="ln"> 340</span>        sprintf <span class="hljs-string">&quot;%d active alarm%s&quot;</span> alarmCount (<span class="hljs-keyword">if</span> alarmCount <span class="hljs-symbol">=</span> <span class="hljs-number">1</span> <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;s&quot;</span>)
<a id="L341"></a><span class="ln"> 341</span>      <span class="hljs-keyword">let</span> alarmEntries <span class="hljs-symbol">=</span>
<a id="L342"></a><span class="ln"> 342</span>        alarms <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> alarm <span class="hljs-symbol">-&gt;</span>
<a id="L343"></a><span class="ln"> 343</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;alarm-entry&quot;</span> ] [
<a id="L344"></a><span class="ln"> 344</span>            <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;alarm-phase meta&quot;</span> ] [
<a id="L345"></a><span class="ln"> 345</span>              textEnc (sprintf <span class="hljs-string">&quot;[%s]&quot;</span> alarm.<span class="hljs-title">Phase</span>)
<a id="L346"></a><span class="ln"> 346</span>            ]
<a id="L347"></a><span class="ln"> 347</span>            <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;alarm-message&quot;</span> ] [
<a id="L348"></a><span class="ln"> 348</span>              textEnc (sprintf <span class="hljs-string">&quot; %s&quot;</span> alarm.<span class="hljs-title">Message</span>)
<a id="L349"></a><span class="ln"> 349</span>            ]
<a id="L350"></a><span class="ln"> 350</span>            <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;alarm-ts meta&quot;</span> ] [
<a id="L351"></a><span class="ln"> 351</span>              textEnc (sprintf <span class="hljs-string">&quot; @ %s&quot;</span> (alarm.<span class="hljs-title">Timestamp</span>.<span class="hljs-title">ToLocalTime</span>().<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;HH:mm:ss&quot;</span>)))
<a id="L352"></a><span class="ln"> 352</span>            ]
<a id="L353"></a><span class="ln"> 353</span>          ])
<a id="L354"></a><span class="ln"> 354</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">AlarmBanner</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;alarm-banner&quot;</span> ] [
<a id="L355"></a><span class="ln"> 355</span>        signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">AlarmBannerOpen</span> [] [
<a id="L356"></a><span class="ln"> 356</span>          <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style disclosureSummaryStyle ] [
<a id="L357"></a><span class="ln"> 357</span>            <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;alarm-icon&quot;</span> ] [ textEnc (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Alarm</span>) ]
<a id="L358"></a><span class="ln"> 358</span>            <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;alarm-title&quot;</span> ] [
<a id="L359"></a><span class="ln"> 359</span>              textEnc (sprintf <span class="hljs-string">&quot; System Alarm (%d)&quot;</span> alarmCount)
<a id="L360"></a><span class="ln"> 360</span>            ]
<a id="L361"></a><span class="ln"> 361</span>          ]
<a id="L362"></a><span class="ln"> 362</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem;&quot;</span> ] [
<a id="L363"></a><span class="ln"> 363</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;alarm-banner-header&quot;</span> ] [
<a id="L364"></a><span class="ln"> 364</span>              <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span> ] [ textEnc alarmCountLabel ]
<a id="L365"></a><span class="ln"> 365</span>              <span class="hljs-title">Elem</span>.button
<a id="L366"></a><span class="ln"> 366</span>                [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;alarm-dismiss&quot;</span>
<a id="L367"></a><span class="ln"> 367</span>                  <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span><span class="hljs-string">&quot;Dismiss all alarms&quot;</span>
<a id="L368"></a><span class="ln"> 368</span>                  <span class="hljs-title">Ds</span>.onClick (<span class="hljs-title">Ds</span>.post <span class="hljs-string">&quot;/dashboard/dismiss-alarm&quot;</span>) ]
<a id="L369"></a><span class="ln"> 369</span>                [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;✕ dismiss&quot;</span> ]
<a id="L370"></a><span class="ln"> 370</span>            ]
<a id="L371"></a><span class="ln"> 371</span>            <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> alarmEntries
<a id="L372"></a><span class="ln"> 372</span>          ]
<a id="L373"></a><span class="ln"> 373</span>        ]
<a id="L374"></a><span class="ln"> 374</span>      ]
<a id="L375"></a><span class="ln"> 375</span>  
<a id="L376"></a><span class="ln"> 376</span>  <span class="hljs-comment">/// The options for a session card&#39;s project picker: every project in the</span>
<a id="L377"></a><span class="ln"> 377</span>  <span class="hljs-comment">/// session&#39;s root (noise-filtered and depth-sorted by `discoverProjects`), plus</span>
<a id="L378"></a><span class="ln"> 378</span>  <span class="hljs-comment">/// the solution when one exists, with the session&#39;s loaded project marked</span>
<a id="L379"></a><span class="ln"> 379</span>  <span class="hljs-comment">/// selected. Pure over its inputs so the selection rule is testable.</span>
<a id="L380"></a><span class="ln"> 380</span>  <span class="hljs-comment">///</span>
<a id="L381"></a><span class="ln"> 381</span>  <span class="hljs-comment">/// Returns `(value, displayText, isSelected)`. An empty list means &quot;nothing to</span>
<a id="L382"></a><span class="ln"> 382</span>  <span class="hljs-comment">/// choose between&quot; and the card renders no picker at all.</span>
<a id="L383"></a><span class="ln"> 383</span>  <span class="hljs-keyword">let</span> projectChoices
<a id="L384"></a><span class="ln"> 384</span>    (discovered<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardTypes</span>.<span class="hljs-title">DiscoveredProjects</span>)
<a id="L385"></a><span class="ln"> 385</span>    (loaded<span class="hljs-symbol">:</span> string list)
<a id="L386"></a><span class="ln"> 386</span>    <span class="hljs-symbol">:</span> (string <span class="hljs-symbol">*</span> string <span class="hljs-symbol">*</span> bool) list <span class="hljs-symbol">=</span>
<a id="L387"></a><span class="ln"> 387</span>    <span class="hljs-keyword">let</span> loadedNames <span class="hljs-symbol">=</span>
<a id="L388"></a><span class="ln"> 388</span>      loaded
<a id="L389"></a><span class="ln"> 389</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span>(p).<span class="hljs-title">ToLowerInvariant</span>())
<a id="L390"></a><span class="ln"> 390</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofList
<a id="L391"></a><span class="ln"> 391</span>    <span class="hljs-keyword">let</span> isLoaded (relative<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> loadedNames.<span class="hljs-title">Contains</span>(<span class="hljs-title">IO</span>.<span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span>(relative).<span class="hljs-title">ToLowerInvariant</span>())
<a id="L392"></a><span class="ln"> 392</span>    <span class="hljs-keyword">let</span> solutions <span class="hljs-symbol">=</span> discovered.<span class="hljs-title">Solutions</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s, sprintf <span class="hljs-string">&quot;%s (whole solution)&quot;</span> s)
<a id="L393"></a><span class="ln"> 393</span>    <span class="hljs-keyword">let</span> projects <span class="hljs-symbol">=</span> discovered.<span class="hljs-title">Projects</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> p, p)
<a id="L394"></a><span class="ln"> 394</span>    <span class="hljs-keyword">let</span> all <span class="hljs-symbol">=</span> solutions <span class="hljs-symbol">@</span> projects
<a id="L395"></a><span class="ln"> 395</span>    <span class="hljs-comment">// EXACTLY ONE option may carry `selected`: a session that loaded a project and</span>
<a id="L396"></a><span class="ln"> 396</span>    <span class="hljs-comment">// its project references marks several as &quot;loaded&quot;, and a single-select then</span>
<a id="L397"></a><span class="ln"> 397</span>    <span class="hljs-comment">// shows whichever the browser picked last — the wrong one. The first match wins.</span>
<a id="L398"></a><span class="ln"> 398</span>    <span class="hljs-keyword">let</span> selectedValue <span class="hljs-symbol">=</span> all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map fst <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind isLoaded
<a id="L399"></a><span class="ln"> 399</span>    <span class="hljs-keyword">let</span> choices <span class="hljs-symbol">=</span>
<a id="L400"></a><span class="ln"> 400</span>      all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (value, label) <span class="hljs-symbol">-&gt;</span> value, label, (<span class="hljs-title">Some</span> value <span class="hljs-symbol">=</span> selectedValue))
<a id="L401"></a><span class="ln"> 401</span>    <span class="hljs-keyword">match</span> choices <span class="hljs-keyword">with</span>
<a id="L402"></a><span class="ln"> 402</span>    <span class="hljs-comment">// One choice that is already loaded is not a choice — don&#39;t clutter the card.</span>
<a id="L403"></a><span class="ln"> 403</span>    <span class="hljs-symbol">|</span> [ (_, _, <span class="hljs-literal">true</span>) ] <span class="hljs-symbol">-&gt;</span> []
<a id="L404"></a><span class="ln"> 404</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> choices
<a id="L405"></a><span class="ln"> 405</span>  
<a id="L406"></a><span class="ln"> 406</span>  <span class="hljs-comment">/// `projectChoices` against the live filesystem, for a session card.</span>
<a id="L407"></a><span class="ln"> 407</span>  <span class="hljs-keyword">let</span> renderProjectChoices (workingDir<span class="hljs-symbol">:</span> string) (roles<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ProjectLoading</span>.<span class="hljs-title">ClassifiedProject</span> list) <span class="hljs-symbol">=</span>
<a id="L408"></a><span class="ln"> 408</span>    projectChoices (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardTypes</span>.discoverProjects workingDir) (roles <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> r <span class="hljs-symbol">-&gt;</span> r.<span class="hljs-title">Path</span>))
<a id="L409"></a><span class="ln"> 409</span>  
<a id="L410"></a><span class="ln"> 410</span>  <span class="hljs-comment">/// The New Session working-directory placeholder, in the convention of the</span>
<a id="L411"></a><span class="ln"> 411</span>  <span class="hljs-comment">/// platform this daemon is actually running on. roast-9 #6: the main picker</span>
<a id="L412"></a><span class="ln"> 412</span>  <span class="hljs-comment">/// card showed `C:\path\to\project` while the sidebar form showed</span>
<a id="L413"></a><span class="ln"> 413</span>  <span class="hljs-comment">/// `/path/to/project` — same page, same machine, two conventions.</span>
<a id="L414"></a><span class="ln"> 414</span>  <span class="hljs-keyword">let</span> workingDirPlaceholderFor (isWindows<span class="hljs-symbol">:</span> bool) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L415"></a><span class="ln"> 415</span>    <span class="hljs-keyword">match</span> isWindows <span class="hljs-keyword">with</span>
<a id="L416"></a><span class="ln"> 416</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">@&quot;C:\path\to\project&quot;</span>
<a id="L417"></a><span class="ln"> 417</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;/path/to/project&quot;</span>
<a id="L418"></a><span class="ln"> 418</span>  
<a id="L419"></a><span class="ln"> 419</span>  <span class="hljs-keyword">let</span> workingDirPlaceholder <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> workingDirPlaceholderFor (<span class="hljs-title">OperatingSystem</span>.<span class="hljs-title">IsWindows</span>())
<a id="L420"></a><span class="ln"> 420</span>  
<a id="L421"></a><span class="ln"> 421</span>  <span class="hljs-comment">/// True when a discovered/resolved path is a solution file, not a project.</span>
<a id="L422"></a><span class="ln"> 422</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> isSolutionPath (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> bool <span class="hljs-symbol">=</span>
<a id="L423"></a><span class="ln"> 423</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetExtension</span>(path).<span class="hljs-title">ToLowerInvariant</span>() <span class="hljs-keyword">with</span>
<a id="L424"></a><span class="ln"> 424</span>    <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;.sln&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;.slnx&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L425"></a><span class="ln"> 425</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L426"></a><span class="ln"> 426</span>  
<a id="L427"></a><span class="ln"> 427</span>  <span class="hljs-comment">/// What the New Session form&#39;s preview says Create will actually do —</span>
<a id="L428"></a><span class="ln"> 428</span>  <span class="hljs-comment">/// computed from the SAME resolution `resolveSessionProjects` uses, not the</span>
<a id="L429"></a><span class="ln"> 429</span>  <span class="hljs-comment">/// raw recursive directory scan. roast-9 #2: Discover rendered every</span>
<a id="L430"></a><span class="ln"> 430</span>  <span class="hljs-comment">/// `.fsproj`/`.sln` under the directory (30+ files) and claimed &quot;Will load</span>
<a id="L431"></a><span class="ln"> 431</span>  <span class="hljs-comment">/// all projects&quot;, while Create resolved through `resolveSessionProjects`,</span>
<a id="L432"></a><span class="ln"> 432</span>  <span class="hljs-comment">/// which prefers the first solution and discards every standalone project —</span>
<a id="L433"></a><span class="ln"> 433</span>  <span class="hljs-comment">/// loading exactly one file. The preview must never claim something the</span>
<a id="L434"></a><span class="ln"> 434</span>  <span class="hljs-comment">/// commit path won&#39;t do.</span>
<a id="L435"></a><span class="ln"> 435</span>  <span class="hljs-keyword">let</span> describeSessionLoadPlan
<a id="L436"></a><span class="ln"> 436</span>    (discovered<span class="hljs-symbol">:</span> <span class="hljs-title">DiscoveredProjects</span>)
<a id="L437"></a><span class="ln"> 437</span>    (resolved<span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string list, <span class="hljs-title">SageFsError</span><span class="hljs-symbol">&gt;</span>)
<a id="L438"></a><span class="ln"> 438</span>    <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L439"></a><span class="ln"> 439</span>    <span class="hljs-keyword">match</span> resolved <span class="hljs-keyword">with</span>
<a id="L440"></a><span class="ln"> 440</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> err <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">SageFsError</span>.describe err
<a id="L441"></a><span class="ln"> 441</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;No projects found. Enter paths manually or check the directory.&quot;</span>
<a id="L442"></a><span class="ln"> 442</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> [ path ] <span class="hljs-keyword">when</span> isSolutionPath path <span class="hljs-symbol">-&gt;</span>
<a id="L443"></a><span class="ln"> 443</span>      <span class="hljs-keyword">let</span> name <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span> path
<a id="L444"></a><span class="ln"> 444</span>      <span class="hljs-keyword">match</span> discovered.<span class="hljs-title">Projects</span>.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L445"></a><span class="ln"> 445</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;Will load %s (the whole solution). Click &#39;Create&#39; to proceed.&quot;</span> name
<a id="L446"></a><span class="ln"> 446</span>      <span class="hljs-symbol">|</span> n <span class="hljs-symbol">-&gt;</span>
<a id="L447"></a><span class="ln"> 447</span>        sprintf
<a id="L448"></a><span class="ln"> 448</span>          <span class="hljs-string">&quot;Will load %s (the whole solution — %d project%s found %s part of it). Click &#39;Create&#39; to proceed.&quot;</span>
<a id="L449"></a><span class="ln"> 449</span>          name n (<span class="hljs-keyword">if</span> n <span class="hljs-symbol">=</span> <span class="hljs-number">1</span> <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;s&quot;</span>) (<span class="hljs-keyword">if</span> n <span class="hljs-symbol">=</span> <span class="hljs-number">1</span> <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;is&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;are&quot;</span>)
<a id="L450"></a><span class="ln"> 450</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> paths <span class="hljs-symbol">-&gt;</span>
<a id="L451"></a><span class="ln"> 451</span>      <span class="hljs-keyword">let</span> names <span class="hljs-symbol">=</span> paths <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileNameWithoutExtension</span>
<a id="L452"></a><span class="ln"> 452</span>      sprintf
<a id="L453"></a><span class="ln"> 453</span>        <span class="hljs-string">&quot;Will load %d project%s: %s. Click &#39;Create&#39; to proceed.&quot;</span>
<a id="L454"></a><span class="ln"> 454</span>        paths.<span class="hljs-title">Length</span> (<span class="hljs-keyword">if</span> paths.<span class="hljs-title">Length</span> <span class="hljs-symbol">=</span> <span class="hljs-number">1</span> <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;s&quot;</span>) (<span class="hljs-title">String</span>.<span class="hljs-title">Join</span>(<span class="hljs-string">&quot;, &quot;</span>, names))
<a id="L455"></a><span class="ln"> 455</span>  
<a id="L456"></a><span class="ln"> 456</span>  <span class="hljs-comment">/// Add or remove `path` from the comma-separated manual-projects field.</span>
<a id="L457"></a><span class="ln"> 457</span>  <span class="hljs-comment">/// Pure toggle: clicking a Discover result once selects it, clicking again</span>
<a id="L458"></a><span class="ln"> 458</span>  <span class="hljs-comment">/// deselects it — the user never has to read a path off the screen and</span>
<a id="L459"></a><span class="ln"> 459</span>  <span class="hljs-comment">/// retype it (roast-9 #4). Whitespace-tolerant and de-duplicating so</span>
<a id="L460"></a><span class="ln"> 460</span>  <span class="hljs-comment">/// re-clicking, or an already-typed entry, behaves the same way.</span>
<a id="L461"></a><span class="ln"> 461</span>  <span class="hljs-keyword">let</span> toggleManualProject (current<span class="hljs-symbol">:</span> string) (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L462"></a><span class="ln"> 462</span>    <span class="hljs-keyword">let</span> existing <span class="hljs-symbol">=</span>
<a id="L463"></a><span class="ln"> 463</span>      current.<span class="hljs-title">Split</span>(&#39;,&#39;)
<a id="L464"></a><span class="ln"> 464</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Trim</span>())
<a id="L465"></a><span class="ln"> 465</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span>)
<a id="L466"></a><span class="ln"> 466</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList
<a id="L467"></a><span class="ln"> 467</span>    <span class="hljs-comment">// Ordinal, not OrdinalIgnoreCase: paths are case-sensitive on Linux/macOS,</span>
<a id="L468"></a><span class="ln"> 468</span>    <span class="hljs-comment">// and the value round-trips exactly as the server rendered it — folding</span>
<a id="L469"></a><span class="ln"> 469</span>    <span class="hljs-comment">// case here would wrongly merge two distinct files on a case-sensitive</span>
<a id="L470"></a><span class="ln"> 470</span>    <span class="hljs-comment">// filesystem.</span>
<a id="L471"></a><span class="ln"> 471</span>    <span class="hljs-keyword">let</span> isMatch (e<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> <span class="hljs-title">String</span>.<span class="hljs-title">Equals</span>(e, path, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>)
<a id="L472"></a><span class="ln"> 472</span>    <span class="hljs-keyword">match</span> existing <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists isMatch <span class="hljs-keyword">with</span>
<a id="L473"></a><span class="ln"> 473</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> existing <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (isMatch <span class="hljs-symbol">&gt;&gt;</span> <span class="hljs-keyword">not</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span>
<a id="L474"></a><span class="ln"> 474</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> existing <span class="hljs-symbol">@</span> [ path ] <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span>
<a id="L475"></a><span class="ln"> 475</span>  
<a id="L476"></a><span class="ln"> 476</span>  <span class="hljs-comment">/// The word on a button, in the markup. Words drawn by CSS `::before` could not be selected, searched, translated or read by a test,</span>
<a id="L477"></a><span class="ln"> 477</span>  <span class="hljs-comment">/// and a later rule gave the same button a second label.</span>
<a id="L478"></a><span class="ln"> 478</span>  <span class="hljs-keyword">let</span> buttonWord (word<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-btn-word&quot;</span> ] [ textEnc word ]
<a id="L479"></a><span class="ln"> 479</span>  
<a id="L480"></a><span class="ln"> 480</span>  <span class="hljs-comment">/// The three buttons on a session card that take a session down, least to most final.</span>
<a id="L481"></a><span class="ln"> 481</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L482"></a><span class="ln"> 482</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">TeardownButton</span> <span class="hljs-symbol">=</span>
<a id="L483"></a><span class="ln"> 483</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Stop</span>
<a id="L484"></a><span class="ln"> 484</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Close</span>
<a id="L485"></a><span class="ln"> 485</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Delete</span>
<a id="L486"></a><span class="ln"> 486</span>  
<a id="L487"></a><span class="ln"> 487</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">TeardownButton</span> <span class="hljs-symbol">=</span>
<a id="L488"></a><span class="ln"> 488</span>    <span class="hljs-comment">/// The word drawn on the button.</span>
<a id="L489"></a><span class="ln"> 489</span>    <span class="hljs-keyword">let</span> word (button<span class="hljs-symbol">:</span> <span class="hljs-title">TeardownButton</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L490"></a><span class="ln"> 490</span>      <span class="hljs-keyword">match</span> button <span class="hljs-keyword">with</span>
<a id="L491"></a><span class="ln"> 491</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TeardownButton</span>.<span class="hljs-title">Stop</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Stop&quot;</span>
<a id="L492"></a><span class="ln"> 492</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TeardownButton</span>.<span class="hljs-title">Close</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Close&quot;</span>
<a id="L493"></a><span class="ln"> 493</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TeardownButton</span>.<span class="hljs-title">Delete</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Delete&quot;</span>
<a id="L494"></a><span class="ln"> 494</span>  
<a id="L495"></a><span class="ln"> 495</span>    <span class="hljs-comment">/// The accessible name and the tooltip. It opens with the word on the button, because a screen-reader user says and hears</span>
<a id="L496"></a><span class="ln"> 496</span>    <span class="hljs-comment">/// the same word a sighted user reads: the names used to be &quot;Stop&quot;, &quot;Dispose&quot; and &quot;Purge&quot; over buttons that read Stop, Close</span>
<a id="L497"></a><span class="ln"> 497</span>    <span class="hljs-comment">/// and Delete.</span>
<a id="L498"></a><span class="ln"> 498</span>    <span class="hljs-keyword">let</span> name (button<span class="hljs-symbol">:</span> <span class="hljs-title">TeardownButton</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L499"></a><span class="ln"> 499</span>      <span class="hljs-keyword">match</span> button <span class="hljs-keyword">with</span>
<a id="L500"></a><span class="ln"> 500</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TeardownButton</span>.<span class="hljs-title">Stop</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Stop — unload the session and keep its saved state, so it can be resumed&quot;</span>
<a id="L501"></a><span class="ln"> 501</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TeardownButton</span>.<span class="hljs-title">Close</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Close — end the session; no separate saved state remains, and Delete removes the manifest entry&quot;</span>
<a id="L502"></a><span class="ln"> 502</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">TeardownButton</span>.<span class="hljs-title">Delete</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Delete — end the session and remove its saved binaries and manifest entry; this cannot be undone, so it asks first&quot;</span>
<a id="L503"></a><span class="ln"> 503</span>  
<a id="L504"></a><span class="ln"> 504</span>  <span class="hljs-comment">/// Small color-coded auto-open state icon for a session card.</span>
<a id="L505"></a><span class="ln"> 505</span>  <span class="hljs-comment">/// Green = auto-open ON (namespaces/modules will be opened during warmup),</span>
<a id="L506"></a><span class="ln"> 506</span>  <span class="hljs-comment">/// dim/red = OFF (skipped). The tooltip spells out the state and action;</span>
<a id="L507"></a><span class="ln"> 507</span>  <span class="hljs-comment">/// clicking toggles the per-directory config.</span>
<a id="L508"></a><span class="ln"> 508</span>  <span class="hljs-keyword">let</span> renderAutoOpenToggleIcon (enabled<span class="hljs-symbol">:</span> bool) <span class="hljs-symbol">=</span>
<a id="L509"></a><span class="ln"> 509</span>    <span class="hljs-keyword">let</span> endpoint, glyph, tooltip <span class="hljs-symbol">=</span>
<a id="L510"></a><span class="ln"> 510</span>      <span class="hljs-keyword">match</span> enabled <span class="hljs-keyword">with</span>
<a id="L511"></a><span class="ln"> 511</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L512"></a><span class="ln"> 512</span>        <span class="hljs-string">&quot;/dashboard/config/disable-auto-open&quot;</span>,
<a id="L513"></a><span class="ln"> 513</span>        <span class="hljs-string">&quot;◎&quot;</span>,
<a id="L514"></a><span class="ln"> 514</span>        <span class="hljs-string">&quot;Warmup auto-open is ON — namespaces/modules in this project are opened automatically during warmup. Click to disable (writes .SageFs/config.fsx with AutoOpenNamespaces = false).&quot;</span>
<a id="L515"></a><span class="ln"> 515</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L516"></a><span class="ln"> 516</span>        <span class="hljs-string">&quot;/dashboard/config/enable-auto-open&quot;</span>,
<a id="L517"></a><span class="ln"> 517</span>        <span class="hljs-string">&quot;◌&quot;</span>,
<a id="L518"></a><span class="ln"> 518</span>        <span class="hljs-string">&quot;Warmup auto-open is OFF — namespaces/modules are NOT opened automatically during warmup. Click to enable (rewrites .SageFs/config.fsx back to AutoOpenNamespaces = true).&quot;</span>
<a id="L519"></a><span class="ln"> 519</span>    <span class="hljs-title">Elem</span>.button
<a id="L520"></a><span class="ln"> 520</span>      [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-btn session-btn-autoopen&quot;</span>
<a id="L521"></a><span class="ln"> 521</span>        <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span>(<span class="hljs-title">UserText</span>.ofString tooltip)
<a id="L522"></a><span class="ln"> 522</span>        <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;title&quot;</span> (<span class="hljs-title">UserText</span>.ofString tooltip)
<a id="L523"></a><span class="ln"> 523</span>        <span class="hljs-title">Sink</span>.onClick (<span class="hljs-title">Sink</span>.post endpoint) ]
<a id="L524"></a><span class="ln"> 524</span>      [ textEnc glyph ]
<a id="L525"></a><span class="ln"> 525</span>  
<a id="L526"></a><span class="ln"> 526</span>  <span class="hljs-comment">/// Context-aware warmup auto-open toggle (full-width variant).</span>
<a id="L527"></a><span class="ln"> 527</span>  <span class="hljs-comment">/// Kept for potential use in panels where a labeled button fits better than</span>
<a id="L528"></a><span class="ln"> 528</span>  <span class="hljs-comment">/// the compact card icon (renderAutoOpenToggleIcon).</span>
<a id="L529"></a><span class="ln"> 529</span>  <span class="hljs-keyword">let</span> renderAutoOpenToggleButton (enabled<span class="hljs-symbol">:</span> bool) (style<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L530"></a><span class="ln"> 530</span>    <span class="hljs-keyword">let</span> endpoint, label <span class="hljs-symbol">=</span>
<a id="L531"></a><span class="ln"> 531</span>      <span class="hljs-keyword">match</span> enabled <span class="hljs-keyword">with</span>
<a id="L532"></a><span class="ln"> 532</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L533"></a><span class="ln"> 533</span>        <span class="hljs-string">&quot;/dashboard/config/disable-auto-open&quot;</span>,
<a id="L534"></a><span class="ln"> 534</span>        <span class="hljs-title">Elem</span>.span [] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;✓ Auto-Open On — click to disable&quot;</span> ]
<a id="L535"></a><span class="ln"> 535</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L536"></a><span class="ln"> 536</span>        <span class="hljs-string">&quot;/dashboard/config/enable-auto-open&quot;</span>,
<a id="L537"></a><span class="ln"> 537</span>        <span class="hljs-title">Elem</span>.span [] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;✗ Auto-Open Off — click to enable&quot;</span> ]
<a id="L538"></a><span class="ln"> 538</span>    <span class="hljs-title">Elem</span>.button
<a id="L539"></a><span class="ln"> 539</span>      [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-btn&quot;</span>
<a id="L540"></a><span class="ln"> 540</span>        <span class="hljs-title">Attr</span>.style style
<a id="L541"></a><span class="ln"> 541</span>        <span class="hljs-title">Ds</span>.indicator <span class="hljs-title">Signals</span>.<span class="hljs-title">ConfigLoading</span>
<a id="L542"></a><span class="ln"> 542</span>        <span class="hljs-title">Ds</span>.attr&#39; (<span class="hljs-string">&quot;disabled&quot;</span>, <span class="hljs-string">&quot;$configLoading&quot;</span>)
<a id="L543"></a><span class="ln"> 543</span>        <span class="hljs-title">Sink</span>.onClick (<span class="hljs-title">Sink</span>.post endpoint) ]
<a id="L544"></a><span class="ln"> 544</span>      [ <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Ds</span>.show <span class="hljs-string">&quot;$configLoading&quot;</span> ] [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span>) ]
<a id="L545"></a><span class="ln"> 545</span>        <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Ds</span>.show <span class="hljs-string">&quot;!$configLoading&quot;</span> ] [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Settings</span>) ]
<a id="L546"></a><span class="ln"> 546</span>        label ]
<a id="L547"></a><span class="ln"> 547</span>  
<a id="L548"></a><span class="ln"> 548</span>  <span class="hljs-comment">/// Render the one TRUE, user-meaningful usability verdict for the viewed</span>
<a id="L549"></a><span class="ln"> 549</span>  <span class="hljs-comment">/// session (`SessionHealth.classify`) — distinct from the process-liveness</span>
<a id="L550"></a><span class="ln"> 550</span>  <span class="hljs-comment">/// bar above it, and distinct from the per-session card badge in the</span>
<a id="L551"></a><span class="ln"> 551</span>  <span class="hljs-comment">/// sidebar (same verdict, different surface). Quiet by design for</span>
<a id="L552"></a><span class="ln"> 552</span>  <span class="hljs-comment">/// A compact verdict: the full reason is in the tooltip/accessible name, not a wall of text in the</span>
<a id="L553"></a><span class="ln"> 553</span>  <span class="hljs-comment">/// card. `describeForAgent`&#39;s own wording stays the one source, so the dashboard and `get_fsi_status`</span>
<a id="L554"></a><span class="ln"> 554</span>  <span class="hljs-comment">/// can never disagree. Starting/Healthy stay quiet — the common case says nothing.</span>
<a id="L555"></a><span class="ln"> 555</span>  <span class="hljs-keyword">let</span> renderSessionHealthLine (health<span class="hljs-symbol">:</span> <span class="hljs-title">SessionHealth</span>) <span class="hljs-symbol">=</span>
<a id="L556"></a><span class="ln"> 556</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">SessionHealth</span>.describeForAgent health <span class="hljs-keyword">with</span>
<a id="L557"></a><span class="ln"> 557</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">SessionHealthLine</span> ] []
<a id="L558"></a><span class="ln"> 558</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> line <span class="hljs-symbol">-&gt;</span>
<a id="L559"></a><span class="ln"> 559</span>      <span class="hljs-keyword">let</span> color <span class="hljs-symbol">=</span>
<a id="L560"></a><span class="ln"> 560</span>        <span class="hljs-keyword">match</span> health <span class="hljs-keyword">with</span>
<a id="L561"></a><span class="ln"> 561</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionHealth</span>.<span class="hljs-title">Failed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-red)&quot;</span>
<a id="L562"></a><span class="ln"> 562</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-yellow)&quot;</span>
<a id="L563"></a><span class="ln"> 563</span>      <span class="hljs-keyword">let</span> word <span class="hljs-symbol">=</span>
<a id="L564"></a><span class="ln"> 564</span>        <span class="hljs-keyword">match</span> health <span class="hljs-keyword">with</span>
<a id="L565"></a><span class="ln"> 565</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionHealth</span>.<span class="hljs-title">Failed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Failed&quot;</span>
<a id="L566"></a><span class="ln"> 566</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionHealth</span>.<span class="hljs-title">Degraded</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Degraded&quot;</span>
<a id="L567"></a><span class="ln"> 567</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionHealth</span>.<span class="hljs-title">Recovering</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Recovering&quot;</span>
<a id="L568"></a><span class="ln"> 568</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionHealth</span>.<span class="hljs-title">Starting</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Starting&quot;</span>
<a id="L569"></a><span class="ln"> 569</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionHealth</span>.<span class="hljs-title">Healthy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Healthy&quot;</span>
<a id="L570"></a><span class="ln"> 570</span>      <span class="hljs-title">Elem</span>.div
<a id="L571"></a><span class="ln"> 571</span>        [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">SessionHealthLine</span>
<a id="L572"></a><span class="ln"> 572</span>          <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-health-line meta&quot;</span>
<a id="L573"></a><span class="ln"> 573</span>          <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;color: %s; padding: 2px 12px; pointer-events: none;&quot;</span> color)
<a id="L574"></a><span class="ln"> 574</span>          <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;role&quot;</span> <span class="hljs-string">&quot;status&quot;</span>
<a id="L575"></a><span class="ln"> 575</span>          <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;title&quot;</span> (<span class="hljs-title">UserText</span>.ofString line)
<a id="L576"></a><span class="ln"> 576</span>          <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span> (<span class="hljs-title">UserText</span>.ofString line) ]
<a id="L577"></a><span class="ln"> 577</span>        [ textEnc word ]
<a id="L578"></a><span class="ln"> 578</span>  
<a id="L579"></a><span class="ln"> 579</span>  <span class="hljs-comment">/// How long ago something happened is the browser&#39;s to count, not the server&#39;s.</span>
<a id="L580"></a><span class="ln"> 580</span>  <span class="hljs-comment">///</span>
<a id="L581"></a><span class="ln"> 581</span>  <span class="hljs-comment">/// The stream sends a push only when the full-shell HTML differs from the last one it sent. A label the</span>
<a id="L582"></a><span class="ln"> 582</span>  <span class="hljs-comment">/// server worked out (&quot;up 5m&quot;, &quot;last: 3m ago&quot;) is different HTML a minute later for the very same state, so</span>
<a id="L583"></a><span class="ln"> 583</span>  <span class="hljs-comment">/// an event that changed nothing a person can see still morphed the whole `#main`. Here the server renders</span>
<a id="L584"></a><span class="ln"> 584</span>  <span class="hljs-comment">/// a constant moment (`Since`) and a `Ds.text` expression that turns it into words against the browser&#39;s</span>
<a id="L585"></a><span class="ln"> 585</span>  <span class="hljs-comment">/// own `Date.now()`, so the HTML is a function of real state and the label still ticks.</span>
<a id="L586"></a><span class="ln"> 586</span>  <span class="hljs-comment">///</span>
<a id="L587"></a><span class="ln"> 587</span>  <span class="hljs-comment">/// The labels are the ones the server used to print: `DaemonHealth.formatUptime` for the daemon</span>
<a id="L588"></a><span class="ln"> 588</span>  <span class="hljs-comment">/// (&quot;2h 5m&quot;), and the sidebar&#39;s &quot;just now&quot;, &quot;5m&quot;, &quot;2h&quot;, &quot;3d&quot; for sessions.</span>
<a id="L589"></a><span class="ln"> 589</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">ElapsedClock</span> <span class="hljs-symbol">=</span>
<a id="L590"></a><span class="ln"> 590</span>    <span class="hljs-comment">/// The browser&#39;s own &quot;now&quot; in epoch milliseconds, 0 until the first tick. A label reads 0 as &quot;not yet</span>
<a id="L591"></a><span class="ln"> 591</span>    <span class="hljs-comment">/// counted&quot; and shows nothing, instead of a wrong &quot;up 20000d&quot;.</span>
<a id="L592"></a><span class="ln"> 592</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">NowSignal</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;clockNow&quot;</span>
<a id="L593"></a><span class="ln"> 593</span>  
<a id="L594"></a><span class="ln"> 594</span>    <span class="hljs-comment">/// The signal and the tick that advances it. Goes out in the page shell, never inside `#main`: a morph</span>
<a id="L595"></a><span class="ln"> 595</span>    <span class="hljs-comment">/// of `#main` must not be able to reset the clock. Minute labels need no finer tick than the heartbeat.</span>
<a id="L596"></a><span class="ln"> 596</span>    <span class="hljs-keyword">let</span> attributes <span class="hljs-symbol">:</span> <span class="hljs-title">XmlAttribute</span> list <span class="hljs-symbol">=</span>
<a id="L597"></a><span class="ln"> 597</span>      [ <span class="hljs-title">Ds</span>.signal (<span class="hljs-title">NowSignal</span>, <span class="hljs-number">0L</span>)
<a id="L598"></a><span class="ln"> 598</span>        <span class="hljs-title">Ds</span>.onInterval (sprintf <span class="hljs-string">&quot;$%s = Date.now()&quot;</span> <span class="hljs-title">NowSignal</span>, int <span class="hljs-title">Timeouts</span>.dashboardHeartbeat.<span class="hljs-title">TotalMilliseconds</span>, <span class="hljs-literal">true</span>) ]
<a id="L599"></a><span class="ln"> 599</span>  
<a id="L600"></a><span class="ln"> 600</span>    <span class="hljs-comment">/// Whole seconds from `epochMs` to the browser&#39;s now, never below 0 (a browser clock behind the server&#39;s).</span>
<a id="L601"></a><span class="ln"> 601</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> elapsedSeconds (epochMs<span class="hljs-symbol">:</span> int64) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L602"></a><span class="ln"> 602</span>      sprintf <span class="hljs-string">&quot;Math.max(0, ($%s - %d) / 1000)&quot;</span> <span class="hljs-title">NowSignal</span> epochMs
<a id="L603"></a><span class="ln"> 603</span>  
<a id="L604"></a><span class="ln"> 604</span>    <span class="hljs-comment">/// `expr` over elapsed seconds, or nothing until the clock has ticked.</span>
<a id="L605"></a><span class="ln"> 605</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> whenCounted (labelOfSeconds<span class="hljs-symbol">:</span> string) (epochMs<span class="hljs-symbol">:</span> int64) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L606"></a><span class="ln"> 606</span>      sprintf <span class="hljs-string">&quot;$%s ? (%s)(%s) : &#39;&#39;&quot;</span> <span class="hljs-title">NowSignal</span> labelOfSeconds (elapsedSeconds epochMs)
<a id="L607"></a><span class="ln"> 607</span>  
<a id="L608"></a><span class="ln"> 608</span>    <span class="hljs-comment">/// The daemon&#39;s &quot;2d 3h&quot; / &quot;2h 5m&quot; / &quot;5m&quot; (`DaemonHealth.formatUptime`).</span>
<a id="L609"></a><span class="ln"> 609</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> uptimeLabel <span class="hljs-symbol">=</span>
<a id="L610"></a><span class="ln"> 610</span>      <span class="hljs-string">&quot;s =&gt; s &gt;= 86400 ? Math.floor(s / 86400) + &#39;d &#39; + Math.floor(s % 86400 / 3600) + &#39;h&#39; : s &gt;= 3600 ? Math.floor(s / 3600) + &#39;h &#39; + Math.floor(s % 3600 / 60) + &#39;m&#39; : Math.floor(s / 60) + &#39;m&#39;&quot;</span>
<a id="L611"></a><span class="ln"> 611</span>  
<a id="L612"></a><span class="ln"> 612</span>    <span class="hljs-comment">/// The sidebar&#39;s &quot;just now&quot; / &quot;5m&quot; / &quot;2h&quot; / &quot;3d&quot;.</span>
<a id="L613"></a><span class="ln"> 613</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> spanLabel <span class="hljs-symbol">=</span>
<a id="L614"></a><span class="ln"> 614</span>      <span class="hljs-string">&quot;s =&gt; s &lt; 60 ? &#39;just now&#39; : s &lt; 3600 ? Math.floor(s / 60) + &#39;m&#39; : s &lt; 86400 ? Math.floor(s / 3600) + &#39;h&#39; : Math.floor(s / 86400) + &#39;d&#39;&quot;</span>
<a id="L615"></a><span class="ln"> 615</span>  
<a id="L616"></a><span class="ln"> 616</span>    <span class="hljs-comment">/// &quot;just now&quot;, or the span followed by &quot;ago&quot;.</span>
<a id="L617"></a><span class="ln"> 617</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> agoLabel <span class="hljs-symbol">=</span>
<a id="L618"></a><span class="ln"> 618</span>      sprintf <span class="hljs-string">&quot;s =&gt; (l =&gt; l === &#39;just now&#39; ? l : l + &#39; ago&#39;)((%s)(s))&quot;</span> spanLabel
<a id="L619"></a><span class="ln"> 619</span>  
<a id="L620"></a><span class="ln"> 620</span>    <span class="hljs-comment">/// The expression whose value is the daemon uptime text, from the moment the daemon started.</span>
<a id="L621"></a><span class="ln"> 621</span>    <span class="hljs-keyword">let</span> uptimeExpr (startedAtMs<span class="hljs-symbol">:</span> int64) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> whenCounted uptimeLabel startedAtMs
<a id="L622"></a><span class="ln"> 622</span>  
<a id="L623"></a><span class="ln"> 623</span>    <span class="hljs-comment">/// The expression whose value is a session&#39;s age text (&quot;5m&quot;), from the moment it was created.</span>
<a id="L624"></a><span class="ln"> 624</span>    <span class="hljs-keyword">let</span> spanExpr (sinceMs<span class="hljs-symbol">:</span> int64) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> whenCounted spanLabel sinceMs
<a id="L625"></a><span class="ln"> 625</span>  
<a id="L626"></a><span class="ln"> 626</span>    <span class="hljs-comment">/// The expression whose value is &quot;3m ago&quot; / &quot;just now&quot;, from the moment something last happened.</span>
<a id="L627"></a><span class="ln"> 627</span>    <span class="hljs-keyword">let</span> agoExpr (sinceMs<span class="hljs-symbol">:</span> int64) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> whenCounted agoLabel sinceMs
<a id="L628"></a><span class="ln"> 628</span>  
<a id="L629"></a><span class="ln"> 629</span>    <span class="hljs-comment">/// An empty span the browser fills with `expr`&#39;s value. The server renders no text of its own in it.</span>
<a id="L630"></a><span class="ln"> 630</span>    <span class="hljs-keyword">let</span> span (expr<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L631"></a><span class="ln"> 631</span>      <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Ds</span>.text expr ] []
<a id="L632"></a><span class="ln"> 632</span>  
<a id="L633"></a><span class="ln"> 633</span>  <span class="hljs-comment">/// Render daemon health as an HTML panel — shows status, uptime, memory, sessions, and tests.</span>
<a id="L634"></a><span class="ln"> 634</span>  <span class="hljs-comment">///</span>
<a id="L635"></a><span class="ln"> 635</span>  <span class="hljs-comment">/// `readinessOf` holds what is known about the build a session runs (`Readiness.decide`), by session id, for the sessions</span>
<a id="L636"></a><span class="ln"> 636</span>  <span class="hljs-comment">/// the caller read it for. A Ready session in it reads as its readiness (&quot;Ready, running older code&quot;, with the caution</span>
<a id="L637"></a><span class="ln"> 637</span>  <span class="hljs-comment">/// glyph) instead of a plain &quot;Ready&quot; with a check mark beside a card that says the files are ahead of the build. A session</span>
<a id="L638"></a><span class="ln"> 638</span>  <span class="hljs-comment">/// not in it reads as the health snapshot says.</span>
<a id="L639"></a><span class="ln"> 639</span>  <span class="hljs-keyword">let</span> renderDaemonHealthWith (readinessOf<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">Readiness</span><span class="hljs-symbol">&gt;</span>) (view<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonHealthView</span>) <span class="hljs-symbol">=</span>
<a id="L640"></a><span class="ln"> 640</span>    <span class="hljs-keyword">let</span> emoji <span class="hljs-symbol">=</span>
<a id="L641"></a><span class="ln"> 641</span>      <span class="hljs-keyword">match</span> view.<span class="hljs-title">OverallHealth</span> <span class="hljs-keyword">with</span>
<a id="L642"></a><span class="ln"> 642</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">OverallHealth</span>.<span class="hljs-title">Healthy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Pass</span>
<a id="L643"></a><span class="ln"> 643</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">OverallHealth</span>.<span class="hljs-title">Degraded</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Warn</span>
<a id="L644"></a><span class="ln"> 644</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">OverallHealth</span>.<span class="hljs-title">Unhealthy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Fail</span>
<a id="L645"></a><span class="ln"> 645</span>    <span class="hljs-keyword">let</span> label <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">DaemonHealth</span>.healthLabel view.<span class="hljs-title">OverallHealth</span>
<a id="L646"></a><span class="ln"> 646</span>    <span class="hljs-comment">// A session the caller has a readiness for reads as that readiness, whatever the health snapshot says about it: the snapshot</span>
<a id="L647"></a><span class="ln"> 647</span>    <span class="hljs-comment">// is built from the Elm model, which lags the registry for a moment at every transition, and the header badge and the card</span>
<a id="L648"></a><span class="ln"> 648</span>    <span class="hljs-comment">// read the registry. One decision for the viewed session, so the bar cannot say Warming Up beside a header that says Ready.</span>
<a id="L649"></a><span class="ln"> 649</span>    <span class="hljs-keyword">let</span> readinessFor (s<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">SessionHealthSummary</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Readiness</span> option <span class="hljs-symbol">=</span> readinessOf <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind s.<span class="hljs-title">SessionId</span>
<a id="L650"></a><span class="ln"> 650</span>    <span class="hljs-keyword">let</span> glyphOf (s<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">SessionHealthSummary</span>) <span class="hljs-symbol">=</span>
<a id="L651"></a><span class="ln"> 651</span>      <span class="hljs-keyword">match</span> readinessFor s <span class="hljs-keyword">with</span>
<a id="L652"></a><span class="ln"> 652</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> readiness <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ToneStyle</span>.readinessGlyph readiness
<a id="L653"></a><span class="ln"> 653</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L654"></a><span class="ln"> 654</span>        <span class="hljs-keyword">match</span> s.<span class="hljs-title">Status</span> <span class="hljs-keyword">with</span>
<a id="L655"></a><span class="ln"> 655</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">SessionHealthStatus</span>.<span class="hljs-title">Ready</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Pass</span>
<a id="L656"></a><span class="ln"> 656</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">SessionHealthStatus</span>.<span class="hljs-title">Evaluating</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span>
<a id="L657"></a><span class="ln"> 657</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">SessionHealthStatus</span>.<span class="hljs-title">WarmingUp</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span>
<a id="L658"></a><span class="ln"> 658</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">SessionHealthStatus</span>.<span class="hljs-title">Faulted</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Fail</span>
<a id="L659"></a><span class="ln"> 659</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">SessionHealthStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Stopped</span>
<a id="L660"></a><span class="ln"> 660</span>    <span class="hljs-keyword">let</span> wordOf (s<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">SessionHealthSummary</span>) <span class="hljs-symbol">=</span>
<a id="L661"></a><span class="ln"> 661</span>      <span class="hljs-keyword">match</span> readinessFor s <span class="hljs-keyword">with</span>
<a id="L662"></a><span class="ln"> 662</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> readiness <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Readiness</span>.label readiness
<a id="L663"></a><span class="ln"> 663</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">DaemonHealth</span>.sessionStatusLabel s.<span class="hljs-title">Status</span>
<a id="L664"></a><span class="ln"> 664</span>    <span class="hljs-keyword">let</span> isNominal (s<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">SessionHealthSummary</span>) <span class="hljs-symbol">=</span>
<a id="L665"></a><span class="ln"> 665</span>      <span class="hljs-keyword">match</span> readinessFor s <span class="hljs-keyword">with</span>
<a id="L666"></a><span class="ln"> 666</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> readiness <span class="hljs-symbol">-&gt;</span>
<a id="L667"></a><span class="ln"> 667</span>        <span class="hljs-keyword">match</span> readiness <span class="hljs-keyword">with</span>
<a id="L668"></a><span class="ln"> 668</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Readiness</span>.<span class="hljs-title">ReadyCurrent</span>
<a id="L669"></a><span class="ln"> 669</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Readiness</span>.<span class="hljs-title">InState</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Ready</span>
<a id="L670"></a><span class="ln"> 670</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Readiness</span>.<span class="hljs-title">InState</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">WarmingUp</span>
<a id="L671"></a><span class="ln"> 671</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Readiness</span>.<span class="hljs-title">InState</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Evaluating</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L672"></a><span class="ln"> 672</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Readiness</span>.<span class="hljs-title">InState</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Faulted</span>
<a id="L673"></a><span class="ln"> 673</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Readiness</span>.<span class="hljs-title">InState</span> <span class="hljs-title">SessionState</span>.<span class="hljs-title">Uninitialized</span>
<a id="L674"></a><span class="ln"> 674</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Readiness</span>.<span class="hljs-title">ReadyOlderCode</span>
<a id="L675"></a><span class="ln"> 675</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Readiness</span>.<span class="hljs-title">ReadyRebuilding</span>
<a id="L676"></a><span class="ln"> 676</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Readiness</span>.<span class="hljs-title">ReadyReplBehindApp</span>
<a id="L677"></a><span class="ln"> 677</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Readiness</span>.<span class="hljs-title">ReadyUnchecked</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L678"></a><span class="ln"> 678</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L679"></a><span class="ln"> 679</span>        <span class="hljs-keyword">match</span> s.<span class="hljs-title">Status</span> <span class="hljs-keyword">with</span>
<a id="L680"></a><span class="ln"> 680</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">SessionHealthStatus</span>.<span class="hljs-title">Ready</span>
<a id="L681"></a><span class="ln"> 681</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">SessionHealthStatus</span>.<span class="hljs-title">Evaluating</span>
<a id="L682"></a><span class="ln"> 682</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">SessionHealthStatus</span>.<span class="hljs-title">WarmingUp</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L683"></a><span class="ln"> 683</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">SessionHealthStatus</span>.<span class="hljs-title">Faulted</span>
<a id="L684"></a><span class="ln"> 684</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">SessionHealthStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L685"></a><span class="ln"> 685</span>    <span class="hljs-keyword">let</span> sessionSummaryText (summaries<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">SessionHealthSummary</span> list) <span class="hljs-symbol">=</span>
<a id="L686"></a><span class="ln"> 686</span>      <span class="hljs-keyword">match</span> summaries <span class="hljs-keyword">with</span>
<a id="L687"></a><span class="ln"> 687</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L688"></a><span class="ln"> 688</span>      <span class="hljs-comment">// The session&#39;s own words, scoped by name, so the daemon&#39;s green above is never read as this session&#39;s.</span>
<a id="L689"></a><span class="ln"> 689</span>      <span class="hljs-symbol">|</span> [s] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (sprintf <span class="hljs-string">&quot;%s Session %s: %s&quot;</span> (glyphOf s) s.<span class="hljs-title">ProjectName</span> (wordOf s))
<a id="L690"></a><span class="ln"> 690</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-keyword">when</span> summaries.<span class="hljs-title">Length</span> <span class="hljs-symbol">&lt;=</span> <span class="hljs-number">3</span> <span class="hljs-symbol">-&gt;</span>
<a id="L691"></a><span class="ln"> 691</span>        <span class="hljs-comment">// A session that is not plainly ready says so in words, because a glyph alone is a colour alone.</span>
<a id="L692"></a><span class="ln"> 692</span>        <span class="hljs-keyword">let</span> caveat (s<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">SessionHealthSummary</span>) <span class="hljs-symbol">=</span>
<a id="L693"></a><span class="ln"> 693</span>          <span class="hljs-keyword">match</span> readinessFor s <span class="hljs-keyword">with</span>
<a id="L694"></a><span class="ln"> 694</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> readiness <span class="hljs-keyword">when</span> <span class="hljs-keyword">not</span> (isNominal s) <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot; (%s)&quot;</span> (<span class="hljs-title">Readiness</span>.label readiness)
<a id="L695"></a><span class="ln"> 695</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _
<a id="L696"></a><span class="ln"> 696</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L697"></a><span class="ln"> 697</span>        <span class="hljs-title">Some</span> (summaries
<a id="L698"></a><span class="ln"> 698</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s %s%s&quot;</span> (glyphOf s) s.<span class="hljs-title">ProjectName</span> (caveat s))
<a id="L699"></a><span class="ln"> 699</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot; &#183; &quot;</span>
<a id="L700"></a><span class="ln"> 700</span>          <span class="hljs-symbol">|&gt;</span> sprintf <span class="hljs-string">&quot;Sessions: %s&quot;</span>)
<a id="L701"></a><span class="ln"> 701</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L702"></a><span class="ln"> 702</span>        <span class="hljs-keyword">let</span> degraded <span class="hljs-symbol">=</span> summaries <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">not</span> <span class="hljs-symbol">&lt;&lt;</span> isNominal)
<a id="L703"></a><span class="ln"> 703</span>        <span class="hljs-keyword">match</span> degraded <span class="hljs-keyword">with</span>
<a id="L704"></a><span class="ln"> 704</span>        <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (sprintf <span class="hljs-string">&quot;%s %d sessions &#183; all ready&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Package</span>) summaries.<span class="hljs-title">Length</span>)
<a id="L705"></a><span class="ln"> 705</span>        <span class="hljs-symbol">|</span> problems <span class="hljs-symbol">-&gt;</span>
<a id="L706"></a><span class="ln"> 706</span>          <span class="hljs-keyword">let</span> names <span class="hljs-symbol">=</span> problems <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">ProjectName</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span>
<a id="L707"></a><span class="ln"> 707</span>          <span class="hljs-title">Some</span> (sprintf <span class="hljs-string">&quot;%s %d sessions &#183; %d degraded: %s&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Warn</span>) summaries.<span class="hljs-title">Length</span> problems.<span class="hljs-title">Length</span> names)
<a id="L708"></a><span class="ln"> 708</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">DaemonHealth</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span> ] [
<a id="L709"></a><span class="ln"> 709</span>      <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-weight: bold;&quot;</span> ] [
<a id="L710"></a><span class="ln"> 710</span>        <span class="hljs-comment">// Daemon facts only (version &#183; uptime &#183; memory), and the word says whose they are: &quot;Daemon healthy&quot; is the daemon&#39;s, and a</span>
<a id="L711"></a><span class="ln"> 711</span>        <span class="hljs-comment">// session&#39;s readiness is named as the session&#39;s in the list that follows. The word is there with no session too, so a</span>
<a id="L712"></a><span class="ln"> 712</span>        <span class="hljs-comment">// glyph is never the only signal.</span>
<a id="L713"></a><span class="ln"> 713</span>        <span class="hljs-comment">// Each fact is a unit that wraps whole, and the separator ends the fact it follows: at phone width a line then ends after a</span>
<a id="L714"></a><span class="ln"> 714</span>        <span class="hljs-comment">// &quot;&#183;&quot; and never starts with one, and the label is never parted from its number (&quot;&#183; daemon memory&quot; alone on a line).</span>
<a id="L715"></a><span class="ln"> 715</span>        <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;health-fact&quot;</span> ] [ textEnc (sprintf <span class="hljs-string">&quot;%s Daemon %s &#183;&quot;</span> emoji (label.<span class="hljs-title">ToLowerInvariant</span>())) ]
<a id="L716"></a><span class="ln"> 716</span>        textEnc <span class="hljs-string">&quot; &quot;</span>
<a id="L717"></a><span class="ln"> 717</span>        <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;health-fact&quot;</span> ] [ textEnc (sprintf <span class="hljs-string">&quot;SageFs %s &#183;&quot;</span> view.<span class="hljs-title">Version</span>) ]
<a id="L718"></a><span class="ln"> 718</span>        textEnc <span class="hljs-string">&quot; &quot;</span>
<a id="L719"></a><span class="ln"> 719</span>        <span class="hljs-comment">// The uptime ticks in the browser (ElapsedClock); the server renders only the moment it started.</span>
<a id="L720"></a><span class="ln"> 720</span>        <span class="hljs-keyword">match</span> view.<span class="hljs-title">StartedAt</span> <span class="hljs-keyword">with</span>
<a id="L721"></a><span class="ln"> 721</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Since</span>.<span class="hljs-title">At</span> startedAtMs <span class="hljs-symbol">-&gt;</span>
<a id="L722"></a><span class="ln"> 722</span>          <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;health-fact&quot;</span> ] [
<a id="L723"></a><span class="ln"> 723</span>            textEnc <span class="hljs-string">&quot;up &quot;</span>
<a id="L724"></a><span class="ln"> 724</span>            <span class="hljs-title">ElapsedClock</span>.span (<span class="hljs-title">ElapsedClock</span>.uptimeExpr startedAtMs)
<a id="L725"></a><span class="ln"> 725</span>            textEnc <span class="hljs-string">&quot; &#183;&quot;</span> ]
<a id="L726"></a><span class="ln"> 726</span>          textEnc <span class="hljs-string">&quot; &quot;</span>
<a id="L727"></a><span class="ln"> 727</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Since</span>.<span class="hljs-title">Unknown</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L728"></a><span class="ln"> 728</span>        <span class="hljs-comment">// The number is telemetry: it arrives as a signal patch on the heartbeat (TelemetrySignals), never in</span>
<a id="L729"></a><span class="ln"> 729</span>        <span class="hljs-comment">// the HTML, so a change of memory alone cannot make the page push.</span>
<a id="L730"></a><span class="ln"> 730</span>        <span class="hljs-title">Elem</span>.span
<a id="L731"></a><span class="ln"> 731</span>          [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;health-fact&quot;</span>
<a id="L732"></a><span class="ln"> 732</span>            <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;Memory the SageFs daemon process itself is using (refreshes every few seconds)&quot;</span>
<a id="L733"></a><span class="ln"> 733</span>            <span class="hljs-title">Ds</span>.text (<span class="hljs-title">TelemetrySignals</span>.textExpr <span class="hljs-title">TelemetrySignals</span>.<span class="hljs-title">DaemonMemoryMb</span> <span class="hljs-string">&quot;daemon memory &quot;</span>) ]
<a id="L734"></a><span class="ln"> 734</span>          []
<a id="L735"></a><span class="ln"> 735</span>      ]
<a id="L736"></a><span class="ln"> 736</span>      <span class="hljs-keyword">match</span> sessionSummaryText view.<span class="hljs-title">SessionSummaries</span> <span class="hljs-keyword">with</span>
<a id="L737"></a><span class="ln"> 737</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L738"></a><span class="ln"> 738</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> txt <span class="hljs-symbol">-&gt;</span>
<a id="L739"></a><span class="ln"> 739</span>        <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-health-list&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-left: 0.5rem;&quot;</span> ] [
<a id="L740"></a><span class="ln"> 740</span>          textEnc txt
<a id="L741"></a><span class="ln"> 741</span>        ]
<a id="L742"></a><span class="ln"> 742</span>      <span class="hljs-comment">// The daemon&#39;s own trouble, in words. Sessions can all be Ready while the</span>
<a id="L743"></a><span class="ln"> 743</span>      <span class="hljs-comment">// daemon eats the machine, and that used to show up nowhere at all.</span>
<a id="L744"></a><span class="ln"> 744</span>      <span class="hljs-keyword">for</span> anomaly <span class="hljs-keyword">in</span> view.<span class="hljs-title">Anomalies</span> <span class="hljs-keyword">do</span>
<a id="L745"></a><span class="ln"> 745</span>        <span class="hljs-title">Elem</span>.span
<a id="L746"></a><span class="ln"> 746</span>          [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;daemon-anomaly&quot;</span>
<a id="L747"></a><span class="ln"> 747</span>            <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-left: 0.5rem;&quot;</span>
<a id="L748"></a><span class="ln"> 748</span>            <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;A signal the daemon tracks about itself has moved away from its own normal&quot;</span> ]
<a id="L749"></a><span class="ln"> 749</span>          [ textEnc (sprintf <span class="hljs-string">&quot;%s %s&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Warn</span>) anomaly) ]
<a id="L750"></a><span class="ln"> 750</span>      <span class="hljs-comment">// A component the daemon depends on has failed (a file watcher that lost events under a root, say). Sessions can all be</span>
<a id="L751"></a><span class="ln"> 751</span>      <span class="hljs-comment">// Ready while this is true, so it is said here in words next to the label, and never left to a dot&#39;s colour.</span>
<a id="L752"></a><span class="ln"> 752</span>      <span class="hljs-keyword">for</span> failure <span class="hljs-keyword">in</span> view.<span class="hljs-title">ComponentFailures</span> <span class="hljs-keyword">do</span>
<a id="L753"></a><span class="ln"> 753</span>        <span class="hljs-title">Elem</span>.span
<a id="L754"></a><span class="ln"> 754</span>          [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;daemon-component-failure&quot;</span>
<a id="L755"></a><span class="ln"> 755</span>            <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-left: 0.5rem;&quot;</span>
<a id="L756"></a><span class="ln"> 756</span>            <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;title&quot;</span> (<span class="hljs-title">UserText</span>.ofString failure.<span class="hljs-title">Hint</span>)
<a id="L757"></a><span class="ln"> 757</span>            <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;A component the daemon depends on has failed&quot;</span> ]
<a id="L758"></a><span class="ln"> 758</span>          [ textEnc (sprintf <span class="hljs-string">&quot;%s %s: %s&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Warn</span>) failure.<span class="hljs-title">Component</span> failure.<span class="hljs-title">Reason</span>) ]
<a id="L759"></a><span class="ln"> 759</span>      <span class="hljs-comment">// Evidence captured (or not) for a worker_rss Broken verdict this run —</span>
<a id="L760"></a><span class="ln"> 760</span>      <span class="hljs-comment">// both incidents this exists for had nothing to look at afterward.</span>
<a id="L761"></a><span class="ln"> 761</span>      <span class="hljs-keyword">match</span> view.<span class="hljs-title">GcDumpNote</span> <span class="hljs-keyword">with</span>
<a id="L762"></a><span class="ln"> 762</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L763"></a><span class="ln"> 763</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> note <span class="hljs-symbol">-&gt;</span>
<a id="L764"></a><span class="ln"> 764</span>        <span class="hljs-title">Elem</span>.span
<a id="L765"></a><span class="ln"> 765</span>          [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;daemon-gcdump-note&quot;</span>
<a id="L766"></a><span class="ln"> 766</span>            <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-left: 0.5rem;&quot;</span>
<a id="L767"></a><span class="ln"> 767</span>            <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;What happened when the daemon tried to capture a heap dump for its own worker_rss alarm&quot;</span> ]
<a id="L768"></a><span class="ln"> 768</span>          [ textEnc (sprintf <span class="hljs-string">&quot;%s gcdump: %s&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">File</span>) note) ]
<a id="L769"></a><span class="ln"> 769</span>      <span class="hljs-comment">// Test counts removed from health row — they live in the Live Testing panel.</span>
<a id="L770"></a><span class="ln"> 770</span>      <span class="hljs-comment">// When live testing is inactive, no stale counts bleed into the health bar.</span>
<a id="L771"></a><span class="ln"> 771</span>    ]
<a id="L772"></a><span class="ln"> 772</span>  
<a id="L773"></a><span class="ln"> 773</span>  <span class="hljs-comment">/// The daemon health bar for a caller that has read no session&#39;s build.</span>
<a id="L774"></a><span class="ln"> 774</span>  <span class="hljs-keyword">let</span> renderDaemonHealth (view<span class="hljs-symbol">:</span> <span class="hljs-title">DaemonHealthView</span>) <span class="hljs-symbol">=</span> renderDaemonHealthWith <span class="hljs-title">Map</span>.empty view
<a id="L775"></a><span class="ln"> 775</span>  
<a id="L776"></a><span class="ln"> 776</span>  <span class="hljs-comment">/// Render failure narratives as a dashboard panel — shows recent test failures with context.</span>
<a id="L777"></a><span class="ln"> 777</span>  <span class="hljs-comment">/// Silent when there are no failures — absence of red is the signal.</span>
<a id="L778"></a><span class="ln"> 778</span>  <span class="hljs-keyword">let</span> renderFailureNarratives (view<span class="hljs-symbol">:</span> <span class="hljs-title">FailureNarrativesPanelView</span>) <span class="hljs-symbol">=</span>
<a id="L779"></a><span class="ln"> 779</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">FailureNarratives</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;failure-narratives-panel&quot;</span> ] [
<a id="L780"></a><span class="ln"> 780</span>      <span class="hljs-keyword">match</span> view.<span class="hljs-title">TotalFailureCount</span> <span class="hljs-keyword">with</span>
<a id="L781"></a><span class="ln"> 781</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L782"></a><span class="ln"> 782</span>      <span class="hljs-symbol">|</span> total <span class="hljs-symbol">-&gt;</span>
<a id="L783"></a><span class="ln"> 783</span>        <span class="hljs-keyword">let</span> badgeText <span class="hljs-symbol">=</span>
<a id="L784"></a><span class="ln"> 784</span>          <span class="hljs-keyword">match</span> view.<span class="hljs-title">SuppressedCount</span> <span class="hljs-keyword">with</span>
<a id="L785"></a><span class="ln"> 785</span>          <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-keyword">when</span> view.<span class="hljs-title">Entries</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">&lt;</span> total <span class="hljs-symbol">-&gt;</span>
<a id="L786"></a><span class="ln"> 786</span>            sprintf <span class="hljs-string">&quot;%d failure%s &#183; showing top %d&quot;</span> total (<span class="hljs-keyword">if</span> total <span class="hljs-symbol">=</span> <span class="hljs-number">1</span> <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;s&quot;</span>) view.<span class="hljs-title">Entries</span>.<span class="hljs-title">Length</span>
<a id="L787"></a><span class="ln"> 787</span>          <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span>
<a id="L788"></a><span class="ln"> 788</span>            sprintf <span class="hljs-string">&quot;%d failure%s&quot;</span> total (<span class="hljs-keyword">if</span> total <span class="hljs-symbol">=</span> <span class="hljs-number">1</span> <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;s&quot;</span>)
<a id="L789"></a><span class="ln"> 789</span>          <span class="hljs-symbol">|</span> suppressed <span class="hljs-keyword">when</span> view.<span class="hljs-title">Entries</span>.<span class="hljs-title">IsEmpty</span> <span class="hljs-symbol">-&gt;</span>
<a id="L790"></a><span class="ln"> 790</span>            sprintf <span class="hljs-string">&quot;%d failure%s &#183; %d have no baseline yet&quot;</span> total (<span class="hljs-keyword">if</span> total <span class="hljs-symbol">=</span> <span class="hljs-number">1</span> <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;s&quot;</span>) suppressed
<a id="L791"></a><span class="ln"> 791</span>          <span class="hljs-symbol">|</span> suppressed <span class="hljs-symbol">-&gt;</span>
<a id="L792"></a><span class="ln"> 792</span>            sprintf <span class="hljs-string">&quot;%d failure%s &#183; %d with context &#183; %d no baseline&quot;</span> total (<span class="hljs-keyword">if</span> total <span class="hljs-symbol">=</span> <span class="hljs-number">1</span> <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;s&quot;</span>) view.<span class="hljs-title">Entries</span>.<span class="hljs-title">Length</span> suppressed
<a id="L793"></a><span class="ln"> 793</span>        signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">FailureNarrativesOpen</span> [] [
<a id="L794"></a><span class="ln"> 794</span>          <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style disclosureSummaryStyle ] [
<a id="L795"></a><span class="ln"> 795</span>            <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;failure-count-badge&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-weight: bold; margin-right: 0.5rem;&quot;</span> ] [
<a id="L796"></a><span class="ln"> 796</span>              textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Fail</span>)
<a id="L797"></a><span class="ln"> 797</span>              textEnc badgeText
<a id="L798"></a><span class="ln"> 798</span>            ]
<a id="L799"></a><span class="ln"> 799</span>          ]
<a id="L800"></a><span class="ln"> 800</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.25rem;&quot;</span> ] [
<a id="L801"></a><span class="ln"> 801</span>            <span class="hljs-keyword">for</span> entry <span class="hljs-keyword">in</span> view.<span class="hljs-title">Entries</span> <span class="hljs-keyword">do</span>
<a id="L802"></a><span class="ln"> 802</span>              <span class="hljs-keyword">let</span> shortName <span class="hljs-symbol">=</span>
<a id="L803"></a><span class="ln"> 803</span>                <span class="hljs-keyword">let</span> parts <span class="hljs-symbol">=</span> entry.<span class="hljs-title">TestName</span>.<span class="hljs-title">Split</span>(&#39;.&#39;)
<a id="L804"></a><span class="ln"> 804</span>                <span class="hljs-keyword">if</span> parts.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">1</span> <span class="hljs-keyword">then</span> parts.[parts.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>] <span class="hljs-keyword">else</span> entry.<span class="hljs-title">TestName</span>
<a id="L805"></a><span class="ln"> 805</span>              <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;narrative-entry&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.25rem;&quot;</span> ] [
<a id="L806"></a><span class="ln"> 806</span>                <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;narrative-test-name&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-weight: bold;&quot;</span> ] [
<a id="L807"></a><span class="ln"> 807</span>                  textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Fail</span>)
<a id="L808"></a><span class="ln"> 808</span>                  textEnc shortName
<a id="L809"></a><span class="ln"> 809</span>                ]
<a id="L810"></a><span class="ln"> 810</span>                <span class="hljs-keyword">match</span> entry.<span class="hljs-title">TimeSinceLabel</span> <span class="hljs-keyword">with</span>
<a id="L811"></a><span class="ln"> 811</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> label <span class="hljs-symbol">-&gt;</span>
<a id="L812"></a><span class="ln"> 812</span>                  <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta narrative-timing&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-left: 0.5rem;&quot;</span> ] [
<a id="L813"></a><span class="ln"> 813</span>                    textEnc (sprintf <span class="hljs-string">&quot;was passing %s&quot;</span> label)
<a id="L814"></a><span class="ln"> 814</span>                  ]
<a id="L815"></a><span class="ln"> 815</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L816"></a><span class="ln"> 816</span>                <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;narrative-summary&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-left: 0.5rem;&quot;</span> ] [
<a id="L817"></a><span class="ln"> 817</span>                  textEnc entry.<span class="hljs-title">Summary</span>
<a id="L818"></a><span class="ln"> 818</span>                ]
<a id="L819"></a><span class="ln"> 819</span>                <span class="hljs-keyword">match</span> entry.<span class="hljs-title">CausalLabels</span> <span class="hljs-keyword">with</span>
<a id="L820"></a><span class="ln"> 820</span>                <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> ()
<a id="L821"></a><span class="ln"> 821</span>                <span class="hljs-symbol">|</span> labels <span class="hljs-symbol">-&gt;</span>
<a id="L822"></a><span class="ln"> 822</span>                  <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta narrative-causal&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-left: 0.5rem;&quot;</span> ] [
<a id="L823"></a><span class="ln"> 823</span>                    textEnc (sprintf <span class="hljs-string">&quot;→ %s&quot;</span> (labels <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span>))
<a id="L824"></a><span class="ln"> 824</span>                  ]
<a id="L825"></a><span class="ln"> 825</span>                <span class="hljs-keyword">if</span> entry.<span class="hljs-title">HasPropertyViolation</span> <span class="hljs-keyword">then</span>
<a id="L826"></a><span class="ln"> 826</span>                  <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta narrative-property&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-left: 0.5rem;&quot;</span> ] [
<a id="L827"></a><span class="ln"> 827</span>                    textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Warn</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;property violation&quot;</span>)
<a id="L828"></a><span class="ln"> 828</span>                  ]
<a id="L829"></a><span class="ln"> 829</span>              ]
<a id="L830"></a><span class="ln"> 830</span>          ]
<a id="L831"></a><span class="ln"> 831</span>        ]
<a id="L832"></a><span class="ln"> 832</span>    ]
<a id="L833"></a><span class="ln"> 833</span>  
<a id="L834"></a><span class="ln"> 834</span>  <span class="hljs-comment">/// The accessible name of the eval-stats toggle. It opens with the word on the button, so a person who says &quot;click timing&quot;</span>
<a id="L835"></a><span class="ln"> 835</span>  <span class="hljs-comment">/// to a screen reader finds it.</span>
<a id="L836"></a><span class="ln"> 836</span>  <span class="hljs-keyword">let</span> timingButtonName <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;Timing: show eval performance detail (avg/min/max, latency percentiles, eval-to-pixel)&quot;</span>
<a id="L837"></a><span class="ln"> 837</span>  
<a id="L838"></a><span class="ln"> 838</span>  <span class="hljs-comment">/// Render eval stats: just the eval count by default, with all the perf detail</span>
<a id="L839"></a><span class="ln"> 839</span>  <span class="hljs-comment">/// (avg/min/max, sparkline, P50/P95) behind a ▥ toggle — perf numbers are noise</span>
<a id="L840"></a><span class="ln"> 840</span>  <span class="hljs-comment">/// unless you&#39;re chasing a slowdown, so they stay hidden until asked for.</span>
<a id="L841"></a><span class="ln"> 841</span>  <span class="hljs-keyword">let</span> renderEvalStats (stats<span class="hljs-symbol">:</span> <span class="hljs-title">EvalStatsView</span>) <span class="hljs-symbol">=</span>
<a id="L842"></a><span class="ln"> 842</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">EvalStats</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span> ] [
<a id="L843"></a><span class="ln"> 843</span>      textEnc (evaluationsText stats.<span class="hljs-title">Count</span>)
<a id="L844"></a><span class="ln"> 844</span>      <span class="hljs-title">Elem</span>.button
<a id="L845"></a><span class="ln"> 845</span>        [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;perf-toggle-btn&quot;</span>
<a id="L846"></a><span class="ln"> 846</span>          <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span> (<span class="hljs-title">UserText</span>.ofString timingButtonName)
<a id="L847"></a><span class="ln"> 847</span>          <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-expanded&quot;</span> <span class="hljs-string">&quot;false&quot;</span>
<a id="L848"></a><span class="ln"> 848</span>          <span class="hljs-title">Ds</span>.attr&#39; (<span class="hljs-string">&quot;aria-expanded&quot;</span>, sprintf <span class="hljs-string">&quot;$%s ? &#39;true&#39; : &#39;false&#39;&quot;</span> <span class="hljs-title">Signals</span>.<span class="hljs-title">PerfStatsOpen</span>)
<a id="L849"></a><span class="ln"> 849</span>          <span class="hljs-title">Ds</span>.preserveAttr <span class="hljs-string">&quot;aria-expanded&quot;</span>
<a id="L850"></a><span class="ln"> 850</span>          <span class="hljs-title">Sink</span>.onEvent (<span class="hljs-title">DomEvent</span>.<span class="hljs-title">Click</span>, sprintf <span class="hljs-string">&quot;$%s = !$%s&quot;</span> <span class="hljs-title">Signals</span>.<span class="hljs-title">PerfStatsOpen</span> <span class="hljs-title">Signals</span>.<span class="hljs-title">PerfStatsOpen</span>) ]
<a id="L851"></a><span class="ln"> 851</span>        <span class="hljs-comment">// A word: the chart glyph drew as a row of empty boxes in the page&#39;s font, and three reviewers took it for a missing character.</span>
<a id="L852"></a><span class="ln"> 852</span>        [ textEnc <span class="hljs-string">&quot;timing&quot;</span> ]
<a id="L853"></a><span class="ln"> 853</span>      <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-perf-detail meta&quot;</span>; <span class="hljs-title">Sink</span>.show (sprintf <span class="hljs-string">&quot;$%s&quot;</span> <span class="hljs-title">Signals</span>.<span class="hljs-title">PerfStatsOpen</span>) ] [
<a id="L854"></a><span class="ln"> 854</span>        textEnc (sprintf <span class="hljs-string">&quot; &#183; avg %.0fms &#183; min %.0fms &#183; max %.0fms&quot;</span> stats.<span class="hljs-title">AvgMs</span> stats.<span class="hljs-title">MinMs</span> stats.<span class="hljs-title">MaxMs</span>)
<a id="L855"></a><span class="ln"> 855</span>        <span class="hljs-keyword">match</span> stats.<span class="hljs-title">Sparkline</span> <span class="hljs-keyword">with</span>
<a id="L856"></a><span class="ln"> 856</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L857"></a><span class="ln"> 857</span>        <span class="hljs-symbol">|</span> sparkline <span class="hljs-symbol">-&gt;</span>
<a id="L858"></a><span class="ln"> 858</span>          <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-sparkline&quot;</span>; <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span><span class="hljs-string">&quot;Recent eval latency (oldest → newest)&quot;</span> ] [
<a id="L859"></a><span class="ln"> 859</span>            textEnc (sprintf <span class="hljs-string">&quot; %s&quot;</span> sparkline)
<a id="L860"></a><span class="ln"> 860</span>          ]
<a id="L861"></a><span class="ln"> 861</span>        <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-percentiles&quot;</span> ] [
<a id="L862"></a><span class="ln"> 862</span>          textEnc (sprintf <span class="hljs-string">&quot; &#183; P50 %s &#183; P95 %s&quot;</span>
<a id="L863"></a><span class="ln"> 863</span>            (stats.<span class="hljs-title">P50Ms</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (sprintf <span class="hljs-string">&quot;%.0fms&quot;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;—&quot;</span>)
<a id="L864"></a><span class="ln"> 864</span>            (stats.<span class="hljs-title">P95Ms</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (sprintf <span class="hljs-string">&quot;%.0fms&quot;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;—&quot;</span>))
<a id="L865"></a><span class="ln"> 865</span>        ]
<a id="L866"></a><span class="ln"> 866</span>      ]
<a id="L867"></a><span class="ln"> 867</span>    ]
<a id="L868"></a><span class="ln"> 868</span>  
<a id="L869"></a><span class="ln"> 869</span>  <span class="hljs-comment">/// Render a pipeline stage badge for the railway visualization.</span>
<a id="L870"></a><span class="ln"> 870</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> renderStage (stage<span class="hljs-symbol">:</span> <span class="hljs-title">PipelineStageView</span>) <span class="hljs-symbol">=</span>
<a id="L871"></a><span class="ln"> 871</span>    <span class="hljs-keyword">let</span> (icon, cssClass) <span class="hljs-symbol">=</span>
<a id="L872"></a><span class="ln"> 872</span>      <span class="hljs-keyword">match</span> stage.<span class="hljs-title">Outcome</span> <span class="hljs-keyword">with</span>
<a id="L873"></a><span class="ln"> 873</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StageSuccess</span> <span class="hljs-symbol">-&gt;</span> (<span class="hljs-string">&quot;✓&quot;</span>, <span class="hljs-string">&quot;stage-success&quot;</span>)
<a id="L874"></a><span class="ln"> 874</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">StageFailure</span> _ <span class="hljs-symbol">-&gt;</span> (<span class="hljs-string">&quot;✗&quot;</span>, <span class="hljs-string">&quot;stage-failure&quot;</span>)
<a id="L875"></a><span class="ln"> 875</span>    <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; (sprintf <span class="hljs-string">&quot;pipeline-stage %s&quot;</span> cssClass) ] [
<a id="L876"></a><span class="ln"> 876</span>      textEnc (sprintf <span class="hljs-string">&quot;%s %s&quot;</span> stage.<span class="hljs-title">Name</span> icon)
<a id="L877"></a><span class="ln"> 877</span>      <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;stage-duration&quot;</span> ] [
<a id="L878"></a><span class="ln"> 878</span>        textEnc (sprintf <span class="hljs-string">&quot; [%.0fms]&quot;</span> stage.<span class="hljs-title">DurationMs</span>)
<a id="L879"></a><span class="ln"> 879</span>      ]
<a id="L880"></a><span class="ln"> 880</span>    ]
<a id="L881"></a><span class="ln"> 881</span>  
<a id="L882"></a><span class="ln"> 882</span>  <span class="hljs-comment">/// Render the arrow connector between pipeline stages.</span>
<a id="L883"></a><span class="ln"> 883</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> renderArrow () <span class="hljs-symbol">=</span>
<a id="L884"></a><span class="ln"> 884</span>    <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;pipeline-arrow&quot;</span> ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot; → &quot;</span> ]
<a id="L885"></a><span class="ln"> 885</span>  
<a id="L886"></a><span class="ln"> 886</span>  <span class="hljs-comment">/// Render the eval pipeline as a railway visualization.</span>
<a id="L887"></a><span class="ln"> 887</span>  <span class="hljs-comment">/// Shows: Parse ✓ [12ms] → TypeCheck ✓ [45ms] → Execute ✓ [363ms] [420ms total]</span>
<a id="L888"></a><span class="ln"> 888</span>  <span class="hljs-keyword">let</span> renderRailway (railway<span class="hljs-symbol">:</span> <span class="hljs-title">PipelineRailwayView</span>) <span class="hljs-symbol">=</span>
<a id="L889"></a><span class="ln"> 889</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;pipeline-railway&quot;</span> ] [
<a id="L890"></a><span class="ln"> 890</span>      <span class="hljs-keyword">match</span> railway.<span class="hljs-title">Stages</span> <span class="hljs-keyword">with</span>
<a id="L891"></a><span class="ln"> 891</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L892"></a><span class="ln"> 892</span>        <span class="hljs-keyword">yield</span> <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span> ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;No pipeline stages&quot;</span> ]
<a id="L893"></a><span class="ln"> 893</span>      <span class="hljs-symbol">|</span> stages <span class="hljs-symbol">-&gt;</span>
<a id="L894"></a><span class="ln"> 894</span>        <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> stages
<a id="L895"></a><span class="ln"> 895</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.mapi (<span class="hljs-keyword">fun</span> i stage <span class="hljs-symbol">-&gt;</span>
<a id="L896"></a><span class="ln"> 896</span>            <span class="hljs-keyword">match</span> i <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L897"></a><span class="ln"> 897</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> [ renderStage stage ]
<a id="L898"></a><span class="ln"> 898</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> [ renderArrow (); renderStage stage ])
<a id="L899"></a><span class="ln"> 899</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.concat
<a id="L900"></a><span class="ln"> 900</span>        <span class="hljs-keyword">yield</span> <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;pipeline-total&quot;</span> ] [
<a id="L901"></a><span class="ln"> 901</span>          textEnc (sprintf <span class="hljs-string">&quot; [%.0fms total]&quot;</span> railway.<span class="hljs-title">TotalMs</span>)
<a id="L902"></a><span class="ln"> 902</span>        ]
<a id="L903"></a><span class="ln"> 903</span>    ]
<a id="L904"></a><span class="ln"> 904</span>  
<a id="L905"></a><span class="ln"> 905</span>  <span class="hljs-comment">/// Map a tree-sitter capture name to the CSS class suffix.</span>
<a id="L906"></a><span class="ln"> 906</span>  <span class="hljs-keyword">let</span> captureToCssClass (capture<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L907"></a><span class="ln"> 907</span>    <span class="hljs-keyword">match</span> capture <span class="hljs-keyword">with</span>
<a id="L908"></a><span class="ln"> 908</span>    <span class="hljs-symbol">|</span> s <span class="hljs-keyword">when</span> s.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;keyword&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;syn-keyword&quot;</span>
<a id="L909"></a><span class="ln"> 909</span>    <span class="hljs-symbol">|</span> s <span class="hljs-keyword">when</span> s.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;string&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;syn-string&quot;</span>
<a id="L910"></a><span class="ln"> 910</span>    <span class="hljs-symbol">|</span> s <span class="hljs-keyword">when</span> s.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;comment&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;syn-comment&quot;</span>
<a id="L911"></a><span class="ln"> 911</span>    <span class="hljs-symbol">|</span> s <span class="hljs-keyword">when</span> s.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;number&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;syn-number&quot;</span>
<a id="L912"></a><span class="ln"> 912</span>    <span class="hljs-symbol">|</span> s <span class="hljs-keyword">when</span> s.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;operator&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;syn-operator&quot;</span>
<a id="L913"></a><span class="ln"> 913</span>    <span class="hljs-symbol">|</span> s <span class="hljs-keyword">when</span> s.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;type&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;syn-type&quot;</span>
<a id="L914"></a><span class="ln"> 914</span>    <span class="hljs-symbol">|</span> s <span class="hljs-keyword">when</span> s.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;function&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;syn-function&quot;</span>
<a id="L915"></a><span class="ln"> 915</span>    <span class="hljs-symbol">|</span> s <span class="hljs-keyword">when</span> s.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;variable&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;syn-variable&quot;</span>
<a id="L916"></a><span class="ln"> 916</span>    <span class="hljs-symbol">|</span> s <span class="hljs-keyword">when</span> s.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;punctuation&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;syn-punctuation&quot;</span>
<a id="L917"></a><span class="ln"> 917</span>    <span class="hljs-symbol">|</span> s <span class="hljs-keyword">when</span> s.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;constant&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;syn-constant&quot;</span>
<a id="L918"></a><span class="ln"> 918</span>    <span class="hljs-symbol">|</span> s <span class="hljs-keyword">when</span> s.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;module&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;syn-module&quot;</span>
<a id="L919"></a><span class="ln"> 919</span>    <span class="hljs-symbol">|</span> s <span class="hljs-keyword">when</span> s.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;attribute&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;syn-attribute&quot;</span>
<a id="L920"></a><span class="ln"> 920</span>    <span class="hljs-symbol">|</span> s <span class="hljs-keyword">when</span> s.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;property&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;syn-property&quot;</span>
<a id="L921"></a><span class="ln"> 921</span>    <span class="hljs-symbol">|</span> s <span class="hljs-keyword">when</span> s.<span class="hljs-title">StartsWith</span>(<span class="hljs-string">&quot;boolean&quot;</span>, <span class="hljs-title">System</span>.<span class="hljs-title">StringComparison</span>.<span class="hljs-title">Ordinal</span>) <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;syn-constant&quot;</span>
<a id="L922"></a><span class="ln"> 922</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L923"></a><span class="ln"> 923</span>  
<a id="L924"></a><span class="ln"> 924</span>  <span class="hljs-comment">/// Render a single line of code with syntax highlighting as HTML spans.</span>
<a id="L925"></a><span class="ln"> 925</span>  <span class="hljs-keyword">let</span> renderHighlightedLine (spans<span class="hljs-symbol">:</span> <span class="hljs-title">ColorSpan</span> array) (line<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> list <span class="hljs-symbol">=</span>
<a id="L926"></a><span class="ln"> 926</span>    <span class="hljs-keyword">match</span> spans.<span class="hljs-title">Length</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">||</span> line.<span class="hljs-title">Length</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L927"></a><span class="ln"> 927</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> [ textEnc line ]
<a id="L928"></a><span class="ln"> 928</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L929"></a><span class="ln"> 929</span>      <span class="hljs-keyword">let</span> nodes <span class="hljs-symbol">=</span> <span class="hljs-title">ResizeArray</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">XmlNode</span><span class="hljs-symbol">&gt;</span>()
<a id="L930"></a><span class="ln"> 930</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> pos <span class="hljs-symbol">=</span> <span class="hljs-number">0</span>
<a id="L931"></a><span class="ln"> 931</span>      <span class="hljs-keyword">for</span> span <span class="hljs-keyword">in</span> spans <span class="hljs-keyword">do</span>
<a id="L932"></a><span class="ln"> 932</span>        <span class="hljs-keyword">match</span> span.<span class="hljs-title">Start</span> <span class="hljs-symbol">&lt;</span> pos <span class="hljs-keyword">with</span>
<a id="L933"></a><span class="ln"> 933</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L934"></a><span class="ln"> 934</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L935"></a><span class="ln"> 935</span>        <span class="hljs-keyword">match</span> span.<span class="hljs-title">Start</span> <span class="hljs-symbol">&gt;</span> pos <span class="hljs-symbol">&amp;&amp;</span> pos <span class="hljs-symbol">&lt;</span> line.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L936"></a><span class="ln"> 936</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L937"></a><span class="ln"> 937</span>          <span class="hljs-keyword">let</span> gapEnd <span class="hljs-symbol">=</span> min span.<span class="hljs-title">Start</span> line.<span class="hljs-title">Length</span>
<a id="L938"></a><span class="ln"> 938</span>          nodes.<span class="hljs-title">Add</span>(textEnc (line.<span class="hljs-title">Substring</span>(pos, gapEnd <span class="hljs-symbol">-</span> pos)))
<a id="L939"></a><span class="ln"> 939</span>          pos <span class="hljs-symbol">&lt;-</span> gapEnd
<a id="L940"></a><span class="ln"> 940</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L941"></a><span class="ln"> 941</span>        <span class="hljs-keyword">match</span> span.<span class="hljs-title">Start</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> span.<span class="hljs-title">Start</span> <span class="hljs-symbol">&lt;</span> line.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L942"></a><span class="ln"> 942</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L943"></a><span class="ln"> 943</span>          <span class="hljs-keyword">let</span> end&#39; <span class="hljs-symbol">=</span> min (span.<span class="hljs-title">Start</span> <span class="hljs-symbol">+</span> span.<span class="hljs-title">Length</span>) line.<span class="hljs-title">Length</span>
<a id="L944"></a><span class="ln"> 944</span>          <span class="hljs-keyword">let</span> text <span class="hljs-symbol">=</span> line.<span class="hljs-title">Substring</span>(span.<span class="hljs-title">Start</span>, end&#39; <span class="hljs-symbol">-</span> span.<span class="hljs-title">Start</span>)
<a id="L945"></a><span class="ln"> 945</span>          <span class="hljs-comment">// Map fg packed RGB to a CSS class using precomputed lookup table</span>
<a id="L946"></a><span class="ln"> 946</span>          <span class="hljs-keyword">let</span> cssClass <span class="hljs-symbol">=</span>
<a id="L947"></a><span class="ln"> 947</span>            <span class="hljs-keyword">match</span> syntaxColorLookup.<span class="hljs-title">TryGetValue</span>(span.<span class="hljs-title">Fg</span>) <span class="hljs-keyword">with</span>
<a id="L948"></a><span class="ln"> 948</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, cls <span class="hljs-symbol">-&gt;</span> cls
<a id="L949"></a><span class="ln"> 949</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L950"></a><span class="ln"> 950</span>          <span class="hljs-keyword">match</span> cssClass <span class="hljs-symbol">&lt;&gt;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">with</span>
<a id="L951"></a><span class="ln"> 951</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L952"></a><span class="ln"> 952</span>            nodes.<span class="hljs-title">Add</span>(<span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; cssClass ] [ textEnc text ])
<a id="L953"></a><span class="ln"> 953</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L954"></a><span class="ln"> 954</span>            nodes.<span class="hljs-title">Add</span>(textEnc text)
<a id="L955"></a><span class="ln"> 955</span>          pos <span class="hljs-symbol">&lt;-</span> end&#39;
<a id="L956"></a><span class="ln"> 956</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L957"></a><span class="ln"> 957</span>      <span class="hljs-keyword">match</span> pos <span class="hljs-symbol">&lt;</span> line.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L958"></a><span class="ln"> 958</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L959"></a><span class="ln"> 959</span>        nodes.<span class="hljs-title">Add</span>(textEnc (line.<span class="hljs-title">Substring</span>(pos)))
<a id="L960"></a><span class="ln"> 960</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L961"></a><span class="ln"> 961</span>      nodes <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.toList
<a id="L962"></a><span class="ln"> 962</span>  
<a id="L963"></a><span class="ln"> 963</span>  <span class="hljs-comment">/// Render one parsed output line as its own line div, with an optional extra</span>
<a id="L964"></a><span class="ln"> 964</span>  <span class="hljs-comment">/// CSS class appended (used to promote the Expecto assertion and the user&#39;s</span>
<a id="L965"></a><span class="ln"> 965</span>  <span class="hljs-comment">/// own source frame — roast UX-5). Factored out of `renderOutputForSession`</span>
<a id="L966"></a><span class="ln"> 966</span>  <span class="hljs-comment">/// so the ordinary and the framework-frame-folded render paths share exactly</span>
<a id="L967"></a><span class="ln"> 967</span>  <span class="hljs-comment">/// one rendering of a single line.</span>
<a id="L968"></a><span class="ln"> 968</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> renderSingleOutputLine (extraCss<span class="hljs-symbol">:</span> string) (line<span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L969"></a><span class="ln"> 969</span>    <span class="hljs-keyword">let</span> css <span class="hljs-symbol">=</span> <span class="hljs-title">OutputLineKind</span>.toCssClass line.<span class="hljs-title">Kind</span>
<a id="L970"></a><span class="ln"> 970</span>    <span class="hljs-keyword">let</span> cls <span class="hljs-symbol">=</span>
<a id="L971"></a><span class="ln"> 971</span>      <span class="hljs-keyword">match</span> extraCss <span class="hljs-keyword">with</span>
<a id="L972"></a><span class="ln"> 972</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;output-line %s&quot;</span> css
<a id="L973"></a><span class="ln"> 973</span>      <span class="hljs-symbol">|</span> extra <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;output-line %s %s&quot;</span> css extra
<a id="L974"></a><span class="ln"> 974</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; cls ] [
<a id="L975"></a><span class="ln"> 975</span>      <span class="hljs-keyword">match</span> line.<span class="hljs-title">Timestamp</span> <span class="hljs-keyword">with</span>
<a id="L976"></a><span class="ln"> 976</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> t <span class="hljs-symbol">-&gt;</span>
<a id="L977"></a><span class="ln"> 977</span>        <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-right: 0.5rem;&quot;</span> ] [
<a id="L978"></a><span class="ln"> 978</span>          textEnc t
<a id="L979"></a><span class="ln"> 979</span>        ]
<a id="L980"></a><span class="ln"> 980</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L981"></a><span class="ln"> 981</span>      <span class="hljs-keyword">match</span> (line.<span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">ResultLine</span> <span class="hljs-symbol">||</span> line.<span class="hljs-title">Kind</span> <span class="hljs-symbol">=</span> <span class="hljs-title">InfoLine</span>) <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-title">SyntaxHighlight</span>.isAvailable () <span class="hljs-keyword">with</span>
<a id="L982"></a><span class="ln"> 982</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L983"></a><span class="ln"> 983</span>        <span class="hljs-keyword">let</span> allSpans <span class="hljs-symbol">=</span> <span class="hljs-title">SyntaxHighlight</span>.tokenize <span class="hljs-title">Theme</span>.defaults line.<span class="hljs-title">Text</span>
<a id="L984"></a><span class="ln"> 984</span>        <span class="hljs-keyword">match</span> allSpans.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L985"></a><span class="ln"> 985</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> renderHighlightedLine allSpans.[<span class="hljs-number">0</span>] line.<span class="hljs-title">Text</span>
<a id="L986"></a><span class="ln"> 986</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> textEnc line.<span class="hljs-title">Text</span>
<a id="L987"></a><span class="ln"> 987</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L988"></a><span class="ln"> 988</span>        textEnc line.<span class="hljs-title">Text</span>
<a id="L989"></a><span class="ln"> 989</span>    ]
<a id="L990"></a><span class="ln"> 990</span>  
<a id="L991"></a><span class="ln"> 991</span>  <span class="hljs-comment">/// Fold contiguous framework stack-frames into one collapsed panel, and</span>
<a id="L992"></a><span class="ln"> 992</span>  <span class="hljs-comment">/// promote the Expecto assertion line and the user&#39;s own source frame (roast</span>
<a id="L993"></a><span class="ln"> 993</span>  <span class="hljs-comment">/// UX-5 — &quot;the ONE useful line buried between walls of framework frames&quot;).</span>
<a id="L994"></a><span class="ln"> 994</span>  <span class="hljs-comment">/// Classification reuses `ErrorMessages.classifyLine`/`foldFrameworkGroups`</span>
<a id="L995"></a><span class="ln"> 995</span>  <span class="hljs-comment">/// — the SAME `frameworkFrameFragments` source of truth the UX-3</span>
<a id="L996"></a><span class="ln"> 996</span>  <span class="hljs-comment">/// runtime-exception summary uses — so the fold and that summary can never</span>
<a id="L997"></a><span class="ln"> 997</span>  <span class="hljs-comment">/// disagree about what counts as &quot;the user&#39;s own code&quot;. Framework-frame</span>
<a id="L998"></a><span class="ln"> 998</span>  <span class="hljs-comment">/// groups render collapsed by default (`signalDetails`&#39;s ordinary</span>
<a id="L999"></a><span class="ln"> 999</span>  <span class="hljs-comment">/// not-in-`defaultOpenSignals` behavior); a click opens them, and that open</span>
<a id="L1000"></a><span class="ln">1000</span>  <span class="hljs-comment">/// state survives the ~1s SSE-fallback morph like every other panel.</span>
<a id="L1001"></a><span class="ln">1001</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> renderFoldableOutputLines (lines<span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> list <span class="hljs-symbol">=</span>
<a id="L1002"></a><span class="ln">1002</span>    lines
<a id="L1003"></a><span class="ln">1003</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> line <span class="hljs-symbol">-&gt;</span> (classifyLine line.<span class="hljs-title">Text</span>, line))
<a id="L1004"></a><span class="ln">1004</span>    <span class="hljs-symbol">|&gt;</span> foldFrameworkGroups
<a id="L1005"></a><span class="ln">1005</span>    <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.mapi (<span class="hljs-keyword">fun</span> groupIdx group <span class="hljs-symbol">-&gt;</span>
<a id="L1006"></a><span class="ln">1006</span>      <span class="hljs-keyword">match</span> group <span class="hljs-keyword">with</span>
<a id="L1007"></a><span class="ln">1007</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SingleLine</span> (<span class="hljs-title">OutputFrameKind</span>.<span class="hljs-title">Assertion</span>, line) <span class="hljs-symbol">-&gt;</span> renderSingleOutputLine <span class="hljs-string">&quot;output-line-promoted&quot;</span> line
<a id="L1008"></a><span class="ln">1008</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SingleLine</span> (<span class="hljs-title">OutputFrameKind</span>.<span class="hljs-title">UserFrame</span>, line) <span class="hljs-symbol">-&gt;</span> renderSingleOutputLine <span class="hljs-string">&quot;output-line-promoted&quot;</span> line
<a id="L1009"></a><span class="ln">1009</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SingleLine</span> (_, line) <span class="hljs-symbol">-&gt;</span> renderSingleOutputLine <span class="hljs-string">&quot;&quot;</span> line
<a id="L1010"></a><span class="ln">1010</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">FoldedFrames</span> frames <span class="hljs-symbol">-&gt;</span>
<a id="L1011"></a><span class="ln">1011</span>        <span class="hljs-keyword">let</span> signalName <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;outputFrameGroup_%d&quot;</span> groupIdx
<a id="L1012"></a><span class="ln">1012</span>        signalDetails signalName [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-frame-group&quot;</span> ] [
<a id="L1013"></a><span class="ln">1013</span>          <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-frame-group-summary&quot;</span> ] [
<a id="L1014"></a><span class="ln">1014</span>            textEnc (sprintf <span class="hljs-string">&quot;▸ %d framework frame%s&quot;</span> frames.<span class="hljs-title">Length</span> (<span class="hljs-keyword">if</span> frames.<span class="hljs-title">Length</span> <span class="hljs-symbol">=</span> <span class="hljs-number">1</span> <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;s&quot;</span>))
<a id="L1015"></a><span class="ln">1015</span>          ]
<a id="L1016"></a><span class="ln">1016</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-frame-group-body&quot;</span> ] [
<a id="L1017"></a><span class="ln">1017</span>            <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> frames <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (renderSingleOutputLine <span class="hljs-string">&quot;&quot;</span>)
<a id="L1018"></a><span class="ln">1018</span>          ]
<a id="L1019"></a><span class="ln">1019</span>        ])
<a id="L1020"></a><span class="ln">1020</span>  
<a id="L1021"></a><span class="ln">1021</span>  <span class="hljs-comment">/// Render output lines as an HTML fragment.</span>
<a id="L1022"></a><span class="ln">1022</span>  <span class="hljs-comment">///</span>
<a id="L1023"></a><span class="ln">1023</span>  <span class="hljs-comment">/// The leading banner is the in-flight eval signal AT THE POINT OF</span>
<a id="L1024"></a><span class="ln">1024</span>  <span class="hljs-comment">/// ATTENTION (sagefs-ux-roast.md &#167;3.5 — during a 20-second eval the header</span>
<a id="L1025"></a><span class="ln">1025</span>  <span class="hljs-comment">/// badge, statusline and card all kept reading &quot;Ready&quot; and the only signal</span>
<a id="L1026"></a><span class="ln">1026</span>  <span class="hljs-comment">/// anywhere was [CANCEL] appearing in the bottom button row). It shares</span>
<a id="L1027"></a><span class="ln">1027</span>  <span class="hljs-comment">/// `$actionLoading` — the same signal that already greys EVAL/RESET/HARD_RESET</span>
<a id="L1028"></a><span class="ln">1028</span>  <span class="hljs-comment">/// and reveals [CANCEL] — so it needs no new server round trip or signal wiring,</span>
<a id="L1029"></a><span class="ln">1029</span>  <span class="hljs-comment">/// and can never disagree with those controls about whether an eval is running.</span>
<a id="L1030"></a><span class="ln">1030</span>  <span class="hljs-comment">///</span>
<a id="L1031"></a><span class="ln">1031</span>  <span class="hljs-comment">/// `evalsFinished` is the session&#39;s finished-eval count. It rides on the panel</span>
<a id="L1032"></a><span class="ln">1032</span>  <span class="hljs-comment">/// with the session id and a revision of the lines as Datastar signals, which</span>
<a id="L1033"></a><span class="ln">1033</span>  <span class="hljs-comment">/// is what drives chat-style following and the unseen-eval pill (see</span>
<a id="L1034"></a><span class="ln">1034</span>  <span class="hljs-comment">/// `OutputFollow`). The scroll handler and the follow effect live here too,</span>
<a id="L1035"></a><span class="ln">1035</span>  <span class="hljs-comment">/// on the one element that actually scrolls.</span>
<a id="L1036"></a><span class="ln">1036</span>  <span class="hljs-keyword">let</span> renderOutputForSession (sessionId<span class="hljs-symbol">:</span> string) (evalsFinished<span class="hljs-symbol">:</span> int) (lines<span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span> list) (placeholder<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L1037"></a><span class="ln">1037</span>    <span class="hljs-title">Elem</span>.div
<a id="L1038"></a><span class="ln">1038</span>      [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">OutputPanel</span>; testid <span class="hljs-string">&quot;session-output&quot;</span>; <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;data-session-id&quot;</span> (<span class="hljs-title">UserText</span>.ofString sessionId)
<a id="L1039"></a><span class="ln">1039</span>        <span class="hljs-title">Sink</span>.signal <span class="hljs-title">Signals</span>.<span class="hljs-title">OutputFeedSession</span> (<span class="hljs-title">UserText</span>.ofString sessionId)
<a id="L1040"></a><span class="ln">1040</span>        <span class="hljs-title">Sink</span>.signalNumber <span class="hljs-title">Signals</span>.<span class="hljs-title">OutputFeedEvals</span> (int64 evalsFinished)
<a id="L1041"></a><span class="ln">1041</span>        <span class="hljs-title">Sink</span>.signalNumber <span class="hljs-title">Signals</span>.<span class="hljs-title">OutputFeedRev</span> (int64 (<span class="hljs-title">OutputFollow</span>.contentRev lines))
<a id="L1042"></a><span class="ln">1042</span>        <span class="hljs-title">Sink</span>.onEvent (<span class="hljs-title">DomEvent</span>.<span class="hljs-title">Scroll</span>, <span class="hljs-title">OutputFollow</span>.scrollExpr)
<a id="L1043"></a><span class="ln">1043</span>        <span class="hljs-title">Ds</span>.onInit <span class="hljs-title">OutputFollow</span>.resizeFollowExpr
<a id="L1044"></a><span class="ln">1044</span>        <span class="hljs-title">Ds</span>.effect <span class="hljs-title">OutputFollow</span>.followEffectExpr ] [
<a id="L1045"></a><span class="ln">1045</span>      <span class="hljs-title">Elem</span>.div
<a id="L1046"></a><span class="ln">1046</span>        [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-in-progress-banner meta&quot;</span>
<a id="L1047"></a><span class="ln">1047</span>          <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;padding: 2px 0 6px; color: var(--fg-yellow); font-weight: bold;&quot;</span>
<a id="L1048"></a><span class="ln">1048</span>          <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;role&quot;</span> <span class="hljs-string">&quot;status&quot;</span>
<a id="L1049"></a><span class="ln">1049</span>          <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;Evaluation in progress&quot;</span>
<a id="L1050"></a><span class="ln">1050</span>          <span class="hljs-title">Sink</span>.show (sprintf <span class="hljs-string">&quot;$%s&quot;</span> <span class="hljs-title">Signals</span>.<span class="hljs-title">ActionLoading</span>) ]
<a id="L1051"></a><span class="ln">1051</span>        [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;Evaluating…&quot;</span>) ]
<a id="L1052"></a><span class="ln">1052</span>      <span class="hljs-keyword">match</span> lines.<span class="hljs-title">IsEmpty</span> <span class="hljs-keyword">with</span>
<a id="L1053"></a><span class="ln">1053</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1054"></a><span class="ln">1054</span>        <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span> ] [ textEnc placeholder ]
<a id="L1055"></a><span class="ln">1055</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1056"></a><span class="ln">1056</span>        <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> renderFoldableOutputLines lines
<a id="L1057"></a><span class="ln">1057</span>    ]
<a id="L1058"></a><span class="ln">1058</span>  
<a id="L1059"></a><span class="ln">1059</span>  <span class="hljs-keyword">let</span> renderOutput (lines<span class="hljs-symbol">:</span> <span class="hljs-title">OutputLine</span> list) (placeholder<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L1060"></a><span class="ln">1060</span>    renderOutputForSession <span class="hljs-string">&quot;&quot;</span> <span class="hljs-number">0</span> lines placeholder
<a id="L1061"></a><span class="ln">1061</span>  
<a id="L1062"></a><span class="ln">1062</span>  <span class="hljs-comment">/// The unseen-eval pill. It floats over the bottom of the output area (a</span>
<a id="L1063"></a><span class="ln">1063</span>  <span class="hljs-comment">/// sibling of #output-panel, so it doesn&#39;t scroll away with the lines) and</span>
<a id="L1064"></a><span class="ln">1064</span>  <span class="hljs-comment">/// shows only while you&#39;re scrolled up and new evals landed. A real button:</span>
<a id="L1065"></a><span class="ln">1065</span>  <span class="hljs-comment">/// Tab reaches it, Enter/Space click it.</span>
<a id="L1066"></a><span class="ln">1066</span>  <span class="hljs-keyword">let</span> renderOutputNewEvalsPill () <span class="hljs-symbol">=</span>
<a id="L1067"></a><span class="ln">1067</span>    <span class="hljs-title">Elem</span>.button
<a id="L1068"></a><span class="ln">1068</span>      [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">OutputNewEvals</span>
<a id="L1069"></a><span class="ln">1069</span>        <span class="hljs-title">Attr</span>.type&#39; <span class="hljs-string">&quot;button&quot;</span>
<a id="L1070"></a><span class="ln">1070</span>        <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-new-evals&quot;</span>
<a id="L1071"></a><span class="ln">1071</span>        <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display:none&quot;</span>
<a id="L1072"></a><span class="ln">1072</span>        <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span> (<span class="hljs-title">UserText</span>.ofString <span class="hljs-title">OutputFollow</span>.<span class="hljs-title">JumpLabel</span>)
<a id="L1073"></a><span class="ln">1073</span>        <span class="hljs-title">Sink</span>.show <span class="hljs-title">OutputFollow</span>.pillShowExpr
<a id="L1074"></a><span class="ln">1074</span>        <span class="hljs-title">Ds</span>.text <span class="hljs-title">OutputFollow</span>.pillLabelExpr
<a id="L1075"></a><span class="ln">1075</span>        <span class="hljs-title">Sink</span>.onClick <span class="hljs-title">OutputFollow</span>.jumpExpr ]
<a id="L1076"></a><span class="ln">1076</span>      []
<a id="L1077"></a><span class="ln">1077</span>  
<a id="L1078"></a><span class="ln">1078</span>  <span class="hljs-comment">/// How the &quot;Resume Previous&quot; list is ordered. A closed set of choices becomes</span>
<a id="L1079"></a><span class="ln">1079</span>  <span class="hljs-comment">/// a DU with one exhaustive to-string/of-string pair (AGENTS.md: no magic</span>
<a id="L1080"></a><span class="ln">1080</span>  <span class="hljs-comment">/// strings), never a raw sort-key string threaded through the wire.</span>
<a id="L1081"></a><span class="ln">1081</span>  <span class="hljs-comment">/// `Recent` is the default and MUST stay the default — it is what a</span>
<a id="L1082"></a><span class="ln">1082</span>  <span class="hljs-comment">/// returning user wants (&quot;the thing I was working on yesterday&quot;).</span>
<a id="L1083"></a><span class="ln">1083</span>  <span class="hljs-comment">///</span>
<a id="L1084"></a><span class="ln">1084</span>  <span class="hljs-comment">/// Deliberately NOT a richer executable/library/test classification: that</span>
<a id="L1085"></a><span class="ln">1085</span>  <span class="hljs-comment">/// needs the `.fsproj` read from disk, the project may no longer exist for a</span>
<a id="L1086"></a><span class="ln">1086</span>  <span class="hljs-comment">/// stopped session, and a `*.Tests` name heuristic would be a guess presented</span>
<a id="L1087"></a><span class="ln">1087</span>  <span class="hljs-comment">/// as fact. Solution-vs-project (`Kind`) is knowable from the path alone, so</span>
<a id="L1088"></a><span class="ln">1088</span>  <span class="hljs-comment">/// that is where it stops.</span>
<a id="L1089"></a><span class="ln">1089</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L1090"></a><span class="ln">1090</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">PreviousSessionSort</span> <span class="hljs-symbol">=</span>
<a id="L1091"></a><span class="ln">1091</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Recent</span>
<a id="L1092"></a><span class="ln">1092</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">ProjectName</span>
<a id="L1093"></a><span class="ln">1093</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Directory</span>
<a id="L1094"></a><span class="ln">1094</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Kind</span>
<a id="L1095"></a><span class="ln">1095</span>  
<a id="L1096"></a><span class="ln">1096</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">PreviousSessionSort</span> <span class="hljs-symbol">=</span>
<a id="L1097"></a><span class="ln">1097</span>    <span class="hljs-comment">/// The one place this DU becomes a wire string — round-trips with `ofKey`.</span>
<a id="L1098"></a><span class="ln">1098</span>    <span class="hljs-keyword">let</span> toKey (order<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSessionSort</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L1099"></a><span class="ln">1099</span>      <span class="hljs-keyword">match</span> order <span class="hljs-keyword">with</span>
<a id="L1100"></a><span class="ln">1100</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Recent</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;recent&quot;</span>
<a id="L1101"></a><span class="ln">1101</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">ProjectName</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;project&quot;</span>
<a id="L1102"></a><span class="ln">1102</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Directory</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;directory&quot;</span>
<a id="L1103"></a><span class="ln">1103</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Kind</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;kind&quot;</span>
<a id="L1104"></a><span class="ln">1104</span>  
<a id="L1105"></a><span class="ln">1105</span>    <span class="hljs-comment">/// Inverse of `toKey`. An unrecognized or missing key resolves to the</span>
<a id="L1106"></a><span class="ln">1106</span>    <span class="hljs-comment">/// default (`Recent`) rather than failing — a stale signal from an older</span>
<a id="L1107"></a><span class="ln">1107</span>    <span class="hljs-comment">/// page version, or a scripted client sending garbage, must never break</span>
<a id="L1108"></a><span class="ln">1108</span>    <span class="hljs-comment">/// the picker.</span>
<a id="L1109"></a><span class="ln">1109</span>    <span class="hljs-keyword">let</span> ofKey (key<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSessionSort</span> <span class="hljs-symbol">=</span>
<a id="L1110"></a><span class="ln">1110</span>      <span class="hljs-keyword">match</span> key <span class="hljs-keyword">with</span>
<a id="L1111"></a><span class="ln">1111</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;project&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">ProjectName</span>
<a id="L1112"></a><span class="ln">1112</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;directory&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Directory</span>
<a id="L1113"></a><span class="ln">1113</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;kind&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Kind</span>
<a id="L1114"></a><span class="ln">1114</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Recent</span>
<a id="L1115"></a><span class="ln">1115</span>  
<a id="L1116"></a><span class="ln">1116</span>    <span class="hljs-comment">/// Human label for the &lt;option&gt; text.</span>
<a id="L1117"></a><span class="ln">1117</span>    <span class="hljs-keyword">let</span> label (order<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSessionSort</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L1118"></a><span class="ln">1118</span>      <span class="hljs-keyword">match</span> order <span class="hljs-keyword">with</span>
<a id="L1119"></a><span class="ln">1119</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Recent</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Recent first&quot;</span>
<a id="L1120"></a><span class="ln">1120</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">ProjectName</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Project name (A-Z)&quot;</span>
<a id="L1121"></a><span class="ln">1121</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Directory</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Directory (A-Z)&quot;</span>
<a id="L1122"></a><span class="ln">1122</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Kind</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Kind (solutions first)&quot;</span>
<a id="L1123"></a><span class="ln">1123</span>  
<a id="L1124"></a><span class="ln">1124</span>    <span class="hljs-comment">/// Every order, in the &lt;select&gt;&#39;s display order.</span>
<a id="L1125"></a><span class="ln">1125</span>    <span class="hljs-keyword">let</span> all <span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSessionSort</span> list <span class="hljs-symbol">=</span>
<a id="L1126"></a><span class="ln">1126</span>      [ <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Recent</span>
<a id="L1127"></a><span class="ln">1127</span>        <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">ProjectName</span>
<a id="L1128"></a><span class="ln">1128</span>        <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Directory</span>
<a id="L1129"></a><span class="ln">1129</span>        <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Kind</span> ]
<a id="L1130"></a><span class="ln">1130</span>  
<a id="L1131"></a><span class="ln">1131</span>  <span class="hljs-comment">/// The display name a &quot;Resume Previous&quot; row is identified by: the first</span>
<a id="L1132"></a><span class="ln">1132</span>  <span class="hljs-comment">/// project&#39;s file name without its extension, or `None` when the session has</span>
<a id="L1133"></a><span class="ln">1133</span>  <span class="hljs-comment">/// no project (a bare working directory). Shared by the sort orders</span>
<a id="L1134"></a><span class="ln">1134</span>  <span class="hljs-comment">/// (`ProjectName`/`Kind`) and the row&#39;s own headline so the two can never</span>
<a id="L1135"></a><span class="ln">1135</span>  <span class="hljs-comment">/// disagree about what a session is &quot;named&quot;. Keyed on the FIRST project only</span>
<a id="L1136"></a><span class="ln">1136</span>  <span class="hljs-comment">/// — a session that loaded several projects is identified by the one it was</span>
<a id="L1137"></a><span class="ln">1137</span>  <span class="hljs-comment">/// opened on, not by whichever happens to sort first.</span>
<a id="L1138"></a><span class="ln">1138</span>  <span class="hljs-keyword">let</span> previousSessionProjectName (s<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSession</span>) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L1139"></a><span class="ln">1139</span>    <span class="hljs-keyword">match</span> s.<span class="hljs-title">Projects</span> <span class="hljs-keyword">with</span>
<a id="L1140"></a><span class="ln">1140</span>    <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L1141"></a><span class="ln">1141</span>    <span class="hljs-symbol">|</span> first <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1142"></a><span class="ln">1142</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileNameWithoutExtension</span>(first) <span class="hljs-keyword">with</span>
<a id="L1143"></a><span class="ln">1143</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L1144"></a><span class="ln">1144</span>      <span class="hljs-symbol">|</span> name <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> name
<a id="L1145"></a><span class="ln">1145</span>  
<a id="L1146"></a><span class="ln">1146</span>  <span class="hljs-comment">/// Solution before project before &quot;no project at all&quot; — knowable from the</span>
<a id="L1147"></a><span class="ln">1147</span>  <span class="hljs-comment">/// path alone (`.sln`/`.slnx` vs anything else). See `PreviousSessionSort`&#39;s</span>
<a id="L1148"></a><span class="ln">1148</span>  <span class="hljs-comment">/// doc comment for why this stops here instead of a richer classification.</span>
<a id="L1149"></a><span class="ln">1149</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> previousSessionKindRank (s<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSession</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L1150"></a><span class="ln">1150</span>    <span class="hljs-keyword">match</span> s.<span class="hljs-title">Projects</span> <span class="hljs-keyword">with</span>
<a id="L1151"></a><span class="ln">1151</span>    <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">2</span>
<a id="L1152"></a><span class="ln">1152</span>    <span class="hljs-symbol">|</span> first <span class="hljs-symbol">::</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1153"></a><span class="ln">1153</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetExtension</span>(first).<span class="hljs-title">ToLowerInvariant</span>() <span class="hljs-keyword">with</span>
<a id="L1154"></a><span class="ln">1154</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;.sln&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;.slnx&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0</span>
<a id="L1155"></a><span class="ln">1155</span>      <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">2</span>
<a id="L1156"></a><span class="ln">1156</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1</span>
<a id="L1157"></a><span class="ln">1157</span>  
<a id="L1158"></a><span class="ln">1158</span>  <span class="hljs-comment">/// The tie-break every sort order falls back to: `LastSeen` descending, then</span>
<a id="L1159"></a><span class="ln">1159</span>  <span class="hljs-comment">/// `Id` — total and stable, so the list never reshuffles between renders for</span>
<a id="L1160"></a><span class="ln">1160</span>  <span class="hljs-comment">/// no reason.</span>
<a id="L1161"></a><span class="ln">1161</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> compareRecentThenId (a<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSession</span>) (b<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSession</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L1162"></a><span class="ln">1162</span>    <span class="hljs-keyword">match</span> compare b.<span class="hljs-title">LastSeen</span> a.<span class="hljs-title">LastSeen</span> <span class="hljs-keyword">with</span>
<a id="L1163"></a><span class="ln">1163</span>    <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">String</span>.<span class="hljs-title">CompareOrdinal</span>(a.<span class="hljs-title">Id</span>, b.<span class="hljs-title">Id</span>)
<a id="L1164"></a><span class="ln">1164</span>    <span class="hljs-symbol">|</span> c <span class="hljs-symbol">-&gt;</span> c
<a id="L1165"></a><span class="ln">1165</span>  
<a id="L1166"></a><span class="ln">1166</span>  <span class="hljs-comment">/// Compare by project display name (case-insensitive), ties broken by</span>
<a id="L1167"></a><span class="ln">1167</span>  <span class="hljs-comment">/// `compareRecentThenId`. A session with no project (`None`) always sorts</span>
<a id="L1168"></a><span class="ln">1168</span>  <span class="hljs-comment">/// AFTER one that has a project — never first.</span>
<a id="L1169"></a><span class="ln">1169</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> compareByProjectName (a<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSession</span>) (b<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSession</span>) <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span>
<a id="L1170"></a><span class="ln">1170</span>    <span class="hljs-keyword">match</span> previousSessionProjectName a, previousSessionProjectName b <span class="hljs-keyword">with</span>
<a id="L1171"></a><span class="ln">1171</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> compareRecentThenId a b
<a id="L1172"></a><span class="ln">1172</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1</span>
<a id="L1173"></a><span class="ln">1173</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-symbol">-</span><span class="hljs-number">1</span>
<a id="L1174"></a><span class="ln">1174</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> na, <span class="hljs-title">Some</span> nb <span class="hljs-symbol">-&gt;</span>
<a id="L1175"></a><span class="ln">1175</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">Compare</span>(na, nb, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>) <span class="hljs-keyword">with</span>
<a id="L1176"></a><span class="ln">1176</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> compareRecentThenId a b
<a id="L1177"></a><span class="ln">1177</span>      <span class="hljs-symbol">|</span> c <span class="hljs-symbol">-&gt;</span> c
<a id="L1178"></a><span class="ln">1178</span>  
<a id="L1179"></a><span class="ln">1179</span>  <span class="hljs-comment">/// Sort the &quot;Resume Previous&quot; list. Total and stable for every order: two</span>
<a id="L1180"></a><span class="ln">1180</span>  <span class="hljs-comment">/// sessions that compare equal on the chosen key always fall back to</span>
<a id="L1181"></a><span class="ln">1181</span>  <span class="hljs-comment">/// `LastSeen` descending, then `Id`.</span>
<a id="L1182"></a><span class="ln">1182</span>  <span class="hljs-keyword">let</span> sortPreviousSessions (order<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSessionSort</span>) (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSession</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSession</span> list <span class="hljs-symbol">=</span>
<a id="L1183"></a><span class="ln">1183</span>    <span class="hljs-keyword">let</span> cmp <span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSession</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PreviousSession</span> <span class="hljs-symbol">-&gt;</span> int <span class="hljs-symbol">=</span>
<a id="L1184"></a><span class="ln">1184</span>      <span class="hljs-keyword">match</span> order <span class="hljs-keyword">with</span>
<a id="L1185"></a><span class="ln">1185</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Recent</span> <span class="hljs-symbol">-&gt;</span> compareRecentThenId
<a id="L1186"></a><span class="ln">1186</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">ProjectName</span> <span class="hljs-symbol">-&gt;</span> compareByProjectName
<a id="L1187"></a><span class="ln">1187</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Directory</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1188"></a><span class="ln">1188</span>        <span class="hljs-keyword">fun</span> a b <span class="hljs-symbol">-&gt;</span>
<a id="L1189"></a><span class="ln">1189</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">Compare</span>(a.<span class="hljs-title">WorkingDir</span>, b.<span class="hljs-title">WorkingDir</span>, <span class="hljs-title">StringComparison</span>.<span class="hljs-title">OrdinalIgnoreCase</span>) <span class="hljs-keyword">with</span>
<a id="L1190"></a><span class="ln">1190</span>          <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> compareRecentThenId a b
<a id="L1191"></a><span class="ln">1191</span>          <span class="hljs-symbol">|</span> c <span class="hljs-symbol">-&gt;</span> c
<a id="L1192"></a><span class="ln">1192</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Kind</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1193"></a><span class="ln">1193</span>        <span class="hljs-keyword">fun</span> a b <span class="hljs-symbol">-&gt;</span>
<a id="L1194"></a><span class="ln">1194</span>          <span class="hljs-keyword">match</span> compare (previousSessionKindRank a) (previousSessionKindRank b) <span class="hljs-keyword">with</span>
<a id="L1195"></a><span class="ln">1195</span>          <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> compareByProjectName a b
<a id="L1196"></a><span class="ln">1196</span>          <span class="hljs-symbol">|</span> c <span class="hljs-symbol">-&gt;</span> c
<a id="L1197"></a><span class="ln">1197</span>    sessions <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortWith cmp
<a id="L1198"></a><span class="ln">1198</span>  
<a id="L1199"></a><span class="ln">1199</span>  <span class="hljs-comment">/// The label a &quot;Resume Previous&quot; row leads with — the work being resumed,</span>
<a id="L1200"></a><span class="ln">1200</span>  <span class="hljs-comment">/// not the session&#39;s bookkeeping id. Falls back to the working directory&#39;s</span>
<a id="L1201"></a><span class="ln">1201</span>  <span class="hljs-comment">/// own name, then a generic label, so the headline is never blank.</span>
<a id="L1202"></a><span class="ln">1202</span>  <span class="hljs-keyword">let</span> previousSessionHeadline (s<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSession</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L1203"></a><span class="ln">1203</span>    <span class="hljs-keyword">match</span> previousSessionProjectName s <span class="hljs-keyword">with</span>
<a id="L1204"></a><span class="ln">1204</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> name <span class="hljs-symbol">-&gt;</span> name
<a id="L1205"></a><span class="ln">1205</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1206"></a><span class="ln">1206</span>      <span class="hljs-keyword">match</span> s.<span class="hljs-title">WorkingDir</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L1207"></a><span class="ln">1207</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1208"></a><span class="ln">1208</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span>(s.<span class="hljs-title">WorkingDir</span>.<span class="hljs-title">TrimEnd</span>(&#39;<span class="hljs-symbol">/</span>&#39;, &#39;\\&#39;)) <span class="hljs-keyword">with</span>
<a id="L1209"></a><span class="ln">1209</span>        <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">WorkingDir</span>
<a id="L1210"></a><span class="ln">1210</span>        <span class="hljs-symbol">|</span> dirName <span class="hljs-symbol">-&gt;</span> dirName
<a id="L1211"></a><span class="ln">1211</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Session&quot;</span>
<a id="L1212"></a><span class="ln">1212</span>  
<a id="L1213"></a><span class="ln">1213</span>  <span class="hljs-comment">/// How much of the &quot;Resume Previous&quot; list is drawn open. Stopped sessions are kept for seven days and one project can have</span>
<a id="L1214"></a><span class="ln">1214</span>  <span class="hljs-comment">/// dozens of them (266 rows were measured on a working machine), so the list shows the newest few of each project and the</span>
<a id="L1215"></a><span class="ln">1215</span>  <span class="hljs-comment">/// newest few overall, and the rest sit behind a &quot;show all&quot; control.</span>
<a id="L1216"></a><span class="ln">1216</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">PreviousListCaps</span> <span class="hljs-symbol">=</span>
<a id="L1217"></a><span class="ln">1217</span>    { <span class="hljs-comment">/// The newest stopped sessions of ONE project that are eligible to be drawn open.</span>
<a id="L1218"></a><span class="ln">1218</span>      <span class="hljs-title">PerProject</span><span class="hljs-symbol">:</span> int
<a id="L1219"></a><span class="ln">1219</span>      <span class="hljs-comment">/// The most rows drawn open, whatever the number of projects.</span>
<a id="L1220"></a><span class="ln">1220</span>      <span class="hljs-title">Total</span><span class="hljs-symbol">:</span> int }
<a id="L1221"></a><span class="ln">1221</span>  
<a id="L1222"></a><span class="ln">1222</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">PreviousListCaps</span> <span class="hljs-symbol">=</span>
<a id="L1223"></a><span class="ln">1223</span>    <span class="hljs-comment">/// Three of a project covers &quot;the one I was just in&quot; and its recent neighbours; twelve rows fit one screen.</span>
<a id="L1224"></a><span class="ln">1224</span>    <span class="hljs-keyword">let</span> standard <span class="hljs-symbol">:</span> <span class="hljs-title">PreviousListCaps</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">PerProject</span> <span class="hljs-symbol">=</span> <span class="hljs-number">3</span>; <span class="hljs-title">Total</span> <span class="hljs-symbol">=</span> <span class="hljs-number">12</span> }
<a id="L1225"></a><span class="ln">1225</span>  
<a id="L1226"></a><span class="ln">1226</span>  <span class="hljs-comment">/// The list split into what is drawn open and what is behind &quot;show all&quot;. Both halves are in the chosen sort order.</span>
<a id="L1227"></a><span class="ln">1227</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">PreviousListPlan</span> <span class="hljs-symbol">=</span>
<a id="L1228"></a><span class="ln">1228</span>    { <span class="hljs-title">Shown</span><span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSession</span> list
<a id="L1229"></a><span class="ln">1229</span>      <span class="hljs-title">Hidden</span><span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSession</span> list }
<a id="L1230"></a><span class="ln">1230</span>  
<a id="L1231"></a><span class="ln">1231</span>  <span class="hljs-comment">/// What one project means for the cap: its working directory, or its headline when it has none.</span>
<a id="L1232"></a><span class="ln">1232</span>  <span class="hljs-keyword">let</span> previousSessionProjectKey (s<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSession</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L1233"></a><span class="ln">1233</span>    <span class="hljs-keyword">match</span> s.<span class="hljs-title">WorkingDir</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L1234"></a><span class="ln">1234</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">WorkingDir</span>
<a id="L1235"></a><span class="ln">1235</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> previousSessionHeadline s
<a id="L1236"></a><span class="ln">1236</span>  
<a id="L1237"></a><span class="ln">1237</span>  <span class="hljs-comment">/// Choose the rows drawn open: the newest `PerProject` of each project, then the newest `Total` of those. Recency decides</span>
<a id="L1238"></a><span class="ln">1238</span>  <span class="hljs-comment">/// what is kept whatever the sort order is, so the sort control reorders the kept rows and never swaps which sessions are kept.</span>
<a id="L1239"></a><span class="ln">1239</span>  <span class="hljs-keyword">let</span> planPreviousSessions (caps<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousListCaps</span>) (order<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSessionSort</span>) (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSession</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">PreviousListPlan</span> <span class="hljs-symbol">=</span>
<a id="L1240"></a><span class="ln">1240</span>    <span class="hljs-keyword">let</span> newestFirst <span class="hljs-symbol">=</span> sortPreviousSessions <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Recent</span> sessions
<a id="L1241"></a><span class="ln">1241</span>    <span class="hljs-keyword">let</span> kept <span class="hljs-symbol">=</span>
<a id="L1242"></a><span class="ln">1242</span>      newestFirst
<a id="L1243"></a><span class="ln">1243</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.groupBy previousSessionProjectKey
<a id="L1244"></a><span class="ln">1244</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect (<span class="hljs-keyword">fun</span> (_, group) <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">List</span>.truncate caps.<span class="hljs-title">PerProject</span> group)
<a id="L1245"></a><span class="ln">1245</span>      <span class="hljs-symbol">|&gt;</span> sortPreviousSessions <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Recent</span>
<a id="L1246"></a><span class="ln">1246</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.truncate caps.<span class="hljs-title">Total</span>
<a id="L1247"></a><span class="ln">1247</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Id</span>)
<a id="L1248"></a><span class="ln">1248</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Set</span>.ofList
<a id="L1249"></a><span class="ln">1249</span>    <span class="hljs-keyword">let</span> shown, hidden <span class="hljs-symbol">=</span> sessions <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.partition (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Set</span>.contains s.<span class="hljs-title">Id</span> kept)
<a id="L1250"></a><span class="ln">1250</span>    { <span class="hljs-title">Shown</span> <span class="hljs-symbol">=</span> sortPreviousSessions order shown
<a id="L1251"></a><span class="ln">1251</span>      <span class="hljs-title">Hidden</span> <span class="hljs-symbol">=</span> sortPreviousSessions order hidden }
<a id="L1252"></a><span class="ln">1252</span>  
<a id="L1253"></a><span class="ln">1253</span>  <span class="hljs-comment">/// The sentence that says how many stopped sessions are behind &quot;show all&quot;, and by what rule the rest were chosen.</span>
<a id="L1254"></a><span class="ln">1254</span>  <span class="hljs-keyword">let</span> previousListHiddenSentence (caps<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousListCaps</span>) (plan<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousListPlan</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L1255"></a><span class="ln">1255</span>    sprintf
<a id="L1256"></a><span class="ln">1256</span>      <span class="hljs-string">&quot;Showing the newest %d stopped sessions, at most %d per project. %d older %s hidden.&quot;</span>
<a id="L1257"></a><span class="ln">1257</span>      plan.<span class="hljs-title">Shown</span>.<span class="hljs-title">Length</span>
<a id="L1258"></a><span class="ln">1258</span>      caps.<span class="hljs-title">PerProject</span>
<a id="L1259"></a><span class="ln">1259</span>      plan.<span class="hljs-title">Hidden</span>.<span class="hljs-title">Length</span>
<a id="L1260"></a><span class="ln">1260</span>      (<span class="hljs-keyword">match</span> plan.<span class="hljs-title">Hidden</span>.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L1261"></a><span class="ln">1261</span>       <span class="hljs-symbol">|</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;one is&quot;</span>
<a id="L1262"></a><span class="ln">1262</span>       <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;ones are&quot;</span>)
<a id="L1263"></a><span class="ln">1263</span>  
<a id="L1264"></a><span class="ln">1264</span>  <span class="hljs-comment">/// The &quot;Resume Previous&quot; sort control — server-rendered `&lt;option selected&gt;`</span>
<a id="L1265"></a><span class="ln">1265</span>  <span class="hljs-comment">/// mirroring `renderThemePicker`&#39;s shape (the worked example this follows):</span>
<a id="L1266"></a><span class="ln">1266</span>  <span class="hljs-comment">/// the signal is re-seeded on every render so Datastar&#39;s data-bind can never</span>
<a id="L1267"></a><span class="ln">1267</span>  <span class="hljs-comment">/// leave the picker showing an order the server didn&#39;t choose. Only rendered</span>
<a id="L1268"></a><span class="ln">1268</span>  <span class="hljs-comment">/// by the caller when there is more than one entry to sort.</span>
<a id="L1269"></a><span class="ln">1269</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> renderPreviousSessionSortSelect (selected<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSessionSort</span>) <span class="hljs-symbol">=</span>
<a id="L1270"></a><span class="ln">1270</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;picker-previous-sort&quot;</span> ] [
<a id="L1271"></a><span class="ln">1271</span>      <span class="hljs-title">Elem</span>.label
<a id="L1272"></a><span class="ln">1272</span>        [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>
<a id="L1273"></a><span class="ln">1273</span>          <span class="hljs-title">Attr</span>.for&#39; <span class="hljs-string">&quot;previous-sort-select&quot;</span>
<a id="L1274"></a><span class="ln">1274</span>          <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: block; margin-bottom: 2px;&quot;</span> ]
<a id="L1275"></a><span class="ln">1275</span>        [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Sort&quot;</span> ]
<a id="L1276"></a><span class="ln">1276</span>      <span class="hljs-title">Elem</span>.<span class="hljs-keyword">select</span>
<a id="L1277"></a><span class="ln">1277</span>        [ <span class="hljs-title">Attr</span>.id <span class="hljs-string">&quot;previous-sort-select&quot;</span>
<a id="L1278"></a><span class="ln">1278</span>          <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;theme-select&quot;</span>
<a id="L1279"></a><span class="ln">1279</span>          <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;Sort the Resume Previous list&quot;</span>
<a id="L1280"></a><span class="ln">1280</span>          <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;title&quot;</span> <span class="hljs-string">&quot;Sort the Resume Previous list&quot;</span>
<a id="L1281"></a><span class="ln">1281</span>          <span class="hljs-title">Sink</span>.signal <span class="hljs-title">Signals</span>.<span class="hljs-title">PreviousSort</span> (<span class="hljs-title">UserText</span>.ofString (<span class="hljs-title">PreviousSessionSort</span>.toKey selected))
<a id="L1282"></a><span class="ln">1282</span>          <span class="hljs-title">Ds</span>.bind <span class="hljs-title">Signals</span>.<span class="hljs-title">PreviousSort</span>
<a id="L1283"></a><span class="ln">1283</span>          <span class="hljs-comment">// Read the freshly-selected value directly (not the signal, which</span>
<a id="L1284"></a><span class="ln">1284</span>          <span class="hljs-comment">// data-bind updates asynchronously) — same reasoning as</span>
<a id="L1285"></a><span class="ln">1285</span>          <span class="hljs-comment">// renderThemePicker&#39;s onchange handler.</span>
<a id="L1286"></a><span class="ln">1286</span>          <span class="hljs-title">Ds</span>.onEvent (<span class="hljs-string">&quot;change&quot;</span>, <span class="hljs-string">&quot;var s=event.target.value; @post(&#39;/dashboard/session-picker/sort&#39;, {sort: s})&quot;</span>) ]
<a id="L1287"></a><span class="ln">1287</span>        (<span class="hljs-title">PreviousSessionSort</span>.all
<a id="L1288"></a><span class="ln">1288</span>         <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> order <span class="hljs-symbol">-&gt;</span>
<a id="L1289"></a><span class="ln">1289</span>           <span class="hljs-title">Elem</span>.option
<a id="L1290"></a><span class="ln">1290</span>             ([ <span class="hljs-title">Attr</span>.value (<span class="hljs-title">PreviousSessionSort</span>.toKey order) ]
<a id="L1291"></a><span class="ln">1291</span>              <span class="hljs-symbol">@</span> (<span class="hljs-keyword">match</span> order <span class="hljs-symbol">=</span> selected <span class="hljs-keyword">with</span>
<a id="L1292"></a><span class="ln">1292</span>                 <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;selected&quot;</span> <span class="hljs-string">&quot;selected&quot;</span> ]
<a id="L1293"></a><span class="ln">1293</span>                 <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []))
<a id="L1294"></a><span class="ln">1294</span>             [ textEnc (<span class="hljs-title">PreviousSessionSort</span>.label order) ]))
<a id="L1295"></a><span class="ln">1295</span>    ]
<a id="L1296"></a><span class="ln">1296</span>  
<a id="L1297"></a><span class="ln">1297</span>  <span class="hljs-comment">/// Render the session picker — shown in the main area when no sessions exist.</span>
<a id="L1298"></a><span class="ln">1298</span>  <span class="hljs-comment">/// Takes the &quot;Resume Previous&quot; list&#39;s chosen sort order explicitly; use this</span>
<a id="L1299"></a><span class="ln">1299</span>  <span class="hljs-comment">/// when a specific order is in play (a connection&#39;s own remembered choice).</span>
<a id="L1300"></a><span class="ln">1300</span>  <span class="hljs-comment">/// `renderSessionPicker` below is the Recent-default compat entry point for</span>
<a id="L1301"></a><span class="ln">1301</span>  <span class="hljs-comment">/// callers with no such choice to thread through.</span>
<a id="L1302"></a><span class="ln">1302</span>  <span class="hljs-keyword">let</span> renderSessionPickerSorted (sortOrder<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSessionSort</span>) (previous<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSession</span> list) <span class="hljs-symbol">=</span>
<a id="L1303"></a><span class="ln">1303</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">SessionPicker</span> ] [
<a id="L1304"></a><span class="ln">1304</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;picker-container&quot;</span> ] [
<a id="L1305"></a><span class="ln">1305</span>        <span class="hljs-title">Elem</span>.h2 [] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Start a Session&quot;</span> ]
<a id="L1306"></a><span class="ln">1306</span>        <span class="hljs-title">Elem</span>.p [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;text-align: center; max-width: 500px;&quot;</span> ] [
<a id="L1307"></a><span class="ln">1307</span>          <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Choose how to get started. You can create a new session or resume a previous one.&quot;</span>
<a id="L1308"></a><span class="ln">1308</span>        ]
<a id="L1309"></a><span class="ln">1309</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;picker-options&quot;</span> ] [
<a id="L1310"></a><span class="ln">1310</span>          <span class="hljs-comment">// Option 1: Create in temp directory. This is the single most</span>
<a id="L1311"></a><span class="ln">1311</span>          <span class="hljs-comment">// important control on the first screen a new user sees — it must</span>
<a id="L1312"></a><span class="ln">1312</span>          <span class="hljs-comment">// be a real, keyboard-reachable, screen-reader-visible button, not a</span>
<a id="L1313"></a><span class="ln">1313</span>          <span class="hljs-comment">// bare clickable &lt;div&gt; (sagefs-ux-roast.md &#167;2.1). role=&quot;button&quot; +</span>
<a id="L1314"></a><span class="ln">1314</span>          <span class="hljs-comment">// tabindex give it a place in the tab order and the a11y tree; the</span>
<a id="L1315"></a><span class="ln">1315</span>          <span class="hljs-comment">// keydown handler fires the exact same @post the click does, on</span>
<a id="L1316"></a><span class="ln">1316</span>          <span class="hljs-comment">// Enter or Space, matching native &lt;button&gt; activation keys.</span>
<a id="L1317"></a><span class="ln">1317</span>          <span class="hljs-title">Elem</span>.div
<a id="L1318"></a><span class="ln">1318</span>            [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;picker-card&quot;</span>
<a id="L1319"></a><span class="ln">1319</span>              testid <span class="hljs-string">&quot;quick-start&quot;</span>
<a id="L1320"></a><span class="ln">1320</span>              <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;role&quot;</span> <span class="hljs-string">&quot;button&quot;</span>
<a id="L1321"></a><span class="ln">1321</span>              <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;tabindex&quot;</span> <span class="hljs-string">&quot;0&quot;</span>
<a id="L1322"></a><span class="ln">1322</span>              <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;Quick Start — create a new session in a temporary directory&quot;</span>
<a id="L1323"></a><span class="ln">1323</span>              <span class="hljs-title">Ds</span>.indicator <span class="hljs-title">Signals</span>.<span class="hljs-title">TempLoading</span>
<a id="L1324"></a><span class="ln">1324</span>              <span class="hljs-title">Ds</span>.onClick (<span class="hljs-title">Ds</span>.post <span class="hljs-string">&quot;/dashboard/session/create-temp&quot;</span>)
<a id="L1325"></a><span class="ln">1325</span>              <span class="hljs-title">Sink</span>.onEvent (<span class="hljs-title">DomEvent</span>.<span class="hljs-title">KeyDown</span>, sprintf <span class="hljs-string">&quot;if(event.key===&#39;Enter&#39;||event.key===&#39; &#39;){event.preventDefault();%s}&quot;</span> (<span class="hljs-title">Ds</span>.post <span class="hljs-string">&quot;/dashboard/session/create-temp&quot;</span>)) ]
<a id="L1326"></a><span class="ln">1326</span>            [ <span class="hljs-title">Elem</span>.h3 [] [
<a id="L1327"></a><span class="ln">1327</span>                <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Ds</span>.show <span class="hljs-string">&quot;$tempLoading&quot;</span> ] [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span>) ]
<a id="L1328"></a><span class="ln">1328</span>                <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Ds</span>.show <span class="hljs-string">&quot;!$tempLoading&quot;</span> ] [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Go</span>) ]
<a id="L1329"></a><span class="ln">1329</span>                <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Quick Start&quot;</span> ]
<a id="L1330"></a><span class="ln">1330</span>              <span class="hljs-title">Elem</span>.p [] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Create a new session in a temporary directory. Good for quick experiments and throwaway work.&quot;</span> ] ]
<a id="L1331"></a><span class="ln">1331</span>          <span class="hljs-comment">// Option 2: Create in custom directory</span>
<a id="L1332"></a><span class="ln">1332</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;picker-card&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor: default;&quot;</span> ] [
<a id="L1333"></a><span class="ln">1333</span>            <span class="hljs-title">Elem</span>.h3 [] [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Folder</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;Open Directory&quot;</span>) ]
<a id="L1334"></a><span class="ln">1334</span>            <span class="hljs-title">Elem</span>.p [] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Create a session in a specific directory with your projects.&quot;</span> ]
<a id="L1335"></a><span class="ln">1335</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;picker-form&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.75rem;&quot;</span> ] [
<a id="L1336"></a><span class="ln">1336</span>              <span class="hljs-title">Elem</span>.input
<a id="L1337"></a><span class="ln">1337</span>                [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-input&quot;</span>
<a id="L1338"></a><span class="ln">1338</span>                  <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;min-height: auto; height: 2rem;&quot;</span>
<a id="L1339"></a><span class="ln">1339</span>                  <span class="hljs-title">Ds</span>.bind <span class="hljs-title">Signals</span>.<span class="hljs-title">NewSessionDir</span>
<a id="L1340"></a><span class="ln">1340</span>                  <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;placeholder&quot;</span> (<span class="hljs-title">UserText</span>.ofString workingDirPlaceholder) ]
<a id="L1341"></a><span class="ln">1341</span>              <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; gap: 4px; margin-top: 0.5rem;&quot;</span> ] [
<a id="L1342"></a><span class="ln">1342</span>                <span class="hljs-title">Elem</span>.button
<a id="L1343"></a><span class="ln">1343</span>                  [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-btn&quot;</span>
<a id="L1344"></a><span class="ln">1344</span>                    <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;flex: 1; font-size: 0.857rem;&quot;</span>
<a id="L1345"></a><span class="ln">1345</span>                    <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;Discover — scan this directory for projects&quot;</span>
<a id="L1346"></a><span class="ln">1346</span>                    <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;title&quot;</span> <span class="hljs-string">&quot;Discover — scan this directory for projects&quot;</span>
<a id="L1347"></a><span class="ln">1347</span>                    <span class="hljs-title">Ds</span>.indicator <span class="hljs-title">Signals</span>.<span class="hljs-title">DiscoverLoading</span>
<a id="L1348"></a><span class="ln">1348</span>                    <span class="hljs-title">Ds</span>.attr&#39; (<span class="hljs-string">&quot;disabled&quot;</span>, <span class="hljs-string">&quot;$discoverLoading&quot;</span>)
<a id="L1349"></a><span class="ln">1349</span>                    <span class="hljs-title">Ds</span>.onClick (<span class="hljs-title">Ds</span>.post <span class="hljs-string">&quot;/dashboard/discover-projects&quot;</span>) ]
<a id="L1350"></a><span class="ln">1350</span>                  [ <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Ds</span>.show <span class="hljs-string">&quot;$discoverLoading&quot;</span> ] [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span>) ]
<a id="L1351"></a><span class="ln">1351</span>                    <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Ds</span>.show <span class="hljs-string">&quot;!$discoverLoading&quot;</span> ] [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Search</span>) ]
<a id="L1352"></a><span class="ln">1352</span>                    <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Discover&quot;</span> ]
<a id="L1353"></a><span class="ln">1353</span>                <span class="hljs-title">Elem</span>.button
<a id="L1354"></a><span class="ln">1354</span>                  [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-btn&quot;</span>
<a id="L1355"></a><span class="ln">1355</span>                    <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;flex: 1; font-size: 0.857rem;&quot;</span>
<a id="L1356"></a><span class="ln">1356</span>                    <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;Create — start a new session in this directory&quot;</span>
<a id="L1357"></a><span class="ln">1357</span>                    <span class="hljs-comment">// A disabled control that explains itself beats a dead one:</span>
<a id="L1358"></a><span class="ln">1358</span>                    <span class="hljs-comment">// clicking Create with a blank directory used to patch its</span>
<a id="L1359"></a><span class="ln">1359</span>                    <span class="hljs-comment">// &quot;Working directory is required&quot; error into #eval-result,</span>
<a id="L1360"></a><span class="ln">1360</span>                    <span class="hljs-comment">// which lives inside the Evaluate accordion (closed by</span>
<a id="L1361"></a><span class="ln">1361</span>                    <span class="hljs-comment">// default) — invisible, so the click looked like a dead</span>
<a id="L1362"></a><span class="ln">1362</span>                    <span class="hljs-comment">// button (roast-9 #1). Disable instead; the handler&#39;s own</span>
<a id="L1363"></a><span class="ln">1363</span>                    <span class="hljs-comment">// validation is kept as a backstop below.</span>
<a id="L1364"></a><span class="ln">1364</span>                    <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;title&quot;</span> <span class="hljs-string">&quot;Create — start a new session in this directory (enter a working directory first)&quot;</span>
<a id="L1365"></a><span class="ln">1365</span>                    <span class="hljs-title">Ds</span>.indicator <span class="hljs-title">Signals</span>.<span class="hljs-title">CreateLoading</span>
<a id="L1366"></a><span class="ln">1366</span>                    <span class="hljs-title">Ds</span>.attr&#39; (<span class="hljs-string">&quot;disabled&quot;</span>, <span class="hljs-string">&quot;$createLoading || !$newSessionDir.trim()&quot;</span>)
<a id="L1367"></a><span class="ln">1367</span>                    <span class="hljs-title">Ds</span>.onClick (<span class="hljs-title">Ds</span>.post <span class="hljs-string">&quot;/dashboard/session/create&quot;</span>) ]
<a id="L1368"></a><span class="ln">1368</span>                  [ <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Ds</span>.show <span class="hljs-string">&quot;$createLoading&quot;</span> ] [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span>) ]
<a id="L1369"></a><span class="ln">1369</span>                    <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Ds</span>.show <span class="hljs-string">&quot;!$createLoading&quot;</span> ] [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Add</span>) ]
<a id="L1370"></a><span class="ln">1370</span>                    <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Create&quot;</span> ]
<a id="L1371"></a><span class="ln">1371</span>              ]
<a id="L1372"></a><span class="ln">1372</span>              <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">DiscoveredProjects</span> ] []
<a id="L1373"></a><span class="ln">1373</span>            ]
<a id="L1374"></a><span class="ln">1374</span>          ]
<a id="L1375"></a><span class="ln">1375</span>        ]
<a id="L1376"></a><span class="ln">1376</span>        <span class="hljs-keyword">match</span> previous.<span class="hljs-title">IsEmpty</span> <span class="hljs-keyword">with</span>
<a id="L1377"></a><span class="ln">1377</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1378"></a><span class="ln">1378</span>          <span class="hljs-keyword">let</span> plan <span class="hljs-symbol">=</span> planPreviousSessions <span class="hljs-title">PreviousListCaps</span>.standard sortOrder previous
<a id="L1379"></a><span class="ln">1379</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;picker-previous&quot;</span> ] [
<a id="L1380"></a><span class="ln">1380</span>            <span class="hljs-title">Elem</span>.h3 [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color: var(--fg-blue); margin-bottom: 0.5rem;&quot;</span> ] [
<a id="L1381"></a><span class="ln">1381</span>              textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">List</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;Resume Previous&quot;</span>)
<a id="L1382"></a><span class="ln">1382</span>            ]
<a id="L1383"></a><span class="ln">1383</span>            <span class="hljs-title">Elem</span>.p [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-bottom: 0.5rem;&quot;</span> ] [
<a id="L1384"></a><span class="ln">1384</span>              <span class="hljs-comment">// Both halves of the old copy (&quot;last 90 days&quot;, &quot;configurable&quot;) were untrue:</span>
<a id="L1385"></a><span class="ln">1385</span>              <span class="hljs-comment">// stopped sessions are pruned after 7 days (ManifestPersistence.toManifestState,</span>
<a id="L1386"></a><span class="ln">1386</span>              <span class="hljs-comment">// measured from StoppedAt), the cutoff is hardcoded, and no retention setting</span>
<a id="L1387"></a><span class="ln">1387</span>              <span class="hljs-comment">// exists in SettingsCatalog. A running session is never pruned by age at all.</span>
<a id="L1388"></a><span class="ln">1388</span>              <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Stopped sessions are kept for 7 days.&quot;</span>
<a id="L1389"></a><span class="ln">1389</span>            ]
<a id="L1390"></a><span class="ln">1390</span>            <span class="hljs-comment">// Only rendered when there is more than one entry — with zero or</span>
<a id="L1391"></a><span class="ln">1391</span>            <span class="hljs-comment">// one row, there is nothing a sort order can do (matches the</span>
<a id="L1392"></a><span class="ln">1392</span>            <span class="hljs-comment">// session card&#39;s own project picker, which hides the same way).</span>
<a id="L1393"></a><span class="ln">1393</span>            <span class="hljs-keyword">match</span> previous.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">1</span> <span class="hljs-keyword">with</span>
<a id="L1394"></a><span class="ln">1394</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> renderPreviousSessionSortSelect sortOrder
<a id="L1395"></a><span class="ln">1395</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1396"></a><span class="ln">1396</span>            <span class="hljs-keyword">let</span> renderRow (s<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSession</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L1397"></a><span class="ln">1397</span>              <span class="hljs-comment">// How long ago the session was seen is the browser&#39;s to count (ElapsedClock): a render that read</span>
<a id="L1398"></a><span class="ln">1398</span>              <span class="hljs-comment">// the clock here made the same list of sessions a different string a minute later. The row&#39;s</span>
<a id="L1399"></a><span class="ln">1399</span>              <span class="hljs-comment">// accessible name carries the headline and id only; the age is the visible text beneath it.</span>
<a id="L1400"></a><span class="ln">1400</span>              <span class="hljs-comment">// Headline is the work being resumed (project or directory name),</span>
<a id="L1401"></a><span class="ln">1401</span>              <span class="hljs-comment">// not the session&#39;s bookkeeping id — the id stays visible (it is</span>
<a id="L1402"></a><span class="ln">1402</span>              <span class="hljs-comment">// how the user correlates with logs and the API) but no longer</span>
<a id="L1403"></a><span class="ln">1403</span>              <span class="hljs-comment">// leads the row. A real &lt;button&gt; (not a div+onclick) so the row</span>
<a id="L1404"></a><span class="ln">1404</span>              <span class="hljs-comment">// is keyboard-reachable, Enter/Space-activatable, and gets a</span>
<a id="L1405"></a><span class="ln">1405</span>              <span class="hljs-comment">// focus ring for free — same fix already applied to the Discover</span>
<a id="L1406"></a><span class="ln">1406</span>              <span class="hljs-comment">// results (commit fe8e1f4b).</span>
<a id="L1407"></a><span class="ln">1407</span>              <span class="hljs-keyword">let</span> headline <span class="hljs-symbol">=</span> previousSessionHeadline s
<a id="L1408"></a><span class="ln">1408</span>              <span class="hljs-title">Elem</span>.button
<a id="L1409"></a><span class="ln">1409</span>                [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;picker-session-row&quot;</span>
<a id="L1410"></a><span class="ln">1410</span>                  <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span> (<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;Resume session: %s (id %s)&quot;</span> headline s.<span class="hljs-title">Id</span>))
<a id="L1411"></a><span class="ln">1411</span>                  <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;title&quot;</span> (<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;Resume session: %s (id %s)&quot;</span> headline s.<span class="hljs-title">Id</span>))
<a id="L1412"></a><span class="ln">1412</span>                  <span class="hljs-title">Sink</span>.onClick (<span class="hljs-title">Sink</span>.post (sprintf <span class="hljs-string">&quot;/dashboard/session/resume/%s&quot;</span> s.<span class="hljs-title">Id</span>)) ]
<a id="L1413"></a><span class="ln">1413</span>                [ <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;flex: 1; min-width: 0; text-align: left;&quot;</span> ] [
<a id="L1414"></a><span class="ln">1414</span>                    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;flex-row&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;gap: 0.5rem;&quot;</span> ] [
<a id="L1415"></a><span class="ln">1415</span>                      <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-weight: bold;&quot;</span> ] [ textEnc headline ]
<a id="L1416"></a><span class="ln">1416</span>                    ]
<a id="L1417"></a><span class="ln">1417</span>                    <span class="hljs-keyword">match</span> s.<span class="hljs-title">WorkingDir</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L1418"></a><span class="ln">1418</span>                    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1419"></a><span class="ln">1419</span>                      <span class="hljs-title">Elem</span>.div
<a id="L1420"></a><span class="ln">1420</span>                        [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; color: var(--fg-dim); overflow: hidden; text-overflow: ellipsis; white-space: nowrap;&quot;</span>
<a id="L1421"></a><span class="ln">1421</span>                          <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span>(<span class="hljs-title">UserText</span>.ofString s.<span class="hljs-title">WorkingDir</span>) ]
<a id="L1422"></a><span class="ln">1422</span>                        [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Folder</span>); textEnc s.<span class="hljs-title">WorkingDir</span> ]
<a id="L1423"></a><span class="ln">1423</span>                    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1424"></a><span class="ln">1424</span>                    <span class="hljs-keyword">match</span> s.<span class="hljs-title">Projects</span>.<span class="hljs-title">IsEmpty</span> <span class="hljs-keyword">with</span>
<a id="L1425"></a><span class="ln">1425</span>                    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1426"></a><span class="ln">1426</span>                      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; gap: 4px; margin-top: 2px; flex-wrap: wrap;&quot;</span> ] [
<a id="L1427"></a><span class="ln">1427</span>                        <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> s.<span class="hljs-title">Projects</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span>
<a id="L1428"></a><span class="ln">1428</span>                          <span class="hljs-title">Elem</span>.span
<a id="L1429"></a><span class="ln">1429</span>                            [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;badge&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;background: var(--bg-focus); color: var(--fg-dim);&quot;</span> ]
<a id="L1430"></a><span class="ln">1430</span>                            [ textEnc (<span class="hljs-title">Path</span>.<span class="hljs-title">GetFileName</span> p) ])
<a id="L1431"></a><span class="ln">1431</span>                      ]
<a id="L1432"></a><span class="ln">1432</span>                    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1433"></a><span class="ln">1433</span>                    <span class="hljs-comment">// Bookkeeping — still visible (log/API correlation), no</span>
<a id="L1434"></a><span class="ln">1434</span>                    <span class="hljs-comment">// longer the row&#39;s headline.</span>
<a id="L1435"></a><span class="ln">1435</span>                    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 2px; font-size: 0.857rem;&quot;</span> ] [
<a id="L1436"></a><span class="ln">1436</span>                      textEnc (sprintf <span class="hljs-string">&quot;%s &#183; &quot;</span> s.<span class="hljs-title">Id</span>)
<a id="L1437"></a><span class="ln">1437</span>                      <span class="hljs-keyword">match</span> <span class="hljs-title">Since</span>.ofUtc s.<span class="hljs-title">LastSeen</span> <span class="hljs-keyword">with</span>
<a id="L1438"></a><span class="ln">1438</span>                      <span class="hljs-symbol">|</span> <span class="hljs-title">Since</span>.<span class="hljs-title">At</span> lastSeenMs <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ElapsedClock</span>.span (<span class="hljs-title">ElapsedClock</span>.agoExpr lastSeenMs)
<a id="L1439"></a><span class="ln">1439</span>                      <span class="hljs-symbol">|</span> <span class="hljs-title">Since</span>.<span class="hljs-title">Unknown</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1440"></a><span class="ln">1440</span>                    ]
<a id="L1441"></a><span class="ln">1441</span>                  ]
<a id="L1442"></a><span class="ln">1442</span>                  <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color: var(--fg-blue); font-size: 0.857rem;&quot;</span> ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;▶&quot;</span> ]
<a id="L1443"></a><span class="ln">1443</span>                ]
<a id="L1444"></a><span class="ln">1444</span>            <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> plan.<span class="hljs-title">Shown</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map renderRow
<a id="L1445"></a><span class="ln">1445</span>            <span class="hljs-comment">// The rest are one native disclosure away: a &lt;details&gt; is reachable by Tab, opens on Enter or Space, and says how many</span>
<a id="L1446"></a><span class="ln">1446</span>            <span class="hljs-comment">// rows it holds. It stays open across a morph, so a person scrolling the full list is not snapped shut by the next push.</span>
<a id="L1447"></a><span class="ln">1447</span>            <span class="hljs-keyword">match</span> plan.<span class="hljs-title">Hidden</span>.<span class="hljs-title">IsEmpty</span> <span class="hljs-keyword">with</span>
<a id="L1448"></a><span class="ln">1448</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1449"></a><span class="ln">1449</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1450"></a><span class="ln">1450</span>              <span class="hljs-title">Elem</span>.p
<a id="L1451"></a><span class="ln">1451</span>                [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>
<a id="L1452"></a><span class="ln">1452</span>                  testid <span class="hljs-string">&quot;resume-hidden-sentence&quot;</span>
<a id="L1453"></a><span class="ln">1453</span>                  <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin: 0.5rem 0 0.25rem 0;&quot;</span> ]
<a id="L1454"></a><span class="ln">1454</span>                [ textEnc (previousListHiddenSentence <span class="hljs-title">PreviousListCaps</span>.standard plan) ]
<a id="L1455"></a><span class="ln">1455</span>              <span class="hljs-title">Elem</span>.details
<a id="L1456"></a><span class="ln">1456</span>                [ <span class="hljs-title">Attr</span>.id <span class="hljs-string">&quot;previous-show-all&quot;</span>
<a id="L1457"></a><span class="ln">1457</span>                  <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;picker-previous-more&quot;</span>
<a id="L1458"></a><span class="ln">1458</span>                  testid <span class="hljs-string">&quot;resume-show-all&quot;</span>
<a id="L1459"></a><span class="ln">1459</span>                  <span class="hljs-title">Ds</span>.preserveAttr <span class="hljs-string">&quot;open&quot;</span> ]
<a id="L1460"></a><span class="ln">1460</span>                [ <span class="hljs-title">Elem</span>.summary [] [ textEnc (sprintf <span class="hljs-string">&quot;Show all %d hidden sessions&quot;</span> plan.<span class="hljs-title">Hidden</span>.<span class="hljs-title">Length</span>) ]
<a id="L1461"></a><span class="ln">1461</span>                  <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> plan.<span class="hljs-title">Hidden</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map renderRow ]
<a id="L1462"></a><span class="ln">1462</span>          ]
<a id="L1463"></a><span class="ln">1463</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1464"></a><span class="ln">1464</span>      ]
<a id="L1465"></a><span class="ln">1465</span>    ]
<a id="L1466"></a><span class="ln">1466</span>  
<a id="L1467"></a><span class="ln">1467</span>  <span class="hljs-comment">/// Compat entry point for callers with no per-connection &quot;Resume Previous&quot;</span>
<a id="L1468"></a><span class="ln">1468</span>  <span class="hljs-comment">/// sort choice to thread through — defaults to `Recent` (the default order).</span>
<a id="L1469"></a><span class="ln">1469</span>  <span class="hljs-comment">/// Dashboard.fs&#39;s live push/teardown paths, which DO have a connection&#39;s</span>
<a id="L1470"></a><span class="ln">1470</span>  <span class="hljs-comment">/// remembered choice, call `renderSessionPickerSorted` directly.</span>
<a id="L1471"></a><span class="ln">1471</span>  <span class="hljs-keyword">let</span> renderSessionPicker (previous<span class="hljs-symbol">:</span> <span class="hljs-title">PreviousSession</span> list) <span class="hljs-symbol">=</span>
<a id="L1472"></a><span class="ln">1472</span>    renderSessionPickerSorted <span class="hljs-title">PreviousSessionSort</span>.<span class="hljs-title">Recent</span> previous
<a id="L1473"></a><span class="ln">1473</span>  
<a id="L1474"></a><span class="ln">1474</span>  <span class="hljs-comment">/// Render an empty session picker (hidden — sessions exist).</span>
<a id="L1475"></a><span class="ln">1475</span>  <span class="hljs-keyword">let</span> renderSessionPickerEmpty <span class="hljs-symbol">=</span>
<a id="L1476"></a><span class="ln">1476</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">SessionPicker</span> ] []
<a id="L1477"></a><span class="ln">1477</span>  
<a id="L1478"></a><span class="ln">1478</span>  <span class="hljs-comment">// ── Test Filter Bar (signal-driven, zero-JS filtering) ──────────────</span>
<a id="L1479"></a><span class="ln">1479</span>  
<a id="L1480"></a><span class="ln">1480</span>  <span class="hljs-comment">/// Map TreemapStatus to the signal value used in Ds.show expressions.</span>
<a id="L1481"></a><span class="ln">1481</span>  <span class="hljs-keyword">let</span> treemapStatusToFilterValue (status<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>) <span class="hljs-symbol">=</span>
<a id="L1482"></a><span class="ln">1482</span>    <span class="hljs-keyword">match</span> status <span class="hljs-keyword">with</span>
<a id="L1483"></a><span class="ln">1483</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Passed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;passed&quot;</span>
<a id="L1484"></a><span class="ln">1484</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Failed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;failed&quot;</span>
<a id="L1485"></a><span class="ln">1485</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Running</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;running&quot;</span>
<a id="L1486"></a><span class="ln">1486</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Skipped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;skipped&quot;</span>
<a id="L1487"></a><span class="ln">1487</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Quarantined</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;quarantined&quot;</span>
<a id="L1488"></a><span class="ln">1488</span>  
<a id="L1489"></a><span class="ln">1489</span>  <span class="hljs-comment">/// Render a filter toggle bar for test status filtering.</span>
<a id="L1490"></a><span class="ln">1490</span>  <span class="hljs-comment">/// Uses Datastar signals: clicking a button sets $testFilter, Ds.show on entries filters display.</span>
<a id="L1491"></a><span class="ln">1491</span>  <span class="hljs-keyword">let</span> renderTestFilterBar (entries<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestTreemapEntry</span> array) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L1492"></a><span class="ln">1492</span>    <span class="hljs-keyword">let</span> countByStatus status <span class="hljs-symbol">=</span>
<a id="L1493"></a><span class="ln">1493</span>      entries <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> e.<span class="hljs-title">Status</span> <span class="hljs-symbol">=</span> status) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.length
<a id="L1494"></a><span class="ln">1494</span>    <span class="hljs-keyword">let</span> passedCount <span class="hljs-symbol">=</span> countByStatus <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Passed</span>
<a id="L1495"></a><span class="ln">1495</span>    <span class="hljs-keyword">let</span> failedCount <span class="hljs-symbol">=</span> countByStatus <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Failed</span>
<a id="L1496"></a><span class="ln">1496</span>    <span class="hljs-keyword">let</span> filterBtn (label<span class="hljs-symbol">:</span> string) (value<span class="hljs-symbol">:</span> string) (count<span class="hljs-symbol">:</span> int) (color<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L1497"></a><span class="ln">1497</span>      <span class="hljs-title">Elem</span>.button
<a id="L1498"></a><span class="ln">1498</span>        [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;test-filter-btn&quot;</span>
<a id="L1499"></a><span class="ln">1499</span>          <span class="hljs-title">Sink</span>.onEvent (<span class="hljs-title">DomEvent</span>.<span class="hljs-title">Click</span>, sprintf <span class="hljs-string">&quot;$testFilter = &#39;%s&#39;&quot;</span> value)
<a id="L1500"></a><span class="ln">1500</span>          <span class="hljs-title">Sink</span>.show (sprintf <span class="hljs-string">&quot;$testFilter !== &#39;%s&#39;&quot;</span> value)
<a id="L1501"></a><span class="ln">1501</span>          <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;background:transparent;border:1px solid %s;color:%s;padding:1px 5px;font-size:0.857rem;border-radius:0;cursor:pointer;margin-right:2px;&quot;</span> color color) ]
<a id="L1502"></a><span class="ln">1502</span>        [ textEnc (sprintf <span class="hljs-string">&quot;%s %d&quot;</span> label count) ]
<a id="L1503"></a><span class="ln">1503</span>    <span class="hljs-keyword">let</span> activeBtn (label<span class="hljs-symbol">:</span> string) (value<span class="hljs-symbol">:</span> string) (count<span class="hljs-symbol">:</span> int) (color<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L1504"></a><span class="ln">1504</span>      <span class="hljs-title">Elem</span>.button
<a id="L1505"></a><span class="ln">1505</span>        [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;test-filter-btn test-filter-active&quot;</span>
<a id="L1506"></a><span class="ln">1506</span>          <span class="hljs-title">Ds</span>.onEvent (<span class="hljs-string">&quot;click&quot;</span>, <span class="hljs-string">&quot;$testFilter = &#39;all&#39;&quot;</span>)
<a id="L1507"></a><span class="ln">1507</span>          <span class="hljs-title">Sink</span>.show (sprintf <span class="hljs-string">&quot;$testFilter === &#39;%s&#39;&quot;</span> value)
<a id="L1508"></a><span class="ln">1508</span>          <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;background:%s;color:#fff;padding:1px 5px;font-size:0.857rem;border-radius:0;cursor:pointer;margin-right:2px;border:1px solid %s;&quot;</span> color color) ]
<a id="L1509"></a><span class="ln">1509</span>        [ textEnc (sprintf <span class="hljs-string">&quot;%s %d ✕&quot;</span> label count) ]
<a id="L1510"></a><span class="ln">1510</span>    <span class="hljs-comment">// Running, skipped and quarantined show only when a test is in that state.</span>
<a id="L1511"></a><span class="ln">1511</span>    <span class="hljs-keyword">let</span> whenAny (label<span class="hljs-symbol">:</span> string) (status<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>) (color<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L1512"></a><span class="ln">1512</span>      <span class="hljs-keyword">let</span> value, count <span class="hljs-symbol">=</span> treemapStatusToFilterValue status, countByStatus status
<a id="L1513"></a><span class="ln">1513</span>      <span class="hljs-keyword">match</span> count <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L1514"></a><span class="ln">1514</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> [ filterBtn label value count color; activeBtn label value count color ]
<a id="L1515"></a><span class="ln">1515</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L1516"></a><span class="ln">1516</span>    <span class="hljs-title">Elem</span>.div
<a id="L1517"></a><span class="ln">1517</span>      [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;test-filter-bar&quot;</span>
<a id="L1518"></a><span class="ln">1518</span>        <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display:flex;align-items:center;gap:2px;margin-bottom:4px;flex-wrap:wrap;&quot;</span> ]
<a id="L1519"></a><span class="ln">1519</span>      [ <span class="hljs-keyword">yield</span> <span class="hljs-title">Elem</span>.span
<a id="L1520"></a><span class="ln">1520</span>          [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size:0.857rem;color:var(--fg-dim);margin-right:4px;&quot;</span> ]
<a id="L1521"></a><span class="ln">1521</span>          [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Filter:&quot;</span> ]
<a id="L1522"></a><span class="ln">1522</span>        <span class="hljs-keyword">yield</span> filterBtn <span class="hljs-string">&quot;✓&quot;</span> <span class="hljs-string">&quot;passed&quot;</span> passedCount <span class="hljs-string">&quot;var(--fg-green,#27ae60)&quot;</span>
<a id="L1523"></a><span class="ln">1523</span>        <span class="hljs-keyword">yield</span> activeBtn <span class="hljs-string">&quot;✓&quot;</span> <span class="hljs-string">&quot;passed&quot;</span> passedCount <span class="hljs-string">&quot;var(--fg-green,#27ae60)&quot;</span>
<a id="L1524"></a><span class="ln">1524</span>        <span class="hljs-keyword">yield</span> filterBtn <span class="hljs-string">&quot;✗&quot;</span> <span class="hljs-string">&quot;failed&quot;</span> failedCount <span class="hljs-string">&quot;var(--fg-red,#e74c3c)&quot;</span>
<a id="L1525"></a><span class="ln">1525</span>        <span class="hljs-keyword">yield</span> activeBtn <span class="hljs-string">&quot;✗&quot;</span> <span class="hljs-string">&quot;failed&quot;</span> failedCount <span class="hljs-string">&quot;var(--fg-red,#e74c3c)&quot;</span>
<a id="L1526"></a><span class="ln">1526</span>        <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> whenAny <span class="hljs-string">&quot;⟳&quot;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Running</span> <span class="hljs-string">&quot;var(--fg-blue,#3498db)&quot;</span>
<a id="L1527"></a><span class="ln">1527</span>        <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> whenAny <span class="hljs-string">&quot;⊘&quot;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Skipped</span> <span class="hljs-string">&quot;var(--fg-yellow,#f39c12)&quot;</span>
<a id="L1528"></a><span class="ln">1528</span>        <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> whenAny <span class="hljs-string">&quot;Quarantined&quot;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Quarantined</span> <span class="hljs-string">&quot;var(--fg-magenta,#9b59b6)&quot;</span> ]
<a id="L1529"></a><span class="ln">1529</span>  
<a id="L1530"></a><span class="ln">1530</span>  <span class="hljs-comment">// ── Test Status Grid (one legible cell per test) ───────────────────</span>
<a id="L1531"></a><span class="ln">1531</span>  
<a id="L1532"></a><span class="ln">1532</span>  <span class="hljs-comment">/// The panel&#39;s fixed width, in px. The grid never renders wider than this.</span>
<a id="L1533"></a><span class="ln">1533</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> testStatusGridWidthPx <span class="hljs-symbol">=</span> <span class="hljs-number">320.0</span>
<a id="L1534"></a><span class="ln">1534</span>  <span class="hljs-comment">/// Past this many cells the grid is too tall to read at a glance, so the panel</span>
<a id="L1535"></a><span class="ln">1535</span>  <span class="hljs-comment">/// scrolls instead of drawing an unbounded column.</span>
<a id="L1536"></a><span class="ln">1536</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> testStatusGridMaxHeightPx <span class="hljs-symbol">=</span> <span class="hljs-number">420.0</span>
<a id="L1537"></a><span class="ln">1537</span>  
<a id="L1538"></a><span class="ln">1538</span>  <span class="hljs-comment">/// Map TreemapStatus to the cell&#39;s fill colour.</span>
<a id="L1539"></a><span class="ln">1539</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> testStatusCellColor (status<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>) <span class="hljs-symbol">=</span>
<a id="L1540"></a><span class="ln">1540</span>    <span class="hljs-keyword">match</span> status <span class="hljs-keyword">with</span>
<a id="L1541"></a><span class="ln">1541</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Passed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-green,#27ae60)&quot;</span>
<a id="L1542"></a><span class="ln">1542</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Failed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-red,#e74c3c)&quot;</span>
<a id="L1543"></a><span class="ln">1543</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Running</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-blue,#3498db)&quot;</span>
<a id="L1544"></a><span class="ln">1544</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Skipped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-yellow,#f39c12)&quot;</span>
<a id="L1545"></a><span class="ln">1545</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TreemapStatus</span>.<span class="hljs-title">Quarantined</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-magenta,#9b59b6)&quot;</span>
<a id="L1546"></a><span class="ln">1546</span>  
<a id="L1547"></a><span class="ln">1547</span>  <span class="hljs-comment">/// Human duration for a cell&#39;s tooltip. An untimed test (Running/Skipped, which</span>
<a id="L1548"></a><span class="ln">1548</span>  <span class="hljs-comment">/// `TestTreemap.fromStatusEntries` records as `Timeouts.notRun`) reads &quot;not run&quot;</span>
<a id="L1549"></a><span class="ln">1549</span>  <span class="hljs-comment">/// rather than a misleading &quot;0.00ms&quot;.</span>
<a id="L1550"></a><span class="ln">1550</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> testStatusCellDuration (durationMs<span class="hljs-symbol">:</span> float) <span class="hljs-symbol">=</span>
<a id="L1551"></a><span class="ln">1551</span>    <span class="hljs-keyword">match</span> durationMs <span class="hljs-keyword">with</span>
<a id="L1552"></a><span class="ln">1552</span>    <span class="hljs-symbol">|</span> ms <span class="hljs-keyword">when</span> ms <span class="hljs-symbol">&lt;=</span> <span class="hljs-number">0.0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;not run&quot;</span>
<a id="L1553"></a><span class="ln">1553</span>    <span class="hljs-symbol">|</span> ms <span class="hljs-keyword">when</span> ms <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">1000.0</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%.1fs&quot;</span> (ms <span class="hljs-symbol">/</span> <span class="hljs-number">1000.0</span>)
<a id="L1554"></a><span class="ln">1554</span>    <span class="hljs-symbol">|</span> ms <span class="hljs-keyword">when</span> ms <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">1.0</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%.0fms&quot;</span> ms
<a id="L1555"></a><span class="ln">1555</span>    <span class="hljs-symbol">|</span> ms <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%.2fms&quot;</span> ms
<a id="L1556"></a><span class="ln">1556</span>  
<a id="L1557"></a><span class="ln">1557</span>  <span class="hljs-comment">/// Render one legible cell per test: a uniform grid of square chips coloured by</span>
<a id="L1558"></a><span class="ln">1558</span>  <span class="hljs-comment">/// status.</span>
<a id="L1559"></a><span class="ln">1559</span>  <span class="hljs-comment">///</span>
<a id="L1560"></a><span class="ln">1560</span>  <span class="hljs-comment">/// This replaces a duration-proportional squarified treemap that packed one</span>
<a id="L1561"></a><span class="ln">1561</span>  <span class="hljs-comment">/// rectangle per test into a fixed 320x180 box. Area-scaling collapses cell size</span>
<a id="L1562"></a><span class="ln">1562</span>  <span class="hljs-comment">/// as 1/sqrt(n), so a 14,360-test session rendered ~2x2px specks — and since</span>
<a id="L1563"></a><span class="ln">1563</span>  <span class="hljs-comment">/// untimed tests all carried duration 0, they all had identical area, so the</span>
<a id="L1564"></a><span class="ln">1564</span>  <span class="hljs-comment">/// overwhelming majority of the picture encoded nothing. Every cell here is the</span>
<a id="L1565"></a><span class="ln">1565</span>  <span class="hljs-comment">/// same size instead, floored so it can never collapse, and capped so a short</span>
<a id="L1566"></a><span class="ln">1566</span>  <span class="hljs-comment">/// run is a tidy cluster of chips rather than one huge block. Cells are ordered</span>
<a id="L1567"></a><span class="ln">1567</span>  <span class="hljs-comment">/// worst-first, so a failure is always the first cell and never buried.</span>
<a id="L1568"></a><span class="ln">1568</span>  <span class="hljs-keyword">let</span> renderTestTreemap (entries<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestTreemapEntry</span> array) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L1569"></a><span class="ln">1569</span>    <span class="hljs-keyword">match</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestStatusGrid</span>.layout testStatusGridWidthPx entries <span class="hljs-keyword">with</span>
<a id="L1570"></a><span class="ln">1570</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.div [] []
<a id="L1571"></a><span class="ln">1571</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> grid <span class="hljs-symbol">-&gt;</span>
<a id="L1572"></a><span class="ln">1572</span>      <span class="hljs-keyword">let</span> cell <span class="hljs-symbol">=</span> grid.<span class="hljs-title">CellPx</span>
<a id="L1573"></a><span class="ln">1573</span>      <span class="hljs-comment">// A cell needs ~26x14px before its name is readable; below that only a</span>
<a id="L1574"></a><span class="ln">1574</span>      <span class="hljs-comment">// generous threshold shows a label, so names never render as clipped noise.</span>
<a id="L1575"></a><span class="ln">1575</span>      <span class="hljs-keyword">let</span> showLabel <span class="hljs-symbol">=</span> cell <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">14.0</span>
<a id="L1576"></a><span class="ln">1576</span>      <span class="hljs-keyword">let</span> showDuration <span class="hljs-symbol">=</span> cell <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">24.0</span>
<a id="L1577"></a><span class="ln">1577</span>      <span class="hljs-keyword">let</span> visibleHeight <span class="hljs-symbol">=</span> min grid.<span class="hljs-title">Height</span> testStatusGridMaxHeightPx
<a id="L1578"></a><span class="ln">1578</span>      <span class="hljs-title">Elem</span>.div
<a id="L1579"></a><span class="ln">1579</span>        [ <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;position:relative;width:%.0fpx;height:%.0fpx;border-radius:0;overflow:auto;background:var(--bg-focus,#1a1a1a);margin-top:4px;&quot;</span>
<a id="L1580"></a><span class="ln">1580</span>                  grid.<span class="hljs-title">Width</span> visibleHeight) ]
<a id="L1581"></a><span class="ln">1581</span>        [ <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> grid.<span class="hljs-title">Cells</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> c <span class="hljs-symbol">-&gt;</span>
<a id="L1582"></a><span class="ln">1582</span>            <span class="hljs-keyword">let</span> bgColor <span class="hljs-symbol">=</span> testStatusCellColor c.<span class="hljs-title">Entry</span>.<span class="hljs-title">Status</span>
<a id="L1583"></a><span class="ln">1583</span>            <span class="hljs-keyword">let</span> durationLabel <span class="hljs-symbol">=</span> testStatusCellDuration c.<span class="hljs-title">Entry</span>.<span class="hljs-title">DurationMs</span>
<a id="L1584"></a><span class="ln">1584</span>            <span class="hljs-comment">// The state in words as well as colour: the filter value is that word.</span>
<a id="L1585"></a><span class="ln">1585</span>            <span class="hljs-keyword">let</span> statusFilter <span class="hljs-symbol">=</span> treemapStatusToFilterValue c.<span class="hljs-title">Entry</span>.<span class="hljs-title">Status</span>
<a id="L1586"></a><span class="ln">1586</span>            <span class="hljs-keyword">let</span> title <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;%s — %s, %s&quot;</span> c.<span class="hljs-title">Entry</span>.<span class="hljs-title">DisplayName</span> statusFilter durationLabel
<a id="L1587"></a><span class="ln">1587</span>            <span class="hljs-keyword">let</span> left <span class="hljs-symbol">=</span> float c.<span class="hljs-title">Column</span> <span class="hljs-symbol">*</span> cell
<a id="L1588"></a><span class="ln">1588</span>            <span class="hljs-keyword">let</span> top <span class="hljs-symbol">=</span> float c.<span class="hljs-title">Row</span> <span class="hljs-symbol">*</span> cell
<a id="L1589"></a><span class="ln">1589</span>            <span class="hljs-title">Elem</span>.div
<a id="L1590"></a><span class="ln">1590</span>              [ <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;position:absolute;left:%.2fpx;top:%.2fpx;width:%.2fpx;height:%.2fpx;background:%s;border-radius:1px;overflow:hidden;box-sizing:border-box;&quot;</span>
<a id="L1591"></a><span class="ln">1591</span>                  left top cell cell bgColor)
<a id="L1592"></a><span class="ln">1592</span>                <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span>(<span class="hljs-title">UserText</span>.ofString title)
<a id="L1593"></a><span class="ln">1593</span>                <span class="hljs-title">Sink</span>.show (sprintf <span class="hljs-string">&quot;$testFilter === &#39;all&#39; || $testFilter === &#39;%s&#39;&quot;</span> statusFilter) ]
<a id="L1594"></a><span class="ln">1594</span>              [ <span class="hljs-keyword">match</span> showLabel <span class="hljs-keyword">with</span>
<a id="L1595"></a><span class="ln">1595</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1596"></a><span class="ln">1596</span>                  <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size:0.857rem;color:#fff;padding:1px 2px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;line-height:1.1;&quot;</span> ] [
<a id="L1597"></a><span class="ln">1597</span>                    textEnc c.<span class="hljs-title">Entry</span>.<span class="hljs-title">DisplayName</span>
<a id="L1598"></a><span class="ln">1598</span>                  ]
<a id="L1599"></a><span class="ln">1599</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1600"></a><span class="ln">1600</span>                <span class="hljs-keyword">match</span> showDuration <span class="hljs-keyword">with</span>
<a id="L1601"></a><span class="ln">1601</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1602"></a><span class="ln">1602</span>                  <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size:0.857rem;color:rgba(255,255,255,0.7);padding:0 2px;line-height:1;&quot;</span> ] [
<a id="L1603"></a><span class="ln">1603</span>                    textEnc durationLabel
<a id="L1604"></a><span class="ln">1604</span>                  ]
<a id="L1605"></a><span class="ln">1605</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> () ]) ]
<a id="L1606"></a><span class="ln">1606</span>  
<a id="L1607"></a><span class="ln">1607</span>  <span class="hljs-comment">// ── Coverage Treemap (WinDirStat/WizTree-style: solution → project → file → symbol) ──</span>
<a id="L1608"></a><span class="ln">1608</span>  
<a id="L1609"></a><span class="ln">1609</span>  <span class="hljs-comment">/// Locked color legend: green = pass (a passing test covers it), red = fail</span>
<a id="L1610"></a><span class="ln">1610</span>  <span class="hljs-comment">/// (a failing test touches it), grey = none (the gap — nothing exercises</span>
<a id="L1611"></a><span class="ln">1611</span>  <span class="hljs-comment">/// it), amber = running (in flight, no verdict yet).</span>
<a id="L1612"></a><span class="ln">1612</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> coverageStatusColor (status<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">CoverageStatus</span>) <span class="hljs-symbol">=</span>
<a id="L1613"></a><span class="ln">1613</span>    <span class="hljs-keyword">match</span> status <span class="hljs-keyword">with</span>
<a id="L1614"></a><span class="ln">1614</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Covered</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-green,#27ae60)&quot;</span>
<a id="L1615"></a><span class="ln">1615</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Failed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-red,#e74c3c)&quot;</span>
<a id="L1616"></a><span class="ln">1616</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Running</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-yellow,#f39c12)&quot;</span>
<a id="L1617"></a><span class="ln">1617</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Uncovered</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-dim,#666)&quot;</span>
<a id="L1618"></a><span class="ln">1618</span>  
<a id="L1619"></a><span class="ln">1619</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> coverageStatusLabel (status<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">CoverageStatus</span>) <span class="hljs-symbol">=</span>
<a id="L1620"></a><span class="ln">1620</span>    <span class="hljs-keyword">match</span> status <span class="hljs-keyword">with</span>
<a id="L1621"></a><span class="ln">1621</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Covered</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;pass&quot;</span>
<a id="L1622"></a><span class="ln">1622</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Failed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;fail&quot;</span>
<a id="L1623"></a><span class="ln">1623</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Running</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;running&quot;</span>
<a id="L1624"></a><span class="ln">1624</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Uncovered</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;none&quot;</span>
<a id="L1625"></a><span class="ln">1625</span>  
<a id="L1626"></a><span class="ln">1626</span>  <span class="hljs-comment">/// A single-quoted JS string literal for splicing a node id into a Datastar</span>
<a id="L1627"></a><span class="ln">1627</span>  <span class="hljs-comment">/// expression. The expression still goes through a `Sink` that attribute-encodes it.</span>
<a id="L1628"></a><span class="ln">1628</span>  <span class="hljs-keyword">let</span> jsStringLiteral (s<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> <span class="hljs-title">Sink</span>.jsArg (<span class="hljs-title">UserText</span>.ofString s)
<a id="L1629"></a><span class="ln">1629</span>  
<a id="L1630"></a><span class="ln">1630</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> coveragePercent (probeCount<span class="hljs-symbol">:</span> int) (coveredCount<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L1631"></a><span class="ln">1631</span>    <span class="hljs-keyword">match</span> probeCount <span class="hljs-keyword">with</span>
<a id="L1632"></a><span class="ln">1632</span>    <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">0.0</span>
<a id="L1633"></a><span class="ln">1633</span>    <span class="hljs-symbol">|</span> n <span class="hljs-symbol">-&gt;</span> float coveredCount <span class="hljs-symbol">/</span> float n <span class="hljs-symbol">*</span> <span class="hljs-number">100.0</span>
<a id="L1634"></a><span class="ln">1634</span>  
<a id="L1635"></a><span class="ln">1635</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> coverageLegendSwatch (label<span class="hljs-symbol">:</span> string) (color<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L1636"></a><span class="ln">1636</span>    <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display:inline-flex;align-items:center;gap:2px;&quot;</span> ] [
<a id="L1637"></a><span class="ln">1637</span>      <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;display:inline-block;width:8px;height:8px;background:%s;&quot;</span> color) ] []
<a id="L1638"></a><span class="ln">1638</span>      textEnc label
<a id="L1639"></a><span class="ln">1639</span>    ]
<a id="L1640"></a><span class="ln">1640</span>  
<a id="L1641"></a><span class="ln">1641</span>  <span class="hljs-comment">/// Render one drill level (root, a project, a file, or a symbol) plus every</span>
<a id="L1642"></a><span class="ln">1642</span>  <span class="hljs-comment">/// descendant level, as sibling `&lt;div&gt;`s gated by the per-session drill</span>
<a id="L1643"></a><span class="ln">1643</span>  <span class="hljs-comment">/// signal — clicking a packed region sets the signal to that region&#39;s `Id`,</span>
<a id="L1644"></a><span class="ln">1644</span>  <span class="hljs-comment">/// so switching the visible level is a zero-round-trip client update (the</span>
<a id="L1645"></a><span class="ln">1645</span>  <span class="hljs-comment">/// same &quot;signal-driven, zero-JS filtering&quot; pattern as `renderTestFilterBar`</span>
<a id="L1646"></a><span class="ln">1646</span>  <span class="hljs-comment">/// above). The root level shows by default (`!$signal`) since no drill has</span>
<a id="L1647"></a><span class="ln">1647</span>  <span class="hljs-comment">/// happened yet; every other level shows only on an exact id match — this</span>
<a id="L1648"></a><span class="ln">1648</span>  <span class="hljs-comment">/// is what lets the signal morph-survive with no `Ds.attr&#39;` rebind needed:</span>
<a id="L1649"></a><span class="ln">1649</span>  <span class="hljs-comment">/// `Ds.show` is re-evaluated live from the client-side signal store on every</span>
<a id="L1650"></a><span class="ln">1650</span>  <span class="hljs-comment">/// render, so a server morph can never reset &quot;where am I&quot; client state.</span>
<a id="L1651"></a><span class="ln">1651</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> <span class="hljs-keyword">private</span> renderCoverageLevels
<a id="L1652"></a><span class="ln">1652</span>    (drillSignal<span class="hljs-symbol">:</span> string)
<a id="L1653"></a><span class="ln">1653</span>    (width<span class="hljs-symbol">:</span> float)
<a id="L1654"></a><span class="ln">1654</span>    (height<span class="hljs-symbol">:</span> float)
<a id="L1655"></a><span class="ln">1655</span>    (parentId<span class="hljs-symbol">:</span> string option)
<a id="L1656"></a><span class="ln">1656</span>    (node<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">CoverageTreemapNode</span>)
<a id="L1657"></a><span class="ln">1657</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> list <span class="hljs-symbol">=</span>
<a id="L1658"></a><span class="ln">1658</span>    <span class="hljs-keyword">let</span> idJs <span class="hljs-symbol">=</span> jsStringLiteral node.<span class="hljs-title">Id</span>
<a id="L1659"></a><span class="ln">1659</span>    <span class="hljs-keyword">let</span> showExpr <span class="hljs-symbol">=</span>
<a id="L1660"></a><span class="ln">1660</span>      <span class="hljs-keyword">match</span> parentId <span class="hljs-keyword">with</span>
<a id="L1661"></a><span class="ln">1661</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;!$%s || $%s === %s&quot;</span> drillSignal drillSignal idJs
<a id="L1662"></a><span class="ln">1662</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;$%s === %s&quot;</span> drillSignal idJs
<a id="L1663"></a><span class="ln">1663</span>    <span class="hljs-keyword">let</span> backLink <span class="hljs-symbol">=</span>
<a id="L1664"></a><span class="ln">1664</span>      <span class="hljs-keyword">match</span> parentId <span class="hljs-keyword">with</span>
<a id="L1665"></a><span class="ln">1665</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.div [] []
<a id="L1666"></a><span class="ln">1666</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> pid <span class="hljs-symbol">-&gt;</span>
<a id="L1667"></a><span class="ln">1667</span>        <span class="hljs-title">Elem</span>.div
<a id="L1668"></a><span class="ln">1668</span>          [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor:pointer;font-size:0.857rem;color:var(--fg-blue);margin-bottom:2px;user-select:none;&quot;</span>
<a id="L1669"></a><span class="ln">1669</span>            <span class="hljs-title">Sink</span>.onEvent (<span class="hljs-title">DomEvent</span>.<span class="hljs-title">Click</span>, sprintf <span class="hljs-string">&quot;$%s = %s&quot;</span> drillSignal (jsStringLiteral pid)) ]
<a id="L1670"></a><span class="ln">1670</span>          [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;← back&quot;</span> ]
<a id="L1671"></a><span class="ln">1671</span>    <span class="hljs-keyword">let</span> body <span class="hljs-symbol">=</span>
<a id="L1672"></a><span class="ln">1672</span>      <span class="hljs-keyword">match</span> node.<span class="hljs-title">Children</span> <span class="hljs-keyword">with</span>
<a id="L1673"></a><span class="ln">1673</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L1674"></a><span class="ln">1674</span>        <span class="hljs-comment">// Leaf — nothing further to drill into; show its own detail.</span>
<a id="L1675"></a><span class="ln">1675</span>        <span class="hljs-keyword">let</span> pct <span class="hljs-symbol">=</span> coveragePercent node.<span class="hljs-title">ProbeCount</span> node.<span class="hljs-title">CoveredCount</span>
<a id="L1676"></a><span class="ln">1676</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;padding:4px 2px;font-size:0.857rem;&quot;</span> ] [
<a id="L1677"></a><span class="ln">1677</span>          <span class="hljs-title">Elem</span>.div
<a id="L1678"></a><span class="ln">1678</span>            [ <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;font-weight:bold;color:%s;&quot;</span> (coverageStatusColor node.<span class="hljs-title">Status</span>)) ]
<a id="L1679"></a><span class="ln">1679</span>            [ textEnc node.<span class="hljs-title">Name</span> ]
<a id="L1680"></a><span class="ln">1680</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span> ] [
<a id="L1681"></a><span class="ln">1681</span>            textEnc (sprintf <span class="hljs-string">&quot;%s — %d/%d probes (%.0f%%)&quot;</span> (coverageStatusLabel node.<span class="hljs-title">Status</span>) node.<span class="hljs-title">CoveredCount</span> node.<span class="hljs-title">ProbeCount</span> pct)
<a id="L1682"></a><span class="ln">1682</span>          ]
<a id="L1683"></a><span class="ln">1683</span>        ]
<a id="L1684"></a><span class="ln">1684</span>      <span class="hljs-symbol">|</span> children <span class="hljs-symbol">-&gt;</span>
<a id="L1685"></a><span class="ln">1685</span>        <span class="hljs-keyword">let</span> rects <span class="hljs-symbol">=</span>
<a id="L1686"></a><span class="ln">1686</span>          <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">CoverageTreemapNode</span>.layoutChildren
<a id="L1687"></a><span class="ln">1687</span>            { <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">Rect</span>.<span class="hljs-title">X</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0.0</span>; <span class="hljs-title">Y</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0.0</span>; <span class="hljs-title">W</span> <span class="hljs-symbol">=</span> width; <span class="hljs-title">H</span> <span class="hljs-symbol">=</span> height } node
<a id="L1688"></a><span class="ln">1688</span>        <span class="hljs-title">Elem</span>.div
<a id="L1689"></a><span class="ln">1689</span>          [ <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;position:relative;width:%.0fpx;height:%.0fpx;background:var(--bg-focus,#1a1a1a);overflow:hidden;&quot;</span> width height) ]
<a id="L1690"></a><span class="ln">1690</span>          [ <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> rects <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (child, r) <span class="hljs-symbol">-&gt;</span>
<a id="L1691"></a><span class="ln">1691</span>              <span class="hljs-keyword">let</span> color <span class="hljs-symbol">=</span> coverageStatusColor child.<span class="hljs-title">Status</span>
<a id="L1692"></a><span class="ln">1692</span>              <span class="hljs-keyword">let</span> pct <span class="hljs-symbol">=</span> coveragePercent child.<span class="hljs-title">ProbeCount</span> child.<span class="hljs-title">CoveredCount</span>
<a id="L1693"></a><span class="ln">1693</span>              <span class="hljs-keyword">let</span> title <span class="hljs-symbol">=</span>
<a id="L1694"></a><span class="ln">1694</span>                sprintf <span class="hljs-string">&quot;%s — %s (%d/%d probes, %.0f%%)&quot;</span>
<a id="L1695"></a><span class="ln">1695</span>                  child.<span class="hljs-title">Name</span> (coverageStatusLabel child.<span class="hljs-title">Status</span>) child.<span class="hljs-title">CoveredCount</span> child.<span class="hljs-title">ProbeCount</span> pct
<a id="L1696"></a><span class="ln">1696</span>              <span class="hljs-keyword">let</span> showLabel <span class="hljs-symbol">=</span> r.<span class="hljs-title">W</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">26.0</span> <span class="hljs-symbol">&amp;&amp;</span> r.<span class="hljs-title">H</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">14.0</span>
<a id="L1697"></a><span class="ln">1697</span>              <span class="hljs-title">Elem</span>.div
<a id="L1698"></a><span class="ln">1698</span>                [ <span class="hljs-title">Attr</span>.style
<a id="L1699"></a><span class="ln">1699</span>                    (sprintf
<a id="L1700"></a><span class="ln">1700</span>                      <span class="hljs-string">&quot;position:absolute;left:%.1fpx;top:%.1fpx;width:%.1fpx;height:%.1fpx;background:%s;opacity:0.85;border:0.5px solid rgba(0,0,0,0.3);overflow:hidden;box-sizing:border-box;cursor:pointer;&quot;</span>
<a id="L1701"></a><span class="ln">1701</span>                      r.<span class="hljs-title">X</span> r.<span class="hljs-title">Y</span> r.<span class="hljs-title">W</span> r.<span class="hljs-title">H</span> color)
<a id="L1702"></a><span class="ln">1702</span>                  <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span>(<span class="hljs-title">UserText</span>.ofString title)
<a id="L1703"></a><span class="ln">1703</span>                  <span class="hljs-title">Sink</span>.onEvent (<span class="hljs-title">DomEvent</span>.<span class="hljs-title">Click</span>, sprintf <span class="hljs-string">&quot;$%s = %s&quot;</span> drillSignal (jsStringLiteral child.<span class="hljs-title">Id</span>)) ]
<a id="L1704"></a><span class="ln">1704</span>                [ <span class="hljs-keyword">match</span> showLabel <span class="hljs-keyword">with</span>
<a id="L1705"></a><span class="ln">1705</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1706"></a><span class="ln">1706</span>                    <span class="hljs-title">Elem</span>.div
<a id="L1707"></a><span class="ln">1707</span>                      [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size:0.857rem;color:#fff;padding:1px 2px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;line-height:1.1;&quot;</span> ]
<a id="L1708"></a><span class="ln">1708</span>                      [ textEnc child.<span class="hljs-title">Name</span> ]
<a id="L1709"></a><span class="ln">1709</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> () ]) ]
<a id="L1710"></a><span class="ln">1710</span>    <span class="hljs-keyword">let</span> levelDiv <span class="hljs-symbol">=</span> <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Sink</span>.show showExpr ] [ backLink; body ]
<a id="L1711"></a><span class="ln">1711</span>    <span class="hljs-keyword">let</span> childLevels <span class="hljs-symbol">=</span>
<a id="L1712"></a><span class="ln">1712</span>      node.<span class="hljs-title">Children</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect (renderCoverageLevels drillSignal width height (<span class="hljs-title">Some</span> node.<span class="hljs-title">Id</span>))
<a id="L1713"></a><span class="ln">1713</span>    levelDiv <span class="hljs-symbol">::</span> childLevels
<a id="L1714"></a><span class="ln">1714</span>  
<a id="L1715"></a><span class="ln">1715</span>  <span class="hljs-comment">/// Render the coverage drill-down treemap panel for one session: a locked</span>
<a id="L1716"></a><span class="ln">1716</span>  <span class="hljs-comment">/// color legend plus every drill level (only one visible at a time, per</span>
<a id="L1717"></a><span class="ln">1717</span>  <span class="hljs-comment">/// `renderCoverageLevels`). `sid` scopes the drill signal per session card</span>
<a id="L1718"></a><span class="ln">1718</span>  <span class="hljs-comment">/// so multiple open panels never fight over one signal.</span>
<a id="L1719"></a><span class="ln">1719</span>  <span class="hljs-keyword">let</span> renderCoverageTreemap (sid<span class="hljs-symbol">:</span> string) (root<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">CoverageTreemapNode</span> option) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L1720"></a><span class="ln">1720</span>    <span class="hljs-keyword">match</span> root <span class="hljs-keyword">with</span>
<a id="L1721"></a><span class="ln">1721</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.div [] []
<a id="L1722"></a><span class="ln">1722</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> root <span class="hljs-keyword">when</span> root.<span class="hljs-title">ProbeCount</span> <span class="hljs-symbol">=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.div [] []
<a id="L1723"></a><span class="ln">1723</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> root <span class="hljs-symbol">-&gt;</span>
<a id="L1724"></a><span class="ln">1724</span>      <span class="hljs-keyword">let</span> drillSignal <span class="hljs-symbol">=</span> signalIdent (sprintf <span class="hljs-string">&quot;coverageDrill_%s&quot;</span> sid)
<a id="L1725"></a><span class="ln">1725</span>      <span class="hljs-keyword">let</span> legend <span class="hljs-symbol">=</span>
<a id="L1726"></a><span class="ln">1726</span>        <span class="hljs-title">Elem</span>.div
<a id="L1727"></a><span class="ln">1727</span>          [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display:flex;gap:6px;align-items:center;font-size:0.857rem;color:var(--fg-dim);margin-bottom:4px;flex-wrap:wrap;&quot;</span> ]
<a id="L1728"></a><span class="ln">1728</span>          [ <span class="hljs-title">Elem</span>.span [] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Legend:&quot;</span> ]
<a id="L1729"></a><span class="ln">1729</span>            coverageLegendSwatch <span class="hljs-string">&quot;pass&quot;</span> (coverageStatusColor <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Covered</span>)
<a id="L1730"></a><span class="ln">1730</span>            coverageLegendSwatch <span class="hljs-string">&quot;fail&quot;</span> (coverageStatusColor <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Failed</span>)
<a id="L1731"></a><span class="ln">1731</span>            coverageLegendSwatch <span class="hljs-string">&quot;running&quot;</span> (coverageStatusColor <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Running</span>)
<a id="L1732"></a><span class="ln">1732</span>            coverageLegendSwatch <span class="hljs-string">&quot;none&quot;</span> (coverageStatusColor <span class="hljs-title">Features</span>.<span class="hljs-title">Treemap</span>.<span class="hljs-title">CoverageStatus</span>.<span class="hljs-title">Uncovered</span>) ]
<a id="L1733"></a><span class="ln">1733</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;overflow-x:auto;&quot;</span> ] [
<a id="L1734"></a><span class="ln">1734</span>        legend
<a id="L1735"></a><span class="ln">1735</span>        <span class="hljs-title">Elem</span>.div [] (renderCoverageLevels drillSignal <span class="hljs-number">300.0</span> <span class="hljs-number">160.0</span> <span class="hljs-title">None</span> root)
<a id="L1736"></a><span class="ln">1736</span>      ]
<a id="L1737"></a><span class="ln">1737</span>  
<a id="L1738"></a><span class="ln">1738</span>  <span class="hljs-comment">/// Render per-session bound values explorer (collapsible, with values)</span>
<a id="L1739"></a><span class="ln">1739</span>  <span class="hljs-keyword">let</span> renderBindingExplorer (bindings<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">BindingExplorer</span>.<span class="hljs-title">BindingInfo</span> array) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L1740"></a><span class="ln">1740</span>    <span class="hljs-keyword">match</span> bindings.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L1741"></a><span class="ln">1741</span>    <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.div [] []
<a id="L1742"></a><span class="ln">1742</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1743"></a><span class="ln">1743</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; max-height: 200px; overflow-y: auto;&quot;</span> ] [
<a id="L1744"></a><span class="ln">1744</span>        <span class="hljs-keyword">for</span> b <span class="hljs-keyword">in</span> bindings <span class="hljs-keyword">do</span>
<a id="L1745"></a><span class="ln">1745</span>          <span class="hljs-title">Elem</span>.div
<a id="L1746"></a><span class="ln">1746</span>            [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display:flex;align-items:baseline;gap:0.4em;padding:2px 0;border-bottom:1px solid var(--border-normal,#333);&quot;</span> ]
<a id="L1747"></a><span class="ln">1747</span>            [ <span class="hljs-title">Elem</span>.code
<a id="L1748"></a><span class="ln">1748</span>                [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color:var(--fg-cyan,#56b6c2);font-weight:bold;white-space:nowrap;font-size:0.857rem;&quot;</span> ]
<a id="L1749"></a><span class="ln">1749</span>                [ textEnc b.<span class="hljs-title">Name</span> ]
<a id="L1750"></a><span class="ln">1750</span>              <span class="hljs-title">Elem</span>.span
<a id="L1751"></a><span class="ln">1751</span>                [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color:var(--fg-dim,#666);font-size:0.857rem;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;&quot;</span> ]
<a id="L1752"></a><span class="ln">1752</span>                [ textEnc (sprintf <span class="hljs-string">&quot;: %s&quot;</span> b.<span class="hljs-title">TypeSig</span>) ]
<a id="L1753"></a><span class="ln">1753</span>              <span class="hljs-keyword">match</span> b.<span class="hljs-title">Value</span> <span class="hljs-keyword">with</span>
<a id="L1754"></a><span class="ln">1754</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> v <span class="hljs-symbol">-&gt;</span>
<a id="L1755"></a><span class="ln">1755</span>                <span class="hljs-title">Elem</span>.span
<a id="L1756"></a><span class="ln">1756</span>                  [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color:var(--fg-green,#98c379);font-size:0.857rem;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;max-width:120px;&quot;</span>
<a id="L1757"></a><span class="ln">1757</span>                    <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span>(<span class="hljs-title">UserText</span>.ofString v) ]
<a id="L1758"></a><span class="ln">1758</span>                  [ textEnc (sprintf <span class="hljs-string">&quot;= %s&quot;</span> v) ]
<a id="L1759"></a><span class="ln">1759</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1760"></a><span class="ln">1760</span>              <span class="hljs-keyword">match</span> b.<span class="hljs-title">ReferencedIn</span>.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L1761"></a><span class="ln">1761</span>              <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1762"></a><span class="ln">1762</span>              <span class="hljs-symbol">|</span> n <span class="hljs-symbol">-&gt;</span>
<a id="L1763"></a><span class="ln">1763</span>                <span class="hljs-title">Elem</span>.span
<a id="L1764"></a><span class="ln">1764</span>                  [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color:var(--fg-yellow,#e5c07b);font-size:0.857rem;white-space:nowrap;&quot;</span> ]
<a id="L1765"></a><span class="ln">1765</span>                  [ textEnc (sprintf <span class="hljs-string">&quot;→%d&quot;</span> n) ] ]
<a id="L1766"></a><span class="ln">1766</span>      ]
<a id="L1767"></a><span class="ln">1767</span>  
<a id="L1768"></a><span class="ln">1768</span>  <span class="hljs-comment">/// The first `file(line,col)` a build-failure reason names, so the chip can say where the build</span>
<a id="L1769"></a><span class="ln">1769</span>  <span class="hljs-comment">/// broke without carrying the whole compiler output. None when the reason names no location.</span>
<a id="L1770"></a><span class="ln">1770</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> firstErrorLocation (reason<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L1771"></a><span class="ln">1771</span>    <span class="hljs-keyword">let</span> m <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>.<span class="hljs-title">Regex</span>.<span class="hljs-title">Match</span>(reason, <span class="hljs-string">@&quot;\S+\(\d+,\d+\)&quot;</span>)
<a id="L1772"></a><span class="ln">1772</span>    <span class="hljs-keyword">match</span> m.<span class="hljs-title">Success</span> <span class="hljs-keyword">with</span>
<a id="L1773"></a><span class="ln">1773</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> m.<span class="hljs-title">Value</span>
<a id="L1774"></a><span class="ln">1774</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L1775"></a><span class="ln">1775</span>  
<a id="L1776"></a><span class="ln">1776</span>  <span class="hljs-comment">/// The compact chip for an app state whose full sentence is a diagnostic wall, or None for a state</span>
<a id="L1777"></a><span class="ln">1777</span>  <span class="hljs-comment">/// whose sentence is already one line (those render it directly, without a disclosure).</span>
<a id="L1778"></a><span class="ln">1778</span>  <span class="hljs-keyword">let</span> appChipText (app<span class="hljs-symbol">:</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>) <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L1779"></a><span class="ln">1779</span>    <span class="hljs-keyword">match</span> app <span class="hljs-keyword">with</span>
<a id="L1780"></a><span class="ln">1780</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">BuildFailed</span> (_, reason, _, _) <span class="hljs-symbol">-&gt;</span>
<a id="L1781"></a><span class="ln">1781</span>      <span class="hljs-keyword">match</span> firstErrorLocation reason <span class="hljs-keyword">with</span>
<a id="L1782"></a><span class="ln">1782</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> at <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> (sprintf <span class="hljs-string">&quot;Build failed: %s&quot;</span> at)
<a id="L1783"></a><span class="ln">1783</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;Build failed&quot;</span>
<a id="L1784"></a><span class="ln">1784</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">CouldNotStart</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;Could not start&quot;</span>
<a id="L1785"></a><span class="ln">1785</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">LostTrack</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;Lost track of the app&quot;</span>
<a id="L1786"></a><span class="ln">1786</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">RestartRequired</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> <span class="hljs-string">&quot;Restart required&quot;</span>
<a id="L1787"></a><span class="ln">1787</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">NotRunning</span>
<a id="L1788"></a><span class="ln">1788</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">Starting</span> _
<a id="L1789"></a><span class="ln">1789</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">Running</span> _
<a id="L1790"></a><span class="ln">1790</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">Exited</span> _
<a id="L1791"></a><span class="ln">1791</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">Crashed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L1792"></a><span class="ln">1792</span>  
<a id="L1793"></a><span class="ln">1793</span>  <span class="hljs-comment">/// One line of card state as a compact chip with the full text a disclosure away. The chip states</span>
<a id="L1794"></a><span class="ln">1794</span>  <span class="hljs-comment">/// the fact in the line&#39;s own words and colours; the disclosure body carries the whole string the</span>
<a id="L1795"></a><span class="ln">1795</span>  <span class="hljs-comment">/// Core built, so the sentence is never dropped and a click reads all of it.</span>
<a id="L1796"></a><span class="ln">1796</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> cardStateDisclosure (signalName<span class="hljs-symbol">:</span> string) (chip<span class="hljs-symbol">:</span> string) (full<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L1797"></a><span class="ln">1797</span>    signalDetails signalName [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;card-state-disclosure&quot;</span> ] [
<a id="L1798"></a><span class="ln">1798</span>      <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;card-state-chip&quot;</span> ] [ textEnc chip ]
<a id="L1799"></a><span class="ln">1799</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;card-state-full&quot;</span> ] [ textEnc full ]
<a id="L1800"></a><span class="ln">1800</span>    ]
<a id="L1801"></a><span class="ln">1801</span>  
<a id="L1802"></a><span class="ln">1802</span>  <span class="hljs-comment">/// Render the &quot;◐ Stopping session id:[id]...&quot; card that replaces a session&#39;s</span>
<a id="L1803"></a><span class="ln">1803</span>  <span class="hljs-comment">/// display card while it unloads/disposes/purges itself.</span>
<a id="L1804"></a><span class="ln">1804</span>  <span class="hljs-comment">/// Shares the session-card-&lt;id&gt; DOM id with the card in renderSessions so</span>
<a id="L1805"></a><span class="ln">1805</span>  <span class="hljs-comment">/// Datastar morphs the card in place. The stop POST patches this card at once and the sidebar draws the</span>
<a id="L1806"></a><span class="ln">1806</span>  <span class="hljs-comment">/// same card for every session the daemon has registered as going down (`ParsedSession.Teardown`), so a</span>
<a id="L1807"></a><span class="ln">1807</span>  <span class="hljs-comment">/// stream push computed around the click cannot put the live buttons back.</span>
<a id="L1808"></a><span class="ln">1808</span>  <span class="hljs-keyword">let</span> renderTeardownCard (teardown<span class="hljs-symbol">:</span> <span class="hljs-title">Teardown</span>) (sessionId<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>) <span class="hljs-symbol">=</span>
<a id="L1809"></a><span class="ln">1809</span>    <span class="hljs-keyword">let</span> sid <span class="hljs-symbol">=</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sessionId
<a id="L1810"></a><span class="ln">1810</span>    <span class="hljs-title">Elem</span>.div
<a id="L1811"></a><span class="ln">1811</span>      [ <span class="hljs-title">Attr</span>.id (sprintf <span class="hljs-string">&quot;session-card-%s&quot;</span> sid)
<a id="L1812"></a><span class="ln">1812</span>        <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-row session-stopping&quot;</span>
<a id="L1813"></a><span class="ln">1813</span>        testid <span class="hljs-string">&quot;session-card&quot;</span>
<a id="L1814"></a><span class="ln">1814</span>        <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;padding: 8px 0; border-bottom: 1px solid var(--border-normal);&quot;</span> ]
<a id="L1815"></a><span class="ln">1815</span>      [ <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-weight: bold;&quot;</span> ] [ textEnc sid ]
<a id="L1816"></a><span class="ln">1816</span>        <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-left: 0.5rem;&quot;</span> ] [
<a id="L1817"></a><span class="ln">1817</span>          textEnc (sprintf <span class="hljs-string">&quot;%s %s session id:%s...&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span>) (<span class="hljs-title">Teardown</span>.describe teardown) sid)
<a id="L1818"></a><span class="ln">1818</span>        ] ]
<a id="L1819"></a><span class="ln">1819</span>  
<a id="L1820"></a><span class="ln">1820</span>  <span class="hljs-comment">/// Render sessions as an HTML fragment with action buttons.</span>
<a id="L1821"></a><span class="ln">1821</span>  <span class="hljs-comment">/// Per-session workflow labels, supplied by callers with live SessionInfos.</span>
<a id="L1822"></a><span class="ln">1822</span>  <span class="hljs-keyword">let</span> renderSessionsForSessionWithLabels (viewingSessionId<span class="hljs-symbol">:</span> string) (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">ParsedSession</span> list) (creating<span class="hljs-symbol">:</span> bool) (workflowLabels<span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">=</span>
<a id="L1823"></a><span class="ln">1823</span>    <span class="hljs-keyword">let</span> labelFor (sid<span class="hljs-symbol">:</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>) <span class="hljs-symbol">=</span> workflowLabels <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.tryFind (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value sid) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-string">&quot;Interactive&quot;</span>
<a id="L1824"></a><span class="ln">1824</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">SessionsPanel</span> ] [
<a id="L1825"></a><span class="ln">1825</span>      <span class="hljs-keyword">match</span> creating <span class="hljs-keyword">with</span>
<a id="L1826"></a><span class="ln">1826</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1827"></a><span class="ln">1827</span>        <span class="hljs-title">Elem</span>.div
<a id="L1828"></a><span class="ln">1828</span>          [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;padding: 8px; text-align: center; color: var(--fg-blue); font-size: 0.857rem;&quot;</span> ]
<a id="L1829"></a><span class="ln">1829</span>          [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;Creating session...&quot;</span>) ]
<a id="L1830"></a><span class="ln">1830</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1831"></a><span class="ln">1831</span>      <span class="hljs-keyword">match</span> sessions.<span class="hljs-title">IsEmpty</span> <span class="hljs-symbol">&amp;&amp;</span> <span class="hljs-keyword">not</span> creating <span class="hljs-keyword">with</span>
<a id="L1832"></a><span class="ln">1832</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1833"></a><span class="ln">1833</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;sessions-empty&quot;</span> ] [
<a id="L1834"></a><span class="ln">1834</span>          <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;No active sessions&quot;</span>
<a id="L1835"></a><span class="ln">1835</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;sessions-empty-hint&quot;</span> ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Start one with Quick Start, or open a directory.&quot;</span> ]
<a id="L1836"></a><span class="ln">1836</span>        ]
<a id="L1837"></a><span class="ln">1837</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1838"></a><span class="ln">1838</span>        <span class="hljs-keyword">let</span> ordinaryCard (i<span class="hljs-symbol">:</span> int) (s<span class="hljs-symbol">:</span> <span class="hljs-title">ParsedSession</span>) <span class="hljs-symbol">=</span>
<a id="L1839"></a><span class="ln">1839</span>          <span class="hljs-keyword">let</span> sid <span class="hljs-symbol">=</span> <span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value s.<span class="hljs-title">Id</span>
<a id="L1840"></a><span class="ln">1840</span>          <span class="hljs-keyword">let</span> isViewing <span class="hljs-symbol">=</span> sid <span class="hljs-symbol">=</span> viewingSessionId
<a id="L1841"></a><span class="ln">1841</span>          <span class="hljs-keyword">let</span> cls <span class="hljs-symbol">=</span>
<a id="L1842"></a><span class="ln">1842</span>            <span class="hljs-keyword">match</span> isViewing <span class="hljs-keyword">with</span>
<a id="L1843"></a><span class="ln">1843</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;output-result session-selected&quot;</span>
<a id="L1844"></a><span class="ln">1844</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L1845"></a><span class="ln">1845</span>          <span class="hljs-comment">// A faulted or lost session is marked from its own status; agent</span>
<a id="L1846"></a><span class="ln">1846</span>          <span class="hljs-comment">// guidance (a contested session) is its own, separate class.</span>
<a id="L1847"></a><span class="ln">1847</span>          <span class="hljs-keyword">let</span> statusCls <span class="hljs-symbol">=</span>
<a id="L1848"></a><span class="ln">1848</span>            <span class="hljs-keyword">match</span> s.<span class="hljs-title">Status</span> <span class="hljs-keyword">with</span>
<a id="L1849"></a><span class="ln">1849</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Faulted</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot; session-faulted&quot;</span>
<a id="L1850"></a><span class="ln">1850</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Lost</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot; session-lost&quot;</span>
<a id="L1851"></a><span class="ln">1851</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Running</span>
<a id="L1852"></a><span class="ln">1852</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Starting</span>
<a id="L1853"></a><span class="ln">1853</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Restarting</span>
<a id="L1854"></a><span class="ln">1854</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Idle</span>
<a id="L1855"></a><span class="ln">1855</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">SessionDisplayStatus</span>.<span class="hljs-title">Stopped</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L1856"></a><span class="ln">1856</span>          <span class="hljs-keyword">let</span> guidanceCls <span class="hljs-symbol">=</span>
<a id="L1857"></a><span class="ln">1857</span>            <span class="hljs-keyword">match</span> s.<span class="hljs-title">GuidanceCssClass</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L1858"></a><span class="ln">1858</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s %s&quot;</span> statusCls s.<span class="hljs-title">GuidanceCssClass</span>
<a id="L1859"></a><span class="ln">1859</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> statusCls
<a id="L1860"></a><span class="ln">1860</span>          <span class="hljs-title">Elem</span>.div
<a id="L1861"></a><span class="ln">1861</span>            [ <span class="hljs-title">Attr</span>.id (sprintf <span class="hljs-string">&quot;session-card-%s&quot;</span> sid)
<a id="L1862"></a><span class="ln">1862</span>              <span class="hljs-title">Attr</span>.class&#39; (sprintf <span class="hljs-string">&quot;session-row %s%s&quot;</span> cls guidanceCls)
<a id="L1863"></a><span class="ln">1863</span>              <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;padding: 10px 0; border-bottom: 1px solid var(--border-normal); cursor: pointer;&quot;</span>
<a id="L1864"></a><span class="ln">1864</span>              testid <span class="hljs-string">&quot;session-card&quot;</span>
<a id="L1865"></a><span class="ln">1865</span>              <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;data-session-id&quot;</span> (<span class="hljs-title">UserText</span>.ofString sid)
<a id="L1866"></a><span class="ln">1866</span>              <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-current&quot;</span> (<span class="hljs-title">UserText</span>.ofString (<span class="hljs-keyword">match</span> isViewing <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;true&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;false&quot;</span>))
<a id="L1867"></a><span class="ln">1867</span>              <span class="hljs-comment">// Switching is signal-driven: the POST carries this page&#39;s clientId</span>
<a id="L1868"></a><span class="ln">1868</span>              <span class="hljs-comment">// signal, so the backend retargets THIS tab&#39;s stream and patches</span>
<a id="L1869"></a><span class="ln">1869</span>              <span class="hljs-comment">// $viewingSessionId (GET /dashboard has no session parameter). One</span>
<a id="L1870"></a><span class="ln">1870</span>              <span class="hljs-comment">// guard here keeps clicks on the card&#39;s own buttons and links from</span>
<a id="L1871"></a><span class="ln">1871</span>              <span class="hljs-comment">// also switching — no child has to remember to stop propagation.</span>
<a id="L1872"></a><span class="ln">1872</span>              <span class="hljs-keyword">match</span> isViewing <span class="hljs-keyword">with</span>
<a id="L1873"></a><span class="ln">1873</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1874"></a><span class="ln">1874</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1875"></a><span class="ln">1875</span>                <span class="hljs-title">Sink</span>.onClick (sprintf <span class="hljs-string">&quot;evt.target.closest(&#39;button, a&#39;) || %s&quot;</span> (<span class="hljs-title">Sink</span>.post (sprintf <span class="hljs-string">&quot;/dashboard/session/switch/%s&quot;</span> sid))) ]
<a id="L1876"></a><span class="ln">1876</span>            [
<a id="L1877"></a><span class="ln">1877</span>              <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-card-body&quot;</span> ] [
<a id="L1878"></a><span class="ln">1878</span>                <span class="hljs-comment">// Row 1: session ID + status + selected indicator</span>
<a id="L1879"></a><span class="ln">1879</span>                <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-card-status-row&quot;</span> ] [
<a id="L1880"></a><span class="ln">1880</span>                  <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-weight: bold;&quot;</span> ] [ textEnc sid ]
<a id="L1881"></a><span class="ln">1881</span>                  <span class="hljs-comment">// The badge&#39;s words and tone are the viewed session&#39;s readiness when the card read its build, so the card says</span>
<a id="L1882"></a><span class="ln">1882</span>                  <span class="hljs-comment">// what the header badge says (&quot;Ready, running older code&quot; in the caution tone), never a green &quot;running&quot;.</span>
<a id="L1883"></a><span class="ln">1883</span>                  <span class="hljs-keyword">let</span> badge <span class="hljs-symbol">=</span> <span class="hljs-title">CardBadge</span>.ofCard s
<a id="L1884"></a><span class="ln">1884</span>                  <span class="hljs-title">Elem</span>.span
<a id="L1885"></a><span class="ln">1885</span>                    [ <span class="hljs-title">Attr</span>.class&#39; (sprintf <span class="hljs-string">&quot;status badge %s&quot;</span> badge.<span class="hljs-title">CssClass</span>) ]
<a id="L1886"></a><span class="ln">1886</span>                    [ textEnc badge.<span class="hljs-title">Words</span> ]
<a id="L1887"></a><span class="ln">1887</span>                  <span class="hljs-comment">// The one TRUE usability verdict (SessionHealth.classify),</span>
<a id="L1888"></a><span class="ln">1888</span>                  <span class="hljs-comment">// distinct from the worker-liveness badge above it — visible</span>
<a id="L1889"></a><span class="ln">1889</span>                  <span class="hljs-comment">// on the card WITHOUT expanding anything (sagefs-ux-roast.md</span>
<a id="L1890"></a><span class="ln">1890</span>                  <span class="hljs-comment">// &#167;1: &quot;Degraded must be visible without expanding&quot;). Quiet</span>
<a id="L1891"></a><span class="ln">1891</span>                  <span class="hljs-comment">// for Starting/Healthy, matching the DU&#39;s own doctrine that</span>
<a id="L1892"></a><span class="ln">1892</span>                  <span class="hljs-comment">// the common case must stay quiet.</span>
<a id="L1893"></a><span class="ln">1893</span>                  <span class="hljs-keyword">match</span> s.<span class="hljs-title">Health</span> <span class="hljs-keyword">with</span>
<a id="L1894"></a><span class="ln">1894</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">SessionHealth</span>.<span class="hljs-title">Healthy</span> <span class="hljs-symbol">|</span> <span class="hljs-title">SessionHealth</span>.<span class="hljs-title">Starting</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1895"></a><span class="ln">1895</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">SessionHealth</span>.<span class="hljs-title">Recovering</span> _
<a id="L1896"></a><span class="ln">1896</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">SessionHealth</span>.<span class="hljs-title">Degraded</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">SessionHealth</span>.<span class="hljs-title">Failed</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1897"></a><span class="ln">1897</span>                    <span class="hljs-keyword">let</span> glyph, color <span class="hljs-symbol">=</span>
<a id="L1898"></a><span class="ln">1898</span>                      <span class="hljs-keyword">match</span> s.<span class="hljs-title">Health</span> <span class="hljs-keyword">with</span>
<a id="L1899"></a><span class="ln">1899</span>                      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionHealth</span>.<span class="hljs-title">Failed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Fail</span>, <span class="hljs-string">&quot;var(--fg-red)&quot;</span>
<a id="L1900"></a><span class="ln">1900</span>                      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Warn</span>, <span class="hljs-string">&quot;var(--fg-yellow)&quot;</span>
<a id="L1901"></a><span class="ln">1901</span>                    <span class="hljs-title">Elem</span>.span
<a id="L1902"></a><span class="ln">1902</span>                      [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;status badge session-health-badge&quot;</span>
<a id="L1903"></a><span class="ln">1903</span>                        <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;background: transparent; color: %s; border: 1px solid %s;&quot;</span> color color)
<a id="L1904"></a><span class="ln">1904</span>                        <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span>
<a id="L1905"></a><span class="ln">1905</span>                          (<span class="hljs-title">UserText</span>.ofString (<span class="hljs-title">SessionHealth</span>.describeForAgent s.<span class="hljs-title">Health</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue (<span class="hljs-title">SessionHealth</span>.label s.<span class="hljs-title">Health</span>))) ]
<a id="L1906"></a><span class="ln">1906</span>                      [ textEnc (sprintf <span class="hljs-string">&quot;%s %s&quot;</span> glyph (<span class="hljs-title">SessionHealth</span>.label s.<span class="hljs-title">Health</span>)) ]
<a id="L1907"></a><span class="ln">1907</span>                  <span class="hljs-keyword">match</span> isViewing <span class="hljs-keyword">with</span>
<a id="L1908"></a><span class="ln">1908</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1909"></a><span class="ln">1909</span>                    <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color: var(--fg-green);&quot;</span> ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;● viewing&quot;</span> ]
<a id="L1910"></a><span class="ln">1910</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1911"></a><span class="ln">1911</span>                ]
<a id="L1912"></a><span class="ln">1912</span>                <span class="hljs-comment">// Transient status message (warmup, discovery, etc.) on its own</span>
<a id="L1913"></a><span class="ln">1913</span>                <span class="hljs-comment">// line so it never cramps the badges row</span>
<a id="L1914"></a><span class="ln">1914</span>                <span class="hljs-keyword">match</span> s.<span class="hljs-title">StatusMessage</span> <span class="hljs-keyword">with</span>
<a id="L1915"></a><span class="ln">1915</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> msg <span class="hljs-symbol">-&gt;</span>
<a id="L1916"></a><span class="ln">1916</span>                  <span class="hljs-title">Elem</span>.div
<a id="L1917"></a><span class="ln">1917</span>                    [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;status-msg&quot;</span>
<a id="L1918"></a><span class="ln">1918</span>                      <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; color: var(--fg-yellow); font-style: italic;&quot;</span> ]
<a id="L1919"></a><span class="ln">1919</span>                    [ textEnc (sprintf <span class="hljs-string">&quot;%s %s&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span>) msg) ]
<a id="L1920"></a><span class="ln">1920</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1921"></a><span class="ln">1921</span>                <span class="hljs-comment">// The health badge above names WHAT (Degraded/Failed); this</span>
<a id="L1922"></a><span class="ln">1922</span>                <span class="hljs-comment">// line is WHY — &quot;the reason is the whole point of the DU&quot;</span>
<a id="L1923"></a><span class="ln">1923</span>                <span class="hljs-comment">// (SessionHealth.fs&#39;s own doc comment). Reuses</span>
<a id="L1924"></a><span class="ln">1924</span>                <span class="hljs-comment">// describeForAgent&#39;s exact wording so the card and</span>
<a id="L1925"></a><span class="ln">1925</span>                <span class="hljs-comment">// get_fsi_status/`/api/sessions` never say different things</span>
<a id="L1926"></a><span class="ln">1926</span>                <span class="hljs-comment">// about the same session. Its own line, unconditionally</span>
<a id="L1927"></a><span class="ln">1927</span>                <span class="hljs-comment">// visible — never behind a hover title or a &lt;details&gt;.</span>
<a id="L1928"></a><span class="ln">1928</span>                <span class="hljs-comment">// The viewed session&#39;s WHY is in the header health line; other cards keep theirs.</span>
<a id="L1929"></a><span class="ln">1929</span>                <span class="hljs-keyword">match</span> <span class="hljs-title">SessionHealth</span>.describeForAgent s.<span class="hljs-title">Health</span>, isViewing <span class="hljs-keyword">with</span>
<a id="L1930"></a><span class="ln">1930</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> line, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L1931"></a><span class="ln">1931</span>                  <span class="hljs-keyword">let</span> color <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> s.<span class="hljs-title">Health</span> <span class="hljs-keyword">with</span> <span class="hljs-title">SessionHealth</span>.<span class="hljs-title">Failed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-red)&quot;</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-yellow)&quot;</span>
<a id="L1932"></a><span class="ln">1932</span>                  <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-health-reason&quot;</span>; <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;font-size: 0.857rem; font-weight: bold; overflow-wrap: anywhere; margin-top: 2px; color: %s;&quot;</span> color) ] [ textEnc line ]
<a id="L1933"></a><span class="ln">1933</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _, <span class="hljs-literal">true</span> <span class="hljs-symbol">|</span> <span class="hljs-title">None</span>, _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L1934"></a><span class="ln">1934</span>                <span class="hljs-comment">// The REPL runs the build from before a patch the app took, so a call to what changed runs the OLD code. Its own</span>
<a id="L1935"></a><span class="ln">1935</span>                <span class="hljs-comment">// line in the card&#39;s single column, always visible, never behind a hover: a REPL that lies silently is the failure.</span>
<a id="L1936"></a><span class="ln">1936</span>                <span class="hljs-keyword">match</span> s.<span class="hljs-title">Freshness</span> <span class="hljs-keyword">with</span>
<a id="L1937"></a><span class="ln">1937</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">ReplFreshness</span>.<span class="hljs-title">InSync</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1938"></a><span class="ln">1938</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">ReplFreshness</span>.<span class="hljs-title">BehindApp</span> _
<a id="L1939"></a><span class="ln">1939</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">ReplFreshness</span>.<span class="hljs-title">Leveling</span> _
<a id="L1940"></a><span class="ln">1940</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">ReplFreshness</span>.<span class="hljs-title">CannotLevel</span> _
<a id="L1941"></a><span class="ln">1941</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">ReplFreshness</span>.<span class="hljs-title">Unknown</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L1942"></a><span class="ln">1942</span>                  <span class="hljs-title">Elem</span>.div
<a id="L1943"></a><span class="ln">1943</span>                    [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-card-freshness&quot;</span>
<a id="L1944"></a><span class="ln">1944</span>                      testid <span class="hljs-string">&quot;session-card-freshness&quot;</span>
<a id="L1945"></a><span class="ln">1945</span>                      <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;role&quot;</span> <span class="hljs-string">&quot;status&quot;</span> ]
<a id="L1946"></a><span class="ln">1946</span>                    [ textEnc (<span class="hljs-title">ReplFreshness</span>.banner s.<span class="hljs-title">Freshness</span>) ]
<a id="L1947"></a><span class="ln">1947</span>                <span class="hljs-comment">// The files on disk are ahead of the build this session runs, or a rebuild is picking them up, or nobody could tell:</span>
<a id="L1948"></a><span class="ln">1948</span>                <span class="hljs-comment">// a different fact from the line above (that one is the REPL behind the APP), so it has its own line, its own test id</span>
<a id="L1949"></a><span class="ln">1949</span>                <span class="hljs-comment">// and its own words. A current build, or a card whose source was not read, says nothing.</span>
<a id="L1950"></a><span class="ln">1950</span>                <span class="hljs-comment">//</span>
<a id="L1951"></a><span class="ln">1951</span>                <span class="hljs-comment">// The card says it in one sentence, with the one button that fixes it (the same hard reset with a rebuild the</span>
<a id="L1952"></a><span class="ln">1952</span>                <span class="hljs-comment">// evaluate popover has) and the times and files behind a disclosure. The long wording stays in</span>
<a id="L1953"></a><span class="ln">1953</span>                <span class="hljs-comment">// `SourceState.describe` for tool results and `sagefs status`; a card has a person in front of it.</span>
<a id="L1954"></a><span class="ln">1954</span>                <span class="hljs-keyword">match</span> s.<span class="hljs-title">Source</span> <span class="hljs-keyword">with</span>
<a id="L1955"></a><span class="ln">1955</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">CardSource</span>.<span class="hljs-title">NotReadOnThisCard</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1956"></a><span class="ln">1956</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">CardSource</span>.<span class="hljs-title">Read</span> state <span class="hljs-symbol">-&gt;</span>
<a id="L1957"></a><span class="ln">1957</span>                  <span class="hljs-keyword">match</span> <span class="hljs-title">SourceState</span>.cardNote s.<span class="hljs-title">WorkingDir</span> state <span class="hljs-keyword">with</span>
<a id="L1958"></a><span class="ln">1958</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">CardNote</span>.<span class="hljs-title">NothingToSay</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1959"></a><span class="ln">1959</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">CardNote</span>.<span class="hljs-title">Note</span> (headline, details) <span class="hljs-symbol">-&gt;</span>
<a id="L1960"></a><span class="ln">1960</span>                    <span class="hljs-comment">// The same readiness the header badge reads, so the card cannot say a different thing about the build.</span>
<a id="L1961"></a><span class="ln">1961</span>                    <span class="hljs-keyword">let</span> readiness <span class="hljs-symbol">=</span> <span class="hljs-title">Readiness</span>.decide <span class="hljs-title">SessionState</span>.<span class="hljs-title">Ready</span> state s.<span class="hljs-title">Freshness</span>
<a id="L1962"></a><span class="ln">1962</span>                    <span class="hljs-keyword">let</span> toneName <span class="hljs-symbol">=</span>
<a id="L1963"></a><span class="ln">1963</span>                      <span class="hljs-keyword">match</span> <span class="hljs-title">Readiness</span>.tone readiness <span class="hljs-keyword">with</span>
<a id="L1964"></a><span class="ln">1964</span>                      <span class="hljs-symbol">|</span> <span class="hljs-title">ReadinessTone</span>.<span class="hljs-title">Healthy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;healthy&quot;</span>
<a id="L1965"></a><span class="ln">1965</span>                      <span class="hljs-symbol">|</span> <span class="hljs-title">ReadinessTone</span>.<span class="hljs-title">Caution</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;caution&quot;</span>
<a id="L1966"></a><span class="ln">1966</span>                      <span class="hljs-symbol">|</span> <span class="hljs-title">ReadinessTone</span>.<span class="hljs-title">Failing</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;failing&quot;</span>
<a id="L1967"></a><span class="ln">1967</span>                      <span class="hljs-symbol">|</span> <span class="hljs-title">ReadinessTone</span>.<span class="hljs-title">Quiet</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;quiet&quot;</span>
<a id="L1968"></a><span class="ln">1968</span>                    <span class="hljs-comment">// The button acts on the session in view, so it is on the viewed session&#39;s card and only when the files</span>
<a id="L1969"></a><span class="ln">1969</span>                    <span class="hljs-comment">// changed: a rebuild already under way needs no second one, and an unknown build is not known to need one.</span>
<a id="L1970"></a><span class="ln">1970</span>                    <span class="hljs-comment">// The live bindings pane&#39;s note reads the same decision (`CardSource.remedy`).</span>
<a id="L1971"></a><span class="ln">1971</span>                    <span class="hljs-keyword">let</span> offersRebuild <span class="hljs-symbol">=</span>
<a id="L1972"></a><span class="ln">1972</span>                      <span class="hljs-keyword">match</span> isViewing, <span class="hljs-title">CardSource</span>.remedy s.<span class="hljs-title">Source</span> <span class="hljs-keyword">with</span>
<a id="L1973"></a><span class="ln">1973</span>                      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, <span class="hljs-title">Remedy</span>.<span class="hljs-title">RebuildAndReload</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L1974"></a><span class="ln">1974</span>                      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, <span class="hljs-title">Remedy</span>.<span class="hljs-title">NothingToDo</span>
<a id="L1975"></a><span class="ln">1975</span>                      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>
<a id="L1976"></a><span class="ln">1976</span>                    <span class="hljs-title">Elem</span>.div
<a id="L1977"></a><span class="ln">1977</span>                      [ <span class="hljs-title">Attr</span>.class&#39; (sprintf <span class="hljs-string">&quot;session-card-source session-card-source-%s&quot;</span> toneName)
<a id="L1978"></a><span class="ln">1978</span>                        testid <span class="hljs-string">&quot;session-card-source&quot;</span>
<a id="L1979"></a><span class="ln">1979</span>                        <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;role&quot;</span> <span class="hljs-string">&quot;status&quot;</span>
<a id="L1980"></a><span class="ln">1980</span>                        <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;data-readiness&quot;</span> (<span class="hljs-title">UserText</span>.ofString (<span class="hljs-title">Readiness</span>.label readiness)) ]
<a id="L1981"></a><span class="ln">1981</span>                      [ <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-card-source-headline&quot;</span> ] [ textEnc headline ]
<a id="L1982"></a><span class="ln">1982</span>                        <span class="hljs-keyword">match</span> offersRebuild <span class="hljs-keyword">with</span>
<a id="L1983"></a><span class="ln">1983</span>                        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">RebuildRemedy</span>.button <span class="hljs-title">RemedyPlace</span>.<span class="hljs-title">OnCard</span>
<a id="L1984"></a><span class="ln">1984</span>                        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L1985"></a><span class="ln">1985</span>                        <span class="hljs-keyword">match</span> details <span class="hljs-keyword">with</span>
<a id="L1986"></a><span class="ln">1986</span>                        <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> ()
<a id="L1987"></a><span class="ln">1987</span>                        <span class="hljs-symbol">|</span> lines <span class="hljs-symbol">-&gt;</span>
<a id="L1988"></a><span class="ln">1988</span>                          <span class="hljs-title">Elem</span>.details
<a id="L1989"></a><span class="ln">1989</span>                            [ <span class="hljs-title">Attr</span>.id (sprintf <span class="hljs-string">&quot;session-card-source-details-%s&quot;</span> sid)
<a id="L1990"></a><span class="ln">1990</span>                              <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-card-source-details&quot;</span>
<a id="L1991"></a><span class="ln">1991</span>                              testid <span class="hljs-string">&quot;session-card-source-details&quot;</span>
<a id="L1992"></a><span class="ln">1992</span>                              <span class="hljs-title">Ds</span>.preserveAttr <span class="hljs-string">&quot;open&quot;</span>
<a id="L1993"></a><span class="ln">1993</span>                              <span class="hljs-comment">// Opening the details on a card that is not the viewed one must not also switch to it.</span>
<a id="L1994"></a><span class="ln">1994</span>                              <span class="hljs-title">Ds</span>.onClick <span class="hljs-string">&quot;evt.stopPropagation()&quot;</span> ]
<a id="L1995"></a><span class="ln">1995</span>                            [ <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-card-source-summary&quot;</span> ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Details&quot;</span> ]
<a id="L1996"></a><span class="ln">1996</span>                              <span class="hljs-title">Elem</span>.ul [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-card-source-list&quot;</span> ] (lines <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> line <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.li [] [ textEnc line ])) ] ]
<a id="L1997"></a><span class="ln">1997</span>                <span class="hljs-comment">// Self-host staleness (F5b): this session adopted its own</span>
<a id="L1998"></a><span class="ln">1998</span>                <span class="hljs-comment">// SageFs.Core build and a newer one has since landed on disk —</span>
<a id="L1999"></a><span class="ln">1999</span>                <span class="hljs-comment">// its own line so it never cramps the badges, wrapping at any</span>
<a id="L2000"></a><span class="ln">2000</span>                <span class="hljs-comment">// width. The text already carries the ▲ prefix + remediation.</span>
<a id="L2001"></a><span class="ln">2001</span>                <span class="hljs-keyword">match</span> s.<span class="hljs-title">SelfHostStaleness</span> <span class="hljs-keyword">with</span>
<a id="L2002"></a><span class="ln">2002</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> line <span class="hljs-symbol">-&gt;</span>
<a id="L2003"></a><span class="ln">2003</span>                  <span class="hljs-title">Elem</span>.div
<a id="L2004"></a><span class="ln">2004</span>                    [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;self-host-stale&quot;</span>
<a id="L2005"></a><span class="ln">2005</span>                      <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; color: var(--fg-yellow); font-weight: bold; overflow-wrap: anywhere; margin-top: 2px;&quot;</span> ]
<a id="L2006"></a><span class="ln">2006</span>                    [ textEnc line ]
<a id="L2007"></a><span class="ln">2007</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2008"></a><span class="ln">2008</span>                <span class="hljs-comment">// Row 3: projects as tags + evals + last activity</span>
<a id="L2009"></a><span class="ln">2009</span>                <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;flex-row&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;gap: 0.5rem; flex-wrap: wrap;&quot;</span> ] [
<a id="L2010"></a><span class="ln">2010</span>                  <span class="hljs-keyword">match</span> s.<span class="hljs-title">ProjectsText</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L2011"></a><span class="ln">2011</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2012"></a><span class="ln">2012</span>                    <span class="hljs-keyword">let</span> projNames <span class="hljs-symbol">=</span>
<a id="L2013"></a><span class="ln">2013</span>                      s.<span class="hljs-title">ProjectsText</span>.<span class="hljs-title">Trim</span>(&#39;(&#39;, &#39;)&#39;)
<a id="L2014"></a><span class="ln">2014</span>                        .<span class="hljs-title">Split</span>(&#39;,&#39;)
<a id="L2015"></a><span class="ln">2015</span>                      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> p.<span class="hljs-title">Trim</span>())
<a id="L2016"></a><span class="ln">2016</span>                      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> p.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span>)
<a id="L2017"></a><span class="ln">2017</span>                    <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> projNames <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.map (<span class="hljs-keyword">fun</span> pName <span class="hljs-symbol">-&gt;</span>
<a id="L2018"></a><span class="ln">2018</span>                      <span class="hljs-title">Elem</span>.span
<a id="L2019"></a><span class="ln">2019</span>                        [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;badge&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;background: var(--bg-focus); color: var(--fg-dim);&quot;</span> ]
<a id="L2020"></a><span class="ln">2020</span>                        [ textEnc pName ])
<a id="L2021"></a><span class="ln">2021</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2022"></a><span class="ln">2022</span>                  <span class="hljs-keyword">match</span> s.<span class="hljs-title">EvalCount</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L2023"></a><span class="ln">2023</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2024"></a><span class="ln">2024</span>                    <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span> ] [
<a id="L2025"></a><span class="ln">2025</span>                      textEnc (evaluationsText s.<span class="hljs-title">EvalCount</span>)
<a id="L2026"></a><span class="ln">2026</span>                    ]
<a id="L2027"></a><span class="ln">2027</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2028"></a><span class="ln">2028</span>                  <span class="hljs-keyword">match</span> s.<span class="hljs-title">TestSummary</span> <span class="hljs-keyword">with</span>
<a id="L2029"></a><span class="ln">2029</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> ts <span class="hljs-keyword">when</span> ts.<span class="hljs-title">Total</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2030"></a><span class="ln">2030</span>                    <span class="hljs-keyword">let</span> badge <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestSummary</span>.toInlineBadge ts
<a id="L2031"></a><span class="ln">2031</span>                    <span class="hljs-keyword">let</span> badgeColor <span class="hljs-symbol">=</span>
<a id="L2032"></a><span class="ln">2032</span>                      <span class="hljs-keyword">match</span> ts.<span class="hljs-title">Failed</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L2033"></a><span class="ln">2033</span>                      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-red)&quot;</span>
<a id="L2034"></a><span class="ln">2034</span>                      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2035"></a><span class="ln">2035</span>                        <span class="hljs-keyword">match</span> ts.<span class="hljs-title">Running</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L2036"></a><span class="ln">2036</span>                        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-blue)&quot;</span>
<a id="L2037"></a><span class="ln">2037</span>                        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-green)&quot;</span>
<a id="L2038"></a><span class="ln">2038</span>                    <span class="hljs-title">Elem</span>.span
<a id="L2039"></a><span class="ln">2039</span>                      [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;badge&quot;</span>
<a id="L2040"></a><span class="ln">2040</span>                        <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;color: %s; font-size: 0.857rem;&quot;</span> badgeColor) ]
<a id="L2041"></a><span class="ln">2041</span>                      [ textEnc badge ]
<a id="L2042"></a><span class="ln">2042</span>                  <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L2043"></a><span class="ln">2043</span>                  <span class="hljs-keyword">match</span> s.<span class="hljs-title">CoverageSummary</span> <span class="hljs-keyword">with</span>
<a id="L2044"></a><span class="ln">2044</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> cs <span class="hljs-keyword">when</span> cs.<span class="hljs-title">TotalProbes</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2045"></a><span class="ln">2045</span>                    <span class="hljs-keyword">let</span> gradientStops <span class="hljs-symbol">=</span>
<a id="L2046"></a><span class="ln">2046</span>                      cs.<span class="hljs-title">DensityStrip</span>
<a id="L2047"></a><span class="ln">2047</span>                      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.mapi (<span class="hljs-keyword">fun</span> i d <span class="hljs-symbol">-&gt;</span>
<a id="L2048"></a><span class="ln">2048</span>                        <span class="hljs-keyword">let</span> color <span class="hljs-symbol">=</span>
<a id="L2049"></a><span class="ln">2049</span>                          <span class="hljs-keyword">match</span> d <span class="hljs-keyword">with</span>
<a id="L2050"></a><span class="ln">2050</span>                          <span class="hljs-symbol">|</span> x <span class="hljs-keyword">when</span> x <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">0.8</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-green)&quot;</span>
<a id="L2051"></a><span class="ln">2051</span>                          <span class="hljs-symbol">|</span> x <span class="hljs-keyword">when</span> x <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">0.4</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-yellow)&quot;</span>
<a id="L2052"></a><span class="ln">2052</span>                          <span class="hljs-symbol">|</span> x <span class="hljs-keyword">when</span> x <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0.0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-red)&quot;</span>
<a id="L2053"></a><span class="ln">2053</span>                          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--bg-focus)&quot;</span>
<a id="L2054"></a><span class="ln">2054</span>                        <span class="hljs-keyword">let</span> startPct <span class="hljs-symbol">=</span> float i <span class="hljs-symbol">/</span> float cs.<span class="hljs-title">DensityStrip</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">*</span> <span class="hljs-number">100.0</span>
<a id="L2055"></a><span class="ln">2055</span>                        <span class="hljs-keyword">let</span> endPct <span class="hljs-symbol">=</span> float (i <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>) <span class="hljs-symbol">/</span> float cs.<span class="hljs-title">DensityStrip</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">*</span> <span class="hljs-number">100.0</span>
<a id="L2056"></a><span class="ln">2056</span>                        sprintf <span class="hljs-string">&quot;%s %.0f%%,%s %.0f%%&quot;</span> color startPct color endPct)
<a id="L2057"></a><span class="ln">2057</span>                      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;,&quot;</span>
<a id="L2058"></a><span class="ln">2058</span>                    <span class="hljs-keyword">let</span> pct <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;%.0f%%&quot;</span> cs.<span class="hljs-title">CoveragePercent</span>
<a id="L2059"></a><span class="ln">2059</span>                    <span class="hljs-keyword">let</span> title <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;Coverage: %s (%d/%d probes)&quot;</span> pct cs.<span class="hljs-title">CoveredProbes</span> cs.<span class="hljs-title">TotalProbes</span>
<a id="L2060"></a><span class="ln">2060</span>                    <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display:inline-flex;align-items:center;gap:2px;&quot;</span> ] [
<a id="L2061"></a><span class="ln">2061</span>                      <span class="hljs-title">Elem</span>.span
<a id="L2062"></a><span class="ln">2062</span>                        [ <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;display:inline-block;width:48px;height:8px;border-radius:0;background:linear-gradient(to right,%s);&quot;</span> gradientStops)
<a id="L2063"></a><span class="ln">2063</span>                          <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span>(<span class="hljs-title">UserText</span>.ofString title) ]
<a id="L2064"></a><span class="ln">2064</span>                        []
<a id="L2065"></a><span class="ln">2065</span>                      <span class="hljs-title">Elem</span>.span
<a id="L2066"></a><span class="ln">2066</span>                        [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size:0.857rem;color:var(--fg-dim);&quot;</span> ]
<a id="L2067"></a><span class="ln">2067</span>                        [ textEnc pct ]
<a id="L2068"></a><span class="ln">2068</span>                    ]
<a id="L2069"></a><span class="ln">2069</span>                  <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L2070"></a><span class="ln">2070</span>                  <span class="hljs-keyword">match</span> s.<span class="hljs-title">App</span> <span class="hljs-keyword">with</span>
<a id="L2071"></a><span class="ln">2071</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">NotRunning</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2072"></a><span class="ln">2072</span>                  <span class="hljs-symbol">|</span> app <span class="hljs-symbol">-&gt;</span>
<a id="L2073"></a><span class="ln">2073</span>                    <span class="hljs-keyword">let</span> color <span class="hljs-symbol">=</span>
<a id="L2074"></a><span class="ln">2074</span>                      <span class="hljs-keyword">match</span> app <span class="hljs-keyword">with</span>
<a id="L2075"></a><span class="ln">2075</span>                      <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">Running</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-green)&quot;</span>
<a id="L2076"></a><span class="ln">2076</span>                      <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">Crashed</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">CouldNotStart</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">BuildFailed</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">LostTrack</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-red)&quot;</span>
<a id="L2077"></a><span class="ln">2077</span>                      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-dim)&quot;</span>
<a id="L2078"></a><span class="ln">2078</span>                    <span class="hljs-comment">// A state whose sentence is one line renders it directly. A state whose sentence is a diagnostic wall (a failed</span>
<a id="L2079"></a><span class="ln">2079</span>                    <span class="hljs-comment">// rebuild carrying compiler output and a call to action) leads with a compact chip (appChipText) and keeps the</span>
<a id="L2080"></a><span class="ln">2080</span>                    <span class="hljs-comment">// whole sentence in the chip&#39;s disclosure, so the card body stays one line and nothing is dropped.</span>
<a id="L2081"></a><span class="ln">2081</span>                    <span class="hljs-title">Elem</span>.div
<a id="L2082"></a><span class="ln">2082</span>                      [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-card-app&quot;</span>
<a id="L2083"></a><span class="ln">2083</span>                        <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;flex-basis: 100%%; font-size: 0.857rem; color: %s; overflow-wrap: anywhere;&quot;</span> color) ]
<a id="L2084"></a><span class="ln">2084</span>                      [ <span class="hljs-keyword">match</span> appChipText app <span class="hljs-keyword">with</span>
<a id="L2085"></a><span class="ln">2085</span>                        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> textEnc (<span class="hljs-title">AppRun</span>.describeState app)
<a id="L2086"></a><span class="ln">2086</span>                        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> chip <span class="hljs-symbol">-&gt;</span>
<a id="L2087"></a><span class="ln">2087</span>                          cardStateDisclosure
<a id="L2088"></a><span class="ln">2088</span>                            (sprintf <span class="hljs-string">&quot;appState_%s&quot;</span> (signalIdent sid))
<a id="L2089"></a><span class="ln">2089</span>                            chip
<a id="L2090"></a><span class="ln">2090</span>                            (<span class="hljs-title">AppRun</span>.describeState app) ]
<a id="L2091"></a><span class="ln">2091</span>                ]
<a id="L2092"></a><span class="ln">2092</span>                <span class="hljs-comment">// The facts a person reads once and rarely again, folded: who is connected, when it started, the folder, the memory and</span>
<a id="L2093"></a><span class="ln">2093</span>                <span class="hljs-comment">// the last use. The state, the project, the tests and the buttons stay in view. A reviewer called the card&#39;s dozen small</span>
<a id="L2094"></a><span class="ln">2094</span>                <span class="hljs-comment">// lines the densest region on the page, in all three rounds.</span>
<a id="L2095"></a><span class="ln">2095</span>                <span class="hljs-title">Elem</span>.details [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-card-more&quot;</span>; testid <span class="hljs-string">&quot;session-card-more&quot;</span> ] [
<a id="L2096"></a><span class="ln">2096</span>                  <span class="hljs-title">Elem</span>.summary [] [ textEnc <span class="hljs-string">&quot;About this session&quot;</span> ]
<a id="L2097"></a><span class="ln">2097</span>                  <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;flex-row&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;gap: 0.5rem; flex-wrap: wrap;&quot;</span> ] [
<a id="L2098"></a><span class="ln">2098</span>                    <span class="hljs-comment">// Agent presence badges (multi-agent coordination)</span>
<a id="L2099"></a><span class="ln">2099</span>                    <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> s.<span class="hljs-title">AgentBadges</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> badge <span class="hljs-symbol">-&gt;</span>
<a id="L2100"></a><span class="ln">2100</span>                      <span class="hljs-title">Elem</span>.span
<a id="L2101"></a><span class="ln">2101</span>                        [ <span class="hljs-title">Attr</span>.class&#39; badge.<span class="hljs-title">CssClass</span>
<a id="L2102"></a><span class="ln">2102</span>                          <span class="hljs-comment">// What the chip is, on hover: the names are connection ids (&quot;browser:427f5871&quot;, &quot;cli-integrated&quot;) that three</span>
<a id="L2103"></a><span class="ln">2103</span>                          <span class="hljs-comment">// reviewers could not place, and a chip dimmed for being stale said nothing about why.</span>
<a id="L2104"></a><span class="ln">2104</span>                          <span class="hljs-title">Attr</span>.title (attrEnc (
<a id="L2105"></a><span class="ln">2105</span>                            <span class="hljs-keyword">match</span> badge.<span class="hljs-title">CssClass</span>.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;badge-agent-stale&quot;</span> <span class="hljs-keyword">with</span>
<a id="L2106"></a><span class="ln">2106</span>                            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s is an agent connected to this session and has not acted for a while&quot;</span> badge.<span class="hljs-title">Name</span>
<a id="L2107"></a><span class="ln">2107</span>                            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s is an agent connected to this session&quot;</span> badge.<span class="hljs-title">Name</span>))
<a id="L2108"></a><span class="ln">2108</span>                          <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span>(<span class="hljs-title">UserText</span>.ofString (
<a id="L2109"></a><span class="ln">2109</span>                            <span class="hljs-keyword">match</span> badge.<span class="hljs-title">DetailLabel</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L2110"></a><span class="ln">2110</span>                            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s — files: %s&quot;</span> badge.<span class="hljs-title">Name</span> badge.<span class="hljs-title">DetailLabel</span>
<a id="L2111"></a><span class="ln">2111</span>                            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> badge.<span class="hljs-title">Name</span>)) ]
<a id="L2112"></a><span class="ln">2112</span>                        [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Members</span>)
<a id="L2113"></a><span class="ln">2113</span>                          textEnc (
<a id="L2114"></a><span class="ln">2114</span>                            <span class="hljs-comment">// The chip names a connection, so it says so: the raw ids (&quot;cli-integrated&quot;, &quot;browser:427f5871&quot;) were</span>
<a id="L2115"></a><span class="ln">2115</span>                            <span class="hljs-comment">// unreadable to every reviewer who met them.</span>
<a id="L2116"></a><span class="ln">2116</span>                            <span class="hljs-keyword">let</span> shown <span class="hljs-symbol">=</span>
<a id="L2117"></a><span class="ln">2117</span>                              <span class="hljs-keyword">match</span> badge.<span class="hljs-title">Name</span> <span class="hljs-keyword">with</span>
<a id="L2118"></a><span class="ln">2118</span>                              <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;cli-integrated&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;command line&quot;</span>
<a id="L2119"></a><span class="ln">2119</span>                              <span class="hljs-comment">// The browser&#39;s id means nothing to a person, and the chip&#39;s title still names the connection.</span>
<a id="L2120"></a><span class="ln">2120</span>                              <span class="hljs-symbol">|</span> name <span class="hljs-keyword">when</span> name.<span class="hljs-title">StartsWith</span> <span class="hljs-string">&quot;browser:&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;browser&quot;</span>
<a id="L2121"></a><span class="ln">2121</span>                              <span class="hljs-symbol">|</span> name <span class="hljs-symbol">-&gt;</span> name
<a id="L2122"></a><span class="ln">2122</span>                            <span class="hljs-comment">// A chip drawn dim says why in its words: a connection that has not acted for a while is idle, not absent.</span>
<a id="L2123"></a><span class="ln">2123</span>                            <span class="hljs-keyword">let</span> word <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> badge.<span class="hljs-title">CssClass</span>.<span class="hljs-title">Contains</span> <span class="hljs-string">&quot;badge-agent-stale&quot;</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;connected, idle&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;connected&quot;</span>
<a id="L2124"></a><span class="ln">2124</span>                            <span class="hljs-keyword">match</span> badge.<span class="hljs-title">IntentLabel</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L2125"></a><span class="ln">2125</span>                            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s: %s (%s)&quot;</span> word shown badge.<span class="hljs-title">IntentLabel</span>
<a id="L2126"></a><span class="ln">2126</span>                            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s: %s&quot;</span> word shown) ])
<a id="L2127"></a><span class="ln">2127</span>                    <span class="hljs-keyword">match</span> s.<span class="hljs-title">Uptime</span> <span class="hljs-keyword">with</span>
<a id="L2128"></a><span class="ln">2128</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">Since</span>.<span class="hljs-title">At</span> createdAtMs <span class="hljs-symbol">-&gt;</span>
<a id="L2129"></a><span class="ln">2129</span>                      <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.id (sprintf <span class="hljs-string">&quot;session-started-%s&quot;</span> sid); <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-left: auto;&quot;</span> ] [
<a id="L2130"></a><span class="ln">2130</span>                        textEnc <span class="hljs-string">&quot;started &quot;</span>
<a id="L2131"></a><span class="ln">2131</span>                        <span class="hljs-title">ElapsedClock</span>.span (<span class="hljs-title">ElapsedClock</span>.agoExpr createdAtMs)
<a id="L2132"></a><span class="ln">2132</span>                      ]
<a id="L2133"></a><span class="ln">2133</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">Since</span>.<span class="hljs-title">Unknown</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2134"></a><span class="ln">2134</span>                    <span class="hljs-keyword">match</span> s.<span class="hljs-title">LastActivity</span> <span class="hljs-keyword">with</span>
<a id="L2135"></a><span class="ln">2135</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">Since</span>.<span class="hljs-title">At</span> lastActiveAtMs <span class="hljs-symbol">-&gt;</span>
<a id="L2136"></a><span class="ln">2136</span>                      <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.id (sprintf <span class="hljs-string">&quot;session-last-used-%s&quot;</span> sid); <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-left: auto;&quot;</span> ] [
<a id="L2137"></a><span class="ln">2137</span>                        textEnc <span class="hljs-string">&quot;last used &quot;</span>
<a id="L2138"></a><span class="ln">2138</span>                        <span class="hljs-title">ElapsedClock</span>.span (<span class="hljs-title">ElapsedClock</span>.agoExpr lastActiveAtMs)
<a id="L2139"></a><span class="ln">2139</span>                      ]
<a id="L2140"></a><span class="ln">2140</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">Since</span>.<span class="hljs-title">Unknown</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2141"></a><span class="ln">2141</span>                    <span class="hljs-comment">// Worker RSS (vision &#167;3.4 &quot;worker RSS&quot; — the first of the</span>
<a id="L2142"></a><span class="ln">2142</span>                    <span class="hljs-comment">// four numbers that decide cohort member count). Live from</span>
<a id="L2143"></a><span class="ln">2143</span>                    <span class="hljs-comment">// the worker&#39;s own pid; absent while starting/faulted/stopped</span>
<a id="L2144"></a><span class="ln">2144</span>                    <span class="hljs-comment">// or if the pid has already exited (never a fault).</span>
<a id="L2145"></a><span class="ln">2145</span>                    <span class="hljs-comment">// Whether there is a worker to measure is state (it renders); how many MB it holds is</span>
<a id="L2146"></a><span class="ln">2146</span>                    <span class="hljs-comment">// telemetry (it arrives as a signal patch, TelemetrySignals), so memory alone never pushes.</span>
<a id="L2147"></a><span class="ln">2147</span>                    <span class="hljs-keyword">match</span> s.<span class="hljs-title">WorkerRssBytes</span> <span class="hljs-keyword">with</span>
<a id="L2148"></a><span class="ln">2148</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L2149"></a><span class="ln">2149</span>                      <span class="hljs-title">Elem</span>.span
<a id="L2150"></a><span class="ln">2150</span>                        [ <span class="hljs-title">Attr</span>.id (sprintf <span class="hljs-string">&quot;session-rss-%s&quot;</span> sid); <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; testid <span class="hljs-string">&quot;session-rss&quot;</span>
<a id="L2151"></a><span class="ln">2151</span>                          <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;Memory this session&#39;s FSI worker process is using (resident set size)&quot;</span>
<a id="L2152"></a><span class="ln">2152</span>                          <span class="hljs-title">Ds</span>.text (<span class="hljs-title">TelemetrySignals</span>.textExpr (<span class="hljs-title">TelemetrySignals</span>.workerRssMb s.<span class="hljs-title">Id</span>) <span class="hljs-string">&quot;session memory: &quot;</span>) ]
<a id="L2153"></a><span class="ln">2153</span>                        []
<a id="L2154"></a><span class="ln">2154</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2155"></a><span class="ln">2155</span>                  ]
<a id="L2156"></a><span class="ln">2156</span>                  <span class="hljs-comment">// Row 2: working directory</span>
<a id="L2157"></a><span class="ln">2157</span>                  <span class="hljs-keyword">match</span> s.<span class="hljs-title">WorkingDir</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L2158"></a><span class="ln">2158</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2159"></a><span class="ln">2159</span>                    <span class="hljs-title">Elem</span>.div
<a id="L2160"></a><span class="ln">2160</span>                      [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-dir&quot;</span>
<a id="L2161"></a><span class="ln">2161</span>                        <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; color: var(--fg-dim);&quot;</span>
<a id="L2162"></a><span class="ln">2162</span>                        <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span>(<span class="hljs-title">UserText</span>.ofString s.<span class="hljs-title">WorkingDir</span>)
<a id="L2163"></a><span class="ln">2163</span>                        <span class="hljs-comment">// The full path, for a card that wraps it.</span>
<a id="L2164"></a><span class="ln">2164</span>                        <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;title&quot;</span> (<span class="hljs-title">UserText</span>.ofString s.<span class="hljs-title">WorkingDir</span>) ]
<a id="L2165"></a><span class="ln">2165</span>                      [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Folder</span>)
<a id="L2166"></a><span class="ln">2166</span>                        <span class="hljs-comment">// A break opportunity after each separator, so a narrow card wraps the path between its parts and never in</span>
<a id="L2167"></a><span class="ln">2167</span>                        <span class="hljs-comment">// the middle of a word (&quot;fixture&quot; / &quot;s&quot;).</span>
<a id="L2168"></a><span class="ln">2168</span>                        <span class="hljs-comment">// Split after a `/` or a `\` (the separator stays with the part before it).</span>
<a id="L2169"></a><span class="ln">2169</span>                        <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">RegularExpressions</span>.<span class="hljs-title">Regex</span>.<span class="hljs-title">Split</span>(s.<span class="hljs-title">WorkingDir</span>, <span class="hljs-string">@&quot;(?&lt;=[/\\])&quot;</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.toList <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.mapi (<span class="hljs-keyword">fun</span> index part <span class="hljs-symbol">-&gt;</span>
<a id="L2170"></a><span class="ln">2170</span>                          <span class="hljs-keyword">match</span> index <span class="hljs-keyword">with</span>
<a id="L2171"></a><span class="ln">2171</span>                          <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> [ textEnc part ]
<a id="L2172"></a><span class="ln">2172</span>                          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;&lt;wbr&gt;&quot;</span>; textEnc part ])
<a id="L2173"></a><span class="ln">2173</span>                          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.concat ]
<a id="L2174"></a><span class="ln">2174</span>                  <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2175"></a><span class="ln">2175</span>                ]
<a id="L2176"></a><span class="ln">2176</span>              ]
<a id="L2177"></a><span class="ln">2177</span>              <span class="hljs-comment">// Which project this session is on, and a way to change it. A session</span>
<a id="L2178"></a><span class="ln">2178</span>              <span class="hljs-comment">// card used to show only a working directory, so &quot;which project is</span>
<a id="L2179"></a><span class="ln">2179</span>              <span class="hljs-comment">// loaded?&quot; — the single most common question — had no answer on screen,</span>
<a id="L2180"></a><span class="ln">2180</span>              <span class="hljs-comment">// and a root holding several projects offered no way to switch between</span>
<a id="L2181"></a><span class="ln">2181</span>              <span class="hljs-comment">// them. One &lt;select&gt; of the root&#39;s projects, server-rendered with the</span>
<a id="L2182"></a><span class="ln">2182</span>              <span class="hljs-comment">// loaded one selected, mirroring the run-target picker&#39;s shape.</span>
<a id="L2183"></a><span class="ln">2183</span>              <span class="hljs-keyword">match</span> s.<span class="hljs-title">WorkingDir</span> <span class="hljs-keyword">with</span>
<a id="L2184"></a><span class="ln">2184</span>              <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2185"></a><span class="ln">2185</span>              <span class="hljs-symbol">|</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L2186"></a><span class="ln">2186</span>                <span class="hljs-keyword">match</span> renderProjectChoices dir s.<span class="hljs-title">ProjectRoles</span> <span class="hljs-keyword">with</span>
<a id="L2187"></a><span class="ln">2187</span>                <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> ()
<a id="L2188"></a><span class="ln">2188</span>                <span class="hljs-symbol">|</span> choices <span class="hljs-symbol">-&gt;</span>
<a id="L2189"></a><span class="ln">2189</span>                   <span class="hljs-keyword">let</span> selectId <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;project-select-%s&quot;</span> sid
<a id="L2190"></a><span class="ln">2190</span>                   <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-card-projects&quot;</span> ] [
<a id="L2191"></a><span class="ln">2191</span>                     <span class="hljs-title">Elem</span>.label
<a id="L2192"></a><span class="ln">2192</span>                       [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-projects-label&quot;</span>; <span class="hljs-title">Attr</span>.for&#39; selectId ]
<a id="L2193"></a><span class="ln">2193</span>                       [ textEnc <span class="hljs-string">&quot;Project&quot;</span> ]
<a id="L2194"></a><span class="ln">2194</span>                     <span class="hljs-title">Elem</span>.<span class="hljs-keyword">select</span>
<a id="L2195"></a><span class="ln">2195</span>                       [ <span class="hljs-title">Attr</span>.id selectId
<a id="L2196"></a><span class="ln">2196</span>                         <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-project-select&quot;</span>
<a id="L2197"></a><span class="ln">2197</span>                         <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;Switch this session to another project in this directory&quot;</span>
<a id="L2198"></a><span class="ln">2198</span>                         <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;title&quot;</span> <span class="hljs-string">&quot;Switch this session to another project in this directory&quot;</span>
<a id="L2199"></a><span class="ln">2199</span>                         <span class="hljs-comment">// Recreating the session is destructive (the REPL&#39;s bindings go</span>
<a id="L2200"></a><span class="ln">2200</span>                         <span class="hljs-comment">// with the old worker), so it is an explicit button, never an</span>
<a id="L2201"></a><span class="ln">2201</span>                         <span class="hljs-comment">// on-change surprise.</span>
<a id="L2202"></a><span class="ln">2202</span>                         <span class="hljs-title">Sink</span>.onEvent
<a id="L2203"></a><span class="ln">2203</span>                           (<span class="hljs-title">DomEvent</span>.<span class="hljs-title">Change</span>,
<a id="L2204"></a><span class="ln">2204</span>                            sprintf <span class="hljs-string">&quot;document.getElementById(%s).removeAttribute(&#39;disabled&#39;)&quot;</span> (<span class="hljs-title">Sink</span>.jsArg (<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;project-apply-%s&quot;</span> sid)))) ]
<a id="L2205"></a><span class="ln">2205</span>                       (choices
<a id="L2206"></a><span class="ln">2206</span>                        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (value, text, isSelected) <span class="hljs-symbol">-&gt;</span>
<a id="L2207"></a><span class="ln">2207</span>                          <span class="hljs-title">Elem</span>.option
<a id="L2208"></a><span class="ln">2208</span>                            ([ <span class="hljs-title">Attr</span>.value (attrEnc value) ]
<a id="L2209"></a><span class="ln">2209</span>                             <span class="hljs-symbol">@</span> (<span class="hljs-keyword">match</span> isSelected <span class="hljs-keyword">with</span>
<a id="L2210"></a><span class="ln">2210</span>                                <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;selected&quot;</span> <span class="hljs-string">&quot;selected&quot;</span> ]
<a id="L2211"></a><span class="ln">2211</span>                                <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []))
<a id="L2212"></a><span class="ln">2212</span>                            [ textEnc text ]))
<a id="L2213"></a><span class="ln">2213</span>                     <span class="hljs-title">Elem</span>.button
<a id="L2214"></a><span class="ln">2214</span>                       [ <span class="hljs-title">Attr</span>.id (sprintf <span class="hljs-string">&quot;project-apply-%s&quot;</span> sid)
<a id="L2215"></a><span class="ln">2215</span>                         <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-btn&quot;</span>
<a id="L2216"></a><span class="ln">2216</span>                         <span class="hljs-title">Attr</span>.disabled
<a id="L2217"></a><span class="ln">2217</span>                         <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;Load the selected project — restarts this session, losing its REPL bindings&quot;</span>
<a id="L2218"></a><span class="ln">2218</span>                         <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;title&quot;</span> <span class="hljs-string">&quot;Load the selected project — restarts this session, losing its REPL bindings&quot;</span>
<a id="L2219"></a><span class="ln">2219</span>                         <span class="hljs-title">Sink</span>.onEvent
<a id="L2220"></a><span class="ln">2220</span>                           (<span class="hljs-title">DomEvent</span>.<span class="hljs-title">Click</span>,
<a id="L2221"></a><span class="ln">2221</span>                            sprintf
<a id="L2222"></a><span class="ln">2222</span>                              <span class="hljs-string">&quot;@post(%s + encodeURIComponent(document.getElementById(%s).value))&quot;</span>
<a id="L2223"></a><span class="ln">2223</span>                              (<span class="hljs-title">Sink</span>.jsArg (<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;/dashboard/session/set-project/%s?project=&quot;</span> (<span class="hljs-title">Uri</span>.<span class="hljs-title">EscapeDataString</span> sid))))
<a id="L2224"></a><span class="ln">2224</span>                              (<span class="hljs-title">Sink</span>.jsArg (<span class="hljs-title">UserText</span>.ofString selectId))) ]
<a id="L2225"></a><span class="ln">2225</span>                       [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;⏎&quot;</span> ]
<a id="L2226"></a><span class="ln">2226</span>                   ]
<a id="L2227"></a><span class="ln">2227</span>              <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-card-actions&quot;</span> ] [
<a id="L2228"></a><span class="ln">2228</span>                <span class="hljs-comment">// The picker sets the viewed-session signal first, so switching another card cannot retarget this one.</span>
<a id="L2229"></a><span class="ln">2229</span>                renderWorkflowSwitcher (labelFor s.<span class="hljs-title">Id</span>) (<span class="hljs-title">WorkerProtocol</span>.<span class="hljs-title">SessionId</span>.value s.<span class="hljs-title">Id</span>)
<a id="L2230"></a><span class="ln">2230</span>                <span class="hljs-comment">// Warmup auto-open state icon (color-coded on/off, tooltip explains, click toggles)</span>
<a id="L2231"></a><span class="ln">2231</span>                (<span class="hljs-keyword">match</span> s.<span class="hljs-title">WorkingDir</span>.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L2232"></a><span class="ln">2232</span>                 <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> renderAutoOpenToggleIcon <span class="hljs-literal">true</span>
<a id="L2233"></a><span class="ln">2233</span>                 <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> renderAutoOpenToggleIcon (<span class="hljs-title">DirectoryConfig</span>.autoOpenNamespacesForDirectory s.<span class="hljs-title">WorkingDir</span>))
<a id="L2234"></a><span class="ln">2234</span>                <span class="hljs-keyword">match</span> isViewing <span class="hljs-keyword">with</span>
<a id="L2235"></a><span class="ln">2235</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2236"></a><span class="ln">2236</span>                  <span class="hljs-title">Elem</span>.button
<a id="L2237"></a><span class="ln">2237</span>                    [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-btn&quot;</span>
<a id="L2238"></a><span class="ln">2238</span>                      <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span><span class="hljs-string">&quot;Switch — show this session&#39;s output here&quot;</span>
<a id="L2239"></a><span class="ln">2239</span>                      <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;title&quot;</span> <span class="hljs-string">&quot;Switch — show this session&#39;s output here&quot;</span>
<a id="L2240"></a><span class="ln">2240</span>                      <span class="hljs-title">Sink</span>.onClick (<span class="hljs-title">Sink</span>.post (sprintf <span class="hljs-string">&quot;/dashboard/session/switch/%s&quot;</span> sid)) ]
<a id="L2241"></a><span class="ln">2241</span>                    [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;⇄&quot;</span> ]
<a id="L2242"></a><span class="ln">2242</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2243"></a><span class="ln">2243</span>                <span class="hljs-comment">// Run App — for sessions that own an executable project. Every app</span>
<a id="L2244"></a><span class="ln">2244</span>                <span class="hljs-comment">// state has its own control: starting, running (with a link), and</span>
<a id="L2245"></a><span class="ln">2245</span>                <span class="hljs-comment">// how the last run ended in the run button&#39;s tooltip.</span>
<a id="L2246"></a><span class="ln">2246</span>                <span class="hljs-keyword">let</span> runnable <span class="hljs-symbol">=</span>
<a id="L2247"></a><span class="ln">2247</span>                  s.<span class="hljs-title">ProjectRoles</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> p.<span class="hljs-title">Role</span> <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">ProjectLoading</span>.<span class="hljs-title">ProjectRole</span>.<span class="hljs-title">Executable</span>)
<a id="L2248"></a><span class="ln">2248</span>                <span class="hljs-keyword">let</span> runTitle (name<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L2249"></a><span class="ln">2249</span>                  <span class="hljs-keyword">match</span> s.<span class="hljs-title">App</span> <span class="hljs-keyword">with</span>
<a id="L2250"></a><span class="ln">2250</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">Exited</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">Crashed</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">CouldNotStart</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">BuildFailed</span> _ <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">LostTrack</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L2251"></a><span class="ln">2251</span>                    sprintf <span class="hljs-string">&quot;Run %s with hot reload — last run: %s&quot;</span> name (<span class="hljs-title">AppRun</span>.describeState s.<span class="hljs-title">App</span>)
<a id="L2252"></a><span class="ln">2252</span>                  <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L2253"></a><span class="ln">2253</span>                    sprintf <span class="hljs-string">&quot;Run %s with hot reload (an Interactive session restarts into HotReload first, losing its REPL bindings)&quot;</span> name
<a id="L2254"></a><span class="ln">2254</span>                <span class="hljs-keyword">match</span> runnable, s.<span class="hljs-title">App</span> <span class="hljs-keyword">with</span>
<a id="L2255"></a><span class="ln">2255</span>                <span class="hljs-symbol">|</span> [], _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L2256"></a><span class="ln">2256</span>                <span class="hljs-symbol">|</span> _, <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">Running</span> app <span class="hljs-symbol">-&gt;</span>
<a id="L2257"></a><span class="ln">2257</span>                  <span class="hljs-keyword">match</span> app.<span class="hljs-title">Endpoint</span> <span class="hljs-keyword">with</span>
<a id="L2258"></a><span class="ln">2258</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppEndpoint</span>.<span class="hljs-title">Http</span> (url, _) <span class="hljs-symbol">-&gt;</span>
<a id="L2259"></a><span class="ln">2259</span>                    <span class="hljs-title">Elem</span>.a
<a id="L2260"></a><span class="ln">2260</span>                      [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-btn session-btn-link&quot;</span>
<a id="L2261"></a><span class="ln">2261</span>                        <span class="hljs-title">Attr</span>.href (attrEnc url)
<a id="L2262"></a><span class="ln">2262</span>                        <span class="hljs-title">Attr</span>.target <span class="hljs-string">&quot;_blank&quot;</span>
<a id="L2263"></a><span class="ln">2263</span>                        <span class="hljs-title">Attr</span>.rel <span class="hljs-string">&quot;noopener&quot;</span>
<a id="L2264"></a><span class="ln">2264</span>                        <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span>(<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;Open %s — save a source file to hot reload it&quot;</span> url))
<a id="L2265"></a><span class="ln">2265</span>                        <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;title&quot;</span> (<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;Open %s — save a source file to hot reload it&quot;</span> url)) ]
<a id="L2266"></a><span class="ln">2266</span>                      [ textEnc (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Open</span>) ]
<a id="L2267"></a><span class="ln">2267</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppEndpoint</span>.<span class="hljs-title">NoServer</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2268"></a><span class="ln">2268</span>                  <span class="hljs-title">Elem</span>.button
<a id="L2269"></a><span class="ln">2269</span>                    [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-btn session-btn-success&quot;</span>
<a id="L2270"></a><span class="ln">2270</span>                      testid <span class="hljs-string">&quot;stop-app&quot;</span>
<a id="L2271"></a><span class="ln">2271</span>                      <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span>(<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;Stop App — %s&quot;</span> (<span class="hljs-title">AppRun</span>.describeState s.<span class="hljs-title">App</span>)))
<a id="L2272"></a><span class="ln">2272</span>                      <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;title&quot;</span> (<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;Stop App — %s&quot;</span> (<span class="hljs-title">AppRun</span>.describeState s.<span class="hljs-title">App</span>)))
<a id="L2273"></a><span class="ln">2273</span>                      <span class="hljs-title">Sink</span>.onClick (<span class="hljs-title">Sink</span>.post (sprintf <span class="hljs-string">&quot;/dashboard/stop-app/%s&quot;</span> sid)) ]
<a id="L2274"></a><span class="ln">2274</span>                    [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;■&quot;</span> ]
<a id="L2275"></a><span class="ln">2275</span>                <span class="hljs-symbol">|</span> _, <span class="hljs-title">AppRun</span>.<span class="hljs-title">AppRunState</span>.<span class="hljs-title">Starting</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L2276"></a><span class="ln">2276</span>                  <span class="hljs-title">Elem</span>.button
<a id="L2277"></a><span class="ln">2277</span>                    [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-btn&quot;</span>
<a id="L2278"></a><span class="ln">2278</span>                      <span class="hljs-title">Attr</span>.disabled
<a id="L2279"></a><span class="ln">2279</span>                      <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span>(<span class="hljs-title">UserText</span>.ofString (<span class="hljs-title">AppRun</span>.describeState s.<span class="hljs-title">App</span>))
<a id="L2280"></a><span class="ln">2280</span>                      <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;title&quot;</span> (<span class="hljs-title">UserText</span>.ofString (<span class="hljs-title">AppRun</span>.describeState s.<span class="hljs-title">App</span>)) ]
<a id="L2281"></a><span class="ln">2281</span>                    [ textEnc (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span>) ]
<a id="L2282"></a><span class="ln">2282</span>                <span class="hljs-symbol">|</span> [ project ], _ <span class="hljs-symbol">-&gt;</span>
<a id="L2283"></a><span class="ln">2283</span>                  <span class="hljs-title">Elem</span>.button
<a id="L2284"></a><span class="ln">2284</span>                    [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-btn session-btn-primary&quot;</span>
<a id="L2285"></a><span class="ln">2285</span>                      testid <span class="hljs-string">&quot;run-app&quot;</span>
<a id="L2286"></a><span class="ln">2286</span>                      <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span>(<span class="hljs-title">UserText</span>.ofString (runTitle (<span class="hljs-title">AppRun</span>.projectName project.<span class="hljs-title">Path</span>)))
<a id="L2287"></a><span class="ln">2287</span>                      <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;title&quot;</span> (<span class="hljs-title">UserText</span>.ofString (runTitle (<span class="hljs-title">AppRun</span>.projectName project.<span class="hljs-title">Path</span>)))
<a id="L2288"></a><span class="ln">2288</span>                      <span class="hljs-title">Sink</span>.onClick (<span class="hljs-title">Sink</span>.post (sprintf <span class="hljs-string">&quot;/dashboard/run-app/%s&quot;</span> sid)) ]
<a id="L2289"></a><span class="ln">2289</span>                    [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;▶&quot;</span> ]
<a id="L2290"></a><span class="ln">2290</span>                <span class="hljs-symbol">|</span> projects, _ <span class="hljs-symbol">-&gt;</span>
<a id="L2291"></a><span class="ln">2291</span>                  <span class="hljs-comment">// Several executables: a dropdown to choose which to run</span>
<a id="L2292"></a><span class="ln">2292</span>                  <span class="hljs-comment">// (defaulting to the session&#39;s active/loaded project) plus one</span>
<a id="L2293"></a><span class="ln">2293</span>                  <span class="hljs-comment">// Run button — not a wall of per-project buttons. A plain</span>
<a id="L2294"></a><span class="ln">2294</span>                  <span class="hljs-comment">// &lt;select&gt; with the server-rendered &lt;option selected&gt;; the Run</span>
<a id="L2295"></a><span class="ln">2295</span>                  <span class="hljs-comment">// button reads its value at click, so an attacker-influenced</span>
<a id="L2296"></a><span class="ln">2296</span>                  <span class="hljs-comment">// .fsproj name never lands in a signal or raw in the DOM.</span>
<a id="L2297"></a><span class="ln">2297</span>                  <span class="hljs-keyword">let</span> selectId <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;run-select-%s&quot;</span> sid
<a id="L2298"></a><span class="ln">2298</span>                  <span class="hljs-keyword">let</span> names <span class="hljs-symbol">=</span> projects <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AppRun</span>.projectName p.<span class="hljs-title">Path</span>)
<a id="L2299"></a><span class="ln">2299</span>                  <span class="hljs-keyword">let</span> defaultName <span class="hljs-symbol">=</span>
<a id="L2300"></a><span class="ln">2300</span>                    <span class="hljs-keyword">match</span> s.<span class="hljs-title">ActiveProject</span> <span class="hljs-keyword">with</span>
<a id="L2301"></a><span class="ln">2301</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> active <span class="hljs-symbol">-&gt;</span>
<a id="L2302"></a><span class="ln">2302</span>                      <span class="hljs-keyword">match</span> projects <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.tryFind (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span> p.<span class="hljs-title">Path</span> <span class="hljs-symbol">=</span> active <span class="hljs-symbol">||</span> <span class="hljs-title">AppRun</span>.projectName p.<span class="hljs-title">Path</span> <span class="hljs-symbol">=</span> active) <span class="hljs-keyword">with</span>
<a id="L2303"></a><span class="ln">2303</span>                      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> p <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">AppRun</span>.projectName p.<span class="hljs-title">Path</span>
<a id="L2304"></a><span class="ln">2304</span>                      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">List</span>.head names
<a id="L2305"></a><span class="ln">2305</span>                    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">List</span>.head names
<a id="L2306"></a><span class="ln">2306</span>                  <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-run-picker&quot;</span> ] [
<a id="L2307"></a><span class="ln">2307</span>                    <span class="hljs-title">Elem</span>.<span class="hljs-keyword">select</span>
<a id="L2308"></a><span class="ln">2308</span>                      [ <span class="hljs-title">Attr</span>.id selectId
<a id="L2309"></a><span class="ln">2309</span>                        <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-run-select&quot;</span>
<a id="L2310"></a><span class="ln">2310</span>                        <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span><span class="hljs-string">&quot;Choose which executable to run with hot reload&quot;</span>
<a id="L2311"></a><span class="ln">2311</span>                        <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;title&quot;</span> <span class="hljs-string">&quot;Choose which executable to run with hot reload&quot;</span> ]
<a id="L2312"></a><span class="ln">2312</span>                      (names <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> n <span class="hljs-symbol">-&gt;</span>
<a id="L2313"></a><span class="ln">2313</span>                        <span class="hljs-title">Elem</span>.option
<a id="L2314"></a><span class="ln">2314</span>                          ([ <span class="hljs-title">Attr</span>.value (attrEnc n) ] <span class="hljs-symbol">@</span> (<span class="hljs-keyword">match</span> n <span class="hljs-symbol">=</span> defaultName <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;selected&quot;</span> <span class="hljs-string">&quot;selected&quot;</span> ] <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> []))
<a id="L2315"></a><span class="ln">2315</span>                          [ textEnc n ]))
<a id="L2316"></a><span class="ln">2316</span>                    <span class="hljs-title">Elem</span>.button
<a id="L2317"></a><span class="ln">2317</span>                      [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-btn session-btn-primary&quot;</span>
<a id="L2318"></a><span class="ln">2318</span>                        testid <span class="hljs-string">&quot;run-app&quot;</span>
<a id="L2319"></a><span class="ln">2319</span>                        <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span><span class="hljs-string">&quot;Run the selected project with hot reload&quot;</span>
<a id="L2320"></a><span class="ln">2320</span>                        <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;title&quot;</span> <span class="hljs-string">&quot;Run the selected project with hot reload&quot;</span>
<a id="L2321"></a><span class="ln">2321</span>                        <span class="hljs-title">Sink</span>.onEvent
<a id="L2322"></a><span class="ln">2322</span>                          (<span class="hljs-title">DomEvent</span>.<span class="hljs-title">Click</span>,
<a id="L2323"></a><span class="ln">2323</span>                           sprintf
<a id="L2324"></a><span class="ln">2324</span>                             <span class="hljs-string">&quot;@post(%s + encodeURIComponent(document.getElementById(%s).value))&quot;</span>
<a id="L2325"></a><span class="ln">2325</span>                             (<span class="hljs-title">Sink</span>.jsArg (<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;/dashboard/run-app/%s/&quot;</span> (<span class="hljs-title">Uri</span>.<span class="hljs-title">EscapeDataString</span> sid))))
<a id="L2326"></a><span class="ln">2326</span>                             (<span class="hljs-title">Sink</span>.jsArg (<span class="hljs-title">UserText</span>.ofString selectId))) ]
<a id="L2327"></a><span class="ln">2327</span>                      [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;▶&quot;</span> ]
<a id="L2328"></a><span class="ln">2328</span>                  ]
<a id="L2329"></a><span class="ln">2329</span>                <span class="hljs-title">Elem</span>.button
<a id="L2330"></a><span class="ln">2330</span>                  [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-btn session-btn-danger&quot;</span>
<a id="L2331"></a><span class="ln">2331</span>                    <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span> (<span class="hljs-title">UserText</span>.ofString (<span class="hljs-title">TeardownButton</span>.name <span class="hljs-title">TeardownButton</span>.<span class="hljs-title">Stop</span>))
<a id="L2332"></a><span class="ln">2332</span>                    <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;title&quot;</span> (<span class="hljs-title">UserText</span>.ofString (<span class="hljs-title">TeardownButton</span>.name <span class="hljs-title">TeardownButton</span>.<span class="hljs-title">Stop</span>))
<a id="L2333"></a><span class="ln">2333</span>                    <span class="hljs-title">Sink</span>.onClick (<span class="hljs-title">Sink</span>.post (sprintf <span class="hljs-string">&quot;/dashboard/session/stop/%s&quot;</span> sid)) ]
<a id="L2334"></a><span class="ln">2334</span>                  [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;■&quot;</span> ]
<a id="L2335"></a><span class="ln">2335</span>                <span class="hljs-title">Elem</span>.button
<a id="L2336"></a><span class="ln">2336</span>                  [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-btn session-btn-warn&quot;</span>
<a id="L2337"></a><span class="ln">2337</span>                    <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span> (<span class="hljs-title">UserText</span>.ofString (<span class="hljs-title">TeardownButton</span>.name <span class="hljs-title">TeardownButton</span>.<span class="hljs-title">Close</span>))
<a id="L2338"></a><span class="ln">2338</span>                    <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;title&quot;</span> (<span class="hljs-title">UserText</span>.ofString (<span class="hljs-title">TeardownButton</span>.name <span class="hljs-title">TeardownButton</span>.<span class="hljs-title">Close</span>))
<a id="L2339"></a><span class="ln">2339</span>                    <span class="hljs-title">Sink</span>.onClick (<span class="hljs-title">Sink</span>.post (sprintf <span class="hljs-string">&quot;/dashboard/session/dispose/%s&quot;</span> sid)) ]
<a id="L2340"></a><span class="ln">2340</span>                  [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;⌫&quot;</span> ]
<a id="L2341"></a><span class="ln">2341</span>                <span class="hljs-comment">// Purge is the irreversible teardown level — it deletes binaries</span>
<a id="L2342"></a><span class="ln">2342</span>                <span class="hljs-comment">// AND the manifest entry, not just the running session — and it</span>
<a id="L2343"></a><span class="ln">2343</span>                <span class="hljs-comment">// sits 28px from Stop with no other affordance distinguishing</span>
<a id="L2344"></a><span class="ln">2344</span>                <span class="hljs-comment">// it. It read as destructive (danger-red, explicit label) but</span>
<a id="L2345"></a><span class="ln">2345</span>                <span class="hljs-comment">// fired on a single unconfirmed click; a native confirm() gate</span>
<a id="L2346"></a><span class="ln">2346</span>                <span class="hljs-comment">// now sits between the click and the request, matching the</span>
<a id="L2347"></a><span class="ln">2347</span>                <span class="hljs-comment">// severity the label already claims.</span>
<a id="L2348"></a><span class="ln">2348</span>                <span class="hljs-title">Elem</span>.button
<a id="L2349"></a><span class="ln">2349</span>                  [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-btn session-btn-danger&quot;</span>
<a id="L2350"></a><span class="ln">2350</span>                    <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span> (<span class="hljs-title">UserText</span>.ofString (<span class="hljs-title">TeardownButton</span>.name <span class="hljs-title">TeardownButton</span>.<span class="hljs-title">Delete</span>))
<a id="L2351"></a><span class="ln">2351</span>                    <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;title&quot;</span> (<span class="hljs-title">UserText</span>.ofString (<span class="hljs-title">TeardownButton</span>.name <span class="hljs-title">TeardownButton</span>.<span class="hljs-title">Delete</span>))
<a id="L2352"></a><span class="ln">2352</span>                    <span class="hljs-title">Sink</span>.onEvent
<a id="L2353"></a><span class="ln">2353</span>                      (<span class="hljs-title">DomEvent</span>.<span class="hljs-title">Click</span>,
<a id="L2354"></a><span class="ln">2354</span>                       sprintf
<a id="L2355"></a><span class="ln">2355</span>                         <span class="hljs-string">&quot;if(confirm(%s)){%s}&quot;</span>
<a id="L2356"></a><span class="ln">2356</span>                         (<span class="hljs-title">Sink</span>.jsArg (<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;Delete session %s? This deletes its saved binaries and manifest entry. This cannot be undone.&quot;</span> sid)))
<a id="L2357"></a><span class="ln">2357</span>                         (<span class="hljs-title">Sink</span>.post (sprintf <span class="hljs-string">&quot;/dashboard/session/purge/%s&quot;</span> sid))) ]
<a id="L2358"></a><span class="ln">2358</span>                  [ textEnc (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Remove</span>) ]
<a id="L2359"></a><span class="ln">2359</span>              ]
<a id="L2360"></a><span class="ln">2360</span>              <span class="hljs-comment">// Each control now carries its own hover title and accessible name.</span>
<a id="L2361"></a><span class="ln">2361</span>              <span class="hljs-comment">// Collapsible test status grid (one legible cell per test)</span>
<a id="L2362"></a><span class="ln">2362</span>              <span class="hljs-keyword">match</span> <span class="hljs-title">PanelContext</span>.testGrid s.<span class="hljs-title">TestTreemapEntries</span>.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L2363"></a><span class="ln">2363</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Hidden</span> _
<a id="L2364"></a><span class="ln">2364</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Quiet</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L2365"></a><span class="ln">2365</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Shown</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2366"></a><span class="ln">2366</span>                <span class="hljs-keyword">let</span> totalMs <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTesting</span>.<span class="hljs-title">TestStatusGrid</span>.totalDurationMs s.<span class="hljs-title">TestTreemapEntries</span>
<a id="L2367"></a><span class="ln">2367</span>                <span class="hljs-keyword">let</span> timedCount <span class="hljs-symbol">=</span> s.<span class="hljs-title">TestTreemapEntries</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span> e.<span class="hljs-title">DurationMs</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0.0</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.length
<a id="L2368"></a><span class="ln">2368</span>                <span class="hljs-keyword">let</span> durationLabel <span class="hljs-symbol">=</span>
<a id="L2369"></a><span class="ln">2369</span>                  <span class="hljs-keyword">match</span> totalMs <span class="hljs-keyword">with</span>
<a id="L2370"></a><span class="ln">2370</span>                  <span class="hljs-symbol">|</span> ms <span class="hljs-keyword">when</span> ms <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">1000.0</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%.1fs&quot;</span> (ms <span class="hljs-symbol">/</span> <span class="hljs-number">1000.0</span>)
<a id="L2371"></a><span class="ln">2371</span>                  <span class="hljs-symbol">|</span> ms <span class="hljs-keyword">when</span> ms <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0.0</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%.0fms&quot;</span> ms
<a id="L2372"></a><span class="ln">2372</span>                  <span class="hljs-comment">// Untimed tests are recorded as Timeouts.notRun, so summing</span>
<a id="L2373"></a><span class="ln">2373</span>                  <span class="hljs-comment">// durations says nothing about how long they take. Saying</span>
<a id="L2374"></a><span class="ln">2374</span>                  <span class="hljs-comment">// &quot;0ms&quot; for a 14,360-test run implied the suite was instant.</span>
<a id="L2375"></a><span class="ln">2375</span>                  <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;no timed tests (%d untimed)&quot;</span> (s.<span class="hljs-title">TestTreemapEntries</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> timedCount)
<a id="L2376"></a><span class="ln">2376</span>                signalDetails
<a id="L2377"></a><span class="ln">2377</span>                  (sprintf <span class="hljs-string">&quot;testTreemapOpen_%s&quot;</span> sid)
<a id="L2378"></a><span class="ln">2378</span>                  [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 4px; font-size: 0.857rem;&quot;</span> ]
<a id="L2379"></a><span class="ln">2379</span>                  [ <span class="hljs-title">Elem</span>.summary
<a id="L2380"></a><span class="ln">2380</span>                      [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor:pointer;color:var(--fg-dim);user-select:none;&quot;</span> ]
<a id="L2381"></a><span class="ln">2381</span>                      [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Test</span>)
<a id="L2382"></a><span class="ln">2382</span>                        textEnc (sprintf <span class="hljs-string">&quot;%d tests &#183; %s&quot;</span> s.<span class="hljs-title">TestTreemapEntries</span>.<span class="hljs-title">Length</span> durationLabel) ]
<a id="L2383"></a><span class="ln">2383</span>                    renderTestFilterBar s.<span class="hljs-title">TestTreemapEntries</span>
<a id="L2384"></a><span class="ln">2384</span>                    renderTestTreemap s.<span class="hljs-title">TestTreemapEntries</span> ]
<a id="L2385"></a><span class="ln">2385</span>              <span class="hljs-comment">// Collapsible coverage treemap (WinDirStat/WizTree-style drill-down:</span>
<a id="L2386"></a><span class="ln">2386</span>              <span class="hljs-comment">// solution -&gt; project -&gt; file -&gt; symbol, area = probe count)</span>
<a id="L2387"></a><span class="ln">2387</span>              <span class="hljs-keyword">match</span> s.<span class="hljs-title">CoverageTreemap</span> <span class="hljs-keyword">with</span>
<a id="L2388"></a><span class="ln">2388</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> root <span class="hljs-keyword">when</span> <span class="hljs-title">PanelContext</span>.coverageMap (<span class="hljs-title">Some</span> root.<span class="hljs-title">ProbeCount</span>) <span class="hljs-symbol">=</span> <span class="hljs-title">PanelPresence</span>.<span class="hljs-title">Shown</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2389"></a><span class="ln">2389</span>                <span class="hljs-keyword">let</span> pct <span class="hljs-symbol">=</span> coveragePercent root.<span class="hljs-title">ProbeCount</span> root.<span class="hljs-title">CoveredCount</span>
<a id="L2390"></a><span class="ln">2390</span>                signalDetails
<a id="L2391"></a><span class="ln">2391</span>                  (sprintf <span class="hljs-string">&quot;coverageTreemapOpen_%s&quot;</span> sid)
<a id="L2392"></a><span class="ln">2392</span>                  [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 4px; font-size: 0.857rem;&quot;</span> ]
<a id="L2393"></a><span class="ln">2393</span>                  [ <span class="hljs-title">Elem</span>.summary
<a id="L2394"></a><span class="ln">2394</span>                      [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor:pointer;color:var(--fg-dim);user-select:none;&quot;</span> ]
<a id="L2395"></a><span class="ln">2395</span>                      [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;\U0001F5FA &quot;</span>
<a id="L2396"></a><span class="ln">2396</span>                        textEnc (sprintf <span class="hljs-string">&quot;coverage map &#183; %.0f%% (%d/%d probes)&quot;</span> pct root.<span class="hljs-title">CoveredCount</span> root.<span class="hljs-title">ProbeCount</span>) ]
<a id="L2397"></a><span class="ln">2397</span>                    renderCoverageTreemap sid s.<span class="hljs-title">CoverageTreemap</span> ]
<a id="L2398"></a><span class="ln">2398</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _
<a id="L2399"></a><span class="ln">2399</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2400"></a><span class="ln">2400</span>              <span class="hljs-comment">// (Bound-values explorer removed from the session card — bindings</span>
<a id="L2401"></a><span class="ln">2401</span>              <span class="hljs-comment">// are not a per-card concern; they live in the Bindings panel.)</span>
<a id="L2402"></a><span class="ln">2402</span>            ]
<a id="L2403"></a><span class="ln">2403</span>        <span class="hljs-comment">// A session the daemon is taking down shows the same Stopping card to every render, never the live one.</span>
<a id="L2404"></a><span class="ln">2404</span>        <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> sessions <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.mapi (<span class="hljs-keyword">fun</span> i (s<span class="hljs-symbol">:</span> <span class="hljs-title">ParsedSession</span>) <span class="hljs-symbol">-&gt;</span>
<a id="L2405"></a><span class="ln">2405</span>          <span class="hljs-keyword">match</span> s.<span class="hljs-title">Teardown</span> <span class="hljs-keyword">with</span>
<a id="L2406"></a><span class="ln">2406</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">TeardownState</span>.<span class="hljs-title">TearingDown</span> teardown <span class="hljs-symbol">-&gt;</span> renderTeardownCard teardown s.<span class="hljs-title">Id</span>
<a id="L2407"></a><span class="ln">2407</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">TeardownState</span>.<span class="hljs-title">NotTearingDown</span> <span class="hljs-symbol">-&gt;</span> ordinaryCard i s)
<a id="L2408"></a><span class="ln">2408</span>      <span class="hljs-comment">// A positional legend (&quot;⇄ switch &#183; ■ stop &#183; ⌫ dispose &#183; ✕ purge&quot;) went</span>
<a id="L2409"></a><span class="ln">2409</span>      <span class="hljs-comment">// stale the moment a new button (◎/◌ auto-open) was added first in the</span>
<a id="L2410"></a><span class="ln">2410</span>      <span class="hljs-comment">// row without updating it — the FIRST glyph and its labeled meaning had</span>
<a id="L2411"></a><span class="ln">2411</span>      <span class="hljs-comment">// already drifted out of sync (roast-9 #7). Every button now carries its</span>
<a id="L2412"></a><span class="ln">2412</span>      <span class="hljs-comment">// own `aria-label` AND hover `title`, which cannot drift out of position</span>
<a id="L2413"></a><span class="ln">2413</span>      <span class="hljs-comment">// because it lives ON the control it describes — so the legend is</span>
<a id="L2414"></a><span class="ln">2414</span>      <span class="hljs-comment">// dropped rather than re-synced by hand a second time.</span>
<a id="L2415"></a><span class="ln">2415</span>      <span class="hljs-keyword">match</span> sessions.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">1</span> <span class="hljs-keyword">with</span>
<a id="L2416"></a><span class="ln">2416</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2417"></a><span class="ln">2417</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2418"></a><span class="ln">2418</span>        <span class="hljs-title">Elem</span>.div
<a id="L2419"></a><span class="ln">2419</span>          [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; justify-content: flex-end; align-items: center; padding: 4px 0; margin-top: 4px;&quot;</span> ]
<a id="L2420"></a><span class="ln">2420</span>          [
<a id="L2421"></a><span class="ln">2421</span>            <span class="hljs-title">Elem</span>.button
<a id="L2422"></a><span class="ln">2422</span>              [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-btn session-btn-danger&quot;</span>
<a id="L2423"></a><span class="ln">2423</span>                <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; padding: 1px 6px; width: auto;&quot;</span>
<a id="L2424"></a><span class="ln">2424</span>                <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;Stop Others — unload every session except the one you are viewing&quot;</span>
<a id="L2425"></a><span class="ln">2425</span>                <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;title&quot;</span> <span class="hljs-string">&quot;Stop Others — unload every session except the one you are viewing&quot;</span>
<a id="L2426"></a><span class="ln">2426</span>                <span class="hljs-title">Ds</span>.onClick (<span class="hljs-title">Ds</span>.post <span class="hljs-string">&quot;/dashboard/session/stop-others&quot;</span>) ]
<a id="L2427"></a><span class="ln">2427</span>              [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;■ stop others&quot;</span> ]
<a id="L2428"></a><span class="ln">2428</span>          ]
<a id="L2429"></a><span class="ln">2429</span>    ]
<a id="L2430"></a><span class="ln">2430</span>  
<a id="L2431"></a><span class="ln">2431</span>  
<a id="L2432"></a><span class="ln">2432</span>  
<a id="L2433"></a><span class="ln">2433</span>  
<a id="L2434"></a><span class="ln">2434</span>  
<a id="L2435"></a><span class="ln">2435</span>  
<a id="L2436"></a><span class="ln">2436</span>  <span class="hljs-comment">/// Backwards-compatible wrapper for callers that do not have live SessionInfos.</span>
<a id="L2437"></a><span class="ln">2437</span>  <span class="hljs-keyword">let</span> renderSessionsForSession (viewingSessionId<span class="hljs-symbol">:</span> string) (sessions<span class="hljs-symbol">:</span> <span class="hljs-title">ParsedSession</span> list) (creating<span class="hljs-symbol">:</span> bool) <span class="hljs-symbol">=</span>
<a id="L2438"></a><span class="ln">2438</span>    renderSessionsForSessionWithLabels viewingSessionId sessions creating <span class="hljs-title">Map</span>.empty
<a id="L2439"></a><span class="ln">2439</span>  
<a id="L2440"></a><span class="ln">2440</span>  <span class="hljs-comment">/// Render session eval history as a visual filmstrip — one card per recent eval.</span>
<a id="L2441"></a><span class="ln">2441</span>  <span class="hljs-comment">/// Collapsed by default; the summary line shows count + recent outcome icons at a glance.</span>
<a id="L2442"></a><span class="ln">2442</span>  <span class="hljs-keyword">let</span> renderSessionFilmstrip (entries<span class="hljs-symbol">:</span> <span class="hljs-title">FilmstripEntry</span> list) <span class="hljs-symbol">=</span>
<a id="L2443"></a><span class="ln">2443</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">FilmstripPanel</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;filmstrip-panel&quot;</span> ] [
<a id="L2444"></a><span class="ln">2444</span>      <span class="hljs-keyword">match</span> entries <span class="hljs-keyword">with</span>
<a id="L2445"></a><span class="ln">2445</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> ()
<a id="L2446"></a><span class="ln">2446</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L2447"></a><span class="ln">2447</span>        <span class="hljs-keyword">let</span> recentIcons <span class="hljs-symbol">=</span>
<a id="L2448"></a><span class="ln">2448</span>          entries
<a id="L2449"></a><span class="ln">2449</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.rev
<a id="L2450"></a><span class="ln">2450</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.truncate <span class="hljs-number">5</span>
<a id="L2451"></a><span class="ln">2451</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.rev
<a id="L2452"></a><span class="ln">2452</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L2453"></a><span class="ln">2453</span>            <span class="hljs-keyword">match</span> e.<span class="hljs-title">Outcome</span> <span class="hljs-keyword">with</span> <span class="hljs-title">EvalSuccess</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;✓&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-title">EvalError</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;✗&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-title">EvalCancelled</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;⊘&quot;</span>)
<a id="L2454"></a><span class="ln">2454</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;&quot;</span>
<a id="L2455"></a><span class="ln">2455</span>        signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">FilmstripOpen</span> [] [
<a id="L2456"></a><span class="ln">2456</span>          <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor: pointer; font-size: 0.857rem; color: var(--fg-dim); user-select: none;&quot;</span> ] [
<a id="L2457"></a><span class="ln">2457</span>            textEnc (sprintf <span class="hljs-string">&quot;%s %s  %s&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Time</span>) (evaluationsText entries.<span class="hljs-title">Length</span>) recentIcons)
<a id="L2458"></a><span class="ln">2458</span>          ]
<a id="L2459"></a><span class="ln">2459</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;filmstrip-frames&quot;</span> ] [
<a id="L2460"></a><span class="ln">2460</span>            <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> entries <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> e <span class="hljs-symbol">-&gt;</span>
<a id="L2461"></a><span class="ln">2461</span>              <span class="hljs-keyword">let</span> icon <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> e.<span class="hljs-title">Outcome</span> <span class="hljs-keyword">with</span> <span class="hljs-title">EvalSuccess</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;✓&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-title">EvalError</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;✗&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-title">EvalCancelled</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;⊘&quot;</span>
<a id="L2462"></a><span class="ln">2462</span>              <span class="hljs-keyword">let</span> speedCls <span class="hljs-symbol">=</span>
<a id="L2463"></a><span class="ln">2463</span>                <span class="hljs-keyword">match</span> e.<span class="hljs-title">DurationMs</span> <span class="hljs-keyword">with</span>
<a id="L2464"></a><span class="ln">2464</span>                <span class="hljs-symbol">|</span> ms <span class="hljs-keyword">when</span> ms <span class="hljs-symbol">&lt;</span> <span class="hljs-number">100L</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;eval-fast&quot;</span>
<a id="L2465"></a><span class="ln">2465</span>                <span class="hljs-symbol">|</span> ms <span class="hljs-keyword">when</span> ms <span class="hljs-symbol">&lt;=</span> <span class="hljs-number">500L</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;eval-medium&quot;</span>
<a id="L2466"></a><span class="ln">2466</span>                <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;eval-slow&quot;</span>
<a id="L2467"></a><span class="ln">2467</span>              <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; (sprintf <span class="hljs-string">&quot;filmstrip-frame %s&quot;</span> speedCls) ] [
<a id="L2468"></a><span class="ln">2468</span>                <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;frame-index&quot;</span> ] [ textEnc (sprintf <span class="hljs-string">&quot;#%d&quot;</span> e.<span class="hljs-title">Index</span>) ]
<a id="L2469"></a><span class="ln">2469</span>                <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;frame-icon&quot;</span> ] [ textEnc icon ]
<a id="L2470"></a><span class="ln">2470</span>                <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;frame-label&quot;</span> ] [ textEnc e.<span class="hljs-title">Label</span> ]
<a id="L2471"></a><span class="ln">2471</span>                <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;frame-duration&quot;</span> ] [ textEnc (sprintf <span class="hljs-string">&quot; %dms&quot;</span> e.<span class="hljs-title">DurationMs</span>) ]
<a id="L2472"></a><span class="ln">2472</span>              ])
<a id="L2473"></a><span class="ln">2473</span>          ]
<a id="L2474"></a><span class="ln">2474</span>        ]
<a id="L2475"></a><span class="ln">2475</span>    ]
<a id="L2476"></a><span class="ln">2476</span>  
<a id="L2477"></a><span class="ln">2477</span>  <span class="hljs-comment">/// Render current FSI diagnostics as a collapsible panel with emoji severity icons and a count badge.</span>
<a id="L2478"></a><span class="ln">2478</span>  <span class="hljs-comment">/// Silent when there are no diagnostics — clean state needs no confirmation.</span>
<a id="L2479"></a><span class="ln">2479</span>  <span class="hljs-comment">/// Uses &lt;details&gt;/&lt;summary&gt; so the user can collapse the error wall — consistent with</span>
<a id="L2480"></a><span class="ln">2480</span>  <span class="hljs-comment">/// failure narratives and filmstrip panels. The count badge stays visible when collapsed.</span>
<a id="L2481"></a><span class="ln">2481</span>  <span class="hljs-keyword">let</span> renderCurrentDiagnostics (diags<span class="hljs-symbol">:</span> <span class="hljs-title">Diagnostic</span> list) <span class="hljs-symbol">=</span>
<a id="L2482"></a><span class="ln">2482</span>    <span class="hljs-keyword">let</span> errorCount <span class="hljs-symbol">=</span> diags <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> d <span class="hljs-symbol">-&gt;</span> d.<span class="hljs-title">Severity</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DiagError</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.length
<a id="L2483"></a><span class="ln">2483</span>    <span class="hljs-keyword">let</span> warnCount <span class="hljs-symbol">=</span> diags <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> d <span class="hljs-symbol">-&gt;</span> d.<span class="hljs-title">Severity</span> <span class="hljs-symbol">=</span> <span class="hljs-title">DiagWarning</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.length
<a id="L2484"></a><span class="ln">2484</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">DiagnosticsPanel</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;diagnostics-panel&quot;</span> ] [
<a id="L2485"></a><span class="ln">2485</span>      <span class="hljs-keyword">match</span> diags.<span class="hljs-title">IsEmpty</span> <span class="hljs-keyword">with</span>
<a id="L2486"></a><span class="ln">2486</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2487"></a><span class="ln">2487</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2488"></a><span class="ln">2488</span>        <span class="hljs-keyword">let</span> plural n <span class="hljs-symbol">=</span> <span class="hljs-keyword">if</span> n <span class="hljs-symbol">=</span> <span class="hljs-number">1</span> <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;s&quot;</span>
<a id="L2489"></a><span class="ln">2489</span>        <span class="hljs-keyword">let</span> badgeNodes <span class="hljs-symbol">=</span>
<a id="L2490"></a><span class="ln">2490</span>          <span class="hljs-keyword">match</span> errorCount, warnCount <span class="hljs-keyword">with</span>
<a id="L2491"></a><span class="ln">2491</span>          <span class="hljs-symbol">|</span> e, <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Fail</span>); textEnc (sprintf <span class="hljs-string">&quot;%d error%s&quot;</span> e (plural e)) ]
<a id="L2492"></a><span class="ln">2492</span>          <span class="hljs-symbol">|</span> <span class="hljs-number">0</span>, w <span class="hljs-symbol">-&gt;</span> [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Warn</span>); textEnc (sprintf <span class="hljs-string">&quot;%d warning%s&quot;</span> w (plural w)) ]
<a id="L2493"></a><span class="ln">2493</span>          <span class="hljs-symbol">|</span> e, w <span class="hljs-symbol">-&gt;</span>
<a id="L2494"></a><span class="ln">2494</span>            [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Fail</span>)
<a id="L2495"></a><span class="ln">2495</span>              textEnc (sprintf <span class="hljs-string">&quot;%d error%s &#183; &quot;</span> e (plural e))
<a id="L2496"></a><span class="ln">2496</span>              textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Warn</span>)
<a id="L2497"></a><span class="ln">2497</span>              textEnc (sprintf <span class="hljs-string">&quot;%d warning%s&quot;</span> w (plural w)) ]
<a id="L2498"></a><span class="ln">2498</span>        signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">DiagnosticsOpen</span> [] [
<a id="L2499"></a><span class="ln">2499</span>          <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style disclosureSummaryStyle ] [
<a id="L2500"></a><span class="ln">2500</span>            <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;diag-count-badge&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-weight: bold; margin-right: 0.5rem;&quot;</span> ] badgeNodes
<a id="L2501"></a><span class="ln">2501</span>          ]
<a id="L2502"></a><span class="ln">2502</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.25rem;&quot;</span> ] [
<a id="L2503"></a><span class="ln">2503</span>            <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> diags <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> diag <span class="hljs-symbol">-&gt;</span>
<a id="L2504"></a><span class="ln">2504</span>              <span class="hljs-keyword">let</span> icon <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> diag.<span class="hljs-title">Severity</span> <span class="hljs-keyword">with</span> <span class="hljs-title">DiagError</span> <span class="hljs-symbol">-&gt;</span> textEnc (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Fail</span>) <span class="hljs-symbol">|</span> <span class="hljs-title">DiagWarning</span> <span class="hljs-symbol">-&gt;</span> textEnc (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Warn</span>)
<a id="L2505"></a><span class="ln">2505</span>              <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; (sprintf <span class="hljs-string">&quot;diag %s&quot;</span> (<span class="hljs-title">DiagSeverity</span>.toCssClass diag.<span class="hljs-title">Severity</span>)) ] [
<a id="L2506"></a><span class="ln">2506</span>                <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;diag-icon&quot;</span> ] [ icon ]
<a id="L2507"></a><span class="ln">2507</span>                <span class="hljs-keyword">if</span> diag.<span class="hljs-title">Line</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">||</span> diag.<span class="hljs-title">Col</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">then</span>
<a id="L2508"></a><span class="ln">2508</span>                  <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;diag-loc&quot;</span> ] [ textEnc (sprintf <span class="hljs-string">&quot; L%d:%d &quot;</span> diag.<span class="hljs-title">Line</span> diag.<span class="hljs-title">Col</span>) ]
<a id="L2509"></a><span class="ln">2509</span>                <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;diag-msg&quot;</span> ] [ textEnc diag.<span class="hljs-title">Message</span> ]
<a id="L2510"></a><span class="ln">2510</span>              ])
<a id="L2511"></a><span class="ln">2511</span>          ]
<a id="L2512"></a><span class="ln">2512</span>        ]
<a id="L2513"></a><span class="ln">2513</span>    ]
<a id="L2514"></a><span class="ln">2514</span>  
<a id="L2515"></a><span class="ln">2515</span>  <span class="hljs-comment">/// A word on the Sessions header for a viewed session whose card has something to say. At narrow widths the card is folded away</span>
<a id="L2516"></a><span class="ln">2516</span>  <span class="hljs-comment">/// and only this header shows, so without it the warning is visible and the fix cannot be found. It is a word and not only a colour,</span>
<a id="L2517"></a><span class="ln">2517</span>  <span class="hljs-comment">/// the same short phrase the live bindings pane&#39;s note uses, from the same readiness. Nothing for a session with nothing to say.</span>
<a id="L2518"></a><span class="ln">2518</span>  <span class="hljs-keyword">let</span> renderSessionsStripMarker (view<span class="hljs-symbol">:</span> <span class="hljs-title">SessionInView</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L2519"></a><span class="ln">2519</span>    <span class="hljs-keyword">match</span> view <span class="hljs-keyword">with</span>
<a id="L2520"></a><span class="ln">2520</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInView</span>.<span class="hljs-title">NoSessionInPlay</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;&quot;</span>
<a id="L2521"></a><span class="ln">2521</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInView</span>.<span class="hljs-title">InPlay</span>(_, _, readiness) <span class="hljs-symbol">-&gt;</span>
<a id="L2522"></a><span class="ln">2522</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">Readiness</span>.brief readiness <span class="hljs-keyword">with</span>
<a id="L2523"></a><span class="ln">2523</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;&quot;</span>
<a id="L2524"></a><span class="ln">2524</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> phrase <span class="hljs-symbol">-&gt;</span>
<a id="L2525"></a><span class="ln">2525</span>        <span class="hljs-title">Elem</span>.span
<a id="L2526"></a><span class="ln">2526</span>          <span class="hljs-comment">// The same words and the same tone as the card&#39;s own chip and the header badge: three spellings of one state read as three states.</span>
<a id="L2527"></a><span class="ln">2527</span>          [ <span class="hljs-title">Attr</span>.class&#39; (sprintf <span class="hljs-string">&quot;status sessions-stale-marker %s&quot;</span> (<span class="hljs-title">ToneStyle</span>.cssClass (<span class="hljs-title">Readiness</span>.tone readiness)))
<a id="L2528"></a><span class="ln">2528</span>            testid <span class="hljs-string">&quot;sessions-stale-marker&quot;</span>
<a id="L2529"></a><span class="ln">2529</span>            <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;role&quot;</span> <span class="hljs-string">&quot;status&quot;</span>
<a id="L2530"></a><span class="ln">2530</span>            <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;title&quot;</span> (<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;%s: open the session card for details&quot;</span> phrase)) ]
<a id="L2531"></a><span class="ln">2531</span>          [ textEnc (<span class="hljs-title">Readiness</span>.label readiness) ]
<a id="L2532"></a><span class="ln">2532</span>  
<a id="L2533"></a><span class="ln">2533</span>  <span class="hljs-comment">/// Render the full dynamic content of the dashboard as a single &lt;div id=&quot;main&quot;&gt;.</span>
<a id="L2534"></a><span class="ln">2534</span>  <span class="hljs-comment">/// This is the ONLY thing pushed via SSE on every state change.</span>
<a id="L2535"></a><span class="ln">2535</span>  <span class="hljs-comment">/// Implements &quot;immediate mode HTML&quot; — the server renders the complete page from</span>
<a id="L2536"></a><span class="ln">2536</span>  <span class="hljs-comment">/// state, sends one morph, and Datastar diffs the DOM.</span>
<a id="L2537"></a><span class="ln">2537</span>  <span class="hljs-comment">/// See: &quot;The Tao of Datastar&quot; — https://data-star.dev/essays/tao_of_datastar</span>
<a id="L2538"></a><span class="ln">2538</span>  <span class="hljs-keyword">let</span> renderMainContentIn (view<span class="hljs-symbol">:</span> <span class="hljs-title">PaneMenuView</span>.<span class="hljs-title">PaneLayoutView</span>) (snap<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardSnapshot</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L2539"></a><span class="ln">2539</span>    <span class="hljs-comment">// The node each movable panel is drawn as. One exhaustive match, so a new pane cannot be added without saying what draws it.</span>
<a id="L2540"></a><span class="ln">2540</span>    <span class="hljs-keyword">let</span> paneNode (pane<span class="hljs-symbol">:</span> <span class="hljs-title">PanelId</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L2541"></a><span class="ln">2541</span>      <span class="hljs-keyword">match</span> pane <span class="hljs-keyword">with</span>
<a id="L2542"></a><span class="ln">2542</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PanelId</span>.<span class="hljs-title">HotReload</span> <span class="hljs-symbol">-&gt;</span> snap.<span class="hljs-title">HotReloadPanel</span>
<a id="L2543"></a><span class="ln">2543</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PanelId</span>.<span class="hljs-title">LiveTesting</span> <span class="hljs-symbol">-&gt;</span> snap.<span class="hljs-title">LiveTestingPanel</span>
<a id="L2544"></a><span class="ln">2544</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PanelId</span>.<span class="hljs-title">SessionContext</span> <span class="hljs-symbol">-&gt;</span> snap.<span class="hljs-title">SessionContextPanel</span>
<a id="L2545"></a><span class="ln">2545</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PanelId</span>.<span class="hljs-title">Friction</span> <span class="hljs-symbol">-&gt;</span> snap.<span class="hljs-title">FrictionPanel</span>
<a id="L2546"></a><span class="ln">2546</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PanelId</span>.<span class="hljs-title">AgentTeam</span> <span class="hljs-symbol">-&gt;</span> snap.<span class="hljs-title">CohortPanel</span>
<a id="L2547"></a><span class="ln">2547</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PanelId</span>.<span class="hljs-title">Hygiene</span> <span class="hljs-symbol">-&gt;</span> snap.<span class="hljs-title">HygienePanel</span>
<a id="L2548"></a><span class="ln">2548</span>    <span class="hljs-keyword">let</span> nodesIn (region<span class="hljs-symbol">:</span> <span class="hljs-title">PaneRegion</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> list <span class="hljs-symbol">=</span>
<a id="L2549"></a><span class="ln">2549</span>      <span class="hljs-title">PaneLayout</span>.panes region view.<span class="hljs-title">Layout</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map paneNode
<a id="L2550"></a><span class="ln">2550</span>    <span class="hljs-keyword">let</span> connectionNode <span class="hljs-symbol">=</span>
<a id="L2551"></a><span class="ln">2551</span>      <span class="hljs-comment">// Connected-clients count (browsers, agents and terminals). Lives in</span>
<a id="L2552"></a><span class="ln">2552</span>      <span class="hljs-comment">// the Sessions panel header (not floating above the panel body).</span>
<a id="L2553"></a><span class="ln">2553</span>      <span class="hljs-keyword">match</span> snap.<span class="hljs-title">ConnectionLabel</span> <span class="hljs-keyword">with</span>
<a id="L2554"></a><span class="ln">2554</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> label <span class="hljs-symbol">-&gt;</span>
<a id="L2555"></a><span class="ln">2555</span>        <span class="hljs-title">Elem</span>.div
<a id="L2556"></a><span class="ln">2556</span>          [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">ConnectionCounts</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>
<a id="L2557"></a><span class="ln">2557</span>            <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span>
<a id="L2558"></a><span class="ln">2558</span>            <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span><span class="hljs-string">&quot;Connected clients: browsers, agents and terminals&quot;</span> ]
<a id="L2559"></a><span class="ln">2559</span>          [ textEnc label ]
<a id="L2560"></a><span class="ln">2560</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2561"></a><span class="ln">2561</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">ConnectionCounts</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] []
<a id="L2562"></a><span class="ln">2562</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">Main</span>; <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;data-viewing-session-id&quot;</span> (<span class="hljs-title">UserText</span>.ofString snap.<span class="hljs-title">SessionId</span>) ] [
<a id="L2563"></a><span class="ln">2563</span>      <span class="hljs-comment">// Theme CSS variables — morphed with every push so theme changes propagate</span>
<a id="L2564"></a><span class="ln">2564</span>      snap.<span class="hljs-title">ThemeVars</span>
<a id="L2565"></a><span class="ln">2565</span>      <span class="hljs-comment">// App header — tabline style like sagetech.dev</span>
<a id="L2566"></a><span class="ln">2566</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;app-header&quot;</span> ] [
<a id="L2567"></a><span class="ln">2567</span>        <span class="hljs-comment">// Brand tab — left side</span>
<a id="L2568"></a><span class="ln">2568</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;tabline-brand&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display:flex;align-items:center;gap:8px;padding:0 16px;height:100%;border-right:1px solid var(--border-normal);&quot;</span> ] [
<a id="L2569"></a><span class="ln">2569</span>          <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-weight:700;color:var(--fg-blue);font-size:1rem;&quot;</span> ] [
<a id="L2570"></a><span class="ln">2570</span>            textEnc (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Logo</span>)
<a id="L2571"></a><span class="ln">2571</span>            <span class="hljs-comment">// The word drops out below 560px (dashboard.css): the icon stays, and the room goes to the session and its status.</span>
<a id="L2572"></a><span class="ln">2572</span>            <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;tabline-brand-name&quot;</span> ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot; SageFs&quot;</span> ]
<a id="L2573"></a><span class="ln">2573</span>          ]
<a id="L2574"></a><span class="ln">2574</span>          <span class="hljs-comment">// The version moved here from the deleted daemon-health bar: identity, not a row of facts.</span>
<a id="L2575"></a><span class="ln">2575</span>          <span class="hljs-comment">// A sibling of the wordmark, not a child: the brand tab&#39;s flex gap spaces them.</span>
<a id="L2576"></a><span class="ln">2576</span>          <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;tabline-version&quot;</span> ] [ textEnc snap.<span class="hljs-title">Version</span> ]
<a id="L2577"></a><span class="ln">2577</span>        ]
<a id="L2578"></a><span class="ln">2578</span>        <span class="hljs-comment">// Status tabs — center</span>
<a id="L2579"></a><span class="ln">2579</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;tabline-menu&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display:flex;align-items:center;height:100%;flex:1;min-width:0;&quot;</span> ] [
<a id="L2580"></a><span class="ln">2580</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">SessionStatus</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;tabline-status&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display:flex;align-items:center;height:100%;padding:0 12px;border-right:1px solid var(--border-normal);font-size:0.857rem;white-space:nowrap;flex-shrink:0;&quot;</span> ] [
<a id="L2581"></a><span class="ln">2581</span>            <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; (sprintf <span class="hljs-string">&quot;status %s&quot;</span> (<span class="hljs-title">SessionInView</span>.badgeCssClass snap.<span class="hljs-title">InView</span>)); <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;border-radius:0;&quot;</span> ] [
<a id="L2582"></a><span class="ln">2582</span>              textEnc (<span class="hljs-title">SessionInView</span>.badgeLabel snap.<span class="hljs-title">InView</span>) ]
<a id="L2583"></a><span class="ln">2583</span>          ]
<a id="L2584"></a><span class="ln">2584</span>          <span class="hljs-comment">// &quot;session matches your files&quot; left the header: it is session-specific and the</span>
<a id="L2585"></a><span class="ln">2585</span>          <span class="hljs-comment">// session card on the right is where session facts belong. The Ready badge stays.</span>
<a id="L2586"></a><span class="ln">2586</span>          <span class="hljs-comment">// min-width:0 + overflow:hidden + text-overflow:ellipsis let this</span>
<a id="L2587"></a><span class="ln">2587</span>          <span class="hljs-comment">// shrink instead of overflowing onto the right-side theme picker at</span>
<a id="L2588"></a><span class="ln">2588</span>          <span class="hljs-comment">// phone width (sagefs-ux-roast.md &#167;7.2 — a measured 130px collision</span>
<a id="L2589"></a><span class="ln">2589</span>          <span class="hljs-comment">// between this block and .tabline-right at 400px). The workflow</span>
<a id="L2590"></a><span class="ln">2590</span>          <span class="hljs-comment">// switcher rides along here (a real control now, not a read-only</span>
<a id="L2591"></a><span class="ln">2591</span>          <span class="hljs-comment">// badge — &#167;4.1&#39;s &quot;the dashboard cannot see the workflow at all&quot;)</span>
<a id="L2592"></a><span class="ln">2592</span>          <span class="hljs-comment">// rather than as its own flex child, so it never adds a second</span>
<a id="L2593"></a><span class="ln">2593</span>          <span class="hljs-comment">// overflow surface.</span>
<a id="L2594"></a><span class="ln">2594</span>          <span class="hljs-comment">// Session id and Mode now live in the Output panel header, where the person reads code</span>
<a id="L2595"></a><span class="ln">2595</span>          <span class="hljs-comment">// and results. The workflow switcher has one SSE-patched id, so it exists there only.</span>
<a id="L2596"></a><span class="ln">2596</span>          <span class="hljs-comment">// The duplicate #eval-stats id (this wrapper AND renderEvalStats&#39;s own</span>
<a id="L2597"></a><span class="ln">2597</span>          <span class="hljs-comment">// root both used to carry it — an invalid-HTML morph-target hazard in</span>
<a id="L2598"></a><span class="ln">2598</span>          <span class="hljs-comment">// an app whose whole render model is &quot;one #main, one morph&quot;) is fixed</span>
<a id="L2599"></a><span class="ln">2599</span>          <span class="hljs-comment">// by leaving the id off this wrapper; renderEvalStats owns it.</span>
<a id="L2600"></a><span class="ln">2600</span>          <span class="hljs-title">Elem</span>.div
<a id="L2601"></a><span class="ln">2601</span>            [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;tabline-info tabline-evals&quot;</span>
<a id="L2602"></a><span class="ln">2602</span>              <span class="hljs-comment">// nowrap: the bar is one row high, and &quot;0 evals&quot; wrapping onto a second line at phone width spilled out of it and was clipped.</span>
<a id="L2603"></a><span class="ln">2603</span>              <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display:flex;align-items:center;height:100%;padding:0 12px;color:var(--fg-dim);font-size:0.857rem;min-width:0;overflow:hidden;flex-shrink:1;white-space:nowrap;&quot;</span> ] [ renderEvalStats snap.<span class="hljs-title">EvalStats</span> ]
<a id="L2604"></a><span class="ln">2604</span>        ]
<a id="L2605"></a><span class="ln">2605</span>        <span class="hljs-comment">// Right side — expand toggle, theme picker</span>
<a id="L2606"></a><span class="ln">2606</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;tabline-right&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display:flex;align-items:center;height:100%;margin-left:auto;&quot;</span> ] [
<a id="L2607"></a><span class="ln">2607</span>          <span class="hljs-comment">// The &quot;more session info&quot; toggle lives on the Sessions panel header now,</span>
<a id="L2608"></a><span class="ln">2608</span>          <span class="hljs-comment">// not up here by app-level settings — see the sidebar-header below.</span>
<a id="L2609"></a><span class="ln">2609</span>          <span class="hljs-comment">// The Panels menu: where each movable panel sits and the buttons that move it (PaneMenuView).</span>
<a id="L2610"></a><span class="ln">2610</span>          <span class="hljs-title">PaneMenuView</span>.render view
<a id="L2611"></a><span class="ln">2611</span>          <span class="hljs-title">Elem</span>.a
<a id="L2612"></a><span class="ln">2612</span>            [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;expand-toggle-btn&quot;</span>
<a id="L2613"></a><span class="ln">2613</span>              <span class="hljs-comment">// The session in view goes along, so &quot;this repo&quot; on the Settings page is that session&#39;s directory.</span>
<a id="L2614"></a><span class="ln">2614</span>              <span class="hljs-title">Attr</span>.href (<span class="hljs-keyword">match</span> snap.<span class="hljs-title">SessionId</span> <span class="hljs-keyword">with</span>
<a id="L2615"></a><span class="ln">2615</span>                         <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;/dashboard/settings&quot;</span>
<a id="L2616"></a><span class="ln">2616</span>                         <span class="hljs-symbol">|</span> id <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;/dashboard/settings?session=%s&quot;</span> (<span class="hljs-title">System</span>.<span class="hljs-title">Uri</span>.<span class="hljs-title">EscapeDataString</span> id))
<a id="L2617"></a><span class="ln">2617</span>              <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span><span class="hljs-string">&quot;Runtime settings&quot;</span>
<a id="L2618"></a><span class="ln">2618</span>              <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;text-decoration:none;display:inline-flex;align-items:center;justify-content:center;&quot;</span> ]
<a id="L2619"></a><span class="ln">2619</span>            [ textEnc (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Settings</span>) ]
<a id="L2620"></a><span class="ln">2620</span>          snap.<span class="hljs-title">ThemePicker</span>
<a id="L2621"></a><span class="ln">2621</span>        ]
<a id="L2622"></a><span class="ln">2622</span>      ]
<a id="L2623"></a><span class="ln">2623</span>      <span class="hljs-comment">// Daemon health bar — version, uptime, memory, session health</span>
<a id="L2624"></a><span class="ln">2624</span>      snap.<span class="hljs-title">DaemonHealth</span>
<a id="L2625"></a><span class="ln">2625</span>      <span class="hljs-comment">// Eval-to-pixel latency — hidden by default (perf is noise unless you&#39;re</span>
<a id="L2626"></a><span class="ln">2626</span>      <span class="hljs-comment">// chasing a slowdown); revealed with the rest of the perf detail via the</span>
<a id="L2627"></a><span class="ln">2627</span>      <span class="hljs-comment">// ▥ toggle ($perfStatsOpen). Rendered only once an eval has completed the</span>
<a id="L2628"></a><span class="ln">2628</span>      <span class="hljs-comment">// chain. The working dir is not repeated here; it lives on the sidebar card.</span>
<a id="L2629"></a><span class="ln">2629</span>      <span class="hljs-keyword">match</span> snap.<span class="hljs-title">EvalToPixelP50Ms</span>, snap.<span class="hljs-title">EvalToPixelP99Ms</span> <span class="hljs-keyword">with</span>
<a id="L2630"></a><span class="ln">2630</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> p50, <span class="hljs-title">Some</span> p99 <span class="hljs-symbol">-&gt;</span>
<a id="L2631"></a><span class="ln">2631</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-context&quot;</span>; <span class="hljs-title">Sink</span>.show (sprintf <span class="hljs-string">&quot;$%s&quot;</span> <span class="hljs-title">Signals</span>.<span class="hljs-title">PerfStatsOpen</span>) ] [
<a id="L2632"></a><span class="ln">2632</span>          <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-context-latency&quot;</span>; testid <span class="hljs-string">&quot;eval-to-pixel-latency&quot;</span> ] [
<a id="L2633"></a><span class="ln">2633</span>            textEnc (sprintf <span class="hljs-string">&quot;px p50 %.1fms p99 %.1fms&quot;</span> p50 p99)
<a id="L2634"></a><span class="ln">2634</span>          ]
<a id="L2635"></a><span class="ln">2635</span>        ]
<a id="L2636"></a><span class="ln">2636</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L2637"></a><span class="ln">2637</span>      <span class="hljs-comment">// Alarm, failure narratives, diagnostics: always on the page. Whether each is relevant is the</span>
<a id="L2638"></a><span class="ln">2638</span>      <span class="hljs-comment">// domain&#39;s call (each renders nothing when it has nothing to say), never a mode switch the user</span>
<a id="L2639"></a><span class="ln">2639</span>      <span class="hljs-comment">// has to find first.</span>
<a id="L2640"></a><span class="ln">2640</span>      <span class="hljs-comment">// The eval filmstrip (&quot;N evals&quot; per-cell history) was removed — it pushed</span>
<a id="L2641"></a><span class="ln">2641</span>      <span class="hljs-comment">// the whole UI down to show raw eval code+timing that the top eval-stats</span>
<a id="L2642"></a><span class="ln">2642</span>      <span class="hljs-comment">// and the Output panel already cover, and cost an O(n) rev per SSE push.</span>
<a id="L2643"></a><span class="ln">2643</span>      snap.<span class="hljs-title">AlarmPanel</span>
<a id="L2644"></a><span class="ln">2644</span>      snap.<span class="hljs-title">FailureNarrativesPanel</span>
<a id="L2645"></a><span class="ln">2645</span>      snap.<span class="hljs-title">DiagnosticsPanel</span>
<a id="L2646"></a><span class="ln">2646</span>      <span class="hljs-comment">// Main app layout: output+eval on left, sidebar on right</span>
<a id="L2647"></a><span class="ln">2647</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;app-layout&quot;</span> ] [
<a id="L2648"></a><span class="ln">2648</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;main-area&quot;</span>; <span class="hljs-title">Ds</span>.attr&#39; (<span class="hljs-string">&quot;data-pane-layout&quot;</span>, sprintf <span class="hljs-string">&quot;$%s&quot;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DockPaneLayout</span>.<span class="hljs-title">PaneLayoutSignal</span>); <span class="hljs-title">Ds</span>.preserveAttr <span class="hljs-string">&quot;data-pane-layout&quot;</span>; <span class="hljs-title">Ds</span>.attr&#39; (<span class="hljs-string">&quot;style&quot;</span>, sprintf <span class="hljs-string">&quot;&#39;--pane-split:&#39; + $%s&quot;</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DockPaneLayout</span>.<span class="hljs-title">PaneSplit</span>); <span class="hljs-title">Ds</span>.preserveAttr <span class="hljs-string">&quot;style&quot;</span> ] [
<a id="L2649"></a><span class="ln">2649</span>          <span class="hljs-comment">// Session picker — shown when no sessions exist, hidden otherwise</span>
<a id="L2650"></a><span class="ln">2650</span>          snap.<span class="hljs-title">SessionPicker</span>
<a id="L2651"></a><span class="ln">2651</span>          <span class="hljs-comment">// A session that faulted says why and what to do here, where the person is reading, not only on its sidebar card.</span>
<a id="L2652"></a><span class="ln">2652</span>          renderSessionFaultNotice snap.<span class="hljs-title">InView</span>
<a id="L2653"></a><span class="ln">2653</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">EditorArea</span> ] [
<a id="L2654"></a><span class="ln">2654</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">OutputSection</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-area&quot;</span> ] [
<a id="L2655"></a><span class="ln">2655</span>              <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-header&quot;</span> ] [
<a id="L2656"></a><span class="ln">2656</span>                <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display:flex;align-items:center;gap:16px;&quot;</span> ] [
<a id="L2657"></a><span class="ln">2657</span>                  <span class="hljs-title">Elem</span>.h2 [] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Output&quot;</span> ]
<a id="L2658"></a><span class="ln">2658</span>                  <span class="hljs-comment">// The picker is on the card; the header keeps the id only as a reading aid.</span>
<a id="L2659"></a><span class="ln">2659</span>                  <span class="hljs-keyword">match</span> snap.<span class="hljs-title">SessionId</span> <span class="hljs-keyword">with</span>
<a id="L2660"></a><span class="ln">2660</span>                  <span class="hljs-symbol">|</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L2661"></a><span class="ln">2661</span>                  <span class="hljs-symbol">|</span> sid <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-session-id&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color:var(--fg-dim);font-size:0.857rem;&quot;</span> ] [ textEnc sid ]
<a id="L2662"></a><span class="ln">2662</span>                ]
<a id="L2663"></a><span class="ln">2663</span>                <span class="hljs-comment">// Evaluate is a small button out of the way (it pops a box open); the live bindings own the bottom region.</span>
<a id="L2664"></a><span class="ln">2664</span>                <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-actions&quot;</span> ] [
<a id="L2665"></a><span class="ln">2665</span>                  <span class="hljs-title">EvaluatePopover</span>.render (renderKeyboardHelp ())
<a id="L2666"></a><span class="ln">2666</span>                  <span class="hljs-title">Elem</span>.button
<a id="L2667"></a><span class="ln">2667</span>                    [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;panel-header-btn&quot;</span>
<a id="L2668"></a><span class="ln">2668</span>                      <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;Clear the output panel&quot;</span>
<a id="L2669"></a><span class="ln">2669</span>                      <span class="hljs-title">Ds</span>.onClick (<span class="hljs-title">Ds</span>.post <span class="hljs-string">&quot;/dashboard/clear-output&quot;</span>) ]
<a id="L2670"></a><span class="ln">2670</span>                    [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Clear output&quot;</span> ]
<a id="L2671"></a><span class="ln">2671</span>                ]
<a id="L2672"></a><span class="ln">2672</span>              ]
<a id="L2673"></a><span class="ln">2673</span>              snap.<span class="hljs-title">OutputPanel</span>
<a id="L2674"></a><span class="ln">2674</span>              renderOutputNewEvalsPill ()
<a id="L2675"></a><span class="ln">2675</span>            ]
<a id="L2676"></a><span class="ln">2676</span>          ]
<a id="L2677"></a><span class="ln">2677</span>          <span class="hljs-comment">// The bottom dock: the live bindings (a watch window) where the Evaluate bar used to be. Whether it shows a tree</span>
<a id="L2678"></a><span class="ln">2678</span>          <span class="hljs-comment">// or one line saying why not is DockPanes&#39; decision; the snapshot carries the answer already drawn.</span>
<a id="L2679"></a><span class="ln">2679</span>          <span class="hljs-comment">// Drag handle between the transcript and the dock. The transcript is the surface you read;</span>
<a id="L2680"></a><span class="ln">2680</span>          <span class="hljs-comment">// the dock is secondary and its ceiling (--dock-max-height) is what this writes.</span>
<a id="L2681"></a><span class="ln">2681</span>          <span class="hljs-comment">//</span>
<a id="L2682"></a><span class="ln">2682</span>          <span class="hljs-comment">// Pointer events, not mouse, and setPointerCapture so a drag that leaves the 4px strip still</span>
<a id="L2683"></a><span class="ln">2683</span>          <span class="hljs-comment">// delivers move/up to it. No script for this: Datastar attributes on the element, which is how</span>
<a id="L2684"></a><span class="ln">2684</span>          <span class="hljs-comment">// every other interaction on this page is written, and it keeps the inline-JS budget intact.</span>
<a id="L2685"></a><span class="ln">2685</span>          <span class="hljs-title">Elem</span>.div [
<a id="L2686"></a><span class="ln">2686</span>            <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;resize-handle dock-resize&quot;</span>
<a id="L2687"></a><span class="ln">2687</span>            <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">DockResize</span>
<a id="L2688"></a><span class="ln">2688</span>            <span class="hljs-title">Ds</span>.onEvent (<span class="hljs-string">&quot;pointerdown&quot;</span>, <span class="hljs-string">&quot;event.preventDefault(); $dockResizing = true; event.target.setPointerCapture(event.pointerId)&quot;</span>)
<a id="L2689"></a><span class="ln">2689</span>            <span class="hljs-title">Sink</span>.onEvent (
<a id="L2690"></a><span class="ln">2690</span>              <span class="hljs-title">DomEvent</span>.<span class="hljs-title">PointerMove</span>,
<a id="L2691"></a><span class="ln">2691</span>              sprintf
<a id="L2692"></a><span class="ln">2692</span>                <span class="hljs-string">&quot;if(!$%s)return; var h=Math.max(80,Math.min(Math.round(innerHeight*0.8),innerHeight-event.clientY)); $%s=h+&#39;px&#39;&quot;</span>
<a id="L2693"></a><span class="ln">2693</span>                <span class="hljs-title">Signals</span>.<span class="hljs-title">DockResizing</span>
<a id="L2694"></a><span class="ln">2694</span>                <span class="hljs-title">Signals</span>.<span class="hljs-title">DockHeight</span>
<a id="L2695"></a><span class="ln">2695</span>            )
<a id="L2696"></a><span class="ln">2696</span>            <span class="hljs-title">Sink</span>.onEvent (
<a id="L2697"></a><span class="ln">2697</span>              <span class="hljs-title">DomEvent</span>.<span class="hljs-title">PointerUp</span>,
<a id="L2698"></a><span class="ln">2698</span>              sprintf
<a id="L2699"></a><span class="ln">2699</span>                <span class="hljs-string">&quot;if(!$%s)return; $%s=false; try{localStorage.setItem(&#39;sagefs.dockHeight&#39;,$%s)}catch(e){}&quot;</span>
<a id="L2700"></a><span class="ln">2700</span>                <span class="hljs-title">Signals</span>.<span class="hljs-title">DockResizing</span>
<a id="L2701"></a><span class="ln">2701</span>                <span class="hljs-title">Signals</span>.<span class="hljs-title">DockResizing</span>
<a id="L2702"></a><span class="ln">2702</span>                <span class="hljs-title">Signals</span>.<span class="hljs-title">DockHeight</span>
<a id="L2703"></a><span class="ln">2703</span>            )
<a id="L2704"></a><span class="ln">2704</span>            <span class="hljs-title">Sink</span>.onEvent (
<a id="L2705"></a><span class="ln">2705</span>              <span class="hljs-title">DomEvent</span>.<span class="hljs-title">DoubleClick</span>,
<a id="L2706"></a><span class="ln">2706</span>              sprintf <span class="hljs-string">&quot;$%s=&#39;%s&#39;; try{localStorage.removeItem(&#39;sagefs.dockHeight&#39;)}catch(e){}&quot;</span> <span class="hljs-title">Signals</span>.<span class="hljs-title">DockHeight</span> <span class="hljs-title">Signals</span>.<span class="hljs-title">DockHeightDefault</span>
<a id="L2707"></a><span class="ln">2707</span>            )
<a id="L2708"></a><span class="ln">2708</span>          ] []
<a id="L2709"></a><span class="ln">2709</span>          snap.<span class="hljs-title">BindingsPanel</span>
<a id="L2710"></a><span class="ln">2710</span>          <span class="hljs-comment">// The dock region: the panels the person moved here, under the output. Nothing when none is.</span>
<a id="L2711"></a><span class="ln">2711</span>          <span class="hljs-title">PaneMenuView</span>.renderDock (nodesIn <span class="hljs-title">PaneRegion</span>.<span class="hljs-title">Dock</span>)
<a id="L2712"></a><span class="ln">2712</span>        ]
<a id="L2713"></a><span class="ln">2713</span>        <span class="hljs-comment">// Resize handle between main area and sidebar</span>
<a id="L2714"></a><span class="ln">2714</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;resize-handle&quot;</span>; <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">SidebarResize</span> ] []
<a id="L2715"></a><span class="ln">2715</span>        <span class="hljs-comment">// Sidebar — sessions, panels, new session at bottom</span>
<a id="L2716"></a><span class="ln">2716</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">Sidebar</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;sidebar&quot;</span>; <span class="hljs-title">Ds</span>.class&#39; (<span class="hljs-string">&quot;collapsed&quot;</span>, <span class="hljs-string">&quot;!$sidebarOpen&quot;</span>); <span class="hljs-title">Ds</span>.preserveAttr <span class="hljs-string">&quot;class&quot;</span> ] [
<a id="L2717"></a><span class="ln">2717</span>          <span class="hljs-comment">// Sidebar header — title + dynamic collapse/expand toggle (always visible)</span>
<a id="L2718"></a><span class="ln">2718</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;sidebar-header&quot;</span> ] [
<a id="L2719"></a><span class="ln">2719</span>            <span class="hljs-title">Elem</span>.h2 [] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Sessions&quot;</span> ]
<a id="L2720"></a><span class="ln">2720</span>            renderSessionsStripMarker snap.<span class="hljs-title">InView</span>
<a id="L2721"></a><span class="ln">2721</span>            <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-left:auto;margin-right:8px;&quot;</span> ] [ connectionNode ]
<a id="L2722"></a><span class="ln">2722</span>            <span class="hljs-comment">// New session: opens the guided dialog (find projects, pick a workflow, see who is already here).</span>
<a id="L2723"></a><span class="ln">2723</span>            <span class="hljs-comment">// Opening is a signal, and the post asks the daemon to look in the directory the dialog opens on.</span>
<a id="L2724"></a><span class="ln">2724</span>            <span class="hljs-title">Elem</span>.button
<a id="L2725"></a><span class="ln">2725</span>              [ <span class="hljs-title">Attr</span>.type&#39; <span class="hljs-string">&quot;button&quot;</span>
<a id="L2726"></a><span class="ln">2726</span>                <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;sidebar-header-btn&quot;</span>
<a id="L2727"></a><span class="ln">2727</span>                <span class="hljs-title">Attr</span>.id <span class="hljs-title">NewSessionDialog</span>.<span class="hljs-title">NewSessionNames</span>.<span class="hljs-title">OpenButtonId</span>
<a id="L2728"></a><span class="ln">2728</span>                testid <span class="hljs-title">NewSessionDialog</span>.<span class="hljs-title">NewSessionNames</span>.<span class="hljs-title">OpenTestId</span>
<a id="L2729"></a><span class="ln">2729</span>                <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;New session: find projects and start one&quot;</span>
<a id="L2730"></a><span class="ln">2730</span>                <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-haspopup&quot;</span> <span class="hljs-string">&quot;dialog&quot;</span>
<a id="L2731"></a><span class="ln">2731</span>                <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;title&quot;</span> <span class="hljs-string">&quot;New session&quot;</span>
<a id="L2732"></a><span class="ln">2732</span>                <span class="hljs-title">Sink</span>.onClick (sprintf <span class="hljs-string">&quot;$%s = true; %s&quot;</span> <span class="hljs-title">Signals</span>.<span class="hljs-title">NewSessionOpen</span> (<span class="hljs-title">Sink</span>.post <span class="hljs-title">NewSessionDialog</span>.<span class="hljs-title">NewSessionNames</span>.<span class="hljs-title">DiscoverRoute</span>)) ]
<a id="L2733"></a><span class="ln">2733</span>              [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;+ New&quot;</span> ]
<a id="L2734"></a><span class="ln">2734</span>            <span class="hljs-title">Elem</span>.button
<a id="L2735"></a><span class="ln">2735</span>              [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;sidebar-header-btn&quot;</span>
<a id="L2736"></a><span class="ln">2736</span>                <span class="hljs-title">Attr</span>.id <span class="hljs-string">&quot;sidebar-toggle-btn&quot;</span>
<a id="L2737"></a><span class="ln">2737</span>                <span class="hljs-title">Ds</span>.onEvent (<span class="hljs-string">&quot;click&quot;</span>, <span class="hljs-string">&quot;$sidebarOpen = !$sidebarOpen&quot;</span>)
<a id="L2738"></a><span class="ln">2738</span>                <span class="hljs-comment">// &quot;&#187;&quot; slides the panel away to the right. It was &quot;✕&quot;, which beside &quot;+&quot; read as a close or delete for the session.</span>
<a id="L2739"></a><span class="ln">2739</span>                <span class="hljs-title">Ds</span>.text <span class="hljs-string">&quot;$sidebarOpen ? &#39;Hide &#187;&#39; : &#39;☰ Sessions&#39;&quot;</span>
<a id="L2740"></a><span class="ln">2740</span>                <span class="hljs-title">Ds</span>.attr&#39; (<span class="hljs-string">&quot;aria-label&quot;</span>, <span class="hljs-string">&quot;$sidebarOpen ? &#39;Collapse the sessions panel&#39; : &#39;Expand the sessions panel&#39;&quot;</span>)
<a id="L2741"></a><span class="ln">2741</span>                <span class="hljs-title">Ds</span>.attr&#39; (<span class="hljs-string">&quot;title&quot;</span>, <span class="hljs-string">&quot;$sidebarOpen ? &#39;Collapse the sessions panel&#39; : &#39;Expand the sessions panel&#39;&quot;</span>) ]
<a id="L2742"></a><span class="ln">2742</span>              []
<a id="L2743"></a><span class="ln">2743</span>          ]
<a id="L2744"></a><span class="ln">2744</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;sidebar-inner&quot;</span> ] [
<a id="L2745"></a><span class="ln">2745</span>            <span class="hljs-comment">// Sessions panel (with context + bindings inline per row)</span>
<a id="L2746"></a><span class="ln">2746</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;panel&quot;</span> ] [
<a id="L2747"></a><span class="ln">2747</span>              snap.<span class="hljs-title">SessionsPanel</span>
<a id="L2748"></a><span class="ln">2748</span>            ]
<a id="L2749"></a><span class="ln">2749</span>            <span class="hljs-comment">// The movable panels placed in the sidebar, in the layout&#39;s order (hot reload, live testing, session context, friction,</span>
<a id="L2750"></a><span class="ln">2750</span>            <span class="hljs-comment">// cohort, hygiene by default). PanelVisibility.decide has already dropped the ones that are not relevant. The bindings</span>
<a id="L2751"></a><span class="ln">2751</span>            <span class="hljs-comment">// are in the dock.</span>
<a id="L2752"></a><span class="ln">2752</span>            <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> nodesIn <span class="hljs-title">PaneRegion</span>.<span class="hljs-title">Sidebar</span>
<a id="L2753"></a><span class="ln">2753</span>          ]
<a id="L2754"></a><span class="ln">2754</span>        ]
<a id="L2755"></a><span class="ln">2755</span>      ]
<a id="L2756"></a><span class="ln">2756</span>    ]
<a id="L2757"></a><span class="ln">2757</span>  
<a id="L2758"></a><span class="ln">2758</span>  <span class="hljs-comment">/// The page as it was drawn before panels could move: every panel in its default place.</span>
<a id="L2759"></a><span class="ln">2759</span>  <span class="hljs-keyword">let</span> renderMainContent (snap<span class="hljs-symbol">:</span> <span class="hljs-title">DashboardSnapshot</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L2760"></a><span class="ln">2760</span>    renderMainContentIn <span class="hljs-title">PaneMenuView</span>.<span class="hljs-title">PaneLayoutView</span>.today snap
<a id="L2761"></a><span class="ln">2761</span>  
<a id="L2762"></a><span class="ln">2762</span>  
<a id="L2763"></a><span class="ln">2763</span>  <span class="hljs-comment">/// Decides whether a theme push is needed after a state change.</span>
<a id="L2764"></a><span class="ln">2764</span>  <span class="hljs-comment">/// Returns Some themeName if push needed, None otherwise.</span>
<a id="L2765"></a><span class="ln">2765</span>  <span class="hljs-comment">/// Pure function — no side effects — for testability.</span>
<a id="L2766"></a><span class="ln">2766</span>  <span class="hljs-comment">/// The themes dictionary is expected to use canonical keys (see</span>
<a id="L2767"></a><span class="ln">2767</span>  <span class="hljs-comment">/// `canonicalizeThemeKey` in DashboardTypes.fs); the lookup key here</span>
<a id="L2768"></a><span class="ln">2768</span>  <span class="hljs-comment">/// is canonicalized before the dictionary read so different string</span>
<a id="L2769"></a><span class="ln">2769</span>  <span class="hljs-comment">/// forms of the same directory collapse to one entry.</span>
<a id="L2770"></a><span class="ln">2770</span>  <span class="hljs-keyword">let</span> resolveThemePush
<a id="L2771"></a><span class="ln">2771</span>    (themes<span class="hljs-symbol">:</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>.<span class="hljs-title">IDictionary</span><span class="hljs-symbol">&lt;</span>string, string<span class="hljs-symbol">&gt;</span>)
<a id="L2772"></a><span class="ln">2772</span>    (currentSessionId<span class="hljs-symbol">:</span> string)
<a id="L2773"></a><span class="ln">2773</span>    (currentWorkingDir<span class="hljs-symbol">:</span> string)
<a id="L2774"></a><span class="ln">2774</span>    (previousSessionId<span class="hljs-symbol">:</span> string)
<a id="L2775"></a><span class="ln">2775</span>    (previousWorkingDir<span class="hljs-symbol">:</span> string)
<a id="L2776"></a><span class="ln">2776</span>    (lastThemeName<span class="hljs-symbol">:</span> string)
<a id="L2777"></a><span class="ln">2777</span>    <span class="hljs-symbol">:</span> string option <span class="hljs-symbol">=</span>
<a id="L2778"></a><span class="ln">2778</span>    <span class="hljs-keyword">let</span> sessionChanged <span class="hljs-symbol">=</span>
<a id="L2779"></a><span class="ln">2779</span>      currentSessionId.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> currentSessionId <span class="hljs-symbol">&lt;&gt;</span> previousSessionId
<a id="L2780"></a><span class="ln">2780</span>    <span class="hljs-keyword">let</span> workingDirChanged <span class="hljs-symbol">=</span>
<a id="L2781"></a><span class="ln">2781</span>      currentWorkingDir.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> currentWorkingDir <span class="hljs-symbol">&lt;&gt;</span> previousWorkingDir
<a id="L2782"></a><span class="ln">2782</span>    <span class="hljs-comment">// Look up the server-side theme for the current working dir</span>
<a id="L2783"></a><span class="ln">2783</span>    <span class="hljs-keyword">let</span> serverTheme <span class="hljs-symbol">=</span>
<a id="L2784"></a><span class="ln">2784</span>      <span class="hljs-keyword">match</span> currentWorkingDir.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L2785"></a><span class="ln">2785</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2786"></a><span class="ln">2786</span>        <span class="hljs-keyword">let</span> key <span class="hljs-symbol">=</span> canonicalizeThemeKey currentWorkingDir
<a id="L2787"></a><span class="ln">2787</span>        <span class="hljs-keyword">match</span> key.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L2788"></a><span class="ln">2788</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2789"></a><span class="ln">2789</span>          <span class="hljs-keyword">match</span> themes.<span class="hljs-title">TryGetValue</span>(key) <span class="hljs-keyword">with</span>
<a id="L2790"></a><span class="ln">2790</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, n <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> n
<a id="L2791"></a><span class="ln">2791</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L2792"></a><span class="ln">2792</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L2793"></a><span class="ln">2793</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L2794"></a><span class="ln">2794</span>    <span class="hljs-keyword">match</span> sessionChanged <span class="hljs-symbol">||</span> workingDirChanged <span class="hljs-keyword">with</span>
<a id="L2795"></a><span class="ln">2795</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2796"></a><span class="ln">2796</span>      <span class="hljs-comment">// Session changed — use the server-side theme or fall back to default</span>
<a id="L2797"></a><span class="ln">2797</span>      <span class="hljs-keyword">match</span> serverTheme <span class="hljs-keyword">with</span>
<a id="L2798"></a><span class="ln">2798</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> n <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> n
<a id="L2799"></a><span class="ln">2799</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> defaultThemeName
<a id="L2800"></a><span class="ln">2800</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2801"></a><span class="ln">2801</span>      <span class="hljs-comment">// Session didn&#39;t change — only push if the server-side theme</span>
<a id="L2802"></a><span class="ln">2802</span>      <span class="hljs-comment">// differs from what was last pushed (handles set-theme without</span>
<a id="L2803"></a><span class="ln">2803</span>      <span class="hljs-comment">// a session switch)</span>
<a id="L2804"></a><span class="ln">2804</span>      <span class="hljs-keyword">match</span> serverTheme <span class="hljs-keyword">with</span>
<a id="L2805"></a><span class="ln">2805</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> n <span class="hljs-keyword">when</span> n <span class="hljs-symbol">&lt;&gt;</span> lastThemeName <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> n
<a id="L2806"></a><span class="ln">2806</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>
<a id="L2807"></a><span class="ln">2807</span>  
<a id="L2808"></a><span class="ln">2808</span>  <span class="hljs-comment">/// Render the hot-reload panel with a file list grouped by directory.</span>
<a id="L2809"></a><span class="ln">2809</span>  <span class="hljs-comment">///</span>
<a id="L2810"></a><span class="ln">2810</span>  <span class="hljs-comment">/// Every control here is wired through the Datastar `Ds.post`/`Ds.onClick`</span>
<a id="L2811"></a><span class="ln">2811</span>  <span class="hljs-comment">/// action builders — never a hand-rolled `onclick` + `fetch()` string (the</span>
<a id="L2812"></a><span class="ln">2812</span>  <span class="hljs-comment">/// &quot;some random xml nonsense&quot; the maintainer explicitly banned). A shared</span>
<a id="L2813"></a><span class="ln">2813</span>  <span class="hljs-comment">/// per-control-class `Ds.indicator` signal drives immediate ◐ feedback,</span>
<a id="L2814"></a><span class="ln">2814</span>  <span class="hljs-comment">/// mirroring `Signals.ActionLoading` (the eval-actions row&#39;s single</span>
<a id="L2815"></a><span class="ln">2815</span>  <span class="hljs-comment">/// in-flight signal). The `/api/sessions/{sid}/hotreload/*` endpoints and</span>
<a id="L2816"></a><span class="ln">2816</span>  <span class="hljs-comment">/// their JSON body shapes (`{}`, `{&quot;path&quot;:...}`, `{&quot;directory&quot;:...}`) are</span>
<a id="L2817"></a><span class="ln">2817</span>  <span class="hljs-comment">/// unchanged: the per-item value is staged into a plain signal named after</span>
<a id="L2818"></a><span class="ln">2818</span>  <span class="hljs-comment">/// the exact field the worker reads (`path`/`directory`) immediately</span>
<a id="L2819"></a><span class="ln">2819</span>  <span class="hljs-comment">/// before `@post` fires, so `@post` still ships it — Datastar&#39;s actions</span>
<a id="L2820"></a><span class="ln">2820</span>  <span class="hljs-comment">/// always send the current signals store as the request body.</span>
<a id="L2821"></a><span class="ln">2821</span>  <span class="hljs-comment">///</span>
<a id="L2822"></a><span class="ln">2822</span>  <span class="hljs-comment">/// `kept` is live state a save kept instead of resetting (rule 3 of the state</span>
<a id="L2823"></a><span class="ln">2823</span>  <span class="hljs-comment">/// spec). Each one gets a line saying what was kept and what&#39;s waiting, and a</span>
<a id="L2824"></a><span class="ln">2824</span>  <span class="hljs-comment">/// Reset button that re-runs only that initializer (`$binding` is the field</span>
<a id="L2825"></a><span class="ln">2825</span>  <span class="hljs-comment">/// the worker&#39;s reset-state endpoint reads).</span>
<a id="L2826"></a><span class="ln">2826</span>  <span class="hljs-comment">///</span>
<a id="L2827"></a><span class="ln">2827</span>  <span class="hljs-comment">/// `reflection` is rule 2&#39;s reflection read mode and the questions a hot</span>
<a id="L2828"></a><span class="ln">2828</span>  <span class="hljs-comment">/// reflective loop raised. The mode buttons post `$mode` to the worker&#39;s</span>
<a id="L2829"></a><span class="ln">2829</span>  <span class="hljs-comment">/// reflection-mode endpoint and the current one is pressed; each open question</span>
<a id="L2830"></a><span class="ln">2830</span>  <span class="hljs-comment">/// says the value, the caller, the rate, what the current mode costs, and</span>
<a id="L2831"></a><span class="ln">2831</span>  <span class="hljs-comment">/// offers every mode with what it does. A worker that didn&#39;t report any gets no</span>
<a id="L2832"></a><span class="ln">2832</span>  <span class="hljs-comment">/// control at all, rather than a guessed one.</span>
<a id="L2833"></a><span class="ln">2833</span>  <span class="hljs-keyword">let</span> renderHotReloadPanelFull
<a id="L2834"></a><span class="ln">2834</span>    (sessionId<span class="hljs-symbol">:</span> string)
<a id="L2835"></a><span class="ln">2835</span>    (files<span class="hljs-symbol">:</span> {<span class="hljs-symbol">|</span> path<span class="hljs-symbol">:</span> string; watched<span class="hljs-symbol">:</span> bool <span class="hljs-symbol">|</span>} list)
<a id="L2836"></a><span class="ln">2836</span>    (watchedCount<span class="hljs-symbol">:</span> int)
<a id="L2837"></a><span class="ln">2837</span>    (kept<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ReloadOutcome</span>.<span class="hljs-title">KeptValue</span> list)
<a id="L2838"></a><span class="ln">2838</span>    (reflection<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">KeptState</span>.<span class="hljs-title">ReflectionReadsView</span>) <span class="hljs-symbol">=</span>
<a id="L2839"></a><span class="ln">2839</span>    <span class="hljs-keyword">let</span> total <span class="hljs-symbol">=</span> <span class="hljs-title">List</span>.length files
<a id="L2840"></a><span class="ln">2840</span>    <span class="hljs-keyword">let</span> hotReloadWatchAllLoading <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;hotReloadWatchAllLoading&quot;</span>
<a id="L2841"></a><span class="ln">2841</span>    <span class="hljs-keyword">let</span> hotReloadUnwatchAllLoading <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;hotReloadUnwatchAllLoading&quot;</span>
<a id="L2842"></a><span class="ln">2842</span>    <span class="hljs-keyword">let</span> hotReloadDirLoading <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;hotReloadDirLoading&quot;</span>
<a id="L2843"></a><span class="ln">2843</span>    <span class="hljs-keyword">let</span> hotReloadFileLoading <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;hotReloadFileLoading&quot;</span>
<a id="L2844"></a><span class="ln">2844</span>    <span class="hljs-keyword">let</span> hotReloadEndpoint (action<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L2845"></a><span class="ln">2845</span>      sprintf <span class="hljs-string">&quot;/api/sessions/%s/hotreload/%s&quot;</span> (<span class="hljs-title">Uri</span>.<span class="hljs-title">EscapeDataString</span> sessionId) action
<a id="L2846"></a><span class="ln">2846</span>    <span class="hljs-comment">// `assign` stages a value into the signal the worker&#39;s JSON body reader</span>
<a id="L2847"></a><span class="ln">2847</span>    <span class="hljs-comment">// expects (e.g. `$path = &#39;...&#39;; `), or &quot;&quot; for the no-body bulk actions.</span>
<a id="L2848"></a><span class="ln">2848</span>    <span class="hljs-comment">// The path is a JS literal (jsStringLiteral) and `Sink.onClick` attribute-encodes the whole expression, so a `&quot;` in a</span>
<a id="L2849"></a><span class="ln">2849</span>    <span class="hljs-comment">// path breaks out of neither the JS string nor the HTML attribute.</span>
<a id="L2850"></a><span class="ln">2850</span>    <span class="hljs-keyword">let</span> hotReloadClick (assign<span class="hljs-symbol">:</span> string) (action<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L2851"></a><span class="ln">2851</span>      assign <span class="hljs-symbol">+</span> <span class="hljs-title">Sink</span>.post (hotReloadEndpoint action)
<a id="L2852"></a><span class="ln">2852</span>    <span class="hljs-keyword">let</span> indicatorAttrs (signal<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L2853"></a><span class="ln">2853</span>      [ <span class="hljs-title">Ds</span>.indicator signal; <span class="hljs-title">Ds</span>.attr&#39; (<span class="hljs-string">&quot;disabled&quot;</span>, sprintf <span class="hljs-string">&quot;$%s&quot;</span> signal) ]
<a id="L2854"></a><span class="ln">2854</span>    <span class="hljs-keyword">let</span> loadingSpan (signal<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L2855"></a><span class="ln">2855</span>      <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Sink</span>.show (sprintf <span class="hljs-string">&quot;$%s&quot;</span> signal) ] [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span>) ]
<a id="L2856"></a><span class="ln">2856</span>    <span class="hljs-keyword">let</span> hotReloadResetLoading <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;hotReloadResetLoading&quot;</span>
<a id="L2857"></a><span class="ln">2857</span>    <span class="hljs-keyword">let</span> keptNotice <span class="hljs-symbol">=</span>
<a id="L2858"></a><span class="ln">2858</span>      <span class="hljs-keyword">match</span> kept <span class="hljs-keyword">with</span>
<a id="L2859"></a><span class="ln">2859</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> []
<a id="L2860"></a><span class="ln">2860</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L2861"></a><span class="ln">2861</span>        [ <span class="hljs-title">Elem</span>.div
<a id="L2862"></a><span class="ln">2862</span>            [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;kept-state&quot;</span>
<a id="L2863"></a><span class="ln">2863</span>              <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-bottom: 0.5rem; font-size: 0.857rem; display: flex; flex-direction: column; gap: 4px;&quot;</span> ]
<a id="L2864"></a><span class="ln">2864</span>            [ <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span> ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Kept live state. Your edits to these initializers are waiting for a reset:&quot;</span> ]
<a id="L2865"></a><span class="ln">2865</span>              <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span>
<a id="L2866"></a><span class="ln">2866</span>                kept
<a id="L2867"></a><span class="ln">2867</span>                <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> k <span class="hljs-symbol">-&gt;</span>
<a id="L2868"></a><span class="ln">2868</span>                  <span class="hljs-title">Elem</span>.div
<a id="L2869"></a><span class="ln">2869</span>                    [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; flex-wrap: wrap; align-items: center; gap: 4px;&quot;</span> ]
<a id="L2870"></a><span class="ln">2870</span>                    [ <span class="hljs-title">Elem</span>.span
<a id="L2871"></a><span class="ln">2871</span>                        [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;flex: 1 1 12rem; overflow-wrap: anywhere;&quot;</span> ]
<a id="L2872"></a><span class="ln">2872</span>                        [ textEnc (sprintf <span class="hljs-string">&quot;kept %s = %s, new initializer %s&quot;</span> k.<span class="hljs-title">Binding</span> k.<span class="hljs-title">KeptValue</span> k.<span class="hljs-title">NewInitializer</span>) ]
<a id="L2873"></a><span class="ln">2873</span>                      <span class="hljs-title">Elem</span>.button
<a id="L2874"></a><span class="ln">2874</span>                        ([ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-btn&quot;</span>
<a id="L2875"></a><span class="ln">2875</span>                           <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;height: 1.5rem; padding: 0 0.5rem; font-size: 0.857rem;&quot;</span>
<a id="L2876"></a><span class="ln">2876</span>                           <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span> (<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;Reset %s: run its new initializer %s&quot;</span> k.<span class="hljs-title">Binding</span> k.<span class="hljs-title">NewInitializer</span>)) ]
<a id="L2877"></a><span class="ln">2877</span>                         <span class="hljs-symbol">@</span> indicatorAttrs hotReloadResetLoading
<a id="L2878"></a><span class="ln">2878</span>                         <span class="hljs-symbol">@</span> [ <span class="hljs-title">Sink</span>.onClick (hotReloadClick (sprintf <span class="hljs-string">&quot;$binding = %s; &quot;</span> (jsStringLiteral k.<span class="hljs-title">Binding</span>)) <span class="hljs-string">&quot;reset-state&quot;</span>) ])
<a id="L2879"></a><span class="ln">2879</span>                        [ loadingSpan hotReloadResetLoading; <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Reset&quot;</span> ] ]) ] ]
<a id="L2880"></a><span class="ln">2880</span>    <span class="hljs-keyword">let</span> hotReloadModeLoading <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;hotReloadModeLoading&quot;</span>
<a id="L2881"></a><span class="ln">2881</span>    <span class="hljs-keyword">let</span> modeButtons (current<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">ReflectionReadMode</span>) <span class="hljs-symbol">=</span>
<a id="L2882"></a><span class="ln">2882</span>      <span class="hljs-title">Elem</span>.div
<a id="L2883"></a><span class="ln">2883</span>        [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; flex-wrap: wrap; gap: 4px;&quot;</span> ]
<a id="L2884"></a><span class="ln">2884</span>        [ <span class="hljs-keyword">for</span> mode <span class="hljs-keyword">in</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">ReflectionReadMode</span>.all <span class="hljs-keyword">do</span>
<a id="L2885"></a><span class="ln">2885</span>            <span class="hljs-keyword">let</span> name <span class="hljs-symbol">=</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">ReflectionReadMode</span>.name mode
<a id="L2886"></a><span class="ln">2886</span>            <span class="hljs-keyword">let</span> pressed, label <span class="hljs-symbol">=</span>
<a id="L2887"></a><span class="ln">2887</span>              <span class="hljs-keyword">match</span> mode <span class="hljs-symbol">=</span> current <span class="hljs-keyword">with</span>
<a id="L2888"></a><span class="ln">2888</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;true&quot;</span>, sprintf <span class="hljs-string">&quot;● %s&quot;</span> name
<a id="L2889"></a><span class="ln">2889</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;false&quot;</span>, name
<a id="L2890"></a><span class="ln">2890</span>            <span class="hljs-keyword">yield</span>
<a id="L2891"></a><span class="ln">2891</span>              <span class="hljs-title">Elem</span>.button
<a id="L2892"></a><span class="ln">2892</span>                ([ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-btn&quot;</span>
<a id="L2893"></a><span class="ln">2893</span>                   <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;height: 1.5rem; padding: 0 0.5rem; font-size: 0.857rem;&quot;</span>
<a id="L2894"></a><span class="ln">2894</span>                   <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-pressed&quot;</span> (<span class="hljs-title">UserText</span>.ofString pressed)
<a id="L2895"></a><span class="ln">2895</span>                   <span class="hljs-title">Attr</span>.title (attrEnc (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">ReflectionReadMode</span>.consequence mode))
<a id="L2896"></a><span class="ln">2896</span>                   <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span> (<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;Reflection reads: %s. %s&quot;</span> name (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">ReflectionReadMode</span>.consequence mode))) ]
<a id="L2897"></a><span class="ln">2897</span>                 <span class="hljs-symbol">@</span> indicatorAttrs hotReloadModeLoading
<a id="L2898"></a><span class="ln">2898</span>                 <span class="hljs-symbol">@</span> [ <span class="hljs-title">Sink</span>.onClick (hotReloadClick (sprintf <span class="hljs-string">&quot;$mode = %s; &quot;</span> (jsStringLiteral name)) <span class="hljs-string">&quot;reflection-mode&quot;</span>) ])
<a id="L2899"></a><span class="ln">2899</span>                [ loadingSpan hotReloadModeLoading
<a id="L2900"></a><span class="ln">2900</span>                  textEnc label ] ]
<a id="L2901"></a><span class="ln">2901</span>    <span class="hljs-keyword">let</span> reflectionSection <span class="hljs-symbol">=</span>
<a id="L2902"></a><span class="ln">2902</span>      <span class="hljs-keyword">match</span> reflection <span class="hljs-keyword">with</span>
<a id="L2903"></a><span class="ln">2903</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">KeptState</span>.<span class="hljs-title">ReflectionReadsView</span>.<span class="hljs-title">NotReported</span> _ <span class="hljs-symbol">-&gt;</span> []
<a id="L2904"></a><span class="ln">2904</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">KeptState</span>.<span class="hljs-title">ReflectionReadsView</span>.<span class="hljs-title">Reported</span> report <span class="hljs-symbol">-&gt;</span>
<a id="L2905"></a><span class="ln">2905</span>        <span class="hljs-keyword">let</span> watchLine <span class="hljs-symbol">=</span>
<a id="L2906"></a><span class="ln">2906</span>          <span class="hljs-keyword">match</span> report.<span class="hljs-title">Watch</span> <span class="hljs-keyword">with</span>
<a id="L2907"></a><span class="ln">2907</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">ReflectionWatchStatus</span>.<span class="hljs-title">Watching</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L2908"></a><span class="ln">2908</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">ReflectionWatchStatus</span>.<span class="hljs-title">NotWatching</span> why <span class="hljs-symbol">-&gt;</span>
<a id="L2909"></a><span class="ln">2909</span>            [ <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span> ] [ textEnc (sprintf <span class="hljs-string">&quot;The reflection watch isn&#39;t on (%s), so each value&#39;s getter carries it instead.&quot;</span> why) ] ]
<a id="L2910"></a><span class="ln">2910</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">ReflectionWatchStatus</span>.<span class="hljs-title">Lapsed</span> why <span class="hljs-symbol">-&gt;</span>
<a id="L2911"></a><span class="ln">2911</span>            [ <span class="hljs-title">Elem</span>.div
<a id="L2912"></a><span class="ln">2912</span>                [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color: var(--fg-yellow);&quot;</span> ]
<a id="L2913"></a><span class="ln">2913</span>                [ textEnc (sprintf <span class="hljs-string">&quot;The reflection watch lapsed: %s. Every value edit restarts until the app restarts.&quot;</span> why) ] ]
<a id="L2914"></a><span class="ln">2914</span>        <span class="hljs-keyword">let</span> questions <span class="hljs-symbol">=</span>
<a id="L2915"></a><span class="ln">2915</span>          report.<span class="hljs-title">Notices</span>
<a id="L2916"></a><span class="ln">2916</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.choose (<span class="hljs-keyword">fun</span> n <span class="hljs-symbol">-&gt;</span>
<a id="L2917"></a><span class="ln">2917</span>            <span class="hljs-keyword">match</span> n.<span class="hljs-title">State</span> <span class="hljs-keyword">with</span>
<a id="L2918"></a><span class="ln">2918</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">NoticeState</span>.<span class="hljs-title">Asked</span> notice <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Some</span> notice
<a id="L2919"></a><span class="ln">2919</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">NoticeState</span>.<span class="hljs-title">Unasked</span>
<a id="L2920"></a><span class="ln">2920</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">NoticeState</span>.<span class="hljs-title">Chosen</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">None</span>)
<a id="L2921"></a><span class="ln">2921</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> notice <span class="hljs-symbol">-&gt;</span>
<a id="L2922"></a><span class="ln">2922</span>            <span class="hljs-title">Elem</span>.div
<a id="L2923"></a><span class="ln">2923</span>              [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;reflection-question&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; flex-direction: column; gap: 2px; overflow-wrap: anywhere;&quot;</span> ]
<a id="L2924"></a><span class="ln">2924</span>              [ <span class="hljs-title">Elem</span>.span []
<a id="L2925"></a><span class="ln">2925</span>                  [ textEnc (sprintf <span class="hljs-string">&quot;%s is being read through reflection about %d times a second, by %s.&quot;</span> notice.<span class="hljs-title">Value</span> notice.<span class="hljs-title">ReadsPerSecond</span> notice.<span class="hljs-title">Caller</span>) ]
<a id="L2926"></a><span class="ln">2926</span>                <span class="hljs-title">Elem</span>.span []
<a id="L2927"></a><span class="ln">2927</span>                  [ textEnc (sprintf <span class="hljs-string">&quot;In %s mode that means: %s.&quot;</span> (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">ReflectionReadMode</span>.name notice.<span class="hljs-title">Mode</span>) (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">ReflectionReadMode</span>.cost notice.<span class="hljs-title">Mode</span>)) ]
<a id="L2928"></a><span class="ln">2928</span>                <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span>
<a id="L2929"></a><span class="ln">2929</span>                  <span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">ReflectionReadMode</span>.all
<a id="L2930"></a><span class="ln">2930</span>                  <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> mode <span class="hljs-symbol">-&gt;</span>
<a id="L2931"></a><span class="ln">2931</span>                    <span class="hljs-title">Elem</span>.span
<a id="L2932"></a><span class="ln">2932</span>                      [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span> ]
<a id="L2933"></a><span class="ln">2933</span>                      [ textEnc (sprintf <span class="hljs-string">&quot;%s: %s&quot;</span> (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">ReflectionReadMode</span>.name mode) (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Middleware</span>.<span class="hljs-title">ValueReads</span>.<span class="hljs-title">ReflectionReadMode</span>.consequence mode)) ]) ])
<a id="L2934"></a><span class="ln">2934</span>        [ <span class="hljs-title">Elem</span>.div
<a id="L2935"></a><span class="ln">2935</span>            [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;reflection-reads&quot;</span>
<a id="L2936"></a><span class="ln">2936</span>              <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-bottom: 0.5rem; font-size: 0.857rem; display: flex; flex-direction: column; gap: 4px;&quot;</span> ]
<a id="L2937"></a><span class="ln">2937</span>            [ <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span> ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Reflection reads (values read through reflection after the app started):&quot;</span> ]
<a id="L2938"></a><span class="ln">2938</span>              modeButtons report.<span class="hljs-title">Mode</span>
<a id="L2939"></a><span class="ln">2939</span>              <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> watchLine
<a id="L2940"></a><span class="ln">2940</span>              <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> questions ] ]
<a id="L2941"></a><span class="ln">2941</span>    <span class="hljs-keyword">let</span> grouped <span class="hljs-symbol">=</span>
<a id="L2942"></a><span class="ln">2942</span>      files
<a id="L2943"></a><span class="ln">2943</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.groupBy (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span>
<a id="L2944"></a><span class="ln">2944</span>        <span class="hljs-keyword">let</span> normalized <span class="hljs-symbol">=</span> f.path.<span class="hljs-title">Replace</span>(&#39;\\&#39;, &#39;<span class="hljs-symbol">/</span>&#39;)
<a id="L2945"></a><span class="ln">2945</span>        <span class="hljs-keyword">match</span> normalized.<span class="hljs-title">LastIndexOf</span>(&#39;<span class="hljs-symbol">/</span>&#39;) <span class="hljs-keyword">with</span>
<a id="L2946"></a><span class="ln">2946</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">-</span><span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L2947"></a><span class="ln">2947</span>        <span class="hljs-symbol">|</span> idx <span class="hljs-symbol">-&gt;</span> normalized.[..idx])
<a id="L2948"></a><span class="ln">2948</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortBy fst
<a id="L2949"></a><span class="ln">2949</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">HotReloadPanel</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;panel&quot;</span> ] [
<a id="L2950"></a><span class="ln">2950</span>      <span class="hljs-title">Elem</span>.h2 [] [
<a id="L2951"></a><span class="ln">2951</span>        <span class="hljs-keyword">match</span> watchedCount <span class="hljs-keyword">with</span>
<a id="L2952"></a><span class="ln">2952</span>        <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Hot Reload: OFF&quot;</span>
<a id="L2953"></a><span class="ln">2953</span>        <span class="hljs-symbol">|</span> n <span class="hljs-symbol">-&gt;</span> textEnc (sprintf <span class="hljs-string">&quot;Hot Reload: ON — %d of %d files&quot;</span> n total)
<a id="L2954"></a><span class="ln">2954</span>      ]
<a id="L2955"></a><span class="ln">2955</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-bottom: 0.5rem; font-size: 0.857rem;&quot;</span> ] [
<a id="L2956"></a><span class="ln">2956</span>        textEnc (sprintf <span class="hljs-string">&quot;%d of %d files watched&quot;</span> watchedCount total)
<a id="L2957"></a><span class="ln">2957</span>      ]
<a id="L2958"></a><span class="ln">2958</span>      <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> keptNotice
<a id="L2959"></a><span class="ln">2959</span>      <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> reflectionSection
<a id="L2960"></a><span class="ln">2960</span>      <span class="hljs-comment">// With zero discovered files, Watch All/Unwatch All were previously</span>
<a id="L2961"></a><span class="ln">2961</span>      <span class="hljs-comment">// enabled, clickable, and silently did nothing — no toast, no change,</span>
<a id="L2962"></a><span class="ln">2962</span>      <span class="hljs-comment">// no explanation (sagefs-ux-roast.md &#167;4.3). Say so instead of offering</span>
<a id="L2963"></a><span class="ln">2963</span>      <span class="hljs-comment">// dead buttons: the message names the actual reasons (&quot;check the</span>
<a id="L2964"></a><span class="ln">2964</span>      <span class="hljs-comment">// project builds and has .fs files outside its own bin/obj&quot;) since a</span>
<a id="L2965"></a><span class="ln">2965</span>      <span class="hljs-comment">// healthy single-entry-point project can legitimately have nothing to</span>
<a id="L2966"></a><span class="ln">2966</span>      <span class="hljs-comment">// discover here.</span>
<a id="L2967"></a><span class="ln">2967</span>      <span class="hljs-keyword">match</span> total <span class="hljs-keyword">with</span>
<a id="L2968"></a><span class="ln">2968</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span>
<a id="L2969"></a><span class="ln">2969</span>        <span class="hljs-title">Elem</span>.div
<a id="L2970"></a><span class="ln">2970</span>          [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>
<a id="L2971"></a><span class="ln">2971</span>            <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-bottom: 0.5rem; font-size: 0.857rem; color: var(--fg-yellow);&quot;</span> ]
<a id="L2972"></a><span class="ln">2972</span>          [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Warn</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;No source files were discovered for hot reload — nothing to watch. Check that the project builds and that it has .fs files outside bin/obj.&quot;</span>) ]
<a id="L2973"></a><span class="ln">2973</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L2974"></a><span class="ln">2974</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; gap: 4px; margin-bottom: 0.5rem;&quot;</span> ] [
<a id="L2975"></a><span class="ln">2975</span>          <span class="hljs-title">Elem</span>.button
<a id="L2976"></a><span class="ln">2976</span>            ([ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-btn&quot;</span>
<a id="L2977"></a><span class="ln">2977</span>               <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;flex: 1; height: 1.5rem; padding: 0 0.5rem; font-size: 0.857rem;&quot;</span>
<a id="L2978"></a><span class="ln">2978</span>               <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;Watch All — hot-reload every discovered source file&quot;</span> ]
<a id="L2979"></a><span class="ln">2979</span>             <span class="hljs-symbol">@</span> indicatorAttrs hotReloadWatchAllLoading
<a id="L2980"></a><span class="ln">2980</span>             <span class="hljs-symbol">@</span> [ <span class="hljs-title">Sink</span>.onClick (hotReloadClick <span class="hljs-string">&quot;&quot;</span> <span class="hljs-string">&quot;watch-all&quot;</span>) ])
<a id="L2981"></a><span class="ln">2981</span>            [ loadingSpan hotReloadWatchAllLoading; <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Watch All&quot;</span> ]
<a id="L2982"></a><span class="ln">2982</span>          <span class="hljs-title">Elem</span>.button
<a id="L2983"></a><span class="ln">2983</span>            ([ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-btn&quot;</span>
<a id="L2984"></a><span class="ln">2984</span>               <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;flex: 1; height: 1.5rem; padding: 0 0.5rem; font-size: 0.857rem;&quot;</span>
<a id="L2985"></a><span class="ln">2985</span>               <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;Unwatch All — stop hot-reloading every discovered source file&quot;</span> ]
<a id="L2986"></a><span class="ln">2986</span>             <span class="hljs-symbol">@</span> indicatorAttrs hotReloadUnwatchAllLoading
<a id="L2987"></a><span class="ln">2987</span>             <span class="hljs-symbol">@</span> [ <span class="hljs-title">Sink</span>.onClick (hotReloadClick <span class="hljs-string">&quot;&quot;</span> <span class="hljs-string">&quot;unwatch-all&quot;</span>) ])
<a id="L2988"></a><span class="ln">2988</span>            [ loadingSpan hotReloadUnwatchAllLoading; <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Unwatch All&quot;</span> ]
<a id="L2989"></a><span class="ln">2989</span>        ]
<a id="L2990"></a><span class="ln">2990</span>      signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">HotReloadFilesOpen</span> [] [
<a id="L2991"></a><span class="ln">2991</span>        <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor: pointer; font-size: 0.857rem; color: var(--fg-dim); user-select: none;&quot;</span> ] [
<a id="L2992"></a><span class="ln">2992</span>          textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Folder</span>)
<a id="L2993"></a><span class="ln">2993</span>          textEnc (sprintf <span class="hljs-string">&quot;%d files&quot;</span> total)
<a id="L2994"></a><span class="ln">2994</span>        ]
<a id="L2995"></a><span class="ln">2995</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;max-height: 200px; overflow-y: auto; font-size: 0.857rem;&quot;</span> ] [
<a id="L2996"></a><span class="ln">2996</span>          <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> grouped <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect (<span class="hljs-keyword">fun</span> (dir, dirFiles) <span class="hljs-symbol">-&gt;</span>
<a id="L2997"></a><span class="ln">2997</span>            <span class="hljs-keyword">let</span> dirLabel <span class="hljs-symbol">=</span>
<a id="L2998"></a><span class="ln">2998</span>              <span class="hljs-keyword">match</span> dir.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">40</span> <span class="hljs-keyword">with</span>
<a id="L2999"></a><span class="ln">2999</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;...&quot;</span> <span class="hljs-symbol">+</span> dir.[dir.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-number">37..</span>]
<a id="L3000"></a><span class="ln">3000</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> dir
<a id="L3001"></a><span class="ln">3001</span>            <span class="hljs-keyword">let</span> dirWatchedCount <span class="hljs-symbol">=</span> dirFiles <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span> f.watched) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.length
<a id="L3002"></a><span class="ln">3002</span>            <span class="hljs-keyword">let</span> allWatched <span class="hljs-symbol">=</span> dirWatchedCount <span class="hljs-symbol">=</span> <span class="hljs-title">List</span>.length dirFiles
<a id="L3003"></a><span class="ln">3003</span>            <span class="hljs-keyword">let</span> dirIcon <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> allWatched, dirWatchedCount <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;●&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;◐&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;○&quot;</span>
<a id="L3004"></a><span class="ln">3004</span>            <span class="hljs-keyword">let</span> dirColor <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> allWatched <span class="hljs-symbol">||</span> dirWatchedCount <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-blue, #7aa2f7)&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-dim, #565f89)&quot;</span>
<a id="L3005"></a><span class="ln">3005</span>            <span class="hljs-keyword">let</span> dirAction <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> allWatched <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;unwatch-directory&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;watch-directory&quot;</span>
<a id="L3006"></a><span class="ln">3006</span>            <span class="hljs-keyword">let</span> dirClick <span class="hljs-symbol">=</span> hotReloadClick (sprintf <span class="hljs-string">&quot;$directory = %s; &quot;</span> (jsStringLiteral dir)) dirAction
<a id="L3007"></a><span class="ln">3007</span>            [
<a id="L3008"></a><span class="ln">3008</span>              <span class="hljs-title">Elem</span>.div
<a id="L3009"></a><span class="ln">3009</span>                [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-weight: 600; margin-top: 4px; opacity: 0.8; font-size: 0.857rem; cursor: pointer; display: flex; align-items: center; gap: 4px;&quot;</span>
<a id="L3010"></a><span class="ln">3010</span>                  <span class="hljs-title">Ds</span>.indicator hotReloadDirLoading
<a id="L3011"></a><span class="ln">3011</span>                  <span class="hljs-title">Sink</span>.onClick dirClick ]
<a id="L3012"></a><span class="ln">3012</span>                [ loadingSpan hotReloadDirLoading
<a id="L3013"></a><span class="ln">3013</span>                  <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;color: %s;&quot;</span> dirColor); <span class="hljs-title">Sink</span>.show (sprintf <span class="hljs-string">&quot;!$%s&quot;</span> hotReloadDirLoading) ] [ textEnc dirIcon ]
<a id="L3014"></a><span class="ln">3014</span>                  textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Folder</span>)
<a id="L3015"></a><span class="ln">3015</span>                  textEnc (sprintf <span class="hljs-string">&quot;%s (%d/%d)&quot;</span> dirLabel dirWatchedCount (<span class="hljs-title">List</span>.length dirFiles)) ]
<a id="L3016"></a><span class="ln">3016</span>              <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> dirFiles <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> f <span class="hljs-symbol">-&gt;</span>
<a id="L3017"></a><span class="ln">3017</span>                <span class="hljs-keyword">let</span> fileName <span class="hljs-symbol">=</span>
<a id="L3018"></a><span class="ln">3018</span>                  <span class="hljs-keyword">let</span> n <span class="hljs-symbol">=</span> f.path.<span class="hljs-title">Replace</span>(&#39;\\&#39;, &#39;<span class="hljs-symbol">/</span>&#39;)
<a id="L3019"></a><span class="ln">3019</span>                  <span class="hljs-keyword">match</span> n.<span class="hljs-title">LastIndexOf</span>(&#39;<span class="hljs-symbol">/</span>&#39;) <span class="hljs-keyword">with</span>
<a id="L3020"></a><span class="ln">3020</span>                  <span class="hljs-symbol">|</span> <span class="hljs-symbol">-</span><span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> n
<a id="L3021"></a><span class="ln">3021</span>                  <span class="hljs-symbol">|</span> idx <span class="hljs-symbol">-&gt;</span> n.[idx <span class="hljs-symbol">+</span> <span class="hljs-number">1..</span>]
<a id="L3022"></a><span class="ln">3022</span>                <span class="hljs-keyword">let</span> icon <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> f.watched <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;●&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;○&quot;</span>
<a id="L3023"></a><span class="ln">3023</span>                <span class="hljs-keyword">let</span> color <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> f.watched <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-blue, #7aa2f7)&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-dim, #565f89)&quot;</span>
<a id="L3024"></a><span class="ln">3024</span>                <span class="hljs-keyword">let</span> fileClick <span class="hljs-symbol">=</span> hotReloadClick (sprintf <span class="hljs-string">&quot;$path = %s; &quot;</span> (jsStringLiteral f.path)) <span class="hljs-string">&quot;toggle&quot;</span>
<a id="L3025"></a><span class="ln">3025</span>                <span class="hljs-title">Elem</span>.div
<a id="L3026"></a><span class="ln">3026</span>                  [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor: pointer; padding: 1px 4px; display: flex; align-items: center; gap: 4px;&quot;</span>
<a id="L3027"></a><span class="ln">3027</span>                    <span class="hljs-title">Ds</span>.indicator hotReloadFileLoading
<a id="L3028"></a><span class="ln">3028</span>                    <span class="hljs-title">Sink</span>.onClick fileClick ]
<a id="L3029"></a><span class="ln">3029</span>                  [ loadingSpan hotReloadFileLoading
<a id="L3030"></a><span class="ln">3030</span>                    <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;color: %s; font-size: 0.857rem;&quot;</span> color); <span class="hljs-title">Sink</span>.show (sprintf <span class="hljs-string">&quot;!$%s&quot;</span> hotReloadFileLoading) ] [ textEnc icon ]
<a id="L3031"></a><span class="ln">3031</span>                    <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style (<span class="hljs-keyword">match</span> f.watched <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;opacity: 1&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;opacity: 0.6&quot;</span>) ] [ textEnc fileName ] ]
<a id="L3032"></a><span class="ln">3032</span>              )
<a id="L3033"></a><span class="ln">3033</span>            ])
<a id="L3034"></a><span class="ln">3034</span>        ]
<a id="L3035"></a><span class="ln">3035</span>      ]
<a id="L3036"></a><span class="ln">3036</span>    ]
<a id="L3037"></a><span class="ln">3037</span>  
<a id="L3038"></a><span class="ln">3038</span>  <span class="hljs-comment">/// The panel without rule 2&#39;s reflection reads (a worker that doesn&#39;t report them).</span>
<a id="L3039"></a><span class="ln">3039</span>  <span class="hljs-keyword">let</span> renderHotReloadPanelWithKept
<a id="L3040"></a><span class="ln">3040</span>    (sessionId<span class="hljs-symbol">:</span> string)
<a id="L3041"></a><span class="ln">3041</span>    (files<span class="hljs-symbol">:</span> {<span class="hljs-symbol">|</span> path<span class="hljs-symbol">:</span> string; watched<span class="hljs-symbol">:</span> bool <span class="hljs-symbol">|</span>} list)
<a id="L3042"></a><span class="ln">3042</span>    (watchedCount<span class="hljs-symbol">:</span> int)
<a id="L3043"></a><span class="ln">3043</span>    (kept<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ReloadOutcome</span>.<span class="hljs-title">KeptValue</span> list) <span class="hljs-symbol">=</span>
<a id="L3044"></a><span class="ln">3044</span>    renderHotReloadPanelFull sessionId files watchedCount kept (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">KeptState</span>.<span class="hljs-title">ReflectionReadsView</span>.<span class="hljs-title">NotReported</span> <span class="hljs-string">&quot;not asked&quot;</span>)
<a id="L3045"></a><span class="ln">3045</span>  
<a id="L3046"></a><span class="ln">3046</span>  <span class="hljs-comment">/// The panel with nothing kept.</span>
<a id="L3047"></a><span class="ln">3047</span>  <span class="hljs-keyword">let</span> renderHotReloadPanel (sessionId<span class="hljs-symbol">:</span> string) (files<span class="hljs-symbol">:</span> {<span class="hljs-symbol">|</span> path<span class="hljs-symbol">:</span> string; watched<span class="hljs-symbol">:</span> bool <span class="hljs-symbol">|</span>} list) (watchedCount<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L3048"></a><span class="ln">3048</span>    renderHotReloadPanelWithKept sessionId files watchedCount []
<a id="L3049"></a><span class="ln">3049</span>  
<a id="L3050"></a><span class="ln">3050</span>  <span class="hljs-comment">/// Render the hot-reload panel when there is nothing to list, and say which of the reasons it is.</span>
<a id="L3051"></a><span class="ln">3051</span>  <span class="hljs-keyword">let</span> renderHotReloadEmpty (because<span class="hljs-symbol">:</span> <span class="hljs-title">EmptyBecause</span>) <span class="hljs-symbol">=</span>
<a id="L3052"></a><span class="ln">3052</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">HotReloadPanel</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;panel&quot;</span> ] [
<a id="L3053"></a><span class="ln">3053</span>      <span class="hljs-title">Elem</span>.h2 [] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Hot Reload: OFF&quot;</span> ]
<a id="L3054"></a><span class="ln">3054</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [
<a id="L3055"></a><span class="ln">3055</span>        textEnc (<span class="hljs-title">EmptyBecause</span>.text because)
<a id="L3056"></a><span class="ln">3056</span>      ]
<a id="L3057"></a><span class="ln">3057</span>    ]
<a id="L3058"></a><span class="ln">3058</span>  
<a id="L3059"></a><span class="ln">3059</span>  <span class="hljs-comment">/// One human-readable line per `FrictionSignal` case — exhaustive over the</span>
<a id="L3060"></a><span class="ln">3060</span>  <span class="hljs-comment">/// DU so a new detector case fails this module to compile until it gets a</span>
<a id="L3061"></a><span class="ln">3061</span>  <span class="hljs-comment">/// summary line here (mirrors `McpTools.observedSignalJson`&#39;s exhaustive</span>
<a id="L3062"></a><span class="ln">3062</span>  <span class="hljs-comment">/// match, but renders prose for the dashboard instead of a JSON node).</span>
<a id="L3063"></a><span class="ln">3063</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> observedSignalSummary (signal<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ObservedFrictionTypes</span>.<span class="hljs-title">FrictionSignal</span>) <span class="hljs-symbol">=</span>
<a id="L3064"></a><span class="ln">3064</span>    <span class="hljs-keyword">match</span> signal <span class="hljs-keyword">with</span>
<a id="L3065"></a><span class="ln">3065</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ObservedFrictionTypes</span>.<span class="hljs-title">FrictionSignal</span>.<span class="hljs-title">ExcessivePolling</span>(tool, calls, successes, _) <span class="hljs-symbol">-&gt;</span>
<a id="L3066"></a><span class="ln">3066</span>      sprintf <span class="hljs-string">&quot;%s polled %d times (%d succeeded) — looks like flailing, not warmup&quot;</span>
<a id="L3067"></a><span class="ln">3067</span>        (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionTelemetryTypes</span>.<span class="hljs-title">ToolName</span>.value tool) calls successes
<a id="L3068"></a><span class="ln">3068</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ObservedFrictionTypes</span>.<span class="hljs-title">FrictionSignal</span>.<span class="hljs-title">ResetThrash</span>(resets, _) <span class="hljs-symbol">-&gt;</span>
<a id="L3069"></a><span class="ln">3069</span>      sprintf <span class="hljs-string">&quot;%d resets in a short window — thrashing&quot;</span> resets
<a id="L3070"></a><span class="ln">3070</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ObservedFrictionTypes</span>.<span class="hljs-title">FrictionSignal</span>.<span class="hljs-title">HardResetAfterCreate</span> gap <span class="hljs-symbol">-&gt;</span>
<a id="L3071"></a><span class="ln">3071</span>      sprintf <span class="hljs-string">&quot;hard reset %dms after session create&quot;</span> (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionTelemetryTypes</span>.<span class="hljs-title">DurationMs</span>.value gap)
<a id="L3072"></a><span class="ln">3072</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ObservedFrictionTypes</span>.<span class="hljs-title">FrictionSignal</span>.<span class="hljs-title">UnattributedFailure</span>(rawTool, count) <span class="hljs-symbol">-&gt;</span>
<a id="L3073"></a><span class="ln">3073</span>      sprintf <span class="hljs-string">&quot;%d unattributed failures (%s)&quot;</span> count rawTool
<a id="L3074"></a><span class="ln">3074</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ObservedFrictionTypes</span>.<span class="hljs-title">FrictionSignal</span>.<span class="hljs-title">InvalidStateCall</span>(tool, blocked) <span class="hljs-symbol">-&gt;</span>
<a id="L3075"></a><span class="ln">3075</span>      sprintf <span class="hljs-string">&quot;%s blocked %d times by an affordance mismatch&quot;</span>
<a id="L3076"></a><span class="ln">3076</span>        (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionTelemetryTypes</span>.<span class="hljs-title">ToolName</span>.value tool) blocked
<a id="L3077"></a><span class="ln">3077</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ObservedFrictionTypes</span>.<span class="hljs-title">FrictionSignal</span>.<span class="hljs-title">RepeatedSameError</span>(blocker, run) <span class="hljs-symbol">-&gt;</span>
<a id="L3078"></a><span class="ln">3078</span>      sprintf <span class="hljs-string">&quot;%s repeated %d times in a row&quot;</span> (string blocker) run
<a id="L3079"></a><span class="ln">3079</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ObservedFrictionTypes</span>.<span class="hljs-title">FrictionSignal</span>.<span class="hljs-title">RetryLoop</span>(tool, attempts) <span class="hljs-symbol">-&gt;</span>
<a id="L3080"></a><span class="ln">3080</span>      sprintf <span class="hljs-string">&quot;%s retried %d times after failing&quot;</span> (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionTelemetryTypes</span>.<span class="hljs-title">ToolName</span>.value tool) attempts
<a id="L3081"></a><span class="ln">3081</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ObservedFrictionTypes</span>.<span class="hljs-title">FrictionSignal</span>.<span class="hljs-title">Abandonment</span>(tool, lastBlocker) <span class="hljs-symbol">-&gt;</span>
<a id="L3082"></a><span class="ln">3082</span>      sprintf <span class="hljs-string">&quot;%s abandoned after %s, no later success&quot;</span>
<a id="L3083"></a><span class="ln">3083</span>        (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionTelemetryTypes</span>.<span class="hljs-title">ToolName</span>.value tool) (string lastBlocker)
<a id="L3084"></a><span class="ln">3084</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ObservedFrictionTypes</span>.<span class="hljs-title">FrictionSignal</span>.<span class="hljs-title">SlowTimeToFirstSuccess</span>(elapsed, failedBefore) <span class="hljs-symbol">-&gt;</span>
<a id="L3085"></a><span class="ln">3085</span>      sprintf <span class="hljs-string">&quot;first success took %dms (%d failures before)&quot;</span>
<a id="L3086"></a><span class="ln">3086</span>        (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionTelemetryTypes</span>.<span class="hljs-title">DurationMs</span>.value elapsed) failedBefore
<a id="L3087"></a><span class="ln">3087</span>  
<a id="L3088"></a><span class="ln">3088</span>  <span class="hljs-comment">/// Confidence is a DU (`SignalConfidence`), never a float knob — render it</span>
<a id="L3089"></a><span class="ln">3089</span>  <span class="hljs-comment">/// as a small badge rather than flattening it to a number.</span>
<a id="L3090"></a><span class="ln">3090</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> confidenceBadge (confidence<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ObservedFrictionTypes</span>.<span class="hljs-title">SignalConfidence</span>) <span class="hljs-symbol">=</span>
<a id="L3091"></a><span class="ln">3091</span>    <span class="hljs-keyword">match</span> confidence <span class="hljs-keyword">with</span>
<a id="L3092"></a><span class="ln">3092</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ObservedFrictionTypes</span>.<span class="hljs-title">SignalConfidence</span>.<span class="hljs-title">Strong</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3093"></a><span class="ln">3093</span>      <span class="hljs-title">Elem</span>.span
<a id="L3094"></a><span class="ln">3094</span>        [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>
<a id="L3095"></a><span class="ln">3095</span>          <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-left: 0.4rem; font-size: 0.857rem; padding: 0 0.3rem; border-radius: 3px; background: var(--fg-green); color: var(--bg);&quot;</span> ]
<a id="L3096"></a><span class="ln">3096</span>        [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;strong&quot;</span> ]
<a id="L3097"></a><span class="ln">3097</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ObservedFrictionTypes</span>.<span class="hljs-title">SignalConfidence</span>.<span class="hljs-title">Heuristic</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3098"></a><span class="ln">3098</span>      <span class="hljs-title">Elem</span>.span
<a id="L3099"></a><span class="ln">3099</span>        [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>
<a id="L3100"></a><span class="ln">3100</span>          <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-left: 0.4rem; font-size: 0.857rem; padding: 0 0.3rem; border-radius: 3px; background: var(--fg-dim); color: var(--bg);&quot;</span> ]
<a id="L3101"></a><span class="ln">3101</span>        [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;heuristic&quot;</span> ]
<a id="L3102"></a><span class="ln">3102</span>  
<a id="L3103"></a><span class="ln">3103</span>  <span class="hljs-comment">/// Render the &quot;Observed friction&quot; section: passively-detected signals</span>
<a id="L3104"></a><span class="ln">3104</span>  <span class="hljs-comment">/// (observed-friction-plan.md &#167;B8), driven off `ObservedFriction.detectAll`</span>
<a id="L3105"></a><span class="ln">3105</span>  <span class="hljs-comment">/// via `FrictionReviewSnapshot.ObservedSignals`. Renders UNCONDITIONALLY —</span>
<a id="L3106"></a><span class="ln">3106</span>  <span class="hljs-comment">/// zero signals is a quiet &quot;No observed friction yet&quot; line, never a</span>
<a id="L3107"></a><span class="ln">3107</span>  <span class="hljs-comment">/// broken/empty node, so this section never breaks the panel regardless of</span>
<a id="L3108"></a><span class="ln">3108</span>  <span class="hljs-comment">/// whether any friction has been recorded at all.</span>
<a id="L3109"></a><span class="ln">3109</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> renderObservedFrictionSection (signals<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ObservedFrictionTypes</span>.<span class="hljs-title">DetectedSignal</span> list) <span class="hljs-symbol">=</span>
<a id="L3110"></a><span class="ln">3110</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;observed-friction&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem; display: flex; flex-direction: column; gap: 0.3rem;&quot;</span> ] [
<a id="L3111"></a><span class="ln">3111</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; font-weight: bold; color: var(--fg-blue);&quot;</span> ] [
<a id="L3112"></a><span class="ln">3112</span>        <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Observed friction&quot;</span>
<a id="L3113"></a><span class="ln">3113</span>      ]
<a id="L3114"></a><span class="ln">3114</span>      <span class="hljs-keyword">match</span> signals <span class="hljs-keyword">with</span>
<a id="L3115"></a><span class="ln">3115</span>      <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span>
<a id="L3116"></a><span class="ln">3116</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [
<a id="L3117"></a><span class="ln">3117</span>          <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;No observed friction yet.&quot;</span>
<a id="L3118"></a><span class="ln">3118</span>        ]
<a id="L3119"></a><span class="ln">3119</span>      <span class="hljs-symbol">|</span> items <span class="hljs-symbol">-&gt;</span>
<a id="L3120"></a><span class="ln">3120</span>        <span class="hljs-title">Elem</span>.ul [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin: 2px 0; padding-left: 1.1em; font-size: 0.857rem; color: var(--fg-dim);&quot;</span> ] [
<a id="L3121"></a><span class="ln">3121</span>          <span class="hljs-keyword">for</span> d <span class="hljs-keyword">in</span> items <span class="hljs-keyword">do</span>
<a id="L3122"></a><span class="ln">3122</span>            <span class="hljs-title">Elem</span>.li [ <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;data-signal-id&quot;</span> (<span class="hljs-title">UserText</span>.ofString (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ObservedFrictionTypes</span>.<span class="hljs-title">FrictionSignal</span>.id d.<span class="hljs-title">Signal</span>)) ] [
<a id="L3123"></a><span class="ln">3123</span>              textEnc (observedSignalSummary d.<span class="hljs-title">Signal</span>)
<a id="L3124"></a><span class="ln">3124</span>              confidenceBadge d.<span class="hljs-title">Confidence</span>
<a id="L3125"></a><span class="ln">3125</span>            ]
<a id="L3126"></a><span class="ln">3126</span>        ]
<a id="L3127"></a><span class="ln">3127</span>    ]
<a id="L3128"></a><span class="ln">3128</span>  
<a id="L3129"></a><span class="ln">3129</span>  <span class="hljs-comment">/// Render the friction review panel (Phase 5 dashboard journey).</span>
<a id="L3130"></a><span class="ln">3130</span>  <span class="hljs-comment">///</span>
<a id="L3131"></a><span class="ln">3131</span>  <span class="hljs-comment">/// Privacy model: this panel shows ONLY the user&#39;s LOCAL friction telemetry</span>
<a id="L3132"></a><span class="ln">3132</span>  <span class="hljs-comment">/// (the SQLite store). It renders a sanitized preview of what a send would</span>
<a id="L3133"></a><span class="ln">3133</span>  <span class="hljs-comment">/// contain, editable reason fields bound to Datastar signals, an endpoint +</span>
<a id="L3134"></a><span class="ln">3134</span>  <span class="hljs-comment">/// optional token, and the local send history. The send handler is</span>
<a id="L3135"></a><span class="ln">3135</span>  <span class="hljs-comment">/// server-authoritative — the client never assembles the payload.</span>
<a id="L3136"></a><span class="ln">3136</span>  <span class="hljs-keyword">let</span> renderFrictionPanel (snap<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">FrictionReviewView</span>.<span class="hljs-title">FrictionReviewSnapshot</span>) <span class="hljs-symbol">=</span>
<a id="L3137"></a><span class="ln">3137</span>    signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">FrictionPanelOpen</span> [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">FrictionPanel</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;panel&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem;&quot;</span> ] [
<a id="L3138"></a><span class="ln">3138</span>      <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor: pointer; font-weight: bold; font-size: 0.857rem; user-select: none; color: var(--fg-blue);&quot;</span> ] [
<a id="L3139"></a><span class="ln">3139</span>        <span class="hljs-title">Elem</span>.span [] [
<a id="L3140"></a><span class="ln">3140</span>          textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">File</span>)
<a id="L3141"></a><span class="ln">3141</span>          textEnc (sprintf <span class="hljs-string">&quot;Friction (%d events, %d feedback)&quot;</span> snap.<span class="hljs-title">EventCount</span> snap.<span class="hljs-title">FeedbackCount</span>) ]
<a id="L3142"></a><span class="ln">3142</span>      ]
<a id="L3143"></a><span class="ln">3143</span>      <span class="hljs-comment">// Renders unconditionally — independent of snap.IsEmpty — so the</span>
<a id="L3144"></a><span class="ln">3144</span>      <span class="hljs-comment">// observed-friction section (and its own zero-signals quiet line) is</span>
<a id="L3145"></a><span class="ln">3145</span>      <span class="hljs-comment">// never skipped, and so the whole panel keeps rendering even when</span>
<a id="L3146"></a><span class="ln">3146</span>      <span class="hljs-comment">// there is nothing else to show.</span>
<a id="L3147"></a><span class="ln">3147</span>      renderObservedFrictionSection snap.<span class="hljs-title">ObservedSignals</span>
<a id="L3148"></a><span class="ln">3148</span>      <span class="hljs-keyword">match</span> snap.<span class="hljs-title">IsEmpty</span> <span class="hljs-keyword">with</span>
<a id="L3149"></a><span class="ln">3149</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3150"></a><span class="ln">3150</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; margin-top: 0.4rem;&quot;</span> ] [
<a id="L3151"></a><span class="ln">3151</span>          <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;No local friction recorded yet. It appears here as SageFs tools are used.&quot;</span>
<a id="L3152"></a><span class="ln">3152</span>        ]
<a id="L3153"></a><span class="ln">3153</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3154"></a><span class="ln">3154</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem; display: flex; flex-direction: column; gap: 0.4rem;&quot;</span> ] [
<a id="L3155"></a><span class="ln">3155</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [
<a id="L3156"></a><span class="ln">3156</span>            <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Report is sanitized locally before send. You can edit the reasons below.&quot;</span>
<a id="L3157"></a><span class="ln">3157</span>          ]
<a id="L3158"></a><span class="ln">3158</span>          <span class="hljs-comment">// Top tools with friction — a compact preview of the outbound summary</span>
<a id="L3159"></a><span class="ln">3159</span>          (<span class="hljs-keyword">match</span> snap.<span class="hljs-title">Outgoing</span>.<span class="hljs-title">ToolsWithFriction</span> <span class="hljs-keyword">with</span>
<a id="L3160"></a><span class="ln">3160</span>           <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.div [] []
<a id="L3161"></a><span class="ln">3161</span>           <span class="hljs-symbol">|</span> tools <span class="hljs-symbol">-&gt;</span>
<a id="L3162"></a><span class="ln">3162</span>             <span class="hljs-title">Elem</span>.ul [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin: 2px 0; padding-left: 1.1em; font-size: 0.857rem; color: var(--fg-dim);&quot;</span> ] [
<a id="L3163"></a><span class="ln">3163</span>               <span class="hljs-keyword">for</span> t <span class="hljs-keyword">in</span> tools <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.truncate <span class="hljs-number">5</span> <span class="hljs-keyword">do</span>
<a id="L3164"></a><span class="ln">3164</span>                 <span class="hljs-title">Elem</span>.li [] [
<a id="L3165"></a><span class="ln">3165</span>                   textEnc (sprintf <span class="hljs-string">&quot;%s — %d calls, %d blocked, %d abandoned, %d feedback&quot;</span>
<a id="L3166"></a><span class="ln">3166</span>                     t.<span class="hljs-title">Tool</span> t.<span class="hljs-title">Invocations</span> t.<span class="hljs-title">Blocked</span> t.<span class="hljs-title">Abandoned</span> t.<span class="hljs-title">ExplicitFeedback</span>)
<a id="L3167"></a><span class="ln">3167</span>                 ]
<a id="L3168"></a><span class="ln">3168</span>             ])
<a id="L3169"></a><span class="ln">3169</span>          <span class="hljs-comment">// Editable feedback reasons — one textarea per (tool, kind). Each is</span>
<a id="L3170"></a><span class="ln">3170</span>          <span class="hljs-comment">// a .friction-edit field carrying its data-tool/data-kind; the send</span>
<a id="L3171"></a><span class="ln">3171</span>          <span class="hljs-comment">// button assembles them into the frictionEdits signal JSON.</span>
<a id="L3172"></a><span class="ln">3172</span>          (<span class="hljs-keyword">match</span> snap.<span class="hljs-title">Outgoing</span>.<span class="hljs-title">RecentFeedback</span> <span class="hljs-keyword">with</span>
<a id="L3173"></a><span class="ln">3173</span>           <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.div [] []
<a id="L3174"></a><span class="ln">3174</span>           <span class="hljs-symbol">|</span> feedback <span class="hljs-symbol">-&gt;</span>
<a id="L3175"></a><span class="ln">3175</span>             <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; flex-direction: column; gap: 0.3rem;&quot;</span> ] [
<a id="L3176"></a><span class="ln">3176</span>               <span class="hljs-keyword">for</span> f <span class="hljs-keyword">in</span> feedback <span class="hljs-keyword">do</span>
<a id="L3177"></a><span class="ln">3177</span>                 <span class="hljs-title">Elem</span>.label [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; display: block;&quot;</span> ] [
<a id="L3178"></a><span class="ln">3178</span>                   textEnc (sprintf <span class="hljs-string">&quot;%s (%s)&quot;</span> f.<span class="hljs-title">Tool</span> f.<span class="hljs-title">Kind</span>)
<a id="L3179"></a><span class="ln">3179</span>                 ]
<a id="L3180"></a><span class="ln">3180</span>                 <span class="hljs-title">Elem</span>.textarea
<a id="L3181"></a><span class="ln">3181</span>                   [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-input friction-edit&quot;</span>
<a id="L3182"></a><span class="ln">3182</span>                     <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;data-tool&quot;</span> (<span class="hljs-title">UserText</span>.ofString f.<span class="hljs-title">Tool</span>)
<a id="L3183"></a><span class="ln">3183</span>                     <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;data-kind&quot;</span> (<span class="hljs-title">UserText</span>.ofString f.<span class="hljs-title">Kind</span>)
<a id="L3184"></a><span class="ln">3184</span>                     <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;min-height: 3rem; height: auto; font-size: 0.857rem;&quot;</span> ]
<a id="L3185"></a><span class="ln">3185</span>                    [ textEnc f.<span class="hljs-title">Reason</span> ]
<a id="L3186"></a><span class="ln">3186</span>             ])
<a id="L3187"></a><span class="ln">3187</span>          <span class="hljs-comment">// Endpoint + optional token, bound to signals.</span>
<a id="L3188"></a><span class="ln">3188</span>          <span class="hljs-title">Elem</span>.label [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; display: block;&quot;</span> ] [
<a id="L3189"></a><span class="ln">3189</span>            <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Report endpoint (https, or http to localhost)&quot;</span>
<a id="L3190"></a><span class="ln">3190</span>          ]
<a id="L3191"></a><span class="ln">3191</span>          <span class="hljs-title">Elem</span>.input
<a id="L3192"></a><span class="ln">3192</span>            [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-input&quot;</span>
<a id="L3193"></a><span class="ln">3193</span>              <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;min-height: auto; height: 2rem; font-size: 0.857rem;&quot;</span>
<a id="L3194"></a><span class="ln">3194</span>              <span class="hljs-title">Ds</span>.bind <span class="hljs-title">Signals</span>.<span class="hljs-title">FrictionEndpoint</span>
<a id="L3195"></a><span class="ln">3195</span>              <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;placeholder&quot;</span> <span class="hljs-string">&quot;https://your-worker.example.workers.dev/&quot;</span> ]
<a id="L3196"></a><span class="ln">3196</span>          <span class="hljs-title">Elem</span>.label [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; display: block; margin-top: 0.3rem;&quot;</span> ] [
<a id="L3197"></a><span class="ln">3197</span>            <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Ingest token (optional)&quot;</span>
<a id="L3198"></a><span class="ln">3198</span>          ]
<a id="L3199"></a><span class="ln">3199</span>          <span class="hljs-title">Elem</span>.input
<a id="L3200"></a><span class="ln">3200</span>            [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-input&quot;</span>
<a id="L3201"></a><span class="ln">3201</span>              <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;min-height: auto; height: 2rem; font-size: 0.857rem;&quot;</span>
<a id="L3202"></a><span class="ln">3202</span>              <span class="hljs-title">Ds</span>.bind <span class="hljs-title">Signals</span>.<span class="hljs-title">FrictionToken</span>
<a id="L3203"></a><span class="ln">3203</span>              <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;placeholder&quot;</span> <span class="hljs-string">&quot;token if your receiver requires one&quot;</span> ]
<a id="L3204"></a><span class="ln">3204</span>          <span class="hljs-comment">// Send button + result status. The click handler assembles the</span>
<a id="L3205"></a><span class="ln">3205</span>          <span class="hljs-comment">// per-reason edits into frictionEdits before POSTing.</span>
<a id="L3206"></a><span class="ln">3206</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; gap: 0.4rem; align-items: center; margin-top: 0.4rem;&quot;</span> ] [
<a id="L3207"></a><span class="ln">3207</span>            <span class="hljs-title">Elem</span>.button
<a id="L3208"></a><span class="ln">3208</span>              [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-btn&quot;</span>
<a id="L3209"></a><span class="ln">3209</span>                <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span>
<a id="L3210"></a><span class="ln">3210</span>                <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;aria-label&quot;</span> <span class="hljs-string">&quot;Send Report — submit the friction report&quot;</span>
<a id="L3211"></a><span class="ln">3211</span>                <span class="hljs-title">Ds</span>.indicator <span class="hljs-title">Signals</span>.<span class="hljs-title">FrictionSending</span>
<a id="L3212"></a><span class="ln">3212</span>                <span class="hljs-title">Ds</span>.attr&#39; (<span class="hljs-string">&quot;disabled&quot;</span>, <span class="hljs-string">&quot;$frictionSending&quot;</span>)
<a id="L3213"></a><span class="ln">3213</span>                <span class="hljs-title">Ds</span>.onEvent (<span class="hljs-string">&quot;click&quot;</span>, <span class="hljs-string">&quot;var edits={};document.querySelectorAll(&#39;.friction-edit&#39;).forEach(function(ta){if(ta.dataset.tool&amp;&amp;ta.dataset.kind)edits[ta.dataset.tool+&#39;|&#39;+ta.dataset.kind]=ta.value});var h=document.getElementById(&#39;friction-edits-json&#39;);h.value=JSON.stringify(edits);h.dispatchEvent(new Event(&#39;input&#39;,{bubbles:true}));@post(&#39;/dashboard/friction/send&#39;)&quot;</span>) ]
<a id="L3214"></a><span class="ln">3214</span>              [ <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Ds</span>.show <span class="hljs-string">&quot;$frictionSending&quot;</span> ] [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span>) ]
<a id="L3215"></a><span class="ln">3215</span>                <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Send Report&quot;</span> ]
<a id="L3216"></a><span class="ln">3216</span>          ]
<a id="L3217"></a><span class="ln">3217</span>          <span class="hljs-title">Elem</span>.input
<a id="L3218"></a><span class="ln">3218</span>            [ <span class="hljs-title">Attr</span>.id <span class="hljs-string">&quot;friction-edits-json&quot;</span>
<a id="L3219"></a><span class="ln">3219</span>              <span class="hljs-title">Attr</span>.type&#39; <span class="hljs-string">&quot;hidden&quot;</span>
<a id="L3220"></a><span class="ln">3220</span>              <span class="hljs-title">Ds</span>.bind <span class="hljs-title">Signals</span>.<span class="hljs-title">FrictionEdits</span> ]
<a id="L3221"></a><span class="ln">3221</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">FrictionSendStatus</span> ] []
<a id="L3222"></a><span class="ln">3222</span>          <span class="hljs-comment">// Local send history.</span>
<a id="L3223"></a><span class="ln">3223</span>          (<span class="hljs-keyword">match</span> snap.<span class="hljs-title">SentReports</span> <span class="hljs-keyword">with</span>
<a id="L3224"></a><span class="ln">3224</span>           <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.div [] []
<a id="L3225"></a><span class="ln">3225</span>           <span class="hljs-symbol">|</span> history <span class="hljs-symbol">-&gt;</span>
<a id="L3226"></a><span class="ln">3226</span>             signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">FrictionHistoryOpen</span> [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.4rem;&quot;</span> ] [
<a id="L3227"></a><span class="ln">3227</span>               <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; cursor: pointer;&quot;</span> ] [
<a id="L3228"></a><span class="ln">3228</span>                 textEnc (sprintf <span class="hljs-string">&quot;Sent reports (%d)&quot;</span> history.<span class="hljs-title">Length</span>)
<a id="L3229"></a><span class="ln">3229</span>               ]
<a id="L3230"></a><span class="ln">3230</span>               <span class="hljs-title">Elem</span>.ul [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin: 2px 0; padding-left: 1.1em; font-size: 0.857rem; color: var(--fg-dim);&quot;</span> ] [
<a id="L3231"></a><span class="ln">3231</span>                 <span class="hljs-keyword">for</span> s <span class="hljs-keyword">in</span> history <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.truncate <span class="hljs-number">10</span> <span class="hljs-keyword">do</span>
<a id="L3232"></a><span class="ln">3232</span>                   <span class="hljs-title">Elem</span>.li [] [
<a id="L3233"></a><span class="ln">3233</span>                     textEnc (sprintf <span class="hljs-string">&quot;%s — %s (%d events)&quot;</span> s.<span class="hljs-title">ReportId</span> (s.<span class="hljs-title">SentAtUtc</span>.<span class="hljs-title">ToLocalTime</span>().<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;g&quot;</span>)) s.<span class="hljs-title">TotalEvents</span>)
<a id="L3234"></a><span class="ln">3234</span>                   ]
<a id="L3235"></a><span class="ln">3235</span>               ]
<a id="L3236"></a><span class="ln">3236</span>             ])
<a id="L3237"></a><span class="ln">3237</span>        ]
<a id="L3238"></a><span class="ln">3238</span>    ]
<a id="L3239"></a><span class="ln">3239</span>  
<a id="L3240"></a><span class="ln">3240</span>  
<a id="L3241"></a><span class="ln">3241</span>  <span class="hljs-comment">// ── Cohort panel (cohort-integration-plan.md Slice 4) ──────────────────────</span>
<a id="L3242"></a><span class="ln">3242</span>  <span class="hljs-comment">// Renders `Cohort.CohortFrame&lt;MemberId&gt;` — the daemon&#39;s single implicit</span>
<a id="L3243"></a><span class="ln">3243</span>  <span class="hljs-comment">// cohort, read wait-free via `DashboardInfra.ReadCohortFrame` (D4, no new</span>
<a id="L3244"></a><span class="ln">3244</span>  <span class="hljs-comment">// SSE channel, no mailbox round-trip). Daemon-scoped, so this panel is built</span>
<a id="L3245"></a><span class="ln">3245</span>  <span class="hljs-comment">// identically whether or not a session is currently being viewed.</span>
<a id="L3246"></a><span class="ln">3246</span>  
<a id="L3247"></a><span class="ln">3247</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> cohortRoleLabel (role<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">JoinableRole</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L3248"></a><span class="ln">3248</span>    <span class="hljs-keyword">match</span> role <span class="hljs-keyword">with</span>
<a id="L3249"></a><span class="ln">3249</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">JoinableRole</span>.<span class="hljs-title">Implementer</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Implementer&quot;</span>
<a id="L3250"></a><span class="ln">3250</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">JoinableRole</span>.<span class="hljs-title">Verifier</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Verifier&quot;</span>
<a id="L3251"></a><span class="ln">3251</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">JoinableRole</span>.<span class="hljs-title">Observer</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Observer&quot;</span>
<a id="L3252"></a><span class="ln">3252</span>  
<a id="L3253"></a><span class="ln">3253</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> cohortSeatLabel (seat<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">SeatState</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L3254"></a><span class="ln">3254</span>    <span class="hljs-keyword">match</span> seat <span class="hljs-keyword">with</span>
<a id="L3255"></a><span class="ln">3255</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">SeatState</span>.<span class="hljs-title">Present</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;present&quot;</span>
<a id="L3256"></a><span class="ln">3256</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">SeatState</span>.<span class="hljs-title">Departed</span> since <span class="hljs-symbol">-&gt;</span>
<a id="L3257"></a><span class="ln">3257</span>      sprintf <span class="hljs-string">&quot;departed %s&quot;</span> (since.<span class="hljs-title">ToLocalTime</span>().<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;HH:mm:ss&quot;</span>))
<a id="L3258"></a><span class="ln">3258</span>  
<a id="L3259"></a><span class="ln">3259</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> cohortScopeLabel (scope<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">ClaimScope</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L3260"></a><span class="ln">3260</span>    <span class="hljs-keyword">match</span> scope <span class="hljs-keyword">with</span>
<a id="L3261"></a><span class="ln">3261</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">ClaimScope</span>.<span class="hljs-title">File</span> path <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;file:%s&quot;</span> path
<a id="L3262"></a><span class="ln">3262</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">ClaimScope</span>.<span class="hljs-title">Project</span> path <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;project:%s&quot;</span> path
<a id="L3263"></a><span class="ln">3263</span>  
<a id="L3264"></a><span class="ln">3264</span>  <span class="hljs-comment">/// Describes a claim NOT currently `Held` (`ClaimHolderIndex.[i] &lt; 0`) — the</span>
<a id="L3265"></a><span class="ln">3265</span>  <span class="hljs-comment">/// held case is rendered separately from `MemberIds.[ClaimHolderIndex.[i]]`</span>
<a id="L3266"></a><span class="ln">3266</span>  <span class="hljs-comment">/// (&#167; CohortFrame doc: the holder lives in the index array, never re-derived</span>
<a id="L3267"></a><span class="ln">3267</span>  <span class="hljs-comment">/// from this DU while held).</span>
<a id="L3268"></a><span class="ln">3268</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> cohortClaimStateLabel (state<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">ClaimState</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L3269"></a><span class="ln">3269</span>    <span class="hljs-keyword">match</span> state <span class="hljs-keyword">with</span>
<a id="L3270"></a><span class="ln">3270</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> holder <span class="hljs-symbol">-&gt;</span>
<a id="L3271"></a><span class="ln">3271</span>      sprintf <span class="hljs-string">&quot;held by %s&quot;</span> (<span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.display holder)
<a id="L3272"></a><span class="ln">3272</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span>(previousHolder, since) <span class="hljs-symbol">-&gt;</span>
<a id="L3273"></a><span class="ln">3273</span>      sprintf <span class="hljs-string">&quot;orphaned — was %s, since %s&quot;</span> (<span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.display previousHolder) (since.<span class="hljs-title">ToLocalTime</span>().<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;HH:mm:ss&quot;</span>))
<a id="L3274"></a><span class="ln">3274</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span>(by, at) <span class="hljs-symbol">-&gt;</span>
<a id="L3275"></a><span class="ln">3275</span>      sprintf <span class="hljs-string">&quot;released by %s at %s&quot;</span> (<span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.display by) (at.<span class="hljs-title">ToLocalTime</span>().<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;HH:mm:ss&quot;</span>))
<a id="L3276"></a><span class="ln">3276</span>  
<a id="L3277"></a><span class="ln">3277</span>  <span class="hljs-comment">/// One landing&#39;s state for the panel: short, and a veto names who vetoed and why, because that is the</span>
<a id="L3278"></a><span class="ln">3278</span>  <span class="hljs-comment">/// state the conductor has to act on (`resolve_veto`).</span>
<a id="L3279"></a><span class="ln">3279</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> cohortLandingStateLabel (state<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">LandingState</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L3280"></a><span class="ln">3280</span>    <span class="hljs-keyword">match</span> state <span class="hljs-keyword">with</span>
<a id="L3281"></a><span class="ln">3281</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">LandingState</span>.<span class="hljs-title">Queued</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;queued&quot;</span>
<a id="L3282"></a><span class="ln">3282</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">LandingState</span>.<span class="hljs-title">Rebasing</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;rebasing&quot;</span>
<a id="L3283"></a><span class="ln">3283</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">LandingState</span>.<span class="hljs-title">Verifying</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;verifying&quot;</span>
<a id="L3284"></a><span class="ln">3284</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">LandingState</span>.<span class="hljs-title">Blocked</span>(<span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">LandingBlocker</span>.<span class="hljs-title">VetoedBy</span>(by, reason), _) <span class="hljs-symbol">-&gt;</span>
<a id="L3285"></a><span class="ln">3285</span>      sprintf <span class="hljs-string">&quot;vetoed by %s: %s — awaiting the conductor&quot;</span> (<span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.display by) reason
<a id="L3286"></a><span class="ln">3286</span>    <span class="hljs-comment">// default policy: every other blocker is &quot;blocked&quot; here; the reason lives in get_cohort_status.</span>
<a id="L3287"></a><span class="ln">3287</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">LandingState</span>.<span class="hljs-title">Blocked</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;blocked&quot;</span>
<a id="L3288"></a><span class="ln">3288</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">LandingState</span>.<span class="hljs-title">Landed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;landed&quot;</span>
<a id="L3289"></a><span class="ln">3289</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">LandingState</span>.<span class="hljs-title">Withdrawn</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;withdrawn&quot;</span>
<a id="L3290"></a><span class="ln">3290</span>  
<a id="L3291"></a><span class="ln">3291</span>  <span class="hljs-comment">/// Pure render of one cohort frame. `frame`&#39;s arrays are index-aligned</span>
<a id="L3292"></a><span class="ln">3292</span>  <span class="hljs-comment">/// (`CohortFrame` doc, Cohort.fs) — every lookup here is a plain array index,</span>
<a id="L3293"></a><span class="ln">3293</span>  <span class="hljs-comment">/// never a `Map` walk.</span>
<a id="L3294"></a><span class="ln">3294</span>  <span class="hljs-comment">///</span>
<a id="L3295"></a><span class="ln">3295</span>  <span class="hljs-comment">/// `silence` is the standing of the conductor seat&#39;s holder, which a frame cannot say (it carries no lease): a holder</span>
<a id="L3296"></a><span class="ln">3296</span>  <span class="hljs-comment">/// that went silent is named in the seat line with the command that replaces it, and each present member who could take the</span>
<a id="L3297"></a><span class="ln">3297</span>  <span class="hljs-comment">/// seat gets a Replace button whose ticket is issued for that pair of holder and member. `now` is the clock the silence is</span>
<a id="L3298"></a><span class="ln">3298</span>  <span class="hljs-comment">/// measured against.</span>
<a id="L3299"></a><span class="ln">3299</span>  <span class="hljs-comment">///</span>
<a id="L3300"></a><span class="ln">3300</span>  <span class="hljs-comment">/// `seatTicket` gives the one-use ticket a button carries (`SeatNonces.Store.Issue`): for a Seat button the member&#39;s name,</span>
<a id="L3301"></a><span class="ln">3301</span>  <span class="hljs-comment">/// for a Replace button `SeatNonces.replaceSubject holder member`. It is a parameter so this stays a render over its inputs:</span>
<a id="L3302"></a><span class="ln">3302</span>  <span class="hljs-comment">/// the caller decides which store the tickets come from.</span>
<a id="L3303"></a><span class="ln">3303</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> renderCohortPanelCore
<a id="L3304"></a><span class="ln">3304</span>    (seatTicket<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> string)
<a id="L3305"></a><span class="ln">3305</span>    (silence<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortStatusText</span>.<span class="hljs-title">HolderSilence</span>)
<a id="L3306"></a><span class="ln">3306</span>    (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>)
<a id="L3307"></a><span class="ln">3307</span>    (frame<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">CohortFrame</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span>)
<a id="L3308"></a><span class="ln">3308</span>    <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L3309"></a><span class="ln">3309</span>    <span class="hljs-comment">// MEMBERS PRESENT, not members ever known. `frame.MemberIds` is every id the cohort has</span>
<a id="L3310"></a><span class="ln">3310</span>    <span class="hljs-comment">// ever seen — a departed member stays in it with `SeatState.Departed`, which is what the</span>
<a id="L3311"></a><span class="ln">3311</span>    <span class="hljs-comment">// ledger keeps and what `ClaimHolderIndex` must still resolve. Counting that array said</span>
<a id="L3312"></a><span class="ln">3312</span>    <span class="hljs-comment">// &quot;Cohort — 1 member&quot; after the last member had LEFT, so the header contradicted</span>
<a id="L3313"></a><span class="ln">3313</span>    <span class="hljs-comment">// `PanelFacts.cohortPresence` (which filters on the seat) and the panel could never go away.</span>
<a id="L3314"></a><span class="ln">3314</span>    <span class="hljs-keyword">let</span> memberCount <span class="hljs-symbol">=</span>
<a id="L3315"></a><span class="ln">3315</span>      frame.<span class="hljs-title">MemberSeat</span>
<a id="L3316"></a><span class="ln">3316</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.filter (<span class="hljs-keyword">fun</span> seat <span class="hljs-symbol">-&gt;</span>
<a id="L3317"></a><span class="ln">3317</span>        <span class="hljs-keyword">match</span> seat <span class="hljs-keyword">with</span>
<a id="L3318"></a><span class="ln">3318</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">SeatState</span>.<span class="hljs-title">Present</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">true</span>
<a id="L3319"></a><span class="ln">3319</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">SeatState</span>.<span class="hljs-title">Departed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-literal">false</span>)
<a id="L3320"></a><span class="ln">3320</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.length
<a id="L3321"></a><span class="ln">3321</span>    <span class="hljs-keyword">let</span> claimCount <span class="hljs-symbol">=</span> frame.<span class="hljs-title">ClaimIds</span>.<span class="hljs-title">Length</span>
<a id="L3322"></a><span class="ln">3322</span>    <span class="hljs-comment">// Bounded rows (CohortBoundedView): headers keep the TOTAL, the lists draw at</span>
<a id="L3323"></a><span class="ln">3323</span>    <span class="hljs-comment">// most `rowCap` rows most-actionable-first, and an overflow line says what</span>
<a id="L3324"></a><span class="ln">3324</span>    <span class="hljs-comment">// was hidden — never a silent truncation.</span>
<a id="L3325"></a><span class="ln">3325</span>    <span class="hljs-keyword">let</span> memberView <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortBoundedView</span>.members <span class="hljs-title">Features</span>.<span class="hljs-title">CohortBoundedView</span>.rowCap frame
<a id="L3326"></a><span class="ln">3326</span>    <span class="hljs-keyword">let</span> claimView <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortBoundedView</span>.claims <span class="hljs-title">Features</span>.<span class="hljs-title">CohortBoundedView</span>.rowCap frame
<a id="L3327"></a><span class="ln">3327</span>    signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">CohortPanelOpen</span> [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">CohortPanel</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;panel&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem;&quot;</span> ] [
<a id="L3328"></a><span class="ln">3328</span>      <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor: pointer; font-weight: bold; font-size: 0.857rem; user-select: none; color: var(--fg-blue);&quot;</span> ] [
<a id="L3329"></a><span class="ln">3329</span>        textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Members</span>)
<a id="L3330"></a><span class="ln">3330</span>        <span class="hljs-comment">// Nobody present but something on record: the header says so, because the claim or landing below is real state.</span>
<a id="L3331"></a><span class="ln">3331</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">PanelFacts</span>.cohortPresence frame <span class="hljs-keyword">with</span>
<a id="L3332"></a><span class="ln">3332</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CohortPresence</span>.<span class="hljs-title">OnlyHistory</span>(orphanedClaims, landings) <span class="hljs-symbol">-&gt;</span>
<a id="L3333"></a><span class="ln">3333</span>          textEnc (sprintf <span class="hljs-string">&quot;Agent team — %s&quot;</span> (<span class="hljs-title">CohortPresence</span>.historyLine orphanedClaims landings))
<a id="L3334"></a><span class="ln">3334</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CohortPresence</span>.<span class="hljs-title">NoActiveMembers</span>
<a id="L3335"></a><span class="ln">3335</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">CohortPresence</span>.<span class="hljs-title">ActiveMembers</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L3336"></a><span class="ln">3336</span>          textEnc (sprintf <span class="hljs-string">&quot;Agent team — %d member%s&quot;</span> memberCount (<span class="hljs-keyword">if</span> memberCount <span class="hljs-symbol">=</span> <span class="hljs-number">1</span> <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;s&quot;</span>))
<a id="L3337"></a><span class="ln">3337</span>      ]
<a id="L3338"></a><span class="ln">3338</span>      <span class="hljs-comment">// &quot;Show the detail&quot; is NOT &quot;are there members&quot;. Claims and landings outlive the members</span>
<a id="L3339"></a><span class="ln">3339</span>      <span class="hljs-comment">// who made them — an orphaned claim must still render as neutral territory, and that is</span>
<a id="L3340"></a><span class="ln">3340</span>      <span class="hljs-comment">// exactly the case with ZERO present members. Gating the detail on the member count hid</span>
<a id="L3341"></a><span class="ln">3341</span>      <span class="hljs-comment">// every claim the moment its holder left.</span>
<a id="L3342"></a><span class="ln">3342</span>      <span class="hljs-keyword">let</span> hasAnythingToShow <span class="hljs-symbol">=</span> memberCount <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">||</span> claimCount <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">||</span> frame.<span class="hljs-title">LandingIds</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span>
<a id="L3343"></a><span class="ln">3343</span>      <span class="hljs-keyword">match</span> hasAnythingToShow <span class="hljs-keyword">with</span>
<a id="L3344"></a><span class="ln">3344</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3345"></a><span class="ln">3345</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; margin-top: 0.4rem;&quot;</span> ] [
<a id="L3346"></a><span class="ln">3346</span>          <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;No cohort members — agents join via join_cohort.&quot;</span>
<a id="L3347"></a><span class="ln">3347</span>        ]
<a id="L3348"></a><span class="ln">3348</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L3349"></a><span class="ln">3349</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem; display: flex; flex-direction: column; gap: 0.5rem;&quot;</span> ] [
<a id="L3350"></a><span class="ln">3350</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [
<a id="L3351"></a><span class="ln">3351</span>            textEnc (sprintf <span class="hljs-string">&quot;Ledger v%d&quot;</span> (int64 frame.<span class="hljs-title">Version</span>))
<a id="L3352"></a><span class="ln">3352</span>          ]
<a id="L3353"></a><span class="ln">3353</span>          <span class="hljs-comment">// An empty conductor seat stays empty until a person says who fills it: seat_conductor asks the person, the</span>
<a id="L3354"></a><span class="ln">3354</span>          <span class="hljs-comment">// command line seats on their word, and this panel is where they click. Say so where the person looks, so the</span>
<a id="L3355"></a><span class="ln">3355</span>          <span class="hljs-comment">// panel is not a dead end.</span>
<a id="L3356"></a><span class="ln">3356</span>          <span class="hljs-comment">//</span>
<a id="L3357"></a><span class="ln">3357</span>          <span class="hljs-comment">// One sentence says who conducts, in every state of the seat (`CohortStatusText.conductorSentence`): the holder, a</span>
<a id="L3358"></a><span class="ln">3358</span>          <span class="hljs-comment">// holder gone silent, an empty seat with advice that matches the buttons below it, or a seat nobody has held. A</span>
<a id="L3359"></a><span class="ln">3359</span>          <span class="hljs-comment">// one-member cohort used to say nothing about the seat at all.</span>
<a id="L3360"></a><span class="ln">3360</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; testid <span class="hljs-string">&quot;cohort-conductor&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; overflow-wrap: anywhere;&quot;</span> ] [
<a id="L3361"></a><span class="ln">3361</span>            textEnc (<span class="hljs-title">Features</span>.<span class="hljs-title">CohortStatusText</span>.conductorSentence now silence frame)
<a id="L3362"></a><span class="ln">3362</span>          ]
<a id="L3363"></a><span class="ln">3363</span>          <span class="hljs-keyword">match</span> frame.<span class="hljs-title">Conductor</span> <span class="hljs-keyword">with</span>
<a id="L3364"></a><span class="ln">3364</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Vacant</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L3365"></a><span class="ln">3365</span>            <span class="hljs-comment">// One Seat button per present member who could hold the seat (a member under a token cannot call the conductor&#39;s</span>
<a id="L3366"></a><span class="ln">3366</span>            <span class="hljs-comment">// tools, so the cohort refuses it and the panel does not offer it). The words are markup text, and the click</span>
<a id="L3367"></a><span class="ln">3367</span>            <span class="hljs-comment">// asks first, as the purge button does: seating is the authority to mint tokens.</span>
<a id="L3368"></a><span class="ln">3368</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; flex-wrap: wrap; gap: 0.4rem;&quot;</span> ] [
<a id="L3369"></a><span class="ln">3369</span>              <span class="hljs-keyword">for</span> i <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. frame.<span class="hljs-title">MemberIds</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-keyword">do</span>
<a id="L3370"></a><span class="ln">3370</span>                <span class="hljs-keyword">match</span> frame.<span class="hljs-title">MemberSeat</span>.[i], frame.<span class="hljs-title">MemberIds</span>.[i] <span class="hljs-keyword">with</span>
<a id="L3371"></a><span class="ln">3371</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">SeatState</span>.<span class="hljs-title">Present</span>, (<span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.<span class="hljs-title">Capability</span> _) <span class="hljs-symbol">-&gt;</span> ()
<a id="L3372"></a><span class="ln">3372</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">SeatState</span>.<span class="hljs-title">Present</span>, who <span class="hljs-symbol">-&gt;</span>
<a id="L3373"></a><span class="ln">3373</span>                  <span class="hljs-keyword">let</span> name <span class="hljs-symbol">=</span> <span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.display who
<a id="L3374"></a><span class="ln">3374</span>                  <span class="hljs-comment">// The name is any agent_name an MCP caller passed. The question is one JS literal and the sink encodes the</span>
<a id="L3375"></a><span class="ln">3375</span>                  <span class="hljs-comment">// whole expression, so no character in the name ends the string or the attribute.</span>
<a id="L3376"></a><span class="ln">3376</span>                  <span class="hljs-keyword">let</span> question <span class="hljs-symbol">=</span>
<a id="L3377"></a><span class="ln">3377</span>                    sprintf <span class="hljs-string">&quot;Seat %s as the conductor of this cohort? The conductor mints member tokens, configures the integration and reassigns claims.&quot;</span> name
<a id="L3378"></a><span class="ln">3378</span>                  <span class="hljs-title">Elem</span>.button
<a id="L3379"></a><span class="ln">3379</span>                    [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-btn&quot;</span>
<a id="L3380"></a><span class="ln">3380</span>                      <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; flex: 0 1 auto; overflow-wrap: anywhere;&quot;</span>
<a id="L3381"></a><span class="ln">3381</span>                      testid <span class="hljs-string">&quot;cohort-seat&quot;</span>
<a id="L3382"></a><span class="ln">3382</span>                      <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;data-member&quot;</span> (<span class="hljs-title">UserText</span>.ofString name)
<a id="L3383"></a><span class="ln">3383</span>                      <span class="hljs-title">Sink</span>.onEvent
<a id="L3384"></a><span class="ln">3384</span>                        (<span class="hljs-title">DomEvent</span>.<span class="hljs-title">Click</span>,
<a id="L3385"></a><span class="ln">3385</span>                         sprintf
<a id="L3386"></a><span class="ln">3386</span>                           <span class="hljs-string">&quot;if(confirm(%s)){%s}&quot;</span>
<a id="L3387"></a><span class="ln">3387</span>                           (<span class="hljs-title">Sink</span>.jsArg (<span class="hljs-title">UserText</span>.ofString question))
<a id="L3388"></a><span class="ln">3388</span>                           (<span class="hljs-title">Sink</span>.post (sprintf <span class="hljs-string">&quot;%s?member=%s&amp;nonce=%s&quot;</span> <span class="hljs-title">DashboardRoutes</span>.<span class="hljs-title">CohortSeat</span> (<span class="hljs-title">System</span>.<span class="hljs-title">Uri</span>.<span class="hljs-title">EscapeDataString</span> name) (<span class="hljs-title">System</span>.<span class="hljs-title">Uri</span>.<span class="hljs-title">EscapeDataString</span> (seatTicket name))))) ]
<a id="L3389"></a><span class="ln">3389</span>                    [ textEnc (sprintf <span class="hljs-string">&quot;Seat %s&quot;</span> name) ]
<a id="L3390"></a><span class="ln">3390</span>                <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">SeatState</span>.<span class="hljs-title">Departed</span> _, _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L3391"></a><span class="ln">3391</span>            ]
<a id="L3392"></a><span class="ln">3392</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">Bound</span> holder <span class="hljs-symbol">-&gt;</span>
<a id="L3393"></a><span class="ln">3393</span>            <span class="hljs-comment">// A holder whose connection is gone keeps the seat until its lease lapses. Say so, and name the command a</span>
<a id="L3394"></a><span class="ln">3394</span>            <span class="hljs-comment">// person runs to replace it.</span>
<a id="L3395"></a><span class="ln">3395</span>            <span class="hljs-keyword">match</span> silence <span class="hljs-keyword">with</span>
<a id="L3396"></a><span class="ln">3396</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortStatusText</span>.<span class="hljs-title">HolderSilence</span>.<span class="hljs-title">SilentSince</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L3397"></a><span class="ln">3397</span>              <span class="hljs-keyword">let</span> holderId <span class="hljs-symbol">=</span> <span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.display holder
<a id="L3398"></a><span class="ln">3398</span>              <span class="hljs-comment">// One Replace button per present member who is neither the holder nor under a token (the cohort refuses both).</span>
<a id="L3399"></a><span class="ln">3399</span>              <span class="hljs-comment">// Its ticket is issued for the pair, so the click replaces exactly the holder this page shows, and the cohort</span>
<a id="L3400"></a><span class="ln">3400</span>              <span class="hljs-comment">// checks the seat is still that holder&#39;s when the command commits. The click asks first, naming the holder.</span>
<a id="L3401"></a><span class="ln">3401</span>              <span class="hljs-keyword">let</span> silentText <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortStatusText</span>.<span class="hljs-title">HolderSilence</span>.text now silence
<a id="L3402"></a><span class="ln">3402</span>              <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; flex-wrap: wrap; gap: 0.4rem;&quot;</span> ] [
<a id="L3403"></a><span class="ln">3403</span>                <span class="hljs-keyword">for</span> i <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. frame.<span class="hljs-title">MemberIds</span>.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-keyword">do</span>
<a id="L3404"></a><span class="ln">3404</span>                  <span class="hljs-keyword">match</span> frame.<span class="hljs-title">MemberSeat</span>.[i], frame.<span class="hljs-title">MemberIds</span>.[i] <span class="hljs-keyword">with</span>
<a id="L3405"></a><span class="ln">3405</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">SeatState</span>.<span class="hljs-title">Present</span>, (<span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.<span class="hljs-title">Capability</span> _) <span class="hljs-symbol">-&gt;</span> ()
<a id="L3406"></a><span class="ln">3406</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">SeatState</span>.<span class="hljs-title">Present</span>, who <span class="hljs-keyword">when</span> who <span class="hljs-symbol">&lt;&gt;</span> holder <span class="hljs-symbol">-&gt;</span>
<a id="L3407"></a><span class="ln">3407</span>                    <span class="hljs-keyword">let</span> name <span class="hljs-symbol">=</span> <span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.display who
<a id="L3408"></a><span class="ln">3408</span>                    <span class="hljs-keyword">let</span> ticket <span class="hljs-symbol">=</span> seatTicket (<span class="hljs-title">SeatNonces</span>.replaceSubject { <span class="hljs-title">HolderName</span> <span class="hljs-symbol">=</span> holderId; <span class="hljs-title">TargetName</span> <span class="hljs-symbol">=</span> name })
<a id="L3409"></a><span class="ln">3409</span>                    <span class="hljs-keyword">let</span> question <span class="hljs-symbol">=</span>
<a id="L3410"></a><span class="ln">3410</span>                      sprintf
<a id="L3411"></a><span class="ln">3411</span>                        <span class="hljs-string">&quot;Replace conductor %s (%s) with %s? The conductor mints member tokens, configures the integration and reassigns claims. %s stays a member and keeps its claims.&quot;</span>
<a id="L3412"></a><span class="ln">3412</span>                        holderId silentText name holderId
<a id="L3413"></a><span class="ln">3413</span>                    <span class="hljs-title">Elem</span>.button
<a id="L3414"></a><span class="ln">3414</span>                      [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-btn&quot;</span>
<a id="L3415"></a><span class="ln">3415</span>                        <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; flex: 0 1 auto; overflow-wrap: anywhere;&quot;</span>
<a id="L3416"></a><span class="ln">3416</span>                        testid <span class="hljs-string">&quot;cohort-replace&quot;</span>
<a id="L3417"></a><span class="ln">3417</span>                        <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;data-member&quot;</span> (<span class="hljs-title">UserText</span>.ofString name)
<a id="L3418"></a><span class="ln">3418</span>                        <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;data-holder&quot;</span> (<span class="hljs-title">UserText</span>.ofString holderId)
<a id="L3419"></a><span class="ln">3419</span>                        <span class="hljs-title">Sink</span>.onEvent
<a id="L3420"></a><span class="ln">3420</span>                          (<span class="hljs-title">DomEvent</span>.<span class="hljs-title">Click</span>,
<a id="L3421"></a><span class="ln">3421</span>                           sprintf
<a id="L3422"></a><span class="ln">3422</span>                             <span class="hljs-string">&quot;if(confirm(%s)){%s}&quot;</span>
<a id="L3423"></a><span class="ln">3423</span>                             (<span class="hljs-title">Sink</span>.jsArg (<span class="hljs-title">UserText</span>.ofString question))
<a id="L3424"></a><span class="ln">3424</span>                             (<span class="hljs-title">Sink</span>.post
<a id="L3425"></a><span class="ln">3425</span>                               (sprintf
<a id="L3426"></a><span class="ln">3426</span>                                 <span class="hljs-string">&quot;%s?member=%s&amp;replace=%s&amp;nonce=%s&quot;</span>
<a id="L3427"></a><span class="ln">3427</span>                                 <span class="hljs-title">DashboardRoutes</span>.<span class="hljs-title">CohortSeat</span>
<a id="L3428"></a><span class="ln">3428</span>                                 (<span class="hljs-title">System</span>.<span class="hljs-title">Uri</span>.<span class="hljs-title">EscapeDataString</span> name)
<a id="L3429"></a><span class="ln">3429</span>                                 (<span class="hljs-title">System</span>.<span class="hljs-title">Uri</span>.<span class="hljs-title">EscapeDataString</span> holderId)
<a id="L3430"></a><span class="ln">3430</span>                                 (<span class="hljs-title">System</span>.<span class="hljs-title">Uri</span>.<span class="hljs-title">EscapeDataString</span> ticket)))) ]
<a id="L3431"></a><span class="ln">3431</span>                      [ textEnc (sprintf <span class="hljs-string">&quot;Replace %s with %s&quot;</span> holderId name) ]
<a id="L3432"></a><span class="ln">3432</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">SeatState</span>.<span class="hljs-title">Present</span>, _
<a id="L3433"></a><span class="ln">3433</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">SeatState</span>.<span class="hljs-title">Departed</span> _, _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L3434"></a><span class="ln">3434</span>              ]
<a id="L3435"></a><span class="ln">3435</span>            <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortStatusText</span>.<span class="hljs-title">HolderSilence</span>.<span class="hljs-title">NotSilent</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3436"></a><span class="ln">3436</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">ConductorBinding</span>.<span class="hljs-title">NeverBound</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3437"></a><span class="ln">3437</span>          <span class="hljs-title">Elem</span>.div [] [
<a id="L3438"></a><span class="ln">3438</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; margin-bottom: 0.2rem;&quot;</span> ] [
<a id="L3439"></a><span class="ln">3439</span>              <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Members&quot;</span>
<a id="L3440"></a><span class="ln">3440</span>            ]
<a id="L3441"></a><span class="ln">3441</span>            <span class="hljs-title">Elem</span>.ul [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin: 2px 0; padding-left: 1.1em; font-size: 0.857rem; display: flex; flex-direction: column; gap: 0.25rem;&quot;</span> ] [
<a id="L3442"></a><span class="ln">3442</span>              <span class="hljs-keyword">for</span> i <span class="hljs-keyword">in</span> memberView.<span class="hljs-title">Shown</span> <span class="hljs-keyword">do</span>
<a id="L3443"></a><span class="ln">3443</span>                <span class="hljs-title">Elem</span>.li [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; align-items: baseline; gap: 0.4rem; flex-wrap: wrap; overflow-wrap: anywhere;&quot;</span> ] [
<a id="L3444"></a><span class="ln">3444</span>                  textEnc (<span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.display frame.<span class="hljs-title">MemberIds</span>.[i])
<a id="L3445"></a><span class="ln">3445</span>                  <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;badge&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;background: var(--bg-focus); color: var(--fg-dim);&quot;</span> ] [
<a id="L3446"></a><span class="ln">3446</span>                    textEnc (cohortRoleLabel frame.<span class="hljs-title">MemberRole</span>.[i])
<a id="L3447"></a><span class="ln">3447</span>                  ]
<a id="L3448"></a><span class="ln">3448</span>                  <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [
<a id="L3449"></a><span class="ln">3449</span>                    textEnc (cohortSeatLabel frame.<span class="hljs-title">MemberSeat</span>.[i])
<a id="L3450"></a><span class="ln">3450</span>                  ]
<a id="L3451"></a><span class="ln">3451</span>                ]
<a id="L3452"></a><span class="ln">3452</span>            ]
<a id="L3453"></a><span class="ln">3453</span>            <span class="hljs-keyword">match</span> memberView.<span class="hljs-title">HiddenTotal</span> <span class="hljs-keyword">with</span>
<a id="L3454"></a><span class="ln">3454</span>            <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3455"></a><span class="ln">3455</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L3456"></a><span class="ln">3456</span>              <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [
<a id="L3457"></a><span class="ln">3457</span>                textEnc (<span class="hljs-title">Features</span>.<span class="hljs-title">CohortBoundedView</span>.memberOverflowLabel memberView)
<a id="L3458"></a><span class="ln">3458</span>              ]
<a id="L3459"></a><span class="ln">3459</span>          ]
<a id="L3460"></a><span class="ln">3460</span>          <span class="hljs-keyword">match</span> claimCount <span class="hljs-keyword">with</span>
<a id="L3461"></a><span class="ln">3461</span>          <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3462"></a><span class="ln">3462</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [
<a id="L3463"></a><span class="ln">3463</span>              <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;No claims held.&quot;</span>
<a id="L3464"></a><span class="ln">3464</span>            ]
<a id="L3465"></a><span class="ln">3465</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L3466"></a><span class="ln">3466</span>            <span class="hljs-title">Elem</span>.div [] [
<a id="L3467"></a><span class="ln">3467</span>              <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; margin-bottom: 0.2rem;&quot;</span> ] [
<a id="L3468"></a><span class="ln">3468</span>                textEnc (sprintf <span class="hljs-string">&quot;Claims (%d)&quot;</span> claimCount)
<a id="L3469"></a><span class="ln">3469</span>              ]
<a id="L3470"></a><span class="ln">3470</span>              <span class="hljs-title">Elem</span>.ul [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin: 2px 0; padding-left: 1.1em; font-size: 0.857rem; display: flex; flex-direction: column; gap: 0.3rem;&quot;</span> ] [
<a id="L3471"></a><span class="ln">3471</span>                <span class="hljs-keyword">for</span> i <span class="hljs-keyword">in</span> claimView.<span class="hljs-title">Shown</span> <span class="hljs-keyword">do</span>
<a id="L3472"></a><span class="ln">3472</span>                  <span class="hljs-keyword">let</span> (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">ClaimId</span> claimIdStr) <span class="hljs-symbol">=</span> frame.<span class="hljs-title">ClaimIds</span>.[i]
<a id="L3473"></a><span class="ln">3473</span>                  <span class="hljs-keyword">let</span> holderIdx <span class="hljs-symbol">=</span> frame.<span class="hljs-title">ClaimHolderIndex</span>.[i]
<a id="L3474"></a><span class="ln">3474</span>                  <span class="hljs-comment">// `holderIdx` indexes `MemberIds`, which still holds DEPARTED members — that is the</span>
<a id="L3475"></a><span class="ln">3475</span>                  <span class="hljs-comment">// point of it, a claim&#39;s holder must stay resolvable after they leave. So the</span>
<a id="L3476"></a><span class="ln">3476</span>                  <span class="hljs-comment">// bound is `MemberIds.Length`, NOT the present-member count introduced above.</span>
<a id="L3477"></a><span class="ln">3477</span>                  <span class="hljs-comment">// Using the present count here silently dropped the holder&#39;s name from any</span>
<a id="L3478"></a><span class="ln">3478</span>                  <span class="hljs-comment">// claim whose holder had departed.</span>
<a id="L3479"></a><span class="ln">3479</span>                  <span class="hljs-keyword">let</span> holderText <span class="hljs-symbol">=</span>
<a id="L3480"></a><span class="ln">3480</span>                    <span class="hljs-keyword">match</span> holderIdx <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> holderIdx <span class="hljs-symbol">&lt;</span> frame.<span class="hljs-title">MemberIds</span>.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L3481"></a><span class="ln">3481</span>                    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;held by %s&quot;</span> (<span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.display frame.<span class="hljs-title">MemberIds</span>.[holderIdx])
<a id="L3482"></a><span class="ln">3482</span>                    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> cohortClaimStateLabel frame.<span class="hljs-title">ClaimState</span>.[i]
<a id="L3483"></a><span class="ln">3483</span>                  <span class="hljs-title">Elem</span>.li [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;overflow-wrap: anywhere;&quot;</span> ] [
<a id="L3484"></a><span class="ln">3484</span>                    <span class="hljs-title">Elem</span>.div [] [
<a id="L3485"></a><span class="ln">3485</span>                      textEnc claimIdStr
<a id="L3486"></a><span class="ln">3486</span>                      <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot; — &quot;</span>
<a id="L3487"></a><span class="ln">3487</span>                      textEnc (cohortScopeLabel frame.<span class="hljs-title">ClaimScope</span>.[i])
<a id="L3488"></a><span class="ln">3488</span>                    ]
<a id="L3489"></a><span class="ln">3489</span>                    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [
<a id="L3490"></a><span class="ln">3490</span>                      textEnc (sprintf <span class="hljs-string">&quot;%s &#183; fence %d&quot;</span> holderText (int64 frame.<span class="hljs-title">ClaimFence</span>.[i]))
<a id="L3491"></a><span class="ln">3491</span>                    ]
<a id="L3492"></a><span class="ln">3492</span>                  ]
<a id="L3493"></a><span class="ln">3493</span>              ]
<a id="L3494"></a><span class="ln">3494</span>              <span class="hljs-keyword">match</span> claimView.<span class="hljs-title">HiddenTotal</span> <span class="hljs-keyword">with</span>
<a id="L3495"></a><span class="ln">3495</span>              <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3496"></a><span class="ln">3496</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L3497"></a><span class="ln">3497</span>                <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [
<a id="L3498"></a><span class="ln">3498</span>                  textEnc (<span class="hljs-title">Features</span>.<span class="hljs-title">CohortBoundedView</span>.claimOverflowLabel claimView)
<a id="L3499"></a><span class="ln">3499</span>                ]
<a id="L3500"></a><span class="ln">3500</span>            ]
<a id="L3501"></a><span class="ln">3501</span>          <span class="hljs-comment">// Landings: a vetoed one says who vetoed it and why. Bounded like the other lists, with the total in the header.</span>
<a id="L3502"></a><span class="ln">3502</span>          <span class="hljs-keyword">match</span> frame.<span class="hljs-title">LandingIds</span>.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L3503"></a><span class="ln">3503</span>          <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3504"></a><span class="ln">3504</span>          <span class="hljs-symbol">|</span> landingCount <span class="hljs-symbol">-&gt;</span>
<a id="L3505"></a><span class="ln">3505</span>            <span class="hljs-keyword">let</span> landingView <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortBoundedView</span>.landings <span class="hljs-title">Features</span>.<span class="hljs-title">CohortBoundedView</span>.rowCap frame
<a id="L3506"></a><span class="ln">3506</span>            <span class="hljs-title">Elem</span>.div [] [
<a id="L3507"></a><span class="ln">3507</span>              <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; margin-bottom: 0.2rem;&quot;</span> ] [
<a id="L3508"></a><span class="ln">3508</span>                textEnc (sprintf <span class="hljs-string">&quot;Landings (%d)&quot;</span> landingCount)
<a id="L3509"></a><span class="ln">3509</span>              ]
<a id="L3510"></a><span class="ln">3510</span>              <span class="hljs-title">Elem</span>.ul [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin: 2px 0; padding-left: 1.1em; font-size: 0.857rem; display: flex; flex-direction: column; gap: 0.3rem;&quot;</span> ] [
<a id="L3511"></a><span class="ln">3511</span>                <span class="hljs-keyword">for</span> i <span class="hljs-keyword">in</span> landingView.<span class="hljs-title">Shown</span> <span class="hljs-keyword">do</span>
<a id="L3512"></a><span class="ln">3512</span>                  <span class="hljs-keyword">let</span> (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">LandingId</span> landingId) <span class="hljs-symbol">=</span> frame.<span class="hljs-title">LandingIds</span>.[i]
<a id="L3513"></a><span class="ln">3513</span>                  <span class="hljs-keyword">let</span> requester <span class="hljs-symbol">=</span>
<a id="L3514"></a><span class="ln">3514</span>                    <span class="hljs-keyword">match</span> frame.<span class="hljs-title">LandingRequesterIndex</span>.[i] <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> frame.<span class="hljs-title">LandingRequesterIndex</span>.[i] <span class="hljs-symbol">&lt;</span> frame.<span class="hljs-title">MemberIds</span>.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L3515"></a><span class="ln">3515</span>                    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.display frame.<span class="hljs-title">MemberIds</span>.[frame.<span class="hljs-title">LandingRequesterIndex</span>.[i]]
<a id="L3516"></a><span class="ln">3516</span>                    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;(unknown member)&quot;</span>
<a id="L3517"></a><span class="ln">3517</span>                  <span class="hljs-title">Elem</span>.li [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;overflow-wrap: anywhere;&quot;</span> ] [
<a id="L3518"></a><span class="ln">3518</span>                    <span class="hljs-title">Elem</span>.div [] [ textEnc landingId ]
<a id="L3519"></a><span class="ln">3519</span>                    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [
<a id="L3520"></a><span class="ln">3520</span>                      textEnc (sprintf <span class="hljs-string">&quot;%s &#183; %s&quot;</span> requester (cohortLandingStateLabel frame.<span class="hljs-title">LandingState</span>.[i]))
<a id="L3521"></a><span class="ln">3521</span>                    ]
<a id="L3522"></a><span class="ln">3522</span>                  ]
<a id="L3523"></a><span class="ln">3523</span>              ]
<a id="L3524"></a><span class="ln">3524</span>              <span class="hljs-keyword">match</span> landingView.<span class="hljs-title">HiddenTotal</span> <span class="hljs-keyword">with</span>
<a id="L3525"></a><span class="ln">3525</span>              <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3526"></a><span class="ln">3526</span>              <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L3527"></a><span class="ln">3527</span>                <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [
<a id="L3528"></a><span class="ln">3528</span>                  textEnc (<span class="hljs-title">Features</span>.<span class="hljs-title">CohortBoundedView</span>.landingOverflowLabel landingView)
<a id="L3529"></a><span class="ln">3529</span>                ]
<a id="L3530"></a><span class="ln">3530</span>            ]
<a id="L3531"></a><span class="ln">3531</span>          renderCohortMatrix frame
<a id="L3532"></a><span class="ln">3532</span>          renderCohortTerritory frame
<a id="L3533"></a><span class="ln">3533</span>        ]
<a id="L3534"></a><span class="ln">3534</span>    ]
<a id="L3535"></a><span class="ln">3535</span>  
<a id="L3536"></a><span class="ln">3536</span>  <span class="hljs-comment">/// The panel with the tickets of the daemon&#39;s own store (`SeatNonces.shared`), which is what the page shows, and the standing</span>
<a id="L3537"></a><span class="ln">3537</span>  <span class="hljs-comment">/// of the holder the caller read.</span>
<a id="L3538"></a><span class="ln">3538</span>  <span class="hljs-keyword">and</span> renderCohortPanelFor (silence<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortStatusText</span>.<span class="hljs-title">HolderSilence</span>) (now<span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>) (frame<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">CohortFrame</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L3539"></a><span class="ln">3539</span>    renderCohortPanelCore <span class="hljs-title">SeatNonces</span>.shared.<span class="hljs-title">Issue</span> silence now frame
<a id="L3540"></a><span class="ln">3540</span>  
<a id="L3541"></a><span class="ln">3541</span>  <span class="hljs-comment">/// The panel with tickets from `seatTicket` and no holder called silent: a test&#39;s own store.</span>
<a id="L3542"></a><span class="ln">3542</span>  <span class="hljs-keyword">and</span> renderCohortPanelWith (seatTicket<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> string) (frame<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">CohortFrame</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L3543"></a><span class="ln">3543</span>    renderCohortPanelCore seatTicket <span class="hljs-title">Features</span>.<span class="hljs-title">CohortStatusText</span>.<span class="hljs-title">HolderSilence</span>.<span class="hljs-title">NotSilent</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span> frame
<a id="L3544"></a><span class="ln">3544</span>  
<a id="L3545"></a><span class="ln">3545</span>  <span class="hljs-comment">/// &#167;6.5 &quot;Matrix view — a picture, with a text fallback&quot;: the cohort test</span>
<a id="L3546"></a><span class="ln">3546</span>  <span class="hljs-comment">/// matrix rendered from the frame&#39;s own bitplanes</span>
<a id="L3547"></a><span class="ln">3547</span>  <span class="hljs-comment">/// (`CohortMatrixRender.toPng`/`toCharGrid`), inlined as a `data:image/png`</span>
<a id="L3548"></a><span class="ln">3548</span>  <span class="hljs-comment">/// `&lt;img&gt;` per &#167;6.5 (no served route, no extra HTTP round trip) with the</span>
<a id="L3549"></a><span class="ln">3549</span>  <span class="hljs-comment">/// fixed-pitch character grid behind a toggle as the accessible fallback.</span>
<a id="L3550"></a><span class="ln">3550</span>  <span class="hljs-comment">/// `frame.TestIds.Length = 0` (no test outcomes projected onto any session</span>
<a id="L3551"></a><span class="ln">3551</span>  <span class="hljs-comment">/// yet) renders nothing, matching the empty-state convention the rest of</span>
<a id="L3552"></a><span class="ln">3552</span>  <span class="hljs-comment">/// this panel already uses for zero members/zero claims.</span>
<a id="L3553"></a><span class="ln">3553</span>  <span class="hljs-keyword">and</span> <span class="hljs-keyword">private</span> renderCohortMatrix (frame<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">CohortFrame</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L3554"></a><span class="ln">3554</span>    <span class="hljs-keyword">match</span> frame.<span class="hljs-title">TestIds</span>.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L3555"></a><span class="ln">3555</span>    <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.div [] []
<a id="L3556"></a><span class="ln">3556</span>    <span class="hljs-symbol">|</span> testCount <span class="hljs-symbol">-&gt;</span>
<a id="L3557"></a><span class="ln">3557</span>      <span class="hljs-keyword">let</span> rowCount <span class="hljs-symbol">=</span> frame.<span class="hljs-title">Pass</span>.<span class="hljs-title">Length</span>
<a id="L3558"></a><span class="ln">3558</span>      <span class="hljs-keyword">let</span> dataUri <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortMatrixRender</span>.toPngDataUri frame.<span class="hljs-title">Pass</span> frame.<span class="hljs-title">Fail</span> frame.<span class="hljs-title">Stale</span>
<a id="L3559"></a><span class="ln">3559</span>      <span class="hljs-keyword">let</span> charGrid <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortMatrixRender</span>.toCharGrid frame.<span class="hljs-title">Pass</span> frame.<span class="hljs-title">Fail</span> frame.<span class="hljs-title">Stale</span>
<a id="L3560"></a><span class="ln">3560</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">CohortMatrix</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.2rem;&quot;</span> ] [
<a id="L3561"></a><span class="ln">3561</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; margin-bottom: 0.2rem;&quot;</span> ] [
<a id="L3562"></a><span class="ln">3562</span>          textEnc (sprintf <span class="hljs-string">&quot;Test matrix (%d tests x %d row%s)&quot;</span> testCount rowCount (<span class="hljs-keyword">if</span> rowCount <span class="hljs-symbol">=</span> <span class="hljs-number">1</span> <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;s&quot;</span>))
<a id="L3563"></a><span class="ln">3563</span>        ]
<a id="L3564"></a><span class="ln">3564</span>        <span class="hljs-title">Elem</span>.create <span class="hljs-string">&quot;img&quot;</span> [
<a id="L3565"></a><span class="ln">3565</span>          <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;src&quot;</span> (<span class="hljs-title">UserText</span>.ofString dataUri)
<a id="L3566"></a><span class="ln">3566</span>          <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;alt&quot;</span> <span class="hljs-string">&quot;Cohort test matrix — pass green, fail red, stale amber, not-run grey&quot;</span>
<a id="L3567"></a><span class="ln">3567</span>          <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;image-rendering: pixelated; width: 100%; max-width: 420px; display: block; border: 1px solid var(--border, #444);&quot;</span>
<a id="L3568"></a><span class="ln">3568</span>        ] []
<a id="L3569"></a><span class="ln">3569</span>        signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">CohortMatrixTextOpen</span> [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.3rem;&quot;</span> ] [
<a id="L3570"></a><span class="ln">3570</span>          <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor: pointer; font-size: 0.857rem; color: var(--fg-dim); user-select: none;&quot;</span> ] [
<a id="L3571"></a><span class="ln">3571</span>            <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Text fallback&quot;</span>
<a id="L3572"></a><span class="ln">3572</span>          ]
<a id="L3573"></a><span class="ln">3573</span>          <span class="hljs-title">Elem</span>.pre [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; line-height: 1.15; overflow-x: auto; margin: 0.3rem 0 0 0; white-space: pre;&quot;</span> ] [
<a id="L3574"></a><span class="ln">3574</span>            textEnc charGrid
<a id="L3575"></a><span class="ln">3575</span>          ]
<a id="L3576"></a><span class="ln">3576</span>        ]
<a id="L3577"></a><span class="ln">3577</span>      ]
<a id="L3578"></a><span class="ln">3578</span>  
<a id="L3579"></a><span class="ln">3579</span>  <span class="hljs-comment">/// &#167;6.5 &quot;Territory map&quot; (Phase 2 item 16), scoped to what `CohortFrame`</span>
<a id="L3580"></a><span class="ln">3580</span>  <span class="hljs-comment">/// actually carries — see `CohortTerritory`&#39;s module doc (`Features/CohortTerritory.fs`)</span>
<a id="L3581"></a><span class="ln">3581</span>  <span class="hljs-comment">/// for why this is claims-as-territory rather than the vision&#39;s full</span>
<a id="L3582"></a><span class="ln">3582</span>  <span class="hljs-comment">/// compile-list-with-coverage-health map (that data isn&#39;t on `CohortFrame`</span>
<a id="L3583"></a><span class="ln">3583</span>  <span class="hljs-comment">/// yet). Rendered as an inline SVG via `Text.raw`, the same no-served-route,</span>
<a id="L3584"></a><span class="ln">3584</span>  <span class="hljs-comment">/// no-new-stream pattern `renderCohortMatrix` uses for its PNG data URI —</span>
<a id="L3585"></a><span class="ln">3585</span>  <span class="hljs-comment">/// deterministic (`CohortTerritory.toSvg`) so it composes with the same</span>
<a id="L3586"></a><span class="ln">3586</span>  <span class="hljs-comment">/// `SnapshotRenderGuard` the matrix relies on. A frame with no Held/Orphaned</span>
<a id="L3587"></a><span class="ln">3587</span>  <span class="hljs-comment">/// claims anywhere renders nothing, matching this panel&#39;s other empty-state</span>
<a id="L3588"></a><span class="ln">3588</span>  <span class="hljs-comment">/// conventions (zero members, zero claims, zero test outcomes).</span>
<a id="L3589"></a><span class="ln">3589</span>  <span class="hljs-keyword">and</span> <span class="hljs-keyword">private</span> renderCohortTerritory (frame<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">CohortFrame</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L3590"></a><span class="ln">3590</span>    <span class="hljs-keyword">let</span> tiles <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortTerritory</span>.ofFrame frame
<a id="L3591"></a><span class="ln">3591</span>    <span class="hljs-keyword">match</span> tiles <span class="hljs-keyword">with</span>
<a id="L3592"></a><span class="ln">3592</span>    <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.div [] []
<a id="L3593"></a><span class="ln">3593</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L3594"></a><span class="ln">3594</span>      <span class="hljs-keyword">let</span> svg <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortTerritory</span>.toSvg <span class="hljs-number">320.0</span> <span class="hljs-number">200.0</span> tiles
<a id="L3595"></a><span class="ln">3595</span>      <span class="hljs-comment">// The picture keeps every tile (a fixed-size map); the TEXT legend is a</span>
<a id="L3596"></a><span class="ln">3596</span>      <span class="hljs-comment">// list and is bounded like the others, with an honest overflow line.</span>
<a id="L3597"></a><span class="ln">3597</span>      <span class="hljs-keyword">let</span> tileArr <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.ofList tiles
<a id="L3598"></a><span class="ln">3598</span>      <span class="hljs-keyword">let</span> legendView <span class="hljs-symbol">=</span>
<a id="L3599"></a><span class="ln">3599</span>        <span class="hljs-title">Features</span>.<span class="hljs-title">CohortBoundedView</span>.bound <span class="hljs-title">Features</span>.<span class="hljs-title">CohortBoundedView</span>.rowCap
<a id="L3600"></a><span class="ln">3600</span>          (<span class="hljs-keyword">fun</span> i <span class="hljs-symbol">-&gt;</span>
<a id="L3601"></a><span class="ln">3601</span>            <span class="hljs-keyword">match</span> tileArr.[i].<span class="hljs-title">HolderIndex</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L3602"></a><span class="ln">3602</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortBoundedView</span>.<span class="hljs-title">ClaimClass</span>.<span class="hljs-title">HeldClaim</span>
<a id="L3603"></a><span class="ln">3603</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortBoundedView</span>.<span class="hljs-title">ClaimClass</span>.<span class="hljs-title">OrphanedClaim</span>)
<a id="L3604"></a><span class="ln">3604</span>          tileArr.<span class="hljs-title">Length</span>
<a id="L3605"></a><span class="ln">3605</span>      <span class="hljs-keyword">let</span> legend <span class="hljs-symbol">=</span>
<a id="L3606"></a><span class="ln">3606</span>        [ <span class="hljs-keyword">for</span> i <span class="hljs-keyword">in</span> legendView.<span class="hljs-title">Shown</span> <span class="hljs-keyword">do</span>
<a id="L3607"></a><span class="ln">3607</span>            <span class="hljs-keyword">let</span> t <span class="hljs-symbol">=</span> tileArr.[i]
<a id="L3608"></a><span class="ln">3608</span>            <span class="hljs-keyword">let</span> holderText <span class="hljs-symbol">=</span>
<a id="L3609"></a><span class="ln">3609</span>              <span class="hljs-keyword">match</span> t.<span class="hljs-title">HolderIndex</span> <span class="hljs-symbol">&gt;=</span> <span class="hljs-number">0</span> <span class="hljs-symbol">&amp;&amp;</span> t.<span class="hljs-title">HolderIndex</span> <span class="hljs-symbol">&lt;</span> frame.<span class="hljs-title">MemberIds</span>.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L3610"></a><span class="ln">3610</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.display frame.<span class="hljs-title">MemberIds</span>.[t.<span class="hljs-title">HolderIndex</span>]
<a id="L3611"></a><span class="ln">3611</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;unclaimed&quot;</span>
<a id="L3612"></a><span class="ln">3612</span>            <span class="hljs-keyword">yield</span> sprintf <span class="hljs-string">&quot;%s — %s&quot;</span> t.<span class="hljs-title">Label</span> holderText
<a id="L3613"></a><span class="ln">3613</span>          <span class="hljs-keyword">match</span> legendView.<span class="hljs-title">HiddenTotal</span> <span class="hljs-keyword">with</span>
<a id="L3614"></a><span class="ln">3614</span>          <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3615"></a><span class="ln">3615</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">yield</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortBoundedView</span>.claimOverflowLabel legendView ]
<a id="L3616"></a><span class="ln">3616</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;\n&quot;</span>
<a id="L3617"></a><span class="ln">3617</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">CohortTerritory</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.4rem;&quot;</span> ] [
<a id="L3618"></a><span class="ln">3618</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; margin-bottom: 0.2rem;&quot;</span> ] [
<a id="L3619"></a><span class="ln">3619</span>          textEnc (sprintf <span class="hljs-string">&quot;Territory map (%d claimed path%s)&quot;</span> tiles.<span class="hljs-title">Length</span> (<span class="hljs-keyword">if</span> tiles.<span class="hljs-title">Length</span> <span class="hljs-symbol">=</span> <span class="hljs-number">1</span> <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;s&quot;</span>))
<a id="L3620"></a><span class="ln">3620</span>        ]
<a id="L3621"></a><span class="ln">3621</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;max-width: 420px;&quot;</span> ] [ <span class="hljs-title">Text</span>.raw svg ]
<a id="L3622"></a><span class="ln">3622</span>        signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">CohortTerritoryTextOpen</span> [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.3rem;&quot;</span> ] [
<a id="L3623"></a><span class="ln">3623</span>          <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor: pointer; font-size: 0.857rem; color: var(--fg-dim); user-select: none;&quot;</span> ] [
<a id="L3624"></a><span class="ln">3624</span>            <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Text fallback&quot;</span>
<a id="L3625"></a><span class="ln">3625</span>          ]
<a id="L3626"></a><span class="ln">3626</span>          <span class="hljs-title">Elem</span>.pre [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; line-height: 1.3; overflow-x: auto; margin: 0.3rem 0 0 0; white-space: pre-wrap;&quot;</span> ] [
<a id="L3627"></a><span class="ln">3627</span>            textEnc legend
<a id="L3628"></a><span class="ln">3628</span>          ]
<a id="L3629"></a><span class="ln">3629</span>        ]
<a id="L3630"></a><span class="ln">3630</span>      ]
<a id="L3631"></a><span class="ln">3631</span>  
<a id="L3632"></a><span class="ln">3632</span>  <span class="hljs-comment">/// The panel for a frame whose conductor nobody calls silent: the scrubbed (past) views, which have no clock to</span>
<a id="L3633"></a><span class="ln">3633</span>  <span class="hljs-comment">/// measure silence against, and every caller that has no lease to read.</span>
<a id="L3634"></a><span class="ln">3634</span>  <span class="hljs-keyword">let</span> renderCohortPanel (frame<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">CohortFrame</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L3635"></a><span class="ln">3635</span>    renderCohortPanelFor <span class="hljs-title">Features</span>.<span class="hljs-title">CohortStatusText</span>.<span class="hljs-title">HolderSilence</span>.<span class="hljs-title">NotSilent</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span> frame
<a id="L3636"></a><span class="ln">3636</span>  
<a id="L3637"></a><span class="ln">3637</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> cohortSpanOutcomeLabel (outcome<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortLanes</span>.<span class="hljs-title">SpanOutcome</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L3638"></a><span class="ln">3638</span>    <span class="hljs-keyword">match</span> outcome <span class="hljs-keyword">with</span>
<a id="L3639"></a><span class="ln">3639</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortLanes</span>.<span class="hljs-title">SpanOutcome</span>.<span class="hljs-title">Open</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;open&quot;</span>
<a id="L3640"></a><span class="ln">3640</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortLanes</span>.<span class="hljs-title">SpanOutcome</span>.<span class="hljs-title">Succeeded</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;succeeded&quot;</span>
<a id="L3641"></a><span class="ln">3641</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortLanes</span>.<span class="hljs-title">SpanOutcome</span>.<span class="hljs-title">Failed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;failed&quot;</span>
<a id="L3642"></a><span class="ln">3642</span>  
<a id="L3643"></a><span class="ln">3643</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> cohortLaneLabel (member_<span class="hljs-symbol">:</span> <span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span> option) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L3644"></a><span class="ln">3644</span>    <span class="hljs-keyword">match</span> member_ <span class="hljs-keyword">with</span>
<a id="L3645"></a><span class="ln">3645</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> m <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span>.display m
<a id="L3646"></a><span class="ln">3646</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Integration&quot;</span>
<a id="L3647"></a><span class="ln">3647</span>  
<a id="L3648"></a><span class="ln">3648</span>  <span class="hljs-comment">/// &#167;6.5 &quot;the lane view from `LaneEvents` with span flames from</span>
<a id="L3649"></a><span class="ln">3649</span>  <span class="hljs-comment">/// `CohortFrame.Spans`&quot; (Phase 2 item 16), scoped to what the shipped core</span>
<a id="L3650"></a><span class="ln">3650</span>  <span class="hljs-comment">/// actually carries — see `CohortLanes.fs`&#39;s module doc for why this reads</span>
<a id="L3651"></a><span class="ln">3651</span>  <span class="hljs-comment">/// the ledger (`DashboardInfra.ReadCohortLedger`) rather than a</span>
<a id="L3652"></a><span class="ln">3652</span>  <span class="hljs-comment">/// `CohortFrame.Spans` field that does not exist yet.</span>
<a id="L3653"></a><span class="ln">3653</span>  <span class="hljs-comment">///</span>
<a id="L3654"></a><span class="ln">3654</span>  <span class="hljs-comment">/// Deliberately a STANDALONE panel, not folded into `renderCohortPanel`&#39;s</span>
<a id="L3655"></a><span class="ln">3655</span>  <span class="hljs-comment">/// own `&lt;details&gt;`: `renderCohortPanel : CohortFrame&lt;MemberId&gt; -&gt; XmlNode`</span>
<a id="L3656"></a><span class="ln">3656</span>  <span class="hljs-comment">/// is called directly (one argument, a bare frame) by</span>
<a id="L3657"></a><span class="ln">3657</span>  <span class="hljs-comment">/// `CohortPanelTests.fs`/`CohortTerritoryPanelTests.fs` — two files that</span>
<a id="L3658"></a><span class="ln">3658</span>  <span class="hljs-comment">/// explicitly stay out of each other&#39;s way (see `CohortTerritoryPanelTests.fs`&#39;s</span>
<a id="L3659"></a><span class="ln">3659</span>  <span class="hljs-comment">/// own module doc) because another agent may be mid-edit on one of them.</span>
<a id="L3660"></a><span class="ln">3660</span>  <span class="hljs-comment">/// Widening `renderCohortPanel`&#39;s signature to also take the ledger would</span>
<a id="L3661"></a><span class="ln">3661</span>  <span class="hljs-comment">/// force a mechanical edit into both, on every call site, for no reason a</span>
<a id="L3662"></a><span class="ln">3662</span>  <span class="hljs-comment">/// merge should have to resolve. `Dashboard.fs` instead composes this</span>
<a id="L3663"></a><span class="ln">3663</span>  <span class="hljs-comment">/// panel&#39;s output as a sibling of `renderCohortPanel`&#39;s, so neither that</span>
<a id="L3664"></a><span class="ln">3664</span>  <span class="hljs-comment">/// function&#39;s signature nor its existing test call sites change at all.</span>
<a id="L3665"></a><span class="ln">3665</span>  <span class="hljs-comment">///</span>
<a id="L3666"></a><span class="ln">3666</span>  <span class="hljs-comment">/// Deterministic (`CohortLanes.toSvg`), same `SnapshotRenderGuard`</span>
<a id="L3667"></a><span class="ln">3667</span>  <span class="hljs-comment">/// composition as the matrix/territory islands. A ledger with no claim or</span>
<a id="L3668"></a><span class="ln">3668</span>  <span class="hljs-comment">/// landing activity on any lane renders nothing, matching this panel</span>
<a id="L3669"></a><span class="ln">3669</span>  <span class="hljs-comment">/// family&#39;s other empty-state conventions.</span>
<a id="L3670"></a><span class="ln">3670</span>  <span class="hljs-comment">/// One muted line for a part of a running cohort&#39;s panel that has nothing in it yet, saying which part and why.</span>
<a id="L3671"></a><span class="ln">3671</span>  <span class="hljs-keyword">let</span> cohortEmptyNote (because<span class="hljs-symbol">:</span> <span class="hljs-title">CohortEmptyBecause</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L3672"></a><span class="ln">3672</span>    <span class="hljs-title">Elem</span>.div
<a id="L3673"></a><span class="ln">3673</span>      [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta cohort-empty-note&quot;</span>
<a id="L3674"></a><span class="ln">3674</span>        <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; margin-top: 0.3rem;&quot;</span>
<a id="L3675"></a><span class="ln">3675</span>        testid <span class="hljs-string">&quot;cohort-empty-note&quot;</span> ]
<a id="L3676"></a><span class="ln">3676</span>      [ textEnc (<span class="hljs-title">CohortEmptyBecause</span>.text because) ]
<a id="L3677"></a><span class="ln">3677</span>  
<a id="L3678"></a><span class="ln">3678</span>  <span class="hljs-keyword">let</span> renderCohortLanesPanel (ledgerEntries<span class="hljs-symbol">:</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">LedgerEntry</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberTable</span>.<span class="hljs-title">MemberId</span><span class="hljs-symbol">&gt;</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L3679"></a><span class="ln">3679</span>    <span class="hljs-keyword">let</span> model <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortLanes</span>.project ledgerEntries
<a id="L3680"></a><span class="ln">3680</span>    <span class="hljs-keyword">let</span> hasActivity <span class="hljs-symbol">=</span> model.<span class="hljs-title">Lanes</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.exists (<span class="hljs-keyword">fun</span> lane <span class="hljs-symbol">-&gt;</span> <span class="hljs-keyword">not</span> lane.<span class="hljs-title">Spans</span>.<span class="hljs-title">IsEmpty</span>)
<a id="L3681"></a><span class="ln">3681</span>    <span class="hljs-keyword">match</span> hasActivity <span class="hljs-keyword">with</span>
<a id="L3682"></a><span class="ln">3682</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> cohortEmptyNote <span class="hljs-title">CohortEmptyBecause</span>.<span class="hljs-title">NoLaneActivity</span>
<a id="L3683"></a><span class="ln">3683</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3684"></a><span class="ln">3684</span>      <span class="hljs-keyword">let</span> laneCount <span class="hljs-symbol">=</span> model.<span class="hljs-title">Lanes</span>.<span class="hljs-title">Length</span>
<a id="L3685"></a><span class="ln">3685</span>      <span class="hljs-keyword">let</span> rowHeight <span class="hljs-symbol">=</span> <span class="hljs-number">16.0</span>
<a id="L3686"></a><span class="ln">3686</span>      <span class="hljs-keyword">let</span> lanesSvg <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">CohortLanes</span>.toSvg cohortLaneLabel <span class="hljs-number">320.0</span> rowHeight model
<a id="L3687"></a><span class="ln">3687</span>      <span class="hljs-keyword">let</span> legend <span class="hljs-symbol">=</span>
<a id="L3688"></a><span class="ln">3688</span>        model.<span class="hljs-title">Lanes</span>
<a id="L3689"></a><span class="ln">3689</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.collect (<span class="hljs-keyword">fun</span> lane <span class="hljs-symbol">-&gt;</span>
<a id="L3690"></a><span class="ln">3690</span>          lane.<span class="hljs-title">Spans</span>
<a id="L3691"></a><span class="ln">3691</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s — %s (%s)&quot;</span> (cohortLaneLabel lane.<span class="hljs-title">Member</span>) s.<span class="hljs-title">Label</span> (cohortSpanOutcomeLabel s.<span class="hljs-title">Outcome</span>)))
<a id="L3692"></a><span class="ln">3692</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;\n&quot;</span>
<a id="L3693"></a><span class="ln">3693</span>      signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">CohortLanesPanelOpen</span> [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">CohortLanes</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;panel&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.4rem;&quot;</span> ] [
<a id="L3694"></a><span class="ln">3694</span>        <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor: pointer; font-weight: bold; font-size: 0.857rem; user-select: none; color: var(--fg-blue);&quot;</span> ] [
<a id="L3695"></a><span class="ln">3695</span>          textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Reload</span>)
<a id="L3696"></a><span class="ln">3696</span>          textEnc (sprintf <span class="hljs-string">&quot;Lanes — %d lane%s&quot;</span> laneCount (<span class="hljs-keyword">if</span> laneCount <span class="hljs-symbol">=</span> <span class="hljs-number">1</span> <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;s&quot;</span>))
<a id="L3697"></a><span class="ln">3697</span>        ]
<a id="L3698"></a><span class="ln">3698</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;max-width: 420px; margin-top: 0.4rem;&quot;</span> ] [ <span class="hljs-title">Text</span>.raw lanesSvg ]
<a id="L3699"></a><span class="ln">3699</span>        signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">CohortLanesTextOpen</span> [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.3rem;&quot;</span> ] [
<a id="L3700"></a><span class="ln">3700</span>          <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor: pointer; font-size: 0.857rem; color: var(--fg-dim); user-select: none;&quot;</span> ] [
<a id="L3701"></a><span class="ln">3701</span>            <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Text fallback&quot;</span>
<a id="L3702"></a><span class="ln">3702</span>          ]
<a id="L3703"></a><span class="ln">3703</span>          <span class="hljs-title">Elem</span>.pre [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; line-height: 1.3; overflow-x: auto; margin: 0.3rem 0 0 0; white-space: pre-wrap;&quot;</span> ] [
<a id="L3704"></a><span class="ln">3704</span>            textEnc legend
<a id="L3705"></a><span class="ln">3705</span>          ]
<a id="L3706"></a><span class="ln">3706</span>        ]
<a id="L3707"></a><span class="ln">3707</span>      ]
<a id="L3708"></a><span class="ln">3708</span>  
<a id="L3709"></a><span class="ln">3709</span>  <span class="hljs-comment">/// What the trunk did with each landing that landed: whether the trunk session&#39;s running app took it, by which mechanism, and what</span>
<a id="L3710"></a><span class="ln">3710</span>  <span class="hljs-comment">/// the save pipeline said (a patch pending until its new body has run, a restart and the cause it names). A landing the trunk is</span>
<a id="L3711"></a><span class="ln">3711</span>  <span class="hljs-comment">/// following or has queued is listed as such. Renders nothing before the first landing lands, like the lane view.</span>
<a id="L3712"></a><span class="ln">3712</span>  <span class="hljs-keyword">let</span> renderTrunkPanel (machine<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">TrunkFollow</span>.<span class="hljs-title">TrunkMachine</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L3713"></a><span class="ln">3713</span>    <span class="hljs-keyword">let</span> landingText (<span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>.<span class="hljs-title">LandingId</span> id) <span class="hljs-symbol">=</span> id
<a id="L3714"></a><span class="ln">3714</span>    <span class="hljs-keyword">let</span> landings <span class="hljs-symbol">=</span> machine.<span class="hljs-title">Records</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.rev
<a id="L3715"></a><span class="ln">3715</span>    <span class="hljs-keyword">let</span> inFlight <span class="hljs-symbol">=</span>
<a id="L3716"></a><span class="ln">3716</span>      <span class="hljs-keyword">match</span> machine.<span class="hljs-title">Phase</span> <span class="hljs-keyword">with</span>
<a id="L3717"></a><span class="ln">3717</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">TrunkFollow</span>.<span class="hljs-title">Phase</span>.<span class="hljs-title">Idle</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L3718"></a><span class="ln">3718</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">TrunkFollow</span>.<span class="hljs-title">Phase</span>.<span class="hljs-title">Moving</span> l <span class="hljs-symbol">-&gt;</span> [ landingText l.<span class="hljs-title">Landing</span>, <span class="hljs-string">&quot;following: moving the trunk checkout&quot;</span> ]
<a id="L3719"></a><span class="ln">3719</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">TrunkFollow</span>.<span class="hljs-title">Phase</span>.<span class="hljs-title">Delivering</span> (l, _, waiting, _) <span class="hljs-symbol">-&gt;</span>
<a id="L3720"></a><span class="ln">3720</span>        [ landingText l.<span class="hljs-title">Landing</span>, sprintf <span class="hljs-string">&quot;following: waiting on session %s&quot;</span> (<span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span> waiting) ]
<a id="L3721"></a><span class="ln">3721</span>    <span class="hljs-keyword">let</span> queued <span class="hljs-symbol">=</span> machine.<span class="hljs-title">Queued</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> l <span class="hljs-symbol">-&gt;</span> landingText l.<span class="hljs-title">Landing</span>, <span class="hljs-string">&quot;queued behind the landing in flight&quot;</span>)
<a id="L3722"></a><span class="ln">3722</span>    <span class="hljs-keyword">match</span> landings, inFlight, queued <span class="hljs-keyword">with</span>
<a id="L3723"></a><span class="ln">3723</span>    <span class="hljs-symbol">|</span> [], [], [] <span class="hljs-symbol">-&gt;</span> cohortEmptyNote <span class="hljs-title">CohortEmptyBecause</span>.<span class="hljs-title">NoLandingFollowed</span>
<a id="L3724"></a><span class="ln">3724</span>    <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L3725"></a><span class="ln">3725</span>      <span class="hljs-keyword">let</span> count <span class="hljs-symbol">=</span> <span class="hljs-title">List</span>.length landings
<a id="L3726"></a><span class="ln">3726</span>      signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">CohortTrunkOpen</span> [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">CohortTrunk</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;panel&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.4rem;&quot;</span> ] [
<a id="L3727"></a><span class="ln">3727</span>        <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor: pointer; font-weight: bold; font-size: 0.857rem; user-select: none; color: var(--fg-blue);&quot;</span> ] [
<a id="L3728"></a><span class="ln">3728</span>          textEnc (sprintf <span class="hljs-string">&quot;Trunk: %d landing%s followed&quot;</span> count (<span class="hljs-keyword">if</span> count <span class="hljs-symbol">=</span> <span class="hljs-number">1</span> <span class="hljs-keyword">then</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-keyword">else</span> <span class="hljs-string">&quot;s&quot;</span>))
<a id="L3729"></a><span class="ln">3729</span>        ]
<a id="L3730"></a><span class="ln">3730</span>        <span class="hljs-title">Elem</span>.ul [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin: 2px 0; padding-left: 1.1em; font-size: 0.857rem; display: flex; flex-direction: column; gap: 0.3rem;&quot;</span> ] [
<a id="L3731"></a><span class="ln">3731</span>          <span class="hljs-keyword">for</span> id, text <span class="hljs-keyword">in</span> inFlight <span class="hljs-symbol">@</span> queued <span class="hljs-keyword">do</span>
<a id="L3732"></a><span class="ln">3732</span>            <span class="hljs-title">Elem</span>.li [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;overflow-wrap: anywhere;&quot;</span> ] [
<a id="L3733"></a><span class="ln">3733</span>              <span class="hljs-title">Elem</span>.div [] [ textEnc id ]
<a id="L3734"></a><span class="ln">3734</span>              <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [ textEnc text ]
<a id="L3735"></a><span class="ln">3735</span>            ]
<a id="L3736"></a><span class="ln">3736</span>          <span class="hljs-keyword">for</span> record <span class="hljs-keyword">in</span> landings <span class="hljs-keyword">do</span>
<a id="L3737"></a><span class="ln">3737</span>            <span class="hljs-title">Elem</span>.li [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;overflow-wrap: anywhere;&quot;</span> ] [
<a id="L3738"></a><span class="ln">3738</span>              <span class="hljs-title">Elem</span>.div [] [ textEnc (sprintf <span class="hljs-string">&quot;%s at %s&quot;</span> (landingText record.<span class="hljs-title">Landing</span>) (record.<span class="hljs-title">Commit</span>.<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, min <span class="hljs-number">8</span> record.<span class="hljs-title">Commit</span>.<span class="hljs-title">Length</span>))) ]
<a id="L3739"></a><span class="ln">3739</span>              <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [ textEnc (<span class="hljs-title">Features</span>.<span class="hljs-title">TrunkFollow</span>.describeVerdict record.<span class="hljs-title">Verdict</span>) ]
<a id="L3740"></a><span class="ln">3740</span>            ]
<a id="L3741"></a><span class="ln">3741</span>        ]
<a id="L3742"></a><span class="ln">3742</span>      ]
<a id="L3743"></a><span class="ln">3743</span>  
<a id="L3744"></a><span class="ln">3744</span>  <span class="hljs-comment">/// &#167;6.5&#39;s time-scrubber (Phase 2 item 16): &quot;the scrubber over a CohortFrame</span>
<a id="L3745"></a><span class="ln">3745</span>  <span class="hljs-comment">/// SnapshotRing with per-tab Viewing and `f` = `fork_cohort` at the viewed</span>
<a id="L3746"></a><span class="ln">3746</span>  <span class="hljs-comment">/// seq&quot;. See `CohortScrubber.fs`&#39;s module doc for why no `SnapshotRing`/</span>
<a id="L3747"></a><span class="ln">3747</span>  <span class="hljs-comment">/// `fork_cohort` needed building — scrubbing replays a shorter ledger</span>
<a id="L3748"></a><span class="ln">3748</span>  <span class="hljs-comment">/// prefix through the SAME `Cohort.project` the live view uses, and</span>
<a id="L3749"></a><span class="ln">3749</span>  <span class="hljs-comment">/// forking is honestly left unbuilt (`Cohort.fs` has no fork</span>
<a id="L3750"></a><span class="ln">3750</span>  <span class="hljs-comment">/// command/event). `viewingSeq = None` renders the LIVE affordance (drag</span>
<a id="L3751"></a><span class="ln">3751</span>  <span class="hljs-comment">/// the slider back from `latest` to start scrubbing); `Some seq` renders</span>
<a id="L3752"></a><span class="ln">3752</span>  <span class="hljs-comment">/// the VIEWING affordance plus a &quot;back to live&quot; button. `latestSeq = None`</span>
<a id="L3753"></a><span class="ln">3753</span>  <span class="hljs-comment">/// (an empty ledger — nothing has happened yet) renders nothing, matching</span>
<a id="L3754"></a><span class="ln">3754</span>  <span class="hljs-comment">/// this panel family&#39;s other empty-state conventions.</span>
<a id="L3755"></a><span class="ln">3755</span>  <span class="hljs-comment">///</span>
<a id="L3756"></a><span class="ln">3756</span>  <span class="hljs-comment">/// The range input&#39;s `change` event reads the slider&#39;s value directly off</span>
<a id="L3757"></a><span class="ln">3757</span>  <span class="hljs-comment">/// `event.target` (the same `var t=event.target.value; @post(...)` idiom</span>
<a id="L3758"></a><span class="ln">3758</span>  <span class="hljs-comment">/// `renderThemePicker`&#39;s onchange handler uses) and posts it as</span>
<a id="L3759"></a><span class="ln">3759</span>  <span class="hljs-comment">/// `Signals.CohortViewingSeq` — Datastar&#39;s `@post` sends the WHOLE current</span>
<a id="L3760"></a><span class="ln">3760</span>  <span class="hljs-comment">/// signal store alongside it, so `Dashboard.fs`&#39;s handler still reads</span>
<a id="L3761"></a><span class="ln">3761</span>  <span class="hljs-comment">/// `Signals.ClientId` off the same request body without this control</span>
<a id="L3762"></a><span class="ln">3762</span>  <span class="hljs-comment">/// needing to know about client ids at all.</span>
<a id="L3763"></a><span class="ln">3763</span>  <span class="hljs-keyword">let</span> renderCohortScrubControl (viewingSeq<span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>ledgerSeq<span class="hljs-symbol">&gt;</span> option) (latestSeq<span class="hljs-symbol">:</span> int64<span class="hljs-symbol">&lt;</span>ledgerSeq<span class="hljs-symbol">&gt;</span> option) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L3764"></a><span class="ln">3764</span>    <span class="hljs-keyword">match</span> latestSeq <span class="hljs-keyword">with</span>
<a id="L3765"></a><span class="ln">3765</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> cohortEmptyNote <span class="hljs-title">CohortEmptyBecause</span>.<span class="hljs-title">EmptyLedger</span>
<a id="L3766"></a><span class="ln">3766</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> latest <span class="hljs-symbol">-&gt;</span>
<a id="L3767"></a><span class="ln">3767</span>      <span class="hljs-keyword">let</span> latestInt <span class="hljs-symbol">=</span> int64 latest
<a id="L3768"></a><span class="ln">3768</span>      <span class="hljs-keyword">let</span> currentInt <span class="hljs-symbol">=</span> viewingSeq <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map int64 <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue latestInt
<a id="L3769"></a><span class="ln">3769</span>      <span class="hljs-keyword">let</span> scrubEndpoint <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;/dashboard/cohort/scrub&quot;</span>
<a id="L3770"></a><span class="ln">3770</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">CohortScrubber</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.3rem; padding-bottom: 0.3rem; border-bottom: 1px solid var(--border, #444); display: flex; flex-direction: column; gap: 0.3rem;&quot;</span> ] [
<a id="L3771"></a><span class="ln">3771</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; display: flex; align-items: center; gap: 0.4rem; flex-wrap: wrap;&quot;</span> ] [
<a id="L3772"></a><span class="ln">3772</span>          textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Time</span>)
<a id="L3773"></a><span class="ln">3773</span>          <span class="hljs-keyword">match</span> viewingSeq <span class="hljs-keyword">with</span>
<a id="L3774"></a><span class="ln">3774</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color: var(--fg-green, #27ae60);&quot;</span> ] [ textEnc (sprintf <span class="hljs-string">&quot;LIVE &#183; v%d&quot;</span> latestInt) ]
<a id="L3775"></a><span class="ln">3775</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> v <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color: var(--fg-amber, orange);&quot;</span> ] [ textEnc (sprintf <span class="hljs-string">&quot;Viewing v%d of v%d&quot;</span> (int64 v) latestInt) ]
<a id="L3776"></a><span class="ln">3776</span>          <span class="hljs-title">Elem</span>.create <span class="hljs-string">&quot;input&quot;</span> [
<a id="L3777"></a><span class="ln">3777</span>            <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;type&quot;</span> <span class="hljs-string">&quot;range&quot;</span>
<a id="L3778"></a><span class="ln">3778</span>            <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;min&quot;</span> <span class="hljs-string">&quot;0&quot;</span>
<a id="L3779"></a><span class="ln">3779</span>            <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;max&quot;</span> (<span class="hljs-title">UserText</span>.ofString (string latestInt))
<a id="L3780"></a><span class="ln">3780</span>            <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;value&quot;</span> (<span class="hljs-title">UserText</span>.ofString (string currentInt))
<a id="L3781"></a><span class="ln">3781</span>            <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;flex: 1 1 100px; min-width: 60px;&quot;</span>
<a id="L3782"></a><span class="ln">3782</span>            <span class="hljs-title">Sink</span>.onEvent (<span class="hljs-title">DomEvent</span>.<span class="hljs-title">Change</span>, sprintf <span class="hljs-string">&quot;var v=event.target.value; @post(&#39;%s&#39;, {%s: v})&quot;</span> scrubEndpoint <span class="hljs-title">Signals</span>.<span class="hljs-title">CohortViewingSeq</span>)
<a id="L3783"></a><span class="ln">3783</span>          ] []
<a id="L3784"></a><span class="ln">3784</span>          <span class="hljs-keyword">match</span> viewingSeq <span class="hljs-keyword">with</span>
<a id="L3785"></a><span class="ln">3785</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L3786"></a><span class="ln">3786</span>            <span class="hljs-title">Elem</span>.button [
<a id="L3787"></a><span class="ln">3787</span>              <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;session-btn&quot;</span>
<a id="L3788"></a><span class="ln">3788</span>              <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;title&quot;</span> <span class="hljs-string">&quot;Back to live&quot;</span>
<a id="L3789"></a><span class="ln">3789</span>              <span class="hljs-title">Sink</span>.onEvent (<span class="hljs-title">DomEvent</span>.<span class="hljs-title">Click</span>, sprintf <span class="hljs-string">&quot;@post(&#39;%s&#39;, {%s: &#39;&#39;})&quot;</span> scrubEndpoint <span class="hljs-title">Signals</span>.<span class="hljs-title">CohortViewingSeq</span>)
<a id="L3790"></a><span class="ln">3790</span>            ] [ textEnc (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Skip</span>) ]
<a id="L3791"></a><span class="ln">3791</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.div [] []
<a id="L3792"></a><span class="ln">3792</span>          <span class="hljs-title">Elem</span>.button [
<a id="L3793"></a><span class="ln">3793</span>            <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;disabled&quot;</span> <span class="hljs-string">&quot;disabled&quot;</span>
<a id="L3794"></a><span class="ln">3794</span>            <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;title&quot;</span> <span class="hljs-string">&quot;Forking a cohort from a scrubbed seq is not supported yet — Cohort.fs has no fork command/event to send (see CohortScrubber.fs&#39;s module doc).&quot;</span>
<a id="L3795"></a><span class="ln">3795</span>            <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; opacity: 0.5; cursor: not-allowed;&quot;</span>
<a id="L3796"></a><span class="ln">3796</span>          ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;⑂ fork (not yet supported)&quot;</span> ]
<a id="L3797"></a><span class="ln">3797</span>        ]
<a id="L3798"></a><span class="ln">3798</span>      ]
<a id="L3799"></a><span class="ln">3799</span>  
<a id="L3800"></a><span class="ln">3800</span>  
<a id="L3801"></a><span class="ln">3801</span>  <span class="hljs-keyword">module</span> <span class="hljs-keyword">private</span> <span class="hljs-title">LiveTestActivityView</span> <span class="hljs-symbol">=</span>
<a id="L3802"></a><span class="ln">3802</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Activity</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTestActivity</span>.<span class="hljs-title">LiveTestActivity</span>
<a id="L3803"></a><span class="ln">3803</span>  
<a id="L3804"></a><span class="ln">3804</span>    <span class="hljs-comment">/// Passed in green, failed in red, so one failure is not lost in a green count.</span>
<a id="L3805"></a><span class="ln">3805</span>    <span class="hljs-keyword">let</span> counts (tally<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTestActivity</span>.<span class="hljs-title">TestTally</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> list <span class="hljs-symbol">=</span>
<a id="L3806"></a><span class="ln">3806</span>      [ tally.<span class="hljs-title">Passed</span>, <span class="hljs-string">&quot;var(--fg-green, #27ae60)&quot;</span>, <span class="hljs-string">&quot;✓&quot;</span>
<a id="L3807"></a><span class="ln">3807</span>        tally.<span class="hljs-title">Failed</span>, <span class="hljs-string">&quot;var(--fg-red, #e74c3c)&quot;</span>, <span class="hljs-string">&quot;✗&quot;</span> ]
<a id="L3808"></a><span class="ln">3808</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> (n, _, _) <span class="hljs-symbol">-&gt;</span> n <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span>)
<a id="L3809"></a><span class="ln">3809</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (n, color, glyph) <span class="hljs-symbol">-&gt;</span>
<a id="L3810"></a><span class="ln">3810</span>        <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;color: %s; margin-right: 0.25rem;&quot;</span> color) ] [ textEnc (sprintf <span class="hljs-string">&quot;%d%s&quot;</span> n glyph) ])
<a id="L3811"></a><span class="ln">3811</span>  
<a id="L3812"></a><span class="ln">3812</span>    <span class="hljs-keyword">let</span> header (activity<span class="hljs-symbol">:</span> <span class="hljs-title">Activity</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> list <span class="hljs-symbol">=</span>
<a id="L3813"></a><span class="ln">3813</span>      <span class="hljs-keyword">match</span> activity <span class="hljs-keyword">with</span>
<a id="L3814"></a><span class="ln">3814</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">Off</span> <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Live Testing: OFF&quot;</span> ]
<a id="L3815"></a><span class="ln">3815</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">Running</span> tally
<a id="L3816"></a><span class="ln">3816</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">Settled</span> tally
<a id="L3817"></a><span class="ln">3817</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">Rebuilding</span> (_, tally)
<a id="L3818"></a><span class="ln">3818</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">BlockedByCompileErrors</span> (_, _, tally)
<a id="L3819"></a><span class="ln">3819</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">BlockedByFailedRebuild</span> (_, tally) <span class="hljs-symbol">-&gt;</span>
<a id="L3820"></a><span class="ln">3820</span>        <span class="hljs-comment">// One span for the counts: the header spreads its children apart, so</span>
<a id="L3821"></a><span class="ln">3821</span>        <span class="hljs-comment">// separate spans would scatter the passed and failed counts.</span>
<a id="L3822"></a><span class="ln">3822</span>        <span class="hljs-keyword">match</span> counts tally <span class="hljs-keyword">with</span>
<a id="L3823"></a><span class="ln">3823</span>        <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Live Testing: ON&quot;</span> ]
<a id="L3824"></a><span class="ln">3824</span>        <span class="hljs-symbol">|</span> shown <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Live Testing: ON&quot;</span>; <span class="hljs-title">Elem</span>.span [] shown ]
<a id="L3825"></a><span class="ln">3825</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">Discovering</span>
<a id="L3826"></a><span class="ln">3826</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">DiscoveryFailed</span> _
<a id="L3827"></a><span class="ln">3827</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">NoTestsFound</span> _ <span class="hljs-symbol">-&gt;</span> [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;Live Testing: ON&quot;</span> ]
<a id="L3828"></a><span class="ln">3828</span>  
<a id="L3829"></a><span class="ln">3829</span>    <span class="hljs-comment">/// Problems read red, work in progress blue, so the line says at a glance whether to act.</span>
<a id="L3830"></a><span class="ln">3830</span>    <span class="hljs-keyword">let</span> tone (activity<span class="hljs-symbol">:</span> <span class="hljs-title">Activity</span>) <span class="hljs-symbol">=</span>
<a id="L3831"></a><span class="ln">3831</span>      <span class="hljs-keyword">match</span> activity <span class="hljs-keyword">with</span>
<a id="L3832"></a><span class="ln">3832</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">DiscoveryFailed</span> _
<a id="L3833"></a><span class="ln">3833</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">BlockedByCompileErrors</span> _
<a id="L3834"></a><span class="ln">3834</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">BlockedByFailedRebuild</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;color: var(--fg-red, #e74c3c);&quot;</span>
<a id="L3835"></a><span class="ln">3835</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">Settled</span> tally <span class="hljs-keyword">when</span> tally.<span class="hljs-title">Failed</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;color: var(--fg-red, #e74c3c);&quot;</span>
<a id="L3836"></a><span class="ln">3836</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">Discovering</span>
<a id="L3837"></a><span class="ln">3837</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">Rebuilding</span> _
<a id="L3838"></a><span class="ln">3838</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">Running</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;color: var(--fg-blue);&quot;</span>
<a id="L3839"></a><span class="ln">3839</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">Off</span>
<a id="L3840"></a><span class="ln">3840</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">NoTestsFound</span> _
<a id="L3841"></a><span class="ln">3841</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">Settled</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L3842"></a><span class="ln">3842</span>  
<a id="L3843"></a><span class="ln">3843</span>    <span class="hljs-keyword">let</span> words (activity<span class="hljs-symbol">:</span> <span class="hljs-title">Activity</span>) <span class="hljs-symbol">=</span>
<a id="L3844"></a><span class="ln">3844</span>      <span class="hljs-keyword">match</span> activity <span class="hljs-keyword">with</span>
<a id="L3845"></a><span class="ln">3845</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Activity</span>.<span class="hljs-title">Off</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Enable to run tests on every keystroke and file save.&quot;</span>
<a id="L3846"></a><span class="ln">3846</span>      <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTestActivity</span>.<span class="hljs-title">LiveTestActivity</span>.describe other
<a id="L3847"></a><span class="ln">3847</span>  
<a id="L3848"></a><span class="ln">3848</span>  <span class="hljs-comment">/// Render the live testing panel from the session&#39;s one activity state: the ON/OFF</span>
<a id="L3849"></a><span class="ln">3849</span>  <span class="hljs-comment">/// header with counts, a toggle that shows it is in flight, and the activity in words.</span>
<a id="L3850"></a><span class="ln">3850</span>  <span class="hljs-keyword">let</span> renderLiveTestingPanel (activity<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTestActivity</span>.<span class="hljs-title">LiveTestActivity</span>) <span class="hljs-symbol">=</span>
<a id="L3851"></a><span class="ln">3851</span>    <span class="hljs-keyword">let</span> endpoint, label, pending <span class="hljs-symbol">=</span>
<a id="L3852"></a><span class="ln">3852</span>      <span class="hljs-keyword">match</span> activity <span class="hljs-keyword">with</span>
<a id="L3853"></a><span class="ln">3853</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTestActivity</span>.<span class="hljs-title">LiveTestActivity</span>.<span class="hljs-title">Off</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DashboardRoutes</span>.<span class="hljs-title">LiveTestingEnable</span>, <span class="hljs-string">&quot;Enable&quot;</span>, <span class="hljs-string">&quot;Turning on…&quot;</span>
<a id="L3854"></a><span class="ln">3854</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DashboardRoutes</span>.<span class="hljs-title">LiveTestingDisable</span>, <span class="hljs-string">&quot;Disable&quot;</span>, <span class="hljs-string">&quot;Turning off…&quot;</span>
<a id="L3855"></a><span class="ln">3855</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">LiveTestingPanel</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;panel&quot;</span> ] [
<a id="L3856"></a><span class="ln">3856</span>      <span class="hljs-title">Elem</span>.h2 [] (<span class="hljs-title">LiveTestActivityView</span>.header activity)
<a id="L3857"></a><span class="ln">3857</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; gap: 4px; margin-bottom: 0.5rem;&quot;</span> ] [
<a id="L3858"></a><span class="ln">3858</span>        <span class="hljs-title">Elem</span>.button
<a id="L3859"></a><span class="ln">3859</span>          [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-btn&quot;</span>
<a id="L3860"></a><span class="ln">3860</span>            <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;flex: 1; height: 1.5rem; padding: 0 0.5rem; font-size: 0.857rem;&quot;</span>
<a id="L3861"></a><span class="ln">3861</span>            testid <span class="hljs-string">&quot;live-testing-toggle&quot;</span>
<a id="L3862"></a><span class="ln">3862</span>            <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span> (<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;%s — %s live testing&quot;</span> label (<span class="hljs-keyword">match</span> activity <span class="hljs-keyword">with</span> <span class="hljs-title">Features</span>.<span class="hljs-title">LiveTestActivity</span>.<span class="hljs-title">LiveTestActivity</span>.<span class="hljs-title">Off</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;start&quot;</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;stop&quot;</span>)))
<a id="L3863"></a><span class="ln">3863</span>            <span class="hljs-title">Ds</span>.indicator <span class="hljs-title">Signals</span>.<span class="hljs-title">LiveTestingLoading</span>
<a id="L3864"></a><span class="ln">3864</span>            <span class="hljs-title">Ds</span>.attr&#39; (<span class="hljs-string">&quot;disabled&quot;</span>, <span class="hljs-string">&quot;$liveTestingLoading&quot;</span>)
<a id="L3865"></a><span class="ln">3865</span>            <span class="hljs-title">Sink</span>.onClick (<span class="hljs-title">Sink</span>.post endpoint) ]
<a id="L3866"></a><span class="ln">3866</span>          [ <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Ds</span>.show <span class="hljs-string">&quot;$liveTestingLoading&quot;</span> ] [ textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Busy</span> <span class="hljs-symbol">+</span> pending) ]
<a id="L3867"></a><span class="ln">3867</span>            <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Ds</span>.show <span class="hljs-string">&quot;!$liveTestingLoading&quot;</span> ] [ textEnc label ] ]
<a id="L3868"></a><span class="ln">3868</span>      ]
<a id="L3869"></a><span class="ln">3869</span>      <span class="hljs-comment">// Reasons carry compiler output, which contains markup characters.</span>
<a id="L3870"></a><span class="ln">3870</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style (<span class="hljs-string">&quot;font-size: 0.857rem; &quot;</span> <span class="hljs-symbol">+</span> <span class="hljs-title">LiveTestActivityView</span>.tone activity) ] [
<a id="L3871"></a><span class="ln">3871</span>        textEnc (<span class="hljs-title">LiveTestActivityView</span>.words activity)
<a id="L3872"></a><span class="ln">3872</span>      ]
<a id="L3873"></a><span class="ln">3873</span>    ]
<a id="L3874"></a><span class="ln">3874</span>  
<a id="L3875"></a><span class="ln">3875</span>  <span class="hljs-comment">/// Render session context panel with warmup details (assemblies, namespaces, files).</span>
<a id="L3876"></a><span class="ln">3876</span>  <span class="hljs-comment">/// Uses HTML &lt;details&gt;/&lt;summary&gt; so it&#39;s collapsed by default.</span>
<a id="L3877"></a><span class="ln">3877</span>  <span class="hljs-keyword">let</span> renderSessionContextPanel (ctx<span class="hljs-symbol">:</span> <span class="hljs-title">SessionContext</span>) <span class="hljs-symbol">=</span>
<a id="L3878"></a><span class="ln">3878</span>    <span class="hljs-keyword">let</span> summaryText <span class="hljs-symbol">=</span> <span class="hljs-title">SessionContext</span>.summary ctx
<a id="L3879"></a><span class="ln">3879</span>  
<a id="L3880"></a><span class="ln">3880</span>    <span class="hljs-keyword">let</span> assembliesSection <span class="hljs-symbol">=</span>
<a id="L3881"></a><span class="ln">3881</span>      signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">SessionContextAssembliesOpen</span> [] [
<a id="L3882"></a><span class="ln">3882</span>        <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; cursor: pointer;&quot;</span> ] [
<a id="L3883"></a><span class="ln">3883</span>          textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Package</span>)
<a id="L3884"></a><span class="ln">3884</span>          textEnc (sprintf <span class="hljs-string">&quot;Assemblies (%d)&quot;</span> (ctx.<span class="hljs-title">Warmup</span>.<span class="hljs-title">AssembliesLoaded</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.length))
<a id="L3885"></a><span class="ln">3885</span>        ]
<a id="L3886"></a><span class="ln">3886</span>        <span class="hljs-title">Elem</span>.ul [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin: 2px 0; padding-left: 1.2em; font-size: 0.857rem;&quot;</span> ] [
<a id="L3887"></a><span class="ln">3887</span>          <span class="hljs-keyword">for</span> asm <span class="hljs-keyword">in</span> ctx.<span class="hljs-title">Warmup</span>.<span class="hljs-title">AssembliesLoaded</span> <span class="hljs-keyword">do</span>
<a id="L3888"></a><span class="ln">3888</span>            <span class="hljs-title">Elem</span>.li [] [ textEnc (<span class="hljs-title">SessionContext</span>.assemblyLine asm) ]
<a id="L3889"></a><span class="ln">3889</span>        ]
<a id="L3890"></a><span class="ln">3890</span>      ]
<a id="L3891"></a><span class="ln">3891</span>  
<a id="L3892"></a><span class="ln">3892</span>    <span class="hljs-keyword">let</span> namespacesSection <span class="hljs-symbol">=</span>
<a id="L3893"></a><span class="ln">3893</span>      <span class="hljs-keyword">let</span> opened <span class="hljs-symbol">=</span> ctx.<span class="hljs-title">Warmup</span>.<span class="hljs-title">NamespacesOpened</span>
<a id="L3894"></a><span class="ln">3894</span>      <span class="hljs-keyword">let</span> failed <span class="hljs-symbol">=</span> ctx.<span class="hljs-title">Warmup</span>.<span class="hljs-title">FailedOpens</span>
<a id="L3895"></a><span class="ln">3895</span>      signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">SessionContextNamespacesOpen</span> [] [
<a id="L3896"></a><span class="ln">3896</span>        <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; cursor: pointer;&quot;</span> ] [
<a id="L3897"></a><span class="ln">3897</span>          textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Folder</span>)
<a id="L3898"></a><span class="ln">3898</span>          textEnc (sprintf <span class="hljs-string">&quot;Namespaces (%d opened, %d failed)&quot;</span>
<a id="L3899"></a><span class="ln">3899</span>            (opened <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.length) (failed <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.length))
<a id="L3900"></a><span class="ln">3900</span>        ]
<a id="L3901"></a><span class="ln">3901</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [
<a id="L3902"></a><span class="ln">3902</span>          <span class="hljs-title">Elem</span>.ul [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin: 2px 0; padding-left: 1.2em;&quot;</span> ] [
<a id="L3903"></a><span class="ln">3903</span>            <span class="hljs-keyword">for</span> b <span class="hljs-keyword">in</span> opened <span class="hljs-keyword">do</span>
<a id="L3904"></a><span class="ln">3904</span>              <span class="hljs-title">Elem</span>.li [] [
<a id="L3905"></a><span class="ln">3905</span>                <span class="hljs-title">Elem</span>.code [] [ textEnc (<span class="hljs-title">SessionContext</span>.openLine b) ]
<a id="L3906"></a><span class="ln">3906</span>                <span class="hljs-keyword">match</span> b.<span class="hljs-title">DurationMs</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0.0</span> <span class="hljs-keyword">with</span>
<a id="L3907"></a><span class="ln">3907</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3908"></a><span class="ln">3908</span>                  <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color: var(--fg-dim); margin-left: 0.5em;&quot;</span> ] [
<a id="L3909"></a><span class="ln">3909</span>                    textEnc (sprintf <span class="hljs-string">&quot;(%.1fms)&quot;</span> b.<span class="hljs-title">DurationMs</span>)
<a id="L3910"></a><span class="ln">3910</span>                  ]
<a id="L3911"></a><span class="ln">3911</span>                <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3912"></a><span class="ln">3912</span>              ]
<a id="L3913"></a><span class="ln">3913</span>          ]
<a id="L3914"></a><span class="ln">3914</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">List</span>.isEmpty failed <span class="hljs-keyword">with</span>
<a id="L3915"></a><span class="ln">3915</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3916"></a><span class="ln">3916</span>            signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">SessionContextFailedOpensOpen</span> [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5em;&quot;</span> ] [
<a id="L3917"></a><span class="ln">3917</span>              <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color: var(--fg-red); cursor: pointer; font-weight: bold;&quot;</span> ] [
<a id="L3918"></a><span class="ln">3918</span>                textEnc (sprintf <span class="hljs-string">&quot;%s %d Failed Opens (expanded)&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Warn</span>) failed.<span class="hljs-title">Length</span>)
<a id="L3919"></a><span class="ln">3919</span>              ]
<a id="L3920"></a><span class="ln">3920</span>              <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;padding-left: 0.5em;&quot;</span> ] [
<a id="L3921"></a><span class="ln">3921</span>                <span class="hljs-keyword">for</span> f <span class="hljs-keyword">in</span> failed <span class="hljs-keyword">do</span>
<a id="L3922"></a><span class="ln">3922</span>                  <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;diag-error-block&quot;</span> ] [
<a id="L3923"></a><span class="ln">3923</span>                    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-weight: bold; color: var(--fg-red);&quot;</span> ] [
<a id="L3924"></a><span class="ln">3924</span>                      <span class="hljs-keyword">let</span> kind <span class="hljs-symbol">=</span> <span class="hljs-title">OpenableKind</span>.label f.<span class="hljs-title">Kind</span>
<a id="L3925"></a><span class="ln">3925</span>                      textEnc (sprintf <span class="hljs-string">&quot;%s %s (%s)&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Fail</span>) f.<span class="hljs-title">Name</span> kind)
<a id="L3926"></a><span class="ln">3926</span>                      <span class="hljs-keyword">match</span> f.<span class="hljs-title">RetryCount</span> <span class="hljs-symbol">&gt;</span> <span class="hljs-number">1</span> <span class="hljs-keyword">with</span>
<a id="L3927"></a><span class="ln">3927</span>                      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3928"></a><span class="ln">3928</span>                        <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color: var(--fg-dim); font-weight: normal; margin-left: 0.5em;&quot;</span> ] [
<a id="L3929"></a><span class="ln">3929</span>                          textEnc (sprintf <span class="hljs-string">&quot;(%d retries)&quot;</span> f.<span class="hljs-title">RetryCount</span>)
<a id="L3930"></a><span class="ln">3930</span>                        ]
<a id="L3931"></a><span class="ln">3931</span>                      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3932"></a><span class="ln">3932</span>                    ]
<a id="L3933"></a><span class="ln">3933</span>                    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color: var(--fg-red); margin-top: 0.2em;&quot;</span> ] [
<a id="L3934"></a><span class="ln">3934</span>                      textEnc f.<span class="hljs-title">ErrorMessage</span>
<a id="L3935"></a><span class="ln">3935</span>                    ]
<a id="L3936"></a><span class="ln">3936</span>                    <span class="hljs-keyword">match</span> <span class="hljs-title">List</span>.isEmpty f.<span class="hljs-title">Diagnostics</span> <span class="hljs-keyword">with</span>
<a id="L3937"></a><span class="ln">3937</span>                    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L3938"></a><span class="ln">3938</span>                      <span class="hljs-title">Elem</span>.ul [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin: 0.2em 0; padding-left: 1.2em; list-style: none;&quot;</span> ] [
<a id="L3939"></a><span class="ln">3939</span>                        <span class="hljs-keyword">for</span> d <span class="hljs-keyword">in</span> f.<span class="hljs-title">Diagnostics</span> <span class="hljs-keyword">do</span>
<a id="L3940"></a><span class="ln">3940</span>                          <span class="hljs-keyword">let</span> sevClass <span class="hljs-symbol">=</span>
<a id="L3941"></a><span class="ln">3941</span>                            <span class="hljs-keyword">match</span> d.<span class="hljs-title">Severity</span> <span class="hljs-keyword">with</span>
<a id="L3942"></a><span class="ln">3942</span>                            <span class="hljs-symbol">|</span> <span class="hljs-title">WarmUp</span>.<span class="hljs-title">WarmupSeverity</span>.<span class="hljs-title">Blocking</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;diag-error&quot;</span>
<a id="L3943"></a><span class="ln">3943</span>                            <span class="hljs-symbol">|</span> <span class="hljs-title">WarmUp</span>.<span class="hljs-title">WarmupSeverity</span>.<span class="hljs-title">Warning</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;diag-warning&quot;</span>
<a id="L3944"></a><span class="ln">3944</span>                            <span class="hljs-symbol">|</span> <span class="hljs-title">WarmUp</span>.<span class="hljs-title">WarmupSeverity</span>.<span class="hljs-title">Info</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;diag&quot;</span>
<a id="L3945"></a><span class="ln">3945</span>                          <span class="hljs-title">Elem</span>.li [ <span class="hljs-title">Attr</span>.class&#39; sevClass; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin: 0.15em 0;&quot;</span> ] [
<a id="L3946"></a><span class="ln">3946</span>                            <span class="hljs-title">Elem</span>.code [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;diag-code&quot;</span> ] [
<a id="L3947"></a><span class="ln">3947</span>                              textEnc (sprintf <span class="hljs-string">&quot;FS%04d&quot;</span> d.<span class="hljs-title">ErrorNumber</span>)
<a id="L3948"></a><span class="ln">3948</span>                            ]
<a id="L3949"></a><span class="ln">3949</span>                            <span class="hljs-keyword">match</span> d.<span class="hljs-title">FileName</span> <span class="hljs-keyword">with</span>
<a id="L3950"></a><span class="ln">3950</span>                            <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> fn <span class="hljs-symbol">-&gt;</span>
<a id="L3951"></a><span class="ln">3951</span>                              <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-left: 0.4em; color: var(--fg-dim);&quot;</span> ] [
<a id="L3952"></a><span class="ln">3952</span>                                textEnc (sprintf <span class="hljs-string">&quot;%s:%d:%d&quot;</span> fn d.<span class="hljs-title">StartLine</span> d.<span class="hljs-title">StartColumn</span>)
<a id="L3953"></a><span class="ln">3953</span>                              ]
<a id="L3954"></a><span class="ln">3954</span>                            <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3955"></a><span class="ln">3955</span>                            <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-left: 0.4em;&quot;</span> ] [
<a id="L3956"></a><span class="ln">3956</span>                              textEnc d.<span class="hljs-title">Message</span>
<a id="L3957"></a><span class="ln">3957</span>                            ]
<a id="L3958"></a><span class="ln">3958</span>                          ]
<a id="L3959"></a><span class="ln">3959</span>                      ]
<a id="L3960"></a><span class="ln">3960</span>                    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3961"></a><span class="ln">3961</span>                  ]
<a id="L3962"></a><span class="ln">3962</span>              ]
<a id="L3963"></a><span class="ln">3963</span>            ]
<a id="L3964"></a><span class="ln">3964</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L3965"></a><span class="ln">3965</span>        ]
<a id="L3966"></a><span class="ln">3966</span>      ]
<a id="L3967"></a><span class="ln">3967</span>  
<a id="L3968"></a><span class="ln">3968</span>    <span class="hljs-keyword">let</span> timingSection <span class="hljs-symbol">=</span>
<a id="L3969"></a><span class="ln">3969</span>      <span class="hljs-keyword">let</span> t <span class="hljs-symbol">=</span> ctx.<span class="hljs-title">Warmup</span>.<span class="hljs-title">PhaseTiming</span>
<a id="L3970"></a><span class="ln">3970</span>      signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">SessionContextTimingOpen</span> [] [
<a id="L3971"></a><span class="ln">3971</span>        <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; cursor: pointer;&quot;</span> ] [
<a id="L3972"></a><span class="ln">3972</span>          textEnc (sprintf <span class="hljs-string">&quot;%s Warmup Timing (%dms total)&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Time</span>) t.<span class="hljs-title">TotalMs</span>)
<a id="L3973"></a><span class="ln">3973</span>        ]
<a id="L3974"></a><span class="ln">3974</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; padding-left: 0.5em;&quot;</span> ] [
<a id="L3975"></a><span class="ln">3975</span>          <span class="hljs-keyword">let</span> phases <span class="hljs-symbol">=</span> [
<a id="L3976"></a><span class="ln">3976</span>            <span class="hljs-string">&quot;Scan source files&quot;</span>, t.<span class="hljs-title">ScanSourceFilesMs</span>
<a id="L3977"></a><span class="ln">3977</span>            <span class="hljs-string">&quot;Scan assemblies&quot;</span>, t.<span class="hljs-title">ScanAssembliesMs</span>
<a id="L3978"></a><span class="ln">3978</span>            <span class="hljs-string">&quot;Open namespaces&quot;</span>, t.<span class="hljs-title">OpenNamespacesMs</span>
<a id="L3979"></a><span class="ln">3979</span>          ]
<a id="L3980"></a><span class="ln">3980</span>          <span class="hljs-keyword">let</span> maxMs <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> t.<span class="hljs-title">TotalMs</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-number">0L</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-number">1L</span> <span class="hljs-symbol">|</span> v <span class="hljs-symbol">-&gt;</span> v
<a id="L3981"></a><span class="ln">3981</span>          <span class="hljs-keyword">for</span> (label, ms) <span class="hljs-keyword">in</span> phases <span class="hljs-keyword">do</span>
<a id="L3982"></a><span class="ln">3982</span>            <span class="hljs-keyword">let</span> pct <span class="hljs-symbol">=</span> float ms <span class="hljs-symbol">/</span> float maxMs <span class="hljs-symbol">*</span> <span class="hljs-number">100.0</span>
<a id="L3983"></a><span class="ln">3983</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin: 0.2em 0;&quot;</span> ] [
<a id="L3984"></a><span class="ln">3984</span>              <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;flex-row&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;gap: 0.5em;&quot;</span> ] [
<a id="L3985"></a><span class="ln">3985</span>                <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;min-width: 120px;&quot;</span> ] [ textEnc label ]
<a id="L3986"></a><span class="ln">3986</span>                <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;progress-track&quot;</span> ] [
<a id="L3987"></a><span class="ln">3987</span>                  <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;width: %.1f%%; height: 100%%; background: var(--fg-blue); border-radius: 0;&quot;</span> pct) ] []
<a id="L3988"></a><span class="ln">3988</span>                ]
<a id="L3989"></a><span class="ln">3989</span>                <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;min-width: 50px; text-align: right; color: var(--fg-dim);&quot;</span> ] [
<a id="L3990"></a><span class="ln">3990</span>                  textEnc (sprintf <span class="hljs-string">&quot;%dms&quot;</span> ms)
<a id="L3991"></a><span class="ln">3991</span>                ]
<a id="L3992"></a><span class="ln">3992</span>              ]
<a id="L3993"></a><span class="ln">3993</span>            ]
<a id="L3994"></a><span class="ln">3994</span>        ]
<a id="L3995"></a><span class="ln">3995</span>      ]
<a id="L3996"></a><span class="ln">3996</span>  
<a id="L3997"></a><span class="ln">3997</span>    <span class="hljs-keyword">let</span> filesSection <span class="hljs-symbol">=</span>
<a id="L3998"></a><span class="ln">3998</span>      signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">SessionContextFilesOpen</span> [] [
<a id="L3999"></a><span class="ln">3999</span>        <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; cursor: pointer;&quot;</span> ] [
<a id="L4000"></a><span class="ln">4000</span>          textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">File</span>)
<a id="L4001"></a><span class="ln">4001</span>          <span class="hljs-comment">// A count of the files, not a ratio: &quot;loaded&quot; here means an opened namespace&#39;s name ends the file&#39;s path, which is</span>
<a id="L4002"></a><span class="ln">4002</span>          <span class="hljs-comment">// usually nothing for a REPL session, and &quot;0/2 loaded&quot; read as a failure. The rows below still show each file&#39;s mark.</span>
<a id="L4003"></a><span class="ln">4003</span>          textEnc (sprintf <span class="hljs-string">&quot;Files (%d)&quot;</span> (ctx.<span class="hljs-title">FileStatuses</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.length))
<a id="L4004"></a><span class="ln">4004</span>        ]
<a id="L4005"></a><span class="ln">4005</span>        <span class="hljs-title">Elem</span>.ul [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin: 2px 0; padding-left: 1.2em; font-size: 0.857rem;&quot;</span> ] [
<a id="L4006"></a><span class="ln">4006</span>          <span class="hljs-keyword">for</span> f <span class="hljs-keyword">in</span> ctx.<span class="hljs-title">FileStatuses</span> <span class="hljs-keyword">do</span>
<a id="L4007"></a><span class="ln">4007</span>            <span class="hljs-keyword">let</span> color <span class="hljs-symbol">=</span>
<a id="L4008"></a><span class="ln">4008</span>              <span class="hljs-keyword">match</span> f.<span class="hljs-title">Readiness</span> <span class="hljs-keyword">with</span>
<a id="L4009"></a><span class="ln">4009</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Loaded</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-green)&quot;</span>
<a id="L4010"></a><span class="ln">4010</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">Stale</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-yellow)&quot;</span>
<a id="L4011"></a><span class="ln">4011</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">LoadFailed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-red)&quot;</span>
<a id="L4012"></a><span class="ln">4012</span>              <span class="hljs-symbol">|</span> <span class="hljs-title">NotLoaded</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;var(--fg-dim)&quot;</span>
<a id="L4013"></a><span class="ln">4013</span>            <span class="hljs-title">Elem</span>.li [ <span class="hljs-title">Attr</span>.style (sprintf <span class="hljs-string">&quot;color: %s&quot;</span> color) ] [
<a id="L4014"></a><span class="ln">4014</span>              textEnc (<span class="hljs-title">SessionContext</span>.fileLine f)
<a id="L4015"></a><span class="ln">4015</span>            ]
<a id="L4016"></a><span class="ln">4016</span>        ]
<a id="L4017"></a><span class="ln">4017</span>      ]
<a id="L4018"></a><span class="ln">4018</span>  
<a id="L4019"></a><span class="ln">4019</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">SessionContext</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;panel&quot;</span> ] [
<a id="L4020"></a><span class="ln">4020</span>      signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">SessionContextOpen</span> [] [
<a id="L4021"></a><span class="ln">4021</span>        <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor: pointer; font-weight: bold; font-size: 0.857rem;&quot;</span> ] [
<a id="L4022"></a><span class="ln">4022</span>          textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Search</span>)
<a id="L4023"></a><span class="ln">4023</span>          textEnc summaryText
<a id="L4024"></a><span class="ln">4024</span>        ]
<a id="L4025"></a><span class="ln">4025</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;padding-left: 0.5em; margin-top: 0.3em;&quot;</span> ] [
<a id="L4026"></a><span class="ln">4026</span>          timingSection
<a id="L4027"></a><span class="ln">4027</span>          assembliesSection
<a id="L4028"></a><span class="ln">4028</span>          namespacesSection
<a id="L4029"></a><span class="ln">4029</span>          filesSection
<a id="L4030"></a><span class="ln">4030</span>        ]
<a id="L4031"></a><span class="ln">4031</span>      ]
<a id="L4032"></a><span class="ln">4032</span>    ]
<a id="L4033"></a><span class="ln">4033</span>  
<a id="L4034"></a><span class="ln">4034</span>  <span class="hljs-comment">/// Render the session context panel when there is nothing to list, and say which of the reasons it is.</span>
<a id="L4035"></a><span class="ln">4035</span>  <span class="hljs-keyword">let</span> renderSessionContextEmpty (because<span class="hljs-symbol">:</span> <span class="hljs-title">EmptyBecause</span>) <span class="hljs-symbol">=</span>
<a id="L4036"></a><span class="ln">4036</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">SessionContext</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;panel&quot;</span> ] [
<a id="L4037"></a><span class="ln">4037</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; opacity: 0.6;&quot;</span> ] [
<a id="L4038"></a><span class="ln">4038</span>        textEnc (<span class="hljs-title">EmptyBecause</span>.text because)
<a id="L4039"></a><span class="ln">4039</span>      ]
<a id="L4040"></a><span class="ln">4040</span>    ]
<a id="L4041"></a><span class="ln">4041</span>  
<a id="L4042"></a><span class="ln">4042</span>  <span class="hljs-keyword">let</span> renderBindingsPanel (snapshot<span class="hljs-symbol">:</span> <span class="hljs-title">Features</span>.<span class="hljs-title">BindingExplorer</span>.<span class="hljs-title">BindingScopeSnapshot</span> option) <span class="hljs-symbol">=</span>
<a id="L4043"></a><span class="ln">4043</span>    <span class="hljs-keyword">let</span> activeCount <span class="hljs-symbol">=</span>
<a id="L4044"></a><span class="ln">4044</span>      snapshot <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">ActiveBindings</span>.<span class="hljs-title">Count</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-number">0</span>
<a id="L4045"></a><span class="ln">4045</span>    <span class="hljs-keyword">let</span> shadowedCount <span class="hljs-symbol">=</span>
<a id="L4046"></a><span class="ln">4046</span>      snapshot <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">ShadowedBindings</span>.<span class="hljs-title">Length</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Option</span>.defaultValue <span class="hljs-number">0</span>
<a id="L4047"></a><span class="ln">4047</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">BindingsPanel</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;panel&quot;</span> ] [
<a id="L4048"></a><span class="ln">4048</span>      <span class="hljs-comment">// The text panel the dock shows while a session has printed bindings but no</span>
<a id="L4049"></a><span class="ln">4049</span>      <span class="hljs-comment">// walk has come back (LiveBindingsDock.PrintedBindings).</span>
<a id="L4050"></a><span class="ln">4050</span>      signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">BindingsPanelOpen</span> [] [
<a id="L4051"></a><span class="ln">4051</span>        <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor: pointer; font-weight: bold; font-size: 0.9rem; user-select: none;&quot;</span> ] [
<a id="L4052"></a><span class="ln">4052</span>          textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Package</span>)
<a id="L4053"></a><span class="ln">4053</span>          textEnc (sprintf <span class="hljs-string">&quot;Bindings (%d)&quot;</span> activeCount)
<a id="L4054"></a><span class="ln">4054</span>        ]
<a id="L4055"></a><span class="ln">4055</span>        <span class="hljs-keyword">match</span> snapshot <span class="hljs-keyword">with</span>
<a id="L4056"></a><span class="ln">4056</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L4057"></a><span class="ln">4057</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span> ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;No bindings yet — evaluate some code&quot;</span> ]
<a id="L4058"></a><span class="ln">4058</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> scope <span class="hljs-symbol">-&gt;</span>
<a id="L4059"></a><span class="ln">4059</span>          <span class="hljs-keyword">match</span> scope.<span class="hljs-title">ActiveBindings</span>.<span class="hljs-title">Count</span> <span class="hljs-keyword">with</span>
<a id="L4060"></a><span class="ln">4060</span>          <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span>
<a id="L4061"></a><span class="ln">4061</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span> ] [ <span class="hljs-title">Text</span>.raw <span class="hljs-string">&quot;No active bindings&quot;</span> ]
<a id="L4062"></a><span class="ln">4062</span>          <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L4063"></a><span class="ln">4063</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [
<a id="L4064"></a><span class="ln">4064</span>              <span class="hljs-keyword">for</span> <span class="hljs-title">KeyValue</span>(_, b) <span class="hljs-keyword">in</span> scope.<span class="hljs-title">ActiveBindings</span> <span class="hljs-keyword">do</span>
<a id="L4065"></a><span class="ln">4065</span>                <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; align-items: baseline; gap: 0.5em; padding: 2px 0; border-bottom: 1px solid var(--border, #333);&quot;</span> ] [
<a id="L4066"></a><span class="ln">4066</span>                  <span class="hljs-title">Elem</span>.code [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color: var(--fg-cyan, #56b6c2); font-weight: bold; white-space: nowrap;&quot;</span> ] [
<a id="L4067"></a><span class="ln">4067</span>                    textEnc b.<span class="hljs-title">Name</span>
<a id="L4068"></a><span class="ln">4068</span>                  ]
<a id="L4069"></a><span class="ln">4069</span>                  <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color: var(--fg-dim, #666); font-size: 0.857rem; overflow: hidden; text-overflow: ellipsis; white-space: nowrap;&quot;</span> ] [
<a id="L4070"></a><span class="ln">4070</span>                    textEnc b.<span class="hljs-title">TypeSig</span>
<a id="L4071"></a><span class="ln">4071</span>                  ]
<a id="L4072"></a><span class="ln">4072</span>                  <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color: var(--fg-dim, #555); font-size: 0.857rem; white-space: nowrap;&quot;</span> ] [
<a id="L4073"></a><span class="ln">4073</span>                    textEnc (sprintf <span class="hljs-string">&quot;cell %d&quot;</span> b.<span class="hljs-title">CellIndex</span>)
<a id="L4074"></a><span class="ln">4074</span>                  ]
<a id="L4075"></a><span class="ln">4075</span>                  <span class="hljs-keyword">match</span> b.<span class="hljs-title">ReferencedIn</span>.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L4076"></a><span class="ln">4076</span>                  <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L4077"></a><span class="ln">4077</span>                  <span class="hljs-symbol">|</span> n <span class="hljs-symbol">-&gt;</span>
<a id="L4078"></a><span class="ln">4078</span>                    <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color: var(--fg-yellow, #e5c07b); font-size: 0.857rem; white-space: nowrap;&quot;</span> ] [
<a id="L4079"></a><span class="ln">4079</span>                      textEnc (sprintf <span class="hljs-string">&quot;→%d&quot;</span> n)
<a id="L4080"></a><span class="ln">4080</span>                    ]
<a id="L4081"></a><span class="ln">4081</span>                  <span class="hljs-keyword">match</span> b.<span class="hljs-title">Value</span> <span class="hljs-keyword">with</span>
<a id="L4082"></a><span class="ln">4082</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L4083"></a><span class="ln">4083</span>                  <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> v <span class="hljs-symbol">-&gt;</span>
<a id="L4084"></a><span class="ln">4084</span>                    <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;value-display&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color: var(--fg-green, #98c379); font-size: 0.857rem; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; max-width: 20em;&quot;</span> ] [
<a id="L4085"></a><span class="ln">4085</span>                      textEnc (sprintf <span class="hljs-string">&quot;= %s&quot;</span> v)
<a id="L4086"></a><span class="ln">4086</span>                    ]
<a id="L4087"></a><span class="ln">4087</span>                ]
<a id="L4088"></a><span class="ln">4088</span>            ]
<a id="L4089"></a><span class="ln">4089</span>            <span class="hljs-keyword">match</span> shadowedCount <span class="hljs-keyword">with</span>
<a id="L4090"></a><span class="ln">4090</span>            <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L4091"></a><span class="ln">4091</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L4092"></a><span class="ln">4092</span>              signalDetails <span class="hljs-title">Signals</span>.<span class="hljs-title">ShadowedBindingsOpen</span> [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5em;&quot;</span> ] [
<a id="L4093"></a><span class="ln">4093</span>                <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; cursor: pointer; color: var(--fg-dim, #666);&quot;</span> ] [
<a id="L4094"></a><span class="ln">4094</span>                  textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Phantom</span>)
<a id="L4095"></a><span class="ln">4095</span>                  textEnc (sprintf <span class="hljs-string">&quot;%d shadowed&quot;</span> shadowedCount)
<a id="L4096"></a><span class="ln">4096</span>                ]
<a id="L4097"></a><span class="ln">4097</span>                <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; opacity: 0.6;&quot;</span> ] [
<a id="L4098"></a><span class="ln">4098</span>                  <span class="hljs-keyword">for</span> b <span class="hljs-keyword">in</span> scope.<span class="hljs-title">ShadowedBindings</span> <span class="hljs-keyword">do</span>
<a id="L4099"></a><span class="ln">4099</span>                    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;padding: 1px 0;&quot;</span> ] [
<a id="L4100"></a><span class="ln">4100</span>                      <span class="hljs-title">Elem</span>.code [] [ textEnc b.<span class="hljs-title">Name</span> ]
<a id="L4101"></a><span class="ln">4101</span>                      <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;color: var(--fg-dim, #555); margin-left: 0.3em;&quot;</span> ] [
<a id="L4102"></a><span class="ln">4102</span>                        textEnc (sprintf <span class="hljs-string">&quot;: %s (cell %d)&quot;</span> b.<span class="hljs-title">TypeSig</span> b.<span class="hljs-title">CellIndex</span>)
<a id="L4103"></a><span class="ln">4103</span>                      ]
<a id="L4104"></a><span class="ln">4104</span>                    ]
<a id="L4105"></a><span class="ln">4105</span>                ]
<a id="L4106"></a><span class="ln">4106</span>              ]
<a id="L4107"></a><span class="ln">4107</span>      ]
<a id="L4108"></a><span class="ln">4108</span>    ]
<a id="L4109"></a><span class="ln">4109</span>  
<a id="L4110"></a><span class="ln">4110</span>  <span class="hljs-comment">/// Create the SSE stream handler that pushes Elm state to the browser.</span>
<a id="L4111"></a><span class="ln">4111</span>  
<a id="L4112"></a><span class="ln">4112</span>  <span class="hljs-comment">/// One clickable Discover result row. Selecting fills the Projects field</span>
<a id="L4113"></a><span class="ln">4113</span>  <span class="hljs-comment">/// instead of making the user read a path off the screen and retype it</span>
<a id="L4114"></a><span class="ln">4114</span>  <span class="hljs-comment">/// (roast-9 #4) — a real `&lt;button&gt;` so it is reachable and activatable</span>
<a id="L4115"></a><span class="ln">4115</span>  <span class="hljs-comment">/// (Enter/Space) from the keyboard with no extra role/tabindex plumbing.</span>
<a id="L4116"></a><span class="ln">4116</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> renderDiscoveredResultRow (glyph<span class="hljs-symbol">:</span> string) (label<span class="hljs-symbol">:</span> string) (selectPath<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L4117"></a><span class="ln">4117</span>    <span class="hljs-title">Elem</span>.button
<a id="L4118"></a><span class="ln">4118</span>      [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;discovered-project-row&quot;</span>
<a id="L4119"></a><span class="ln">4119</span>        <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;aria-label&quot;</span> (<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;Select %s — fills the Projects field&quot;</span> label))
<a id="L4120"></a><span class="ln">4120</span>        <span class="hljs-title">Sink</span>.attr <span class="hljs-string">&quot;title&quot;</span> (<span class="hljs-title">UserText</span>.ofString (sprintf <span class="hljs-string">&quot;Select %s&quot;</span> label))
<a id="L4121"></a><span class="ln">4121</span>        <span class="hljs-title">Sink</span>.onClick (<span class="hljs-title">Sink</span>.post (sprintf <span class="hljs-string">&quot;/dashboard/toggle-project?path=%s&quot;</span> (<span class="hljs-title">Uri</span>.<span class="hljs-title">EscapeDataString</span> selectPath))) ]
<a id="L4122"></a><span class="ln">4122</span>      <span class="hljs-comment">// glyph is always one of two fixed literals from the call sites below,</span>
<a id="L4123"></a><span class="ln">4123</span>      <span class="hljs-comment">// but textEnc (not Text.raw) either way — the source-escaping policy</span>
<a id="L4124"></a><span class="ln">4124</span>      <span class="hljs-comment">// test requires every Text.raw argument to itself be a literal.</span>
<a id="L4125"></a><span class="ln">4125</span>      [ textEnc glyph
<a id="L4126"></a><span class="ln">4126</span>        textEnc label ]
<a id="L4127"></a><span class="ln">4127</span>  
<a id="L4128"></a><span class="ln">4128</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> renderDiscoveredProjectsBody (discovered<span class="hljs-symbol">:</span> <span class="hljs-title">DiscoveredProjects</span>) (planText<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> [
<a id="L4129"></a><span class="ln">4129</span>    <span class="hljs-keyword">match</span> discovered.<span class="hljs-title">Solutions</span>.<span class="hljs-title">IsEmpty</span> <span class="hljs-symbol">&amp;&amp;</span> discovered.<span class="hljs-title">Projects</span>.<span class="hljs-title">IsEmpty</span> <span class="hljs-keyword">with</span>
<a id="L4130"></a><span class="ln">4130</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L4131"></a><span class="ln">4131</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-line output-error&quot;</span> ] [
<a id="L4132"></a><span class="ln">4132</span>        textEnc (sprintf <span class="hljs-string">&quot;No .sln/.fsproj found in %s&quot;</span> discovered.<span class="hljs-title">WorkingDir</span>)
<a id="L4133"></a><span class="ln">4133</span>      ]
<a id="L4134"></a><span class="ln">4134</span>    <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L4135"></a><span class="ln">4135</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-line output-result&quot;</span> ] [
<a id="L4136"></a><span class="ln">4136</span>        textEnc (sprintf <span class="hljs-string">&quot;Found in %s:&quot;</span> discovered.<span class="hljs-title">WorkingDir</span>)
<a id="L4137"></a><span class="ln">4137</span>      ]
<a id="L4138"></a><span class="ln">4138</span>      <span class="hljs-comment">// Bounded, scrollable — a big repo&#39;s scan (30+ files) must never push the</span>
<a id="L4139"></a><span class="ln">4139</span>      <span class="hljs-comment">// card wider or run the page off the bottom (roast-9 #5).</span>
<a id="L4140"></a><span class="ln">4140</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;discovered-projects-list&quot;</span> ] [
<a id="L4141"></a><span class="ln">4141</span>        <span class="hljs-keyword">match</span> discovered.<span class="hljs-title">Solutions</span>.<span class="hljs-title">IsEmpty</span> <span class="hljs-keyword">with</span>
<a id="L4142"></a><span class="ln">4142</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L4143"></a><span class="ln">4143</span>          <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> discovered.<span class="hljs-title">Solutions</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span>
<a id="L4144"></a><span class="ln">4144</span>            renderDiscoveredResultRow (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Folder</span>) (sprintf <span class="hljs-string">&quot;%s (solution)&quot;</span> s) s)
<a id="L4145"></a><span class="ln">4145</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L4146"></a><span class="ln">4146</span>        <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> discovered.<span class="hljs-title">Projects</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> p <span class="hljs-symbol">-&gt;</span>
<a id="L4147"></a><span class="ln">4147</span>          renderDiscoveredResultRow (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">File</span>) p p)
<a id="L4148"></a><span class="ln">4148</span>      ]
<a id="L4149"></a><span class="ln">4149</span>      <span class="hljs-keyword">match</span> planText.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span>
<a id="L4150"></a><span class="ln">4150</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L4151"></a><span class="ln">4151</span>      <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L4152"></a><span class="ln">4152</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 4px;&quot;</span> ] [
<a id="L4153"></a><span class="ln">4153</span>          <span class="hljs-comment">// planText is server-composed from file names and a fixed sentence</span>
<a id="L4154"></a><span class="ln">4154</span>          <span class="hljs-comment">// shape (describeSessionLoadPlan) — no external/user input reaches it</span>
<a id="L4155"></a><span class="ln">4155</span>          <span class="hljs-comment">// unescaped, but it still goes through textEnc like every other</span>
<a id="L4156"></a><span class="ln">4156</span>          <span class="hljs-comment">// output line.</span>
<a id="L4157"></a><span class="ln">4157</span>          textEnc planText
<a id="L4158"></a><span class="ln">4158</span>        ]
<a id="L4159"></a><span class="ln">4159</span>  ]
<a id="L4160"></a><span class="ln">4160</span>  
<a id="L4161"></a><span class="ln">4161</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> renderDiscoverConfigNotes (dirConfig<span class="hljs-symbol">:</span> <span class="hljs-title">DirectoryConfig</span> option) <span class="hljs-symbol">=</span>
<a id="L4162"></a><span class="ln">4162</span>    <span class="hljs-keyword">match</span> dirConfig <span class="hljs-keyword">with</span>
<a id="L4163"></a><span class="ln">4163</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> config <span class="hljs-symbol">-&gt;</span>
<a id="L4164"></a><span class="ln">4164</span>      [
<a id="L4165"></a><span class="ln">4165</span>        <span class="hljs-keyword">yield</span>
<a id="L4166"></a><span class="ln">4166</span>          <span class="hljs-keyword">match</span> config.<span class="hljs-title">Load</span> <span class="hljs-keyword">with</span>
<a id="L4167"></a><span class="ln">4167</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Solution</span> path <span class="hljs-symbol">-&gt;</span>
<a id="L4168"></a><span class="ln">4168</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-line output-info&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-bottom: 4px;&quot;</span> ] [
<a id="L4169"></a><span class="ln">4169</span>              textEnc (sprintf <span class="hljs-string">&quot;%s .SageFs/config.fsx: solution %s&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Settings</span>) path)
<a id="L4170"></a><span class="ln">4170</span>            ]
<a id="L4171"></a><span class="ln">4171</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Projects</span> paths <span class="hljs-symbol">-&gt;</span>
<a id="L4172"></a><span class="ln">4172</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-line output-info&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-bottom: 4px;&quot;</span> ] [
<a id="L4173"></a><span class="ln">4173</span>              textEnc (sprintf <span class="hljs-string">&quot;%s .SageFs/config.fsx: %s&quot;</span> (<span class="hljs-title">Glyphs</span>.text <span class="hljs-title">Glyph</span>.<span class="hljs-title">Settings</span>) (<span class="hljs-title">String</span>.<span class="hljs-title">Join</span>(<span class="hljs-string">&quot;, &quot;</span>, paths)))
<a id="L4174"></a><span class="ln">4174</span>            ]
<a id="L4175"></a><span class="ln">4175</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">NoLoad</span> <span class="hljs-symbol">-&gt;</span>
<a id="L4176"></a><span class="ln">4176</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-line meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-bottom: 4px;&quot;</span> ] [
<a id="L4177"></a><span class="ln">4177</span>              textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Settings</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.SageFs/config.fsx: no project loading (bare session)&quot;</span>)
<a id="L4178"></a><span class="ln">4178</span>            ]
<a id="L4179"></a><span class="ln">4179</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">AutoDetect</span> <span class="hljs-symbol">-&gt;</span>
<a id="L4180"></a><span class="ln">4180</span>            <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-line meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-bottom: 4px;&quot;</span> ] [
<a id="L4181"></a><span class="ln">4181</span>              textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Settings</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.SageFs/config.fsx found (auto-detect projects)&quot;</span>)
<a id="L4182"></a><span class="ln">4182</span>            ]
<a id="L4183"></a><span class="ln">4183</span>  
<a id="L4184"></a><span class="ln">4184</span>        <span class="hljs-keyword">if</span> <span class="hljs-keyword">not</span> config.<span class="hljs-title">AutoOpenNamespaces</span> <span class="hljs-keyword">then</span>
<a id="L4185"></a><span class="ln">4185</span>          <span class="hljs-keyword">yield</span> <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-line meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-bottom: 4px;&quot;</span> ] [
<a id="L4186"></a><span class="ln">4186</span>            textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Settings</span> <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.SageFs/config.fsx: warmup auto-open disabled (sessions won&#39;t auto-open namespaces/modules)&quot;</span>)
<a id="L4187"></a><span class="ln">4187</span>          ]
<a id="L4188"></a><span class="ln">4188</span>      ]
<a id="L4189"></a><span class="ln">4189</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> []
<a id="L4190"></a><span class="ln">4190</span>  
<a id="L4191"></a><span class="ln">4191</span>  <span class="hljs-comment">/// `planText` is the preview sentence `describeSessionLoadPlan` computed</span>
<a id="L4192"></a><span class="ln">4192</span>  <span class="hljs-comment">/// against a real resolution — this renderer does no IO of its own, so it</span>
<a id="L4193"></a><span class="ln">4193</span>  <span class="hljs-comment">/// can never disagree with the resolution its caller already ran (roast-9</span>
<a id="L4194"></a><span class="ln">4194</span>  <span class="hljs-comment">/// #2: two code paths computing the same thing was exactly the bug).</span>
<a id="L4195"></a><span class="ln">4195</span>  <span class="hljs-keyword">let</span> renderDiscoveredProjects (discovered<span class="hljs-symbol">:</span> <span class="hljs-title">DiscoveredProjects</span>) (planText<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L4196"></a><span class="ln">4196</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">DiscoveredProjects</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem;&quot;</span> ] (
<a id="L4197"></a><span class="ln">4197</span>      renderDiscoveredProjectsBody discovered planText
<a id="L4198"></a><span class="ln">4198</span>    )
<a id="L4199"></a><span class="ln">4199</span>  
<a id="L4200"></a><span class="ln">4200</span>  <span class="hljs-keyword">let</span> renderDiscoveredProjectsWithConfig (dirConfig<span class="hljs-symbol">:</span> <span class="hljs-title">DirectoryConfig</span> option) (discovered<span class="hljs-symbol">:</span> <span class="hljs-title">DiscoveredProjects</span>) (planText<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L4201"></a><span class="ln">4201</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">DiscoveredProjects</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem;&quot;</span> ] [
<a id="L4202"></a><span class="ln">4202</span>      <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> renderDiscoverConfigNotes dirConfig
<a id="L4203"></a><span class="ln">4203</span>      <span class="hljs-keyword">yield</span><span class="hljs-symbol">!</span> renderDiscoveredProjectsBody discovered planText
<a id="L4204"></a><span class="ln">4204</span>    ]
<a id="L4205"></a><span class="ln">4205</span>  
<a id="L4206"></a><span class="ln">4206</span>  <span class="hljs-comment">/// Push discover results for a directory via SSE. `manualProjects` is the</span>
<a id="L4207"></a><span class="ln">4207</span>  <span class="hljs-comment">/// New Session form&#39;s CURRENT Projects field value — the preview must</span>
<a id="L4208"></a><span class="ln">4208</span>  <span class="hljs-comment">/// reflect what Create will do for what the user has typed right now, not</span>
<a id="L4209"></a><span class="ln">4209</span>  <span class="hljs-comment">/// just the untouched auto-detect case (roast-9 #2).</span>
<a id="L4210"></a><span class="ln">4210</span>  <span class="hljs-keyword">let</span> pushDiscoverResults (ctx<span class="hljs-symbol">:</span> <span class="hljs-title">HttpContext</span>) (dir<span class="hljs-symbol">:</span> string) (manualProjects<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span> task {
<a id="L4211"></a><span class="ln">4211</span>    <span class="hljs-comment">// Awaited: evaluating a config starts an FSI host. It also fills the cache the synchronous load in</span>
<a id="L4212"></a><span class="ln">4212</span>    <span class="hljs-comment">// `resolveSessionProjects` below reads, so that one answers at once.</span>
<a id="L4213"></a><span class="ln">4213</span>    <span class="hljs-keyword">let</span><span class="hljs-symbol">!</span> dirConfig <span class="hljs-symbol">=</span> <span class="hljs-title">DirectoryConfig</span>.loadAsync dir
<a id="L4214"></a><span class="ln">4214</span>    <span class="hljs-keyword">let</span> discovered <span class="hljs-symbol">=</span> discoverProjects dir
<a id="L4215"></a><span class="ln">4215</span>    <span class="hljs-keyword">let</span> planText <span class="hljs-symbol">=</span> describeSessionLoadPlan discovered (resolveSessionProjects dir manualProjects)
<a id="L4216"></a><span class="ln">4216</span>    <span class="hljs-keyword">do</span><span class="hljs-symbol">!</span> ssePatchNode ctx (renderDiscoveredProjectsWithConfig dirConfig discovered planText)
<a id="L4217"></a><span class="ln">4217</span>  }
<a id="L4218"></a><span class="ln">4218</span>  
<a id="L4219"></a><span class="ln">4219</span>  <span class="hljs-comment">/// Helper: render an eval-result error fragment.</span>
<a id="L4220"></a><span class="ln">4220</span>  <span class="hljs-keyword">let</span> evalResultError (msg<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L4221"></a><span class="ln">4221</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">EvalResult</span> ] [
<a id="L4222"></a><span class="ln">4222</span>      <span class="hljs-title">Elem</span>.pre [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-line output-error&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem;&quot;</span> ] [
<a id="L4223"></a><span class="ln">4223</span>        <span class="hljs-comment">// msg is user/agent-derived (directory names, eval output); encoded</span>
<a id="L4224"></a><span class="ln">4224</span>        <span class="hljs-comment">// here exactly once — callers pass the raw string.</span>
<a id="L4225"></a><span class="ln">4225</span>        textEnc msg
<a id="L4226"></a><span class="ln">4226</span>      ]
<a id="L4227"></a><span class="ln">4227</span>    ]
<a id="L4228"></a><span class="ln">4228</span>  
<a id="L4229"></a><span class="ln">4229</span>  <span class="hljs-comment">/// Helper: render an eval-result info fragment — used for optimistic</span>
<a id="L4230"></a><span class="ln">4230</span>  <span class="hljs-comment">/// &quot;in progress&quot; feedback patched in BEFORE a slow action (reset, hard</span>
<a id="L4231"></a><span class="ln">4231</span>  <span class="hljs-comment">/// reset, session create) resolves, mirroring the teardown path&#39;s</span>
<a id="L4232"></a><span class="ln">4232</span>  <span class="hljs-comment">/// immediate &quot;◐ Stopping…&quot; card swap (roast UX-8: RESET/HARD_RESET/create</span>
<a id="L4233"></a><span class="ln">4233</span>  <span class="hljs-comment">/// showed nothing until the action itself finished).</span>
<a id="L4234"></a><span class="ln">4234</span>  <span class="hljs-keyword">let</span> evalResultInfo (msg<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L4235"></a><span class="ln">4235</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">EvalResult</span> ] [
<a id="L4236"></a><span class="ln">4236</span>      <span class="hljs-title">Elem</span>.pre [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-line output-info&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem;&quot;</span> ] [
<a id="L4237"></a><span class="ln">4237</span>        textEnc msg
<a id="L4238"></a><span class="ln">4238</span>      ]
<a id="L4239"></a><span class="ln">4239</span>    ]
<a id="L4240"></a><span class="ln">4240</span>  
<a id="L4241"></a><span class="ln">4241</span>  <span class="hljs-comment">/// What an eval&#39;s answer looks like under the Evaluate box: the result text in the slot the page keeps for it. The</span>
<a id="L4242"></a><span class="ln">4242</span>  <span class="hljs-comment">/// eval POST sends exactly this, and the browser journeys render it too, so the layout they check is the one a user gets.</span>
<a id="L4243"></a><span class="ln">4243</span>  <span class="hljs-keyword">let</span> evalResultShown (cssClass<span class="hljs-symbol">:</span> string) (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L4244"></a><span class="ln">4244</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">EvalResult</span> ] [
<a id="L4245"></a><span class="ln">4245</span>      <span class="hljs-title">Elem</span>.pre [ <span class="hljs-title">Attr</span>.class&#39; cssClass; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem; white-space: pre-wrap;&quot;</span> ] [
<a id="L4246"></a><span class="ln">4246</span>        textEnc text
<a id="L4247"></a><span class="ln">4247</span>      ]
<a id="L4248"></a><span class="ln">4248</span>    ]
<a id="L4249"></a><span class="ln">4249</span>  
<a id="L4250"></a><span class="ln">4250</span>  <span class="hljs-comment">/// Feedback for the New Session form (Working directory required, directory</span>
<a id="L4251"></a><span class="ln">4251</span>  <span class="hljs-comment">/// not found, unsafe path, no projects found, create failed) — patched into</span>
<a id="L4252"></a><span class="ln">4252</span>  <span class="hljs-comment">/// the SAME slot Discover results use, directly under the Create button in</span>
<a id="L4253"></a><span class="ln">4253</span>  <span class="hljs-comment">/// both the picker card and the sidebar panel. NOT #eval-result: that node</span>
<a id="L4254"></a><span class="ln">4254</span>  <span class="hljs-comment">/// lives inside the Evaluate accordion, closed by default, so a validation</span>
<a id="L4255"></a><span class="ln">4255</span>  <span class="hljs-comment">/// error patched there is real DOM the user never sees — a click on Create</span>
<a id="L4256"></a><span class="ln">4256</span>  <span class="hljs-comment">/// with an empty directory measured as a no-op even though the server had</span>
<a id="L4257"></a><span class="ln">4257</span>  <span class="hljs-comment">/// responded correctly (roast-9 #1).</span>
<a id="L4258"></a><span class="ln">4258</span>  <span class="hljs-keyword">let</span> sessionCreateResultError (msg<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L4259"></a><span class="ln">4259</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">DiscoveredProjects</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem;&quot;</span> ] [
<a id="L4260"></a><span class="ln">4260</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-line output-error&quot;</span> ] [ textEnc msg ]
<a id="L4261"></a><span class="ln">4261</span>    ]
<a id="L4262"></a><span class="ln">4262</span>  
<a id="L4263"></a><span class="ln">4263</span>  <span class="hljs-comment">/// Same slot as `sessionCreateResultError`, for in-progress feedback</span>
<a id="L4264"></a><span class="ln">4264</span>  <span class="hljs-comment">/// (&quot;Creating session in …&quot;).</span>
<a id="L4265"></a><span class="ln">4265</span>  <span class="hljs-keyword">let</span> sessionCreateResultInfo (msg<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L4266"></a><span class="ln">4266</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">DiscoveredProjects</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem;&quot;</span> ] [
<a id="L4267"></a><span class="ln">4267</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-line output-info&quot;</span> ] [ textEnc msg ]
<a id="L4268"></a><span class="ln">4268</span>    ]
<a id="L4269"></a><span class="ln">4269</span>  
<a id="L4270"></a><span class="ln">4270</span>  
<a id="L4271"></a><span class="ln">4271</span>  
<a id="L4272"></a><span class="ln">4272</span>  <span class="hljs-comment">// ─── Workspace hygiene ────────────────────────────────────────────────────</span>
<a id="L4273"></a><span class="ln">4273</span>  <span class="hljs-comment">//</span>
<a id="L4274"></a><span class="ln">4274</span>  <span class="hljs-comment">// What agents and orchestrators left behind on the machine, and the plan that would tidy it. Rendered from the</span>
<a id="L4275"></a><span class="ln">4275</span>  <span class="hljs-comment">// daemon&#39;s cached scan, so it adds nothing to a push. The panel is one node with a stable id: a scan or a tidy</span>
<a id="L4276"></a><span class="ln">4276</span>  <span class="hljs-comment">// patches it in place for instant feedback, and the one whole-page morph carries the same markup, so the two can</span>
<a id="L4277"></a><span class="ln">4277</span>  <span class="hljs-comment">// never disagree.</span>
<a id="L4278"></a><span class="ln">4278</span>  
<a id="L4279"></a><span class="ln">4279</span>  <span class="hljs-comment">/// The risk classes in the order a reader wants them: what can go, then what needs a look, then what was left alone.</span>
<a id="L4280"></a><span class="ln">4280</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> hygieneRiskOrder <span class="hljs-symbol">:</span> <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Risk</span> list <span class="hljs-symbol">=</span>
<a id="L4281"></a><span class="ln">4281</span>    [ <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Risk</span>.<span class="hljs-title">Safe</span>
<a id="L4282"></a><span class="ln">4282</span>      <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Risk</span>.<span class="hljs-title">UnmergedCommits</span>
<a id="L4283"></a><span class="ln">4283</span>      <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Risk</span>.<span class="hljs-title">UncommittedWork</span>
<a id="L4284"></a><span class="ln">4284</span>      <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Risk</span>.<span class="hljs-title">Unverifiable</span>
<a id="L4285"></a><span class="ln">4285</span>      <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Risk</span>.<span class="hljs-title">Busy</span> ]
<a id="L4286"></a><span class="ln">4286</span>  
<a id="L4287"></a><span class="ln">4287</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> hygieneRiskId (risk<span class="hljs-symbol">:</span> <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Risk</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L4288"></a><span class="ln">4288</span>    <span class="hljs-keyword">match</span> risk <span class="hljs-keyword">with</span>
<a id="L4289"></a><span class="ln">4289</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Risk</span>.<span class="hljs-title">Safe</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;safe&quot;</span>
<a id="L4290"></a><span class="ln">4290</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Risk</span>.<span class="hljs-title">UnmergedCommits</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;unmerged&quot;</span>
<a id="L4291"></a><span class="ln">4291</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Risk</span>.<span class="hljs-title">UncommittedWork</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;uncommitted&quot;</span>
<a id="L4292"></a><span class="ln">4292</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Risk</span>.<span class="hljs-title">Unverifiable</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;unverifiable&quot;</span>
<a id="L4293"></a><span class="ln">4293</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Risk</span>.<span class="hljs-title">Busy</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;busy&quot;</span>
<a id="L4294"></a><span class="ln">4294</span>  
<a id="L4295"></a><span class="ln">4295</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> hygieneButton (id<span class="hljs-symbol">:</span> string) (label<span class="hljs-symbol">:</span> string) (action<span class="hljs-symbol">:</span> string option) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L4296"></a><span class="ln">4296</span>    <span class="hljs-keyword">let</span> common <span class="hljs-symbol">=</span> [ <span class="hljs-title">Attr</span>.id id; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;eval-btn&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; flex: 0 1 auto;&quot;</span> ]
<a id="L4297"></a><span class="ln">4297</span>    <span class="hljs-keyword">match</span> action <span class="hljs-keyword">with</span>
<a id="L4298"></a><span class="ln">4298</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> post <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.button (common <span class="hljs-symbol">@</span> [ <span class="hljs-title">Sink</span>.onClick post ]) [ textEnc label ]
<a id="L4299"></a><span class="ln">4299</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.button (common <span class="hljs-symbol">@</span> [ <span class="hljs-title">Attr</span>.create <span class="hljs-string">&quot;disabled&quot;</span> <span class="hljs-string">&quot;disabled&quot;</span> ]) [ textEnc label ]
<a id="L4300"></a><span class="ln">4300</span>  
<a id="L4301"></a><span class="ln">4301</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> hygieneRow (step<span class="hljs-symbol">:</span> <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Step</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L4302"></a><span class="ln">4302</span>    <span class="hljs-keyword">let</span> entry <span class="hljs-symbol">=</span> <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Leftover</span>.entry step.<span class="hljs-title">Target</span>
<a id="L4303"></a><span class="ln">4303</span>    <span class="hljs-title">Elem</span>.li [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; flex-wrap: wrap; align-items: baseline; gap: 0.15rem 0.5rem; min-width: 0; overflow-wrap: anywhere;&quot;</span> ] [
<a id="L4304"></a><span class="ln">4304</span>      <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-family: var(--font-mono, monospace); font-size: 0.857rem;&quot;</span> ] [
<a id="L4305"></a><span class="ln">4305</span>        textEnc (<span class="hljs-title">WorkspaceHygieneRender</span>.label step.<span class="hljs-title">Target</span>)
<a id="L4306"></a><span class="ln">4306</span>      ]
<a id="L4307"></a><span class="ln">4307</span>      <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; white-space: nowrap;&quot;</span> ] [
<a id="L4308"></a><span class="ln">4308</span>        textEnc (sprintf <span class="hljs-string">&quot;%s &#183; %s&quot;</span> (<span class="hljs-title">WorkspaceHygieneRender</span>.formatBytes entry.<span class="hljs-title">SizeBytes</span>) (<span class="hljs-title">WorkspaceHygieneRender</span>.formatAge entry.<span class="hljs-title">Age</span>))
<a id="L4309"></a><span class="ln">4309</span>      ]
<a id="L4310"></a><span class="ln">4310</span>      <span class="hljs-title">Elem</span>.span [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem; flex: 1 1 14rem;&quot;</span> ] [ textEnc step.<span class="hljs-title">Reason</span> ]
<a id="L4311"></a><span class="ln">4311</span>      <span class="hljs-keyword">match</span> step.<span class="hljs-title">Risk</span>, step.<span class="hljs-title">Command</span> <span class="hljs-keyword">with</span>
<a id="L4312"></a><span class="ln">4312</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Risk</span>.<span class="hljs-title">Safe</span>, _
<a id="L4313"></a><span class="ln">4313</span>      <span class="hljs-symbol">|</span> _, <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L4314"></a><span class="ln">4314</span>      <span class="hljs-symbol">|</span> _, command <span class="hljs-symbol">-&gt;</span>
<a id="L4315"></a><span class="ln">4315</span>        <span class="hljs-title">Elem</span>.code [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;flex: 1 1 100%; font-size: 0.857rem; color: var(--fg-dim); overflow-wrap: anywhere;&quot;</span> ] [ textEnc command ]
<a id="L4316"></a><span class="ln">4316</span>    ]
<a id="L4317"></a><span class="ln">4317</span>  
<a id="L4318"></a><span class="ln">4318</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> hygieneGroup (risk<span class="hljs-symbol">:</span> <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Risk</span>) (steps<span class="hljs-symbol">:</span> <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Step</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L4319"></a><span class="ln">4319</span>    <span class="hljs-title">Elem</span>.details
<a id="L4320"></a><span class="ln">4320</span>      [ <span class="hljs-title">Attr</span>.id (sprintf <span class="hljs-string">&quot;hygiene-group-%s&quot;</span> (hygieneRiskId risk)); <span class="hljs-title">Ds</span>.preserveAttr <span class="hljs-string">&quot;open&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;min-width: 0;&quot;</span> ]
<a id="L4321"></a><span class="ln">4321</span>      [ <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor: pointer; font-size: 0.857rem; user-select: none;&quot;</span> ] [
<a id="L4322"></a><span class="ln">4322</span>          textEnc (sprintf <span class="hljs-string">&quot;%s (%d)&quot;</span> (<span class="hljs-title">WorkspaceHygieneRender</span>.<span class="hljs-title">Risk</span>.describe risk <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">fun</span> d <span class="hljs-symbol">-&gt;</span> d.<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, <span class="hljs-number">1</span>).<span class="hljs-title">ToUpperInvariant</span>() <span class="hljs-symbol">+</span> d.<span class="hljs-title">Substring</span> <span class="hljs-number">1</span>) (<span class="hljs-title">List</span>.length steps))
<a id="L4323"></a><span class="ln">4323</span>        ]
<a id="L4324"></a><span class="ln">4324</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; flex-direction: column; gap: 0.4rem; margin-top: 0.3rem; min-width: 0;&quot;</span> ] [
<a id="L4325"></a><span class="ln">4325</span>          <span class="hljs-keyword">for</span> kind <span class="hljs-keyword">in</span> <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Kind</span>.all <span class="hljs-keyword">do</span>
<a id="L4326"></a><span class="ln">4326</span>            <span class="hljs-keyword">let</span> ofKind <span class="hljs-symbol">=</span> steps <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Leftover</span>.kind s.<span class="hljs-title">Target</span> <span class="hljs-symbol">=</span> kind)
<a id="L4327"></a><span class="ln">4327</span>            <span class="hljs-keyword">match</span> ofKind <span class="hljs-keyword">with</span>
<a id="L4328"></a><span class="ln">4328</span>            <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> ()
<a id="L4329"></a><span class="ln">4329</span>            <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L4330"></a><span class="ln">4330</span>              <span class="hljs-keyword">let</span> sorted <span class="hljs-symbol">=</span> ofKind <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sortByDescending (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> (<span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Leftover</span>.entry s.<span class="hljs-title">Target</span>).<span class="hljs-title">SizeBytes</span>)
<a id="L4331"></a><span class="ln">4331</span>              <span class="hljs-keyword">let</span> shown <span class="hljs-symbol">=</span> sorted <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.truncate <span class="hljs-title">WorkspaceHygieneRender</span>.<span class="hljs-title">Limits</span>.itemsPerGroup
<a id="L4332"></a><span class="ln">4332</span>              <span class="hljs-keyword">let</span> total <span class="hljs-symbol">=</span> ofKind <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.sumBy (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> (<span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Leftover</span>.entry s.<span class="hljs-title">Target</span>).<span class="hljs-title">SizeBytes</span>)
<a id="L4333"></a><span class="ln">4333</span>              <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;min-width: 0;&quot;</span> ] [
<a id="L4334"></a><span class="ln">4334</span>                <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [
<a id="L4335"></a><span class="ln">4335</span>                  textEnc (sprintf <span class="hljs-string">&quot;%s &#215; %d, %s&quot;</span> (<span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">Kind</span>.describe kind) (<span class="hljs-title">List</span>.length ofKind) (<span class="hljs-title">WorkspaceHygieneRender</span>.formatBytes total))
<a id="L4336"></a><span class="ln">4336</span>                ]
<a id="L4337"></a><span class="ln">4337</span>                <span class="hljs-title">Elem</span>.ul [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin: 2px 0; padding-left: 1.1em; display: flex; flex-direction: column; gap: 0.25rem;&quot;</span> ] [
<a id="L4338"></a><span class="ln">4338</span>                  <span class="hljs-keyword">for</span> step <span class="hljs-keyword">in</span> shown <span class="hljs-symbol">-&gt;</span> hygieneRow step
<a id="L4339"></a><span class="ln">4339</span>                ]
<a id="L4340"></a><span class="ln">4340</span>                <span class="hljs-keyword">match</span> <span class="hljs-title">List</span>.length sorted <span class="hljs-symbol">-</span> <span class="hljs-title">List</span>.length shown <span class="hljs-keyword">with</span>
<a id="L4341"></a><span class="ln">4341</span>                <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L4342"></a><span class="ln">4342</span>                <span class="hljs-symbol">|</span> more <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [ textEnc (sprintf <span class="hljs-string">&quot;...and %d more&quot;</span> more) ]
<a id="L4343"></a><span class="ln">4343</span>              ]
<a id="L4344"></a><span class="ln">4344</span>        ]
<a id="L4345"></a><span class="ln">4345</span>      ]
<a id="L4346"></a><span class="ln">4346</span>  
<a id="L4347"></a><span class="ln">4347</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> hygieneTidiedBanner (summary<span class="hljs-symbol">:</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">TidySummary</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L4348"></a><span class="ln">4348</span>    <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-string">&quot;hygiene-tidied&quot;</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-line output-info&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [
<a id="L4349"></a><span class="ln">4349</span>      textEnc (
<a id="L4350"></a><span class="ln">4350</span>        sprintf <span class="hljs-string">&quot;Tidied: %d removed (%s reclaimed), %d already gone, %d skipped, %d failed.&quot;</span>
<a id="L4351"></a><span class="ln">4351</span>          summary.<span class="hljs-title">Removed</span> (<span class="hljs-title">WorkspaceHygieneRender</span>.formatBytes summary.<span class="hljs-title">ReclaimedBytes</span>) summary.<span class="hljs-title">AlreadyGone</span> summary.<span class="hljs-title">Skipped</span> summary.<span class="hljs-title">Failed</span>)
<a id="L4352"></a><span class="ln">4352</span>    ]
<a id="L4353"></a><span class="ln">4353</span>  
<a id="L4354"></a><span class="ln">4354</span>  <span class="hljs-comment">/// The hygiene panel for one view. The tidy control reflects the state: with something safe to reclaim it says how</span>
<a id="L4355"></a><span class="ln">4355</span>  <span class="hljs-comment">/// many and how much and carries the plan it will run; with nothing it says so and does nothing.</span>
<a id="L4356"></a><span class="ln">4356</span>  <span class="hljs-keyword">let</span> renderHygienePanel (view<span class="hljs-symbol">:</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">HygieneView</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L4357"></a><span class="ln">4357</span>    <span class="hljs-keyword">let</span> panel (title<span class="hljs-symbol">:</span> string) (body<span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L4358"></a><span class="ln">4358</span>      signalDetails
<a id="L4359"></a><span class="ln">4359</span>        <span class="hljs-title">Signals</span>.<span class="hljs-title">HygienePanelOpen</span>
<a id="L4360"></a><span class="ln">4360</span>        [ <span class="hljs-title">Attr</span>.id <span class="hljs-title">DomIds</span>.<span class="hljs-title">HygienePanel</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;panel hygiene-panel&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem;&quot;</span> ]
<a id="L4361"></a><span class="ln">4361</span>        [ <span class="hljs-title">Elem</span>.summary [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;cursor: pointer; font-weight: bold; font-size: 0.857rem; user-select: none; color: var(--fg-blue);&quot;</span> ] [
<a id="L4362"></a><span class="ln">4362</span>            textEnc (<span class="hljs-title">Glyphs</span>.lead <span class="hljs-title">Glyph</span>.<span class="hljs-title">Tidy</span>)
<a id="L4363"></a><span class="ln">4363</span>            textEnc title
<a id="L4364"></a><span class="ln">4364</span>          ]
<a id="L4365"></a><span class="ln">4365</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;margin-top: 0.5rem; display: flex; flex-direction: column; gap: 0.5rem; min-width: 0;&quot;</span> ] body ]
<a id="L4366"></a><span class="ln">4366</span>    <span class="hljs-keyword">let</span> meta (id<span class="hljs-symbol">:</span> string) (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlNode</span> <span class="hljs-symbol">=</span>
<a id="L4367"></a><span class="ln">4367</span>      <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id id; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;meta&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [ textEnc text ]
<a id="L4368"></a><span class="ln">4368</span>    <span class="hljs-keyword">match</span> view <span class="hljs-keyword">with</span>
<a id="L4369"></a><span class="ln">4369</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">HygieneView</span>.<span class="hljs-title">NoRepository</span> <span class="hljs-symbol">-&gt;</span>
<a id="L4370"></a><span class="ln">4370</span>      panel <span class="hljs-string">&quot;Workspace cleanup&quot;</span> [ meta <span class="hljs-string">&quot;hygiene-state&quot;</span> <span class="hljs-string">&quot;No git repository in play: open a session in one to see what agents left behind it.&quot;</span> ]
<a id="L4371"></a><span class="ln">4371</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">HygieneView</span>.<span class="hljs-title">NotScanned</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L4372"></a><span class="ln">4372</span>      panel <span class="hljs-string">&quot;Workspace cleanup&quot;</span> [
<a id="L4373"></a><span class="ln">4373</span>        meta <span class="hljs-string">&quot;hygiene-state&quot;</span> <span class="hljs-string">&quot;Not scanned yet. A scan reads git and the process table and changes nothing.&quot;</span>
<a id="L4374"></a><span class="ln">4374</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; flex-wrap: wrap; gap: 0.4rem;&quot;</span> ] [
<a id="L4375"></a><span class="ln">4375</span>          hygieneButton <span class="hljs-title">DomIds</span>.<span class="hljs-title">HygieneScan</span> <span class="hljs-string">&quot;Scan the workspace&quot;</span> (<span class="hljs-title">Some</span>(<span class="hljs-title">Ds</span>.post <span class="hljs-string">&quot;/dashboard/hygiene/scan&quot;</span>))
<a id="L4376"></a><span class="ln">4376</span>        ]
<a id="L4377"></a><span class="ln">4377</span>      ]
<a id="L4378"></a><span class="ln">4378</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">HygieneView</span>.<span class="hljs-title">Scanning</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L4379"></a><span class="ln">4379</span>      panel <span class="hljs-string">&quot;Workspace hygiene: scanning&quot;</span> [
<a id="L4380"></a><span class="ln">4380</span>        meta <span class="hljs-string">&quot;hygiene-state&quot;</span> <span class="hljs-string">&quot;Scanning: reading git, the gate dir, the host cache and the process table. Nothing is changed.&quot;</span>
<a id="L4381"></a><span class="ln">4381</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; flex-wrap: wrap; gap: 0.4rem;&quot;</span> ] [
<a id="L4382"></a><span class="ln">4382</span>          hygieneButton <span class="hljs-title">DomIds</span>.<span class="hljs-title">HygieneScan</span> <span class="hljs-string">&quot;Scanning...&quot;</span> <span class="hljs-title">None</span>
<a id="L4383"></a><span class="ln">4383</span>        ]
<a id="L4384"></a><span class="ln">4384</span>      ]
<a id="L4385"></a><span class="ln">4385</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">HygieneView</span>.<span class="hljs-title">Tidying</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L4386"></a><span class="ln">4386</span>      panel <span class="hljs-string">&quot;Workspace hygiene: tidying&quot;</span> [
<a id="L4387"></a><span class="ln">4387</span>        meta <span class="hljs-string">&quot;hygiene-state&quot;</span> <span class="hljs-string">&quot;Tidying: removing the safe items. Each one is looked at again first, and anything that became busy is skipped.&quot;</span>
<a id="L4388"></a><span class="ln">4388</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; flex-wrap: wrap; gap: 0.4rem;&quot;</span> ] [
<a id="L4389"></a><span class="ln">4389</span>          hygieneButton <span class="hljs-title">DomIds</span>.<span class="hljs-title">HygieneTidy</span> <span class="hljs-string">&quot;Tidying...&quot;</span> <span class="hljs-title">None</span>
<a id="L4390"></a><span class="ln">4390</span>        ]
<a id="L4391"></a><span class="ln">4391</span>      ]
<a id="L4392"></a><span class="ln">4392</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">HygieneView</span>.<span class="hljs-title">ScanFailed</span>(_, reason) <span class="hljs-symbol">-&gt;</span>
<a id="L4393"></a><span class="ln">4393</span>      panel <span class="hljs-string">&quot;Workspace hygiene: scan failed&quot;</span> [
<a id="L4394"></a><span class="ln">4394</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-string">&quot;hygiene-state&quot;</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-line output-error&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [
<a id="L4395"></a><span class="ln">4395</span>          textEnc (sprintf <span class="hljs-string">&quot;The scan failed: %s&quot;</span> reason)
<a id="L4396"></a><span class="ln">4396</span>        ]
<a id="L4397"></a><span class="ln">4397</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; flex-wrap: wrap; gap: 0.4rem;&quot;</span> ] [
<a id="L4398"></a><span class="ln">4398</span>          hygieneButton <span class="hljs-title">DomIds</span>.<span class="hljs-title">HygieneScan</span> <span class="hljs-string">&quot;Scan again&quot;</span> (<span class="hljs-title">Some</span>(<span class="hljs-title">Ds</span>.post <span class="hljs-string">&quot;/dashboard/hygiene/scan&quot;</span>))
<a id="L4399"></a><span class="ln">4399</span>        ]
<a id="L4400"></a><span class="ln">4400</span>      ]
<a id="L4401"></a><span class="ln">4401</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">HygieneView</span>.<span class="hljs-title">Scanned</span>(snapshot, tidied) <span class="hljs-symbol">-&gt;</span>
<a id="L4402"></a><span class="ln">4402</span>      <span class="hljs-keyword">let</span> summary <span class="hljs-symbol">=</span> snapshot.<span class="hljs-title">Summary</span>
<a id="L4403"></a><span class="ln">4403</span>      <span class="hljs-keyword">let</span> (<span class="hljs-title">WorkspaceHygiene</span>.<span class="hljs-title">PlanId</span> planId) <span class="hljs-symbol">=</span> snapshot.<span class="hljs-title">Plan</span>.<span class="hljs-title">Id</span>
<a id="L4404"></a><span class="ln">4404</span>      <span class="hljs-keyword">let</span> title <span class="hljs-symbol">=</span>
<a id="L4405"></a><span class="ln">4405</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">List</span>.length snapshot.<span class="hljs-title">Leftovers</span> <span class="hljs-keyword">with</span>
<a id="L4406"></a><span class="ln">4406</span>        <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;Workspace hygiene: tidy&quot;</span>
<a id="L4407"></a><span class="ln">4407</span>        <span class="hljs-symbol">|</span> n <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;Workspace hygiene: %d leftover%s&quot;</span> n (<span class="hljs-keyword">match</span> n <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;s&quot;</span>)
<a id="L4408"></a><span class="ln">4408</span>      <span class="hljs-keyword">let</span> tidyControl <span class="hljs-symbol">=</span>
<a id="L4409"></a><span class="ln">4409</span>        <span class="hljs-keyword">match</span> summary.<span class="hljs-title">SafeCount</span> <span class="hljs-keyword">with</span>
<a id="L4410"></a><span class="ln">4410</span>        <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> hygieneButton <span class="hljs-title">DomIds</span>.<span class="hljs-title">HygieneTidy</span> <span class="hljs-string">&quot;Nothing to tidy&quot;</span> <span class="hljs-title">None</span>
<a id="L4411"></a><span class="ln">4411</span>        <span class="hljs-symbol">|</span> n <span class="hljs-symbol">-&gt;</span>
<a id="L4412"></a><span class="ln">4412</span>          hygieneButton
<a id="L4413"></a><span class="ln">4413</span>            <span class="hljs-title">DomIds</span>.<span class="hljs-title">HygieneTidy</span>
<a id="L4414"></a><span class="ln">4414</span>            (sprintf <span class="hljs-string">&quot;Tidy %d safe item%s (%s)&quot;</span> n (<span class="hljs-keyword">match</span> n <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;s&quot;</span>) (<span class="hljs-title">WorkspaceHygieneRender</span>.formatBytes summary.<span class="hljs-title">SafeBytes</span>))
<a id="L4415"></a><span class="ln">4415</span>            (<span class="hljs-title">Some</span>(<span class="hljs-title">Sink</span>.post (sprintf <span class="hljs-string">&quot;/dashboard/hygiene/tidy/%s&quot;</span> planId)))
<a id="L4416"></a><span class="ln">4416</span>      panel title [
<a id="L4417"></a><span class="ln">4417</span>        <span class="hljs-comment">// Work that exists nowhere else leads the card, in the words the `workspace:` line and `sagefs hygiene` use.</span>
<a id="L4418"></a><span class="ln">4418</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">WorkspaceHygieneRender</span>.heldLine summary <span class="hljs-keyword">with</span>
<a id="L4419"></a><span class="ln">4419</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> held <span class="hljs-symbol">-&gt;</span>
<a id="L4420"></a><span class="ln">4420</span>          <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.id <span class="hljs-string">&quot;hygiene-held&quot;</span>; <span class="hljs-title">Attr</span>.class&#39; <span class="hljs-string">&quot;output-line output-info&quot;</span>; <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;font-size: 0.857rem;&quot;</span> ] [
<a id="L4421"></a><span class="ln">4421</span>            textEnc (sprintf <span class="hljs-string">&quot;%s. `sagefs hygiene --rescue &lt;name&gt;` puts a worktree&#39;s work on a branch.&quot;</span> (held.<span class="hljs-title">Substring</span>(<span class="hljs-number">0</span>, <span class="hljs-number">1</span>).<span class="hljs-title">ToUpperInvariant</span>() <span class="hljs-symbol">+</span> held.<span class="hljs-title">Substring</span> <span class="hljs-number">1</span>))
<a id="L4422"></a><span class="ln">4422</span>          ]
<a id="L4423"></a><span class="ln">4423</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L4424"></a><span class="ln">4424</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">SalvageRefs</span>.describe <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span> snapshot.<span class="hljs-title">Salvage</span> <span class="hljs-keyword">with</span>
<a id="L4425"></a><span class="ln">4425</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> salvageLine <span class="hljs-symbol">-&gt;</span> meta <span class="hljs-string">&quot;hygiene-salvage&quot;</span> salvageLine
<a id="L4426"></a><span class="ln">4426</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L4427"></a><span class="ln">4427</span>        meta
<a id="L4428"></a><span class="ln">4428</span>          <span class="hljs-string">&quot;hygiene-state&quot;</span>
<a id="L4429"></a><span class="ln">4429</span>          (sprintf <span class="hljs-string">&quot;Dry run: %d safe to reclaim (%s), %d need a look (%s). Scanned %s.&quot;</span>
<a id="L4430"></a><span class="ln">4430</span>            summary.<span class="hljs-title">SafeCount</span> (<span class="hljs-title">WorkspaceHygieneRender</span>.formatBytes summary.<span class="hljs-title">SafeBytes</span>)
<a id="L4431"></a><span class="ln">4431</span>            summary.<span class="hljs-title">ReviewCount</span> (<span class="hljs-title">WorkspaceHygieneRender</span>.formatBytes summary.<span class="hljs-title">ReviewBytes</span>)
<a id="L4432"></a><span class="ln">4432</span>            (snapshot.<span class="hljs-title">TakenAt</span>.<span class="hljs-title">ToLocalTime</span>().<span class="hljs-title">ToString</span> <span class="hljs-string">&quot;HH:mm:ss&quot;</span>))
<a id="L4433"></a><span class="ln">4433</span>        <span class="hljs-keyword">match</span> tidied <span class="hljs-keyword">with</span>
<a id="L4434"></a><span class="ln">4434</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">TidiedBefore</span>.<span class="hljs-title">Tidied</span> summary <span class="hljs-symbol">-&gt;</span> hygieneTidiedBanner summary
<a id="L4435"></a><span class="ln">4435</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">HygieneService</span>.<span class="hljs-title">TidiedBefore</span>.<span class="hljs-title">NothingTidiedYet</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L4436"></a><span class="ln">4436</span>        <span class="hljs-title">Elem</span>.div [ <span class="hljs-title">Attr</span>.style <span class="hljs-string">&quot;display: flex; flex-wrap: wrap; gap: 0.4rem;&quot;</span> ] [
<a id="L4437"></a><span class="ln">4437</span>          tidyControl
<a id="L4438"></a><span class="ln">4438</span>          hygieneButton <span class="hljs-title">DomIds</span>.<span class="hljs-title">HygieneScan</span> <span class="hljs-string">&quot;Rescan&quot;</span> (<span class="hljs-title">Some</span>(<span class="hljs-title">Ds</span>.post <span class="hljs-string">&quot;/dashboard/hygiene/scan&quot;</span>))
<a id="L4439"></a><span class="ln">4439</span>        ]
<a id="L4440"></a><span class="ln">4440</span>        <span class="hljs-keyword">for</span> risk <span class="hljs-keyword">in</span> hygieneRiskOrder <span class="hljs-keyword">do</span>
<a id="L4441"></a><span class="ln">4441</span>          <span class="hljs-keyword">match</span> snapshot.<span class="hljs-title">Plan</span>.<span class="hljs-title">Steps</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.filter (<span class="hljs-keyword">fun</span> s <span class="hljs-symbol">-&gt;</span> s.<span class="hljs-title">Risk</span> <span class="hljs-symbol">=</span> risk) <span class="hljs-keyword">with</span>
<a id="L4442"></a><span class="ln">4442</span>          <span class="hljs-symbol">|</span> [] <span class="hljs-symbol">-&gt;</span> ()
<a id="L4443"></a><span class="ln">4443</span>          <span class="hljs-symbol">|</span> steps <span class="hljs-symbol">-&gt;</span> hygieneGroup risk steps
<a id="L4444"></a><span class="ln">4444</span>      ]
<a id="L4445"></a><span class="ln">4445</span>  
</pre></body></html>