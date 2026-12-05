# Memory and evaluation order

Race has value semantics, and the compiler manages memory: no `&`, lifetime or `Arc` is written. Assigning, passing or
storing a struct, a record, an enum, a list or a map behaves like a copy. As in Python, a function that changes the
fields or elements of a parameter changes the caller's value. A class object has one owner: assigning it moves it, and a
call that only reads it borrows it. The compiler copies only when neither a move nor a borrow works, and reports each
copy, `Box` or indirect call it adds as a cost. When it matters, three prefix words say what must happen: `copyof x`, a
free copy of a small value; `cloneof x`, a full duplicate; `original x`, `x` itself.

A line is evaluated in Python's order: the right side of `=` first, then the indexes of the target, and values from left
to right. A line that Rust would refuse, because it reads a value after lending it to be changed, becomes a block that
reads its arguments first. Race refuses a line whose index or argument changes what the same line reads, such as
`total += bump()` when `bump` may change `total`, since Python may read the old value; the error says to put the call on
the line before.

**Rejected.** Python's shared references: they need a garbage collector, or an `Arc` everywhere. `x.clone()`: it hides
what the compiler does behind a name that any type may define. `&x` and `*x`: Rust's symbols, and a second meaning for
operators. One word with a mode: three costs, three words. Rewriting a loop by index to escape a borrow: the Rust would
no longer be the Race that was written. Rust's order, which reads arguments after lending: `x[next()] = next()` would
mean something else than in Python.

Replaces: 0009, 0066, 0069.
