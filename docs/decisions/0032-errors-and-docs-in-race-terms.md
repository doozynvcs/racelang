# 0032. Every error and every documentation reaches the user in Race terms

Date: 2026-11-29. Status: accepted (P1); amended by [0038](0038-languages.md): every message exists in English and
in French; and by [0042](0042-diagnostic-codes.md): every diagnostic is in one catalog, with a code.

**Context.** A Race program runs as Rust and calls Python. Errors can come from Race's analysis, from rustc (often
about code Race generated: derives, iterators, PyO3 glue) and from Python at run time. Documentation comes from
RaceDoc, Python docstrings and rustdoc. Showing each source in its own format would leak Rust and Python into the
product.

**Decision.** One diagnostic model (a slug, a message with its fix, a span in a `.race` file) and one renderer
(`DiagnosticFormatter`, then `--json` in P3) for every source. Race reports what it can before rustc runs. A rustc
error is mapped through the source maps to the Race construct that produced its code, even when the user did not
write that code, and explained in Race terms (P3). A Python exception keeps its message and its Python frames, with
the `.race` lines that led to the call (P5). Documentation follows the same rule: hover and completion show RaceDoc,
the docstrings extracted with a Python API (P5, P6) and the rustdoc of a crate (P8) in one presentation.

**Rejected.** Passing rustc or Python output through unchanged (Rust jargon and the wrong file). A separate error
format per source. Documentation for Race code only.
