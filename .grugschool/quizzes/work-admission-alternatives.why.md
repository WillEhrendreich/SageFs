## q-lease-first

The lease covers work outside the daemon's own process. An agent that shells out to its own `dotnet build` still asks first, so the daemon's accounting includes that memory.

## q-pressure-ceiling

Pressure sets the ceiling. More work runs at Normal, one at a time at Tight, and no fresh work starts at Critical. The lease owns the ask before the spend.
