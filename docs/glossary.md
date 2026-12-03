# Glossary

For every reader of the documents of RaceLang: the terms they use, each with one meaning. A document that uses one of
these terms in another sense has a bug.

| Term | Meaning |
|------|---------|
| Alpha | The first release for testers, at the end of P5: a slow Python program, rewritten in Race, keeps its libraries and runs natively ([roadmap](roadmap.md#milestones-and-versions)). |
| CalVer | How versions are numbered: `YEAR.MONTH.PATCH`, with a stage and a number before a stable release, such as `2026.12.0-alpha.1` ([releasing.md](releasing.md)). |
| Canonical form | The one layout `race fmt` gives a file: indentation, spaces, blank lines, trailing commas and the order of modifiers ([spec 3.5](spec/race-v0.md#35-canonical-form)). |
| Category, subcategory | The first and the second digit of the code of a diagnostic: the area that reports it and its part of that area, such as `4`, syntax, and `5`, habits from other languages, in `4501`. |
| Chain of comparisons | Comparisons that go one way, such as `0 <= x < 10`, read as `0 <= x and x < 10` with `x` evaluated once ([spec 7.3](spec/race-v0.md#73-comparison-and-logic), decision [0060](decisions/0060-chained-comparisons.md)). |
| Code | Four hexadecimal digits that file a diagnostic, such as `4501`: category, subcategory and a number. The output shows it muted, after the place of the error (decision [0042](decisions/0042-diagnostic-codes.md)). |
| Copy words | `copyof`, `cloneof` and `original`, which say what happens to a value: a bitwise copy, a full duplicate, or the value itself ([spec 12.4](spec/race-v0.md#124-saying-what-happens-copyof-cloneof-original), decision [0066](decisions/0066-copy-words.md)). |
| Crate | A Rust package. Race turns a program into a crate, which cargo builds (P3). |
| Decision record | A file of [decisions/](decisions/): the context of a choice, the choice and what was rejected. Never renumbered or deleted. |
| Diagnostic | An error or a warning that Race reports: its slug, its code, a message in the language of the user and the place in the source. |
| Doc comment | A comment `///`, which documents the next item or member, or `//!`, which documents the file. Its content is RaceDoc. |
| Doctest | An example of a doc comment, compiled into a doctest of rustdoc and run by `race test` (P4, decision [0029](decisions/0029-racedoc-examples-are-doctests.md)). |
| Emitter | The part of the compiler that writes Rust from a checked program (P3). |
| Error class | A class that extends `Error`, the only kind of error of a Race program: a function declares it with `! E` ([spec 11](spec/race-v0.md#11-errors), decision [0067](decisions/0067-errors-are-classes.md)). |
| Expected output | A file of the repository that a test compares an output with, such as `tests/errors/*.txt`, rewritten by `just update-expected` ([tests/README.md](../tests/README.md#expected-outputs)). |
| Foreign file | A file of a project written in another language, such as a `.py` script, built by a stage of its own: copied, compiled to bytecode or compiled natively ([design/interop.md](design/interop.md#foreign-files)). |
| Free-threaded | A build of CPython without the GIL, such as 3.15t: its threads run Python code in parallel. `use python` runs on it (decision [0040](decisions/0040-pinned-toolchains.md)). |
| GIL | The global interpreter lock of CPython: one thread runs Python code at a time. A package that does not support free-threading turns it back on. |
| Golden example | A program of [examples/](../examples/), with the Rust crate the compiler must generate for it. The golden examples and the specification define Race v0. |
| Green tree, red tree | The two syntax trees of the compiler (decision [0030](decisions/0030-roslyn-syntax-trees.md)): the green tree is immutable, without positions, and shared; the red tree wraps it with parents and positions, on demand. |
| Interop | Calling the libraries of another language from Race: Python with `use python` (P5), Rust with `use rust` (P8), then Lua (P13). Each language has one backend, in the compiler and in the generated Rust ([design/interop.md](design/interop.md)). |
| Item | A declaration at the top of a file: a constant, a type alias, a function, a type or an extension ([spec 4](spec/race-v0.md#4-program-structure)). |
| Lambda block | The block that follows a `=>` ending its line, inside brackets: several statements, `return` giving the value of the lambda ([spec 7.9](spec/race-v0.md#79-lambdas-and-function-values), decision [0059](decisions/0059-lambda-blocks.md)). |
| Layer | How much of memory a program controls. In layer 1, the compiler manages memory: values, `class` for single owners, `shared`, `atomic` and `lock` for threads. Layer 3 adds explicit lifetimes, `unsafe` and SIMD (P10). Layer 2, borrows written by hand, was dropped in P0: the compiler infers them. |
| Layout pass | The step after the lexer that turns indentation into `NEWLINE`, `INDENT` and `DEDENT` tokens ([spec 3](spec/race-v0.md#3-lines-and-indentation)). Not the canonical form. |
| Lowering | How a construct of Race becomes Rust ([spec 17](spec/race-v0.md#17-lowering-to-rust)). |
| Member | A declaration inside a type or an extension: a field, a property, a method, a constant or an enum variant. |
| Milestone | A release that opens Race to more people: Alpha, Preview, Services, Ecosystem, Stable ([roadmap](roadmap.md#milestones-and-versions)). |
| Phase | A step of the [roadmap](roadmap.md), P0 to P12, which ends with a demo. One phase is active at a time. |
| Pseudo-language | A language made for the tests: `en-XA` accents English and lengthens it, `ar-XB` writes it from right to left ([translating.md](translating.md)). |
| Race, RaceLang | Race is the language, `race` its command and `.race` its files; RaceLang is the product and the project (decision [0039](decisions/0039-product-name-racelang.md)). |
| race-std | The Rust side of the Race library, a crate on which a generated crate with errors, with indexes that may be negative or with positions in a text depends ([packages/race-std](../packages/race-std/)). |
| RaceDoc | The format of doc comments: rustdoc with the tags of TSDoc, checked by the compiler ([spec/racedoc.md](spec/racedoc.md)). |
| Slug | The name of a diagnostic, such as `declare-with-is`: shown in `error[declare-with-is]`, never renamed or reused. |
| Small value | What Rust copies without allocating: numbers, `bool`, `char`, and tuples, arrays, structs, records and enums made only of those; `copyof` accepts nothing else ([spec 12.4](spec/race-v0.md#124-saying-what-happens-copyof-cloneof-original)). |
| Source map | The link from a region of the generated Rust to its region of `.race`, so that an error of rustc shows on the right line (P3). |
| Stage | The part of a version before a stable release: `alpha`, `beta` or `rc`. |
| Template | A text of a resource file, written in ICU MessageFormat: named holes, plurals and choices in the rules of each language ([translating.md](translating.md)). |
| Token, trivia | A token is a word, a symbol, a literal or a layout mark of the source; trivia are what lies between tokens, spaces, comments and line breaks, kept in the tree so that it gives back the file. |
| Toolchain | The tools that compile a program: rustc, cargo, a linker and, with Python, uv and CPython, pinned by each version of Race and downloaded on demand ([design/toolchain.md](design/toolchain.md)). |
| Trace | The places that an error left, function and line, `load (main.race:20)`: each `fail` and each `try` adds one ([spec 11](spec/race-v0.md#11-errors)). |
| Type pattern | A pattern `name: Type` that tests the type of a value and binds it, such as `d: Dog` in a `match` or after `is` (decision [0062](decisions/0062-type-and-field-patterns.md)). |
