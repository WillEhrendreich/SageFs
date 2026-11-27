## q-port-order

The watchdog and bridge must find the same process, so a copied order splits one connection across two daemons.

## q-custom-port

A test or agent can vanish while its child keeps running, so the refusal moves cleanup responsibility back to the spawner.

## q-owner-fence

Operating systems recycle process numbers, so pid existence alone can point at an unrelated newcomer after the real owner exits.

## q-idle-liveness

The registry keeps dead sessions for diagnosis, so liveness needs the lifecycle status rather than map membership.
