# 0054. The syntax takes its final form before P2

Date: 2026-12-02. Status: accepted (before P2).

**Context.** P1 closed with a syntax the maintainer wants to change in depth: C# types with inheritance, constructors
and properties, errors as classes with a trace, explicit copies, lambdas on several lines, text indexed by character.
P2 builds names, types and ownership on the syntax tree, so every change made after it would rewrite the analysis too.

**Decision.** Before P2, the syntax takes the form of [design/syntax.md](../design/syntax.md), applied one decision at a
time: each decision crosses the specification, the grammar, the parser, the formatter, `tests/errors`, the diagnostics
and the 35 examples in one commit, with CI green at each. Then new examples in `samples/` replace `examples/`, and a
TextMate grammar colors Race on GitHub, in editors and in the excerpts of the errors of `race`. P2 follows.

**Rejected.** Starting P2 on the current syntax and changing it later: the analysis would be written twice. Applying the
whole syntax in one block: one huge commit, and a specification that trails the code. Writing the specification and
the samples first: the parser would read no example for weeks.
