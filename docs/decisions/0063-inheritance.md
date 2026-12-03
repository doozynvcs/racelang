# 0063. Classes inherit, interfaces extend interfaces, and `extend` adds to a type

Date: 2026-12-02. Status: accepted (before P2), amended by [0064](0064-constructors.md),
[0065](0065-get-and-set.md), [0066](0066-copy-words.md) and [0069](0069-evaluation-order-and-classes.md) (the Rust of a
class with children). Supersedes [0021](0021-struct-record-class-interface.md); amends
[0020](0020-mandatory-visibility.md), which rejected `protected`, `sealed` and `partial`.

**Context.** [Syntax v1](../design/syntax.md) (sections 3.1, 3.2, 3.5 and 3.6, decision
[0054](0054-syntax-before-p2.md)) takes the types and their members from C#. Decision 0021 had no inheritance, since
Rust has none; a trait, and a struct that each subclass embeds, express it, at a cost that Race can show.

**What stays of 0021.** A `struct` is plain data, copied by value; a `record` has only `readonly` fields and
`.with(...)`; a `class` object has one owner, moves on assignment, and its methods change it in place; `.copy()`
duplicates it; an `interface` has required and default methods, and `implements` lists interfaces. Members are reached
by their bare name, `self` is the whole value, and a local cannot take a member's name. Construction is positional,
then named.

**Decision.** A class `extends` one class, then `implements` interfaces. Classes are open unless `sealed`; an
`abstract` class is never built, and an `abstract` method has no body. Only a `virtual` or `abstract` member can be
overridden, `override` is required, and `sealed override` stops it there. `base.speak()` calls the parent's version.
`protected` is a visibility: the class and its subclasses. A `static class` has only static members; a `partial class`
is written in several files. An interface `extends` interfaces and declares properties, `name: text`, read only.
`extend text` adds members to an existing type, seen where its module is imported. A value used through a parent class
is boxed and its `virtual` methods are called indirectly: each is a reported cost.

**Parser.** It reads any modifiers on any declaration, and `extends` with several types on any type: P2 checks which
go together. `extend` stays a name but at the start of a member, after its modifiers, where a type follows.
`class Dog(Animal)` and `class Dog : Animal` give `inheritance` once. A keyword in the place of a name gives
`reserved-word` once and is read as the name.

**Rejected.** Several parent classes (two versions of one field or method). `private protected` and
`protected internal` (rare). Classes closed by default (a C# developer expects them open). `extend` as a keyword:
`xs.extend(ys)` must keep working. `class Dog : Animal`: `:` means "of type".
