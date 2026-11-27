## q-one-message

A single pure step makes the daemon's ordering replayable, and a test can feed one message without a worker or a socket.

## q-effect-edge

Impure work lives behind an injected record, so tests replace workers and the compiler still checks the call shapes.

## q-bounded-summary

The completion event can go missing, so the aggregate counts as results arrive and never keeps the result bodies.

## q-source-bound

An unsaved buffer differs from disk, so the record hashes the exact text the session received.

## q-cycle-by-session

Writes may create a missing background slot, while reads use an empty fallback. That keeps warmup discovery attached to its session without changing the active pointer.

## q-primary-owner

The active pointer and Primary's discovery owner can diverge after a stop. Reading the discovery map finds the cycle that actually carries the requested tests.
