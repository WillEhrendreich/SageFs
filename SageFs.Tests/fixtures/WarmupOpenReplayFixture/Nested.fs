// A public module NESTED inside a global module, opened by its bare name
// from inside its enclosing module (the MushroomKingdom shape). Legal here;
// a bare `open InnerPublic` can never resolve from FSI's top-level scope.
module NestedOuter

module InnerPublic =
  let innerValue = 30

module InnerUser =
  open InnerPublic

  let getInner = innerValue
