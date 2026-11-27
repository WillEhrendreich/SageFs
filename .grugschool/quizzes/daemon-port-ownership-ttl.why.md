## q-port-order

The watchdog and bridge must find the same process, so a copied order splits one connection across two daemons.

## q-custom-port

A test or agent can vanish while its child keeps running, so the refusal moves cleanup responsibility back to the spawner.

## q-owner-fence

Operating systems recycle process numbers, so pid existence alone can point at an unrelated newcomer after the real owner exits.

## q-idle-liveness

The registry keeps dead sessions for diagnosis, so liveness needs the lifecycle status rather than map membership.

## q-freshness-window

Using the TTL as the freshness window is the bug the window closes: one tool call stays fresh for a full TTL after it happens, and the idle check re-stamps `lastActiveAt` to now on every tick while the window still reads fresh. That is why the real window is capped at 2 minutes and at the TTL itself, and why the answer is about 2 TTLs (60 minutes), not one.
