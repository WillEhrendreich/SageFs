# what this repo does

This school teaches one codebase. SageFs hosts F# interactive sessions with a project already loaded. Editors and agents share one daemon. It assumes you can write code. The route starts on the index.

The cave holds 46 pages. The five-step journey on the door samples the first five; lesson footers count through all 46, so a step number past five is the cave continuing, not the journey.

## start here: the model

```diagram
kind: flow
tag: system
title: one daemon, many sessions
sub: clients share one daemon; each session gets a worker and an isolated FSI host
node: cream | clients | +editor; +dashboard; +MCP; shared over HTTP + SSE
node: amber | daemon | +one per machine; +session registry; +MCP endpoints
node: moss | worker | +one per session; +talks HTTP to daemon; +owns IFsiSession
node: rust | isolated FSI host | +separate process; +runs user code; +state stays here
footer: one daemon owns sessions; workers do the work; user code stays in its own host.
caption: The system every lesson follows: clients share one daemon, workers run sessions, and user code stays in an isolated FSI host.
```

## the ladder

The six rungs name depth of reasoning, independence and responsibility. Each topic page carries the level it teaches.

- junior grug explains what happens in one path through the code.
- mid grug safely modifies one part and checks the result.
- senior grug predicts effects across parts before a change lands.
- staff grug owns one subsystem boundary and says who may cross it.
- principal grug weighs alternatives across subsystems and names what each one costs.
- distinguished grug asks whether an architectural choice should exist at all.

The level badge comes from quiz answers at a difficulty from 1 to 6. At the top rungs one of those answers must be a declared transfer question, asking for a change, an effect or a judgment. The badge records what a reader answered. It does not by itself prove independence or responsibility.

A team needs the right level at each responsibility. Most seats do not need distinguished understanding. An organisation that staffs every seat with distinguished reasoning pays for a level its work may never use.

The curriculum walks the six rungs in order. Each stage names its grug level. The first pages trace processes and values. The later pages give one reader a boundary to own, then alternatives to weigh, then a premise to question.

## why

SageFs routes Elm model changes through one message type. That message unifies the Elm loop (SageFs/SageFsApp.fs:155#unified). The model stays pure, and the effect handler is the seam where pure Elm meets files, workers and the network (SageFs/SageFsEffectHandler.fs:95#between). grug follows that one message. Every other part of the code hangs off it.

## what breaks

A route that mutates a session must name which session. Reading the active pointer and guessing caused a bug (SageFs/DashboardTypes.fs:38#caused). grug calls that a strong opinion from a weak signal.

The old result list grew without bound when completion never drained it (SageFs/SageFsApp.fs:67#whenever). The summary now keeps counts instead of retaining every result (SageFs/SageFsApp.fs:63#retaining). The old result list could grow to about 16 GB, while `PendingRunSummary` keeps constant-size counts.

## where it fits

This page is the door. The chapter list, the path through the cave and the risk list sit on [the index](index.html). grug goes there for the whole map. The seam itself is [the effect handler](SageFs/SageFsEffectHandler.fs). The repository's own [documents](doc.md) sit beside the lessons.

## try it

Open the index. Take the first page in the route and run the proof block on it. Then change line 95 of SageFs/SageFsEffectHandler.fs, the word `between` in `/// This is the seam between pure Elm and impure infrastructure.`. Run `grugschool check .` from the repository root. The gate refuses the citation because the token no longer sits on that line. Put the word back. The gate is quiet again.

## claim standings

The claim ledger (`claim-ledger.tsv`) holds one row per claim: its class, its assertion, and the evidence locators behind it. The engine computes each standing from those locators alone and appends each move to `claim-history.tsv`.

- verified: every locator landed, and the class allows the word.
- partially-verified: every locator landed, and the class caps the word. An architectural interpretation or a historical rationale stands here until an ADR locator resolves.
- conflicted: a locator failed, or a verified claim contradicts this one. `grugschool check .` goes red on a conflicted claim.
- unknown: the claim carries no evidence, or its class is a recommendation, which nothing verifies yet.

The engine derives the standing from the evidence the school writes.
