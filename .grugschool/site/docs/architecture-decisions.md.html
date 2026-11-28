<!doctype html><html lang="en" data-theme="night"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="icon" href="data:,">
<title>docs/architecture-decisions.md</title>
<link rel="stylesheet" href="../grug.css">
<link rel="stylesheet" href="../art/art.css">
<script>try { document.documentElement.dataset.theme = JSON.parse(localStorage.getItem('grug.theme')) === 'day' ? 'day' : 'night'; } catch {}</script>
</head><body class="source-viewer">
<p class="back"><a href="../index.html">back to the school</a></p>
<h1>docs/architecture-decisions.md</h1>
<pre class="src">
<a id="L1"></a><span class="ln">   1</span>  # Architecture Decision Records
<a id="L2"></a><span class="ln">   2</span>  
<a id="L3"></a><span class="ln">   3</span>  These are the key decisions that shape SageFs&#39;s architecture, written to explain the reasoning behind them for future contributors, not just the decisions themselves.
<a id="L4"></a><span class="ln">   4</span>  
<a id="L5"></a><span class="ln">   5</span>  &gt; **Historical status:** ADR-2 and ADR-5 describe frontends that no longer ship. They have been moved to the overturned section at the bottom of this page with the reason and the commits that changed them. Current product direction is the web dashboard, editor integrations and MCP. Raylib application and game demos are not deprecated.
<a id="L6"></a><span class="ln">   6</span>  
<a id="L7"></a><span class="ln">   7</span>  &gt; **Checked against the tree on 2026-10-01.** The records below stay as I wrote them, and these are the places the code has moved on.
<a id="L8"></a><span class="ln">   8</span>  &gt;
<a id="L9"></a><span class="ln">   9</span>  &gt; - ADR-3 says session state and test results go in `.sagefm`. Today `.sagefm` is the daemon&#39;s session registry, and test outcomes, coverage and flaky history are in `.sagetc` ([format spec](binary-format-spec.md)). There is no `sagefs dump-manifest` command (the CLI has `check`, `stop`, `status`, `sweep`, `hygiene`, `play` and `mcp`). To look inside a manifest you use the reader in `SageFs.Core/Features/ManifestPersistence.fs`.
<a id="L10"></a><span class="ln">  10</span>  &gt; - ADR-4 says 30 cases. `SageFsError` has grown well past that, and I don&#39;t copy the count here because it drifts (`type SageFsError` in `SageFs.Core/SageFsError.fs` is the list, and a test fails if this page states a count that isn&#39;t its size).
<a id="L11"></a><span class="ln">  11</span>  &gt; - ADR-7 says zero interfaces. There are a few: `ILogger` in `SageFs.Core/Utils.fs` and `IFsiSession`, which `RemoteFsiSession.fs` implements. Everything else is still functions and modules.
<a id="L12"></a><span class="ln">  12</span>  &gt; - ADR-6 used to carry a tool count, and it had drifted (66 when the registry had 70). The count is in [mcp-tools.md](mcp-tools.md) now, read from the registered tools by a test, and this page names none. Its two source links are permalinks to the commit I wrote it against.
<a id="L13"></a><span class="ln">  13</span>  
<a id="L14"></a><span class="ln">  14</span>  ---
<a id="L15"></a><span class="ln">  15</span>  
<a id="L16"></a><span class="ln">  16</span>  ## ADR-1: SSE as the Only Read Channel (CQRS)
<a id="L17"></a><span class="ln">  17</span>  
<a id="L18"></a><span class="ln">  18</span>  **Decision**: All client reads flow through a single SSE stream (`/events` or `/api/state`).
<a id="L19"></a><span class="ln">  19</span>  No GET endpoints return domain data. POST endpoints return only acknowledgment (`202 Accepted`).
<a id="L20"></a><span class="ln">  20</span>  
<a id="L21"></a><span class="ln">  21</span>  **Why**: SageFs has 6 concurrent frontends. VS Code, Neovim, Visual Studio, TUI, Raylib GUI,
<a id="L22"></a><span class="ln">  22</span>  and the web dashboard. If each frontend polled for state, we&#39;d need rate limiting, cache
<a id="L23"></a><span class="ln">  23</span>  invalidation, and stale-data reconciliation across all 6. SSE pushes updates instead: when
<a id="L24"></a><span class="ln">  24</span>  state changes, every connected client gets the update within milliseconds.
<a id="L25"></a><span class="ln">  25</span>  
<a id="L26"></a><span class="ln">  26</span>  **The SSE Parity Contract**: `SseParityTests.fs` is a test that checks every SSE event type
<a id="L27"></a><span class="ln">  27</span>  is handled by every client. When a new event type is added to the daemon, the test fails
<a id="L28"></a><span class="ln">  28</span>  until every client adds a handler. This catches bugs where, for example, VS Code handles an
<a id="L29"></a><span class="ln">  29</span>  event but Neovim doesn&#39;t.
<a id="L30"></a><span class="ln">  30</span>  
<a id="L31"></a><span class="ln">  31</span>  **Tradeoff**: Clients that connect after an event miss it. This is handled two ways:
<a id="L32"></a><span class="ln">  32</span>  - The `state` event broadcasts a full snapshot periodically
<a id="L33"></a><span class="ln">  33</span>  - Clients request `GET /api/state` on initial connect (the one exception to &quot;no GET for data&quot;)
<a id="L34"></a><span class="ln">  34</span>  
<a id="L35"></a><span class="ln">  35</span>  **What would change this**: Supporting offline-capable clients or multi-node daemon deployment
<a id="L36"></a><span class="ln">  36</span>  would require event persistence instead of just in-memory broadcast. Binary manifest
<a id="L37"></a><span class="ln">  37</span>  persistence (`.sagefm` files) partially covers this for session state.
<a id="L38"></a><span class="ln">  38</span>  
<a id="L39"></a><span class="ln">  39</span>  ---
<a id="L40"></a><span class="ln">  40</span>  
<a id="L41"></a><span class="ln">  41</span>  ## ADR-3: Binary Manifest Persistence (.sagefm)
<a id="L42"></a><span class="ln">  42</span>  
<a id="L43"></a><span class="ln">  43</span>  **Decision**: Session state and test results are persisted in a custom binary format (`.sagefm`)
<a id="L44"></a><span class="ln">  44</span>  with CRC-32C validation, not JSON or SQLite.
<a id="L45"></a><span class="ln">  45</span>  
<a id="L46"></a><span class="ln">  46</span>  **Why**: Session state is written on every eval completion and test run. At roughly 200-500ms
<a id="L47"></a><span class="ln">  47</span>  cycle times, that&#39;s 2-5 writes per second. JSON serialization plus file I/O at that rate
<a id="L48"></a><span class="ln">  48</span>  creates GC pressure from string allocation. The binary format writes fixed-size records with
<a id="L49"></a><span class="ln">  49</span>  no allocation:
<a id="L50"></a><span class="ln">  50</span>  - `DateTimeOffset` → `int64` (Unix ms)
<a id="L51"></a><span class="ln">  51</span>  - `string` → length-prefixed UTF-8 bytes
<a id="L52"></a><span class="ln">  52</span>  - `TestResult` → tag byte + payload
<a id="L53"></a><span class="ln">  53</span>  
<a id="L54"></a><span class="ln">  54</span>  CRC-32C validates integrity on read. Corrupted manifests are discarded (not repaired).
<a id="L55"></a><span class="ln">  55</span>  
<a id="L56"></a><span class="ln">  56</span>  **Tradeoff**: The format is opaque: you can&#39;t `cat` a `.sagefm` file directly, and debugging
<a id="L57"></a><span class="ln">  57</span>  requires `sagefs dump-manifest` or the test helpers.
<a id="L58"></a><span class="ln">  58</span>  
<a id="L59"></a><span class="ln">  59</span>  **What would change this**: Supporting cross-tool interop (for example, other tools reading
<a id="L60"></a><span class="ln">  60</span>  SageFs state) would mean adding a JSON export alongside the binary format, not replacing it.
<a id="L61"></a><span class="ln">  61</span>  
<a id="L62"></a><span class="ln">  62</span>  ---
<a id="L63"></a><span class="ln">  63</span>  
<a id="L64"></a><span class="ln">  64</span>  ## ADR-4: Typed Errors (SageFsError DU)
<a id="L65"></a><span class="ln">  65</span>  
<a id="L66"></a><span class="ln">  66</span>  **Decision**: All daemon errors are represented as a 30-case discriminated union (`SageFsError`)
<a id="L67"></a><span class="ln">  67</span>  serialized to JSON with `SageFsError.toJson`. No raw exception messages reach clients.
<a id="L68"></a><span class="ln">  68</span>  
<a id="L69"></a><span class="ln">  69</span>  **Why**: SageFs has 6 different frontend rendering technologies. Each needs to display errors
<a id="L70"></a><span class="ln">  70</span>  differently:
<a id="L71"></a><span class="ln">  71</span>  - VS Code: notification toasts with action buttons
<a id="L72"></a><span class="ln">  72</span>  - Neovim: `vim.notify` with structured detail in floating windows
<a id="L73"></a><span class="ln">  73</span>  - Visual Studio: InfoBar with clickable actions
<a id="L74"></a><span class="ln">  74</span>  - TUI: status bar flash + output pane
<a id="L75"></a><span class="ln">  75</span>  - Raylib: overlay panel
<a id="L76"></a><span class="ln">  76</span>  
<a id="L77"></a><span class="ln">  77</span>  A typed error like `EvalTimeout { sessionId; elapsedMs; limitMs }` lets each client render
<a id="L78"></a><span class="ln">  78</span>  the right UI and offer contextual actions (&quot;Retry with longer timeout&quot;, &quot;Cancel&quot;). A raw
<a id="L79"></a><span class="ln">  79</span>  string like `&quot;Evaluation timed out after 5000ms&quot;` would force each client to regex-parse it
<a id="L80"></a><span class="ln">  80</span>  for context.
<a id="L81"></a><span class="ln">  81</span>  
<a id="L82"></a><span class="ln">  82</span>  **Tradeoff**: Every new error condition requires adding a DU case, updating `toJson`, and
<a id="L83"></a><span class="ln">  83</span>  potentially updating all 6 clients. This is deliberate: it forces us to think through the
<a id="L84"></a><span class="ln">  84</span>  user-facing error experience for every failure mode.
<a id="L85"></a><span class="ln">  85</span>  
<a id="L86"></a><span class="ln">  86</span>  ---
<a id="L87"></a><span class="ln">  87</span>  
<a id="L88"></a><span class="ln">  88</span>  ## ADR-6: MCP as the AI Interface
<a id="L89"></a><span class="ln">  89</span>  
<a id="L90"></a><span class="ln">  90</span>  **Decision**: SageFs exposes its tools via [Model Context Protocol](https://modelcontextprotocol.io/). The count is in [mcp-tools.md](mcp-tools.md).
<a id="L91"></a><span class="ln">  91</span>  A state machine decides which tools are valid to *call* in the current session state.
<a id="L92"></a><span class="ln">  92</span>  
<a id="L93"></a><span class="ln">  93</span>  **Why**: AI agents (Copilot, Claude, and others) need structured interfaces instead of
<a id="L94"></a><span class="ln">  94</span>  parsing CLI output. MCP provides tool discovery with typed schemas and no need for
<a id="L95"></a><span class="ln">  95</span>  terminal emulation.
<a id="L96"></a><span class="ln">  96</span>  
<a id="L97"></a><span class="ln">  97</span>  **Current status: a call-time gate, not a list filtered by session state**. For a caller with
<a id="L98"></a><span class="ln">  98</span>  no member token, the `tools/list` response is unfiltered: an agent always sees the full
<a id="L99"></a><span class="ln">  99</span>  catalog, in every session state. What the state machine actually gates is *calling* a tool: `enforceToolCallGate`
<a id="L100"></a><span class="ln"> 100</span>  rejects a call to a tool that doesn&#39;t apply to the current state with a structured error
<a id="L101"></a><span class="ln"> 101</span>  ([`SageFs/Mcp.fs:614`](https://github.com/WillEhrendreich/SageFs/blob/073bd7f3f1324233b747bd7cb31c343dc318021c/SageFs/Mcp.fs#L614),
<a id="L102"></a><span class="ln"> 102</span>  wired in [`SageFs/McpServer.fs:433`](https://github.com/WillEhrendreich/SageFs/blob/073bd7f3f1324233b747bd7cb31c343dc318021c/SageFs/McpServer.fs#L433)).
<a id="L103"></a><span class="ln"> 103</span>  `get_session_status` reports which tools currently apply, but that&#39;s a self-service hint an
<a id="L104"></a><span class="ln"> 104</span>  agent has to read, not an enforced visibility filter. The one list filter there is keys on *who*
<a id="L105"></a><span class="ln"> 105</span>  is calling, not on session state: `createToolListFilter` in `SageFs/McpServer.fs` shows a caller
<a id="L106"></a><span class="ln"> 106</span>  with a member token only the tools its role allows, and shows a connection with no token only
<a id="L107"></a><span class="ln"> 107</span>  status when the daemon runs with `SAGEFS_IDENTITY_POLICY=TokenRequired`. See
<a id="L108"></a><span class="ln"> 108</span>  [MCP Tools](mcp-tools.md) for the accurate framing.
<a id="L109"></a><span class="ln"> 109</span>  
<a id="L110"></a><span class="ln"> 110</span>  **Tradeoff**: MCP is relatively new, so significant protocol changes will require updates
<a id="L111"></a><span class="ln"> 111</span>  on our side. To limit that risk, MCP is kept as a thin wrapper over the same HTTP+SSE
<a id="L112"></a><span class="ln"> 112</span>  daemon APIs every other client uses; MCP tools call the same endpoints.
<a id="L113"></a><span class="ln"> 113</span>  
<a id="L114"></a><span class="ln"> 114</span>  ---
<a id="L115"></a><span class="ln"> 115</span>  
<a id="L116"></a><span class="ln"> 116</span>  ## ADR-7: No Interfaces (F# Module Composition)
<a id="L117"></a><span class="ln"> 117</span>  
<a id="L118"></a><span class="ln"> 118</span>  **Decision**: SageFs uses zero C#-style interfaces. Abstraction is via function signatures
<a id="L119"></a><span class="ln"> 119</span>  and module composition.
<a id="L120"></a><span class="ln"> 120</span>  
<a id="L121"></a><span class="ln"> 121</span>  **Why**: F#&#39;s type inference, higher-order functions, and discriminated unions provide all
<a id="L122"></a><span class="ln"> 122</span>  the polymorphism needed, without the ceremony of interface hierarchies. Where C# would
<a id="L123"></a><span class="ln"> 123</span>  define `ITestRunner`, F# passes `TestCase -&gt; Async&lt;TestResult&gt;`. Where C# would use
<a id="L124"></a><span class="ln"> 124</span>  dependency injection containers, F# partially applies functions at the composition root.
<a id="L125"></a><span class="ln"> 125</span>  
<a id="L126"></a><span class="ln"> 126</span>  **The exception**: interop boundaries. The Visual Studio extension (C#) uses interfaces
<a id="L127"></a><span class="ln"> 127</span>  because the VS extensibility SDK requires them, but the F# core logic behind those
<a id="L128"></a><span class="ln"> 128</span>  interfaces still uses module composition internally.
<a id="L129"></a><span class="ln"> 129</span>  
<a id="L130"></a><span class="ln"> 130</span>  **What would change this**: Runtime plugin loading (for example, third-party test framework
<a id="L131"></a><span class="ln"> 131</span>  adapters loaded from NuGet) might call for a minimal interface for the plugin contract. For
<a id="L132"></a><span class="ln"> 132</span>  now, all providers are statically composed.
<a id="L133"></a><span class="ln"> 133</span>  
<a id="L134"></a><span class="ln"> 134</span>  
<a id="L135"></a><span class="ln"> 135</span>  
<a id="L136"></a><span class="ln"> 136</span>  ## Overturned decisions
<a id="L137"></a><span class="ln"> 137</span>  
<a id="L138"></a><span class="ln"> 138</span>  These records no longer describe the repository. They stay here to explain why the code changed.
<a id="L139"></a><span class="ln"> 139</span>  
<a id="L140"></a><span class="ln"> 140</span>  &lt;!-- overturned: ADR-2 --&gt;
<a id="L141"></a><span class="ln"> 141</span>  ## SageTUI Migration (Elm Architecture for Terminal UI) — overturned
<a id="L142"></a><span class="ln"> 142</span>  
<a id="L143"></a><span class="ln"> 143</span>  **Status: overturned.** The built-in terminal client was removed. `sagefs tui` no longer carries a legacy renderer, so the migration decision below is history.
<a id="L144"></a><span class="ln"> 144</span>  
<a id="L145"></a><span class="ln"> 145</span>  **Reason:** the client behind the fallback was orphaned, and the old renderer was retired with the other legacy clients. Keeping a second terminal pipeline cost more than it returned.
<a id="L146"></a><span class="ln"> 146</span>  
<a id="L147"></a><span class="ln"> 147</span>  **Changed in:** `e4a7d51f` deleted the legacy TUI client; `51345ff0` retired the legacy clients.
<a id="L148"></a><span class="ln"> 148</span>  
<a id="L149"></a><span class="ln"> 149</span>  **Decision**: The terminal UI was rebuilt from imperative mutable code (~457 lines of `CellGrid.rent`
<a id="L150"></a><span class="ln"> 150</span>  → `Screen.drawWith` → `AnsiEmitter.emit`) to SageTUI&#39;s Elm Architecture (~736 lines of
<a id="L151"></a><span class="ln"> 151</span>  `init/update/view/subscribe`).
<a id="L152"></a><span class="ln"> 152</span>  
<a id="L153"></a><span class="ln"> 153</span>  **Why**: The imperative TUI had three problems:
<a id="L154"></a><span class="ln"> 154</span>  1. **State synchronization**: SSE events arrived asynchronously and mutated shared state,
<a id="L155"></a><span class="ln"> 155</span>     which could cause race conditions between render and update.
<a id="L156"></a><span class="ln"> 156</span>  2. **Testability**: The imperative renderer coupled state, rendering, and I/O, so testing
<a id="L157"></a><span class="ln"> 157</span>     required mocking terminal output.
<a id="L158"></a><span class="ln"> 158</span>  3. **Feature velocity**: Adding a new pane or keybinding required understanding the entire
<a id="L159"></a><span class="ln"> 159</span>     mutable state graph.
<a id="L160"></a><span class="ln"> 160</span>  
<a id="L161"></a><span class="ln"> 161</span>  The Elm Architecture (TEA) addresses all three: `update` is a pure function, so it&#39;s testable;
<a id="L162"></a><span class="ln"> 162</span>  `view` is a pure function, so it&#39;s snapshot-testable; and `subscribe` declares which external
<a id="L163"></a><span class="ln"> 163</span>  events to listen to. SageTUI handles terminal setup (alt screen, raw mode, mouse protocol),
<a id="L164"></a><span class="ln"> 164</span>  SIMD-accelerated cell diffing, and frame scheduling.
<a id="L165"></a><span class="ln"> 165</span>  
<a id="L166"></a><span class="ln"> 166</span>  **Tradeoff**: 736 lines is more than 457 lines, and the functional approach has more ceremony
<a id="L167"></a><span class="ln"> 167</span>  (discriminated unions for messages, explicit model threading). Each part is still reasoned
<a id="L168"></a><span class="ln"> 168</span>  about locally: you can understand `update` without understanding `view`, and vice versa.
<a id="L169"></a><span class="ln"> 169</span>  
<a id="L170"></a><span class="ln"> 170</span>  **Legacy fallback**: `sagefs tui --legacy-tui` preserves the old renderer. It will be removed
<a id="L171"></a><span class="ln"> 171</span>  once the SageTUI client reaches feature parity and is stable enough.
<a id="L172"></a><span class="ln"> 172</span>  
<a id="L173"></a><span class="ln"> 173</span>  &lt;!-- overturned: ADR-5 --&gt;
<a id="L174"></a><span class="ln"> 174</span>  ## Dual Renderer (TUI + Raylib GUI) — overturned
<a id="L175"></a><span class="ln"> 175</span>  
<a id="L176"></a><span class="ln"> 176</span>  **Status: overturned.** The Raylib GUI no longer ships, so there is no second renderer to share a grid abstraction with.
<a id="L177"></a><span class="ln"> 177</span>  
<a id="L178"></a><span class="ln"> 178</span>  **Reason:** the GUI client was removed from the repository. The shared pipeline solved a parity problem that no longer exists.
<a id="L179"></a><span class="ln"> 179</span>  
<a id="L180"></a><span class="ln"> 180</span>  **Changed in:** `2f3e8337` removed the Raylib GUI.
<a id="L181"></a><span class="ln"> 181</span>  
<a id="L182"></a><span class="ln"> 182</span>  **Decision**: TUI and Raylib GUI share the same `Cell[,]` grid abstraction and `Screen.draw`
<a id="L183"></a><span class="ln"> 183</span>  pipeline. Backend-specific code (ANSI emission vs Raylib draw calls) is isolated to emitters.
<a id="L184"></a><span class="ln"> 184</span>  
<a id="L185"></a><span class="ln"> 185</span>  **Why**: SageFs targets developers who might prefer either a terminal workflow or a
<a id="L186"></a><span class="ln"> 186</span>  GPU-rendered window. Maintaining two completely separate rendering pipelines would mean
<a id="L187"></a><span class="ln"> 187</span>  implementing every visual feature twice, with a risk of divergent behavior. The shared
<a id="L188"></a><span class="ln"> 188</span>  pipeline means:
<a id="L189"></a><span class="ln"> 189</span>  - Feature parity is enforced by construction (same `RenderRegion` list, same `PaneRenderer`)
<a id="L190"></a><span class="ln"> 190</span>  - Theme colors are abstract IDs: TUI maps them to 256-color ANSI, Raylib maps them to RGB
<a id="L191"></a><span class="ln"> 191</span>  - Snapshot tests validate at the `CellGrid` level, so they work for both backends
<a id="L192"></a><span class="ln"> 192</span>  
<a id="L193"></a><span class="ln"> 193</span>  **Tradeoff**: The abstraction limits both renderers to their common ground. Raylib can do
<a id="L194"></a><span class="ln"> 194</span>  things terminals can&#39;t, like alpha blending, smooth scrolling, and sub-character
<a id="L195"></a><span class="ln"> 195</span>  positioning. This limitation is accepted for the sake of parity, and Raylib-only features
<a id="L196"></a><span class="ln"> 196</span>  (font zoom, text selection) are added as extras on top of the shared pipeline.
<a id="L197"></a><span class="ln"> 197</span>  
<a id="L198"></a><span class="ln"> 198</span>  
</pre></body></html>