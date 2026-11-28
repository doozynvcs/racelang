# 0006. Every string is interpolated

Date: 2026-11-27. Status: accepted (P0), taken from the README.

**Decision.** `"Best trade: {best}"` interpolates without a prefix. A hole takes any expression, including string
literals, and an optional Rust format spec (`{price:.2}`, `{name:<12}`). Literal braces are `{{` and `}}`. Multi-line
strings use triple quotes; the indentation of the closing delimiter is removed from every line (the C# and Swift
rule). Char literals use single quotes.

**Rejected.** An `f` prefix (two kinds of strings). Single-quoted strings (one way). Raw strings (later, see
IDEAS.md).
