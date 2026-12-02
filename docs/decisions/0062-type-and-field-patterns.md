# 0062. Patterns of types and fields, and `ok` without a name

Date: 2026-12-02. Status: accepted (before P2). Amends [0049](0049-conversions-with-as.md), which turned an interface
into an optional with `as`, and [0008](0008-optionals.md), whose `is` tests a pattern that can now name a type.

**Context.** [Syntax v1](../design/syntax.md) (sections 5 and 7, decision [0054](0054-syntax-before-p2.md)) wants one
way to ask "is this a `Dog`?", the one C# and Python developers know, and the same `:` for "of type" everywhere. An
`as` that gives an optional was a second way, and struct patterns waited in `IDEAS.md`.

**Decision.** Where a pattern is tested, a `match` arm or an `is`, at any depth, `name: Type` matches a value of that
class or interface and binds it: `c: Circle =>`, `if animal is d: Dog`, `err e: OutOfStock =>`, `some d: Dog`,
`(d: Dog, 0)`. Its type is a value type, and a guard or `|` follows it. Inside `Type(...)`, an element is a field
pattern: by position, `Point(x, 0.0)`, or by name, `Order(status: Paid, total: t)`; a typed element is written by
name, `Box(item: d: Dog)`. `ok` stands alone, `ok =>`, when its value is not used (`ok _` stays valid); `err` always
names the error, `err e =>`, and `err` alone, `err _` or `err: Type` is the error `error-needs-name`. Where a pattern
is tested, `ok` and `err` are never names (`err err` and `some err` give that error); as the name of a variable or of
a loop they still declare a name. The conversion of an interface with `as` is gone from spec 5.4.

**Errors.** A `:` that ends the line is still `header-colon`; in a map key, a slice bound and a text hole it keeps its
meaning, and parentheses allow a type pattern there. Where names are declared (a variable, `for`), `x: int` keeps its
old error.

**Rejected.** `Dog d` and `d as Dog`: another shape for the same test. A struct pattern with `{ x: 0 }`: braces mean
a map. Checking the field names and their order: that is for the checker of P2.
