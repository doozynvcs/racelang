# 0026. RaceDoc: rustdoc with TSDoc tags, checked by the compiler

Date: 2026-11-28. Status: accepted (P0); amended by [0029](0029-racedoc-examples-are-doctests.md): examples compile to
rustdoc doctests; and by [0067](0067-errors-are-classes.md): `@fails` names an error class, and an `override` needs no
doc comment.

**Context.** Documentation rots when nothing checks it. rustdoc is readable and runs examples; TSDoc has a strict
tag set; C# XML docs are validated by the compiler. See docs/background/racedoc-discussion.txt.

**Decision.** `///` and `//!` hold Markdown plus tags in a fixed order: `@param`, `@returns`, `@fails`, `@panics`,
`@see`, `@inheritdoc`, `@example`. Links `[Type.member]` are resolved. `@example` code runs with `race test` (P4),
with options `setup`, `no_run`, `ignore("why")`, `compile_fail(slug)`, `fails(V)`, `panics("text")`, `timeout(1s)`,
`bad`/`good`, and an ```` ```output ```` fence. Wrong tags and links are compile errors. Emitted as rustdoc.

**Rejected.** XML comments (unreadable). Free-form tags (no validation). Rust code in examples (users write Race).
`defup` for the shared setup (renamed `setup`).
