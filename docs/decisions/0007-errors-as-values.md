# 0007. Errors are values: `T ! E`, `raise`, `?`, `??`

Date: 2026-11-27. Status: superseded by [0022](0022-errors-fail-try-else.md) (2026-11-28).

**Decision.** A fallible function declares `-> T ! E`, lowered to `Result<T, E>`. `raise e` fails; it is an
expression, so `x ?? raise e` works. Postfix `?` propagates. `??` gives a fallback. `match` handles `Ok` and `Err`.
`Error` accepts any error (`Box<dyn Error>`), and `raise "text"` works when the error type is `Error`. Ignoring a
failure is a compile error. Error types print in their debug form in v0.

**Rejected.** Exceptions with `try`/`except` (hidden control flow, no Rust equivalent). `throw` (Python developers know
`raise`). Propagation without `?` (the point where a call can fail must be visible).
