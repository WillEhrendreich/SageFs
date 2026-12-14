// A PUBLIC module in the global namespace. Warmup must replay a bare
// `open SharedGlobal` (scraped from Users.fs, where in source scope it means
// the internal namespaced namesake below) to THIS module: an accessible
// candidate is never suppressed because an inaccessible one shares its name.
module SharedGlobal

let sharedValue = 41
