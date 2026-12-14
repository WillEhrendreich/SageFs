namespace AmbOne

module AmbShared =
  let aValue = 1

// A bare open of the sibling AmbShared: legal here, ambiguous from FSI's
// top-level scope (AmbTwo.AmbShared shares the bare name).
module AmbOneUsers =
  open AmbShared

  let getA = aValue
