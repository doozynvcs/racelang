# 0067. An error is a class that extends `Error`

Date: 2026-12-03. Status: accepted (before P2). Amends [0022](0022-errors-fail-try-else.md), whose errors were enums;
[0026](0026-racedoc.md) and [0029](0029-racedoc-examples-are-doctests.md), whose `@fails` and `fails(...)` named a
variant (and [RaceDoc](../spec/racedoc.md), which asks a doc comment on every `public` member, now spares an
`override`); [0028](0028-python-calls-use-try.md), whose `PyError` had no trace of the `.race` lines; and
[0064](0064-constructors.md), which built every type without an `init` from its fields.

**Context.** [Syntax v1](../design/syntax.md) (section 5, decision [0054](0054-syntax-before-p2.md)): an enum of errors
printed as code (`BadNumber { key: "workers", value: "many" }`), could not grow in another file, did not convert, and
did not say where the program failed. Python and C# developers know error classes.

**Decision.** An error is an object of a class that extends `Error`, whose members are `message`, `source` (the cause)
and `trace`. Enums are no longer error types. `IoError` and `PyError` are such classes.

- `fail X(...)` builds the error and leaves the function; `fail "text"` builds an `Error`; `fail e` fails again.
- `err e: OutOfStock =>` matches a class and its children. A `match` on a result ends with `err e =>`, or with
  `err e: E =>` for the declared error `E`.
- `try` accepts a child where its parent is declared. An unrelated error converts through
  `public static fn from(error: ParseError): ConfigError`, and stays as the `source` of the new one. Code also gives a
  cause by hand: `ConfigError("bad file", source: e)`.
- Each `fail` and each `try` adds its function and its line to the trace, for every error, `! IoError` and `! PyError`
  included. An error that reaches the end of `main` prints its message, its trace, then each cause.
- A child with neither an `init` nor a field of its own is built like its parent.
- In RaceDoc, `@fails` and `fails(...)` name an error class, which covers its children. An `override` needs no doc
  comment: it keeps the one of the member it replaces.
- `throw` and `raise` before a value give the error `throw`, and a `try` block gives `try-catch`. `throw`, `raise`,
  `catch`, `except` and `finally` stay names elsewhere.

In Rust (spec 17, rules 41 to 46), `T ! E` is `Result<T, Failure>` for every `E`: one box for an error of any class. The
support code is the crate `race-std`, in `packages/race-std/`. This decision changes the expected Rust of the 14
examples that fail: 04, 07 to 12, 15, 24 and 26 to 30.

**Rejected.** Enums and classes, both as errors: two ways to write one thing. Exceptions: a hidden way out of a
function. One Rust enum per error class, which lists its children: a child in another package could not join it. A
trace only for `! Error`: the line is missing exactly where a small function failed. A backtrace of Rust: its lines
are not those of `.race`, and it costs far more.
