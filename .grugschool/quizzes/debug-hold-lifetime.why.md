## q-debug-hold

The debugger attaches to a concrete process, and replacing that process invalidates both the attachment and the release ticket.

## q-silent-host

A breakpoint stops managed execution without closing the transport, so silence describes a live host waiting for the debugger.

## q-debug-begin

The pid tells the editor which process to attach to, and the ticket binds every later release to that one hold.

## q-debug-repeat

A silent host still owns its hold, so the daemon keeps the ticket valid until the host reports a real ending.

## q-debug-confirm

The debugger and the held test live in the same process, so a confirmation must avoid replacing that process.

## q-frozen-answer-time

The park and the grace are the clocks that bound one request: 20 seconds of park plus the 5-second fast-machine grace, answered `host_not_answering` with HTTP 504 while the ticket stays valid. The 2-minute hold is a different clock, the one that drops the test when the client never releases it, and a frozen host on a fast machine answers well before that.
