# 0060. Comparisons chain when they go one way

Date: 2026-12-02. Status: accepted (before P2). No earlier decision forbade chains: the parser did, with
`chained-comparison`, which this one removes.

**Context.** [Syntax v1](../design/syntax.md) (section 7, decision [0054](0054-syntax-before-p2.md)) keeps what Python
gets right. `0 <= x < 10` is how a range is written on paper, and Race gave an error for it.

**Decision.** `a < b < c` is `a < b and b < c`, with `b` evaluated once. A chain goes one way: `<` and `<=` together, or
`>` and `>=` together, of any length (`a < b <= c < d`). A chain stops at parentheses: `(a < b) < c` compares the
`bool`. It is a left-nested `BinaryExpression`, so the formatter and the tree need nothing new.

**Errors.** After a comparison, any second comparison operator that does not continue the chain the same way (the other
direction, `==`, `!=`, `in`, `not in`) is one error, `comparison-chain-direction`: `low < x > high` shows `low < x and
x > high`. A longer wrong chain still gives one error, and the tree stays whole. `a < b in xs` is an error too, not
`in` applied to a comparison: Python reads it as `a < b and b in xs`, and a silent other meaning would be a trap.
`chained-comparison` is removed, from 2026.12.0-alpha.2; its slug and code are never reused.

**Rejected.** Chaining `==` and `!=`: `a == b == c` and `a != b != c` read differently in each language that allows them.
Reading `in` over the comparison: see above.
