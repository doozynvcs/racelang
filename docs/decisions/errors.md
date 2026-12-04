# Errors

Race has no exceptions. A function that can fail says so in its signature, `: T ! E`, and every call site handles the
failure: ignoring it is a compile error. An error is an object of a class that extends `Error`, with a `message`, a
`source` (its cause) and a `trace`; Python and C# developers know error classes. `fail X(...)` leaves with an error;
`try expr` passes on the failure of every fallible call in `expr`, and converts an unrelated error through a `from`
function that keeps it as the cause; `x else y` replaces a failure with a value; `match` takes `ok v` and `err e`.
Each `fail` and each `try` adds its function and its line to the trace, which an error that reaches the end of `main`
prints.

In Rust, `T ! E` is `Result<T, Failure>` for every `E`: one box holds an error of any class, and the trace costs
nothing until an error happens.

**Rejected.** Exceptions with `try` and `catch`: a hidden way out of a function, with no Rust equivalent. A postfix
`?`: easy to miss in a long line. `??`: symbol soup. Enums as errors: they print as code, cannot grow in another file,
do not convert, and do not say where the program failed. One Rust enum per error class: a child in another package
could not join it. A trace only for `! Error`: the line would be missing exactly where a small function failed. A Rust
backtrace: its lines are not those of `.race`, and it costs far more.

Replaces: 0007, 0022, 0067.
