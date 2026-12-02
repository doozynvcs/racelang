# 0066. `copyof`, `cloneof` and `original` say what happens to a value

Date: 2026-12-02. Status: accepted (before P2). Amends [0009](0009-value-semantics.md), whose compiler chose every move,
copy and clone without a word from the author, and [0063](0063-inheritance.md), which took over from 0021 the `.copy()`
of a class.

**Context.** [Syntax v1](../design/syntax.md) (section 4, decision [0054](0054-syntax-before-p2.md)): the compiler still
chooses, but an author sometimes needs to say what must happen: a cheap copy, a full duplicate, or no copy at all.
`.copy()` was a method that only classes had, and a value that moved gave no way to say so.

**Decision.** Three prefix words, keywords, that go before any value: an argument, a named argument, a `return`, a
field's value, an element, a lambda's body, `for x in cloneof xs`, a text hole.

| Written | Meaning | Rust | Cost |
|---------|---------|------|------|
| nothing | the compiler chooses | move, `&`, `&mut`, a copy or `clone` | a copy that allocates is reported |
| `copyof x` | a bitwise copy of a small value | `Copy` | free; on another type, an error that suggests `cloneof` |
| `cloneof x` | a full duplicate, of any type that allows it | `.clone()` | may allocate, reported |
| `original x` | `x` itself, never a copy | a move or `&mut` | none |

They bind exactly like a sign (`-x`, `~x`): `cloneof a + b` is `(cloneof a) + b`, `cloneof x as T` is
`(cloneof x) as T`, `cloneof xs |> map(f)` is `cloneof (xs |> map(f))` and `cloneof x ** 2` is `cloneof (x ** 2)`.
A word goes before a name, a literal, a text, `(`, `[`, `{`, `~`, a built-in type, `self`, `base`, another of the three
words, or `async`, `await`, `spawn` and `unsafe`; before `-` or a regular expression it is a name (`/` divides after
it), so `cloneof (/re/)` and `copyof (-x)` take parentheses; before `try`, `fail`, `lambda`, `match` or `not` (not
`not in`) it gives one `expected-expression`, as a sign does. `.copy()` goes: `cloneof` takes its role. A word used as
a name gives one `reserved-word` that says it is a keyword, also where no value can follow: `print(original)`,
`x is original`, `original.name`. `original (x)` and `original [0]` are the word before a value. `race fmt` writes one
space after the word, also before a parenthesis.

**Left to P2.** What a small value is (numbers, `bool`, `char`, and tuples, fixed arrays, structs, records and enums
made only of those; a class never is), the error of `copyof` on another type, and that `original x` blocks the use of
`x` while the new name is in use (spec 12).

**Rejected.** A method (`x.clone()`): it hides what the compiler does behind a name any type may define. Symbols (`&x`,
`*x`): Rust's, and a second meaning for operators. A word after the value (`x copyof`): the pipe already reads left to
right. A single word with a mode: three costs, three words.
