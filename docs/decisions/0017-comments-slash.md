# 0017. `//` comments, `///` and `//!` doc comments

Date: 2026-11-28. Status: accepted (P0). Supersedes [0004](0004-comments-hash.md).

**Context.** The second and third audiences (Rust, C#, TypeScript) all write `//`. RaceDoc needs item and module doc
comments that map one to one to rustdoc.

**Decision.** `//` starts a comment to the end of the line. `///` documents the next item or member, `//!` the
module, exactly as in Rust; both are RaceDoc (0026). There are no block comments.

**Rejected.** `#` (0004): it reads well, but `##` doc comments have no module form and Python users adapt to `//`
in minutes. Block comments: one way to comment.
