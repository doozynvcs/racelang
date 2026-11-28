# 0014. No generic arguments in expressions

Date: 2026-11-27. Status: accepted (P0).

**Context.** `a < b > (c)` is ambiguous: Rust needs `::<>`, C# needs heuristics.

**Decision.** Generic arguments are written only in types. Expressions get them from context:
`let buffer: RingBuffer<Float> = RingBuffer.new(5)`, `let seen: Set<String> = Set()`.

**Rejected.** A turbofish (Rust jargon). Lookahead heuristics (fragile for the parser and for readers).
