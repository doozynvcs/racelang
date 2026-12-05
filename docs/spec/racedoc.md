# RaceDoc: documentation comments, v0

For people who document Race code, and for those who build its checks: the format of doc comments and what the
compiler verifies in them. Companion of [race-v0.md](race-v0.md).

Status: frozen with [race-v0.md](race-v0.md) until five outside users have given feedback. Until then, everything
beyond `///` text and one `@example` is deferred.

RaceDoc takes rustdoc as its base, because it is the most readable format and already has runnable examples and
resolved links. It adds the strict tag structure of TSDoc and the compiler validation of C# XML documentation. A doc
comment is checked like code: a wrong parameter name, a broken link or an example that no longer passes is an error,
not a stale comment.

Race compiles entirely to Rust, doc comments included: every RaceDoc comment becomes a rustdoc comment, and every
example becomes a Rust doctest. `cargo doc` renders the documentation and `cargo test` runs the examples; Race adds
no documentation tool of its own until `cartable doc` (P11), which renders the same comments with Race code.

[Example 12](../../examples/12-inventory/main.race) uses every feature described here; its expected
[lib.rs](../../examples/12-inventory/expected/src/lib.rs) shows the Rust output.

## 1. Where doc comments go

| Comment | Documents | Position |
|---------|-----------|----------|
| `//!` | the module (the file) | at the top of the file, after the optional `module` line, before `use` lines |
| `///` | the next item, field, property, method, constructor (`init`), enum variant or interface member | on the lines just above it |

A doc comment between attributes or on a local variable is an error (`misplaced-doc`).

## 2. Structure

```text
/// Removes `quantity` units of a product from stock.          <- summary: the first paragraph
///
/// Products are indexed by [Product.name].                    <- description: Markdown
///
/// @param name      Name of the product.                      <- block tags, in this order
/// @param quantity  Number of units to remove.
/// @returns         A copy of the updated product.
/// @fails NotFound  If no product is named `name`.
///
/// @example Selling some units                                <- examples, last
/// ```race
/// sold is try shop.take("Keyboard", 2)
/// print("Sold {sold.name}, {sold.stock} left")
/// ```
/// ```output
/// Sold Keyboard, 1 left
/// ```
public fn take(name: text, quantity: int): Product ! StockError
```

1. **Summary.** The first paragraph, one sentence ending with a period. Tools show it in lists and completion.
2. **Description.** Any CommonMark Markdown: paragraphs, lists, tables, emphasis, `code`, fenced blocks.
3. **Block tags.** A line that starts with `@` begins a tag. Its text continues on the next lines until a blank line
   or the next tag. Tags come in this order: `@param`, `@returns`, `@fails`, `@panics`, `@deprecated`, `@see`,
   `@inheritdoc`, `@example`.

## 3. Tags

| Tag | Form | On | Meaning |
|-----|------|----|---------|
| `@param` | `@param name  text` | functions, methods, constructors, enum variants | one parameter, or one variant field |
| `@returns` | `@returns  text` | functions and properties with a result | what the result is |
| `@fails` | `@fails Class  text` | fallible functions and constructors | when the function or the `init` fails with an error of this class or of a subclass |
| `@panics` | `@panics  text` | functions and constructors | when the function panics |
| `@deprecated` | `@deprecated  text` | anything | the item should no longer be used; `text` says what to use instead. Every use of the item is a warning (`deprecated-use`) |
| `@see` | `@see Target` | anything | a related symbol, as a link |
| `@inheritdoc` | `@inheritdoc` | members that implement an interface member | copies the interface member's documentation; text after it is added |
| `@example` | `@example [options] [title]` | anything public | an example, followed by its code (section 4) |

Tags are aligned with spaces after the name or the parameter, as above; `cartable fmt` aligns them (P1).

## 4. Examples

An `@example` tag is followed by one code fence: ```` ```race ```` or a bare ```` ``` ````. It may be followed by an
```` ```output ```` fence: the exact text the example prints.

```race
/// @example fails(OutOfStock) Asking for more than available
/// ```race
/// try shop.take("Keyboard", 5)
/// ```
```

### 4.1 Examples are doctests

Each example is translated to Rust and emitted as a rustdoc doctest (section 7). Rust compiles a doctest as a small
program that uses the package from the outside, and RaceDoc follows the same model:

- An example sees the `public` items of its package, the prelude, and its own `use` lines, which may start its code.
  Using an `internal` or `private` item is an error (`example-uses-non-public`).
- So examples exist only in libraries: in a file that has at least one `public` item (race-v0.md, section 17,
  rule 3). An example in a file without `public` items is an error (`example-without-library`).
- The code is the body of a function declared `! Error`, so `try` works at the top level.
- The module's `@example setup` code (section 4.3) runs first.
- The example passes when it ends without failing or panicking and, if it has an ```` ```output ```` fence, when its
  standard output is exactly that text, followed by a line break.
- `//` comments inside an example are documentation: they are copied to the doctest.

`cartable test` (P4) runs `cargo test`, which runs every doctest of the package; a failing example reports its `.race`
file and line through the source map.

### 4.2 Options

Options come before the title and change how the example runs. A title is any text after the options.

| Option | Effect |
|--------|--------|
| `setup` | Not an example: code that runs before every other example of the module. Only in the `//!` comment, at most once, without title. |
| `no_run` | Compiled, not run. For examples that write files, read input, wait or touch the network. |
| `ignore("reason")` | Neither compiled nor run, nor translated: the code may be a sketch with `...`. The reason is required. |
| `compile_fail(slug)` | Must fail to compile with the diagnostic `slug` (for example `use-after-move`). `cartable check` verifies the slug (P2). |
| `fails(Class)` | Must end with an error of this class or of a subclass, through `try` or `fail`. |
| `panics` | Must panic. |
| `timeout(1s)` | Fails if it runs longer than the duration (`ms`, `s`). The time is checked when the example ends: a stuck example is stopped by the test runner's own limits, not by this option. |
| `bad` | A counter-example; must be followed by a `good` example. Usually combined with `compile_fail`. |
| `good` | The correct version of the `bad` example before it. |

### 4.3 Shared setup

Examples of one module usually start from the same state. Write it once in the module comment:

```race
//! @example setup
//! ```race
//! shop is Inventory()
//! shop.add(Product("Keyboard", price: 49.90, stock: 3))
//! shop.add(Product("Mouse", price: 19.90))
//! ```
```

Every example of the module then starts with `shop` defined. The module's description says what the setup contains, so
that readers of a single example know where `shop` comes from.

## 5. Links

| Form | Target |
|------|--------|
| `[Inventory]` | a type, function, constant or alias visible from the module |
| `[Inventory.take]`, `[Product.name]` | a member of a type, or a variant of an enum |
| `[std.fs.read_text]` | an item of another module |
| `[label](Inventory.take)` | a symbol with a different label |
| `[label](https://example.com)` | a web page: a target that contains `://` is never checked |

Links are resolved like names in code (P2). Text in backticks is never a link: write `` `name` `` for a parameter or a
local.

## 6. Checks

The compiler checks doc comments with the rest of the code (P2). Each diagnostic has a slug, usable in
`compile_fail(...)` and in suppressions (P10).

| Slug | Level | Problem |
|------|-------|---------|
| `missing-doc` | warning | a `public` item or member without a doc comment; an `override` needs none: it keeps the comment of the member it replaces |
| `missing-param-doc` | error | a documented `public` or `internal` function or variant does not document every parameter or field |
| `unknown-param` | error | `@param` names a parameter or field that does not exist |
| `duplicate-tag` | error | the same `@param` or `@fails` twice, or two `@returns` |
| `tag-order` | warning | tags out of the order of section 2, or `@param` out of the signature's order |
| `returns-without-result` | error | `@returns` on a function without a result |
| `unknown-fails` | error | `@fails` names a class that is neither the function's error type nor a subclass of it |
| `missing-fails-doc` | warning | a documented `public` function can fail with an error class that has no `@fails`, nor any of its parents (from its `fail` and `try` sites) |
| `deprecated-use` | warning | code uses an item marked `@deprecated` |
| `broken-doc-link` | error | a link target that does not resolve |
| `example-without-code` | error | `@example` not followed by a code fence, or an ```` ```output ```` fence without an example |
| `example-uses-non-public` | error | an example uses an `internal` or `private` item (4.1) |
| `example-without-library` | error | an example in a file that has no `public` item (4.1) |
| `unknown-example-option` | error | an option that is not in 4.2, or a `compile_fail` slug that is not a diagnostic |
| `bad-without-good` | warning | a `bad` example not followed by a `good` one |
| `misplaced-doc` | error | a doc comment that documents nothing, or `setup` outside the module comment |
| `empty-summary` | warning | a doc comment that starts with a tag |

## 7. Rust output

RaceDoc is emitted as rustdoc, so `cargo doc` renders it, IDEs show it on hover, and `cargo test` runs its examples.

### 7.1 Text and tags

| RaceDoc | Rust doc |
|---------|----------|
| `//!` module comment | `//!` lines after the generated header (the crate documentation of `src/lib.rs`) |
| `///` on an item or member | `///` on the generated item; a property's doc goes on its method |
| summary, description | copied |
| link `[Type.member]` | `[Type::member]`: `.` becomes `::` in the path; web links are copied |
| `@param` on a function | a `# Parameters` section: one ``- `name`: text`` line per parameter |
| `@param` on an enum variant | the doc comment of the matching field of the struct-like variant |
| `@returns` | a `# Returns` section |
| `@fails OutOfStock` | a `# Errors` section: one `- [OutOfStock]: text` line per tag |
| `@panics` | a `# Panics` section |
| `@deprecated text` | the attribute `#[deprecated(note = "text")]` on the item: rustdoc shows a badge and rustc warns on use |
| `@see Target` | a `See also [Target].` line |
| `@inheritdoc` | the interface member's text, then the added text |
| `@example` | a `# Examples` section with one doctest per example (7.2) |

### 7.2 Examples

Each example becomes a line with its title and a colon, then a Rust code block, then, if it has an
```` ```output ```` fence, `Output:` and a ```` ```text ```` block. The code block contains the example translated to
Rust; lines that make it a complete, checked test are hidden with rustdoc's `# ` prefix, so readers see only the code
they would write. This is the generated doctest of `@example Selling some units` above, setup included:

````rust
/// ```
/// # use inventory::*;
/// # use rust_decimal_macros::dec;
/// # let mut shop = Inventory::default();
/// # shop.add(Product { name: "Keyboard".to_string(), price: dec!(49.90), stock: 3 });
/// # shop.add(Product { name: "Mouse".to_string(), price: dec!(19.90), stock: 0 });
/// # let mut __out = String::new();
/// # macro_rules! println { ($($t:tt)*) => {{ use std::fmt::Write as _; writeln!(__out, $($t)*).unwrap(); }} }
/// let sold = shop.take("Keyboard", 2)?;
/// println!("Sold {}, {} left", sold.name, sold.stock);
/// # assert_eq!(__out, "Sold Keyboard, 1 left\n");
/// # Ok::<(), Box<dyn std::error::Error>>(())
/// ```
````

The hidden lines, in order:

1. `use <crate>::*;` for the package's public items, then the `use` lines the translated code needs (`dec!` for
   `decimal` literals).
2. The module's setup, translated.
3. With an ```` ```output ```` fence: a `String` buffer and a local `println!` macro that writes to it, so the visible
   code keeps its ordinary `println!`.
4. The visible code: the example, translated with the rules of race-v0.md section 17.
5. With an ```` ```output ```` fence: `assert_eq!` of the buffer and the expected text.
6. `Ok::<(), Box<dyn std::error::Error>>(())`, which makes rustdoc wrap the code in a fallible function so that `?`
   works.

Options map to rustdoc's code block attributes or to more hidden lines:

| Option | Rust |
|--------|------|
| `setup` | shown once as the first example of the module, titled `Setup, run before every example of this module`; hidden lines in every other example |
| `no_run` | ```` ```no_run ```` |
| `ignore("reason")` | the Race code in a ```` ```race ```` block, which rustdoc shows and never compiles; the title gets `(not run: reason)` |
| `compile_fail(slug)` | ```` ```compile_fail,E0382 ```` with the rustc error code of the slug (`use-after-move` is `E0382`; rustdoc checks the code on nightly only). A slug without a rustc counterpart (a Race-only error) gives a ```` ```race ```` block, checked by `cartable check` alone |
| `fails(OutOfStock)` | the visible code runs in a hidden closure returning `Result<(), race_std::Failure>`, followed by `assert!(result.is_err_and(\|error\| error.is::<OutOfStock>()))` |
| `panics` | ```` ```should_panic ```` |
| `timeout(1s)` | a hidden `Instant::now()` before the code and an `assert!` on the elapsed time after it |
| `bad`, `good` | the title starts with `Wrong: ` or `Right: ` |

The title line also says what the option means for readers: `(not run)`, `` (does not compile: `slug`) ``,
`(fails with [OutOfStock])`, `(panics)`.
