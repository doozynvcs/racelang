# 0009. Value semantics in layer 1

Date: 2026-11-27. Status: accepted (P0); amended by [0021](0021-struct-record-class-interface.md): a class object has
one owner, by [0066](0066-copy-words.md): `copyof`, `cloneof` and `original` say what happens to a value, and by
[0069](0069-evaluation-order-and-classes.md): the order of evaluation and the lines P2 refuses.

**Context.** Layer 1 promises that the compiler decides memory, prudently: copy when in doubt, and always report it.

**Decision.** Assignment and argument passing behave like copies. Two exceptions: a function may modify a parameter's
fields or elements, or call its mutating methods, and this changes the caller's value (Python intuition, Rust
`&mut`); a `for` loop variable is the element itself. Reassigning a parameter is an error. The compiler uses moves
and borrows where they are invisible, else `clone`, and reports every clone, Box and Arc it adds.

**Rejected.** Python's shared references (needs a garbage collector or Arc everywhere). Explicit `&` and `&mut` in
layer 1 (that is layer 2: `view`, `edit`).
