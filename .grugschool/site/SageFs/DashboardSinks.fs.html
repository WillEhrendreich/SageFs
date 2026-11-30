<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/DashboardSinks.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/DashboardSinks.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// The one place a dashboard renderer puts a computed value into an attribute or a Datastar expression.</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">///</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// Falco.Markup writes an attribute value as it is given, inside double quotes, and Falco.Datastar writes a string signal</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// as `&#39;value&#39;` and an expression as it is given. Nothing is escaped, so a `&quot;` in an agent name ends the attribute and a `&#39;`</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// in a saved setting ends the signal&#39;s string, and the page&#39;s origin may POST `/dashboard/eval`: script that gets into the</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// page runs F# as the user. Every sink here encodes for the place it writes, and `DashboardSinkSourceTests` fails when a</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// renderer calls `Attr.create`, `Ds.signal`, `Ds.onEvent`, `Ds.onClick` or `Ds.show` with anything but literals.</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">///</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// The rules:</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">///   - an attribute value is HTML-attribute-encoded (`Sink.attr`);</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">///   - a string signal&#39;s value is JS-string-encoded, then attribute-encoded (`Sink.signal`);</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">///   - text that goes inside an expression is a JS string literal (`Sink.jsArg`), never spliced between quotes by hand;</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">///   - an expression is attribute-encoded as a whole (`Sink.onEvent`, `Sink.onClick`, `Sink.show`, `Sink.classWhen`,</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">///     `Sink.attrExpr`), which the browser undoes before Datastar reads it, so a constant expression is unchanged. Script</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">///     gets `Encode.attrValue` (`&amp;` and `&quot;` only), which keeps an expression readable in the page source.</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DashboardSinks</span>
<a id="L17"></a><span class="ln">  17</span>  
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Falco</span>.<span class="hljs-title">Markup</span>
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Falco</span>.<span class="hljs-title">Datastar</span>
<a id="L21"></a><span class="ln">  21</span>  
<a id="L22"></a><span class="ln">  22</span>  <span class="hljs-comment">/// Text that came from outside the page&#39;s own code: a session name, a path, an agent name, a saved setting, a search.</span>
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// The sinks take it in this type, so a raw string has to be named as text before it reaches one.</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">UserText</span> <span class="hljs-symbol">=</span> <span class="hljs-keyword">private</span> <span class="hljs-title">UserText</span> <span class="hljs-keyword">of</span> string
<a id="L25"></a><span class="ln">  25</span>  
<a id="L26"></a><span class="ln">  26</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">UserText</span> <span class="hljs-symbol">=</span>
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-comment">/// The text, with a null read as empty.</span>
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-keyword">let</span> ofString (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">UserText</span> <span class="hljs-symbol">=</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-keyword">match</span> isNull text <span class="hljs-keyword">with</span>
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UserText</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">UserText</span> text
<a id="L32"></a><span class="ln">  32</span>  
<a id="L33"></a><span class="ln">  33</span>    <span class="hljs-keyword">let</span> value (<span class="hljs-title">UserText</span> text) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> text
<a id="L34"></a><span class="ln">  34</span>  
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-comment">/// The two encodings. Pure, and tested in `DashboardSinkTests`.</span>
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Encode</span> <span class="hljs-symbol">=</span>
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-comment">/// Text for an HTML attribute value or a text node: the five characters HTML gives meaning to become entities.</span>
<a id="L38"></a><span class="ln">  38</span>    <span class="hljs-keyword">let</span> html (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L39"></a><span class="ln">  39</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrEmpty</span> text <span class="hljs-symbol">||</span> text.<span class="hljs-title">IndexOfAny</span>([<span class="hljs-symbol">|</span> &#39;<span class="hljs-symbol">&amp;</span>&#39;; &#39;<span class="hljs-symbol">&lt;</span>&#39;; &#39;<span class="hljs-symbol">&gt;</span>&#39;; &#39;<span class="hljs-string">&quot;&#39;; &#39;\&#39;&#39; |]) &lt; 0 with</span>
<a id="L40"></a><span class="ln">  40</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> (<span class="hljs-keyword">match</span> isNull text <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> text)
<a id="L41"></a><span class="ln">  41</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L42"></a><span class="ln">  42</span>        <span class="hljs-keyword">let</span> sb <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">StringBuilder</span>(text.<span class="hljs-title">Length</span> <span class="hljs-symbol">+</span> <span class="hljs-number">16</span>)
<a id="L43"></a><span class="ln">  43</span>        <span class="hljs-keyword">for</span> c <span class="hljs-keyword">in</span> text <span class="hljs-keyword">do</span>
<a id="L44"></a><span class="ln">  44</span>          <span class="hljs-keyword">match</span> c <span class="hljs-keyword">with</span>
<a id="L45"></a><span class="ln">  45</span>          <span class="hljs-symbol">|</span> &#39;<span class="hljs-symbol">&amp;</span>&#39; <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(<span class="hljs-string">&quot;&amp;amp;&quot;</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L46"></a><span class="ln">  46</span>          <span class="hljs-symbol">|</span> &#39;<span class="hljs-symbol">&lt;</span>&#39; <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(<span class="hljs-string">&quot;&amp;lt;&quot;</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L47"></a><span class="ln">  47</span>          <span class="hljs-symbol">|</span> &#39;<span class="hljs-symbol">&gt;</span>&#39; <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(<span class="hljs-string">&quot;&amp;gt;&quot;</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L48"></a><span class="ln">  48</span>          <span class="hljs-symbol">|</span> &#39;<span class="hljs-string">&quot;&#39; -&gt; sb.Append(&quot;</span><span class="hljs-symbol">&amp;</span>quot;<span class="hljs-string">&quot;) |&gt; ignore</span>
<a id="L49"></a><span class="ln">  49</span>          <span class="hljs-symbol">|</span> &#39;\&#39;&#39; <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(<span class="hljs-string">&quot;&amp;#39;&quot;</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L50"></a><span class="ln">  50</span>          <span class="hljs-symbol">|</span> c <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(c) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L51"></a><span class="ln">  51</span>        sb.<span class="hljs-title">ToString</span>()
<a id="L52"></a><span class="ln">  52</span>  
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-comment">/// Text for a double-quoted attribute value with nothing changed that need not be: inside double quotes only `&quot;` ends the</span>
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-comment">/// value, and only an `&amp;` followed by a letter, a digit or `#` can start a character reference. Those become `&amp;quot;`</span>
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-comment">/// and `&amp;amp;`, and a `&lt;` that opens a tag&#39;s shape becomes `&amp;lt;`; `&amp;&amp;`, `&lt;=` and `&#39;` stay as written. Used for script,</span>
<a id="L56"></a><span class="ln">  56</span>    <span class="hljs-comment">/// so an expression reads in the page source as written.</span>
<a id="L57"></a><span class="ln">  57</span>    <span class="hljs-keyword">let</span> attrValue (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-keyword">match</span> isNull text <span class="hljs-keyword">with</span>
<a id="L59"></a><span class="ln">  59</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L60"></a><span class="ln">  60</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L61"></a><span class="ln">  61</span>        <span class="hljs-keyword">match</span> text.<span class="hljs-title">IndexOfAny</span>([<span class="hljs-symbol">|</span> &#39;<span class="hljs-symbol">&amp;</span>&#39;; &#39;<span class="hljs-string">&quot;&#39;; &#39;&lt;&#39; |]) &lt; 0 with</span>
<a id="L62"></a><span class="ln">  62</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> text
<a id="L63"></a><span class="ln">  63</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L64"></a><span class="ln">  64</span>          <span class="hljs-keyword">let</span> next (i<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span> <span class="hljs-keyword">match</span> i <span class="hljs-symbol">+</span> <span class="hljs-number">1</span> <span class="hljs-symbol">&lt;</span> text.<span class="hljs-title">Length</span> <span class="hljs-keyword">with</span> <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> text.[i <span class="hljs-symbol">+</span> <span class="hljs-number">1</span>] <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> &#39; &#39;
<a id="L65"></a><span class="ln">  65</span>          <span class="hljs-keyword">let</span> sb <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">StringBuilder</span>(text.<span class="hljs-title">Length</span> <span class="hljs-symbol">+</span> <span class="hljs-number">16</span>)
<a id="L66"></a><span class="ln">  66</span>          <span class="hljs-keyword">for</span> i <span class="hljs-keyword">in</span> <span class="hljs-number">0</span> .. text.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-number">1</span> <span class="hljs-keyword">do</span>
<a id="L67"></a><span class="ln">  67</span>            <span class="hljs-keyword">match</span> text.[i] <span class="hljs-keyword">with</span>
<a id="L68"></a><span class="ln">  68</span>            <span class="hljs-symbol">|</span> &#39;<span class="hljs-string">&quot;&#39; -&gt; sb.Append(&quot;</span><span class="hljs-symbol">&amp;</span>quot;<span class="hljs-string">&quot;) |&gt; ignore</span>
<a id="L69"></a><span class="ln">  69</span>            <span class="hljs-symbol">|</span> &#39;<span class="hljs-symbol">&amp;</span>&#39; <span class="hljs-keyword">when</span> <span class="hljs-title">Char</span>.<span class="hljs-title">IsLetterOrDigit</span>(next i) <span class="hljs-symbol">||</span> next i <span class="hljs-symbol">=</span> &#39;#&#39; <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(<span class="hljs-string">&quot;&amp;amp;&quot;</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L70"></a><span class="ln">  70</span>            <span class="hljs-comment">// Harmless inside the quotes, but a page reader should never see a tag&#39;s shape in an attribute either.</span>
<a id="L71"></a><span class="ln">  71</span>            <span class="hljs-symbol">|</span> &#39;<span class="hljs-symbol">&lt;</span>&#39; <span class="hljs-keyword">when</span> <span class="hljs-title">Char</span>.<span class="hljs-title">IsLetter</span>(next i) <span class="hljs-symbol">||</span> next i <span class="hljs-symbol">=</span> &#39;<span class="hljs-symbol">/</span>&#39; <span class="hljs-symbol">||</span> next i <span class="hljs-symbol">=</span> &#39;<span class="hljs-symbol">!</span>&#39; <span class="hljs-symbol">||</span> next i <span class="hljs-symbol">=</span> &#39;<span class="hljs-symbol">?</span>&#39; <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(<span class="hljs-string">&quot;&amp;lt;&quot;</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L72"></a><span class="ln">  72</span>            <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(other) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L73"></a><span class="ln">  73</span>          sb.<span class="hljs-title">ToString</span>()
<a id="L74"></a><span class="ln">  74</span>  
<a id="L75"></a><span class="ln">  75</span>    <span class="hljs-comment">/// The inside of a single-quoted JS string literal holding `text`. A backslash, the single quote and the line ends JS</span>
<a id="L76"></a><span class="ln">  76</span>    <span class="hljs-comment">/// knows (including U+2028 and U+2029) are escaped, so the literal is one line, ends where it should, and holds exactly</span>
<a id="L77"></a><span class="ln">  77</span>    <span class="hljs-comment">/// the text. It is for an attribute, which the sink encodes; a literal inside a `&lt;script&gt;` element would also need `&lt;`.</span>
<a id="L78"></a><span class="ln">  78</span>    <span class="hljs-keyword">let</span> jsInner (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L79"></a><span class="ln">  79</span>      <span class="hljs-keyword">match</span> isNull text <span class="hljs-keyword">with</span>
<a id="L80"></a><span class="ln">  80</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L81"></a><span class="ln">  81</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L82"></a><span class="ln">  82</span>        <span class="hljs-keyword">let</span> sb <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Text</span>.<span class="hljs-title">StringBuilder</span>(text.<span class="hljs-title">Length</span> <span class="hljs-symbol">+</span> <span class="hljs-number">8</span>)
<a id="L83"></a><span class="ln">  83</span>        <span class="hljs-keyword">for</span> c <span class="hljs-keyword">in</span> text <span class="hljs-keyword">do</span>
<a id="L84"></a><span class="ln">  84</span>          <span class="hljs-keyword">match</span> c <span class="hljs-keyword">with</span>
<a id="L85"></a><span class="ln">  85</span>          <span class="hljs-symbol">|</span> &#39;\\&#39; <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(<span class="hljs-string">&quot;\\\\&quot;</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L86"></a><span class="ln">  86</span>          <span class="hljs-symbol">|</span> &#39;\&#39;&#39; <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(<span class="hljs-string">&quot;\\&#39;&quot;</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L87"></a><span class="ln">  87</span>          <span class="hljs-symbol">|</span> &#39;\n&#39; <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(<span class="hljs-string">&quot;\\n&quot;</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L88"></a><span class="ln">  88</span>          <span class="hljs-symbol">|</span> &#39;\r&#39; <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(<span class="hljs-string">&quot;\\r&quot;</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L89"></a><span class="ln">  89</span>          <span class="hljs-symbol">|</span> &#39;\t&#39; <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(<span class="hljs-string">&quot;\\t&quot;</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L90"></a><span class="ln">  90</span>          <span class="hljs-symbol">|</span> &#39; &#39; <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(<span class="hljs-string">&quot;\\u2028&quot;</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L91"></a><span class="ln">  91</span>          <span class="hljs-symbol">|</span> &#39; &#39; <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(<span class="hljs-string">&quot;\\u2029&quot;</span>) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L92"></a><span class="ln">  92</span>          <span class="hljs-symbol">|</span> c <span class="hljs-symbol">-&gt;</span> sb.<span class="hljs-title">Append</span>(c) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L93"></a><span class="ln">  93</span>        sb.<span class="hljs-title">ToString</span>()
<a id="L94"></a><span class="ln">  94</span>  
<a id="L95"></a><span class="ln">  95</span>    <span class="hljs-comment">/// A single-quoted JS string literal holding `text`.</span>
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-keyword">let</span> jsString (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;&#39;&quot;</span> <span class="hljs-symbol">+</span> jsInner text <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;&#39;&quot;</span>
<a id="L97"></a><span class="ln">  97</span>  
<a id="L98"></a><span class="ln">  98</span>  <span class="hljs-comment">/// A browser event a dashboard element listens for. `InputDebounced` carries Datastar&#39;s debounce window, such as &quot;300ms&quot;.</span>
<a id="L99"></a><span class="ln">  99</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DomEvent</span> <span class="hljs-symbol">=</span>
<a id="L100"></a><span class="ln"> 100</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Click</span>
<a id="L101"></a><span class="ln"> 101</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">DoubleClick</span>
<a id="L102"></a><span class="ln"> 102</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Change</span>
<a id="L103"></a><span class="ln"> 103</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Input</span>
<a id="L104"></a><span class="ln"> 104</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">KeyDown</span>
<a id="L105"></a><span class="ln"> 105</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Scroll</span>
<a id="L106"></a><span class="ln"> 106</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Close</span>
<a id="L107"></a><span class="ln"> 107</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">PointerMove</span>
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">PointerUp</span>
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">InputDebounced</span> <span class="hljs-keyword">of</span> window<span class="hljs-symbol">:</span> string
<a id="L110"></a><span class="ln"> 110</span>  
<a id="L111"></a><span class="ln"> 111</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DomEvent</span> <span class="hljs-symbol">=</span>
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-comment">/// The event name Datastar reads after `data-on:`.</span>
<a id="L113"></a><span class="ln"> 113</span>    <span class="hljs-keyword">let</span> name (event<span class="hljs-symbol">:</span> <span class="hljs-title">DomEvent</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L114"></a><span class="ln"> 114</span>      <span class="hljs-keyword">match</span> event <span class="hljs-keyword">with</span>
<a id="L115"></a><span class="ln"> 115</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Click</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;click&quot;</span>
<a id="L116"></a><span class="ln"> 116</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DoubleClick</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;dblclick&quot;</span>
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Change</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;change&quot;</span>
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Input</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;input&quot;</span>
<a id="L119"></a><span class="ln"> 119</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">KeyDown</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;keydown&quot;</span>
<a id="L120"></a><span class="ln"> 120</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Scroll</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;scroll&quot;</span>
<a id="L121"></a><span class="ln"> 121</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Close</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;close&quot;</span>
<a id="L122"></a><span class="ln"> 122</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PointerMove</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;pointermove&quot;</span>
<a id="L123"></a><span class="ln"> 123</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PointerUp</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;pointerup&quot;</span>
<a id="L124"></a><span class="ln"> 124</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">InputDebounced</span> window <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;input.debounce_&quot;</span> <span class="hljs-symbol">+</span> window
<a id="L125"></a><span class="ln"> 125</span>  
<a id="L126"></a><span class="ln"> 126</span>  <span class="hljs-comment">/// A CSS class name, as `Sink.classWhen` toggles it.</span>
<a id="L127"></a><span class="ln"> 127</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">CssClass</span> <span class="hljs-symbol">=</span> <span class="hljs-title">CssClass</span> <span class="hljs-keyword">of</span> string
<a id="L128"></a><span class="ln"> 128</span>  
<a id="L129"></a><span class="ln"> 129</span>  <span class="hljs-comment">/// An HTML attribute name, as `Sink.attrExpr` binds it.</span>
<a id="L130"></a><span class="ln"> 130</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">AttrName</span> <span class="hljs-symbol">=</span> <span class="hljs-title">AttrName</span> <span class="hljs-keyword">of</span> string
<a id="L131"></a><span class="ln"> 131</span>  
<a id="L132"></a><span class="ln"> 132</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">Sink</span> <span class="hljs-symbol">=</span>
<a id="L133"></a><span class="ln"> 133</span>    <span class="hljs-comment">/// An attribute whose value is outside text.</span>
<a id="L134"></a><span class="ln"> 134</span>    <span class="hljs-keyword">let</span> attr (name<span class="hljs-symbol">:</span> string) (value<span class="hljs-symbol">:</span> <span class="hljs-title">UserText</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlAttribute</span> <span class="hljs-symbol">=</span>
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-title">Attr</span>.create name (<span class="hljs-title">Encode</span>.html (<span class="hljs-title">UserText</span>.value value))
<a id="L136"></a><span class="ln"> 136</span>  
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-comment">/// A string signal whose first value is outside text.</span>
<a id="L138"></a><span class="ln"> 138</span>    <span class="hljs-keyword">let</span> signal (name<span class="hljs-symbol">:</span> string) (value<span class="hljs-symbol">:</span> <span class="hljs-title">UserText</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlAttribute</span> <span class="hljs-symbol">=</span>
<a id="L139"></a><span class="ln"> 139</span>      <span class="hljs-title">Ds</span>.signal (name, <span class="hljs-title">Encode</span>.attrValue (<span class="hljs-title">Encode</span>.jsInner (<span class="hljs-title">UserText</span>.value value)))
<a id="L140"></a><span class="ln"> 140</span>  
<a id="L141"></a><span class="ln"> 141</span>    <span class="hljs-comment">/// A number signal. A number cannot leave its place.</span>
<a id="L142"></a><span class="ln"> 142</span>    <span class="hljs-keyword">let</span> signalNumber (name<span class="hljs-symbol">:</span> string) (value<span class="hljs-symbol">:</span> int64) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlAttribute</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Ds</span>.signal (name, value)
<a id="L143"></a><span class="ln"> 143</span>  
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-comment">/// A true/false signal.</span>
<a id="L145"></a><span class="ln"> 145</span>    <span class="hljs-keyword">let</span> signalFlag (name<span class="hljs-symbol">:</span> string) (value<span class="hljs-symbol">:</span> bool) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlAttribute</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Ds</span>.signal (name, value)
<a id="L146"></a><span class="ln"> 146</span>  
<a id="L147"></a><span class="ln"> 147</span>    <span class="hljs-comment">/// Outside text as a JS string literal, for building an expression: `sprintf &quot;f(%s)&quot; (Sink.jsArg text)`.</span>
<a id="L148"></a><span class="ln"> 148</span>    <span class="hljs-keyword">let</span> jsArg (value<span class="hljs-symbol">:</span> <span class="hljs-title">UserText</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">Encode</span>.jsString (<span class="hljs-title">UserText</span>.value value)
<a id="L149"></a><span class="ln"> 149</span>  
<a id="L150"></a><span class="ln"> 150</span>    <span class="hljs-comment">/// Datastar&#39;s `@post` to `url`, with the URL as a JS string literal. `Ds.post` puts the URL between quotes as it is.</span>
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-comment">/// A value in the URL&#39;s path or query is still the caller&#39;s to escape for the URL (`Uri.EscapeDataString`).</span>
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-keyword">let</span> post (url<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;@post(&quot;</span> <span class="hljs-symbol">+</span> <span class="hljs-title">Encode</span>.jsString url <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;)&quot;</span>
<a id="L153"></a><span class="ln"> 153</span>  
<a id="L154"></a><span class="ln"> 154</span>    <span class="hljs-comment">/// An event handler. The expression is attribute-encoded whole; any outside text in it went in through `jsArg`.</span>
<a id="L155"></a><span class="ln"> 155</span>    <span class="hljs-keyword">let</span> onEvent (event<span class="hljs-symbol">:</span> <span class="hljs-title">DomEvent</span>, expr<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlAttribute</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Ds</span>.onEvent (<span class="hljs-title">DomEvent</span>.name event, <span class="hljs-title">Encode</span>.attrValue expr)
<a id="L156"></a><span class="ln"> 156</span>  
<a id="L157"></a><span class="ln"> 157</span>    <span class="hljs-comment">/// An event handler with Datastar&#39;s modifiers (a debounce, say).</span>
<a id="L158"></a><span class="ln"> 158</span>    <span class="hljs-keyword">let</span> onEventWith (event<span class="hljs-symbol">:</span> <span class="hljs-title">DomEvent</span>, expr<span class="hljs-symbol">:</span> string, modifiers<span class="hljs-symbol">:</span> <span class="hljs-title">OnEventModifier</span> list) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlAttribute</span> <span class="hljs-symbol">=</span>
<a id="L159"></a><span class="ln"> 159</span>      <span class="hljs-title">Ds</span>.onEvent (<span class="hljs-title">DomEvent</span>.name event, <span class="hljs-title">Encode</span>.attrValue expr, modifiers)
<a id="L160"></a><span class="ln"> 160</span>  
<a id="L161"></a><span class="ln"> 161</span>    <span class="hljs-comment">/// A click handler, as `onEvent (&quot;click&quot;, expr)`.</span>
<a id="L162"></a><span class="ln"> 162</span>    <span class="hljs-keyword">let</span> onClick (expr<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlAttribute</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Ds</span>.onClick (<span class="hljs-title">Encode</span>.attrValue expr)
<a id="L163"></a><span class="ln"> 163</span>  
<a id="L164"></a><span class="ln"> 164</span>    <span class="hljs-comment">/// Show the element while `expr` is true.</span>
<a id="L165"></a><span class="ln"> 165</span>    <span class="hljs-keyword">let</span> show (expr<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlAttribute</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Ds</span>.show (<span class="hljs-title">Encode</span>.attrValue expr)
<a id="L166"></a><span class="ln"> 166</span>  
<a id="L167"></a><span class="ln"> 167</span>    <span class="hljs-comment">/// Set the class `name` while `expr` is true.</span>
<a id="L168"></a><span class="ln"> 168</span>    <span class="hljs-keyword">let</span> classWhen (<span class="hljs-title">CssClass</span> name, expr<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlAttribute</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Ds</span>.class&#39; (name, <span class="hljs-title">Encode</span>.attrValue expr)
<a id="L169"></a><span class="ln"> 169</span>  
<a id="L170"></a><span class="ln"> 170</span>    <span class="hljs-comment">/// Keep the attribute `name` equal to `expr`.</span>
<a id="L171"></a><span class="ln"> 171</span>    <span class="hljs-keyword">let</span> attrExpr (<span class="hljs-title">AttrName</span> name, expr<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">XmlAttribute</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Ds</span>.attr&#39; (name, <span class="hljs-title">Encode</span>.attrValue expr)
<a id="L172"></a><span class="ln"> 172</span>  
</pre></body></html>