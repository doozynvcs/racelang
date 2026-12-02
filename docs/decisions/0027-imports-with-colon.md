# 0027. Imports: `.` walks modules, `:` picks names

Date: 2026-11-28. Status: superseded by [0056](0056-imports-with-dots.md). Amends [0012](0012-stdlib-naming.md).

**Context.** The user wants Rust's precise imports, without `::` and `{}` noise for the common case.

**Decision.** `use std.fs` imports every public name of `std.fs`; `use std:fs` imports the module itself
(`fs.read_text`). `use a.b:Name`, `use a.b:Name as N`, `use a.b:{X, Y as Z}` pick names. Python modules use the same
forms after `use python`. `module A.B` names the file's module (P2 maps it to a path).

**Rejected.** Rust's `use a::b::{c}` (`::` is noise). Python's `from a import b` (the name comes last, which hurts
completion). Implicit imports of whole modules.
