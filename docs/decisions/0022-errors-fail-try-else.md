# 0022. Errors: `fail`, prefix `try`, `else` fallback, `if ... then ... else`

Date: 2026-11-28. Status: accepted (P0). Supersedes [0007](0007-errors-as-values.md); amends [0005](0005-word-operators-and-literals.md) and [0008](0008-optionals.md).
Its conditional is superseded by [0043](0043-is-gives-a-value.md): `a if c else b`. Amended by
[0067](0067-errors-are-classes.md): an error is a class that extends `Error`, no longer an enum.

**Context.** `raise`, postfix `?` and `??` were three symbols to learn. The user chose `else` for the fallback,
which collided with the conditional `a if c else b`.

**Decision.** `fail e` leaves with an error (statement and expression). `try expr` is a prefix that checks every
fallible call in `expr`. `x else y` gives a fallback, including `x else fail e`. The conditional becomes
`if c then a else b`. Patterns `some x`, `none`, `ok v`, `err e`; `none` is a literal; wrapping in `Some`/`Ok` is
implicit. Errors are still values: `T ! E`, `match` with `ok`/`err`.

**Rejected.** Exceptions with `try`/`catch` (hidden control flow). Postfix `?` (easy to miss in a long line).
`??` (symbol soup). `raise` (suggests exceptions). Keeping `a if c else b` (two meanings for `else` on one line).
