# Diagnostics

An error is told in Race terms, on a `.race` line, whatever found it: Cartable itself today, rustc and Python later. One
model (a slug, a message with its fix, a place) and one renderer serve every source, since output passed on unchanged
would show Rust jargon in the wrong file.

Every diagnostic of the compiler and of the command line is an entry of one catalog, `DiagnosticCatalog`, which holds
what Cartable reports today and, marked planned, what the specification already names. Its slug, such as
`declare-with-is`, is its identity: the output shows `error[declare-with-is]`, and `cartable explain` and the
[reference](../diagnostics.md) use it. A slug is never translated, renamed or reused; an entry that Cartable stops
reporting stays, marked removed. Its code of four hexadecimal digits, such as `4501`, holds a category (`4`, syntax), a
subcategory (`5`, habits of other languages) and a number: it files the entries and tells close slugs apart.

**Rejected.** A number in the brackets, `error[RACE0605001]`: a number says nothing to a reader, a name does. The slug
alone: close slugs are hard to tell apart and to sort. A code that never changes: it would tie the filing to its first
draft. A catalog in XML: a C# catalog is checked by the compiler. Every error that later work might report, listed now:
the entries would freeze designs that do not exist yet.

Replaces: 0032, 0042.
