<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>SageFs/OperatorStore.fs</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>SageFs/OperatorStore.fs</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  <span class="hljs-keyword">namespace</span> <span class="hljs-title">SageFs</span>
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>
<a id="L4"></a><span class="ln">   4</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>
<a id="L5"></a><span class="ln">   5</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Runtime</span>.<span class="hljs-title">InteropServices</span>
<a id="L6"></a><span class="ln">   6</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">System</span>.<span class="hljs-title">Security</span>.<span class="hljs-title">Cryptography</span>
<a id="L7"></a><span class="ln">   7</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">EdgeCredential</span>
<a id="L8"></a><span class="ln">   8</span>  <span class="hljs-keyword">open</span> <span class="hljs-title">SageFs</span>.<span class="hljs-title">OperatorFile</span>
<a id="L9"></a><span class="ln">   9</span>  
<a id="L10"></a><span class="ln">  10</span>  <span class="hljs-comment">/// The shell around `OperatorFile`: `operator.token` in the data directory, made on first need and read back on</span>
<a id="L11"></a><span class="ln">  11</span>  <span class="hljs-comment">/// every later start. The decisions are in SageFs.Core/OperatorFile.fs; this module does the file work for each</span>
<a id="L12"></a><span class="ln">  12</span>  <span class="hljs-comment">/// effect it asks for. Only the credential&#39;s SHA-256 is held in memory by the daemon. The person&#39;s own tools read</span>
<a id="L13"></a><span class="ln">  13</span>  <span class="hljs-comment">/// the file (`sagefs member mint`), and so does anything else running as the same user, which the docs say.</span>
<a id="L14"></a><span class="ln">  14</span>  <span class="hljs-keyword">module</span> <span class="hljs-title">OperatorStore</span> <span class="hljs-symbol">=</span>
<a id="L15"></a><span class="ln">  15</span>  
<a id="L16"></a><span class="ln">  16</span>    <span class="hljs-comment">/// The credential file&#39;s name inside the data directory.</span>
<a id="L17"></a><span class="ln">  17</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">Literal</span><span class="hljs-symbol">&gt;</span>]
<a id="L18"></a><span class="ln">  18</span>    <span class="hljs-keyword">let</span> <span class="hljs-title">FileName</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;operator.token&quot;</span>
<a id="L19"></a><span class="ln">  19</span>  
<a id="L20"></a><span class="ln">  20</span>    <span class="hljs-keyword">let</span> pathIn (dataDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dataDir, <span class="hljs-title">FileName</span>)
<a id="L21"></a><span class="ln">  21</span>  
<a id="L22"></a><span class="ln">  22</span>    <span class="hljs-keyword">let</span> ownerOnlyUnixMode <span class="hljs-symbol">:</span> <span class="hljs-title">UnixFileMode</span> <span class="hljs-symbol">=</span> <span class="hljs-title">UnixFileMode</span>.<span class="hljs-title">UserRead</span> <span class="hljs-symbol">|||</span> <span class="hljs-title">UnixFileMode</span>.<span class="hljs-title">UserWrite</span>
<a id="L23"></a><span class="ln">  23</span>  
<a id="L24"></a><span class="ln">  24</span>    <span class="hljs-keyword">let</span> octalOf (mode<span class="hljs-symbol">:</span> <span class="hljs-title">UnixFileMode</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> <span class="hljs-title">Convert</span>.<span class="hljs-title">ToString</span>(int mode, <span class="hljs-number">8</span>)
<a id="L25"></a><span class="ln">  25</span>  
<a id="L26"></a><span class="ln">  26</span>    <span class="hljs-comment">/// What a file&#39;s mode says about who can read it. On Windows the file is given an ACL for the current user alone</span>
<a id="L27"></a><span class="ln">  27</span>    <span class="hljs-comment">/// when it is made, and that is not read back here: nothing in this repo can run that case, so it is unverified.</span>
<a id="L28"></a><span class="ln">  28</span>    <span class="hljs-keyword">let</span> modeOf (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">FileMode</span> <span class="hljs-symbol">=</span>
<a id="L29"></a><span class="ln">  29</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">OperatingSystem</span>.<span class="hljs-title">IsWindows</span>() <span class="hljs-keyword">with</span>
<a id="L30"></a><span class="ln">  30</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FileMode</span>.<span class="hljs-title">OwnerOnly</span>
<a id="L31"></a><span class="ln">  31</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L32"></a><span class="ln">  32</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">GetUnixFileMode</span> path <span class="hljs-keyword">with</span>
<a id="L33"></a><span class="ln">  33</span>        <span class="hljs-symbol">|</span> mode <span class="hljs-keyword">when</span> mode <span class="hljs-symbol">=</span> ownerOnlyUnixMode <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FileMode</span>.<span class="hljs-title">OwnerOnly</span>
<a id="L34"></a><span class="ln">  34</span>        <span class="hljs-symbol">|</span> mode <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">FileMode</span>.<span class="hljs-title">TooWide</span>(octalOf mode)
<a id="L35"></a><span class="ln">  35</span>  
<a id="L36"></a><span class="ln">  36</span>    <span class="hljs-comment">/// Windows: only the current user, nothing inherited.</span>
<a id="L37"></a><span class="ln">  37</span>    <span class="hljs-keyword">let</span> restrictToCurrentUser (path<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L38"></a><span class="ln">  38</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">OperatingSystem</span>.<span class="hljs-title">IsWindows</span>() <span class="hljs-keyword">with</span>
<a id="L39"></a><span class="ln">  39</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L40"></a><span class="ln">  40</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L41"></a><span class="ln">  41</span>        <span class="hljs-keyword">let</span> info <span class="hljs-symbol">=</span> <span class="hljs-title">FileInfo</span> path
<a id="L42"></a><span class="ln">  42</span>        <span class="hljs-keyword">let</span> security <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">FileSystemAclExtensions</span>.<span class="hljs-title">GetAccessControl</span> info
<a id="L43"></a><span class="ln">  43</span>        security.<span class="hljs-title">SetAccessRuleProtection</span>(<span class="hljs-literal">true</span>, <span class="hljs-literal">false</span>)
<a id="L44"></a><span class="ln">  44</span>        <span class="hljs-keyword">let</span> user <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">Security</span>.<span class="hljs-title">Principal</span>.<span class="hljs-title">WindowsIdentity</span>.<span class="hljs-title">GetCurrent</span>().<span class="hljs-title">User</span>
<a id="L45"></a><span class="ln">  45</span>        security.<span class="hljs-title">AddAccessRule</span>(
<a id="L46"></a><span class="ln">  46</span>          <span class="hljs-title">System</span>.<span class="hljs-title">Security</span>.<span class="hljs-title">AccessControl</span>.<span class="hljs-title">FileSystemAccessRule</span>(user, <span class="hljs-title">System</span>.<span class="hljs-title">Security</span>.<span class="hljs-title">AccessControl</span>.<span class="hljs-title">FileSystemRights</span>.<span class="hljs-title">FullControl</span>, <span class="hljs-title">System</span>.<span class="hljs-title">Security</span>.<span class="hljs-title">AccessControl</span>.<span class="hljs-title">AccessControlType</span>.<span class="hljs-title">Allow</span>))
<a id="L47"></a><span class="ln">  47</span>        <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">FileSystemAclExtensions</span>.<span class="hljs-title">SetAccessControl</span>(info, security)
<a id="L48"></a><span class="ln">  48</span>  
<a id="L49"></a><span class="ln">  49</span>    <span class="hljs-comment">/// Created with owner-only mode in the same call that creates it, so there is no moment it is wider.</span>
<a id="L50"></a><span class="ln">  50</span>    <span class="hljs-keyword">let</span> writeOwnerOnly (<span class="hljs-title">FilePath</span> path) (text<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> unit <span class="hljs-symbol">=</span>
<a id="L51"></a><span class="ln">  51</span>      <span class="hljs-keyword">let</span> options <span class="hljs-symbol">=</span> <span class="hljs-title">FileStreamOptions</span>(<span class="hljs-title">Mode</span> <span class="hljs-symbol">=</span> <span class="hljs-title">System</span>.<span class="hljs-title">IO</span>.<span class="hljs-title">FileMode</span>.<span class="hljs-title">CreateNew</span>, <span class="hljs-title">Access</span> <span class="hljs-symbol">=</span> <span class="hljs-title">FileAccess</span>.<span class="hljs-title">Write</span>, <span class="hljs-title">Share</span> <span class="hljs-symbol">=</span> <span class="hljs-title">FileShare</span>.<span class="hljs-title">None</span>)
<a id="L52"></a><span class="ln">  52</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">OperatingSystem</span>.<span class="hljs-title">IsWindows</span>() <span class="hljs-keyword">with</span>
<a id="L53"></a><span class="ln">  53</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> ()
<a id="L54"></a><span class="ln">  54</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> options.<span class="hljs-title">UnixCreateMode</span> <span class="hljs-symbol">&lt;-</span> ownerOnlyUnixMode
<a id="L55"></a><span class="ln">  55</span>      <span class="hljs-keyword">use</span> stream <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">FileStream</span>(path, options)
<a id="L56"></a><span class="ln">  56</span>      <span class="hljs-keyword">use</span> writer <span class="hljs-symbol">=</span> <span class="hljs-keyword">new</span> <span class="hljs-title">StreamWriter</span>(stream)
<a id="L57"></a><span class="ln">  57</span>      writer.<span class="hljs-title">Write</span> text
<a id="L58"></a><span class="ln">  58</span>      writer.<span class="hljs-title">Flush</span>()
<a id="L59"></a><span class="ln">  59</span>      stream.<span class="hljs-title">Flush</span> <span class="hljs-literal">true</span>
<a id="L60"></a><span class="ln">  60</span>      restrictToCurrentUser path
<a id="L61"></a><span class="ln">  61</span>  
<a id="L62"></a><span class="ln">  62</span>    <span class="hljs-comment">/// link(2): a new name for a file, failing if the name is taken. The one atomic &quot;create only if absent&quot; that</span>
<a id="L63"></a><span class="ln">  63</span>    <span class="hljs-comment">/// publishes a whole file. File.Move without overwrite is not it: measured on this runtime, eight threads moving</span>
<a id="L64"></a><span class="ln">  64</span>    <span class="hljs-comment">/// to one target had several succeed in the same run, each replacing the last winner.</span>
<a id="L65"></a><span class="ln">  65</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">Native</span> <span class="hljs-symbol">=</span>
<a id="L66"></a><span class="ln">  66</span>      [<span class="hljs-symbol">&lt;</span><span class="hljs-title">DllImport</span>(<span class="hljs-string">&quot;libc&quot;</span>, <span class="hljs-title">EntryPoint</span> <span class="hljs-symbol">=</span> <span class="hljs-string">&quot;link&quot;</span>, <span class="hljs-title">SetLastError</span> <span class="hljs-symbol">=</span> <span class="hljs-literal">true</span>)<span class="hljs-symbol">&gt;</span>]
<a id="L67"></a><span class="ln">  67</span>      <span class="hljs-keyword">extern</span> int unixLink(string existing, string created)
<a id="L68"></a><span class="ln">  68</span>  
<a id="L69"></a><span class="ln">  69</span>    <span class="hljs-comment">/// Move `temp` to `target` only if `target` does not exist, atomically. On Published `temp` is gone; on any other</span>
<a id="L70"></a><span class="ln">  70</span>    <span class="hljs-comment">/// answer it is still there, and the machine discards it.</span>
<a id="L71"></a><span class="ln">  71</span>    <span class="hljs-keyword">let</span> publishExclusive (<span class="hljs-title">FilePath</span> temp) (<span class="hljs-title">FilePath</span> target) <span class="hljs-symbol">:</span> <span class="hljs-title">Answer</span> <span class="hljs-symbol">=</span>
<a id="L72"></a><span class="ln">  72</span>      <span class="hljs-keyword">match</span> <span class="hljs-title">OperatingSystem</span>.<span class="hljs-title">IsWindows</span>() <span class="hljs-keyword">with</span>
<a id="L73"></a><span class="ln">  73</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L74"></a><span class="ln">  74</span>        <span class="hljs-comment">// MoveFileEx without MOVEFILE_REPLACE_EXISTING fails when the target exists, atomically.</span>
<a id="L75"></a><span class="ln">  75</span>        <span class="hljs-keyword">try</span>
<a id="L76"></a><span class="ln">  76</span>          <span class="hljs-title">File</span>.<span class="hljs-title">Move</span>(temp, target, <span class="hljs-literal">false</span>)
<a id="L77"></a><span class="ln">  77</span>          <span class="hljs-title">Answer</span>.<span class="hljs-title">Published</span>
<a id="L78"></a><span class="ln">  78</span>        <span class="hljs-keyword">with</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">IOException</span> <span class="hljs-keyword">when</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> target <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Answer</span>.<span class="hljs-title">TargetAlreadyExists</span>
<a id="L79"></a><span class="ln">  79</span>      <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span>
<a id="L80"></a><span class="ln">  80</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">Native</span>.unixLink(temp, target) <span class="hljs-keyword">with</span>
<a id="L81"></a><span class="ln">  81</span>        <span class="hljs-symbol">|</span> <span class="hljs-number">0</span> <span class="hljs-symbol">-&gt;</span>
<a id="L82"></a><span class="ln">  82</span>          <span class="hljs-title">File</span>.<span class="hljs-title">Delete</span> temp
<a id="L83"></a><span class="ln">  83</span>          <span class="hljs-title">Answer</span>.<span class="hljs-title">Published</span>
<a id="L84"></a><span class="ln">  84</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-keyword">when</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> target <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Answer</span>.<span class="hljs-title">TargetAlreadyExists</span>
<a id="L85"></a><span class="ln">  85</span>        <span class="hljs-symbol">|</span> _ <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Answer</span>.<span class="hljs-title">Failed</span> <span class="hljs-string">&quot;link(2) refused to publish operator.token and nothing is at that name&quot;</span>
<a id="L86"></a><span class="ln">  86</span>  
<a id="L87"></a><span class="ln">  87</span>    <span class="hljs-comment">/// The files one run of the machine uses, named so two daemons never share a temporary file.</span>
<a id="L88"></a><span class="ln">  88</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">World</span>(dataDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">=</span>
<a id="L89"></a><span class="ln">  89</span>      <span class="hljs-keyword">let</span> target <span class="hljs-symbol">=</span> pathIn dataDir
<a id="L90"></a><span class="ln">  90</span>      <span class="hljs-keyword">let</span> temp <span class="hljs-symbol">=</span> <span class="hljs-title">Path</span>.<span class="hljs-title">Combine</span>(dataDir, sprintf <span class="hljs-string">&quot;%s.%d.%s.tmp&quot;</span> <span class="hljs-title">FileName</span> <span class="hljs-title">Environment</span>.<span class="hljs-title">ProcessId</span> (<span class="hljs-title">Guid</span>.<span class="hljs-title">NewGuid</span>().<span class="hljs-title">ToString</span> <span class="hljs-string">&quot;N&quot;</span>))
<a id="L91"></a><span class="ln">  91</span>  
<a id="L92"></a><span class="ln">  92</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">Target</span> <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span> target
<a id="L93"></a><span class="ln">  93</span>  
<a id="L94"></a><span class="ln">  94</span>      <span class="hljs-keyword">member</span> _.<span class="hljs-title">Run</span>(effect<span class="hljs-symbol">:</span> <span class="hljs-title">Effect</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">Answer</span> <span class="hljs-symbol">=</span>
<a id="L95"></a><span class="ln">  95</span>        <span class="hljs-keyword">try</span>
<a id="L96"></a><span class="ln">  96</span>          <span class="hljs-keyword">match</span> effect <span class="hljs-keyword">with</span>
<a id="L97"></a><span class="ln">  97</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">ReadTarget</span> <span class="hljs-symbol">-&gt;</span>
<a id="L98"></a><span class="ln">  98</span>            <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> target <span class="hljs-keyword">with</span>
<a id="L99"></a><span class="ln">  99</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Answer</span>.<span class="hljs-title">Observed</span> <span class="hljs-title">Observation</span>.<span class="hljs-title">Missing</span>
<a id="L100"></a><span class="ln"> 100</span>            <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Answer</span>.<span class="hljs-title">Observed</span>(<span class="hljs-title">Observation</span>.<span class="hljs-title">Present</span>(<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span> target, modeOf target))
<a id="L101"></a><span class="ln"> 101</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">WriteTemp</span> credential <span class="hljs-symbol">-&gt;</span>
<a id="L102"></a><span class="ln"> 102</span>            <span class="hljs-title">Directory</span>.<span class="hljs-title">CreateDirectory</span> dataDir <span class="hljs-symbol">|&gt;</span> ignore
<a id="L103"></a><span class="ln"> 103</span>            writeOwnerOnly (<span class="hljs-title">FilePath</span> temp) credential
<a id="L104"></a><span class="ln"> 104</span>            <span class="hljs-title">Answer</span>.<span class="hljs-title">TempWritten</span>
<a id="L105"></a><span class="ln"> 105</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">ReadTempMode</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Answer</span>.<span class="hljs-title">TempModeIs</span>(modeOf temp)
<a id="L106"></a><span class="ln"> 106</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">PublishExclusive</span> <span class="hljs-symbol">-&gt;</span> publishExclusive (<span class="hljs-title">FilePath</span> temp) (<span class="hljs-title">FilePath</span> target)
<a id="L107"></a><span class="ln"> 107</span>          <span class="hljs-symbol">|</span> <span class="hljs-title">Effect</span>.<span class="hljs-title">DiscardTemp</span> <span class="hljs-symbol">-&gt;</span>
<a id="L108"></a><span class="ln"> 108</span>            <span class="hljs-title">File</span>.<span class="hljs-title">Delete</span> temp
<a id="L109"></a><span class="ln"> 109</span>            <span class="hljs-title">Answer</span>.<span class="hljs-title">Discarded</span>
<a id="L110"></a><span class="ln"> 110</span>        <span class="hljs-keyword">with</span>
<a id="L111"></a><span class="ln"> 111</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">IOException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Answer</span>.<span class="hljs-title">Failed</span> ex.<span class="hljs-title">Message</span>
<a id="L112"></a><span class="ln"> 112</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">UnauthorizedAccessException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Answer</span>.<span class="hljs-title">Failed</span> ex.<span class="hljs-title">Message</span>
<a id="L113"></a><span class="ln"> 113</span>        <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">NotSupportedException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Answer</span>.<span class="hljs-title">Failed</span> ex.<span class="hljs-title">Message</span>
<a id="L114"></a><span class="ln"> 114</span>  
<a id="L115"></a><span class="ln"> 115</span>    <span class="hljs-comment">/// Run the machine to its end against the real files: the credential&#39;s hash, or the refusal and so the fix.</span>
<a id="L116"></a><span class="ln"> 116</span>    <span class="hljs-keyword">let</span> load (dataDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">OperatorHash</span>, <span class="hljs-title">Refusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L117"></a><span class="ln"> 117</span>      <span class="hljs-keyword">let</span> world <span class="hljs-symbol">=</span> <span class="hljs-title">World</span> dataDir
<a id="L118"></a><span class="ln"> 118</span>      <span class="hljs-keyword">let</span> <span class="hljs-keyword">rec</span> drive (state<span class="hljs-symbol">:</span> <span class="hljs-title">State</span>, effect<span class="hljs-symbol">:</span> <span class="hljs-title">Effect</span> option) <span class="hljs-symbol">=</span>
<a id="L119"></a><span class="ln"> 119</span>        <span class="hljs-keyword">match</span> state, effect <span class="hljs-keyword">with</span>
<a id="L120"></a><span class="ln"> 120</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">State</span>.<span class="hljs-title">Finished</span> result, _ <span class="hljs-symbol">-&gt;</span> result
<a id="L121"></a><span class="ln"> 121</span>        <span class="hljs-symbol">|</span> _, <span class="hljs-title">None</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">Refusal</span>.<span class="hljs-title">Io</span> <span class="hljs-string">&quot;the machine stopped without finishing&quot;</span>)
<a id="L122"></a><span class="ln"> 122</span>        <span class="hljs-symbol">|</span> _, <span class="hljs-title">Some</span> pending <span class="hljs-symbol">-&gt;</span> drive (next (<span class="hljs-title">RandomNumberGenerator</span>.<span class="hljs-title">GetBytes</span> <span class="hljs-title">OperatorCredential</span>.entropyBytes) state (world.<span class="hljs-title">Run</span> pending))
<a id="L123"></a><span class="ln"> 123</span>      drive start
<a id="L124"></a><span class="ln"> 124</span>  
<a id="L125"></a><span class="ln"> 125</span>    <span class="hljs-comment">/// What the daemon holds after it tried to make the credential: its hash, or why it has none. A daemon with none</span>
<a id="L126"></a><span class="ln"> 126</span>    <span class="hljs-comment">/// still answers the routes that need it, with the fix, and every other route is unaffected.</span>
<a id="L127"></a><span class="ln"> 127</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L128"></a><span class="ln"> 128</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">OperatorAccess</span> <span class="hljs-symbol">=</span>
<a id="L129"></a><span class="ln"> 129</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ready</span> <span class="hljs-keyword">of</span> <span class="hljs-title">OperatorHash</span>
<a id="L130"></a><span class="ln"> 130</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unavailable</span> <span class="hljs-keyword">of</span> <span class="hljs-title">Refusal</span>
<a id="L131"></a><span class="ln"> 131</span>  
<a id="L132"></a><span class="ln"> 132</span>    <span class="hljs-keyword">let</span> accessOf (result<span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span><span class="hljs-title">OperatorHash</span>, <span class="hljs-title">Refusal</span><span class="hljs-symbol">&gt;</span>) <span class="hljs-symbol">:</span> <span class="hljs-title">OperatorAccess</span> <span class="hljs-symbol">=</span>
<a id="L133"></a><span class="ln"> 133</span>      <span class="hljs-keyword">match</span> result <span class="hljs-keyword">with</span>
<a id="L134"></a><span class="ln"> 134</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Ok</span> hash <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">OperatorAccess</span>.<span class="hljs-title">Ready</span> hash
<a id="L135"></a><span class="ln"> 135</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Error</span> refusal <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">OperatorAccess</span>.<span class="hljs-title">Unavailable</span> refusal
<a id="L136"></a><span class="ln"> 136</span>  
<a id="L137"></a><span class="ln"> 137</span>    <span class="hljs-comment">/// Why the person&#39;s own tools cannot get the credential.</span>
<a id="L138"></a><span class="ln"> 138</span>    [<span class="hljs-symbol">&lt;</span><span class="hljs-title">RequireQualifiedAccess</span><span class="hljs-symbol">&gt;</span>]
<a id="L139"></a><span class="ln"> 139</span>    <span class="hljs-keyword">type</span> <span class="hljs-title">ReadRefusal</span> <span class="hljs-symbol">=</span>
<a id="L140"></a><span class="ln"> 140</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NoFile</span> <span class="hljs-keyword">of</span> path<span class="hljs-symbol">:</span> string
<a id="L141"></a><span class="ln"> 141</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">NotACredential</span> <span class="hljs-keyword">of</span> path<span class="hljs-symbol">:</span> string
<a id="L142"></a><span class="ln"> 142</span>      <span class="hljs-symbol">|</span> <span class="hljs-title">Unreadable</span> <span class="hljs-keyword">of</span> path<span class="hljs-symbol">:</span> string <span class="hljs-symbol">*</span> reason<span class="hljs-symbol">:</span> string
<a id="L143"></a><span class="ln"> 143</span>  
<a id="L144"></a><span class="ln"> 144</span>    <span class="hljs-keyword">module</span> <span class="hljs-title">ReadRefusal</span> <span class="hljs-symbol">=</span>
<a id="L145"></a><span class="ln"> 145</span>      <span class="hljs-keyword">let</span> describe (refusal<span class="hljs-symbol">:</span> <span class="hljs-title">ReadRefusal</span>) <span class="hljs-symbol">:</span> string <span class="hljs-symbol">=</span>
<a id="L146"></a><span class="ln"> 146</span>        <span class="hljs-keyword">match</span> refusal <span class="hljs-keyword">with</span>
<a id="L147"></a><span class="ln"> 147</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ReadRefusal</span>.<span class="hljs-title">NoFile</span> path <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;There is no operator credential at %s. Start the daemon once, with the same SAGEFS_DATA_DIR, and it makes one.&quot;</span> path
<a id="L148"></a><span class="ln"> 148</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ReadRefusal</span>.<span class="hljs-title">NotACredential</span> path <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s does not hold an operator credential. Delete it and restart the daemon to make a new one.&quot;</span> path
<a id="L149"></a><span class="ln"> 149</span>        <span class="hljs-symbol">|</span> <span class="hljs-title">ReadRefusal</span>.<span class="hljs-title">Unreadable</span>(path, reason) <span class="hljs-symbol">-&gt;</span> sprintf <span class="hljs-string">&quot;%s could not be read: %s&quot;</span> path reason
<a id="L150"></a><span class="ln"> 150</span>  
<a id="L151"></a><span class="ln"> 151</span>    <span class="hljs-comment">/// The credential text, for a launcher or a CLI verb that runs as the person who owns the data directory.</span>
<a id="L152"></a><span class="ln"> 152</span>    <span class="hljs-keyword">let</span> readCredential (dataDir<span class="hljs-symbol">:</span> string) <span class="hljs-symbol">:</span> <span class="hljs-title">Result</span><span class="hljs-symbol">&lt;</span>string, <span class="hljs-title">ReadRefusal</span><span class="hljs-symbol">&gt;</span> <span class="hljs-symbol">=</span>
<a id="L153"></a><span class="ln"> 153</span>      <span class="hljs-keyword">let</span> path <span class="hljs-symbol">=</span> pathIn dataDir
<a id="L154"></a><span class="ln"> 154</span>      <span class="hljs-keyword">try</span>
<a id="L155"></a><span class="ln"> 155</span>        <span class="hljs-keyword">match</span> <span class="hljs-title">File</span>.<span class="hljs-title">Exists</span> path <span class="hljs-keyword">with</span>
<a id="L156"></a><span class="ln"> 156</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ReadRefusal</span>.<span class="hljs-title">NoFile</span> path)
<a id="L157"></a><span class="ln"> 157</span>        <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span>
<a id="L158"></a><span class="ln"> 158</span>          <span class="hljs-keyword">let</span> credential <span class="hljs-symbol">=</span> (<span class="hljs-title">File</span>.<span class="hljs-title">ReadAllText</span> path).<span class="hljs-title">Trim</span>()
<a id="L159"></a><span class="ln"> 159</span>          <span class="hljs-keyword">match</span> <span class="hljs-title">OperatorCredential</span>.isWellFormed credential <span class="hljs-keyword">with</span>
<a id="L160"></a><span class="ln"> 160</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">true</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Ok</span> credential
<a id="L161"></a><span class="ln"> 161</span>          <span class="hljs-symbol">|</span> <span class="hljs-literal">false</span> <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ReadRefusal</span>.<span class="hljs-title">NotACredential</span> path)
<a id="L162"></a><span class="ln"> 162</span>      <span class="hljs-keyword">with</span>
<a id="L163"></a><span class="ln"> 163</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">IOException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ReadRefusal</span>.<span class="hljs-title">Unreadable</span>(path, ex.<span class="hljs-title">Message</span>))
<a id="L164"></a><span class="ln"> 164</span>      <span class="hljs-symbol">|</span> <span class="hljs-symbol">:?</span> <span class="hljs-title">UnauthorizedAccessException</span> <span class="hljs-keyword">as</span> ex <span class="hljs-symbol">-&gt;</span> <span class="hljs-title">Error</span>(<span class="hljs-title">ReadRefusal</span>.<span class="hljs-title">Unreadable</span>(path, ex.<span class="hljs-title">Message</span>))
<a id="L165"></a><span class="ln"> 165</span>  
</pre></body></html>