# Text, ranges and indexes

Every text literal is interpolated, with no prefix: `"Total: {total:.2}"`. A text counts in characters, the Unicode
scalar values that Python counts, and is stored in UTF-8, as in Rust, so that an exchange with a Rust library converts
nothing. `range(start, stop, step)` counts as in Python, the stop excluded; a slice is `xs[a:b]`, a size the property
`length`. An index or a bound out of range stops the program, where Python shortens a slice in silence and hides a wrong
bound. A negative literal, `xs[-1]`, counts from the end.

Variable negative indexes and integer indexes on a text are removed, because they cost speed in the generated Rust: an
index that may be negative went through a helper, which cost 10 to 40% in some loops and 3.5 times in a plain scan, and
an index on a text walks it from its start. Removing them accepts that `xs[i]` differs from `xs[-1]` when `i` is -1: a
negative index computed at run time is out of range. The change is applied: the specification, the examples and
`race-std` no longer have them.

A character that changes the direction of text, such as U+202E, is an error in a comment, and a literal writes it as an
escape, `\u{202E}`: such a character can make an editor show code in another order than the one the compiler reads
(Trojan Source).

A regular expression is a literal, `/\d+/i`, checked when the program is compiled, in the syntax of Rust's `regex`
crate, whose matches take a time linear in the text.

**Rejected.** An `f` prefix: two kinds of text. `..` and `..=`: two operators, and off-by-one traps. `len(x)`, a free
function: a property reads better. Text stored as in Python, with 1, 2 or 4 bytes per character: converted at each
exchange with a library. `fancy-regex`: with its look-around, a pattern can hang a server on hostile input. A pattern
written as a text: each backslash doubled, and checked only when the program runs.

Replaces: 0006, 0023, 0041, 0044, 0068.
