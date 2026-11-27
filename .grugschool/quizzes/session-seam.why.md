## q-session-port-boundary

compiler types belong to the SDK that runs FSI. keeping them behind the port lets the worker keep one contract when that work moves across a process boundary.

## q-host-lifetime-cancel

the blocked worker thread only owns the wait. the host owns the running eval, so cancellation must travel as a message that names the request.

## q-snapshot-after-eval

reflection can invoke expensive user members. a separate pull keeps that cost outside the interval between eval completion and the caller receiving its result.

## q-member-containment

the in-process worker has no separate syscall-filtered host for the getter. a typed unavailable reason says that limit without inventing a containment guarantee.
