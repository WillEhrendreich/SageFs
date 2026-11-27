# SageFs Documentation

Here's where everything lives. If you're just trying to get running, start at the top and work down.
Everything else is reference material you can come back to when you need it.

## Start here
- **[What SageFs has become](progress.html)**: what you had, what you have now, and why it matters, stretch by stretch since February, each change linked to its code. The newest window is 2026-10-01, and a note at the top of the page says which release carries it and what the latest release is
- **[Roadmap](roadmap.html)**: what I'm building now, what's next, and the ideas further out. An item moves to Built on its own when its code lands
- **[Get Started](../Readme.html#get-started)**: install, check your environment, start the daemon, connect an editor
- **[Live testing without an agent](live-testing-without-an-agent.html)**: from an F# project and an editor to red and green in your editor, with no agent involved
- **[Using SageFs with AI agents](agents.html)**: install the SageFs skill, so your agent uses the REPL instead of rebuilding, and pull it back when it drifts
- **[Workflow Modes](workflow-modes.html)**: REPL, Live Testing, and Hot Reload: when to use which, and how the Live Testing *workflow* differs from the live-testing *toggle*
- **[What you get in each editor](../Readme.html#what-you-get-in-each-editor)**: VS Code, Neovim, the web dashboard, and MCP
- **[Test and coverage marks](../Readme.html#test-and-coverage-marks)**: what the colored markers mean and where each editor draws them
- **[Coming from another language](../Readme.html#coming-from-another-language)**: Python, Jupyter, C#, Java, JS/TS, Rust, or F# koans

## Feature deep dives
- **[How hot reload works](how-hot-reload-works.html)**: the ideas it borrows (Erlang, Clojure, Smalltalk), what F# and .NET lack by default, and a row-by-row comparison with .NET's hot reload that says where it is level, where it is behind and what the plan is
- **[How live testing works](how-live-testing-works.html)**: one keystroke, in the order the data moves, and a row-by-row comparison with Visual Studio Live Unit Testing, including the measured latency and what is still rough
- **[How SageFs opens projects plain FSI can't](how-isolation-works.html)**: why FSI fails on name-based assembly resolution, the process and closure design that avoids it, and how a project's pinned versions are adapted to or refused
- **[SageFs and `dotnet watch`](vs-dotnet-watch.html)**: re-running tests and updating a running app, side by side, and when `dotnet watch` is the better pick
- **[Hot Reload](hot-reload.html)**: file watch → FSI eval → Harmony patch → browser refresh, and its current limits
- **[Live Testing As You Type](live-testing-as-you-type.html)**: the three-speed feedback pipeline
- **[Property, Mutation and Simulation Testing](property-and-mutation-testing.html)**: making your own test suite strong enough that a green run means something: property testing, mutation testing and deterministic simulation in whichever framework you already use (with Expecto/FsCheck recipes for F#), and why the SageFs REPL makes them affordable to write
- **[Multi-Session](multi-session.html)**: one daemon, many isolated worker processes
- **[Session Isolation](session-isolation.html)**: how sessions stay out of each other's way
- **[Why F#?](why-fsharp.html)**: language rationale, from the person who had to live with the decision

## Reference
- **[Can I use SageFs with…?](ecosystem-compatibility.html)**: Falco, Giraffe, Saturn, Oxpecker, plain ASP.NET, Fable/SAFE, React/Vue/Angular, Native AOT, .NET Framework
- **[Feature Matrix](FEATURE_MATRIX.html)**: capabilities across VS Code, Neovim, the web dashboard, and MCP
- **[MCP Tools](mcp-tools.html)**: the affordance-gated tools and per-client config
- **[SSE Events](sse-events.html)**: wire format for the events editors consume
- **[Binary Format Spec](binary-format-spec.html)**: the `.sagefs` and `.sagetc` persistence formats
- **[Binary Format Benchmarks](binary-format-benchmarks.html)**: serialization performance data
- **[The REPL Loop, Measured](repl-loop-benchmarks.html)**: what a check in a warm session costs against a build plus filtered tests, across three projects
- **[System Architecture](architecture.html)**: daemon, workers, dashboard, and the MCP surface
- **[Configuration](configuration.html)**: every `SAGEFS_*` environment variable, with its default and what it is for
- **[Troubleshooting](TROUBLESHOOTING.html)**: first-run issues, runtime problems, where the logs are, what Degraded means, platform fixes
- **[Arcade repos and repos with many projects](arcade-and-large-repos.html)**: a repo-local SDK in `global.json`, output under `artifacts/`, picking one project among dozens, and a warmup longer than one status wait

## For contributors
- **[Contributing Guide](../CONTRIBUTING.html)**: development workflow, testing, PRs
- **[Decisions](decisions.html)**: things I looked at and said no to, and the design calls behind hot reload, live testing and live values, each with its evidence and what would reopen it
- **[Architecture Decision Records](architecture-decisions.html)**: persistence, typed errors, MCP, module composition, and superseded frontend decisions
- **[Live Testing Guide](LIVE_TESTING_GUIDE.html)**: implementation details of the test pipeline
- **[Features Survey](FEATURES_SURVEY.html)**: module inventory

Finding something here that's wrong or out of date? Open an issue, or a PR. I'd rather know.
