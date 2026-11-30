# 0049. Conversions are written `value as Type`

Date: 2026-11-30. Status: accepted (P1). Amends [0019](0019-builtin-types-lowercase.md) (conversions as calls to the
type, `int(x)`).

**Context.** A conversion was a call to the type, `float(n)`, `u8(crc & 0xFF)`, as in Python. It reads as a function
named after a type, and gives no way to convert to a type of the program or from an interface to a class. C# writes
`obj as T` and tests with `obj is T name`; Rust writes `x as u8` and `.to_string()`.

**Decision.** A conversion is `value as Type`: `n as float`, `byte as u16`, `count as text`, `"{ratio as float:.2}"`.
Between numbers it never fails and follows Rust's `as`: low bits kept between integers, a float cut toward zero and
saturated. `x as text` writes the value as `print` does. A type converts from another when it declares `public static
fn from(value: Other) -> Type`, which becomes `impl From` in Rust. A value of an interface type converts to a type that
implements it as an optional, `none` when it has another type: with `is some`, this is C#'s `obj is T name`. Any other
pair is the error `invalid-cast` (P2). `as` binds tighter than arithmetic and looser than a sign, `**` and postfix, as
in Rust: `a * b as float` is `a * (b as float)`; after a named type, `<` starts its type arguments. The Python habit
`float(n)` is the error `convert-with-as`, which writes the fix. Parsing text keeps its own functions, `int.parse(s)`,
since it can fail. The examples are rewritten; their expected Rust, already `as` casts, does not change.

**Rejected.** Keeping `float(n)` beside `as`: two ways to write one thing. `"42" as int` as a parse: a conversion that
can fail would hide the failure that `int.parse` returns as an optional. A conversion that fails on overflow (`300 as
u8` an error): Rust's `as` keeps the low bits, and the methods `checked_*` and `wrapping_*` say the intent when it
matters.
