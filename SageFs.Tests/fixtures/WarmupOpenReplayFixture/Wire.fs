namespace FixtureNs

// The Nehemiah shape: `module internal Wire` inside `namespace
// Nehemiah.Protocol`, opened by its bare name inside sibling modules in the
// same namespace (Users.fs below). Legal here; invisible from an FSI session
// in a separately loaded assembly, so warmup must drop the bare replay.
module internal SecretWire =
  let secretValue = 7

// An internal namesake of the public global module in GlobalShared.fs.
module internal SharedGlobal =
  let hiddenValue = 2

// A public module in a namespace: bare opens of it from sibling modules are
// replayable once warmup has opened the namespace (retry rounds).
module PublicHelper =
  let helperValue = "helped"

// A PUBLIC namespaced namesake of the global module in ClashGlobal.fs.
module ClashMod =
  let clashNsValue = "ns-clash"

[<AutoOpen>]
module AutoHelp =
  let autoValue = 99

// RequireQualifiedAccess: members are always used qualified; nobody may
// `open` this module anywhere, and discovery must not generate such an open
// either.
[<RequireQualifiedAccess>]
module QualifiedOnly =
  let qualifiedValue = 1234
