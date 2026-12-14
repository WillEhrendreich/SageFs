namespace FixtureNs

open type System.Math

// Every bare open below is legal exactly here, inside namespace FixtureNs,
// and several cannot resolve from FSI's top-level scope. Warmup replays the
// scraped names; the ones with no accessible candidate must be dropped
// before replay, the accessible ones must resolve.
module Users =
  open SecretWire
  open SharedGlobal
  open PublicHelper
  open ClashMod
  open Deep.DeepSecret
  open Deep.DeepPublic

  let secret = secretValue
  let hidden = hiddenValue
  let helped = helperValue
  let clashNs = clashNsValue
  let deepSecret = deepSecretValue
  let deepPublicRel = deepPublicValue
  let ambOne = AmbOne.AmbShared.aValue
  let qualified = QualifiedOnly.qualifiedValue
  let piApprox = PI
