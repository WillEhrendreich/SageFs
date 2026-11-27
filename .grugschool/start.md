# what this repo does

This school teaches one codebase. SageFs hosts F# interactive sessions with a project already loaded. Editors and agents share one daemon. grug needs one decision and one route. The decision is one message. The route starts on the index.

## why

SageFs routes Elm model changes through one message type. That message unifies the Elm loop (SageFs/SageFsApp.fs:155#unified). The model stays pure, and the effect handler is the seam where pure Elm meets files, workers and the network (SageFs/SageFsEffectHandler.fs:95#between). grug follows that one message. Every other part of the code hangs off it.

## what breaks

A route that mutates a session must name which session. Reading the active pointer and guessing caused a bug (SageFs/DashboardTypes.fs:38#caused). grug calls that a strong opinion from a weak signal.

The old result list grew without bound when completion never drained it (SageFs/SageFsApp.fs:67#whenever). The summary now keeps counts instead of retaining every result (SageFs/SageFsApp.fs:63#retaining). The old result list could grow to about 16 GB, while `PendingRunSummary` keeps constant-size counts.

## where it fits

This page is the door. The chapter list, the path through the cave and the risk list sit on [the index](index.html). grug goes there for the whole map. The seam itself is [the effect handler](SageFs/SageFsEffectHandler.fs).

## try it

Open the index. Take the first page in the route and run the proof block on it. Then change line 95 of SageFs/SageFsEffectHandler.fs, the word `between` in `/// This is the seam between pure Elm and impure infrastructure.`. Run `grugschool check .` from the repository root. The gate refuses the citation because the token no longer sits on that line. Put the word back. The gate is quiet again.
