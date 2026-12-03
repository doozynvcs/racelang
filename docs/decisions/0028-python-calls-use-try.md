# 0028. Python calls are fallible: `try` and `PyError`

Date: 2026-11-28. Status: accepted (P0); amended by [0067](0067-errors-are-classes.md): `PyError` is a class that
extends `Error`, with a trace of the `.race` lines. Supersedes [0015](0015-python-exceptions.md).

**Context.** 0015 let Python exceptions travel silently. With `try` as a prefix that covers a whole expression,
marking Python calls costs one word per line, and the rule "every failure point is visible" (0007) has no exception.

**Decision.** Every Python call can fail with `PyError`. A function that calls Python declares `! PyError` (or
`! Error`) and writes `try` on the expression. If a `PyError` reaches the end of `main`, the traceback is printed and
the exit code is 1. Python objects are `PyObject`. Catching specific exceptions comes in P5.

**Rejected.** Silent propagation (0015: the only invisible failure path in the language). Converting exceptions to
`Error` automatically (loses the traceback).
