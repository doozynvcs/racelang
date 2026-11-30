# 0044. Regular expression literals: `/pattern/flags`

Date: 2026-11-30. Status: accepted (P1).

**Context.** A pattern written as text doubles every backslash (`"\\d+"`), is only checked when the program runs, and
is compiled again at each call unless the author stores it. JavaScript, Perl and Ruby write patterns as literals,
and programs that read logs, forms or files use them all the time.

**Decision.** `/pattern/flags` is a literal of type `Regex` (spec 2.4, 15.7). The lexer reads a `/` as the start of
a pattern where a value is expected, and as division after a value (a name, a literal, `)`, `]`, `}`, `true`,
`false`, `none`, `self`), as JavaScript does; `//` always starts a comment. The pattern is read as written, on one
line, without holes; `\/` is a `/`, and a `/` inside a class needs no escape. The flags are `i`, `m`, `s` and `x`,
each at most once; JavaScript's `g` is an error that points to `find` and `find_all`. The pattern follows the syntax
of Rust's `regex` crate and is checked at compile time (P2); the generated crate keeps each literal in a `static`
`LazyLock<Regex>`, compiled on first use (spec 17, rule 31). Example 34 shows it. New diagnostics:
`unterminated-regex` and `invalid-regex-flag` now, `invalid-regex` with P2.

**Rejected.** `fancy-regex`: it adds look-around and back-references, but loses the guarantee that a match runs in
time linear in the text, so a pattern could hang a server on hostile input (ReDoS). A prefixed text, `re"..."`, or
`Regex("...")` with raw text: less known than the slashes, and the second is checked only at run time. The `g`
flag: whether to find one match or all is the method's choice in Race and in the `regex` crate.
