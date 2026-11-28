# 0013. Methods inside structs, traits, `match` without `case`

Date: 2026-11-27. Status: superseded by [0021](0021-struct-record-class-interface.md) (2026-11-28).

**Decision.** A `struct` holds its fields, then its methods (the C# organization), with an explicit `self` (as in
Python and Rust). Construction calls the type, `Point(x: 1.0, y: 2.0)`, and fields may have defaults. `enum`
variants have named fields. A `trait` declares methods and defaults; `struct Circle: Shape` implements it. A `match`
arm is `Pattern => expression` or `Pattern` followed by a block. Variants are unqualified in patterns and qualified in
expressions (`Side.Buy`).

**Rejected.** `class` and inheritance. Separate `impl` blocks (Rust). `interface` (longer, same meaning). Python's
`case` keyword on every arm (noise).
