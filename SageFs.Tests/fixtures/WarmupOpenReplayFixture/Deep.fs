namespace FixtureNs.Deep

// Depth-2 shapes: a namespace warmup never opens by name of its own (only
// its root `FixtureNs` is discovery-generated), so bare opens of these
// modules — legal here, inside their own namespace — cannot resolve from
// FSI's top-level scope and must drop before replay.
module internal DeepSecret =
  let deepSecretValue = 5

module DeepPublic =
  let deepPublicValue = "deep-public"

module DeepUsers =
  open DeepSecret
  open DeepPublic

  let deepSecret = deepSecretValue
  let deepPublic = deepPublicValue
