# Roadmap

For anyone who wants to know where Race is going: the vision, the phases and their finish lines, the rules that
keep the project on track, and the risks. Updated 2026-12-03, when the syntax closed: P0 and P1 are done, the syntax
is final (decisions 0055 to 0069), and `samples/`, the highlighting, then P2 (semantic analysis) follow. What this page
proposes beyond the decisions already taken says so, with the decision that would settle it. The original plan, in
French, from when the project was still called Oxy, is [background/roadmap-2026-11-27.pdf](background/roadmap-2026-11-27.pdf);
this page replaces it.

## Vision

Race is a language as simple as Python that compiles to Rust: Rust's speed and safety without its complexity, with
Python and Rust libraries usable directly.

Audiences, in order of priority:

1. Python developers who need speed: everything is explained, `use python` works the first time, Rust stays
   invisible.
2. Rust developers tired of the syntax: they keep fine control when they ask for it.
3. C# and TypeScript developers who want native code, with familiar keywords (`class`, `interface`, `public`).
4. AI assistants, which write a growing share of code.

Design principles:

- **Complexity on demand.** Values by default (`struct`, `record`); objects with one owner when identity matters
  (`class`); shared state when tasks work together (`shared`, `atomic`, `lock`); explicit lifetimes, `unsafe` and SIMD
  for experts (layer 3, P10). One file can mix them.
- **No hidden cost.** Every copy or `Box` the compiler adds, and every conversion between a Python value and a Race
  value, is shown discreetly in the editor.
- **Automatic interop.** A crate or Python package published yesterday is usable without a hand-written wrapper.
- **Errors are part of the product.** Each error says what, why, and proposes the fix, in Race terms, never in Rust
  jargon. Errors from rustc and from Python reach the user in the same format and on the right `.race` line, even
  when they come from code the user did not write (decision 0032).
- **Documentation everywhere.** Hover and completion show the documentation of Race, Python and Rust code alike:
  RaceDoc, docstrings and rustdoc (decision 0032).
- **Readable by humans, regular for AI.** Keyword-first syntax, one way to write each thing, one official formatter,
  structured JSON diagnostics.

The "wow" moment of the alpha: a slow Python script, rewritten almost word for word in Race while keeping pandas,
runs 100 times faster after 5 minutes of work ([example 28](../examples/28-pandas-best-trade/main.race)). The figure
is the target; P5's benchmark measures it.

## Technical approach

A hand-written compiler in C# on the Roslyn model: one engine serves the command line, the editor and AI tools.

- .NET 10 (LTS); the `race` command is published with Native AOT (one binary, instant start).
- Red/green syntax trees as in Roslyn: every space and comment is kept, which makes the formatter, automatic fixes and
  incremental reparsing possible.
- An incremental query engine: each result (tree, types, symbols) is cached and recomputed only when its inputs
  change. The CLI and the editor use the same engine.
- Race drives cargo and uv; it does not rewrite them. Rust: `cargo build --message-format=json`. Python: uv for the
  3.15t runtime and packages (decision 0040). Race provides them too, each version of Race pinning its tools and
  downloading them on demand, never from the `PATH` (decision 0053, [design/toolchain.md](design/toolchain.md)).
- Source maps: each region of the generated Rust points to its region of `.race`, to translate rustc errors and for
  debugging.
- External library APIs: a small Python script, run in the managed runtime, exports a package's API (`.pyi` files,
  otherwise inspection) as JSON; on the Rust side, rustdoc's JSON output.
- Nothing is downloaded without a pinned version and a checksum: `race.lock` records them for Race packages and the
  Python runtime, the lockfiles of cargo and uv for crates and Python packages.
- Golden tests from the start: for each example, the expected Rust and the expected errors are frozen in files and
  compared automatically.

Rejected: a parser generator (generic error messages, poor incremental support) and a light transpiler that lets
rustc do every check (no way to infer `&`, `&mut` and copies, to type `use python`, or to offer completion).

## Project layout

Like `obj/` and `bin/` in C#, everything a build produces lives in a `.race/` folder at the project root, ignored by
git and deletable at any time with `race clean`.

```text
my-app/
├── race.toml              project: name, version, dependencies
├── race.lock              exact resolved versions and checksums (race, rust, python), committed
├── src/main.race
├── tests/
└── .race/                 generated, git-ignored
    ├── obj/
    │   ├── gen/           generated Rust crate
    │   ├── maps/          source maps .rs → .race
    │   ├── cargo/         cargo target directory
    │   ├── python/        project Python packages (cp315t wheels)
    │   ├── api/           extracted Python and Rust APIs (JSON)
    │   └── cache/         incremental cache: trees, types, symbols
    └── bin/<dev|prod>/<platform>/<arch>/
```

`dev` builds fast with checks and debug info; `prod` enables every optimization (LTO, `target-cpu`,
`panic = "abort"`): `race build --prod --target linux-arm64`. What is identical across projects (toolchains, Python
runtimes, crate index, wheels, extracted APIs) is downloaded once into `~/.race/`.

## Phases

Thirteen phases up to the stable release, about 70 weeks for one person full time, then a phase for Lua. Each phase
ends with a concrete demo; the next phase does not start until it passes.

| Phase | Weeks | What is built | Done when |
|-------|-------|---------------|-----------|
| **P0** Language design | 3 | Spec v0, EBNF grammar, keywords, indentation rules, RaceDoc, 30 golden examples with their expected Rust (including the pandas demo), .NET 10 solution, CI, decision log | The 30 examples are reviewed and frozen as golden tests |
| **P1** Parser and syntax | 6 | Lexer with `INDENT`/`DEDENT`, recursive-descent parser, full trees, error recovery, teaching syntax errors, doc comments parsed, the `race` command and `race fmt` in English and French, CalVer releases of Native AOT binaries; generators (`yield`, `Iterator<T>`, `Iterable<T>`) specified with three golden examples; variables written `x is y` | The examples parse and reformat identically (33 then, 35 now); a broken file gives a clear error and analysis continues |
| **P2** Semantic analysis | 8 | Modules and names, visibility, types and local inference, enums and exhaustive `match`, `! E`, layer 1 ownership inference (`&`, `&mut`, move, copy), class single-owner checks, concurrency checks (`shared`, `atomic`, `lock`), RaceDoc checks, cost reporting | Every example is typed; every added copy is listed; 50 wrong programs give the right Race error |
| **P3** Rust emission and errors | 5 | Idiomatic Rust emitter (including rayon, scoped threads, rustdoc and doctests from RaceDoc), source maps, cargo driving, generators lowered to state machines, rustc errors mapped back to `.race` (also those in code the user did not write: derives, generated iterators, PyO3 glue), `--json` output | The examples compile and run; a borrow-checker error shows on the right `.race` line with an explanation; an error in generated code points to the Race code that produced it |
| **P4** CLI and project | 3 | `race new`, `build`, `run`, `check`, `test` (`cargo test`, RaceDoc examples included), `clean`, `fmt`; `race.toml`, `race.lock`, `.race/` folder; the pinned Rust toolchain, downloaded on demand and checked (decision 0053) | A project is created, built and run without ever touching cargo |
| **P5** Python interop | 6 | Managed 3.15t runtime through uv, both in the toolchain, `race add python`, the first interop backend (decision 0052), the stage of foreign files for `.py` files, API extraction to JSON, generated PyO3 bindings, typed NumPy arrays, catching Python exceptions, Python errors in Race format (a traceback shows the `.race` lines that led to the call), docstrings extracted with the API, GIL fallback mode and a free-threading report for each package added, a reproducible benchmark (`benchmarks/`: the same program in CPython 3.15t, in Race and in hand-written Rust, with run time, build time and memory, and the machine they ran on) | The pandas demo runs, typed, with a measured speed-up; an exception raised inside pandas shows the `.race` line that called it → **Alpha** |
| **P6** LSP and VS Code | 6 | Language server on the shared engine: live errors, completion and hover with documentation (RaceDoc for Race, docstrings for Python), go to definition, rename, greyed cost hints; VS Code extension on the Marketplace and Open VSX | `pd.` offers the pandas API with its documentation; errors appear while typing in under 200 ms |
| **P7** Ready for AI | 2 | MCP server (check, explain an error, search the docs), compact spec as `llms.txt`, fixes in the JSON output | An AI agent writes the pandas demo and fixes its own errors → **Preview** |
| **P8** `use rust` | 6 | `race add rust`, API extraction through rustdoc JSON, Rust ↔ Race type mapping, crate completion and hover with rustdoc documentation | A program uses serde and regex with full completion and documentation |
| **P9** Async, tokio, gRPC | 7 | `async`/`await`, `spawn`, channels, blocking calls, tokio runtime, `use proto` (tonic) | The semantic search service runs → **Services** |
| **P10** Layer 3 | 5 | Explicit lifetimes, `unsafe`, SIMD types, attributes (`@inline`...) | The SIMD vector index compiles and matches hand-written Rust |
| **P11** Package registry | 7 | ASP.NET Core server, `race publish`, Race version resolution (Rust and Python stay with cargo and uv), signatures and checksums, `race doc` (RaceDoc to HTML) | A published package installs on another machine with its documentation → **Ecosystem** |
| **P12** Packaging | 6 | Cross-compilation per platform and architecture, embedded Python (folder or single file), trimming, GIL test, installers; an offline bundle of the toolchain | The service runs on Windows, Linux and macOS from a copied folder, with nothing installed → **Stable** |
| **P13** `use lua` | to plan | The Lua backend on mlua, Luau for mods with its sandbox, limits of memory and time per mod, reloading a mod, Lua files of a project | A game written in Race loads a mod in Luau, which cannot touch files and is stopped when it runs too long |

What changed in P0 compared with the original plan: `shared`, `atomic`, `lock` and data parallelism (`parallel`,
`||>`, `|*>`) moved from P9 and P10 into v0, in a structured form that needs no `Arc`; `own`, `edit` and `view` were
dropped (the compiler infers them, and classes give explicit single ownership); RaceDoc was added to every phase from
P1 to P11, and its examples compile to rustdoc doctests, so no Race test runner is needed.

What changed in P1: variables became `x is y` and `mut x is y` (decision 0034); generators were added (decision 0033);
every message and every text of the command line exists in English and in French (decision 0038); releases are
CalVer, built with Native AOT and published from one workflow from P1 on rather than in P4 (decision 0037), and the
milestones v0.1 to v1.0 became Alpha, Preview, Services, Ecosystem and Stable; errors from rustc and Python, and the
documentation of Python and Rust packages, became explicit deliverables of P3, P5, P6 and P8 (decision 0032); P5
gained a reproducible benchmark and a free-threading report, after two outside reviews asked how the speed-up would be
measured and what happens when a package needs the GIL ([background/](background/README.md)). The catalog of
diagnostics, planned for P3, came with the hardening of P1: every diagnostic has a name and a hexadecimal code, an
explanation that `race explain` shows, and a generated reference (decision 0042). The hardening also reworked the
syntax, so that `is` gives every name its value, with `a if c else b` and `xor` (decision 0043), regular expression
literals (0044), names in ASCII (0046) and conversions with `as` (0049); made every text an ICU MessageFormat template
translated in Crowdin (0045, 0047); gave each family of tests a role (0048); hardened CI and releases (0050); and
organized the documents by reader (0051).

Decided at the end of P1 (decisions 0052 and 0053, [design/interop.md](design/interop.md),
[design/toolchain.md](design/toolchain.md)): one interop backend per language, Lua after the stable release, and a
toolchain that Race provides: Rust in P4, uv and CPython in P5, an offline bundle in P12. Calling C, C++ and assembly
waits in [IDEAS.md](../IDEAS.md).

Decided when P1 closed (decision 0054, [design/syntax.md](design/syntax.md)): before P2, the syntax takes its final
form, applied one decision at a time; new examples in `samples/` then replace `examples/`, and a TextMate grammar colors
Race on GitHub, in editors and in the errors of `race`. Rule 6 allows it: P2 builds on the syntax tree, so changing the
syntax after it would rewrite the analysis too.

What changed in the syntax (decisions 0055 to 0069): the result follows `:` and imports use `.` (0055, 0056); every
lambda starts with `lambda`, and ends its line with a block (0057, 0059); a member takes its value with `is` and a
property computes with `get` and `set` (0058, 0065); comparisons chain, `else return` leaves, patterns name types and
fields (0060 to 0062); classes inherit and are built by `init` (0063, 0064); `copyof`, `cloneof` and `original` replace
`.copy()` (0066); an error is a class that extends `Error`, with a trace (0067); a text counts in characters (0068);
the order of evaluation and the Rust of classes with children are fixed (0069). The syntax is final: `samples/`, the
highlighting, then P2 follow.

### Where P1 ends

P1 delivered what its row promises, and more: every message has a name, a code and an explanation in two languages,
the syntax took its final P1 form, and 735 tests checked it. It closed on 2026-12-02, by rule 1 and the hardening:

1. the hardening merged into `main`, CI green on the three systems;
2. the first release, `2026.12.0-alpha.1`, published its Native AOT binaries;
3. the demo of P1 recorded: a broken file, its errors in English and French, then `race fmt` on the 35 examples.

### P2 as defined today

The row above, built in a project of its own, `Race.Semantics`, on the red tree ([architecture](architecture.md)). 20
diagnostics are already specified for it ([diagnostics.md](diagnostics.md)): the 17 checks of RaceDoc, `invalid-regex`,
`invalid-cast` and `use-after-move`. [IDEAS.md](../IDEAS.md) holds 2 ideas and 3 small defects of syntax v1 marked P2,
to read before P2 starts (rule 2): each one joins P2 with three examples (rule 3) or waits.

### Dependencies between phases

- P3 emits from the symbols and types of P2; it settles the linker of each platform.
- P4 brings the toolchain that P3 used from rustup, so that `race build` needs nothing installed but the platform's
  linker prerequisite on Windows and macOS.
- P5 adds uv and CPython to the toolchain and builds the first interop backend; P6 and P7 show its API models.
- P8 checks that the backend holds for a second language, with a nightly rustdoc pinned for extraction.
- P12 ships the offline bundle and embeds the Python runtime in packaged programs.
- P13 needs the backend of P5 and P8 and the stage of foreign files.

### Moving to the next phase

Beyond rule 1, a phase ends when its "done when" passes, CI is green on the three systems, its demo is
recorded, `STATUS.md` says so, every change of course has its decision, and `IDEAS.md` has been read.

## Milestones and versions

Versions are CalVer (decision 0037): `YEAR.MONTH.PATCH`, with `-alpha.N`, `-beta.N` and `-rc.N` before a stable release,
such as `2027.6.0-alpha.1`. A release can be made at any time ([releasing.md](releasing.md)); the milestones below are
reached by the releases of the stage they name.

| Milestone | Around week | Releases | What it unlocks | For whom |
|-----------|-------------|----------|-----------------|----------|
| **Alpha** | 31 | `alpha` | The demo: Python code 100× faster, teaching errors, command line | 5 to 10 invited Python developers |
| **Preview** | 39 | `beta` | VS Code extension, completion, MCP server for AI | Public announcement |
| **Services** | 52 | `beta` | Rust crates, async, gRPC: real services | Rust, C# and TypeScript developers |
| **Ecosystem** | 64 | `rc` | Layer 3, package registry: the Race ecosystem starts | Library authors |
| **Stable** | 70 | stable | Cross-platform packaging, syntax stability promised | Production use |

Lua (P13) comes in stable releases after it.

## Rules

One active phase at a time; every idea outside it waits in a separate file. This is the rule that protects the
project from scattering.

1. **One phase, one finish line.** The next phase starts only once the previous demo has passed and been recorded (a
   short video is enough).
2. **An idea parking lot.** Every idea outside the phase goes to [IDEAS.md](../IDEAS.md), with the phase where it
   would fit. It is read only at the end of a phase.
3. **Spec before code.** Each language feature starts with three `.race` examples and their expected Rust, added to
   the golden tests.
4. **A decision log.** Each important choice fits in a 10-line record in [decisions/](decisions/): context, decision,
   what was rejected. A decision is not reopened without a new fact.
5. **A time limit.** A task that takes twice its estimate is cut down, and the rest goes to the parking lot.
6. **No big rewrite before the alpha**, unless something truly blocks.
7. **A status every Friday.** Three lines in [STATUS.md](../STATUS.md): what works, what blocks, the next step.
8. **Show early.** From the alpha, 5 Python developers test the demo; what blocks them comes before any new feature.

## Risks

The main risk is automatic memory inference (layer 1): it is the central promise and the hardest part, so it starts
cautious and improves afterwards.

| Risk | Why it is hard | Mitigation |
|------|----------------|------------|
| Ownership inference too ambitious | Choosing alone between `&`, `&mut`, move and copy touches Rust's subtlest cases | A cautious first version: a copy when neither a move nor a borrow works, always shown greyed out, and an error for a line that changes what it still reads (spec 6.3, 12.3); optimize case by case, guided by the golden tests |
| rustc errors impossible to translate cleanly | Some errors concern code the user did not write | Catch as many errors as possible in Race's own analysis, before rustc; otherwise show the error on the right `.race` line with a link to the explanation |
| Concurrency errors surfacing from rustc (`Send`, `Sync`) | The rules are subtle and the messages talk about traits | Race checks what tasks touch (spec 13.6) before emitting; structured concurrency keeps every case scoped |
| Unstable rustdoc JSON output | The format still evolves | Pin a nightly toolchain used only for extraction; cache APIs per crate version |
| Python libraries without free-threaded support | Importing them re-enables the GIL | Detect it at build time with a clear message; fallback mode with the GIL |
| Python calls inside hot loops | Each call crosses from native code into the interpreter, which can cost more than the loop saves | Show every crossing as a cost in the editor; the documentation and the examples convert data once at the boundary, then loop in Race |
| Slow Rust compilation | cargo can take tens of seconds | `race check` and the editor use only Race's analysis; cargo only for `build` and `run`, with its incremental cache |
| Scattering on a solo project | The scope is huge | The rules above, and the alpha as the only goal until it ships |
| Linkers that Race may not ship | `link.exe`, the Windows SDK and the macOS SDK forbid redistribution | One prerequisite, installed once and checked by `race`; evaluate llvm-mingw on Windows in P3 ([design/toolchain.md](design/toolchain.md#linkers)) |
| Embedding CPython from python-build-standalone | Its documentation does not say which archives ship a shared libpython | Check it at the start of P5, before the backend depends on it |
