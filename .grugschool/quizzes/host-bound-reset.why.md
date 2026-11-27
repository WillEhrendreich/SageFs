## q-host-reset

Closures and compilation caches point into the old FSI host, so carrying them across disposal invokes objects that no longer exist.

## q-volatile-slots

The eval path and HTTP handlers run on different threads, and volatile publication gives a reader a guaranteed observation point for a completed write.

## q-host-discovery

Forget removes dynamic discovery, so the next read merges an empty dynamic side with the compiled baseline.
