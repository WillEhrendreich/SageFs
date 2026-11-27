## q-persistence-file-split

the registry and test cache have different owners and write patterns. separate files let each reader validate and recover its own state.

## q-crc-proof-boundary

a checksum compares bytes with a stored value. a writer who changes records and recomputes it still passes, so version and bounds checks carry the schema burden.

## q-atomic-write-one-backup

the temp file holds incomplete bytes away from the primary. rename publishes one completed file, and the backup preserves the previous primary.

## q-corruption-quarantine

a lock can clear on the next read. permanent corruption needs the rename so future saves stop merging with bytes that will never parse.

## q-opaque-format-cost

binary tags and offsets need a versioned decoder. interop requires an explicit reader or export instead of treating the file as text.
