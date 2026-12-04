# User types

Race takes its statements from Python, and its types and their members from C#:

- `struct`: plain data, copied by value.
- `record`: a struct whose fields are all `readonly`; `.with(...)` gives a modified copy.
- `class`: an object with one owner at a time, moved on assignment; its methods change it in place.
- `enum`: one of several variants, each with its own fields.
- `interface`: properties, methods and default methods, which become a Rust trait.

Inside a type, a member is reached by its bare name and `self` is the whole value; a local cannot take a member's name,
so a bare name is never ambiguous.

A class `extends` one class, then `implements` interfaces. It is open unless `sealed`, and an `abstract` class is never
built. Only a `virtual` or `abstract` member can be replaced, `override` is required, and `base.speak()` calls the
parent's version. An interface `extends` interfaces, and `extend text` adds members to a type that exists. In Rust, a
class is one struct that holds its parent's struct, and a class with children also gets a trait; a `Box` or an indirect
call through a parent class is a cost that Race reports.

**Rejected.** Leaving inheritance out because Rust has none: a trait and an embedded struct express it. Several parent
classes: two versions of one field or method. Classes closed by default: a C# developer expects them open.
`class Dog : Animal`: `:` means "of type". `extend` as a keyword: `xs.extend(ys)` must keep working. `trait`: C#
developers know `interface`.

Replaces: 0013, 0021, 0063.
