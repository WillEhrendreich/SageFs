# Close the friction feedback loop

Roadmap item: `close-the-friction-feedback-loop` (Later, Dashboard). Plan written 2026-12-08 against master 6980111c. The owner's work order is [FRICTION-FEEDBACK-2026-12-06.html](../FRICTION-FEEDBACK-2026-12-06.html); this plan is the handoff for it, not a replacement, and where they disagree the work order wins.

## Why

An agent that hits a refusal, a retry loop or a reset has no taught way to say so, so the same failure is rediscovered instead of fixed. The feedback loop closes when shipped guidance teaches reporting, a disconnected client can still record evidence locally, the diagnostics survive upgrades, and a maintainer can read them in the dashboard they already use.

## Work order

The order's six outcomes, each with the check that says it is done:

1. **Teach reporting where agents read.** The packaged `skills/sagefs` skill, its troubleshooting page, sub-agent briefs and the MCP tool descriptions say when and how to report (unexpected behaviour, refusals, repeated retries, resets, shell fallbacks), and normal expected refusals are named as not bugs. Check the INSTALLED skill, not the source tree.
2. **A local fallback when MCP or the daemon is down.** Reporting stays available, durable and bounded without a connection; secrets and source are redacted; a report separates observed facts from guesses and carries version, client, operation, reproduction, error and recovery. Nothing is submitted externally.
3. **A discoverable entry in the existing pane.** The Friction panel (or the diagnostics menu) shows current and historical counts, ranked blockers, version and time scope and the retained report details, says honestly why a detail is missing, separates review from consent to send, and works without an endpoint, on desktop and mobile, empty and populated.
4. **Bounded diagnostic history across upgrades.** Sanitized evidence from older versions survives enough to compare recurring failures, without secrets or unbounded raw logs, and aggregates and individual reports are both readable through the local read tools.
5. **Evidence-led repair workflow.** A fix starts from real friction evidence, reproduces at the real boundary, records the causal hypothesis and observations, writes a failing regression, repairs the cause, and is verified with the installed client. No guess-and-check.
6. **Acceptance as a journey.** A fresh agent using the shipped guidance discovers and reports a deliberately induced, non-destructive friction case; the report survives a restart and an upgrade; the dashboard and a repair worker can retrieve it; a disconnected client can record evidence locally. Receipts for the whole feedback-to-fix journey are committed with the slice.

## Constraints carried from the order

- No restart of the shared daemon and no isolated worktrees while other workers are active; coordinate first.
- No live deployment and no external report submission.
- Reuse the existing deterministic simulation infrastructure where it helps.

## Resume here

| Field | Value |
| Status | Not started |
| Size | Large: six outcomes, each with its own slice; 1 and 3 are the smallest |
| Branch and worktree | none yet; work in the main checkout on master |
| Last green commit | 6980111c (the MCP reconnect repair this order follows) |
| Next action | Outcome 1: read the shipped `skills/sagefs` skill and the MCP tool descriptions, list what an agent is never told about reporting, then make the smallest guidance change and verify it from the installed copy |
| Decisions made | The item stays Dashboard/Later; the existing friction pane is reused (no new panel); no external submission is in scope |
| Surprises | The order reports 14,378 historical aggregate events over 20 versions but zero current explicit feedback, so the gap it describes is real data, not an impression |
