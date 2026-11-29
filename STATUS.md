# Status

Three lines every time: what works, what blocks, next step (roadmap rule 7).

## 2026-11-29 (end of P1)

- Works: P1 is closed. Variables are written `x is y` and `mut x is y` (decision 0034): `def` is gone, the 33
  examples, the spec and the grammar follow, and `x: int = 0`, `let`, `var` and `def ... as` each get a teaching
  error (`tests/errors` now holds 27 files). The `race` command is rebuilt on System.CommandLine and Spectre.Console
  (decision 0035): colored diagnostics in the layout `tests/errors` freezes, its own help, `--version`, a summary
  line, and shared exit codes. The code is split into folders and partial classes (`docs/architecture.md`). The
  repository has a license (MIT or Apache-2.0, decision 0036), a FAQ that answers two outside reviews, and a roadmap
  with a reproducible benchmark and a free-threading report in P5. `just test` passes (364 tests).
- Blocks: rustfmt is not installed locally, so the Rust half of `just format-check` only runs on CI; the 3 Python
  examples are type-checked but never linked.
- Next: record the P1 demo (roadmap rule 1), then P2, semantic analysis.

## 2026-11-29 (P1)

- Works: P1 is built. The typed, lossless syntax tree comes from `Syntax.xml` through a source generator (decisions
  0030, 0031), and the parser (`SyntaxTree.Parse`) reads the 33 examples without diagnostics, each tree giving back
  its exact text. Syntax errors teach: `tests/errors` holds 26 broken files, most of them Python, C# or Rust habits,
  each with the exact output Race prints, one error per mistake; a broken file still gives a whole tree. RaceDoc
  comments read into their parts. `race fmt` (`just race fmt`) keeps the 33 examples unchanged, normalizes messy
  files, and leaves a file with errors alone after printing them. Generators are specified (spec 6.8, decision 0033)
  with examples 31 to 33, whose expected Rust compiles and runs. The roadmap now states that Rust and Python errors
  reach the user in Race terms, and that documentation covers Race, Python and Rust (decision 0032). `just test`
  passes (341 tests).
- Blocks: rustfmt is not installed locally, so the expected Rust of examples 31 to 33 was formatted by hand and is
  first checked by CI; the 3 Python examples are type-checked but never linked.
- Next: record the P1 demo (roadmap rule 1), then P2, semantic analysis.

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
