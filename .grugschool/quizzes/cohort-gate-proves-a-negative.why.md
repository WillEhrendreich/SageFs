## q-cohort-prebuilt

A new worktree receives committed files, so the assemblies must exist in git before session creation can load them quickly.

## q-cohort-baseline

The gate needs a known good reference, or a later failure could come from the starting state rather than the candidate change.

## q-cohort-queue

The queue records pending work, while the verification stage owns the decision about tests and branch movement.

## q-cohort-negative

Watching the ref for the unwanted commit tests the gate's effect over time rather than trusting its response text.

## q-cohort-held

The claim state and failure reason connect the unchanged branch to the actual verification result that blocked it.
