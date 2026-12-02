# 0061. A fallback can leave: `else return`, `else break`, `else continue`

Date: 2026-12-02. Status: accepted (before P2). Amends [0008](0008-optionals.md), which left `is not` with bindings
for later.

**Context.** [Syntax v1](../design/syntax.md) (section 7, decision [0054](0054-syntax-before-p2.md)) wants the
early exit of Rust's `let ... else` without a second way to declare a name. `is not` with bindings was the plan of
0008, and it hides a declaration in a negation.

**Decision.** The right side of a fallback `else` can be `return`, `return value`, `break` or `continue`:
`config is load(path) else return`, `total is read() else return 0`, `line is next() else break`,
`n is parse(s) else continue`. When `x` holds a value it is the result and the name is declared; otherwise the
function or the loop is left. `return` carries a value when the expression goes on after it, and none when the line,
a bracket or a comma ends it. `break` and `continue` never carry one. In a lambda, `else return` leaves the lambda.
The tree has a `JumpExpression`, which exists only there.

**Errors.** Nowhere else are these words expressions: `a if c else return`, `x is return 5` and `f(return)` keep their
one error each, and the tree stays whole.

**Rejected.** `is not` with bindings: a name declared by a negation. A `guard` statement: a new keyword and a new
shape for what `else` already says.
