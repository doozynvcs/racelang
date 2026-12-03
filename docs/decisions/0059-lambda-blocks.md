# 0059. A lambda that ends its line takes a block

Date: 2026-12-02. Status: accepted (before P2). Amends [0057](0057-lambda-keyword.md) (a lambda's body was one
expression) and [0002](0002-indentation-blocks.md) (inside brackets, every line joined).

**Context.** [Syntax v1](../design/syntax.md) (section 6, decision [0054](0054-syntax-before-p2.md)) wants lambdas on
several lines. A lambda is almost always an argument, and inside brackets lines join: no block could start there.

**Decision.** Inside brackets, a `=>` that ends its line is followed by a block, indented deeper than that line; a
lambda has either this block or one expression. `return` gives the value and leaves the lambda only, not the function
around it. The block ends at the first line no deeper than the line of its `=>`, at a line that starts with a comma, or
at the bracket that closes the one around the lambda, wherever it stands. Joining then resumes: the line after the block
starts with that closing bracket or with a comma.

**Errors.** One mistake gives one error. A line after the block that starts with neither is read by its indentation: no
deeper than the line that opened the outermost open bracket, the brackets were never closed (`unclosed-bracket`);
deeper, it is still inside and its comma was forgotten (`missing-comma`). A comma at the end of the block's last line,
as in Python and JavaScript, is `comma-in-lambda-block`: no statement ends with a comma. A block that is not deeper is `expected-block`.

**Canonical form.** The block is one level deeper than the line of its `=>`, the closing bracket starts the next line at
the indentation of the line that opened it, and a comma starts it at that of the `=>`. A comma with a comment above it
puts the list over several lines, so that the comment stays. Outside brackets, a `=>` still waits for its expression on
the same line.

**Rejected.** A block outside brackets (`f is lambda x =>`): a local function already says it. A closing word or
braces: a second kind of block. Deciding by the first word of the next line: the reader would have to know the list.
Accepting the comma at the end of the block: it would look like a part of the last statement.
