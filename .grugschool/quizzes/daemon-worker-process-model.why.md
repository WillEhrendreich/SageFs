## q-daemon-owner

The daemon keeps the registry and serves clients, while project definitions and mutable values belong to the isolated session worker.

## q-worker-session

A ready worker publishes the transport the daemon uses, so the session record can route calls without sharing another session's FSI state.

## q-client-edge

The supervisor serializes mutations, and the published snapshot lets readers avoid waiting behind a build or eval that may take seconds.

## q-fsi-host

User assemblies and interactive definitions need a process boundary so one session can reset without replacing the daemon or another session.
