# Built-in types and conversions

Built-in types are lowercase keywords: `int` and `float` (64 bits), `decimal`, `bool`, `char`, `text`, `never`, and
every size of Rust, `i8` to `i128`, `u8` to `u128`, `f32`, `f64`. `T[]` is a list, written as in C#, and `T[N]` a fixed
array. C# and Rust both give numbers short lowercase names, and `text` is neutral, where `String` suggests a heap string
to a Rust developer and a Python developer expects `str`.

Numbers never convert implicitly, but an integer combined with a `decimal` becomes a `decimal`. `int / int` truncates
toward zero, and an overflow stops the program in every build mode. `value as Type` converts and never fails, as Rust's
`as` does between numbers: `n as float`, `count as text`, `s as u8[]`. What can fail has a function: `int.parse(s)`
gives an `int?`. Generic arguments are written only in types, so that `<` is never ambiguous.

**Rejected.** Python's `/` that always gives a float, and `//`: surprising next to typed integers, and `//` starts a
comment. Integers of any size: slow. Wrapping on overflow in release builds: unsafe. Conversions written as calls,
`float(n)`: they read as functions named after a type. `"42" as int` as a parse: it would hide a failure. `300 as u8` as
an error: Rust's `as` keeps the low bits, and the methods `checked_*` and `wrapping_*` say the intent when it matters. A
turbofish, `::<>`: Rust jargon.

Replaces: 0010, 0014, 0019, 0049.
