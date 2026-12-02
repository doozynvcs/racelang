# 0057. Every lambda starts with `lambda`

Date: 2026-12-02. Status: accepted (before P2); amended by [0059](0059-lambda-blocks.md) (the block form). No earlier
decision defines the lambda `x => e`: the specification (7.9) and the grammar did, and now say `lambda`.

**Context.** [Syntax v1](../design/syntax.md) (section 6, decision [0054](0054-syntax-before-p2.md)) wants the parser
to stop guessing: a `(` or a name could start a lambda, found only after reading up to the `=>` (note 1 of the
grammar). `lambda x => e` also reads as what it is, to someone who has never seen Race.

**Decision.** `lambda` starts every lambda. The parameters follow without parentheses, separated by commas, each with
an optional type: `lambda a, b => a + b`, `lambda item: Item => item.sku`. In the parameters `:` starts a type and `=>`
ends the list; the body is one expression, which ends where the argument ends. A tuple argument is still unpacked into
as many parameters. `match` arms keep `pattern => value`. `x => e` and `(a, b) => e` give `lambda-keyword` once and
are read as lambdas; `lambda w: w.length` gives `python-lambda`; `lambda (a, b) => e` gives one `expected-token`.
The block form, `=>` ending the line, is a later decision.

**Rejected.** Keeping `x => e` beside `lambda`: two ways to write one thing, and the guess stays. Parentheses around
the parameters: `lambda (a, b)` would read as one tuple parameter.
