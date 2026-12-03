# 0008. Optionals `T?` and the `is` operator

Date: 2026-11-27. Status: accepted (P0); the syntax design refuses `?.` (principle 4: nothing is null, decision
[0054](0054-syntax-before-p2.md)); amended by [0022](0022-errors-fail-try-else.md): patterns are `some x` and
`none`, parsing is `int.parse`; and by [0034](0034-variables-with-is.md): at the start of a statement, `name is value`
declares a variable; by [0061](0061-else-return.md): `x else return` leaves instead of `is not` with
bindings; and by [0062](0062-type-and-field-patterns.md): a pattern can name a type, `animal is d: Dog`.

**Decision.** `T?` is `Option<T>`; a `T` converts implicitly to `T?`. `value is Pattern` tests a pattern. Inside an
`if` or `while` condition, alone or joined with `and`, its bindings are visible in the block; this lowers to
`if let`, `while let` and let chains. `Int.parse` and `Float.parse` return optionals.

**Rejected.** Python's `if x is not None` narrowing (flow typing is costly and unclear in compound conditions). Rust's
`if let` syntax (reads backwards for Python developers). Optional chaining `?.` (later, see IDEAS.md).
