# 0059. A lambda that ends its line takes a block

Date: 2026-12-02. Status: accepted (before P2). Amends [0057](0057-lambda-keyword.md) (a lambda's body was one
expression) and [0002](0002-indentation-blocks.md) (inside brackets, every line joined).

**Context.** [Syntax v1](../design/syntax.md) (section 6, decision [0054](0054-syntax-before-p2.md)) wants lambdas on
several lines. A lambda is almost always an argument, and inside brackets lines join: no block could start there.

**Decision.** Inside brackets, a `=>` that ends its line is followed by a block, indented deeper than that line; a
lambda has either this block or one expression. `return` gives the value and leaves the lambda only, not the function
around it. The block ends at the first line no deeper than the line of its `=>`, or at the bracket that closes the one
around the lambda, wherever it stands. Joining then resumes, and the line after the block starts with that closing
bracket or with a comma: any other line shows that the bracket was never closed (`unclosed-bracket`). A block that is
not deeper gives `expected-block` once. In the canonical form the block is one level deeper than the line of its `=>`,
the closing bracket starts the next line at the indentation of the line that opened it, and a comma starts it at that
of the `=>`. Outside brackets, a `=>` still waits for its expression on the same line.

**Rejected.** A block outside brackets (`f is lambda x =>`): a local function already says it. A closing word or
braces: a second kind of block. Deciding by the first word of the next line: the reader would have to know the list.
