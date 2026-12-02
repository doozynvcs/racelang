# 0021. `struct`, `record`, `class`, `interface`; no inheritance

Date: 2026-11-28. Status: superseded by [0063](0063-inheritance.md), which says what stays; amended by
[0064](0064-constructors.md). Amended by
[0058](0058-properties-with-is.md) (a property takes its value with `is`). Supersedes
[0013](0013-structs-traits-match.md); amends [0009](0009-value-semantics.md).

**Context.** The user asked for the C# vocabulary. Each kind must map to a clear Rust shape and a clear memory
behavior, without inheritance, which Rust cannot express.

**Decision.** `struct`: plain data, copied by value. `record`: every field `readonly`, `.with(...)` for modified
copies. `class`: one owner at a time, moved on assignment, `.copy()` to duplicate, methods change it in place.
`interface` lowers to a trait with default methods; `implements` lists them. Members are reached by bare name; `self`
is the whole value; a local cannot take a member's name. Properties `name: T => expr`, `lazy`, `static lazy`.
Positional then named construction.

**Rejected.** Inheritance and `sealed` (no Rust mapping; composition and interfaces instead). `record struct` and
`record class` (one `record` is enough when there is no reference type). Explicit `self.` everywhere (noise).
`trait` (C# readers know `interface`).
