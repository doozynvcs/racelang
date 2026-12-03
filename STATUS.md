# Status

Three lines every time: what works, what blocks, next step (roadmap rule 7).

## 2026-12-03 (syntax v1: final review)

- Works: `race fmt` never writes a text that does not parse; a constructor, a pattern or a block of another language
  gives one error with the Race form; `(1,)` is an error; `just test` passes (1878 tests, one skipped on Windows).
- Blocks: nothing. The small defects left are one table in `IDEAS.md`.
- Next: `samples/`, the highlighting, then P2.

## 2026-12-03 (syntax v1: closed)

- Works: the syntax of Race is final (decisions 0055 to 0069): the specification, the grammar, the parser, `race fmt`,
  the 35 examples and their Rust follow it; `just test` passes (1805 tests, one skipped on Windows).
- Blocks: nothing. The small defects left are one table in `IDEAS.md`; `race fmt` on a bracket that spans lines in a
  hole of a triple-quoted text can damage a file, and comes first.
- Next: `samples/`, the highlighting, then P2.

## 2026-12-03 (syntax v1: text in characters, negative indexes)

- Works: a text counts in characters, a negative index counts from the end, and a static field that changes is `atomic`
  or `shared` (decision 0068); `race-std` holds the helpers, proven against every index of small lists and texts.
- Blocks: nothing. The proofs of rule 12, the costs of rule 47 and the errors of static fields are for P2 and P3.
- Next: the last slice of syntax v1.

## 2026-12-03 (syntax v1: errors are classes)

- Works: an error is a class that extends `Error` (decision 0067); the crate `race-std` holds its Rust; the 14 examples
  that fail follow spec 17, with traces whose places a test checks; `throw` and `try-catch` teach the habits.
- Blocks: nothing. Refusing an enum as an error type, and the checks of `from` and `@fails`, are for P2.
- Next: the last slices of syntax v1, one commit each.

## 2026-12-02 (syntax v1: the Rust of classes and errors)

- Works: spec 17 says what inheritance, `init`, errors and traces become in Rust (rules 32 to 46), corrected after
  reviews; it names what crates proved and what they did not. Examples and compiler are unchanged.
- Blocks: the maintainer approves the rules, the crate `race-std` and the 14 examples whose Rust changes.
- Next: errors are classes (decision 0067), once approved.

## 2026-12-02 (syntax v1: copy words)

- Works: `copyof`, `cloneof` and `original` before any value, binding like a sign (decision 0066); `.copy()` is gone;
  a word used as a name gives one `reserved-word`.
- Blocks: nothing. Which types are small, the error of `copyof` on another type and the borrow of `original` are P2's.
- Next: the next decision of `docs/design/syntax.md`, one commit each.

## 2026-12-02 (syntax v1: get and set)

- Works: `get` and `set(value)` blocks and a bare `private set` under a field line, in classes and interfaces
  (decision 0065); `set-without-get`; `get` and `set` stay names everywhere else (`map.get(key)`, `set is Set()`).
- Blocks: nothing. An `is` value with a `get`, two `get` or two `set`, and the modifiers of an accessor are for P2.
- Next: the next decision of `docs/design/syntax.md`, one commit each.

## 2026-12-02 (syntax v1: constructors)

- Works: `init(...)` with `! E`, `base.init(...)`, `static init`, and `RingBuffer(5)` in place of `static fn new`
  (decision 0064); `init` stays a name for fields, variables, parameters and `base.init(name)`.
- Blocks: nothing. `readonly` only in `init` and the modifiers of a `static init` are for P2.
- Next: the next decision of `docs/design/syntax.md`, one commit each.

## 2026-12-02 (syntax v1: inheritance and extensions)

- Works: `class Dog extends Animal implements Pet`, `abstract`, `virtual`, `override`, `sealed`, `protected`,
  `partial`, `base.speak()`, properties in interfaces, `extend text` (decision 0063, supersedes 0021); a keyword in
  the place of a name gives one `reserved-word`.
- Blocks: nothing. Which modifiers go together is for the checker of P2; the Rust of a class comes in a later step.
- Next: the next decision of `docs/design/syntax.md`, one commit each (construction with `init`).

## 2026-12-02 (syntax v1: type and field patterns)

- Works: `c: Circle`, `err e: OutOfStock`, `if animal is d: Dog`, `Order(status: Paid, total: t)` and `ok =>` parse
  (decision 0062, amends 0049 and 0008); `err` alone or `err _` gives one `error-needs-name`.
- Blocks: nothing. Whether a field name or a type fits is for the checker of P2; errors as classes come in a later step.
- Next: the next decision of `docs/design/syntax.md`, one commit each.

## 2026-12-02 (syntax v1: else return)

- Works: `x else return`, `else return value`, `else break` and `else continue` parse (decision 0061, amends 0008) as
  a `JumpExpression` after a fallback `else`; anywhere else these words keep their one error.
- Blocks: nothing. Declaring the name only when `x` holds a value is for the checker of P2.
- Next: the next decision of `docs/design/syntax.md`, one commit each.

## 2026-12-02 (syntax v1: chained comparisons)

- Works: `0 <= x < 10` and `a < b <= c < d` chain, left-nested (decision 0060); `<` with `<=` and `>` with `>=` only;
  any other second comparison, `in` included, gives one `comparison-chain-direction`; `chained-comparison` is removed.
- Blocks: nothing. The meaning of a chain (`b` evaluated once) is for the checker and the emitter of P2 and P3.
- Next: the next decision of `docs/design/syntax.md`, one commit each.

## 2026-12-02 (syntax v1: lambdas with a block)

- Works: inside brackets, a `=>` that ends its line takes a block (decision 0059); joining resumes after it; a bracket
  left open, a comma forgotten after the block or put at its end (`comma-in-lambda-block`) and a block that is not
  indented give one error each. A chain line after a call of several lines keeps its level under `race fmt`.
- Blocks: nothing. A bracket over several lines in a hole of a `"""` text is still formatted too far left (as before).
- Next: the next decision of `docs/design/syntax.md`, one commit each (chained comparisons).

## 2026-12-02 (syntax v1: properties with `is`)

- Works: `public total: int is price * quantity`, `public lazy table: u16[256] is build()`, `is match self` (decision
  0058); one member shape, `FieldDeclaration`; `total: int => e` gives `property-arrow` once and still a whole tree.
- Blocks: nothing. The formatter keeps the author's blank line between two fields, since a field may be a property.
- Next: the next decision of `docs/design/syntax.md`, one commit each (the block lambda is Task 5).

## 2026-12-02 (syntax v1: `lambda`)

- Works: `lambda x => e`, `lambda a, b => e`, `lambda item: Item => e` (decision 0057); `x => e` gives `lambda-keyword`
  once and still a whole tree. The parser no longer guesses a lambda (grammar note 1 is gone).
- Blocks: nothing.
- Next: the next decision of `docs/design/syntax.md`, one commit each (the block lambda is Task 5).

## 2026-12-02 (syntax v1: imports with `.`)

- Works: `use std.fs`, `use std.time.{now, Instant}`, `use a.b.C as D` (decision 0056); the `:` of earlier Race gives
  `import-colon` once per line and still a whole tree.
- Blocks: nothing.
- Next: the next decision of `docs/design/syntax.md`, one commit each.

## 2026-12-02 (syntax v1: results after `:`)

- Works: a function writes its result after `:` and always its parentheses (decision 0055); `->` and `fn main` give one
  teaching error each and still a whole tree.
- Blocks: nothing.
- Next: the next decision of `docs/design/syntax.md`, one commit each.

## 2026-12-02 (syntax v1: design)

- Works: the final syntax is settled with the maintainer, theme by theme (`docs/design/syntax.md`, decision 0054): C#
  types with inheritance, constructors and properties, errors as classes with a trace, `copyof`, `cloneof` and
  `original`, `lambda`, text that counts in characters, imports with `.` only.
- Blocks: nothing.
- Next: apply it one decision at a time across the specification, the parser, the tests and the 35 examples; then
  `samples/`, the highlighting, and P2.

## 2026-12-02 (P1 closed)

- Works: the hardening is on `main`, CI green on the three systems. The first release, `2026.12.0-alpha.1`, published
  five Native AOT archives, their checksums and attestations; the release now publishes only those files, after the
  first one also shipped two coverage reports. `CHANGELOG.md` names it, and the demo of P1 is recorded.
- Blocks: nothing for P2; the settings and rulesets of `docs/maintaining.md` are not applied on GitHub yet.
- Next: P2, semantic analysis, starting with the ideas of `IDEAS.md` marked P2 (rule 2).

## 2026-12-02 (P1 hardening: final check)

- Works: the whole branch reviewed; `race fmt` keeps symbolic links, permissions and other files, and finds `.race`
  files in any case on every system. `just ci` passes on Windows and in the Linux dev container, and the Native AOT
  binary passes `eng/smoke.py` alone.
- Blocks: the pull request to `main`, then the settings of `docs/maintaining.md` on GitHub.
- Next: merge, a first `alpha` release, the demo of P1, then P2.

## 2026-12-01 (P1 hardening: vision and roadmap)

- Works: `docs/design/interop.md` gives one interop backend per language and a stage for foreign files, and
  `docs/design/toolchain.md` a toolchain that Race pins, downloads on demand and checks, with a linker per platform,
  the licenses and the security fixes (decisions 0052 and 0053). The roadmap says where P1 ends, what P2 holds, adds
  Lua (P13) after the stable release, and lists dependencies and risks; calling C, C++ and assembly is an idea.
- Blocks: P2 starts after the merge, a first release and the P1 demo.
- Next: the final check and the pull request of the hardening.

## 2026-12-01 (P1 hardening: documents and translations)

- Works: `docs/README.md` lists the documents by what the reader wants to do, each document says first who it is for,
  and `docs/glossary.md` gives each term one meaning; `docs/getting-started.md` takes a first file through `race fmt`
  and `race explain`. The decision log is indexed by domain, one file per decision as before (decision 0051).
  `README.fr.md`, `CONTRIBUTING.fr.md` and `docs/cli.fr.md` translate their English, and a test names a translation
  left behind. The spec, the grammar and the roadmap agree with the code again.
- Blocks: nothing.
- Next: the vision and the roadmap: interop, foreign files, the embedded toolchain.

## 2026-12-01 (P1 hardening: GitHub, CI and releases)

- Works: work is trunk-based (decision 0050, `CONTRIBUTING.md`): squash-merged pull requests with a checked title,
  issue forms, a pull request template, labels kept in a file, rulesets for `main` and the release tags, ready to
  apply (`docs/maintaining.md`). CI runs once per pull request, caches packages and crates, pins every action to a
  commit, and adds a dependency review, CodeQL and the dev container build; `just lint` checks the workflows with
  actionlint and zizmor. A release checks each binary alone, ships it with `THIRD-PARTY-NOTICES.md`, writes its notes
  with git-cliff and attests its archives. `CHANGELOG.md`, the code of conduct and the support page exist.
- Blocks: the settings and rulesets of `docs/maintaining.md` are to apply on GitHub; no release has run yet.
- Next: the documents and their translations.

## 2026-11-30 (P1 hardening: conversions with `as`)

- Works: a conversion is `value as Type` (decision 0049): `n as float`, `(crc & 0xFF) as u8`, `"{ratio as float:.2}"`,
  binding as Rust's `as`. The spec defines conversions to `text`, from a type that declares `from`, and from an
  interface to a type that implements it, as an optional. `float(n)` is a teaching error that writes the fix; the 35
  examples are rewritten; `s as u8[]` and `s as char[]` replace `to_bytes()` and `chars()`, and `as` names imports
  too. `just ci` passes in the Linux dev container. `just test` passes (729 tests).
- Blocks: the Crowdin project, its variable and its secrets are to create (`docs/translating.md`).
- Next: GitHub, CI and releases.

## 2026-11-30 (P1 hardening: tests)

- Works: each family of tests has a role and a `just` command (decision 0048, `tests/README.md`). `tests/syntax` and
  `tests/format` keep tokens, trees and canonical forms as files, like `tests/errors`; the properties check that
  formatting changes only spaces, lines, trailing commas and the order of modifiers; a test reads every `race` block
  of the documentation, which found three examples of the spec still written with `=`. `eng/smoke.py` checks the
  published binary in releases; CI shows the coverage (Race.Syntax: 86 % of lines); the golden examples are skipped
  with a reason without cargo. `just test` passes (711 tests).
- Blocks: the Crowdin project, its variable and its secrets are to create (`docs/translating.md`).
- Next: GitHub, CI and releases.

## 2026-11-30 (P1 hardening: Crowdin, ASCII names, example 35)

- Works: translators work in Crowdin (decision 0047): a workflow uploads the texts on a push to `main` and brings the
  translations back every day as a pull request that CI checks. Names are ASCII for good (decision 0046). Example 35
  rewrites a Python anagram check line for line; its expected Rust gives the same answers as the Python.
- Blocks: the Crowdin project, its variable and its secrets are to create (`docs/translating.md`).
- Next: the tests.

## 2026-11-30 (P1 hardening: languages)

- Works: every text is an ICU MessageFormat template with the plural and ordinal rules of CLDR for every language
  (decision 0045): no rule of a language in the code, no line joined from translated pieces, and French agrees where
  it must (`erreur, signalée`). The language comes from `--lang`, `RACE_LANG` or the system, by BCP 47 tag with its
  fallbacks; values are isolated in a language written from right to left; the marks under a diagnostic follow the
  width of characters on screen. Two pseudo-languages run in the tests, `docs/translating.md` guides translators and
  `docs/translations.md` is generated. `just test` passes (683 tests).
- Blocks: nothing.
- Next: the tests.

## 2026-11-30 (P1 hardening: regular expression literals)

- Works: `/pattern/flags` is a literal (decision 0044): a `/` where a value is expected starts a pattern, after a
  value it divides; the flags are `i`, `m`, `s`, `x`, and JavaScript's `g` is a teaching error. Patterns follow
  Rust's `regex` crate, linear in time; example 34 checks sign-ups with them and its expected Rust runs. `try` stays
  as specified. `just test` passes (651 tests).
- Blocks: nothing.
- Next: internationalization.

## 2026-11-30 (P1 hardening: `is` and `a if c else b`)

- Works: `is` gives every name its value and `=` only changes one (decision 0043): constants, type aliases, field
  and parameter defaults are written with `is`. The conditional value is `a if condition else b`, with a required
  `else`, and `xor` joins `and`, `or` and `not`. The 33 examples, `tests/errors`, the spec and the grammar follow;
  the expected Rust does not change. `just test` passes (627 tests).
- Blocks: nothing.
- Next: regular expression literals, then i18n.

## 2026-11-29 (P1 hardening: diagnostic codes and exit codes)

- Works: every diagnostic of the compiler and of `race` has a name that never changes, `error[declare-with-is]`, and
  a hexadecimal code that files it, `4501`, from one catalog (decision 0042): 63 reported today and 18 that the
  specification names for P2, each explained in English and French with a wrong and a right example. A category is
  renumbered by changing one digit. `race explain` shows an entry; `docs/diagnostics.md` is generated from
  the catalog, and tests check that every example gives its code and that a test reaches every reported code. The exit
  codes stay 0, 1, 2 and 101, now documented with the commands in `docs/cli.md`. `just test` passes (630 tests).
- Blocks: nothing.
- Next: the `is` and `if ... else` syntax, with the table of every `=` to validate first.

## 2026-11-29 (P1 hardening: targeted refactor)

- Works: a mistake gives one error across lexing, layout and parsing, and any exception in `race` is reported as a
  bug with exit code 101. The whole public API of `Race.Syntax` is documented, the build fails on a missing comment,
  and the examples of the documentation run as tests; the types of the `race` command are internal. The formatter
  reads children through generated slot constants, and each null-forgiving operator is removed or justified.
  `just test` passes (569 tests).
- Blocks: nothing.
- Next: the registry of RACE codes and the exit codes, then the `is` and `if ... else` syntax.

## 2026-11-29 (P1 hardening: safety net)

- Works: every behavior has a test before the refactor: the whole output of `race` in English and French with its
  exit codes, 101 and a file another process holds included; the layout of diagnostics at the edges of a source; the
  three syntax errors no test reached; and properties checked on every example and broken file and 25 variations of
  each: reading never throws and gives back the source, formatting is stable. Expected outputs live in files that
  `just update-expected` rewrites. `race fmt` no longer corrupts a file that is not UTF-8, and characters that change
  the direction of the text are refused in comments and text (decision 0041). `just test` passes (564 tests).
- Blocks: nothing.
- Next: the targeted refactor: one way to report a diagnostic and to fill a template, named slots in the formatter,
  one error per bad character.

## 2026-11-29 (P1 hardening: audit, layout, tools)

- Works: an audit of the whole repository found a data-loss bug in `race fmt` (a file that is not UTF-8 is rewritten
  with U+FFFD in place of its bytes) and no check of bidirectional control characters (Trojan Source); both are fixed
  next. Every tool has one pinned version (decision 0040): the .NET 10.0.404 SDK with C# 14, Rust 1.100.1,
  free-threaded CPython 3.15 and the tools of `eng/uv.lock`. A dev container has them all, and `just ci` passes in it,
  the Rust formatting and the type-check of the Python examples included. Every build checks the code style and the
  recommended analyzers; git hooks check formatting, lint, spelling and Conventional Commits. The product is named
  RaceLang (decision 0039). `just test` passes (412 tests).
- Blocks: commits are not signed (`commit.gpgsign` is off), which a protected `main` will require; CI has not run the
  new workflow yet.
- Next: the safety net: characterization tests of every behavior, then the fixes of the two bugs.

## 2026-11-29 (P1, releases and languages)

- Works: Race speaks English and French (decision 0038): every message of the compiler and every text of the command
  line is a resource with its translation, chosen by the system or `race --lang en|fr`, with the singular, number
  formats and alignment of each language; `tests/errors` freezes both outputs. Releases are CalVer and start from one
  button (decision 0037): the version comes from the tags, CI runs, `race` is built with Native AOT for five
  platforms and published with its changes and checksums. Identity, copyright (Permasoft Co. LLC), license and
  versions are set once in `Directory.Build.props`. CI passes again under GitHub Actions. `just test` passes (412
  tests).
- Blocks: the release workflow has not run yet, so its five native builds are first checked by its first run; rustfmt
  is still missing locally.
- Next: record the P1 demo (roadmap rule 1), run a first `alpha` release, then P2, semantic analysis.

## 2026-11-29 (end of P1)

- Works: P1 is closed. Variables are written `x is y` and `mut x is y` (decision 0034): `def` is gone, the 33
  examples, the spec and the grammar follow, and `x: int = 0`, `let`, `var` and `def ... as` each get a teaching
  error (`tests/errors` now holds 27 files). The `race` command is rebuilt on System.CommandLine and Spectre.Console
  (decision 0035): colored diagnostics in the layout `tests/errors` freezes, its own help, `--version`, a summary
  line, and shared exit codes. The code is split into folders and partial classes (`docs/architecture.md`). The
  repository has a license (MIT or Apache-2.0, decision 0036), a FAQ that answers two outside reviews, and a roadmap
  with a reproducible benchmark and a free-threading report in P5. `just test` passes (365 tests).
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
