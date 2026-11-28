# 0004. `#` comments

Date: 2026-11-27. Status: superseded by [0017](0017-comments-slash.md) (2026-11-28).

**Context.** `#` is free: attributes use `@` (P10).

**Decision.** `#` starts a comment that runs to the end of the line; `##` is a doc comment on the next item. There
are no block comments.

**Rejected.** `//` (C#, Rust, TypeScript): less familiar to the first audience. Block comments: one way to comment.
