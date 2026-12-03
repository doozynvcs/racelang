# 0023. Python-style `range`, slices `xs[a:b]`, `length`

Date: 2026-11-28. Status: accepted (P0); amended by [0068](0068-text-in-characters.md) (negative indexes).
Amends [0012](0012-stdlib-naming.md).

**Context.** `0..n`, `..=` and `.len` were Rust idioms that Python developers misread, and `..` inside slices was
a third meaning.

**Decision.** `range(stop)`, `range(start, stop)`, `range(start, stop, step)` count like Python, stop excluded;
`range(a, b)` is also a pattern. Slices are `xs[a:b]`, `xs[a:]`, `xs[:b]`. The size of a text or a collection is the
property `length`. The emitter writes Rust ranges and slices.

**Rejected.** `..` and `..=` (two operators, off-by-one traps). Python's negative indexes (hidden branch on every
index; use `.last`). `len(x)` as a free function (properties already read better).
