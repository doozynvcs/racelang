# Operators, optionals and patterns

Logic is written in words, comparison and arithmetic in symbols: `and`, `or`, `not`, `xor`, `in`, `is`. Words read
better than `&&`, `||` and `!`, which are errors that suggest the word. Bitwise operators bind tighter than comparisons,
so `x & 1 != 0` works as in Python. The conditional value is `a if c else b`, as in Python, and its `else` is required,
since what is declared always has a value. Comparisons chain when they go one way: `0 <= x < 10` is `0 <= x and x < 10`,
with `x` evaluated once.

Nothing is null. `T?` holds a `T` or `none`, and must be handled. `x else y` gives a fallback, which may also leave with
`return`, `break` or `continue`. `value is pattern` tests a pattern, and binds its names in the block of an `if` or a
`while`. A pattern may name a type, `d: Dog`, or fields, `Order(status: Paid, total: t)`.

**Rejected.** `nand`, `nor` and `xnor`: words of hardware languages, while `not (a and b)` reads as English.
`if c then a else b`: it reads backwards next to `is`. Chaining `==` and `!=`: each language that allows it reads it
differently. `a < b in xs`: Python reads it as `a < b and b in xs`, and a silent other meaning would be a trap. `?.`: it
would skip an absence that must be handled. Narrowing a name after `if x is not none`: flow typing is costly and unclear
in compound conditions. `is not` with bindings: a name declared by a negation. A `guard` statement: a new keyword for
what `else` already says. `d as Dog` beside the type pattern: a second way to ask the same question.

Replaces: 0005, 0008, 0060, 0061, 0062.
