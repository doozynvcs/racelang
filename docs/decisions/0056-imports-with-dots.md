# 0056. Imports use `.` only

Date: 2026-12-02. Status: accepted (before P2). Supersedes [0027](0027-imports-with-colon.md).

**Context.** [Syntax v1](../design/syntax.md) (section 10, decision [0054](0054-syntax-before-p2.md)) wants `:` to keep
one meaning, "of type". Decision 0027 gave it a second one in `use std:fs`, and made `use std.fs` import every name of
a module, the `from x import *` that Python discourages.

**Decision.** `.` is the only separator of a `use` line, as in Rust, Java and C#. The last segment is what is
imported, a module, a type or a function: `use std.fs` (used as `fs.read_text(path)`), `use std.time.Instant as Clock`,
`use python numpy.ndarray`. `.{a, b}` imports several names of one module: `use std.time.{now, Instant}`. No import
takes every name of a module. The parser cannot tell a module from a name: the path keeps its segments and P2 resolves
the last. The `:` of earlier Race gives `import-colon` once per line, is read as the `.` and gives a whole tree.

**Rejected.** Keeping `:` beside `.`: two ways to write an import, and a second meaning for `:`. Keeping the import of
every name of a module: names appear in a file without a line that says where they come from.
