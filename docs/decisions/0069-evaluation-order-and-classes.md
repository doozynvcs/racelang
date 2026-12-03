# 0069. A line is read in the written order, and a class with children is a struct and a trait

Date: 2026-12-03. Status: accepted (before P2). Amends [0009](0009-value-semantics.md), whose compiler chose every move
and borrow without saying which lines it refuses, and [0063](0063-inheritance.md), which gave classes children without
their Rust.

**Context.** [Syntax v1](../design/syntax.md) (sections 3.1 and 4, decision [0054](0054-syntax-before-p2.md)): Rust
refuses a line that reads a value after lending it to be changed, and lends the whole object through a trait. Task 13
settled what Race does, and no record held it.

**Decision.**

- The order of evaluation is Python's (spec 6.3). The right side of `=` comes first, then the indexes and keys of the
  target; a compound assignment computes its indexes first. Calls and indexes that lead to an object come before its
  arguments, and two values of one line go from left to right.
- P2 refuses a line whose index or argument changes what the same line reads (`tokens[advance()]` when `advance` may
  change `tokens`, `total += bump()`), and says to put the call on the line before. Race never gives another meaning
  than Python's, in silence. A line that is accepted reads the same values as in Python, with two exceptions: a missing
  key of a map is inserted last, after the arguments or the right side, and an `insert` out of range stops the program
  where Python adds at the nearest end.
- A class is one Rust struct, with its parent's struct as a first field `base`. A class with a child has a trait,
  `AnimalClass`, that extends its parent's. An object lent through a parent class is `&dyn`, and a
  `Box` appears only for one that is owned or stored through it, a reported cost (17, rules 33 to 37). A line that Rust
  would refuse becomes a block with the arguments read first (rule 36).
- Put off: a class extended from another package, with packages (P11); the lines that P2 may accept later
  (`insert(db, db.next_id())`), kept refused until a check proves them.

**Rejected.** Rewriting a loop by index to escape the borrow: the Rust would no longer be the Race that was written. A
Rust enum for each hierarchy of errors: a child in another package could not join it (0067). `Any`, to narrow a parent
class: a type pattern is a method of the trait (rule 38), which also sees the interfaces. A silent order of Rust, which
reads arguments after lending: `x[next()] = next()` would mean something else than in Python.
