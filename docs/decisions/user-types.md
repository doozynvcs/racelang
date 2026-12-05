# User types

Race takes its statements from Python, and its types and their members from C#: `struct`, `record`, `class`, `enum` and
`interface`. Inside a type, a member is reached by its bare name and `self` is the whole value; a local cannot take a
member's name, so a bare name is never ambiguous.

A class `extends` one class, then `implements` interfaces, and is open unless `sealed`. An interface `extends`
interfaces, and `extend text` adds members to a type that exists. In Rust, a class is one struct that holds its parent's
struct, and a class with children also gets a trait; a `Box` or an indirect call through a parent class is a cost that
Cartable reports.

**Rejected.** Leaving inheritance out because Rust has none: a trait and an embedded struct express it. Several parent
classes: two versions of one field or method. Classes closed by default: a C# developer expects them open.
`class Dog : Animal`: there, `:` would read as "of type". `extend` as a keyword: `xs.extend(ys)` must keep working.
`trait`: C# developers know `interface`. `self.` before every member: noise.

Replaces: 0013, 0021, 0063.
