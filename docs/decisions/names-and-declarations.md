# Names and declarations

`is` gives a name its value, `=` changes it, and `:` names an argument. `rate is 0.035` declares a variable that cannot
change, `mut balance is 0.0` one that can. Constants (`const LIMIT is 10`), type aliases (`type Id is int`) and default
values use `is` too, so a declaration and a change never look alike. A statement that starts with a name and `is`
declares, since a test alone on a line would do nothing; inside an expression, `is` tests a pattern.

A variable is declared with a value, lives until the end of its block, and never hides another; assigning a name that is
not declared is an error that suggests `total is 0`.

A name uses only ASCII letters, digits and `_`, in every version. Names that look alike but differ, such as a Latin `a`
and a Cyrillic `а`, can hide what code does, and a name that not everyone can type narrows who can work on the code.

Every item and member states its visibility first, `public`, `internal`, `protected` or `private`: a default would be a
choice nobody made. This rule is deferred with everything outside the [core](scope-of-the-first-version.md): until five
outside users have given feedback, an item with no visibility word is private, and the reader still reads `private`.

**Rejected.** `x = 1` as a declaration, as in Python: a typo creates a variable, and block scope cannot map cleanly to
Rust. `let` and `var`: two unrelated words. `def x as 1`: a word that carries nothing, which Python developers read as
the start of a function. `=` for constants and defaults: `x = 1` would mean two things, depending on the line. A word
such as `matches` for the pattern test: longer, and C# developers already read `x is Pattern` as a test.

Replaces: 0003, 0018, 0020, 0034, 0043, 0046.
