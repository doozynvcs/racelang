# 0005. `and`/`or`/`not`, `true`/`false`, `None`

Date: 2026-11-27. Status: accepted (P0); amended by [0022](0022-errors-fail-try-else.md): the empty optional is `none` and `else` replaces `??`,
and by [0043](0043-is-gives-a-value.md): `xor`.

**Decision.** Logical operators are words: `and`, `or`, `not`, plus `in`, `not in`, `is`, `is not`. Booleans are the
lowercase keywords `true` and `false`, as in Rust, C# and TypeScript. The empty optional is `None`, an enum variant
like `Some`, `Ok` and `Err` (variants are PascalCase). Bitwise operators bind tighter than comparisons, so
`x & 1 != 0` works as in Python. `??` sits just above comparisons, as Kotlin's `?:` does.

**Rejected.** `&&`, `||`, `!` (less readable). `True` and `False` (three audiences of four write them lowercase, and
Race already differs from Python with `fn` and `let`). `null` or `nil` (Race has no null).
