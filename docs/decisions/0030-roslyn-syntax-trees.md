# 0030. Lossless syntax trees in the Roslyn style

Date: 2026-11-28. Status: accepted (P1). Amended by [0031](0031-syntax-tree-generated-at-build.md).

**Context.** One engine serves the formatter, the command line and the editor (roadmap, technical approach). Its trees
must give back the source exactly, spaces and comments included, and later be reparsed incrementally (P6).

**Decision.** Roslyn's model, in `packages/Race.Syntax`. Green tokens and nodes are immutable, hold their trivia, and
have no position or parent; red nodes add them on demand. Every kind of node has its own typed class, green and red,
generated from one schema. A token's trailing trivia is the rest of its line, line break included; the blank lines,
comment lines and indentation before it are its leading trivia. Line breaks are always trivia: the `NEWLINE`, `INDENT`
and `DEDENT` tokens of spec 3.3 are zero-width tokens added by a layout pass, so the lexer has no layout state. A text
literal is lexed as a start token, text parts, holes and an end token, so holes are ordinary expressions in the tree.

**Rejected.** Untyped trees with typed views added later, as in rust-analyzer: less code in P1, but every consumer
would walk raw children until the views exist. A tree without trivia: no formatter and no automatic fixes. `NEWLINE`
tokens holding the line break: trivia would then follow two rules instead of one.
