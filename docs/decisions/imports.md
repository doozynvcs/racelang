# Imports

`.` is the only separator of a `use` line, as in Rust, Java and C#, and the last segment is what is imported: a module,
a type or a function. `use std.fs` gives `fs.read_text(path)`; `use std.time.{now, Instant}` imports two names, and
`as` renames one, `use python numpy as np`. No import brings every name of a module, so each name has a line that
says where it comes from. `:` keeps its one meaning, "of type".

**Rejected.** `use std:fs` beside `.`: two ways to write an import, and a second meaning for `:`. Importing every name
of a module: the `from x import *` that Python discourages. Rust's `use a::b::{c}`: `::` is noise. Python's
`from a import b`: the name comes last, which hurts completion.

Replaces: 0027, 0056.
