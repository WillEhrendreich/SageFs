// A PUBLIC global module sharing its bare name with a PUBLIC namespaced one
// (FixtureNs.ClashMod in Wire.fs). With both in scope at FSI top level the
// bare name is ambiguous in intent, so warmup drops it; both stay reachable
// qualified (the namespaced one) or by re-opening (the global one).
module ClashMod

let clashGlobalValue = "global-clash"
