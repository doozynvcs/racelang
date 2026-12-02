# 0020. Mandatory visibility: `public`, `internal`, `private`

Date: 2026-11-28. Status: accepted (P0); amended by [0063](0063-inheritance.md) (`protected`, `sealed`, `partial`).

**Context.** v0 had no visibility. Professional codebases need encapsulation, and C# developers expect its
keywords. An explicit choice on every declaration is also clearer for LLMs than a default.

**Decision.** Every module item and member starts with `public`, `internal` (the package) or `private` (the file
for items, the type for members), then `static`, then one of `readonly`, `lazy`, `shared`, `atomic`. Not written on
variants, interface members, locals and parameters. A single-file program emits no `pub`; packages map to `pub` and
`pub(crate)`.

**Rejected.** A default visibility (a choice nobody made). `protected`, `sealed` and `partial` (no inheritance;
`partial` stays reserved). Rust's `pub(super)` (rare, confusing).
