<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs.Tests/ManifestBackupRecoveryTests.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs.Tests/ManifestBackupRecoveryTests.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Tests</span>.<span class="hljs-title">ManifestBackupRecoveryTests</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">Expecto</span>.<span class="hljs-title">Flip</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>.<span class="hljs-title">ManifestTypes</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">Features</span>
<a id="L9"></a><span class="ln">   9</span>  
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// Create minimal test manifest data with a unique timestamp.</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> testData (ts<span class="hljs-symbol">:</span> int64) <span class="hljs-symbol">=</span>
<a id="L12"></a><span class="ln">  12</span>    <span class="hljs-keyword">let</span> created <span class="hljs-symbol">=</span> <span class="hljs-title">DateTimeOffset</span>(<span class="hljs-number">2025</span>, <span class="hljs-number">6</span>, <span class="hljs-number">1</span>, <span class="hljs-number">12</span>, <span class="hljs-number">0</span>, <span class="hljs-number">0</span>, <span class="hljs-title">TimeSpan</span>.<span class="hljs-title">Zero</span>)
<a id="L13"></a><span class="ln">  13</span>    {
<a id="L14"></a><span class="ln">  14</span>      <span class="hljs-title">Entries</span> <span class="hljs-symbol">=</span> [
<a id="L15"></a><span class="ln">  15</span>        {
<a id="L16"></a><span class="ln">  16</span>          <span class="hljs-title">SessionId</span> <span class="hljs-symbol">=</span> sprintf <span class="hljs-string">&quot;test-session-%d&quot;</span> ts
<a id="L17"></a><span class="ln">  17</span>          <span class="hljs-title">Projects</span> <span class="hljs-symbol">=</span> [ <span class="hljs-string">&quot;TestProj.fsproj&quot;</span> ]
<a id="L18"></a><span class="ln">  18</span>          <span class="hljs-title">WorkingDir</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;C:\\Code\\Test&quot;</span>
<a id="L19"></a><span class="ln">  19</span>          <span class="hljs-title">CreatedAt</span> <span class="hljs-symbol">=</span> created
<a id="L20"></a><span class="ln">  20</span>          <span class="hljs-title">StoppedAt</span> <span class="hljs-symbol">=</span> <span class="hljs-title">None</span>
<a id="L21"></a><span class="ln">  21</span>        }
<a id="L22"></a><span class="ln">  22</span>      ]
<a id="L23"></a><span class="ln">  23</span>      <span class="hljs-title">ActiveSessionId</span> <span class="hljs-symbol">=</span> <span class="hljs-title">Some</span> (sprintf <span class="hljs-string">&quot;test-session-%d&quot;</span> ts)
<a id="L24"></a><span class="ln">  24</span>      <span class="hljs-title">CreatedAtMs</span> <span class="hljs-symbol">=</span> ts
<a id="L25"></a><span class="ln">  25</span>    }
<a id="L26"></a><span class="ln">  26</span>  
<a id="L27"></a><span class="ln">  27</span>  <span class="hljs-comment">/// Create a temp directory for a single test, returning the path.</span>
<a id="L28"></a><span class="ln">  28</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> withTempDir (f<span class="hljs-symbol">:</span> string <span class="hljs-symbol">-&gt;</span> unit) <span class="hljs-symbol">=</span>
<a id="L29"></a><span class="ln">  29</span>    <span class="hljs-keyword">let</span> dir <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(<span class="hljs-title">Path</span>.<span class="hljs-title">GetTempPath</span>(), sprintf <span class="hljs-string">&quot;sagefs-bak-%s&quot;</span> (<span class="hljs-title">Guid</span>.<span class="hljs-title">NewGuid</span>().<span class="hljs-title">ToString</span>(<span class="hljs-string">&quot;N&quot;</span>)))
<a id="L30"></a><span class="ln">  30</span>    <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span>(dir) <span class="hljs-symbol">|&gt;</span> ignore
<a id="L31"></a><span class="ln">  31</span>    <span class="hljs-keyword">try</span> f dir
<a id="L32"></a><span class="ln">  32</span>    <span class="hljs-keyword">finally</span>
<a id="L33"></a><span class="ln">  33</span>      <span class="hljs-keyword">try</span> <span class="hljs-title">Directory</span>.<span class="hljs-title">Delete</span>(dir, <span class="hljs-literal">true</span>) <span class="hljs-keyword">with</span> _ <span class="hljs-symbol">-&gt;</span> ()
<a id="L34"></a><span class="ln">  34</span>  
<a id="L35"></a><span class="ln">  35</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> manifestPath dir <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, <span class="hljs-string">&quot;daemon.sagefm&quot;</span>)
<a id="L36"></a><span class="ln">  36</span>  <span class="hljs-keyword">let</span> <span class="hljs-keyword">private</span> bakPath dir <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dir, <span class="hljs-string">&quot;daemon.sagefm.bak&quot;</span>)
<a id="L37"></a><span class="ln">  37</span>  
<a id="L38"></a><span class="ln">  38</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L39"></a><span class="ln">  39</span>  <span class="hljs-keyword">let</span> manifestBackupSaveTests <span class="hljs-symbol">=</span> testList <span class="hljs-string">&quot;Manifest Backup/Save&quot;</span> [
<a id="L40"></a><span class="ln">  40</span>  
<a id="L41"></a><span class="ln">  41</span>    testCase <span class="hljs-string">&quot;save creates .sagefm file&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L42"></a><span class="ln">  42</span>      withTempDir (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L43"></a><span class="ln">  43</span>        <span class="hljs-keyword">let</span> data <span class="hljs-symbol">=</span> testData <span class="hljs-number">1000L</span>
<a id="L44"></a><span class="ln">  44</span>        <span class="hljs-title">ManifestFile</span>.save dir data <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.isOk <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;save should succeed&quot;</span>
<a id="L45"></a><span class="ln">  45</span>        <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span>(manifestPath dir) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;manifest file should exist&quot;</span>
<a id="L46"></a><span class="ln">  46</span>      )
<a id="L47"></a><span class="ln">  47</span>  
<a id="L48"></a><span class="ln">  48</span>    testCase <span class="hljs-string">&quot;second save creates .sagefm.bak from previous&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L49"></a><span class="ln">  49</span>      withTempDir (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L50"></a><span class="ln">  50</span>        <span class="hljs-keyword">let</span> data1 <span class="hljs-symbol">=</span> testData <span class="hljs-number">1001L</span>
<a id="L51"></a><span class="ln">  51</span>        <span class="hljs-keyword">let</span> data2 <span class="hljs-symbol">=</span> testData <span class="hljs-number">1002L</span>
<a id="L52"></a><span class="ln">  52</span>        <span class="hljs-title">ManifestFile</span>.save dir data1 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L53"></a><span class="ln">  53</span>        <span class="hljs-title">ManifestFile</span>.save dir data2 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L54"></a><span class="ln">  54</span>        <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span>(bakPath dir) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;.bak should exist after second save&quot;</span>
<a id="L55"></a><span class="ln">  55</span>      )
<a id="L56"></a><span class="ln">  56</span>  
<a id="L57"></a><span class="ln">  57</span>    testCase <span class="hljs-string">&quot;.bak content matches previous .sagefm content&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L58"></a><span class="ln">  58</span>      withTempDir (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L59"></a><span class="ln">  59</span>        <span class="hljs-keyword">let</span> data1 <span class="hljs-symbol">=</span> testData <span class="hljs-number">2001L</span>
<a id="L60"></a><span class="ln">  60</span>        <span class="hljs-keyword">let</span> data2 <span class="hljs-symbol">=</span> testData <span class="hljs-number">2002L</span>
<a id="L61"></a><span class="ln">  61</span>        <span class="hljs-title">ManifestFile</span>.save dir data1 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L62"></a><span class="ln">  62</span>        <span class="hljs-keyword">let</span> primaryBytesBeforeSecondSave <span class="hljs-symbol">=</span> <span class="hljs-title">File</span>.<span class="hljs-title">ReadAllBytes</span>(manifestPath dir)
<a id="L63"></a><span class="ln">  63</span>        <span class="hljs-title">ManifestFile</span>.save dir data2 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L64"></a><span class="ln">  64</span>        <span class="hljs-keyword">let</span> bakBytes <span class="hljs-symbol">=</span> <span class="hljs-title">File</span>.<span class="hljs-title">ReadAllBytes</span>(bakPath dir)
<a id="L65"></a><span class="ln">  65</span>        bakBytes <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;.bak should be byte-identical to previous primary&quot;</span> primaryBytesBeforeSecondSave
<a id="L66"></a><span class="ln">  66</span>      )
<a id="L67"></a><span class="ln">  67</span>  
<a id="L68"></a><span class="ln">  68</span>    testCase <span class="hljs-string">&quot;first save to new directory skips .bak creation&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L69"></a><span class="ln">  69</span>      withTempDir (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L70"></a><span class="ln">  70</span>        <span class="hljs-keyword">let</span> data <span class="hljs-symbol">=</span> testData <span class="hljs-number">3001L</span>
<a id="L71"></a><span class="ln">  71</span>        <span class="hljs-title">ManifestFile</span>.save dir data <span class="hljs-symbol">|&gt;</span> ignore
<a id="L72"></a><span class="ln">  72</span>        <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span>(bakPath dir) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;.bak should not exist after first save&quot;</span>
<a id="L73"></a><span class="ln">  73</span>      )
<a id="L74"></a><span class="ln">  74</span>  
<a id="L75"></a><span class="ln">  75</span>    testCase <span class="hljs-string">&quot;save with read-only .bak still succeeds (best-effort)&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L76"></a><span class="ln">  76</span>      withTempDir (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L77"></a><span class="ln">  77</span>        <span class="hljs-keyword">let</span> data1 <span class="hljs-symbol">=</span> testData <span class="hljs-number">4001L</span>
<a id="L78"></a><span class="ln">  78</span>        <span class="hljs-keyword">let</span> data2 <span class="hljs-symbol">=</span> testData <span class="hljs-number">4002L</span>
<a id="L79"></a><span class="ln">  79</span>        <span class="hljs-title">ManifestFile</span>.save dir data1 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L80"></a><span class="ln">  80</span>        <span class="hljs-comment">// Create a read-only .bak to simulate IO error on backup</span>
<a id="L81"></a><span class="ln">  81</span>        <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllBytes</span>(bakPath dir, [<span class="hljs-symbol">|</span> <span class="hljs-number">0uy</span> <span class="hljs-symbol">|</span>])
<a id="L82"></a><span class="ln">  82</span>        <span class="hljs-title">File</span>.<span class="hljs-title">SetAttributes</span>(bakPath dir, <span class="hljs-title">FileAttributes</span>.<span class="hljs-title">ReadOnly</span>)
<a id="L83"></a><span class="ln">  83</span>        <span class="hljs-keyword">try</span>
<a id="L84"></a><span class="ln">  84</span>          <span class="hljs-comment">// On Windows, File.Copy with overwrite=true can fail on read-only targets;</span>
<a id="L85"></a><span class="ln">  85</span>          <span class="hljs-comment">// the save should still succeed because backup is best-effort</span>
<a id="L86"></a><span class="ln">  86</span>          <span class="hljs-keyword">let</span> result <span class="hljs-symbol">=</span> <span class="hljs-title">ManifestFile</span>.save dir data2
<a id="L87"></a><span class="ln">  87</span>          result <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Result</span>.isOk <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isTrue <span class="hljs-string">&quot;save should succeed even if .bak write fails&quot;</span>
<a id="L88"></a><span class="ln">  88</span>        <span class="hljs-keyword">finally</span>
<a id="L89"></a><span class="ln">  89</span>          <span class="hljs-comment">// Clean up read-only attribute so temp dir deletion works</span>
<a id="L90"></a><span class="ln">  90</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span>(bakPath dir) <span class="hljs-keyword">with</span>
<a id="L91"></a><span class="ln">  91</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">File</span>.<span class="hljs-title">SetAttributes</span>(bakPath dir, <span class="hljs-title">FileAttributes</span>.<span class="hljs-title">Normal</span>)
<a id="L92"></a><span class="ln">  92</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L93"></a><span class="ln">  93</span>      )
<a id="L94"></a><span class="ln">  94</span>  ]
<a id="L95"></a><span class="ln">  95</span>  
<a id="L96"></a><span class="ln">  96</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L97"></a><span class="ln">  97</span>  <span class="hljs-keyword">let</span> manifestBackupLoadTests <span class="hljs-symbol">=</span> testList <span class="hljs-string">&quot;Manifest Backup/Load&quot;</span> [
<a id="L98"></a><span class="ln">  98</span>  
<a id="L99"></a><span class="ln">  99</span>    testCase <span class="hljs-string">&quot;load from valid primary returns (data, Primary)&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L100"></a><span class="ln"> 100</span>      withTempDir (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L101"></a><span class="ln"> 101</span>        <span class="hljs-keyword">let</span> data <span class="hljs-symbol">=</span> testData <span class="hljs-number">5001L</span>
<a id="L102"></a><span class="ln"> 102</span>        <span class="hljs-title">ManifestFile</span>.save dir data <span class="hljs-symbol">|&gt;</span> ignore
<a id="L103"></a><span class="ln"> 103</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">ManifestFile</span>.load dir <span class="hljs-keyword">with</span>
<a id="L104"></a><span class="ln"> 104</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> (loaded, source) <span class="hljs-symbol">-&gt;</span>
<a id="L105"></a><span class="ln"> 105</span>          source <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;source should be Primary&quot;</span> <span class="hljs-title">ManifestSource</span>.<span class="hljs-title">Primary</span>
<a id="L106"></a><span class="ln"> 106</span>          loaded.<span class="hljs-title">CreatedAtMs</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;timestamp preserved&quot;</span> <span class="hljs-number">5001L</span>
<a id="L107"></a><span class="ln"> 107</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;Expected Ok, got Error: %A&quot;</span> e
<a id="L108"></a><span class="ln"> 108</span>      )
<a id="L109"></a><span class="ln"> 109</span>  
<a id="L110"></a><span class="ln"> 110</span>    testCase <span class="hljs-string">&quot;load from corrupt primary falls back to valid backup&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L111"></a><span class="ln"> 111</span>      withTempDir (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L112"></a><span class="ln"> 112</span>        <span class="hljs-keyword">let</span> data1 <span class="hljs-symbol">=</span> testData <span class="hljs-number">6001L</span>
<a id="L113"></a><span class="ln"> 113</span>        <span class="hljs-keyword">let</span> data2 <span class="hljs-symbol">=</span> testData <span class="hljs-number">6002L</span>
<a id="L114"></a><span class="ln"> 114</span>        <span class="hljs-title">ManifestFile</span>.save dir data1 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L115"></a><span class="ln"> 115</span>        <span class="hljs-title">ManifestFile</span>.save dir data2 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L116"></a><span class="ln"> 116</span>        <span class="hljs-comment">// Corrupt the primary</span>
<a id="L117"></a><span class="ln"> 117</span>        <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllBytes</span>(manifestPath dir, [<span class="hljs-symbol">|</span> <span class="hljs-number">0uy</span>; <span class="hljs-number">0uy</span>; <span class="hljs-number">0uy</span>; <span class="hljs-number">0uy</span> <span class="hljs-symbol">|</span>])
<a id="L118"></a><span class="ln"> 118</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">ManifestFile</span>.load dir <span class="hljs-keyword">with</span>
<a id="L119"></a><span class="ln"> 119</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> (loaded, source) <span class="hljs-symbol">-&gt;</span>
<a id="L120"></a><span class="ln"> 120</span>          source <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;source should be Backup&quot;</span> <span class="hljs-title">ManifestSource</span>.<span class="hljs-title">Backup</span>
<a id="L121"></a><span class="ln"> 121</span>          loaded.<span class="hljs-title">CreatedAtMs</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;should recover data1 from backup&quot;</span> <span class="hljs-number">6001L</span>
<a id="L122"></a><span class="ln"> 122</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;Expected Ok from backup, got Error: %A&quot;</span> e
<a id="L123"></a><span class="ln"> 123</span>      )
<a id="L124"></a><span class="ln"> 124</span>  
<a id="L125"></a><span class="ln"> 125</span>    testCase <span class="hljs-string">&quot;load from missing primary + valid backup returns (data, Backup)&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L126"></a><span class="ln"> 126</span>      withTempDir (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L127"></a><span class="ln"> 127</span>        <span class="hljs-keyword">let</span> data1 <span class="hljs-symbol">=</span> testData <span class="hljs-number">7001L</span>
<a id="L128"></a><span class="ln"> 128</span>        <span class="hljs-keyword">let</span> data2 <span class="hljs-symbol">=</span> testData <span class="hljs-number">7002L</span>
<a id="L129"></a><span class="ln"> 129</span>        <span class="hljs-title">ManifestFile</span>.save dir data1 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L130"></a><span class="ln"> 130</span>        <span class="hljs-title">ManifestFile</span>.save dir data2 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L131"></a><span class="ln"> 131</span>        <span class="hljs-comment">// Delete primary, keep backup</span>
<a id="L132"></a><span class="ln"> 132</span>        <span class="hljs-title">File</span>.<span class="hljs-title">Delete</span>(manifestPath dir)
<a id="L133"></a><span class="ln"> 133</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">ManifestFile</span>.load dir <span class="hljs-keyword">with</span>
<a id="L134"></a><span class="ln"> 134</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> (loaded, source) <span class="hljs-symbol">-&gt;</span>
<a id="L135"></a><span class="ln"> 135</span>          source <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;source should be Backup&quot;</span> <span class="hljs-title">ManifestSource</span>.<span class="hljs-title">Backup</span>
<a id="L136"></a><span class="ln"> 136</span>          loaded.<span class="hljs-title">CreatedAtMs</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;should recover data1 from backup&quot;</span> <span class="hljs-number">7001L</span>
<a id="L137"></a><span class="ln"> 137</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;Expected Ok from backup, got Error: %A&quot;</span> e
<a id="L138"></a><span class="ln"> 138</span>      )
<a id="L139"></a><span class="ln"> 139</span>  
<a id="L140"></a><span class="ln"> 140</span>    testCase <span class="hljs-string">&quot;load from missing primary + missing backup returns NotFound&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L141"></a><span class="ln"> 141</span>      withTempDir (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L142"></a><span class="ln"> 142</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">ManifestFile</span>.load dir <span class="hljs-keyword">with</span>
<a id="L143"></a><span class="ln"> 143</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> <span class="hljs-title">NotFound</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L144"></a><span class="ln"> 144</span>        <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;Expected NotFound, got %A&quot;</span> other
<a id="L145"></a><span class="ln"> 145</span>      )
<a id="L146"></a><span class="ln"> 146</span>  
<a id="L147"></a><span class="ln"> 147</span>    testCase <span class="hljs-string">&quot;load from corrupt primary + corrupt backup returns CorruptData&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L148"></a><span class="ln"> 148</span>      withTempDir (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L149"></a><span class="ln"> 149</span>        <span class="hljs-comment">// Write corrupt data to both primary and backup</span>
<a id="L150"></a><span class="ln"> 150</span>        <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllBytes</span>(manifestPath dir, [<span class="hljs-symbol">|</span> <span class="hljs-number">0x53uy</span>; <span class="hljs-number">0x46uy</span>; <span class="hljs-number">0x4Duy</span>; <span class="hljs-number">0x31uy</span>; <span class="hljs-number">0uy</span>; <span class="hljs-number">0uy</span> <span class="hljs-symbol">|</span>])
<a id="L151"></a><span class="ln"> 151</span>        <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllBytes</span>(bakPath dir, [<span class="hljs-symbol">|</span> <span class="hljs-number">0uy</span>; <span class="hljs-number">0uy</span>; <span class="hljs-number">0uy</span> <span class="hljs-symbol">|</span>])
<a id="L152"></a><span class="ln"> 152</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">ManifestFile</span>.load dir <span class="hljs-keyword">with</span>
<a id="L153"></a><span class="ln"> 153</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> (<span class="hljs-title">CorruptData</span> _) <span class="hljs-symbol">-&gt;</span> ()
<a id="L154"></a><span class="ln"> 154</span>        <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;Expected CorruptData, got %A&quot;</span> other
<a id="L155"></a><span class="ln"> 155</span>      )
<a id="L156"></a><span class="ln"> 156</span>  
<a id="L157"></a><span class="ln"> 157</span>    testCase <span class="hljs-string">&quot;load from corrupt primary + missing backup returns CorruptData&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L158"></a><span class="ln"> 158</span>      withTempDir (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L159"></a><span class="ln"> 159</span>        <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllBytes</span>(manifestPath dir, [<span class="hljs-symbol">|</span> <span class="hljs-number">0uy</span>; <span class="hljs-number">0uy</span>; <span class="hljs-number">0uy</span>; <span class="hljs-number">0uy</span> <span class="hljs-symbol">|</span>])
<a id="L160"></a><span class="ln"> 160</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">ManifestFile</span>.load dir <span class="hljs-keyword">with</span>
<a id="L161"></a><span class="ln"> 161</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> (<span class="hljs-title">CorruptData</span> _) <span class="hljs-symbol">-&gt;</span> ()
<a id="L162"></a><span class="ln"> 162</span>        <span class="hljs-symbol">|</span> other <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;Expected CorruptData, got %A&quot;</span> other
<a id="L163"></a><span class="ln"> 163</span>      )
<a id="L164"></a><span class="ln"> 164</span>  ]
<a id="L165"></a><span class="ln"> 165</span>  
<a id="L166"></a><span class="ln"> 166</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L167"></a><span class="ln"> 167</span>  <span class="hljs-keyword">let</span> manifestBackupRoundtripTests <span class="hljs-symbol">=</span> testList <span class="hljs-string">&quot;Manifest Backup/Roundtrip&quot;</span> [
<a id="L168"></a><span class="ln"> 168</span>  
<a id="L169"></a><span class="ln"> 169</span>    testCase <span class="hljs-string">&quot;save then load returns original data with Primary source&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L170"></a><span class="ln"> 170</span>      withTempDir (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L171"></a><span class="ln"> 171</span>        <span class="hljs-keyword">let</span> data <span class="hljs-symbol">=</span> testData <span class="hljs-number">8001L</span>
<a id="L172"></a><span class="ln"> 172</span>        <span class="hljs-title">ManifestFile</span>.save dir data <span class="hljs-symbol">|&gt;</span> ignore
<a id="L173"></a><span class="ln"> 173</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">ManifestFile</span>.load dir <span class="hljs-keyword">with</span>
<a id="L174"></a><span class="ln"> 174</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> (loaded, source) <span class="hljs-symbol">-&gt;</span>
<a id="L175"></a><span class="ln"> 175</span>          source <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;source&quot;</span> <span class="hljs-title">ManifestSource</span>.<span class="hljs-title">Primary</span>
<a id="L176"></a><span class="ln"> 176</span>          loaded.<span class="hljs-title">CreatedAtMs</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;timestamp&quot;</span> <span class="hljs-number">8001L</span>
<a id="L177"></a><span class="ln"> 177</span>          loaded.<span class="hljs-title">Entries</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.hasLength <span class="hljs-string">&quot;one entry&quot;</span> <span class="hljs-number">1</span>
<a id="L178"></a><span class="ln"> 178</span>          loaded.<span class="hljs-title">Entries</span>.[<span class="hljs-number">0</span>].<span class="hljs-title">SessionId</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;session id&quot;</span> <span class="hljs-string">&quot;test-session-8001&quot;</span>
<a id="L179"></a><span class="ln"> 179</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;Load failed: %A&quot;</span> e
<a id="L180"></a><span class="ln"> 180</span>      )
<a id="L181"></a><span class="ln"> 181</span>  
<a id="L182"></a><span class="ln"> 182</span>    testCase <span class="hljs-string">&quot;save twice then corrupt primary → load recovers first save from backup&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L183"></a><span class="ln"> 183</span>      withTempDir (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L184"></a><span class="ln"> 184</span>        <span class="hljs-keyword">let</span> data1 <span class="hljs-symbol">=</span> testData <span class="hljs-number">9001L</span>
<a id="L185"></a><span class="ln"> 185</span>        <span class="hljs-keyword">let</span> data2 <span class="hljs-symbol">=</span> testData <span class="hljs-number">9002L</span>
<a id="L186"></a><span class="ln"> 186</span>        <span class="hljs-title">ManifestFile</span>.save dir data1 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L187"></a><span class="ln"> 187</span>        <span class="hljs-title">ManifestFile</span>.save dir data2 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L188"></a><span class="ln"> 188</span>        <span class="hljs-comment">// .bak now holds data1, primary holds data2</span>
<a id="L189"></a><span class="ln"> 189</span>        <span class="hljs-comment">// Corrupt primary → should fall back to .bak (data1)</span>
<a id="L190"></a><span class="ln"> 190</span>        <span class="hljs-keyword">let</span> bytes <span class="hljs-symbol">=</span> <span class="hljs-title">File</span>.<span class="hljs-title">ReadAllBytes</span>(manifestPath dir)
<a id="L191"></a><span class="ln"> 191</span>        <span class="hljs-keyword">let</span> corrupted <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.copy bytes
<a id="L192"></a><span class="ln"> 192</span>        corrupted.[bytes.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>] <span class="hljs-symbol">&lt;-</span> corrupted.[bytes.<span class="hljs-title">Length</span> <span class="hljs-symbol">-</span> <span class="hljs-number">1</span>] <span class="hljs-symbol">^^^</span> <span class="hljs-number">0xFFuy</span>
<a id="L193"></a><span class="ln"> 193</span>        <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllBytes</span>(manifestPath dir, corrupted)
<a id="L194"></a><span class="ln"> 194</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">ManifestFile</span>.load dir <span class="hljs-keyword">with</span>
<a id="L195"></a><span class="ln"> 195</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> (loaded, source) <span class="hljs-symbol">-&gt;</span>
<a id="L196"></a><span class="ln"> 196</span>          source <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;source should be Backup&quot;</span> <span class="hljs-title">ManifestSource</span>.<span class="hljs-title">Backup</span>
<a id="L197"></a><span class="ln"> 197</span>          loaded.<span class="hljs-title">CreatedAtMs</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;should be data1 timestamp&quot;</span> <span class="hljs-number">9001L</span>
<a id="L198"></a><span class="ln"> 198</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;Expected backup recovery, got Error: %A&quot;</span> e
<a id="L199"></a><span class="ln"> 199</span>      )
<a id="L200"></a><span class="ln"> 200</span>  
<a id="L201"></a><span class="ln"> 201</span>    testCase <span class="hljs-string">&quot;multiple saves maintain only 1 backup generation&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L202"></a><span class="ln"> 202</span>      withTempDir (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L203"></a><span class="ln"> 203</span>        <span class="hljs-keyword">let</span> data1 <span class="hljs-symbol">=</span> testData <span class="hljs-number">10001L</span>
<a id="L204"></a><span class="ln"> 204</span>        <span class="hljs-keyword">let</span> data2 <span class="hljs-symbol">=</span> testData <span class="hljs-number">10002L</span>
<a id="L205"></a><span class="ln"> 205</span>        <span class="hljs-keyword">let</span> data3 <span class="hljs-symbol">=</span> testData <span class="hljs-number">10003L</span>
<a id="L206"></a><span class="ln"> 206</span>        <span class="hljs-title">ManifestFile</span>.save dir data1 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L207"></a><span class="ln"> 207</span>        <span class="hljs-title">ManifestFile</span>.save dir data2 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L208"></a><span class="ln"> 208</span>        <span class="hljs-title">ManifestFile</span>.save dir data3 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L209"></a><span class="ln"> 209</span>        <span class="hljs-comment">// .bak should be data2 (the previous save), not data1</span>
<a id="L210"></a><span class="ln"> 210</span>        <span class="hljs-keyword">let</span> bakBytes <span class="hljs-symbol">=</span> <span class="hljs-title">File</span>.<span class="hljs-title">ReadAllBytes</span>(bakPath dir)
<a id="L211"></a><span class="ln"> 211</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">ManifestReader</span>.read bakBytes <span class="hljs-keyword">with</span>
<a id="L212"></a><span class="ln"> 212</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> bakData <span class="hljs-symbol">-&gt;</span>
<a id="L213"></a><span class="ln"> 213</span>          bakData.<span class="hljs-title">CreatedAtMs</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;.bak should be data2&quot;</span> <span class="hljs-number">10002L</span>
<a id="L214"></a><span class="ln"> 214</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;Failed to read .bak: %s&quot;</span> e
<a id="L215"></a><span class="ln"> 215</span>        <span class="hljs-comment">// Verify no .bak.bak or other multi-generation files</span>
<a id="L216"></a><span class="ln"> 216</span>        <span class="hljs-keyword">let</span> bakBakPath <span class="hljs-symbol">=</span> bakPath dir <span class="hljs-symbol">+</span> <span class="hljs-string">&quot;.bak&quot;</span>
<a id="L217"></a><span class="ln"> 217</span>        <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span>(bakBakPath) <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.isFalse <span class="hljs-string">&quot;no multi-generation backups&quot;</span>
<a id="L218"></a><span class="ln"> 218</span>      )
<a id="L219"></a><span class="ln"> 219</span>  ]
<a id="L220"></a><span class="ln"> 220</span>  
<a id="L221"></a><span class="ln"> 221</span>  [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Tests</span><span class="hljs-symbol">&gt;</span>]
<a id="L222"></a><span class="ln"> 222</span>  <span class="hljs-keyword">let</span> manifestBackupCrcTests <span class="hljs-symbol">=</span> testList <span class="hljs-string">&quot;Manifest Backup/CRC&quot;</span> [
<a id="L223"></a><span class="ln"> 223</span>  
<a id="L224"></a><span class="ln"> 224</span>    testCase <span class="hljs-string">&quot;backup file passes CRC validation&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L225"></a><span class="ln"> 225</span>      withTempDir (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L226"></a><span class="ln"> 226</span>        <span class="hljs-keyword">let</span> data1 <span class="hljs-symbol">=</span> testData <span class="hljs-number">11001L</span>
<a id="L227"></a><span class="ln"> 227</span>        <span class="hljs-keyword">let</span> data2 <span class="hljs-symbol">=</span> testData <span class="hljs-number">11002L</span>
<a id="L228"></a><span class="ln"> 228</span>        <span class="hljs-title">ManifestFile</span>.save dir data1 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L229"></a><span class="ln"> 229</span>        <span class="hljs-title">ManifestFile</span>.save dir data2 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L230"></a><span class="ln"> 230</span>        <span class="hljs-keyword">let</span> bakBytes <span class="hljs-symbol">=</span> <span class="hljs-title">File</span>.<span class="hljs-title">ReadAllBytes</span>(bakPath dir)
<a id="L231"></a><span class="ln"> 231</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">ManifestReader</span>.read bakBytes <span class="hljs-keyword">with</span>
<a id="L232"></a><span class="ln"> 232</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> bakData <span class="hljs-symbol">-&gt;</span>
<a id="L233"></a><span class="ln"> 233</span>          bakData.<span class="hljs-title">CreatedAtMs</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;backup data readable&quot;</span> <span class="hljs-number">11001L</span>
<a id="L234"></a><span class="ln"> 234</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;Backup CRC validation failed: %s&quot;</span> e
<a id="L235"></a><span class="ln"> 235</span>      )
<a id="L236"></a><span class="ln"> 236</span>  
<a id="L237"></a><span class="ln"> 237</span>    testCase <span class="hljs-string">&quot;corrupting 1 byte in primary triggers backup fallback&quot;</span> <span class="hljs-symbol">&lt;|</span> <span class="hljs-keyword">fun</span> _ <span class="hljs-symbol">-&gt;</span>
<a id="L238"></a><span class="ln"> 238</span>      withTempDir (<span class="hljs-keyword">fun</span> dir <span class="hljs-symbol">-&gt;</span>
<a id="L239"></a><span class="ln"> 239</span>        <span class="hljs-keyword">let</span> data1 <span class="hljs-symbol">=</span> testData <span class="hljs-number">12001L</span>
<a id="L240"></a><span class="ln"> 240</span>        <span class="hljs-keyword">let</span> data2 <span class="hljs-symbol">=</span> testData <span class="hljs-number">12002L</span>
<a id="L241"></a><span class="ln"> 241</span>        <span class="hljs-title">ManifestFile</span>.save dir data1 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L242"></a><span class="ln"> 242</span>        <span class="hljs-title">ManifestFile</span>.save dir data2 <span class="hljs-symbol">|&gt;</span> ignore
<a id="L243"></a><span class="ln"> 243</span>        <span class="hljs-comment">// Flip one byte in the primary</span>
<a id="L244"></a><span class="ln"> 244</span>        <span class="hljs-keyword">let</span> bytes <span class="hljs-symbol">=</span> <span class="hljs-title">File</span>.<span class="hljs-title">ReadAllBytes</span>(manifestPath dir)
<a id="L245"></a><span class="ln"> 245</span>        <span class="hljs-keyword">let</span> corrupted <span class="hljs-symbol">=</span> <span class="hljs-title">Array</span>.copy bytes
<a id="L246"></a><span class="ln"> 246</span>        corrupted.[<span class="hljs-number">40</span>] <span class="hljs-symbol">&lt;-</span> corrupted.[<span class="hljs-number">40</span>] <span class="hljs-symbol">^^^</span> <span class="hljs-number">0x01uy</span>
<a id="L247"></a><span class="ln"> 247</span>        <span class="hljs-title">File</span>.<span class="hljs-title">WriteAllBytes</span>(manifestPath dir, corrupted)
<a id="L248"></a><span class="ln"> 248</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">ManifestFile</span>.load dir <span class="hljs-keyword">with</span>
<a id="L249"></a><span class="ln"> 249</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> (loaded, source) <span class="hljs-symbol">-&gt;</span>
<a id="L250"></a><span class="ln"> 250</span>          source <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;should fall back to Backup&quot;</span> <span class="hljs-title">ManifestSource</span>.<span class="hljs-title">Backup</span>
<a id="L251"></a><span class="ln"> 251</span>          loaded.<span class="hljs-title">CreatedAtMs</span> <span class="hljs-symbol">|&gt;</span> <span class="hljs-title">Expect</span>.equal <span class="hljs-string">&quot;should be data1&quot;</span> <span class="hljs-number">12001L</span>
<a id="L252"></a><span class="ln"> 252</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> e <span class="hljs-symbol">-&gt;</span> failwithf <span class="hljs-string">&quot;Expected backup fallback, got Error: %A&quot;</span> e
<a id="L253"></a><span class="ln"> 253</span>      )
<a id="L254"></a><span class="ln"> 254</span>  ]
<a id="L255"></a><span class="ln"> 255</span>  
</pre></body></html>