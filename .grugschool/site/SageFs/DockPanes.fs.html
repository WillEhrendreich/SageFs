<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/DockPanes.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/DockPanes.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// Which panes the dashboard&#39;s bottom dock shows, decided in one place.</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">///</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// The bottom region used to be the Evaluate box. Will&#39;s call was that the live bindings belong there and Evaluate is a small</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// button that pops up when someone wants a quick check. So the dock&#39;s first pane is the live bindings. This module is the</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// rule for when it is shown: when the session has bindings. When it is not shown it collapses to ONE line that says why (never</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// a blank), and the user can pin it open anyway.</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">///</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// Pure: no Falco, no HTML. The renderer (`LiveBindingsDock`) takes the decision&#39;s answer and draws it, and every case of the</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// answer is a case of a closed union, so a new reason cannot be added without deciding how it reads.</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>.<span class="hljs-title">DockPanes</span>
<a id="L11"></a><span class="ln">  11</span>  
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// The panes the dock can show. The dock is where the redesign&#39;s other bottom panes go, so this is a list</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// rather than a single case: live bindings first, the running app&#39;s stdout/stderr second.</span>
<a id="L14"></a><span class="ln">  14</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">DockPane</span> <span class="hljs-symbol">=</span>
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">LiveBindings</span>
<a id="L17"></a><span class="ln">  17</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">AppOutput</span>
<a id="L18"></a><span class="ln">  18</span>  
<a id="L19"></a><span class="ln">  19</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">DockPane</span> <span class="hljs-symbol">=</span>
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-comment">/// Every pane, in the order the dock lists them.</span>
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-keyword">let</span> all <span class="hljs-symbol">:</span> <span class="hljs-title">DockPane</span> list <span class="hljs-symbol">=</span> [ <span class="hljs-title">DockPane</span>.<span class="hljs-title">LiveBindings</span>; <span class="hljs-title">DockPane</span>.<span class="hljs-title">AppOutput</span> ]
<a id="L22"></a><span class="ln">  22</span>  
<a id="L23"></a><span class="ln">  23</span>  <span class="hljs-comment">/// Whether a session is being viewed at all.</span>
<a id="L24"></a><span class="ln">  24</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">SessionInView</span> <span class="hljs-symbol">=</span>
<a id="L25"></a><span class="ln">  25</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoSessionInView</span>
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInView</span>
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-comment">/// What the session has bound, as far as the dock cares.</span>
<a id="L29"></a><span class="ln">  29</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">BindingsPresence</span> <span class="hljs-symbol">=</span>
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoBindingsYet</span>
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HasBindings</span> <span class="hljs-keyword">of</span> count<span class="hljs-symbol">:</span> int
<a id="L32"></a><span class="ln">  32</span>  
<a id="L33"></a><span class="ln">  33</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">BindingsPresence</span> <span class="hljs-symbol">=</span>
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-comment">/// A count of zero (or a count that makes no sense) is &quot;none yet&quot;, never a `HasBindings 0`.</span>
<a id="L35"></a><span class="ln">  35</span>    <span class="hljs-keyword">let</span> ofCount (count<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">BindingsPresence</span> <span class="hljs-symbol">=</span>
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-keyword">match</span> count <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HasBindings</span> count
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">NoBindingsYet</span>
<a id="L39"></a><span class="ln">  39</span>  
<a id="L40"></a><span class="ln">  40</span>  <span class="hljs-comment">/// What the running app has written, as far as the dock cares. The pane&#39;s own buffer is the authority on the</span>
<a id="L41"></a><span class="ln">  41</span>  <span class="hljs-comment">/// lines; this is only the dock&#39;s question of whether the pane is worth opening.</span>
<a id="L42"></a><span class="ln">  42</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">AppOutputPresence</span> <span class="hljs-symbol">=</span>
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoAppOutput</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">HasAppOutput</span> <span class="hljs-keyword">of</span> count<span class="hljs-symbol">:</span> int
<a id="L45"></a><span class="ln">  45</span>  
<a id="L46"></a><span class="ln">  46</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">AppOutputPresence</span> <span class="hljs-symbol">=</span>
<a id="L47"></a><span class="ln">  47</span>    <span class="hljs-comment">/// Zero is &quot;nothing yet&quot; rather than a pane holding an empty list of lines.</span>
<a id="L48"></a><span class="ln">  48</span>    <span class="hljs-keyword">let</span> ofCount (count<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">AppOutputPresence</span> <span class="hljs-symbol">=</span>
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-keyword">match</span> count <span class="hljs-symbol">&gt;</span> <span class="hljs-number">0</span> <span class="hljs-keyword">with</span>
<a id="L50"></a><span class="ln">  50</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">HasAppOutput</span> count
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">NoAppOutput</span>
<a id="L52"></a><span class="ln">  52</span>  
<a id="L53"></a><span class="ln">  53</span>  <span class="hljs-comment">/// Whether the user asked for the pane to stay open. A client signal on the page (`DockSignals.LivePanePinned`); the server</span>
<a id="L54"></a><span class="ln">  54</span>  <span class="hljs-comment">/// renders both answers and the signal picks, so GET and stream can never disagree about it.</span>
<a id="L55"></a><span class="ln">  55</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">PanePin</span> <span class="hljs-symbol">=</span>
<a id="L56"></a><span class="ln">  56</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Unpinned</span>
<a id="L57"></a><span class="ln">  57</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">Pinned</span>
<a id="L58"></a><span class="ln">  58</span>  
<a id="L59"></a><span class="ln">  59</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">PaneFacts</span> <span class="hljs-symbol">=</span>
<a id="L60"></a><span class="ln">  60</span>    { <span class="hljs-title">Session</span><span class="hljs-symbol">:</span> <span class="hljs-title">SessionInView</span>
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-title">Bindings</span><span class="hljs-symbol">:</span> <span class="hljs-title">BindingsPresence</span>
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-title">AppOutput</span><span class="hljs-symbol">:</span> <span class="hljs-title">AppOutputPresence</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-title">Pin</span><span class="hljs-symbol">:</span> <span class="hljs-title">PanePin</span> }
<a id="L64"></a><span class="ln">  64</span>  
<a id="L65"></a><span class="ln">  65</span>  <span class="hljs-comment">/// Why an open pane is open.</span>
<a id="L66"></a><span class="ln">  66</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">OpenBecause</span> <span class="hljs-symbol">=</span>
<a id="L67"></a><span class="ln">  67</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionHasBindings</span> <span class="hljs-keyword">of</span> count<span class="hljs-symbol">:</span> int
<a id="L68"></a><span class="ln">  68</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">SessionProducedOutput</span> <span class="hljs-keyword">of</span> count<span class="hljs-symbol">:</span> int
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">PinnedByUser</span>
<a id="L70"></a><span class="ln">  70</span>  
<a id="L71"></a><span class="ln">  71</span>  <span class="hljs-comment">/// Why a collapsed pane is collapsed.</span>
<a id="L72"></a><span class="ln">  72</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">CollapsedBecause</span> <span class="hljs-symbol">=</span>
<a id="L73"></a><span class="ln">  73</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoSessionOpen</span>
<a id="L74"></a><span class="ln">  74</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NothingBoundYet</span>
<a id="L75"></a><span class="ln">  75</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">NoAppOutputYet</span>
<a id="L76"></a><span class="ln">  76</span>  
<a id="L77"></a><span class="ln">  77</span>  <span class="hljs-comment">/// Whether a collapsed pane can be pinned open. With no session there is nothing to open it on.</span>
<a id="L78"></a><span class="ln">  78</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">PinOffer</span> <span class="hljs-symbol">=</span>
<a id="L79"></a><span class="ln">  79</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">PinOffered</span>
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">PinNotOffered</span>
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>  <span class="hljs-keyword">type</span> <span class="hljs-title">PaneState</span> <span class="hljs-symbol">=</span>
<a id="L83"></a><span class="ln">  83</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">PaneOpen</span> <span class="hljs-keyword">of</span> <span class="hljs-title">OpenBecause</span>
<a id="L84"></a><span class="ln">  84</span>    <span class="hljs-symbol">|</span> <span class="hljs-title">PaneCollapsed</span> <span class="hljs-keyword">of</span> <span class="hljs-title">CollapsedBecause</span>
<a id="L85"></a><span class="ln">  85</span>  
<a id="L86"></a><span class="ln">  86</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">CollapsedBecause</span> <span class="hljs-symbol">=</span>
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-comment">/// The one line a collapsed pane shows. It says what is missing and what to do about it.</span>
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-keyword">let</span> text (why<span class="hljs-symbol">:</span> <span class="hljs-title">CollapsedBecause</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L89"></a><span class="ln">  89</span>      <span class="hljs-keyword">match</span> why <span class="hljs-keyword">with</span>
<a id="L90"></a><span class="ln">  90</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NoSessionOpen</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;no session is open: create or resume a session to see its bindings&quot;</span>
<a id="L91"></a><span class="ln">  91</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NothingBoundYet</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;no bindings yet: evaluate something (the evaluate button, or key e) and its values show here&quot;</span>
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NoAppOutputYet</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;no app output yet: start an app (run_app) and its stdout and stderr show here&quot;</span>
<a id="L93"></a><span class="ln">  93</span>  
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-keyword">let</span> pin (why<span class="hljs-symbol">:</span> <span class="hljs-title">CollapsedBecause</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">PinOffer</span> <span class="hljs-symbol">=</span>
<a id="L95"></a><span class="ln">  95</span>      <span class="hljs-keyword">match</span> why <span class="hljs-keyword">with</span>
<a id="L96"></a><span class="ln">  96</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NoSessionOpen</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PinNotOffered</span>
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NothingBoundYet</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PinOffered</span>
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NoAppOutputYet</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PinOffered</span>
<a id="L99"></a><span class="ln">  99</span>  
<a id="L100"></a><span class="ln"> 100</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">OpenBecause</span> <span class="hljs-symbol">=</span>
<a id="L101"></a><span class="ln"> 101</span>    <span class="hljs-comment">/// What the open pane&#39;s header says about itself.</span>
<a id="L102"></a><span class="ln"> 102</span>    <span class="hljs-keyword">let</span> text (because<span class="hljs-symbol">:</span> <span class="hljs-title">OpenBecause</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-keyword">match</span> because <span class="hljs-keyword">with</span>
<a id="L104"></a><span class="ln"> 104</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionHasBindings</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;1 binding&quot;</span>
<a id="L105"></a><span class="ln"> 105</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionHasBindings</span> count <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%d bindings&quot;</span> count
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionProducedOutput</span> <span class="hljs-number">1</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;1 line of app output&quot;</span>
<a id="L107"></a><span class="ln"> 107</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SessionProducedOutput</span> count <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%d lines of app output&quot;</span> count
<a id="L108"></a><span class="ln"> 108</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PinnedByUser</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;pinned open&quot;</span>
<a id="L109"></a><span class="ln"> 109</span>  
<a id="L110"></a><span class="ln"> 110</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">PaneState</span> <span class="hljs-symbol">=</span>
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-keyword">let</span> decide (facts<span class="hljs-symbol">:</span> <span class="hljs-title">PaneFacts</span>) (pane<span class="hljs-symbol">:</span> <span class="hljs-title">DockPane</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">PaneState</span> <span class="hljs-symbol">=</span>
<a id="L112"></a><span class="ln"> 112</span>      <span class="hljs-keyword">match</span> pane <span class="hljs-keyword">with</span>
<a id="L113"></a><span class="ln"> 113</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DockPane</span>.<span class="hljs-title">LiveBindings</span> <span class="hljs-symbol">-&gt;</span>
<a id="L114"></a><span class="ln"> 114</span>        <span class="hljs-keyword">match</span> facts.<span class="hljs-title">Session</span>, facts.<span class="hljs-title">Bindings</span>, facts.<span class="hljs-title">Pin</span> <span class="hljs-keyword">with</span>
<a id="L115"></a><span class="ln"> 115</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">NoSessionInView</span>, _, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PaneCollapsed</span> <span class="hljs-title">NoSessionOpen</span>
<a id="L116"></a><span class="ln"> 116</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInView</span>, <span class="hljs-title">HasBindings</span> count, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PaneOpen</span>(<span class="hljs-title">SessionHasBindings</span> count)
<a id="L117"></a><span class="ln"> 117</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInView</span>, <span class="hljs-title">NoBindingsYet</span>, <span class="hljs-title">Pinned</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PaneOpen</span> <span class="hljs-title">PinnedByUser</span>
<a id="L118"></a><span class="ln"> 118</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInView</span>, <span class="hljs-title">NoBindingsYet</span>, <span class="hljs-title">Unpinned</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PaneCollapsed</span> <span class="hljs-title">NothingBoundYet</span>
<a id="L119"></a><span class="ln"> 119</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DockPane</span>.<span class="hljs-title">AppOutput</span> <span class="hljs-symbol">-&gt;</span>
<a id="L120"></a><span class="ln"> 120</span>        <span class="hljs-comment">// Same shape as the bindings rule above it, on its own fact: open when the app has actually</span>
<a id="L121"></a><span class="ln"> 121</span>        <span class="hljs-comment">// written something, otherwise collapsed to one line that says how to make it write, and</span>
<a id="L122"></a><span class="ln"> 122</span>        <span class="hljs-comment">// pinnable so a pane you are about to use is not something you have to feed first. The</span>
<a id="L123"></a><span class="ln"> 123</span>        <span class="hljs-comment">// presence case is `NoAppOutput`, not `NoAppOutputYet` — that name belongs to</span>
<a id="L124"></a><span class="ln"> 124</span>        <span class="hljs-comment">// `CollapsedBecause` and two cases with one name resolved to whichever was defined last.</span>
<a id="L125"></a><span class="ln"> 125</span>        <span class="hljs-keyword">match</span> facts.<span class="hljs-title">Session</span>, facts.<span class="hljs-title">AppOutput</span>, facts.<span class="hljs-title">Pin</span> <span class="hljs-keyword">with</span>
<a id="L126"></a><span class="ln"> 126</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">NoSessionInView</span>, _, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PaneCollapsed</span> <span class="hljs-title">NoSessionOpen</span>
<a id="L127"></a><span class="ln"> 127</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInView</span>, <span class="hljs-title">HasAppOutput</span> count, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PaneOpen</span>(<span class="hljs-title">SessionProducedOutput</span> count)
<a id="L128"></a><span class="ln"> 128</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInView</span>, <span class="hljs-title">NoAppOutput</span>, <span class="hljs-title">Pinned</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PaneOpen</span> <span class="hljs-title">PinnedByUser</span>
<a id="L129"></a><span class="ln"> 129</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">SessionInView</span>, <span class="hljs-title">NoAppOutput</span>, <span class="hljs-title">Unpinned</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">PaneCollapsed</span> <span class="hljs-title">NoAppOutputYet</span>
<a id="L130"></a><span class="ln"> 130</span>  
<a id="L131"></a><span class="ln"> 131</span>    <span class="hljs-comment">/// The decision for every pane, in the dock&#39;s order.</span>
<a id="L132"></a><span class="ln"> 132</span>    <span class="hljs-keyword">let</span> all (facts<span class="hljs-symbol">:</span> <span class="hljs-title">PaneFacts</span>) <span class="hljs-symbol">:</span> (<span class="hljs-title">DockPane</span> <span class="hljs-symbol">*</span> <span class="hljs-title">PaneState</span>) list <span class="hljs-symbol">=</span>
<a id="L133"></a><span class="ln"> 133</span>      <span class="hljs-title">DockPane</span>.all <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> pane <span class="hljs-symbol">-&gt;</span> pane, decide facts pane)
<a id="L134"></a><span class="ln"> 134</span>  
</pre></body></html>