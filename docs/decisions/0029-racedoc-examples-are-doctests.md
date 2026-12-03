# 0029. RaceDoc examples compile to rustdoc doctests

Date: 2026-11-28. Status: accepted (P0); amended by [0067](0067-errors-are-classes.md): `fails(...)` names an error
class. Amends [0026](0026-racedoc.md).

**Context.** Race compiles entirely to Rust, comments included. 0026 kept example code in Race and planned a
custom runner. Rust already compiles and runs doc examples, but only on library crates, and a doctest sees only `pub`
items.

**Decision.** Every example is translated to Rust and emitted as a doctest; `race test` runs `cargo test`. A file
with `public` items is emitted as `src/lib.rs` plus a `src/main.rs` that calls it. Examples see only `public` items.
Hidden `# ` lines add the setup, the `?` wrapper, the check of the ```` ```output ```` text (a local `println!`
writing to a buffer), `fails(V)` and `timeout`. Options map to `no_run`, `compile_fail,E0382`, `should_panic`.
`panics` loses its text; `ignore` keeps Race code, which may be a sketch. `@deprecated` becomes `#[deprecated]`.

**Rejected.** A Race test runner (duplicates rustdoc). Unit tests that see private items (not doctests: rustdoc
would not show or run them as examples). Comparing output by capturing the process (not available to doctests).
