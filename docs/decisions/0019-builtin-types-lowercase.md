# 0019. Built-in types are lowercase keywords; `T[]` lists, `T[N]` arrays

Date: 2026-11-28. Status: accepted (P0). Supersedes the type part of [0003](0003-declarations-and-types.md); amends [0010](0010-numbers.md).
Amended by [0049](0049-conversions-with-as.md): conversions are `value as Type`.

**Context.** `Int`, `UInt16`, `Float32` and `List<T>` hid Rust's precise numeric types behind new names. C# and
Rust both use short lowercase names.

**Decision.** Built-in types are reserved lowercase keywords: `int` (i64), `float` (f64), `decimal`, `bool`, `char`,
`text`, `never`, and every Rust size: `i8` to `i128`, `u8` to `u128`, `f32`, `f64`. `T[]` is a list (`Vec<T>`), as
in C#; `T[N]` a fixed array (`[T; N]`). `Map<K, V>`, `Set<T>` and library types stay PascalCase. Conversions are
calls: `int(x)`, `u8(n)`, `text(x)`; parsing is `int.parse(s)`.

**Rejected.** `String` (Rust programmers expect a heap string, Python programmers `str`; `text` is neutral).
`List<T>` and `List<T>[N]` (two spellings for one idea). `usize` (indexes are `int`; the emitter picks `usize`).
