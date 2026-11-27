## q-daemon-owner

The daemon keeps the registry and serves clients, while project definitions and mutable values belong to the isolated session worker.

## q-worker-session

A ready worker publishes the transport the daemon uses, so the session record can route calls without sharing another session's FSI state.

## q-client-edge

The supervisor serializes mutations, and the published snapshot lets readers avoid waiting behind a build or eval that may take seconds.

## q-fsi-host

The worker already keeps the session out of the daemon. The isolated host adds the second boundary, so one session's user code and interactive definitions stay out of the worker that supervises it and out of every other session.

## q-fsihost-spawn

`IsolatedFsiSession` builds the options and calls start; `FsiHostClient` answers by launching the host DLL with dotnet as a child process of the worker and handing the running host back to be attached. Nothing in the chain loads the host into the worker's own process.
