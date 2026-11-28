# 0010. `Int` is 64-bit, no implicit conversion, overflow panics

Date: 2026-11-27. Status: accepted (P0); amended by [0019](0019-builtin-types-lowercase.md): built-in types are lowercase (`int`, `float`, `u8`).

**Decision.** `Int` is `i64` and `Float` is `f64`; sized types exist (`UInt8`, `Int32`...). There is no implicit
conversion: `Float(n)`, `Int(x)` and `UInt8(n)` behave like Rust `as`. `Int / Int` truncates and `%` keeps the sign
of the dividend. Overflow panics in every build mode. `**` is the power operator. Indexes are `Int`; the emitter uses
`usize` where it can prove that this is safe.

**Rejected.** Python's `/` that always returns a float, and `//` (surprising next to typed integers; `//` also looks
like a C# comment). Arbitrary-precision integers (slow). Silent wrapping in release builds (unsafe).
