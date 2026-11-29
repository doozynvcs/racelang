# 0034. Variables: `name is value`, `mut name is value`

Date: 2026-11-29. Status: accepted (P1). Supersedes the variable part of [0018](0018-def-and-const.md); amends
[0008](0008-optionals.md).

**Context.** Once written, the 33 examples showed `def` at the start of most lines of every function, adding a word
that carries nothing: a declaration already ends with its value. `def` is also the word Python uses for functions,
so the first audience reads `def total as 0` as the start of a function. 0018 rejected `as` for assignment because
`x as 5` reads like a cast; the same holds for declarations.

**Decision.** `rate is 0.035` declares a variable, `mut balance is 0.0` one that can change, with an optional type
(`prices: float[] is ...`), a tuple of names (`(low, high) is bounds`), and `shared` or `atomic` in place of `mut`
(`shared tags: text[] is []`). `def` is no longer a keyword; `as` only renames imports. `=` still only changes a
`mut` variable, so a declaration and a change never look alike, and assigning a name that is not declared is an error
that suggests `name is value`. `is` keeps its role of pattern test inside expressions (`if x is some v`): a statement
that starts with a name followed by `is` declares, since a test alone on a line would do nothing (grammar, note 8).
The habits of other languages get their own errors: `x: int = 0`, `let`, `var`, and `def ... as` from older
documents.

**Rejected.** `x = 1` for a declaration, as in Python (0003: a typo creates a variable, and block scoping cannot map
to Rust). `let` and `var` (0003). Keeping `def`. Another word for the pattern test, such as `matches`: longer, and
C# developers already read `x is Pattern` as a test. `const X is 1`: a constant is an item, written as C# and Rust
write it, with `=` like a type alias.
