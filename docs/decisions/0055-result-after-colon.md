# 0055. The result type follows `:`, parentheses are always written

Date: 2026-12-02. Status: accepted (before P2). Amends [0033](0033-generators.md) and
[0049](0049-conversions-with-as.md), whose signatures used `->`; [0007](0007-errors-as-values.md) is already superseded.

**Context.** [Syntax v1](../design/syntax.md) (section 2, decision [0054](0054-syntax-before-p2.md)) wants one way to
write a type after a name: a variable, a field and a parameter write `name: Type`, but a function wrote `-> Type`, the
arrow of Rust. A function without parameters could also drop its parentheses (`fn main`), and in an
interface `fn tag: text` would then read as a property.

**Decision.** The result of a function and of a function type is written after `:`:
`fn take(name: text): Product ! StockError`, `fn(int, text): bool`. `! E` still follows the result. A function always
lists its parameters in parentheses, even without any: `fn main()`, `fn tag(): text`. The lexer still reads `->`, so
that `race` reports `result-arrow` once, reads it as the `:` and gives a whole tree; a missing list is
`function-parentheses`.

**Rejected.** Keeping `->` beside `:`: two ways to say a type. Optional parentheses: the ambiguity with a property in
an interface, and a rule to learn. Dropping `->` from the lexer: the old form would give a cascade of errors.
