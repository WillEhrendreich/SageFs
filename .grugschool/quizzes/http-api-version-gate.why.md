## q-version-marker

The package version moves with every release, including releases that change nothing on the wire. Compatibility is decided by the daemon's `apiVersion` inside the plugin's declared range, so matching package versions prove nothing and the plugin's range must be checked against the new number before the release.

## q-compat-range

The script reads one number from each side: `apiVersion` from `SageFs.Core/EndpointContracts.fs` and the declared `min` and `max` from the plugin's `lua/sagefs/compat.lua`. Package versions, route counts and editor versions never enter the comparison.

## q-release-refusal

When the daemon's number sits outside the plugin's range, the script exits 1 and the release stops. The message names the order that clears it: change what the plugin calls, move the range in `compat.lua`, test it, push it, and only then ship SageFs.
