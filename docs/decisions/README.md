# Decision log

For anyone who wants to know why Race is as it is. Each important choice has one file: its context, the decision and
what was rejected. A decision is reopened only with a new fact (roadmap rule 4). Files are numbered in order and never
renumbered or deleted: a later decision supersedes or amends an earlier one, and the earlier file says so in its
status line. The tables below group them by domain (decision [0051](0051-documentation.md)).

The language as it stands is described by the [specification](../spec/race-v0.md); this log explains why.

## Language

The syntax and the meaning of Race; the [specification](../spec/race-v0.md) describes the result.

| # | Decision | Status |
|---|----------|--------|
| [0002](0002-indentation-blocks.md) | Indentation blocks, no colon | amended by 0059 |
| [0003](0003-declarations-and-types.md) | `fn`, `let`/`var`, PascalCase types with `<>` | superseded by 0018, 0019 |
| [0004](0004-comments-hash.md) | `#` comments | superseded by 0017 |
| [0005](0005-word-operators-and-literals.md) | `and`/`or`/`not`, `true`/`false`, `None` | amended by 0022, 0043 |
| [0006](0006-strings-always-interpolated.md) | Every string is interpolated | accepted |
| [0007](0007-errors-as-values.md) | Errors are values: `T ! E`, `raise`, `?`, `??` | superseded by 0022 |
| [0008](0008-optionals.md) | Optionals `T?` and the `is` operator | amended by 0022, 0034, 0061, 0062 |
| [0009](0009-value-semantics.md) | Value semantics in layer 1 | amended by 0021, 0066, 0069 |
| [0010](0010-numbers.md) | 64-bit integers, no implicit conversion, overflow panics | amended by 0019 |
| [0011](0011-collections.md) | Eager collection operations, Map update with a default | amended by 0024, 0033 |
| [0012](0012-stdlib-naming.md) | Standard library names follow Rust std | amended by 0023, 0027, 0068 |
| [0013](0013-structs-traits-match.md) | Methods inside structs, traits, `match` without `case` | superseded by 0021 |
| [0014](0014-no-generic-args-in-expressions.md) | No generic arguments in expressions | accepted |
| [0017](0017-comments-slash.md) | `//` comments, `///` and `//!` doc comments | accepted |
| [0018](0018-def-and-const.md) | `def name as value`, `def mut`, `const`, `type` aliases | superseded by 0034, 0043 |
| [0019](0019-builtin-types-lowercase.md) | Built-in types are lowercase keywords; `T[]` lists, `T[N]` arrays | amended by 0049 |
| [0020](0020-mandatory-visibility.md) | Mandatory visibility: `public`, `internal`, `private` | amended by 0063 |
| [0021](0021-struct-record-class-interface.md) | `struct`, `record`, `class`, `interface`; no inheritance | superseded by 0063, amended by 0064 |
| [0022](0022-errors-fail-try-else.md) | Errors: `fail`, prefix `try`, `else` fallback, `if ... then ... else` | superseded in part by 0043, amended by 0067 |
| [0023](0023-python-ranges-and-length.md) | Python-style `range`, slices `xs[a:b]`, `length` | amended by 0068 |
| [0024](0024-pipelines.md) | Pipelines `\|>`, `\|\|>`, `\|*>` | accepted |
| [0025](0025-structured-concurrency.md) | Structured concurrency: `parallel`, `shared`, `atomic`, `lock` | accepted |
| [0027](0027-imports-with-colon.md) | Imports: `.` walks modules, `:` picks names | superseded by 0056 |
| [0033](0033-generators.md) | Generators: `yield`, `Iterator<T>` and `Iterable<T>` | amended by 0055 |
| [0034](0034-variables-with-is.md) | Variables: `name is value`, `mut name is value` | accepted |
| [0041](0041-text-direction-characters.md) | No character that changes the text direction in comments and text | accepted |
| [0043](0043-is-gives-a-value.md) | `is` gives every name its value; `a if c else b`; `xor` | amended by 0058 |
| [0044](0044-regular-expression-literals.md) | Regular expression literals: `/pattern/flags` | accepted |
| [0046](0046-ascii-names.md) | Names are ASCII, for good | accepted |
| [0049](0049-conversions-with-as.md) | Conversions are written `value as Type` | amended by 0055, 0062 |
| [0055](0055-result-after-colon.md) | The result type follows `:`, parentheses are always written | accepted |
| [0056](0056-imports-with-dots.md) | Imports use `.` only | accepted |
| [0057](0057-lambda-keyword.md) | Every lambda starts with `lambda` | amended by 0059 |
| [0058](0058-properties-with-is.md) | A member takes its value with `is`, a property included | amended by 0065 |
| [0059](0059-lambda-blocks.md) | A lambda that ends its line takes a block | accepted |
| [0060](0060-chained-comparisons.md) | Comparisons chain when they go one way | accepted |
| [0061](0061-else-return.md) | A fallback can leave: `else return`, `else break`, `else continue` | accepted |
| [0062](0062-type-and-field-patterns.md) | Patterns of types and fields, and `ok` without a name | accepted |
| [0063](0063-inheritance.md) | Classes inherit, interfaces extend interfaces, and `extend` adds to a type | amended by 0064, 0065, 0066, 0069 |
| [0064](0064-constructors.md) | A type is built by `init`, and `static init` runs once | amended by 0067 |
| [0065](0065-get-and-set.md) | A property computes with `get` and `set(value)` blocks | accepted |
| [0066](0066-copy-words.md) | `copyof`, `cloneof` and `original` say what happens to a value | accepted |
| [0067](0067-errors-are-classes.md) | An error is a class that extends `Error` | accepted |
| [0068](0068-text-in-characters.md) | A text counts in characters, and negative indexes count from the end | accepted |
| [0069](0069-evaluation-order-and-classes.md) | A line is read in the written order, and a class with children is a struct and a trait | accepted |

## Documentation comments

RaceDoc, the format of `///` and `//!` ([racedoc.md](../spec/racedoc.md)).

| # | Decision | Status |
|---|----------|--------|
| [0026](0026-racedoc.md) | RaceDoc: rustdoc with TSDoc tags, checked by the compiler | amended by 0029, 0067 |
| [0029](0029-racedoc-examples-are-doctests.md) | RaceDoc examples compile to rustdoc doctests | amended by 0067 |

## Interop

Python and Rust libraries used from Race.

| # | Decision | Status |
|---|----------|--------|
| [0015](0015-python-exceptions.md) | Python exceptions propagate like in Python | superseded by 0028 |
| [0028](0028-python-calls-use-try.md) | Python calls are fallible: `try` and `PyError` | amended by 0067 |
| [0052](0052-interop-backends.md) | One interop backend per language; Lua after the stable release | accepted |

## Compiler and diagnostics

How the compiler is built and how it reports errors.

| # | Decision | Status |
|---|----------|--------|
| [0016](0016-golden-examples.md) | Golden examples are full crates checked by cargo | accepted |
| [0030](0030-roslyn-syntax-trees.md) | Lossless syntax trees in the Roslyn style | amended by 0031 |
| [0031](0031-syntax-tree-generated-at-build.md) | The syntax tree is generated at build time from Syntax.xml | accepted |
| [0032](0032-errors-and-docs-in-race-terms.md) | Every error and every documentation reaches the user in Race terms | amended by 0038, 0042 |
| [0042](0042-diagnostic-codes.md) | Diagnostics have a name and a code: `error[declare-with-is]`, `4501` | accepted |

## Command line, languages and tests

The `race` command, the languages it speaks, the tools, the toolchain and the tests.

| # | Decision | Status |
|---|----------|--------|
| [0035](0035-command-line-libraries.md) | The `race` command: System.CommandLine and Spectre.Console | accepted |
| [0038](0038-languages.md) | Race speaks English and French | amended by 0045 |
| [0040](0040-pinned-toolchains.md) | One pinned version for each tool | accepted |
| [0045](0045-message-format-and-languages.md) | Texts are ICU MessageFormat templates, with the rules of CLDR | amended by 0047 |
| [0047](0047-translations-through-crowdin.md) | Translations through Crowdin | accepted |
| [0048](0048-tests.md) | Tests: one role and one command per family | accepted |
| [0053](0053-embedded-toolchain.md) | Race provides its toolchain: pinned, downloaded on demand, never taken from the `PATH` | accepted |

## Project

The name, the license, the releases, the work on GitHub and the documents.

| # | Decision | Status |
|---|----------|--------|
| [0001](0001-name-race.md) | The language is called Race | amended by 0039, 0042 |
| [0036](0036-dual-license.md) | Licensed under MIT or Apache-2.0 | amended by 0070 |
| [0037](0037-calver-and-releases.md) | CalVer versions, released from one workflow | amended by 0050, 0070 |
| [0039](0039-product-name-racelang.md) | The product is RaceLang, the language is Race | amended by 0070 |
| [0050](0050-github-workflow.md) | Trunk-based work on GitHub, hardened workflows, attested releases | accepted |
| [0051](0051-documentation.md) | Documents by reader, a glossary, three documents in French | accepted |
| [0054](0054-syntax-before-p2.md) | The syntax takes its final form before P2 | accepted |
| [0070](0070-author-and-name.md) | Killian Pierron holds RaceLang, which is not a trademark | accepted |
