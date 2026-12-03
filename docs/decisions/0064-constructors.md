# 0064. A type is built by `init`, and `static init` runs once

Date: 2026-12-02. Status: accepted (before P2), amended by [0067](0067-errors-are-classes.md): a child with neither an
`init` nor a field of its own is built like its parent. Amends [0063](0063-inheritance.md) and
[0021](0021-struct-record-class-interface.md), which left construction positional, then named, with `static fn new`
as the usual way to run code while building.

**Context.** [Syntax v1](../design/syntax.md) (section 3.3, decision [0054](0054-syntax-before-p2.md)) wants one way
to build a type. The examples built a `RingBuffer` and a `TokenBucket` through `static fn new`, a convention that the
language did not know: `RingBuffer.new(5)` looked unlike `Point(1.0, 2.0)`, and nothing said a `readonly` field could
be set there.

**Decision.** `init(...)` is the constructor of a `struct`, `record` or `class`: `Type(...)` calls it, and a type
without one is built from its fields. It may fail, `! E` after the parameters as for a function. In a subclass,
`base.init(...)` is its first statement. A `readonly` field is assigned only in `init`. In an `init` only, a parameter
may take a field's name: the bare name is the parameter, `self.name` the field. `static init` runs once, before the
first use of the type, with no visibility, no parentheses and no parameters. `static fn new` goes; `static fn` stays
for static functions that are not constructors.

**Parser.** `InitDeclaration` has modifiers, `init`, an optional parameter list, an optional `! E` and a block. `init`
stays a name: it starts a constructor only at the start of a member, after its modifiers, when `(` follows (with no
modifier, only if a block follows the line, so a variant `init(x: int)` keeps its meaning), or as `static init` alone
on its line. `public init: int`, `init is 3`, `f(init: 1)` and `base.init(name)` are unchanged. `init(...)` states its
visibility like every member: `missing-visibility` once. `static init()` or `static init(x)` (parentheses), `static
init:` (a header colon), a result type (`public init(): Dog`) and an `init` without a block each give one error, from
`unexpected-token`, `header-colon` and `expected-block`, and a whole tree. P2 checks the rest, as for every
combination of modifiers: a visibility on a `static init`, `readonly` outside `init`, `base.init` first. A doc comment
before an `init` documents it (`@param`, `@fails`).

**Examples.** The `static fn new` of examples 14 and 25 become `init`, and `RingBuffer.new(5)` becomes
`RingBuffer(5)`. The expected crates keep their `pub fn new`, which an `init` lowers to; only the module comment
changes, from "a static constructor" to "a constructor", in `main.race` and in the Rust that repeats it.

**Rejected.** `fn init`: the keyword `fn` adds nothing, and `init` is no function. Keeping `static fn new` beside
`init`: two ways to build a type. A keyword `init`: `base.init(name)` and a field named `init` must keep working. A
`static init` with parentheses: it takes nothing to pass.
