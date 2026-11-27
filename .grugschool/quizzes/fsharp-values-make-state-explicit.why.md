## q-record-fields

named fields make the shape visible at each use. a rename or missing field becomes a compiler error, so callers cannot mix up positions in silence.

## q-closed-union-states

queued work has not started. keeping that state separate says no evaluation happened and avoids reporting an interrupt for work that did not execute.

## q-exhaustive-match-force

the compiler knows the closed set of merge facts. a new case has no standing until a person adds the matching branch.

## q-result-carries-failure

the first failed check stops the fold. callers can match the typed reason without an exception control path.
