# Documentation comments

`///` and `//!` comments are RaceDoc: Markdown, tags in a fixed order from `@param` to `@example`, and links to
symbols such as `[Product.name]`. RaceDoc takes rustdoc's readable text and runnable examples, the strict tags of
TSDoc, and the compiler checks of C# XML documentation: a wrong parameter name, a broken link or an example that no
longer passes is an error, not a stale comment. The [RaceDoc specification](../spec/racedoc.md) gives the format.

Each RaceDoc comment becomes a rustdoc comment and each example a Rust doctest, so `cargo doc` renders them and
`cargo test` runs them. A file with `public` items becomes a library crate, since only a library runs doctests.

**Rejected.** XML comments: unreadable. Free-form tags: nothing to check. Rust code in examples: a Race program is
written in Race. A test runner of Race's own: it would duplicate rustdoc. Examples that see private items: rustdoc
would neither show nor run them as examples.

Replaces: 0026, 0029.
