<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>docs/LIVE_TESTING_GUIDE.md</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>docs/LIVE_TESTING_GUIDE.md</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  ================================================================================
<a id="L2"></a><span class="ln">   2</span>  SAGEFS LIVE TESTING &amp; COVERAGE SYSTEM - IMPLEMENTATION GUIDE
<a id="L3"></a><span class="ln">   3</span>  ================================================================================
<a id="L4"></a><span class="ln">   4</span>  
<a id="L5"></a><span class="ln">   5</span>  STATUS: Live testing is functional but still being stabilized. Rough edges
<a id="L6"></a><span class="ln">   6</span>  remain around session switching and test-discovery timing. Expecto has the
<a id="L7"></a><span class="ln">   7</span>  best coverage. It&#39;s what I test against every day, so it&#39;s what gets
<a id="L8"></a><span class="ln">   8</span>  exercised hardest. This guide describes the internal design for people who
<a id="L9"></a><span class="ln">   9</span>  want to go spelunking in the source; line numbers are approximate and drift
<a id="L10"></a><span class="ln">  10</span>  as the code changes, so treat them as &quot;look near here,&quot; not &quot;line X exactly.&quot;
<a id="L11"></a><span class="ln">  11</span>  I&#39;d rather you find the real thing three lines off than trust a number I
<a id="L12"></a><span class="ln">  12</span>  never re-checked.
<a id="L13"></a><span class="ln">  13</span>  
<a id="L14"></a><span class="ln">  14</span>  QUICK REFERENCE - KEY FILES &amp; FUNCTIONS
<a id="L15"></a><span class="ln">  15</span>  ================================================================================
<a id="L16"></a><span class="ln">  16</span>  
<a id="L17"></a><span class="ln">  17</span>  1. Test Discovery &amp; Execution:
<a id="L18"></a><span class="ln">  18</span>     - File: SageFs.Core/Features/LiveTestingExecutors.fs
<a id="L19"></a><span class="ln">  19</span>     - Key Functions:
<a id="L20"></a><span class="ln">  20</span>       * AttributeDiscovery.discoverInAssembly: Scan types for test attributes
<a id="L21"></a><span class="ln">  21</span>       * AttributeDiscovery.discoverWithRunner: Discovery + execution closures
<a id="L22"></a><span class="ln">  22</span>       * ReflectionExecutor.executeMethod: Invoke via MethodInfo.Invoke
<a id="L23"></a><span class="ln">  23</span>       * ExpectoExecutor: Custom reflection-based Expecto runner
<a id="L24"></a><span class="ln">  24</span>     - Frameworks: Expecto is driven end to end. xUnit (incl. xUnit v3), NUnit, MSTest and TUnit share one attribute path
<a id="L25"></a><span class="ln">  25</span>       that is tested only with made-up attributes, so for those four it is expected to work and unproven
<a id="L26"></a><span class="ln">  26</span>     - Key Type: DiscoveryResult { Tests: TestCase list; RunTest: TestCase → Async&lt;TestResult&gt; }
<a id="L27"></a><span class="ln">  27</span>  
<a id="L28"></a><span class="ln">  28</span>  2. Coverage Instrumentation (IL-Level):
<a id="L29"></a><span class="ln">  29</span>     - File: SageFs.Core/Features/CoverageInstrumenter.fs
<a id="L30"></a><span class="ln">  30</span>     - Key Functions:
<a id="L31"></a><span class="ln">  31</span>       * collectSequencePoints: Extract all non-hidden IL probes
<a id="L32"></a><span class="ln">  32</span>       * injectTracker: Create __SageFsCoverage class
<a id="L33"></a><span class="ln">  33</span>       * insertProbes: Inject Hit() calls before sequence points
<a id="L34"></a><span class="ln">  34</span>       * instrumentAssembly: Full instrumentation pipeline
<a id="L35"></a><span class="ln">  35</span>     - Key Type: InstrumentationMap { Slots: SequencePoint[]; TotalProbes: int }
<a id="L36"></a><span class="ln">  36</span>     - Coverage Bitmap: CoverageBitmap { Bits: uint64[]; Count: int } (8x memory vs bool[])
<a id="L37"></a><span class="ln">  37</span>  
<a id="L38"></a><span class="ln">  38</span>  3. Dependency Graph (Symbol → Test Mapping):
<a id="L39"></a><span class="ln">  39</span>     - File: SageFs.Core/Features/LiveTestingTypes.fs
<a id="L40"></a><span class="ln">  40</span>     - Key Functions:
<a id="L41"></a><span class="ln">  41</span>       * TestDependencyGraph.buildFromSymbolUses: Build from FCS extracts
<a id="L42"></a><span class="ln">  42</span>       * TestDependencyGraph.findAffected: Get tests for changed symbols
<a id="L43"></a><span class="ln">  43</span>       * TestDependencyGraph.computeTransitiveCoverage: BFS through call graph
<a id="L44"></a><span class="ln">  44</span>     - Key Type: TestDependencyGraph { SymbolToTests; TransitiveCoverage; PerFileIndex; SourceVersion }
<a id="L45"></a><span class="ln">  45</span>  
<a id="L46"></a><span class="ln">  46</span>  4. Flaky Test Classification:
<a id="L47"></a><span class="ln">  47</span>     - File: SageFs.Core/Features/LiveTestingTypes.fs
<a id="L48"></a><span class="ln">  48</span>     - Key Functions:
<a id="L49"></a><span class="ln">  49</span>       * FlakyDetection.classifyFlakiness: Classify Environmental vs Property
<a id="L50"></a><span class="ln">  50</span>       * FlakyDetection.isFsCheckFailure: Extract shrunk counterexample
<a id="L51"></a><span class="ln">  51</span>     - Key Type:
<a id="L52"></a><span class="ln">  52</span>       * FlakyClassification = Insufficient | Stable | Environmental(int) | PropertyCounterexample(string)
<a id="L53"></a><span class="ln">  53</span>       * ResultWindow (circular buffer): Track last 10 outcomes, count flips
<a id="L54"></a><span class="ln">  54</span>     - Defaults: windowSize=10, flipThreshold=2, minSamples=3
<a id="L55"></a><span class="ln">  55</span>  
<a id="L56"></a><span class="ln">  56</span>  5. Failure Narratives (Causal Analysis):
<a id="L57"></a><span class="ln">  57</span>     - File: SageFs.Core/Features/LiveTestingTypes.fs
<a id="L58"></a><span class="ln">  58</span>     - Key Types:
<a id="L59"></a><span class="ln">  59</span>       * FailureNarrative { LastPassedAt; TimeSinceLastPass; CausalChanges; PropertyViolation; Summary }
<a id="L60"></a><span class="ln">  60</span>       * CausalChange = SymbolChanged(string) | FileChanged(string) | Unknown
<a id="L61"></a><span class="ln">  61</span>       * PropertyViolationDetail { PropertyName; ShrunkCounterexample; AlgebraicCategory }
<a id="L62"></a><span class="ln">  62</span>     - Algebraic Categories Detected: associativity, commutativity, identity, idempotence, distributivity, inverse, absorption, closure
<a id="L63"></a><span class="ln">  63</span>  
<a id="L64"></a><span class="ln">  64</span>  6. Test Prioritization:
<a id="L65"></a><span class="ln">  65</span>     - File: SageFs.Core/Features/LiveTestingTypes.fs
<a id="L66"></a><span class="ln">  66</span>     - Key Functions:
<a id="L67"></a><span class="ln">  67</span>       * TestPrioritization.computeTier: Assign tier (0=failed, 4=notrun)
<a id="L68"></a><span class="ln">  68</span>       * TestPrioritization.buildSortKey: Lexicographic (tier, -coverage, duration)
<a id="L69"></a><span class="ln">  69</span>     - Tier Rules: Failed(0) → New(1) → Passed(2) → Skipped(3) → NotRun(4)
<a id="L70"></a><span class="ln">  70</span>     - Environmental flaky failures demoted from tier 0 to tier 2
<a id="L71"></a><span class="ln">  71</span>  
<a id="L72"></a><span class="ln">  72</span>  7. Test Explainer &amp; Verification:
<a id="L73"></a><span class="ln">  73</span>     - File: SageFs/Mcp.fs
<a id="L74"></a><span class="ln">  74</span>     - MCP tools (what agents actually call):
<a id="L75"></a><span class="ln">  75</span>       * explain_test_failure: why a test failed
<a id="L76"></a><span class="ln">  76</span>       * targeted_verify: run and verify specific tests
<a id="L77"></a><span class="ln">  77</span>       * list_tests: list discovered tests
<a id="L78"></a><span class="ln">  78</span>       * coverage_intel: coverage summary
<a id="L79"></a><span class="ln">  79</span>     - Internal functions behind these (not standalone MCP tools):
<a id="L80"></a><span class="ln">  80</span>       * explainTestRun: computes why a test ran
<a id="L81"></a><span class="ln">  81</span>       * getFileCoverage: per-line coverage; surfaced to editors via SSE
<a id="L82"></a><span class="ln">  82</span>         file_annotations and the HTTP API (GET /api/live-testing/file-annotations),
<a id="L83"></a><span class="ln">  83</span>         not as an MCP tool
<a id="L84"></a><span class="ln">  84</span>     - run_tests is the one MCP door for running tests. It dispatches the same
<a id="L85"></a><span class="ln">  85</span>       RunTestsRequested event the editors and the dashboard use (POST
<a id="L86"></a><span class="ln">  86</span>       /api/live-testing/run) and reads the engine&#39;s own record of that request back
<a id="L87"></a><span class="ln">  87</span>       as a receipt, so the result is never a second runner&#39;s opinion.
<a id="L88"></a><span class="ln">  88</span>     - There is no enable_live_testing, get_live_test_status, get_test_trace,
<a id="L89"></a><span class="ln">  89</span>       explain_test_run, or get_file_coverage MCP tool. Live-testing
<a id="L90"></a><span class="ln">  90</span>       enable/disable/status are HTTP API endpoints under /api/live-testing/...
<a id="L91"></a><span class="ln">  91</span>       used by editors and the dashboard, on purpose.
<a id="L92"></a><span class="ln">  92</span>  
<a id="L93"></a><span class="ln">  93</span>  8. Per-Line Coverage Data:
<a id="L94"></a><span class="ln">  94</span>     - File: SageFs.Core/Features/LiveTestingTypes.fs
<a id="L95"></a><span class="ln">  95</span>     - Key Functions:
<a id="L96"></a><span class="ln">  96</span>       * FileAnnotations.projectWithCoverage: Get per-line coverage
<a id="L97"></a><span class="ln">  97</span>       * FileAnnotations.resolveFilePath: Resolve partial paths
<a id="L98"></a><span class="ln">  98</span>     - Output: CoverageLineAnnotation { Line; EndLine; EndColumn; Detail; CoveringTestIds; BranchCoverage }
<a id="L99"></a><span class="ln">  99</span>     - BranchCoverage: FullyCovered | PartiallyCovered(covered, total) | NotCovered
<a id="L100"></a><span class="ln"> 100</span>  
<a id="L101"></a><span class="ln"> 101</span>  ================================================================================
<a id="L102"></a><span class="ln"> 102</span>  EXECUTION FLOW - AS-YOU-TYPE LIVE TESTING
<a id="L103"></a><span class="ln"> 103</span>  ================================================================================
<a id="L104"></a><span class="ln"> 104</span>  
<a id="L105"></a><span class="ln"> 105</span>  1. KEYSTROKE EVENT:
<a id="L106"></a><span class="ln"> 106</span>     - LiveTestCycleState.onKeystroke marks phase as edited
<a id="L107"></a><span class="ln"> 107</span>     - Triggers the TreeSitter debounce (50 ms by default, `Timeouts.liveTestTreeSitterDebounce`);
<a id="L108"></a><span class="ln"> 108</span>       the FCS type-check waits 300 ms (`liveTestFcsDebounce`) and backs off to 2 s when typing
<a id="L109"></a><span class="ln"> 109</span>       keeps cancelling it
<a id="L110"></a><span class="ln"> 110</span>  
<a id="L111"></a><span class="ln"> 111</span>  2. TREESITTER PARSES FILE:
<a id="L112"></a><span class="ln"> 112</span>     - Extract test function locations (source-mapped)
<a id="L113"></a><span class="ln"> 113</span>     - Emit TreeSitterComplete effect
<a id="L114"></a><span class="ln"> 114</span>  
<a id="L115"></a><span class="ln"> 115</span>  3. AFTER TREESITTER:
<a id="L116"></a><span class="ln"> 116</span>     - Request FCS type-check for file
<a id="L117"></a><span class="ln"> 117</span>  
<a id="L118"></a><span class="ln"> 118</span>  4. FCS TYPE-CHECK COMPLETES:
<a id="L119"></a><span class="ln"> 119</span>     - Extract symbol references (SymbolUse with FullName, UseKind)
<a id="L120"></a><span class="ln"> 120</span>     - FileAnalysisCache.update: compute changed symbols
<a id="L121"></a><span class="ln"> 121</span>     - SymbolGraphBuilder.updateGraph: incrementally update DepGraph
<a id="L122"></a><span class="ln"> 122</span>     - Emit ChangedSymbols list
<a id="L123"></a><span class="ln"> 123</span>  
<a id="L124"></a><span class="ln"> 124</span>  5. TEST CYCLE ORCHESTRATOR DECIDES:
<a id="L125"></a><span class="ln"> 125</span>     - Get affected tests: TestDependencyGraph.findAffected(changedSymbols)
<a id="L126"></a><span class="ln"> 126</span>     - Filter by RunPolicy (OnEveryChange, OnSaveOnly, OnDemand, Disabled)
<a id="L127"></a><span class="ln"> 127</span>     - If any tests → FullCycle decision, else TreeSitterOnly
<a id="L128"></a><span class="ln"> 128</span>  
<a id="L129"></a><span class="ln"> 129</span>  6. TEST EXECUTION (If FullCycle):
<a id="L130"></a><span class="ln"> 130</span>     - Prioritize tests: tier → -coverageWeight → duration
<a id="L131"></a><span class="ln"> 131</span>     - Execute (per-session executors): in parallel chunks for a project with no instrumented
<a id="L132"></a><span class="ln"> 132</span>       assemblies, one test at a time for one with them, so each coverage reading is one test&#39;s
<a id="L133"></a><span class="ln"> 133</span>     - Collect TestRunResult + coverage bitmaps
<a id="L134"></a><span class="ln"> 134</span>     - Update FlakyHistory (ResultWindow)
<a id="L135"></a><span class="ln"> 135</span>     - Build FailureNarratives for Passed→Failed transitions
<a id="L136"></a><span class="ln"> 136</span>     - Recompute StatusEntries
<a id="L137"></a><span class="ln"> 137</span>  
<a id="L138"></a><span class="ln"> 138</span>  7. STREAM RESULTS:
<a id="L139"></a><span class="ln"> 139</span>     - SSE (Server-Sent Events) deduped via StateVersion
<a id="L140"></a><span class="ln"> 140</span>     - Only send if LiveTestState changed
<a id="L141"></a><span class="ln"> 141</span>  
<a id="L142"></a><span class="ln"> 142</span>  ================================================================================
<a id="L143"></a><span class="ln"> 143</span>  STATE MACHINE - KEY TYPES
<a id="L144"></a><span class="ln"> 144</span>  ================================================================================
<a id="L145"></a><span class="ln"> 145</span>  
<a id="L146"></a><span class="ln"> 146</span>  TestCase:
<a id="L147"></a><span class="ln"> 147</span>  {
<a id="L148"></a><span class="ln"> 148</span>    Id: TestId                          // Stable SHA256 hash
<a id="L149"></a><span class="ln"> 149</span>    FullName: string                    // e.g. &quot;MyTests.test_add&quot;
<a id="L150"></a><span class="ln"> 150</span>    DisplayName: string                 // e.g. &quot;test_add&quot;
<a id="L151"></a><span class="ln"> 151</span>    Origin: TestOrigin                  // SourceMapped(file, line) | ReflectionOnly
<a id="L152"></a><span class="ln"> 152</span>    Labels: string list
<a id="L153"></a><span class="ln"> 153</span>    Framework: TestFramework            // Expecto | XUnit | NUnit | MSTest | TUnit | Unknown of string
<a id="L154"></a><span class="ln"> 154</span>    Category: TestCategory              // Unit | Integration | Browser | Benchmark | Architecture | Property | Custom of string
<a id="L155"></a><span class="ln"> 155</span>  }
<a id="L156"></a><span class="ln"> 156</span>  
<a id="L157"></a><span class="ln"> 157</span>  TestRunResult:
<a id="L158"></a><span class="ln"> 158</span>  {
<a id="L159"></a><span class="ln"> 159</span>    TestId: TestId
<a id="L160"></a><span class="ln"> 160</span>    TestName: string
<a id="L161"></a><span class="ln"> 161</span>    Result: TestResult                  // Passed(duration) | Failed(failure, duration) | Skipped | NotRun
<a id="L162"></a><span class="ln"> 162</span>    Timestamp: DateTimeOffset
<a id="L163"></a><span class="ln"> 163</span>    Output: string option               // Captured console output
<a id="L164"></a><span class="ln"> 164</span>  }
<a id="L165"></a><span class="ln"> 165</span>  
<a id="L166"></a><span class="ln"> 166</span>  LiveTestState:
<a id="L167"></a><span class="ln"> 167</span>  {
<a id="L168"></a><span class="ln"> 168</span>    DiscoveredTests: TestCase[]
<a id="L169"></a><span class="ln"> 169</span>    LastResults: Map&lt;TestId, TestRunResult&gt;           // Latest outcome per test
<a id="L170"></a><span class="ln"> 170</span>    StatusEntries: TestStatusEntry[]                  // state behind the editor marks
<a id="L171"></a><span class="ln"> 171</span>    RunPhases: Map&lt;string, TestRunPhase&gt;              // Per-session execution phase
<a id="L172"></a><span class="ln"> 172</span>    TestSessionMap: Map&lt;TestId, string&gt;               // Routing: TestId → session
<a id="L173"></a><span class="ln"> 173</span>    TestCoverageBitmaps: Map&lt;TestId, CoverageBitmap&gt;  // IL coverage per test
<a id="L174"></a><span class="ln"> 174</span>    FlakyHistory: Map&lt;TestId, ResultWindow&gt;           // Classification input
<a id="L175"></a><span class="ln"> 175</span>    FailureNarratives: Map&lt;TestId, FailureNarrative&gt;  // Why test failed
<a id="L176"></a><span class="ln"> 176</span>    StateVersion: int64                               // Dedup counter
<a id="L177"></a><span class="ln"> 177</span>    // ... more fields
<a id="L178"></a><span class="ln"> 178</span>  }
<a id="L179"></a><span class="ln"> 179</span>  
<a id="L180"></a><span class="ln"> 180</span>  LiveTestCycleState:
<a id="L181"></a><span class="ln"> 181</span>  {
<a id="L182"></a><span class="ln"> 182</span>    TestState: LiveTestState
<a id="L183"></a><span class="ln"> 183</span>    DepGraph: TestDependencyGraph                        // Symbol → test mapping
<a id="L184"></a><span class="ln"> 184</span>    InstrumentationMaps: Map&lt;sessionId, InstrumentationMap[]&gt;  // IL coverage maps
<a id="L185"></a><span class="ln"> 185</span>    AnalysisCache: FileAnalysisCache                    // File → symbol defs
<a id="L186"></a><span class="ln"> 186</span>    Debounce: TestCycleDebounce                         // TreeSitter + FCS channels
<a id="L187"></a><span class="ln"> 187</span>    AdaptiveDebounce: AdaptiveDebounce                  // Dynamic delay tuning
<a id="L188"></a><span class="ln"> 188</span>    LastTrigger: RunTrigger
<a id="L189"></a><span class="ln"> 189</span>    ChangedSymbols: string[]
<a id="L190"></a><span class="ln"> 190</span>    // ... more fields
<a id="L191"></a><span class="ln"> 191</span>  }
<a id="L192"></a><span class="ln"> 192</span>  
<a id="L193"></a><span class="ln"> 193</span>  ================================================================================
<a id="L194"></a><span class="ln"> 194</span>  KEY INVARIANTS &amp; GUARANTEES
<a id="L195"></a><span class="ln"> 195</span>  ================================================================================
<a id="L196"></a><span class="ln"> 196</span>  
<a id="L197"></a><span class="ln"> 197</span>  1. InstrumentationMap Slot Order: Once assigned, slot IDs never change
<a id="L198"></a><span class="ln"> 198</span>     → Enables stable CoverageBitmap comparison across test runs
<a id="L199"></a><span class="ln"> 199</span>  
<a id="L200"></a><span class="ln"> 200</span>  2. CoverageBitmap Compatibility: All bitmaps must match current InstrumentationMap size
<a id="L201"></a><span class="ln"> 201</span>     → Stale instrumentation generation detected + skipped
<a id="L202"></a><span class="ln"> 202</span>  
<a id="L203"></a><span class="ln"> 203</span>  3. TestId Determinism: SHA256(fullName + framework) always produces same ID
<a id="L204"></a><span class="ln"> 204</span>     → Enables stable cross-session test identity
<a id="L205"></a><span class="ln"> 205</span>  
<a id="L206"></a><span class="ln"> 206</span>  4. StateVersion Monotonic: Increments on every LiveTestState mutation
<a id="L207"></a><span class="ln"> 207</span>     → O(1) dedup via version check instead of deep equality
<a id="L208"></a><span class="ln"> 208</span>  
<a id="L209"></a><span class="ln"> 209</span>  5. FlakyHistory Circular: Never shrinks, overwrites oldest when full
<a id="L210"></a><span class="ln"> 210</span>     → Bounded memory for result windows
<a id="L211"></a><span class="ln"> 211</span>  
<a id="L212"></a><span class="ln"> 212</span>  6. FailureNarrative Transient: Cleared when test passes, rebuilt on next failure
<a id="L213"></a><span class="ln"> 213</span>     → Captures transition points, not static state
<a id="L214"></a><span class="ln"> 214</span>  
<a id="L215"></a><span class="ln"> 215</span>  7. Tier Invariant: Environmental flaky failures demoted tier 0→2
<a id="L216"></a><span class="ln"> 216</span>     → Prevents attention-stealing; allows honest failures to surface
<a id="L217"></a><span class="ln"> 217</span>  
<a id="L218"></a><span class="ln"> 218</span>  8. Coverage is attributed per test: the worker reads and clears the coverage probes
<a id="L219"></a><span class="ln"> 219</span>     after each test and sends the reading with that test&#39;s result, so a bitmap belongs
<a id="L220"></a><span class="ln"> 220</span>     to one test. To make that true, the tests of a project with instrumented assemblies
<a id="L221"></a><span class="ln"> 221</span>     run one at a time. (Earlier there was one bitmap per run batch, shared by every
<a id="L222"></a><span class="ln"> 222</span>     test in it, which was a safe upper bound and could not say which test reached a
<a id="L223"></a><span class="ln"> 223</span>     line. [how-live-testing-works.md](how-live-testing-works.md) has the details.)
<a id="L224"></a><span class="ln"> 224</span>  
<a id="L225"></a><span class="ln"> 225</span>  ================================================================================
<a id="L226"></a><span class="ln"> 226</span>  EXTENSION POINTS FOR CUSTOMIZATION
<a id="L227"></a><span class="ln"> 227</span>  ================================================================================
<a id="L228"></a><span class="ln"> 228</span>  
<a id="L229"></a><span class="ln"> 229</span>  To build on top of SageFs live testing:
<a id="L230"></a><span class="ln"> 230</span>  
<a id="L231"></a><span class="ln"> 231</span>  1. Custom Test Frameworks:
<a id="L232"></a><span class="ln"> 232</span>     → Implement TestExecutor with custom Discover function
<a id="L233"></a><span class="ln"> 233</span>     → Register in BuiltInExecutors list
<a id="L234"></a><span class="ln"> 234</span>     → Examples: Pytest, Jest, Go testing, Rust criterion
<a id="L235"></a><span class="ln"> 235</span>  
<a id="L236"></a><span class="ln"> 236</span>  2. Custom Failure Analysis:
<a id="L237"></a><span class="ln"> 237</span>     → Hook FailureNarrativeBuilder.detectAlgebraicCategory for new patterns
<a id="L238"></a><span class="ln"> 238</span>     → Extend PropertyViolationDetail with custom fields
<a id="L239"></a><span class="ln"> 239</span>     → Add regex matchers for domain-specific failures
<a id="L240"></a><span class="ln"> 240</span>  
<a id="L241"></a><span class="ln"> 241</span>  3. Custom Test Prioritization:
<a id="L242"></a><span class="ln"> 242</span>     → Extend PrioritizationContext with custom fields
<a id="L243"></a><span class="ln"> 243</span>     → Implement custom buildSortKey logic
<a id="L244"></a><span class="ln"> 244</span>     → Example: prioritize by test cost (speed &#215; resource usage)
<a id="L245"></a><span class="ln"> 245</span>  
<a id="L246"></a><span class="ln"> 246</span>  4. Custom Symbol Analysis:
<a id="L247"></a><span class="ln"> 247</span>     → Override SymbolGraphBuilder.updateGraph for language-specific semantics
<a id="L248"></a><span class="ln"> 248</span>     → Implement custom FileAnalysisCache.update for different parsers
<a id="L249"></a><span class="ln"> 249</span>     → Example: Support Python, TypeScript, C# analyzers
<a id="L250"></a><span class="ln"> 250</span>  
<a id="L251"></a><span class="ln"> 251</span>  5. Custom Coverage Analysis:
<a id="L252"></a><span class="ln"> 252</span>     → Extend CoverageBitmap operations (beyond intersect/union/xor)
<a id="L253"></a><span class="ln"> 253</span>     → Implement custom file masking logic
<a id="L254"></a><span class="ln"> 254</span>     → Example: Code-churn based coverage weighting
<a id="L255"></a><span class="ln"> 255</span>  
<a id="L256"></a><span class="ln"> 256</span>  6. Custom Flaky Detection:
<a id="L257"></a><span class="ln"> 257</span>     → Hook FlakyDetection.classifyFlakiness with new classifiers
<a id="L258"></a><span class="ln"> 258</span>     → Add custom Result Window strategies (e.g., exponential weighting)
<a id="L259"></a><span class="ln"> 259</span>     → Example: Network timeout detection, resource exhaustion patterns
<a id="L260"></a><span class="ln"> 260</span>  
<a id="L261"></a><span class="ln"> 261</span>  7. Custom Reporting:
<a id="L262"></a><span class="ln"> 262</span>     → Extend formatFileCoverageResponse for custom metrics
<a id="L263"></a><span class="ln"> 263</span>     → Implement custom FailurePresentation formats
<a id="L264"></a><span class="ln"> 264</span>     → Example: Generate HTML reports, integrations with issue tracking
<a id="L265"></a><span class="ln"> 265</span>  
<a id="L266"></a><span class="ln"> 266</span>  None of these extension points have an actual second implementation behind
<a id="L267"></a><span class="ln"> 267</span>  them yet. I&#39;ve kept the seams open (interfaces, registries, extend-not-edit
<a id="L268"></a><span class="ln"> 268</span>  shapes) because I&#39;ve been burned before by code that assumed it would only
<a id="L269"></a><span class="ln"> 269</span>  ever have one test framework, one language, one output format. Nobody&#39;s
<a id="L270"></a><span class="ln"> 270</span>  built a Pytest bridge. If you do, I&#39;d love to hear about it.
<a id="L271"></a><span class="ln"> 271</span>  
<a id="L272"></a><span class="ln"> 272</span>  ================================================================================
<a id="L273"></a><span class="ln"> 273</span>  
<a id="L274"></a><span class="ln"> 274</span>  ## SSE Event Formats
<a id="L275"></a><span class="ln"> 275</span>  
<a id="L276"></a><span class="ln"> 276</span>  Wire formats for live-testing SSE events consumed by editor integrations.
<a id="L277"></a><span class="ln"> 277</span>  
<a id="L278"></a><span class="ln"> 278</span>  ### test_source_locations
<a id="L279"></a><span class="ln"> 279</span>  
<a id="L280"></a><span class="ln"> 280</span>  ```
<a id="L281"></a><span class="ln"> 281</span>  event: test_source_locations
<a id="L282"></a><span class="ln"> 282</span>  data: {&quot;SessionId&quot;:&quot;&lt;id&gt;&quot;, &quot;Locations&quot;: [{&quot;CellId&quot;:int, &quot;TestName&quot;:&quot;string&quot;, &quot;FilePath&quot;:&quot;string&quot;, &quot;StartLine&quot;:int, &quot;EndLine&quot;:int}]}
<a id="L283"></a><span class="ln"> 283</span>  ```
<a id="L284"></a><span class="ln"> 284</span>  
<a id="L285"></a><span class="ln"> 285</span>  ### file_annotations
<a id="L286"></a><span class="ln"> 286</span>  
<a id="L287"></a><span class="ln"> 287</span>  ```
<a id="L288"></a><span class="ln"> 288</span>  event: file_annotations
<a id="L289"></a><span class="ln"> 289</span>  data: {&quot;SessionId&quot;:&quot;&lt;id&gt;&quot;, &quot;Annotations&quot;: {&quot;&lt;filePath&gt;&quot;: {&quot;CoverageAnnotations&quot;: [{&quot;Line&quot;:int, &quot;Health&quot;:&quot;AllPassing|SomeFailing|NoCoverage&quot;, &quot;Tests&quot;:[&quot;testName&quot;]}], &quot;InlineFailures&quot;: [{&quot;Line&quot;:int, &quot;TestName&quot;:&quot;string&quot;, &quot;Presentation&quot;:&quot;AssertionDiff|ExceptionMessage|Timeout|RawMessage&quot;, &quot;Details&quot;:{...}}]}}}
<a id="L290"></a><span class="ln"> 290</span>  ```
<a id="L291"></a><span class="ln"> 291</span>  
<a id="L292"></a><span class="ln"> 292</span>  ### failure_narratives
<a id="L293"></a><span class="ln"> 293</span>  
<a id="L294"></a><span class="ln"> 294</span>  ```
<a id="L295"></a><span class="ln"> 295</span>  event: failure_narratives
<a id="L296"></a><span class="ln"> 296</span>  data: {&quot;SessionId&quot;:&quot;&lt;id&gt;&quot;, &quot;Narratives&quot;: [{&quot;TestId&quot;:&quot;string&quot;, &quot;TestName&quot;:&quot;string&quot;, &quot;Summary&quot;:&quot;string&quot;, &quot;TimeSinceLastPass&quot;:&quot;string&quot;, &quot;CausalChanges&quot;:[{&quot;Symbol&quot;:&quot;string&quot;, &quot;File&quot;:&quot;string&quot;}], &quot;PropertyViolation&quot;:null|{...}}]}
<a id="L297"></a><span class="ln"> 297</span>  ```
<a id="L298"></a><span class="ln"> 298</span>  
<a id="L299"></a><span class="ln"> 299</span>  ## Debugging a failing test
<a id="L300"></a><span class="ln"> 300</span>  
<a id="L301"></a><span class="ln"> 301</span>  You can debug a failing test from VS Code and from Neovim. In VS Code a failing test gets a Debug lens next to its result, a Debug link in the hover of its mark, and Debug Test in the Test Explorer (that is also what puts Debug Test on the glyph). In Neovim, `:SageFsDebugTest` debugs the failing test on the cursor&#39;s line (or the file&#39;s only failing test after you confirm, or a test you name by name or id), `&lt;leader&gt;rtg` does the same from a buffer, and `D` on a row of the test panel debugs that row&#39;s test. Neovim attaches through [nvim-dap](https://github.com/mfussenegger/nvim-dap) and netcoredbg. Without nvim-dap it still holds the test and prints the process id to attach to.
<a id="L302"></a><span class="ln"> 302</span>  
<a id="L303"></a><span class="ln"> 303</span>  How it works: the test runs in the process that loaded your code, which is the isolated FSI host (or the worker, for an in-process session). So the editor attaches a .NET debugger to that process.
<a id="L304"></a><span class="ln"> 304</span>  
<a id="L305"></a><span class="ln"> 305</span>  1. The editor asks the daemon to debug a test. The host holds the test and answers with its process id and a ticket.
<a id="L306"></a><span class="ln"> 306</span>  2. The editor attaches its `coreclr` debugger to that process.
<a id="L307"></a><span class="ln"> 307</span>  3. The editor continues. The host checks that a debugger is really attached, runs the test under it, and answers when it finishes. The editor then detaches.
<a id="L308"></a><span class="ln"> 308</span>  4. The daemon puts the verdict on the test&#39;s row, the same row a normal run fills, so the mark, the lens, the Test Explorer row and every other client show what you just saw, with no normal run. The row carries the provenance of the code the test ran against (`Compiled` when it had a PDB, `Evaluated` when an eval defined it) and no duration, because the host&#39;s clock ran through every breakpoint. A debug run is not a flake sample, not a line in the run summary and not a discovery. A hold that ended without a verdict (nobody released it, no debugger attached, the host ended) changes no row. The daemon records a ticket once, so a repeated `continue` records nothing more.
<a id="L309"></a><span class="ln"> 309</span>  
<a id="L310"></a><span class="ln"> 310</span>  While VS Code holds a test, it pauses live testing for the session (when it was running) and resumes it when the debug run ends, however it ends, so no automatic run queues behind a test stopped at a breakpoint. A pause you set yourself stays as it is.
<a id="L311"></a><span class="ln"> 311</span>  
<a id="L312"></a><span class="ln"> 312</span>  **Several tests.** Select more than one test in the Test Explorer and choose Debug Test. VS Code attaches once, to the first test, and takes the tests in turn: each later test is held and released with the debugger still attached, and each verdict lands on its row as that test ends. A test the daemon does not know is skipped and the rest go on. If the debug session ends, the host is lost or no debugger attaches, the batch stops and the summary says how many did not run. The host still holds one test at a time, so the tests run one after another and never in parallel.
<a id="L313"></a><span class="ln"> 313</span>  
<a id="L314"></a><span class="ln"> 314</span>  If nobody releases the test within two minutes (`Timeouts.debugHold`), the host drops the hold and the test never runs. Nothing runs without a debugger. An editor can release the test as soon as its attach request is accepted, ahead of the debugger (netcoredbg took longer than 1.5 seconds to finish attaching to the host), so a release that finds no debugger yet is not refused at once: the host waits for one that is still attaching, for `Timeouts.debugAttachGrace` (five seconds on a fast machine, scaled by the machine tier). A debugger that attaches inside that wait runs the test. If none does, the answer is `released_without_debugger` and the test does not run. The host looks for the attach every `Timeouts.debugAttachLook` because the runtime raises no event when a debugger attaches. A host that ends during the wait is told as `host_lost`, not as a missing debugger. The `continue` request stays open through the wait, like it does while the test runs.
<a id="L315"></a><span class="ln"> 315</span>  
<a id="L316"></a><span class="ln"> 316</span>  **Which debugger you need.** One that provides the `coreclr` debug type. In Microsoft&#39;s VS Code that is the C# extension (`ms-dotnettools.csharp`). If nothing installed provides it, the extension says so and offers to install it. Microsoft&#39;s debugger is licensed for Microsoft&#39;s own build of VS Code. In another build you need some other extension that provides `coreclr`. In Neovim it is netcoredbg, which nvim-dap drives as its `coreclr` adapter.
<a id="L317"></a><span class="ln"> 317</span>  
<a id="L318"></a><span class="ln"> 318</span>  **What the debugger can stop in.**
<a id="L319"></a><span class="ln"> 319</span>  
<a id="L320"></a><span class="ln"> 320</span>  - Code in your project&#39;s compiled assemblies has a PDB, so breakpoints bind. Build in Debug, or with portable PDBs. An optimized build will skip lines and hide locals, like any optimized build. The session runs an instrumented copy of the assembly (for coverage) from a shadow directory; its debug directory names the pdb that sits beside it, which is how a debugger finds the symbols. Until 2026-11-10 it named a `.instrumented.pdb` that did not exist, so netcoredbg said &quot;no symbols loaded&quot; and a breakpoint stayed pending.
<a id="L321"></a><span class="ln"> 321</span>  - Code you evaluated in the session (a test file SageFs re-evaluated when you saved it) lives in a dynamic assembly. It has no PDB, so breakpoints inside it will not bind. The debugger still runs the test, it just will not stop in that code. SageFs says so when you start. To debug the compiled copy, hard reset the session with a rebuild first.
<a id="L322"></a><span class="ln"> 322</span>  - A compiled method that hot reload has detoured to a new body has the same problem for that method.
<a id="L323"></a><span class="ln"> 323</span>  
<a id="L324"></a><span class="ln"> 324</span>  **Linux.** Attaching to a process that is not your child needs ptrace permission. With `kernel.yama.ptrace_scope` at 1 (the default on many distros) the host opens that door itself for the length of the hold and closes it after, so the attach works without you changing anything. At 2 only root may attach, and at 3 nobody may. SageFs tells you which one it hit and what to change, but it cannot fix those for you.
<a id="L325"></a><span class="ln"> 325</span>  
<a id="L326"></a><span class="ln"> 326</span>  **What it does not do yet.**
<a id="L327"></a><span class="ln"> 327</span>  
<a id="L328"></a><span class="ln"> 328</span>  - Neovim debugs one test at a time (`:SageFsDebugTest`). VS Code takes several, one after another. The host holds one test, and a second hold request is refused until the first ends.
<a id="L329"></a><span class="ln"> 329</span>  - Breakpoints do not bind in a test an eval defined. The daemon says so when it holds the test. Offering the compiled copy waits on [confirm builds without restarting the worker](plans/confirm-builds-without-restarting-the-worker.md).
<a id="L330"></a><span class="ln"> 330</span>  - A debug run does not record the coverage it set: the host clears the probes around it, so the next ordinary test&#39;s reading starts clean.
<a id="L331"></a><span class="ln"> 331</span>  - I have run the host side against a real isolated host with a real managed debugger, netcoredbg 3.2.0-1092 (`netcoredbg --interpreter=cli --attach &lt;pid&gt;`, then `continue` on its console, then the release), and the `--integration-lt` tier runs that path on every gate: the test runs under the debugger and answers `attached`, the row shows the verdict with its provenance and no duration, a breakpoint in the test&#39;s own source binds and stops the host (the release answers `host_not_answering` and names netcoredbg, and the same ticket answers `attached` once the debugger goes on), and a ticket held across a confirming build is not lost. I have not run a full attach with Microsoft&#39;s C# extension debugger from this repo&#39;s tests: that adapter is checked by hand per release. The VS Code side is covered by contract tests that run without VS Code, and by the extension-host case in `--integration-host`, which drives netcoredbg as the `coreclr` adapter.
<a id="L332"></a><span class="ln"> 332</span>  
<a id="L333"></a><span class="ln"> 333</span>  **A test held across a confirming build.** A build that confirms an edit swaps the session&#39;s worker when the worker holds nothing a swap would lose, and the host the test is held in goes with the worker. So a held test counts as something a swap would lose, like a value you bound by hand in the REPL: the confirmation runs in a throwaway worker, the session&#39;s own worker keeps its pid, and the ticket still releases to a verdict. The daemon notes a hold when it forwards the hold or any release, and takes the note back when a release hears that the hold ended. A note nobody has renewed for `Timeouts.debugHold` lapses, because the host drops a hold by itself and says nothing when it does. Before this, a hold on a session with nothing else in it was swapped away and the release answered 409 `no_such_hold` (hand run, 2026-11-10).
<a id="L334"></a><span class="ln"> 334</span>  
<a id="L335"></a><span class="ln"> 335</span>  The two routes, for any editor client. Both answer the same JSON shape (camelCase) and read the body whatever the status code is.
<a id="L336"></a><span class="ln"> 336</span>  
<a id="L337"></a><span class="ln"> 337</span>  | Route | Body | Answers |
<a id="L338"></a><span class="ln"> 338</span>  |---|---|---|
<a id="L339"></a><span class="ln"> 339</span>  | `POST /api/live-testing/debug` | `{ &quot;testId&quot;: &quot;&lt;id&gt;&quot; }` or `{ &quot;pattern&quot;: &quot;&lt;name&gt;&quot; }`, and `&quot;sessionId&quot;` (VS Code and Neovim both send it; without it the daemon picks a session by its fallback rules) | `status` `held` with `pid`, `ticket`, `testName`, `symbols` (`compiled` or `eval`), `symbolsNote`, `access` (`open` or `blocked`), `accessNote`, `holdMs` |
<a id="L340"></a><span class="ln"> 340</span>  | `POST /api/live-testing/debug/continue` | `{ &quot;ticket&quot;: &quot;&lt;ticket&gt;&quot; }`, optional `&quot;sessionId&quot;` | `still_running` (ask again), `host_not_answering` (HTTP 504, ask again after whatever holds the host lets go), or `attached` with `outcome` and `detail`, or one of the dead ends below |
<a id="L341"></a><span class="ln"> 341</span>  
<a id="L342"></a><span class="ln"> 342</span>  **A host that answers nothing.** A debugger stopped at a breakpoint, an inspector such as `dotnet-debug attach` or `dotnet-dump`, and a debugger that was killed and left the runtime stopped all freeze the test host. The host process is alive and its connection is open, so nothing says it died, and it reads nothing. `continue` used to wait for it with no bound, so the request never answered (measured on 2026-11-09: no answer in 120 seconds with an inspector attached, and again on three releases after the inspector was killed). Now the wait ends at `Timeouts.debugContinuePark` (20 seconds) plus `Timeouts.debugHostAnswerGrace` (five seconds on a fast machine, scaled by the machine tier), and the daemon answers `host_not_answering` with HTTP 504. The host is alive, so this is not `host_lost`. The message says the host&#39;s pid, how long it was given, what holds it when that can be found (a process the kernel names as tracing it, or a known debugger or inspector that names the pid in its command line; otherwise it says a debugger or inspector may hold it), and the next action: continue it in the debugger, or detach the debugger or quit the inspector, then ask again. The ticket stays valid. The hold is the host&#39;s and the silence does not touch it, so asking again after the host runs finds its real answer: `still_running`, `attached`, or a typed ending such as `released_without_debugger` (the host handles the release it had read when it thaws, finds no debugger, and says so). If nothing is attached and the host stays silent, hard reset the session. A `begin` sent to a silent host answers `host_unavailable` with the same description. The daemon&#39;s own wait on the worker that relays the answer ends one more grace later (`worker_failed`), so a stuck worker also ends in a named answer.
<a id="L343"></a><span class="ln"> 343</span>  
<a id="L344"></a><span class="ln"> 344</span>  While the host is silent the session does not read plain Ready: its health is `Degraded` with the same description, in `/api/sessions`, `get_session_status`, and the dashboard&#39;s viewed-session panel. The daemon notes the silence when a `continue` ends with `host_not_answering` and takes the note back when the host answers a later `continue` or `debug` request. A host that is stopped with nobody asking it anything is not noticed, because only a request finds out.
<a id="L345"></a><span class="ln"> 345</span>  
<a id="L346"></a><span class="ln"> 346</span>  The other statuses are `hold_already_open`, `no_debugger_within`, `released_without_debugger`, `no_such_hold`, `host_lost`, `host_unavailable`, `not_discovered`, `no_test_matched`, `ambiguous_test`, `no_session`, `no_worker`, `worker_failed` and `bad_request`. Every response carries a `message` that says what happened and what to do about it.
<a id="L347"></a><span class="ln"> 347</span>  
<a id="L348"></a><span class="ln"> 348</span>  ## Editor Integrations
<a id="L349"></a><span class="ln"> 349</span>  
<a id="L350"></a><span class="ln"> 350</span>  - **VS Code**: `FileAnnotationsListener.fs` parses file_annotations. `Extension.fs` renders the coverage marks (text in front of the code, not gutter icons) + inline failures. `TestControllerAdapter.fs` enriches test items with failure narratives, and registers the Debug profile. `TestDebugCommand.fs` and `TestDebugPure.fs` debug a failing test (see above).
<a id="L351"></a><span class="ln"> 351</span>  - **Neovim**: lives in its own repo, [`sagefs.nvim`](https://github.com/WillEhrendreich/sagefs.nvim) (not in this tree). Its `testing.lua` caches source_locations and failure_narratives, `telescope_picker.lua` jumps to source on `&lt;CR&gt;`, and `commands.lua` shows a narrative floating window on `&lt;C-d&gt;`. `debug_test.lua` and `debug_test_ui.lua` debug a failing test through nvim-dap (`:SageFsDebugTest`, `&lt;leader&gt;rtg`, `D` on a panel row; see above).
</pre></body></html>