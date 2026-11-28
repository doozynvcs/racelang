# 0003. `fn`, `let`/`var`, PascalCase types with `<>`

Date: 2026-11-27. Status: superseded by [0018](0018-def-and-const.md) and [0019](0019-builtin-types-lowercase.md) (2026-11-28).

**Context.** The README sample fixes `fn main`, `let`, `var`, `List<Float>`, `0..n` and `.len`.

**Decision.** `fn` declares functions; parentheses are omitted when there are no parameters, calls always use them.
`let` is immutable, `var` mutable; an initializer is required, there is no shadowing inside a function, and scoping
is by block. Types are PascalCase with `<>` generics (`Int`, `Float`, `String`, `List<T>`, `Map<K, V>`). `len`,
`is_empty` and `last` are properties.

**Rejected.** Python's implicit declaration `x = 1` (a typo creates a variable, and block scoping cannot map cleanly to
Rust). `def`. `list[float]` (the README chose the C# and TypeScript look).
