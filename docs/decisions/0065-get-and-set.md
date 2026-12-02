# 0065. A property computes with `get` and `set(value)` blocks

Date: 2026-12-02. Status: accepted (before P2). Amends [0058](0058-properties-with-is.md), which left a computation
that needs statements without a form, and [0063](0063-inheritance.md), whose interface properties were read only.

**Context.** [Syntax v1](../design/syntax.md) (sections 3.4 and 3.6, decision [0054](0054-syntax-before-p2.md)): `is`
gives a property its value when one expression is enough. When the computation needs statements, or the property is
written, the property needs blocks, and `get` and `set` must stay names, since `map.get(key)` and `set is Set()` are
Race.

**Decision.** Under a field line, an indented block of accessors: each line is modifiers, then `get` or `set`. `get`
has a block that returns the value. `set(value)` has a block, and the author names the value, with no type:
`set(value)`. A bare `set` line, with or without a visibility and no block, declares who may write: `private set`
under a stored field (read wherever the field is visible, written only inside the type), and `set` under an interface
property, which makes it writable. An interface property may also have a `get` block, as a default method. `get`
always has a block, in an interface too: `name: text` alone already reads. `get` and `set` may come in either order.
`get` and `set` are read as accessors only in that block; elsewhere they are ordinary names, a field, a method, a
parameter or a named argument included.

**Parser.** `FieldDeclaration` has an optional `AccessorBlock` of `AccessorDeclaration`s: modifiers, the keyword (an
identifier), an optional parameter list and an optional block. A block under a field line that does not start with an
accessor keeps the error of an indentation that opens nothing. `set(value)` with a block and no `get` with a block
gives one `set-without-get`, on the `set`, whether the field has an `is` value or not, unless an accessor line is
already in error (an error in a body does not hide it). A name followed by `:` and a type under a field is a field,
not an accessor, unless it has no modifier and a block under it: `get: int` and its block is an accessor written with
a type, one `unexpected-token`. `set(value,)`, which `race fmt` writes for a list over several lines, is read as
`set(value)`. One error, from an existing diagnostic, and a whole tree, for each habit: `set` with a block and no
`(value)` (`unexpected-token`), a `get` without a block, anywhere (`expected-block`), a line that goes on after `get`
or `set` (`get -> int`, `set value`: `unexpected-token`, and its block is skipped), `get()`, `set(value: float)`,
`set(a, b)` and `get => x` (`unexpected-token`), `get:` and `set(value):` (`header-colon`), `get { return x }`
(`braces-block`). `race fmt` keeps the order, writes no blank line between accessors, and puts one blank line around a
property with accessors, as around a function.

**Left to P2.** An `is` value together with a `get` block, two `get` or two `set`, modifiers other than a visibility on
an accessor, a `get` block with a bare `private set`, `lazy` with accessors, and what an accessor may read or assign.

**Rejected.** `set` alone: a value written and never read gives nothing back, which `set-without-get` says. An
implicit `value`: a name that comes from nowhere, and a second meaning for a name the author cannot see. Keywords
`get` and `set`: `map.get(key)` must keep working. `get => x`: `=>` stays with lambdas and `match` arms (0058).
