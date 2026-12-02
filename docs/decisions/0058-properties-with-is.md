# 0058. A member takes its value with `is`, a property included

Date: 2026-12-02. Status: accepted (before P2), amended by [0065](0065-get-and-set.md). Amends [0043](0043-is-gives-a-value.md) (the member default) and
[0021](0021-struct-record-class-interface.md) (the property `name: T => e`).

**Context.** [Syntax v1](../design/syntax.md) (section 3.4, decision [0054](0054-syntax-before-p2.md)) gives `is` one
meaning, "gives a name its value". A property written `total: int => price * quantity` used another sign for the same
thing, and left `=>` with three jobs: lambdas, `match` arms and properties.

**Decision.** `is` gives a member its value, a stored field and a computed property alike:
`public total: int is price * qty`, `public lazy table: u16[256] is build()`,
`public is_open: bool is match self`. The parser reads one member shape and does not tell them apart; P2 does: an
initializer that reads an instance member (a field, a property, a method or `self`) is a computed property,
evaluated at each read and never assigned; any other is a stored field with a default, evaluated once when the value
is built. `lazy` computes once, on the first read. A `match` value ends with its arms, as after `is` in a variable.
`name: T => e` gives `property-arrow` once and is read as `is`. `=>` is left to lambdas and `match` arms. The canonical
form (spec 3.5) changes with it: `race fmt` keeps the author's single blank line between two fields, where it removed it
between stored fields, since the parser no longer tells a computed property from a stored field.

**Rejected.** Keeping `=>` for properties beside `is` for defaults: two signs for one idea. Telling the two apart by
syntax (a keyword such as `get` or `computed`): the initializer already tells, and C# forbids a field initializer that
reads the instance, so the two never mix.
