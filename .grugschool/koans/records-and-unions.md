---
tier: 1
concepts: records-name-fields, closed-unions-name-states
---

### step 1: give the facts names

```fsharp
type Diagnostic = { Severity: string; Message: string }

let diagnostic = ("warn", "late")

printfn "%s" diagnostic.Message
```

expect: late

### step 2: name every case

```fsharp
type Seam = InProcess | Remote

let label = function
  | InProcess -> "in"

printfn "%s" (label Remote)
```

expect: out
