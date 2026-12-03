# 0012. Standard library names follow Rust std

Date: 2026-11-27. Status: accepted (P0); amended by [0023](0023-python-ranges-and-length.md) (`length`),
[0027](0027-imports-with-colon.md) (`use std:fs`, superseded by [0056](0056-imports-with-dots.md), which writes
`use std.fs` again) and [0068](0068-text-in-characters.md) (a text counts in characters).

**Decision.** Methods keep Rust std names (`push`, `trim`, `starts_with`, `to_lowercase`, `split_once`) but never
Rust jargon (`iter`, `collect`, `unwrap`, `as_str`). Free functions are few: `print`, `eprint`, `max`, `min`,
`panic` and the type conversions. `String.len` counts bytes. Std modules are imported: `use std.fs`.

**Rejected.** Python names (`append`, `strip`, `startswith`): crates used through `use rust` (P8) expose Rust names,
so Python names would mean two vocabularies in one program. Python's free functions (`len(x)`, `sorted(x)`): the
README uses `.len`.
