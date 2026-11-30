# 0018. `def name as value`, `def mut`, `const`, `type` aliases

Date: 2026-11-28. Status: accepted (P0). Supersedes the declaration part of [0003](0003-declarations-and-types.md);
its variable part (`def`) is superseded by [0034](0034-variables-with-is.md) (2026-11-29), and the `=` of
constants, aliases and defaults by [0043](0043-is-gives-a-value.md): they are written with `is`.

**Context.** `let`/`var` read as two unrelated words. The language is keyword-first and must read like a sentence,
for humans and for LLMs.

**Decision.** `def x as value` declares a name that cannot change, `def mut x as value` one that can, both with an
optional `: Type`. A `def` struct or list cannot be modified; a `def` class object can still change through its own
methods (Swift `let` semantics). `=` stays the assignment operator and gives field and parameter defaults. `const`
is a compile-time value, the same everywhere, allowed at module, type and function level. `type Name = T` is an alias,
as C#'s `using`.

**Rejected.** `let`/`var` (0003). `def imu` (immutability is the default, it needs no word). `as` for assignment
too (`x as 5` reads like a cast). `own`/`edit` markers on declarations and parameters (the compiler infers them).
