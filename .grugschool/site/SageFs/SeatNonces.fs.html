<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/SeatNonces.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/SeatNonces.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Server</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Collections</span>.<span class="hljs-title">Generic</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L6"></a><span class="ln">   6</span>  
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// The one-use tickets the dashboard&#39;s Seat button carries.</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">///</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// The Seat route is open to any process that can reach the dashboard&#39;s port, because the dashboard has no credential</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// (the operator credential is for `/api/cohort/seat`). So the route cannot know a person clicked, and a header the browser</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// sets proves nothing against a process that sets the same header. What a ticket proves is smaller and true: the request</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// names a button THIS daemon rendered, for that member, not long ago, and nobody has used that button yet. A request that</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// is forged blind, replayed, or aimed at another member&#39;s button is refused. A process that can read the page can read a</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// ticket out of it, and the docs say so.</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">///</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-comment">/// A ticket is held here, server-side, with the member it was issued for and when it stops being good. It is removed the</span>
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-comment">/// first time anyone presents it, whether or not the presentation was right, so a guess costs the guesser the ticket.</span>
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SeatNonces</span> <span class="hljs-symbol">=</span>
<a id="L19"></a><span class="ln">  19</span>  
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-comment">/// Why a presented ticket was not good. Closed, with one `describe`.</span>
<a id="L21"></a><span class="ln">  21</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L22"></a><span class="ln">  22</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">NonceRefusal</span> <span class="hljs-symbol">=</span>
<a id="L23"></a><span class="ln">  23</span>      <span class="hljs-comment">/// No ticket was presented.</span>
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Missing</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-comment">/// Nobody issued it, or it was already used.</span>
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotIssuedOrUsed</span>
<a id="L27"></a><span class="ln">  27</span>      <span class="hljs-comment">/// It was issued for another member&#39;s button.</span>
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ForAnotherMember</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-comment">/// It was good once and its time is up.</span>
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Expired</span>
<a id="L31"></a><span class="ln">  31</span>  
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">NonceRefusal</span> <span class="hljs-symbol">=</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-keyword">let</span> describe (refusal<span class="hljs-symbol">:</span> <span class="hljs-title">NonceRefusal</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L34"></a><span class="ln">  34</span>        <span class="hljs-keyword">match</span> refusal <span class="hljs-keyword">with</span>
<a id="L35"></a><span class="ln">  35</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">NonceRefusal</span>.<span class="hljs-title">Missing</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;the request carries no ticket from the page&#39;s Seat button.&quot;</span>
<a id="L36"></a><span class="ln">  36</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">NonceRefusal</span>.<span class="hljs-title">NotIssuedOrUsed</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;the ticket is not one this daemon issued, or it has been used already.&quot;</span>
<a id="L37"></a><span class="ln">  37</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">NonceRefusal</span>.<span class="hljs-title">ForAnotherMember</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;the ticket was issued for another member&#39;s Seat button.&quot;</span>
<a id="L38"></a><span class="ln">  38</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">NonceRefusal</span>.<span class="hljs-title">Expired</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;the ticket has expired; the page was open too long.&quot;</span>
<a id="L39"></a><span class="ln">  39</span>  
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-comment">/// The pair a Replace button is for: the holder it replaces and the member who would sit.</span>
<a id="L41"></a><span class="ln">  41</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ReplacePair</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">HolderName</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">TargetName</span><span class="hljs-symbol">:</span> string }
<a id="L42"></a><span class="ln">  42</span>  
<a id="L43"></a><span class="ln">  43</span>    <span class="hljs-comment">/// What a Replace button&#39;s ticket is issued for: the pair of the holder it replaces and the member who would sit. The holder&#39;s</span>
<a id="L44"></a><span class="ln">  44</span>    <span class="hljs-comment">/// length leads, so no two different pairs make the same text whatever characters the names hold, and the prefix keeps it</span>
<a id="L45"></a><span class="ln">  45</span>    <span class="hljs-comment">/// apart from a Seat button&#39;s subject (the member&#39;s own name).</span>
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-keyword">let</span> replaceSubject (pair<span class="hljs-symbol">:</span> <span class="hljs-title">ReplacePair</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L47"></a><span class="ln">  47</span>      sprintf <span class="hljs-string">&quot;replace:%d:%s%s&quot;</span> pair.<span class="hljs-title">HolderName</span>.<span class="hljs-title">Length</span> pair.<span class="hljs-title">HolderName</span> pair.<span class="hljs-title">TargetName</span>
<a id="L48"></a><span class="ln">  48</span>  
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-comment">/// One issued ticket: whose button it is for, when it was issued, when it stops being good, and its place in the order</span>
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-comment">/// they were issued (the oldest goes first when the store is full).</span>
<a id="L51"></a><span class="ln">  51</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Ticket</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">Member</span><span class="hljs-symbol">:</span> string; <span class="hljs-title">Issued</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>; <span class="hljs-title">Expires</span><span class="hljs-symbol">:</span> <span class="hljs-title">DateTime</span>; <span class="hljs-title">Order</span><span class="hljs-symbol">:</span> int64 }
<a id="L52"></a><span class="ln">  52</span>  
<a id="L53"></a><span class="ln">  53</span>    <span class="hljs-comment">/// The tickets, behind one lock. `clock` is the daemon&#39;s clock and a test&#39;s own; `lifetime` is how long a ticket is good;</span>
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-comment">/// `capacity` bounds how many are held.</span>
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">Store</span>(clock<span class="hljs-symbol">:</span> unit <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DateTime</span>, lifetime<span class="hljs-symbol">:</span> <span class="hljs-title">TimeSpan</span>, capacity<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">=</span>
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-keyword">let</span> gate <span class="hljs-symbol">=</span> obj ()
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-keyword">let</span> tickets <span class="hljs-symbol">=</span> <span class="hljs-title">Dictionary</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">Ticket</span><span class="hljs-symbol">&gt;</span>()
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">mutable</span> issuedSoFar <span class="hljs-symbol">=</span> <span class="hljs-number">0L</span>
<a id="L59"></a><span class="ln">  59</span>  
<a id="L60"></a><span class="ln">  60</span>      <span class="hljs-keyword">let</span> fresh () <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L61"></a><span class="ln">  61</span>        <span class="hljs-title">Security</span>.<span class="hljs-title">Cryptography</span>.<span class="hljs-title">RandomNumberGenerator</span>.<span class="hljs-title">GetBytes</span> <span class="hljs-number">16</span>
<a id="L62"></a><span class="ln">  62</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Convert</span>.<span class="hljs-title">ToBase64String</span>
<a id="L63"></a><span class="ln">  63</span>        <span class="hljs-symbol">|&gt;</span> <span class="hljs-keyword">fun</span> text <span class="hljs-symbol">-&gt;</span> text.<span class="hljs-title">TrimEnd</span>(&#39;<span class="hljs-symbol">=</span>&#39;).<span class="hljs-title">Replace</span>(&#39;<span class="hljs-symbol">+</span>&#39;, &#39;<span class="hljs-symbol">-</span>&#39;).<span class="hljs-title">Replace</span>(&#39;<span class="hljs-symbol">/</span>&#39;, &#39;_&#39;)
<a id="L64"></a><span class="ln">  64</span>  
<a id="L65"></a><span class="ln">  65</span>      <span class="hljs-comment">/// The ticket to show for `memberName`: the one already issued while it has more than half its life left, otherwise a</span>
<a id="L66"></a><span class="ln">  66</span>      <span class="hljs-comment">/// new one (the old stays good until its own end). Expired tickets are cleared first, and the oldest go when full.</span>
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">Issue</span>(memberName<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L68"></a><span class="ln">  68</span>        lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L69"></a><span class="ln">  69</span>          <span class="hljs-keyword">let</span> now <span class="hljs-symbol">=</span> clock ()
<a id="L70"></a><span class="ln">  70</span>          <span class="hljs-keyword">for</span> expired <span class="hljs-keyword">in</span> tickets <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.filter (<span class="hljs-keyword">fun</span> kv <span class="hljs-symbol">-&gt;</span> kv.<span class="hljs-title">Value</span>.<span class="hljs-title">Expires</span> <span class="hljs-symbol">&lt;=</span> now) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.map (<span class="hljs-keyword">fun</span> kv <span class="hljs-symbol">-&gt;</span> kv.<span class="hljs-title">Key</span>) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.ofSeq <span class="hljs-keyword">do</span>
<a id="L71"></a><span class="ln">  71</span>            tickets.<span class="hljs-title">Remove</span> expired <span class="hljs-symbol">|&gt;</span> ignore
<a id="L72"></a><span class="ln">  72</span>          <span class="hljs-keyword">let</span> halfLife <span class="hljs-symbol">=</span> lifetime <span class="hljs-symbol">/</span> <span class="hljs-number">2.0</span>
<a id="L73"></a><span class="ln">  73</span>          <span class="hljs-keyword">let</span> reusable <span class="hljs-symbol">=</span>
<a id="L74"></a><span class="ln">  74</span>            tickets
<a id="L75"></a><span class="ln">  75</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.filter (<span class="hljs-keyword">fun</span> kv <span class="hljs-symbol">-&gt;</span> kv.<span class="hljs-title">Value</span>.<span class="hljs-title">Member</span> <span class="hljs-symbol">=</span> memberName <span class="hljs-symbol">&amp;&amp;</span> now <span class="hljs-symbol">-</span> kv.<span class="hljs-title">Value</span>.<span class="hljs-title">Issued</span> <span class="hljs-symbol">&lt;</span> halfLife)
<a id="L76"></a><span class="ln">  76</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.sortByDescending (<span class="hljs-keyword">fun</span> kv <span class="hljs-symbol">-&gt;</span> kv.<span class="hljs-title">Value</span>.<span class="hljs-title">Order</span>)
<a id="L77"></a><span class="ln">  77</span>            <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.tryHead
<a id="L78"></a><span class="ln">  78</span>          <span class="hljs-keyword">match</span> reusable <span class="hljs-keyword">with</span>
<a id="L79"></a><span class="ln">  79</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Some</span> kv <span class="hljs-symbol">-&gt;</span> kv.<span class="hljs-title">Key</span>
<a id="L80"></a><span class="ln">  80</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span>
<a id="L81"></a><span class="ln">  81</span>            <span class="hljs-keyword">let</span> nonce <span class="hljs-symbol">=</span> fresh ()
<a id="L82"></a><span class="ln">  82</span>            issuedSoFar <span class="hljs-symbol">&lt;-</span> issuedSoFar <span class="hljs-symbol">+</span> <span class="hljs-number">1L</span>
<a id="L83"></a><span class="ln">  83</span>            tickets.[nonce] <span class="hljs-symbol">&lt;-</span> { <span class="hljs-title">Member</span> <span class="hljs-symbol">=</span> memberName; <span class="hljs-title">Issued</span> <span class="hljs-symbol">=</span> now; <span class="hljs-title">Expires</span> <span class="hljs-symbol">=</span> now <span class="hljs-symbol">+</span> lifetime; <span class="hljs-title">Order</span> <span class="hljs-symbol">=</span> issuedSoFar }
<a id="L84"></a><span class="ln">  84</span>            <span class="hljs-keyword">while</span> tickets.<span class="hljs-title">Count</span> <span class="hljs-symbol">&gt;</span> capacity <span class="hljs-keyword">do</span>
<a id="L85"></a><span class="ln">  85</span>              <span class="hljs-keyword">let</span> oldest <span class="hljs-symbol">=</span> tickets <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Seq</span>.minBy (<span class="hljs-keyword">fun</span> kv <span class="hljs-symbol">-&gt;</span> kv.<span class="hljs-title">Value</span>.<span class="hljs-title">Order</span>)
<a id="L86"></a><span class="ln">  86</span>              tickets.<span class="hljs-title">Remove</span> oldest.<span class="hljs-title">Key</span> <span class="hljs-symbol">|&gt;</span> ignore
<a id="L87"></a><span class="ln">  87</span>            nonce)
<a id="L88"></a><span class="ln">  88</span>  
<a id="L89"></a><span class="ln">  89</span>      <span class="hljs-comment">/// Spend a ticket. The presenting spends it whether or not it was right, so a guess costs the guesser the ticket.</span>
<a id="L90"></a><span class="ln">  90</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">Redeem</span>(nonce<span class="hljs-symbol">:</span> string, memberName<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>unit, <span class="hljs-title">NonceRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L91"></a><span class="ln">  91</span>        lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L92"></a><span class="ln">  92</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">String</span>.<span class="hljs-title">IsNullOrWhiteSpace</span> nonce <span class="hljs-keyword">with</span>
<a id="L93"></a><span class="ln">  93</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> <span class="hljs-title">NonceRefusal</span>.<span class="hljs-title">Missing</span>
<a id="L94"></a><span class="ln">  94</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L95"></a><span class="ln">  95</span>            <span class="hljs-keyword">match</span> tickets.<span class="hljs-title">TryGetValue</span> nonce <span class="hljs-keyword">with</span>
<a id="L96"></a><span class="ln">  96</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> <span class="hljs-title">NonceRefusal</span>.<span class="hljs-title">NotIssuedOrUsed</span>
<a id="L97"></a><span class="ln">  97</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, ticket <span class="hljs-symbol">-&gt;</span>
<a id="L98"></a><span class="ln">  98</span>              tickets.<span class="hljs-title">Remove</span> nonce <span class="hljs-symbol">|&gt;</span> ignore
<a id="L99"></a><span class="ln">  99</span>              <span class="hljs-keyword">match</span> clock () <span class="hljs-symbol">&gt;=</span> ticket.<span class="hljs-title">Expires</span>, ticket.<span class="hljs-title">Member</span> <span class="hljs-symbol">=</span> memberName <span class="hljs-keyword">with</span>
<a id="L100"></a><span class="ln"> 100</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span>, _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> <span class="hljs-title">NonceRefusal</span>.<span class="hljs-title">Expired</span>
<a id="L101"></a><span class="ln"> 101</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Error</span> <span class="hljs-title">NonceRefusal</span>.<span class="hljs-title">ForAnotherMember</span>
<a id="L102"></a><span class="ln"> 102</span>              <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span>, <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Result</span>.<span class="hljs-title">Ok</span>())
<a id="L103"></a><span class="ln"> 103</span>  
<a id="L104"></a><span class="ln"> 104</span>      <span class="hljs-comment">/// How many tickets are held.</span>
<a id="L105"></a><span class="ln"> 105</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">Outstanding</span> <span class="hljs-symbol">:</span> int <span class="hljs-symbol">=</span> lock gate (<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> tickets.<span class="hljs-title">Count</span>)
<a id="L106"></a><span class="ln"> 106</span>  
<a id="L107"></a><span class="ln"> 107</span>    <span class="hljs-comment">/// How many tickets may be outstanding at once. A render issues one per present member and reuses a good one, so this is</span>
<a id="L108"></a><span class="ln"> 108</span>    <span class="hljs-comment">/// a bound on memory and not a number a page reaches.</span>
<a id="L109"></a><span class="ln"> 109</span>    <span class="hljs-keyword">let</span> capacity <span class="hljs-symbol">=</span> <span class="hljs-number">256</span>
<a id="L110"></a><span class="ln"> 110</span>  
<a id="L111"></a><span class="ln"> 111</span>    <span class="hljs-comment">/// The daemon&#39;s one store.</span>
<a id="L112"></a><span class="ln"> 112</span>    <span class="hljs-keyword">let</span> shared <span class="hljs-symbol">=</span> <span class="hljs-title">Store</span>((<span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>), <span class="hljs-title">Timeouts</span>.dashboardSeatNonceLifetime, capacity)
<a id="L113"></a><span class="ln"> 113</span>  
</pre></body></html>