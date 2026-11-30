<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Tests/RestartPolicyBoundaryMutationTests.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Tests/RestartPolicyBoundaryMutationTests.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-comment">/// ## RestartPolicy Boundary Mutation Tests</span>
<a id="L2"></a><span class="ln">   2</span>  <span class="hljs-comment">///</span>
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-comment">/// Complements SessionLifecycleMutationTests.fs (which pins the common-path</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-comment">/// `decide`/`nextBackoff` behavior) with the EXACT boundary conditions that a</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-comment">/// `&lt;` vs `&lt;=`, `&gt;` vs `&gt;=`, or `min`/`max` swap mutant would flip: the</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-comment">/// reset-window expiry edge, the startup-crash-window edge, the</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-comment">/// startup-crash-ceiling-vs-MaxRestarts interaction, and backoff exponent</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-comment">/// capping. Each case asserts EXACT equality against the correct value so</span>
<a id="L9"></a><span class="ln">   9</span>  <span class="hljs-comment">/// any other wrong value is killed too.</span>
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">RestartPolicyBoundaryMutationTests</span>
<a id="L11"></a><span class="ln">  11</span>  
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Flip</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>
<a id="L15"></a><span class="ln">  15</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L16"></a><span class="ln">  16</span>  
<a id="L17"></a><span class="ln">  17</span>  <span class="hljs-keyword">let</span> policy <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.defaultPolicy
<a id="L18"></a><span class="ln">  18</span>  <span class="hljs-keyword">let</span> now <span class="hljs-symbol">=</span> <span class="hljs-title">DateTime</span>.<span class="hljs-title">UtcNow</span>
<a id="L19"></a><span class="ln">  19</span>  
<a id="L20"></a><span class="ln">  20</span>  <span class="hljs-keyword">let</span> restartPolicyBoundaryMutationTests <span class="hljs-symbol">=</span> testList <span class="hljs-string">&quot;RestartPolicy boundary mutations&quot;</span> [
<a id="L21"></a><span class="ln">  21</span>  
<a id="L22"></a><span class="ln">  22</span>    <span class="hljs-comment">// ── ResetWindow expiry: `&gt;` not `&gt;=` ────────────────────────────────────</span>
<a id="L23"></a><span class="ln">  23</span>  
<a id="L24"></a><span class="ln">  24</span>    testCase <span class="hljs-string">&quot;WHY — resetWindow_exactly_at_boundary_does_not_reset — a restart AT the window edge must still count against it&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L25"></a><span class="ln">  25</span>      <span class="hljs-keyword">let</span> state <span class="hljs-symbol">:</span> <span class="hljs-title">RestartPolicy</span>.<span class="hljs-title">State</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">RestartCount</span> <span class="hljs-symbol">=</span> <span class="hljs-number">2</span>; <span class="hljs-title">LastRestartAt</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> (now <span class="hljs-symbol">-</span> policy.<span class="hljs-title">ResetWindow</span>); <span class="hljs-title">WindowStart</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> (now <span class="hljs-symbol">-</span> policy.<span class="hljs-title">ResetWindow</span>) }
<a id="L26"></a><span class="ln">  26</span>      <span class="hljs-comment">// Time elapsed since WindowStart is EXACTLY ResetWindow — `&gt;` must be</span>
<a id="L27"></a><span class="ln">  27</span>      <span class="hljs-comment">// false here, so the window has NOT expired and the count carries over.</span>
<a id="L28"></a><span class="ln">  28</span>      <span class="hljs-keyword">let</span> decideAt <span class="hljs-symbol">=</span> now <span class="hljs-symbol">-</span> policy.<span class="hljs-title">ResetWindow</span> <span class="hljs-symbol">+</span> policy.<span class="hljs-title">ResetWindow</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-title">RestartPolicy</span>.decide policy state decideAt
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-symbol">|&gt;</span> fst
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;exactly at the reset-window edge, restart count 2 -&gt; 3, not reset to 1&quot;</span>
<a id="L32"></a><span class="ln">  32</span>        (<span class="hljs-title">RestartPolicy</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Restart</span>(<span class="hljs-title">RestartPolicy</span>.nextBackoff policy <span class="hljs-number">3</span>))
<a id="L33"></a><span class="ln">  33</span>  
<a id="L34"></a><span class="ln">  34</span>    testCase <span class="hljs-string">&quot;WHY — resetWindow_one_tick_past_boundary_resets — a restart just past the window edge must reset the count&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L35"></a><span class="ln">  35</span>      <span class="hljs-keyword">let</span> state <span class="hljs-symbol">:</span> <span class="hljs-title">RestartPolicy</span>.<span class="hljs-title">State</span> <span class="hljs-symbol">=</span> { <span class="hljs-title">RestartCount</span> <span class="hljs-symbol">=</span> <span class="hljs-number">2</span>; <span class="hljs-title">LastRestartAt</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> (now <span class="hljs-symbol">-</span> policy.<span class="hljs-title">ResetWindow</span>); <span class="hljs-title">WindowStart</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> (now <span class="hljs-symbol">-</span> policy.<span class="hljs-title">ResetWindow</span>) }
<a id="L36"></a><span class="ln">  36</span>      <span class="hljs-keyword">let</span> decideAt <span class="hljs-symbol">=</span> now <span class="hljs-symbol">-</span> policy.<span class="hljs-title">ResetWindow</span> <span class="hljs-symbol">+</span> policy.<span class="hljs-title">ResetWindow</span> <span class="hljs-symbol">+</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromTicks</span> <span class="hljs-number">1L</span>
<a id="L37"></a><span class="ln">  37</span>      <span class="hljs-title">RestartPolicy</span>.decide policy state decideAt
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-symbol">|&gt;</span> fst
<a id="L39"></a><span class="ln">  39</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;one tick past the reset-window edge, the count must reset and restart as if fresh&quot;</span>
<a id="L40"></a><span class="ln">  40</span>        (<span class="hljs-title">RestartPolicy</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Restart</span>(<span class="hljs-title">RestartPolicy</span>.nextBackoff policy <span class="hljs-number">1</span>))
<a id="L41"></a><span class="ln">  41</span>  
<a id="L42"></a><span class="ln">  42</span>    <span class="hljs-comment">// ── StartupCrashWindow: `&lt;=` not `&lt;` ────────────────────────────────────</span>
<a id="L43"></a><span class="ln">  43</span>  
<a id="L44"></a><span class="ln">  44</span>    testCase <span class="hljs-string">&quot;WHY — startupCrashWindow_exactly_at_boundary_is_startup_crash — a crash exactly at the startup window edge is still a startup crash&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L45"></a><span class="ln">  45</span>      <span class="hljs-keyword">let</span> s0 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.emptyState
<a id="L46"></a><span class="ln">  46</span>      <span class="hljs-keyword">let</span> _, s1 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide policy s0 now
<a id="L47"></a><span class="ln">  47</span>      <span class="hljs-comment">// s1.LastRestartAt = now. Deciding exactly StartupCrashWindow later must</span>
<a id="L48"></a><span class="ln">  48</span>      <span class="hljs-comment">// still be classified as a startup crash (isStartupCrash uses `&lt;=`).</span>
<a id="L49"></a><span class="ln">  49</span>      <span class="hljs-keyword">let</span> decideAt <span class="hljs-symbol">=</span> now <span class="hljs-symbol">+</span> policy.<span class="hljs-title">StartupCrashWindow</span>
<a id="L50"></a><span class="ln">  50</span>      <span class="hljs-keyword">let</span> real, _ <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide policy s1 decideAt
<a id="L51"></a><span class="ln">  51</span>      real
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;exactly at the startup-crash-window edge, the 4x circuit-breaker backoff applies&quot;</span>
<a id="L53"></a><span class="ln">  53</span>        (<span class="hljs-title">RestartPolicy</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Restart</span>(<span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromMilliseconds</span>(policy.<span class="hljs-title">BackoffBase</span>.<span class="hljs-title">TotalMilliseconds</span> <span class="hljs-symbol">*</span> <span class="hljs-number">4.0</span>)))
<a id="L54"></a><span class="ln">  54</span>  
<a id="L55"></a><span class="ln">  55</span>    testCase <span class="hljs-string">&quot;WHY — startupCrashWindow_one_tick_past_boundary_is_not_startup_crash — a crash just past the startup window edge is an ordinary crash&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-keyword">let</span> s0 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.emptyState
<a id="L57"></a><span class="ln">  57</span>      <span class="hljs-keyword">let</span> _, s1 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide policy s0 now
<a id="L58"></a><span class="ln">  58</span>      <span class="hljs-keyword">let</span> decideAt <span class="hljs-symbol">=</span> now <span class="hljs-symbol">+</span> policy.<span class="hljs-title">StartupCrashWindow</span> <span class="hljs-symbol">+</span> <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">FromTicks</span> <span class="hljs-number">1L</span>
<a id="L59"></a><span class="ln">  59</span>      <span class="hljs-keyword">let</span> real, _ <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide policy s1 decideAt
<a id="L60"></a><span class="ln">  60</span>      real
<a id="L61"></a><span class="ln">  61</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;one tick past the startup-crash-window edge, ordinary exponential backoff applies (restart 2 = 2s)&quot;</span>
<a id="L62"></a><span class="ln">  62</span>        (<span class="hljs-title">RestartPolicy</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">Restart</span>(<span class="hljs-title">RestartPolicy</span>.nextBackoff policy <span class="hljs-number">2</span>))
<a id="L63"></a><span class="ln">  63</span>  
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-comment">// ── Startup-crash ceiling: min policy.StartupCrashMaxRestarts policy.MaxRestarts ──</span>
<a id="L65"></a><span class="ln">  65</span>  
<a id="L66"></a><span class="ln">  66</span>    testCase <span class="hljs-string">&quot;WHY — startupCrashCeiling_uses_min_of_both_limits — a startup ceiling ABOVE MaxRestarts must not raise the limit&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-comment">// If the effective max were just StartupCrashMaxRestarts (dropping the</span>
<a id="L68"></a><span class="ln">  68</span>      <span class="hljs-comment">// `min`), this would give up at 10; the real ceiling must still be capped</span>
<a id="L69"></a><span class="ln">  69</span>      <span class="hljs-comment">// to MaxRestarts (5) since the policy&#39;s ordinary limit is lower.</span>
<a id="L70"></a><span class="ln">  70</span>      <span class="hljs-keyword">let</span> lenientPolicy <span class="hljs-symbol">=</span> { policy <span class="hljs-keyword">with</span> <span class="hljs-title">StartupCrashMaxRestarts</span> <span class="hljs-symbol">=</span> <span class="hljs-number">10</span> }
<a id="L71"></a><span class="ln">  71</span>      <span class="hljs-keyword">let</span> s0 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.emptyState
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-keyword">let</span> _, s1 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide lenientPolicy s0 now
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-keyword">let</span> _, s2 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide lenientPolicy s1 (now.<span class="hljs-title">AddSeconds</span> <span class="hljs-number">1.0</span>)
<a id="L74"></a><span class="ln">  74</span>      <span class="hljs-keyword">let</span> _, s3 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide lenientPolicy s2 (now.<span class="hljs-title">AddSeconds</span> <span class="hljs-number">2.0</span>)
<a id="L75"></a><span class="ln">  75</span>      <span class="hljs-keyword">let</span> _, s4 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide lenientPolicy s3 (now.<span class="hljs-title">AddSeconds</span> <span class="hljs-number">3.0</span>)
<a id="L76"></a><span class="ln">  76</span>      <span class="hljs-keyword">let</span> _, s5 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide lenientPolicy s4 (now.<span class="hljs-title">AddSeconds</span> <span class="hljs-number">4.0</span>)
<a id="L77"></a><span class="ln">  77</span>      <span class="hljs-keyword">let</span> real, _ <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide lenientPolicy s5 (now.<span class="hljs-title">AddSeconds</span> <span class="hljs-number">5.0</span>)
<a id="L78"></a><span class="ln">  78</span>      real
<a id="L79"></a><span class="ln">  79</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;the 6th rapid crash must give up at min(10, MaxRestarts=5) = 5, not 10&quot;</span>
<a id="L80"></a><span class="ln">  80</span>        (<span class="hljs-title">RestartPolicy</span>.<span class="hljs-title">Decision</span>.<span class="hljs-title">GiveUp</span>(<span class="hljs-title">SageFsError</span>.<span class="hljs-title">RestartLimitExceeded</span>(<span class="hljs-number">5</span>, policy.<span class="hljs-title">ResetWindow</span>.<span class="hljs-title">TotalMinutes</span>)))
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>    <span class="hljs-comment">// ── nextBackoff exponent cap: min restartCount 20 ───────────────────────</span>
<a id="L83"></a><span class="ln">  83</span>  
<a id="L84"></a><span class="ln">  84</span>    testCase <span class="hljs-string">&quot;WHY — nextBackoff_exponent_capped_at_20_beyond_20 — restart counts beyond 20 must not overflow the exponent&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L85"></a><span class="ln">  85</span>      (<span class="hljs-title">RestartPolicy</span>.nextBackoff policy <span class="hljs-number">20</span>, <span class="hljs-title">RestartPolicy</span>.nextBackoff policy <span class="hljs-number">21</span>, <span class="hljs-title">RestartPolicy</span>.nextBackoff policy <span class="hljs-number">1000</span>)
<a id="L86"></a><span class="ln">  86</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;restart counts 20, 21 and 1000 must all compute the SAME capped backoff (BackoffMax, since 2^19 already exceeds it)&quot;</span>
<a id="L87"></a><span class="ln">  87</span>        (policy.<span class="hljs-title">BackoffMax</span>, policy.<span class="hljs-title">BackoffMax</span>, policy.<span class="hljs-title">BackoffMax</span>)
<a id="L88"></a><span class="ln">  88</span>  
<a id="L89"></a><span class="ln">  89</span>    testCase <span class="hljs-string">&quot;WHY — nextBackoff_negative_restartCount_returns_base — a negative count must not be treated as a positive exponent&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L90"></a><span class="ln">  90</span>      <span class="hljs-title">RestartPolicy</span>.nextBackoff policy <span class="hljs-symbol">-</span><span class="hljs-number">5</span>
<a id="L91"></a><span class="ln">  91</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;a negative restart count must fall into the `&lt;= 0` branch and return BackoffBase&quot;</span> policy.<span class="hljs-title">BackoffBase</span>
<a id="L92"></a><span class="ln">  92</span>  
<a id="L93"></a><span class="ln">  93</span>    <span class="hljs-comment">// ── WindowStart is set once, then preserved ─────────────────────────────</span>
<a id="L94"></a><span class="ln">  94</span>  
<a id="L95"></a><span class="ln">  95</span>    testCase <span class="hljs-string">&quot;WHY — windowStart_set_on_first_restart_then_preserved — WindowStart must anchor to the FIRST restart, not update on every restart&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L96"></a><span class="ln">  96</span>      <span class="hljs-keyword">let</span> _, s1 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide policy <span class="hljs-title">RestartPolicy</span>.emptyState now
<a id="L97"></a><span class="ln">  97</span>      <span class="hljs-keyword">let</span> _, s2 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide policy s1 (now.<span class="hljs-title">AddSeconds</span> <span class="hljs-number">1.0</span>)
<a id="L98"></a><span class="ln">  98</span>      <span class="hljs-keyword">let</span> _, s3 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide policy s2 (now.<span class="hljs-title">AddSeconds</span> <span class="hljs-number">2.0</span>)
<a id="L99"></a><span class="ln">  99</span>      s3.<span class="hljs-title">WindowStart</span>
<a id="L100"></a><span class="ln"> 100</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;WindowStart must still be the time of the FIRST restart (now), not the third&quot;</span> (<span class="hljs-title">Some</span> now)
<a id="L101"></a><span class="ln"> 101</span>  
<a id="L102"></a><span class="ln"> 102</span>    testCase <span class="hljs-string">&quot;WHY — lastRestartAt_updates_on_every_restart — LastRestartAt must track the MOST RECENT restart, not the first&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L103"></a><span class="ln"> 103</span>      <span class="hljs-keyword">let</span> _, s1 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide policy <span class="hljs-title">RestartPolicy</span>.emptyState now
<a id="L104"></a><span class="ln"> 104</span>      <span class="hljs-keyword">let</span> _, s2 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide policy s1 (now.<span class="hljs-title">AddSeconds</span> <span class="hljs-number">1.0</span>)
<a id="L105"></a><span class="ln"> 105</span>      <span class="hljs-keyword">let</span> decideAt <span class="hljs-symbol">=</span> now.<span class="hljs-title">AddSeconds</span> <span class="hljs-number">2.0</span>
<a id="L106"></a><span class="ln"> 106</span>      <span class="hljs-keyword">let</span> _, s3 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide policy s2 decideAt
<a id="L107"></a><span class="ln"> 107</span>      s3.<span class="hljs-title">LastRestartAt</span>
<a id="L108"></a><span class="ln"> 108</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;LastRestartAt must be the time of the MOST RECENT decide call&quot;</span> (<span class="hljs-title">Some</span> decideAt)
<a id="L109"></a><span class="ln"> 109</span>  
<a id="L110"></a><span class="ln"> 110</span>    <span class="hljs-comment">// ── RestartCount increments by exactly 1 ────────────────────────────────</span>
<a id="L111"></a><span class="ln"> 111</span>  
<a id="L112"></a><span class="ln"> 112</span>    testCase <span class="hljs-string">&quot;WHY — restartCount_increments_by_exactly_one — the count must not skip or double-count&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> () <span class="hljs-symbol">-&gt;</span>
<a id="L113"></a><span class="ln"> 113</span>      <span class="hljs-keyword">let</span> _, s1 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide policy <span class="hljs-title">RestartPolicy</span>.emptyState now
<a id="L114"></a><span class="ln"> 114</span>      <span class="hljs-keyword">let</span> _, s2 <span class="hljs-symbol">=</span> <span class="hljs-title">RestartPolicy</span>.decide policy s1 (now.<span class="hljs-title">AddSeconds</span> <span class="hljs-number">1.0</span>)
<a id="L115"></a><span class="ln"> 115</span>      (s1.<span class="hljs-title">RestartCount</span>, s2.<span class="hljs-title">RestartCount</span>)
<a id="L116"></a><span class="ln"> 116</span>      <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;restart counts after 1 and 2 decisions must be exactly 1 and 2&quot;</span> (<span class="hljs-number">1</span>, <span class="hljs-number">2</span>)
<a id="L117"></a><span class="ln"> 117</span>  ]
<a id="L118"></a><span class="ln"> 118</span>  
</pre></body></html>