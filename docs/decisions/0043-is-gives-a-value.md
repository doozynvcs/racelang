# 0043. `is` gives every name its value; `a if c else b`; `xor`

Date: 2026-11-30. Status: accepted (P1); amended by [0058](0058-properties-with-is.md) (a property takes its value with
`is`). Supersedes the `=` of constants, aliases and defaults in
[0018](0018-def-and-const.md) and the conditional `if c then a else b` of [0022](0022-errors-fail-try-else.md); amends
[0005](0005-word-operators-and-literals.md).

**Context.** Variables were declared with `is` (decision 0034), but constants, type aliases, field defaults and
parameter defaults kept `=`, which also changes a value: `x = 1` meant two things depending on the line. The
conditional `if c then a else b` read backwards next to `is`: `label is if big then "big" else "small"`, and `then`
was a keyword for that one form.

**Decision.** One rule for the three signs: `is` gives a name its value, `=` changes it, `:` names an argument.
Constants (`const LIMIT is 10`), type aliases (`type Id is int`), field defaults (`count: int is 0`) and parameter
defaults (`sep: text is ","`) are written with `is`; assignment, tuple assignment and the compound operators keep
`=`. The conditional value is `a if condition else b`, as in Python: `else` is required, since what is declared always
has a value; it binds lowest of the operators but lambdas, `fail` and `try`, to the right; the first `else` after its
condition is its own, so a fallback there takes parentheses. An `if` that starts a statement is the `if` statement;
an `if` after a value is a conditional. `then` is no longer a keyword. `xor` joins `and`, `or` and `not`: it takes two
`bool`, is `true` when exactly one is, and binds between `or` and `and`, as `^` between `|` and `&`; it becomes `^`
in Rust. The old forms are not supported: `const X = 1` is a plain "expected `is`" error, and `if c then a else b`
and `def x as y` are no longer recognized; their diagnostics `conditional-without-then` and `no-def`, never released,
are deleted. The expected Rust of the examples does not change.

**Rejected.** `nand`, `nor` and `xnor`: `not (a and b)` reads as English, only hardware languages have these words,
and each would take a name from programs; `a == b` is `xnor` on two `bool`. Comparisons in words, `greater than` or
`gt`: long or cryptic, while `>` is the word of arithmetic everyone reads; words stay for logic and membership
(`in`, `is`). `&&`, `||` and `!` as other spellings of the words: two ways to write one thing; they stay errors that
suggest the word. `foo is bar if baz` without `else` as an optional: a declared name would hold `none` by surprise.
A migration tool or teaching errors for the old forms: Race has not been released, and no code uses them.
