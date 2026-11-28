# Status

Three lines every time: what works, what blocks, next step (roadmap rule 7).

## 2026-11-29 (P1)

- Works: the typed syntax tree. `Syntax.xml` describes the 86 node kinds of the grammar; a source generator turns it
  into red classes and green factories at every build (decision 0031). The parser (`SyntaxTree.Parse`) reads the
  30 examples without diagnostics: each tree gives back its exact text, and every typed property of every node reads
  back. A broken file still gives a whole tree: missing tokens are created empty, stray ones are kept as trivia, and
  the declarations after an error are read. Syntax errors teach: `tests/errors` holds 26 broken files, most of them
  Python, C# or Rust habits (`def x = 1`, `elif`, `&&`, `let`, braces...), each with the exact output Race prints,
  one error per mistake. Doc comments read into their parts (`DocComment.Of`): summary, description, tags, examples
  with their options, code and output, and links, each with its span for the checks of P2. `just test` passes (303
  tests).
- Blocks: same as 2026-11-28.
- Next: `race fmt`, then the design of `yield` and iteration (IDEAS.md), then the P1 demo.

## 2026-11-28 (P1)

- Works: the repository is on GitHub and CI runs `just ci` (restore, C# and Rust formatting, tests) on Windows,
  Linux and macOS. Its first run found two expected Rust files that rustfmt formats differently; both are fixed.
  The lexer (`packages/Race.Syntax`, decision 0030) reads the 30 examples without errors and gives back their exact
  text; lexical errors explain their fix. The layout pass adds `NEWLINE`, `INDENT` and `DEDENT` (spec 3.3, 3.4),
  checks indentation, and closes a bracket left open when the next statement starts. `just test` passes (190 tests).
- Blocks: rustfmt is not installed locally, so the Rust half of `just format-check` only runs on CI; the 3 Python
  examples are type-checked but never linked.
- Next: the syntax tree (green and red nodes, generated from a schema), then the parser.

## 2026-11-28 (P0)

- Works: the syntax revision is complete and P0's deliverables are done. Spec v0 rewritten (`def ... as`, lowercase
  types, `T[]`, mandatory visibility, `struct`/`record`/`class`/`interface`, `fail`/`try`/`else`, `range`,
  pipelines `|>` `||>` `|*>`, `parallel`/`shared`/`atomic`/`lock`), RaceDoc specified, grammar rewritten, decisions
  0017 to 0028, roadmap in English (`docs/roadmap.md`), background material sorted into `docs/background/`. The 30
  examples are rewritten; their expected Rust passes `cargo check` without warnings and the 27 without Python run with
  the intended output. RaceDoc examples compile to rustdoc doctests: example 12 is a library whose 11 doctests pass
  with `cargo test --doc`. `dotnet test` passes (63 tests).
- Blocks: same as before: no GitHub repository, so CI and `cargo fmt --check` have never run (rustfmt is not
  installed locally, so the new Rust was formatted by hand), and the 3 Python examples cannot be linked locally.
- Next: review and freeze the 30 examples (P0's finish line), record the P0 demo, push to GitHub and let CI run, then
  P1 (lexer and parser).

## 2026-11-27 (P0)

- Works: spec v0 and EBNF grammar (`docs/spec/`), 16 decisions, 30 golden examples. The expected Rust of all 30
  passes `cargo check` without warnings, and the 27 without Python run with the intended output. `dotnet test`
  passes (62 tests).
- Blocks: the repository is not on GitHub, so CI and its `cargo fmt --check` have never run. The 3 Python examples
  were only type-checked: the local Rust toolchain (windows-gnu, no `dlltool`) cannot link pyo3.
- Next: review and freeze the 30 examples, record the P0 demo, then P1 (lexer and parser).
