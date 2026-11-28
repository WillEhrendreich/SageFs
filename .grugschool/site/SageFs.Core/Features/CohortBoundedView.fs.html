<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Core/Features/CohortBoundedView.fs</title>
<link rel="stylesheet" href="../../grug.css">
<link rel="stylesheet" href="../../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../../index.html">back to the school</a></p>
<h1>SageFs.Core/Features/CohortBoundedView.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Cohort</span>
<a id="L4"></a><span class="ln">   4</span>  
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// Bounded rows for the cohort&#39;s read surfaces (the dashboard panel and</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// `get_cohort_status`). `Cohort.Retention` bounds what `CohortState` KEEPS;</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// this bounds what a surface DRAWS in the meantime, so a burst of stale</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// members/claims/landings can never grow a panel without limit. Truncation is</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// never silent: every view carries how many rows it hid, by class, so the</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// surface can say &quot;+35 more claims (35 orphaned)&quot;.</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">///</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// Shown rows are chosen most-actionable-first — a class&#39;s position in its DU</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// declaration IS its priority (F# orders DU cases by declaration), so a live</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-comment">/// `Held` claim is never hidden behind stale orphans — and rows of one class</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-comment">/// keep frame (index) order, so a re-render of an unchanged frame is stable.</span>
<a id="L16"></a><span class="ln">  16</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">CohortBoundedView</span> <span class="hljs-symbol">=</span>
<a id="L17"></a><span class="ln">  17</span>  
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-comment">/// Rows drawn per list before the overflow indicator takes over.</span>
<a id="L19"></a><span class="ln">  19</span>    <span class="hljs-keyword">let</span> rowCap <span class="hljs-symbol">=</span> <span class="hljs-number">10</span>
<a id="L20"></a><span class="ln">  20</span>  
<a id="L21"></a><span class="ln">  21</span>    <span class="hljs-comment">/// Declaration order = display priority. Do not reorder casually.</span>
<a id="L22"></a><span class="ln">  22</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L23"></a><span class="ln">  23</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ClaimClass</span> <span class="hljs-symbol">=</span>
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">HeldClaim</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">OrphanedClaim</span>
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">ReleasedClaim</span>
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">MemberClass</span> <span class="hljs-symbol">=</span>
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">PresentMember</span>
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">DepartedMember</span>
<a id="L32"></a><span class="ln">  32</span>  
<a id="L33"></a><span class="ln">  33</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L34"></a><span class="ln">  34</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">LandingClass</span> <span class="hljs-symbol">=</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">LiveLanding</span>
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">SettledLanding</span>
<a id="L37"></a><span class="ln">  37</span>  
<a id="L38"></a><span class="ln">  38</span>    <span class="hljs-comment">/// `Shown` are indices into the frame&#39;s index-aligned arrays. `HiddenByClass`</span>
<a id="L39"></a><span class="ln">  39</span>    <span class="hljs-comment">/// carries only classes with something hidden.</span>
<a id="L40"></a><span class="ln">  40</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">BoundedView</span><span class="hljs-symbol">&lt;</span>&#39;c <span class="hljs-keyword">when</span> &#39;c<span class="hljs-symbol">:</span> comparison<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span> {
<a id="L41"></a><span class="ln">  41</span>      <span class="hljs-title">Shown</span><span class="hljs-symbol">:</span> int[]
<a id="L42"></a><span class="ln">  42</span>      <span class="hljs-title">HiddenTotal</span><span class="hljs-symbol">:</span> int
<a id="L43"></a><span class="ln">  43</span>      <span class="hljs-title">HiddenByClass</span><span class="hljs-symbol">:</span> <span class="hljs-title">Map</span><span class="hljs-symbol">&lt;</span>&#39;c, int<span class="hljs-symbol">&gt;</span>
<a id="L44"></a><span class="ln">  44</span>    }
<a id="L45"></a><span class="ln">  45</span>  
<a id="L46"></a><span class="ln">  46</span>    <span class="hljs-keyword">let</span> bound (cap<span class="hljs-symbol">:</span> int) (classOf<span class="hljs-symbol">:</span> int <span class="hljs-symbol">-&gt;</span> &#39;c) (count<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> <span class="hljs-title">BoundedView</span><span class="hljs-symbol">&lt;</span>&#39;c<span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-keyword">let</span> ordered <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.init count id <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.sortBy (<span class="hljs-keyword">fun</span> i <span class="hljs-symbol">-&gt;</span> classOf i, i)
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-keyword">let</span> shown <span class="hljs-symbol">=</span> ordered <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.truncate (max <span class="hljs-number">0</span> cap)
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-keyword">let</span> hidden <span class="hljs-symbol">=</span> ordered <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.skip shown.<span class="hljs-title">Length</span>
<a id="L50"></a><span class="ln">  50</span>      { <span class="hljs-title">Shown</span> <span class="hljs-symbol">=</span> shown
<a id="L51"></a><span class="ln">  51</span>        <span class="hljs-title">HiddenTotal</span> <span class="hljs-symbol">=</span> hidden.<span class="hljs-title">Length</span>
<a id="L52"></a><span class="ln">  52</span>        <span class="hljs-title">HiddenByClass</span> <span class="hljs-symbol">=</span> hidden <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.countBy classOf <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.ofArray }
<a id="L53"></a><span class="ln">  53</span>  
<a id="L54"></a><span class="ln">  54</span>    <span class="hljs-comment">/// TWIN — the naive shape a list gets when nobody thinks about bounds:</span>
<a id="L55"></a><span class="ln">  55</span>    <span class="hljs-comment">/// take the first `cap` rows in frame order and say nothing about the rest.</span>
<a id="L56"></a><span class="ln">  56</span>    <span class="hljs-comment">/// NOT wired into any product path; `CohortBoundedViewTests` proves it hides</span>
<a id="L57"></a><span class="ln">  57</span>    <span class="hljs-comment">/// live claims behind stale ones with no indicator.</span>
<a id="L58"></a><span class="ln">  58</span>    <span class="hljs-keyword">let</span> truncateTwin (cap<span class="hljs-symbol">:</span> int) (count<span class="hljs-symbol">:</span> int) <span class="hljs-symbol">:</span> int[] <span class="hljs-symbol">=</span>
<a id="L59"></a><span class="ln">  59</span>      <span class="hljs-title">Array</span>.init count id <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Array</span>.truncate (max <span class="hljs-number">0</span> cap)
<a id="L60"></a><span class="ln">  60</span>  
<a id="L61"></a><span class="ln">  61</span>    <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> overflowLabel (noun<span class="hljs-symbol">:</span> string) (nameOf<span class="hljs-symbol">:</span> &#39;c <span class="hljs-symbol">-&gt;</span> string) (view<span class="hljs-symbol">:</span> <span class="hljs-title">BoundedView</span><span class="hljs-symbol">&lt;</span>&#39;c<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L62"></a><span class="ln">  62</span>      <span class="hljs-keyword">match</span> view.<span class="hljs-title">HiddenTotal</span> <span class="hljs-keyword">with</span>
<a id="L63"></a><span class="ln">  63</span>      <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;&quot;</span>
<a id="L64"></a><span class="ln">  64</span>      <span class="hljs-symbol">|</span> hidden <span class="hljs-symbol">-&gt;</span>
<a id="L65"></a><span class="ln">  65</span>        <span class="hljs-keyword">let</span> breakdown <span class="hljs-symbol">=</span>
<a id="L66"></a><span class="ln">  66</span>          view.<span class="hljs-title">HiddenByClass</span>
<a id="L67"></a><span class="ln">  67</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Map</span>.toList
<a id="L68"></a><span class="ln">  68</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">List</span>.map (<span class="hljs-keyword">fun</span> (c, n) <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%d %s&quot;</span> n (nameOf c))
<a id="L69"></a><span class="ln">  69</span>          <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">String</span>.concat <span class="hljs-string">&quot;, &quot;</span>
<a id="L70"></a><span class="ln">  70</span>        sprintf <span class="hljs-string">&quot;+%d more %s (%s)&quot;</span> hidden noun breakdown
<a id="L71"></a><span class="ln">  71</span>  
<a id="L72"></a><span class="ln">  72</span>    <span class="hljs-keyword">let</span> claimOverflowLabel (view<span class="hljs-symbol">:</span> <span class="hljs-title">BoundedView</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ClaimClass</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L73"></a><span class="ln">  73</span>      overflowLabel <span class="hljs-string">&quot;claims&quot;</span>
<a id="L74"></a><span class="ln">  74</span>        (<span class="hljs-keyword">function</span>
<a id="L75"></a><span class="ln">  75</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimClass</span>.<span class="hljs-title">HeldClaim</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;held&quot;</span>
<a id="L76"></a><span class="ln">  76</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimClass</span>.<span class="hljs-title">OrphanedClaim</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;orphaned&quot;</span>
<a id="L77"></a><span class="ln">  77</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimClass</span>.<span class="hljs-title">ReleasedClaim</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;released&quot;</span>)
<a id="L78"></a><span class="ln">  78</span>        view
<a id="L79"></a><span class="ln">  79</span>  
<a id="L80"></a><span class="ln">  80</span>    <span class="hljs-keyword">let</span> memberOverflowLabel (view<span class="hljs-symbol">:</span> <span class="hljs-title">BoundedView</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberClass</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L81"></a><span class="ln">  81</span>      overflowLabel <span class="hljs-string">&quot;members&quot;</span>
<a id="L82"></a><span class="ln">  82</span>        (<span class="hljs-keyword">function</span>
<a id="L83"></a><span class="ln">  83</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">MemberClass</span>.<span class="hljs-title">PresentMember</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;present&quot;</span>
<a id="L84"></a><span class="ln">  84</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">MemberClass</span>.<span class="hljs-title">DepartedMember</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;departed&quot;</span>)
<a id="L85"></a><span class="ln">  85</span>        view
<a id="L86"></a><span class="ln">  86</span>  
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-keyword">let</span> landingOverflowLabel (view<span class="hljs-symbol">:</span> <span class="hljs-title">BoundedView</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">LandingClass</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L88"></a><span class="ln">  88</span>      overflowLabel <span class="hljs-string">&quot;landings&quot;</span>
<a id="L89"></a><span class="ln">  89</span>        (<span class="hljs-keyword">function</span>
<a id="L90"></a><span class="ln">  90</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingClass</span>.<span class="hljs-title">LiveLanding</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;live&quot;</span>
<a id="L91"></a><span class="ln">  91</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingClass</span>.<span class="hljs-title">SettledLanding</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-string">&quot;settled&quot;</span>)
<a id="L92"></a><span class="ln">  92</span>        view
<a id="L93"></a><span class="ln">  93</span>  
<a id="L94"></a><span class="ln">  94</span>    <span class="hljs-comment">// ── frame projections ──────────────────────────────────────────────────</span>
<a id="L95"></a><span class="ln">  95</span>  
<a id="L96"></a><span class="ln">  96</span>    <span class="hljs-keyword">let</span> claims (cap<span class="hljs-symbol">:</span> int) (frame<span class="hljs-symbol">:</span> <span class="hljs-title">CohortFrame</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">BoundedView</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">ClaimClass</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L97"></a><span class="ln">  97</span>      bound cap
<a id="L98"></a><span class="ln">  98</span>        (<span class="hljs-keyword">fun</span> i <span class="hljs-symbol">-&gt;</span>
<a id="L99"></a><span class="ln">  99</span>          <span class="hljs-keyword">match</span> frame.<span class="hljs-title">ClaimState</span>.[i] <span class="hljs-keyword">with</span>
<a id="L100"></a><span class="ln"> 100</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Held</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ClaimClass</span>.<span class="hljs-title">HeldClaim</span>
<a id="L101"></a><span class="ln"> 101</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Orphaned</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ClaimClass</span>.<span class="hljs-title">OrphanedClaim</span>
<a id="L102"></a><span class="ln"> 102</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">ClaimState</span>.<span class="hljs-title">Released</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">ClaimClass</span>.<span class="hljs-title">ReleasedClaim</span>)
<a id="L103"></a><span class="ln"> 103</span>        frame.<span class="hljs-title">ClaimIds</span>.<span class="hljs-title">Length</span>
<a id="L104"></a><span class="ln"> 104</span>  
<a id="L105"></a><span class="ln"> 105</span>    <span class="hljs-keyword">let</span> members (cap<span class="hljs-symbol">:</span> int) (frame<span class="hljs-symbol">:</span> <span class="hljs-title">CohortFrame</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">BoundedView</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">MemberClass</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L106"></a><span class="ln"> 106</span>      bound cap
<a id="L107"></a><span class="ln"> 107</span>        (<span class="hljs-keyword">fun</span> i <span class="hljs-symbol">-&gt;</span>
<a id="L108"></a><span class="ln"> 108</span>          <span class="hljs-keyword">match</span> frame.<span class="hljs-title">MemberSeat</span>.[i] <span class="hljs-keyword">with</span>
<a id="L109"></a><span class="ln"> 109</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SeatState</span>.<span class="hljs-title">Present</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">MemberClass</span>.<span class="hljs-title">PresentMember</span>
<a id="L110"></a><span class="ln"> 110</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">SeatState</span>.<span class="hljs-title">Departed</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">MemberClass</span>.<span class="hljs-title">DepartedMember</span>)
<a id="L111"></a><span class="ln"> 111</span>        frame.<span class="hljs-title">MemberIds</span>.<span class="hljs-title">Length</span>
<a id="L112"></a><span class="ln"> 112</span>  
<a id="L113"></a><span class="ln"> 113</span>    <span class="hljs-keyword">let</span> landings (cap<span class="hljs-symbol">:</span> int) (frame<span class="hljs-symbol">:</span> <span class="hljs-title">CohortFrame</span><span class="hljs-symbol">&lt;</span>&#39;m<span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">BoundedView</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">LandingClass</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L114"></a><span class="ln"> 114</span>      bound cap
<a id="L115"></a><span class="ln"> 115</span>        (<span class="hljs-keyword">fun</span> i <span class="hljs-symbol">-&gt;</span>
<a id="L116"></a><span class="ln"> 116</span>          <span class="hljs-keyword">match</span> frame.<span class="hljs-title">LandingState</span>.[i] <span class="hljs-keyword">with</span>
<a id="L117"></a><span class="ln"> 117</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Queued</span>
<a id="L118"></a><span class="ln"> 118</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Rebasing</span> _
<a id="L119"></a><span class="ln"> 119</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Verifying</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LandingClass</span>.<span class="hljs-title">LiveLanding</span>
<a id="L120"></a><span class="ln"> 120</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Blocked</span> _
<a id="L121"></a><span class="ln"> 121</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Landed</span> _
<a id="L122"></a><span class="ln"> 122</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">LandingState</span>.<span class="hljs-title">Withdrawn</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">LandingClass</span>.<span class="hljs-title">SettledLanding</span>)
<a id="L123"></a><span class="ln"> 123</span>        frame.<span class="hljs-title">LandingIds</span>.<span class="hljs-title">Length</span>
<a id="L124"></a><span class="ln"> 124</span>  
</pre></body></html>