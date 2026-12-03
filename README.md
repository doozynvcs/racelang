<div align="center">

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="branding/logo/racelang-logo-dark.svg">
    <img alt="RaceLang" src="branding/logo/racelang-logo.svg" width="360">
  </picture>
</p>

> **The simplicity of Python. The speed and safety of Rust. Their libraries in one language.**

English · [Français](README.fr.md)

</div>

Race is a programming language that compiles to Rust. You write clean, readable code that feels like Python. Race turns
it into optimized, memory-safe native code, and lets you use Python and Rust libraries directly, with no bindings to
write.

```race
use python pandas as pd

private fn main() ! PyError
    prices: float[] is try pd.read_csv("trades.csv")["price"].to_list()

    mut best is 0.0
    for i in range(prices.length)
        for j in range(i + 1, prices.length)
            best = max(best, prices[j] - prices[i])

    print("Best trade: {best}")
```

You keep the libraries you already use and the code stays readable: pandas reads the file, then the loop runs as native
machine code instead of Python bytecode.

---

## Why Race exists

Modern software is built across ecosystems. AI and data science live in Python. High-performance systems are written in
Rust. With AI accelerating everything, new libraries and frameworks appear every week, and each one lives in its own
world.

Today, developers have to choose between two kinds of language:

- **Productive but slow.** Python lets you build anything quickly, until performance becomes the bottleneck.
- **Fast but demanding.** Rust delivers top performance and memory safety, at the cost of a steep learning curve:
  ownership, lifetimes and the borrow checker.

Combining the two means glue code, bindings, separate services and days lost to plumbing instead of building.

**Race removes that trade-off.** One language, one syntax, the full power of Rust underneath and direct access to the
libraries of Python and Rust.

## What makes Race different

**Readable by default.**
An indentation-based syntax, clear keywords and one obvious way to write each thing: `rate is 0.035` declares,
`mut total is 0` declares a value that changes. Code that reads like Python and is organized like C#.

**Rust underneath.**
Race compiles to idiomatic Rust, optimized by the Rust compiler and LLVM. You get native speed and memory safety without
a garbage collector, and Rust's safety guarantees still apply to every line: the generated code is checked by rustc.

**Power on demand.**
By default, Race manages memory for you. When you need more, you say so with words you already know: `class` for objects
with a single owner, `parallel` and `||>` to use every core, `shared`, `atomic` and `lock` for data that several threads
work on. Explicit lifetimes, `unsafe` and SIMD come later, for experts. Beginners and Rust veterans can work in the same
codebase, even in the same file.

**Python and Rust libraries, natively.**
`use python numpy` and `use rust tokio` work the same way. Any package from PyPI or crates.io can be used directly, with
types, documentation and autocompletion, and no wrappers to write. Python code runs on the free-threaded interpreter, so
it can use every CPU core when its packages support it. C# and TypeScript lend Race their keywords and structure, not
their libraries. Lua, for the mods of games, comes after the stable release.

**No hidden costs.**
When Race simplifies something for you, such as a copy, a shared pointer or a conversion from a Python value, your
editor shows it. You always know what your code costs.

**Errors that teach.**
Every error explains what went wrong and how to fix it, in Race terms, on your line of code and in your language
(English or French), including the habits you bring from other languages:

```text
error[declare-with-is]: Race declares a name with `is`, not `=`: write `total: float is ...`. `=` gives a new value to a name declared with `mut`.
 --> main.race:3:18  4501
  |
3 |     total: float = 0.0
  |                  ^
```

Errors from the Rust compiler and exceptions from Python are translated back to your source the same way, even when they
come from code you did not write.

**Built for humans and AI.**
A regular grammar, a single official formatter and machine-readable diagnostics with suggested fixes make Race easy for
AI assistants to write and correct, while staying pleasant for humans to read.

## Who Race is for

- **Python developers** who need real performance without leaving their libraries behind. They come first.
- **Rust developers** who want the same power with less ceremony.
- **C# and TypeScript developers** who want to build native, high-performance software in a familiar style.
- **Teams building with AI** that want a language their assistants can write reliably.

## Project status

Race is in early development, and no Race program runs yet: the compiler reads and formats Race, and emitting Rust comes
in phase P3.

- **Language design (P0), done.** The [specification](docs/spec/race-v0.md), the [grammar](docs/spec/grammar.ebnf) and
  35 [example programs](examples/) with the exact Rust the compiler must generate for them, checked by `cargo check`
  without warnings.
- **Syntax (P1), done.** The compiler reads every example into a lossless syntax tree, explains syntax errors in Race
  terms, and `race fmt` gives every file its one canonical layout.
- **Semantic analysis (P2), next.** Names, types, ownership and the checks that come before Rust.

The first release for testers, the alpha, will focus on one promise: take a slow Python program, rewrite it in Race in
minutes and make it run dramatically faster, while keeping its Python libraries. The [roadmap](docs/roadmap.md) has
every phase and its finish line; [STATUS.md](STATUS.md) says where the work is.

Race is not ready for production yet. Watch the repository to follow its progress.

## Install

Releases are published on the [Releases page](https://github.com/doozynvcs/racelang/releases), with one archive per
platform: Windows and Linux on x64 and Arm, and macOS on Apple silicon. Each holds `race`, one native binary that needs
nothing else installed, with its licenses and the notices of the libraries compiled into it. Versions are CalVer, such
as `2026.11.0-alpha.1`; [docs/releasing.md](docs/releasing.md) explains them and how to check a download.

```sh
race fmt --check src          # check that every .race file is in its canonical layout
race fmt src                  # format them
race explain declare-with-is  # what an error means and how to fix it
race --lang fr --help         # English or French; the default is the language of the system
```

[docs/getting-started.md](docs/getting-started.md) takes a first file through `race fmt` and `race explain`, and
[docs/cli.md](docs/cli.md) describes each command.

## FAQ

The questions people ask about Race, many of them from two outside [reviews](docs/background/README.md) of the project.

### Positioning

<details>
<summary><b>Why a new language rather than Mojo, Codon, Cython, Numba or PyO3?</b></summary>

Each solves part of the problem. Cython and Numba speed up parts of a Python program, which stays the host: you keep a
second language, or a decorated subset of Python. PyO3 lets you write those parts in Rust, with Rust's learning curve.
Codon compiles a statically typed subset of Python. Mojo is built on MLIR for AI and accelerated hardware, and reaches
Python libraries through CPython.

Race is a general-purpose language that compiles a whole program to readable Rust. It uses Python and Rust libraries as
dependencies, gets its memory safety checked by rustc, and has a compiler built from the start for editors and AI
assistants. That bet has to be proven with working programs, which is what the alpha is for.
</details>

<details>
<summary><b>Who is the first user, and what waits until later?</b></summary>

Python developers whose programs are too slow, typically data processing with loops that pandas or NumPy cannot
vectorize. The alpha is built for them alone: a Python program rewritten almost word for word, keeping its libraries,
running natively. Rust crates, async, the editor extension and the package registry come after it. C# and TypeScript
only lend their keywords (`class`, `interface`, `public`). Lua, for the mods of games, comes after the stable release
([roadmap](docs/roadmap.md#phases)), and calling code in C, C++ and assembly is an idea for later.
</details>

<details>
<summary><b>Will I need to know Rust?</b></summary>

No, that is the goal. Race reports its own errors before Rust sees the code, translates those of rustc onto your `.race`
lines (P3), and drives cargo for you (P4). You see Rust only if you open the generated crate, which stays readable.
Lifetimes and `unsafe` exist only in layer 3 (P10), for those who ask for them.
</details>

### Performance and Python

<details>
<summary><b>Is "100 times faster" measured?</b></summary>

Not yet: no Race program runs before P3. The figure comes from the kind of code in the
[pandas demo](examples/28-pandas-best-trade/main.race), a double loop over floats, where CPython runs every iteration in
its interpreter. pandas only reads the file there; the column is converted once into a Race list, then the loop runs
natively. Code that calls Python inside its hot loop gains little, and the editor shows each crossing as a cost.

P5 publishes a reproducible benchmark: the same program in CPython 3.15t, in Race and in hand-written Rust, with run
time, build time and memory, and the machine they ran on.
</details>

<details>
<summary><b>What about Python packages that do not support free-threading?</b></summary>

In free-threaded CPython, importing a native extension that does not declare free-threading support turns the GIL back
on. Race detects it when the package is added, says which package it is and what it changes, and runs the program with
the GIL: it stays correct, only Python code stops running in parallel. Race's own parallel code (`parallel`, `||>`)
never needs the GIL.
</details>

<details>
<summary><b>How far does the Python interop go?</b></summary>

Race types Python APIs from their stubs (`.pyi`), or by inspecting the module, and every Python call is fallible,
written with `try` ([decision 0028](docs/decisions/0028-python-calls-use-try.md)). What a stub does not describe, such
as attributes created at run time, is reached as a `PyObject` and checked when the program runs. Which packages are
fully typed, partly typed or out of reach will be listed with the alpha, from what its testers use.
</details>

### Safety and errors

<details>
<summary><b>How does Race keep Rust's guarantees if it hides ownership?</b></summary>

Race never emits `unsafe` outside layer 3: memory safety is checked by rustc on the generated code, not promised by
Race. Race chooses between a move, a borrow and a copy. It copies only when neither of the others works, and the editor
shows the copy, which can then be removed case by case. Inside one line it adds no copy: a line that changes what it is
still reading is an error, which says how to split it ([spec, 6.3](docs/spec/race-v0.md#63-assignment)). `class` gives
explicit single ownership where identity matters.
</details>

<details>
<summary><b>What if ownership inference turns out harder than planned?</b></summary>

Then Race adds more copies, and shows them, or refuses more lines, and says how to write them, rather than producing
wrong programs. The cautious version is the plan from the start ([roadmap, risks](docs/roadmap.md#risks)): P2 is not done
until every copy it adds to the examples is listed, and later versions remove them case by case.
</details>

<details>
<summary><b>What happens when an error comes from rustc or Python, in code I did not write?</b></summary>

It reaches you in the same format, on the `.race` line that caused it
([decision 0032](docs/decisions/0032-errors-and-docs-in-race-terms.md)): source maps lead from the generated Rust back
to Race, and a Python traceback shows the `.race` lines that led to the call. When Race cannot rephrase an error, it
still shows it on the right line, with the original message, so nothing is hidden.
</details>

<details>
<summary><b>How will I debug a Race program?</b></summary>

In the alpha, through errors and panics that point to `.race` lines. Breakpoints and variables in `.race` files need a
debug adapter that maps them onto the generated Rust through the source maps; it is planned with the VS Code extension
(P6) and not designed yet.
</details>

<details>
<summary><b>Are the downloads safe?</b></summary>

Nothing is downloaded without a pinned version and a checksum: the lockfiles of cargo and uv record them for crates and
Python packages, and `race.lock` for the Python runtime and Race packages. The package registry of P11 signs what it
serves.
</details>

### AI

<details>
<summary><b>Why would someone who codes with an AI assistant need Race?</b></summary>

Assistants write Python easily, but it runs slowly; they write fast Rust at the cost of more rounds with the borrow
checker. Race asks less of them: one regular grammar, one formatter, and errors that carry their fix, in JSON (P3) and
through an MCP server (P7). Its checks find before the program runs what Python finds only while it runs: wrong types,
unhandled errors, missing `match` cases.
</details>

### The project

<details>
<summary><b>Is the roadmap realistic for one person?</b></summary>

The roadmap is an estimate, about 70 weeks full time, and it is built to survive being wrong. Each phase ends with a
demo, a task that takes twice its estimate is cut down, ideas outside the phase wait in [IDEAS.md](IDEAS.md), and the
alpha is the only goal until it ships. The phases after it will be planned again with what its testers report.
</details>

<details>
<summary><b>Is the language stable? How can I help?</b></summary>

The syntax is final since December 2026 (decisions 0055 to 0069). The rest, such as the standard library, may change
until the stable release, each time with a [decision record](docs/decisions/). Today the best help is an issue: a
question, a program you would like to write in Race, or a point of the design you disagree with. The code is open
source, under MIT or Apache-2.0, and [CONTRIBUTING.md](CONTRIBUTING.md) explains how to contribute.
</details>

<details>
<summary><b>Will Race have its own libraries?</b></summary>

A standard library v0 ([spec, section 15](docs/spec/race-v0.md#15-standard-library-v0)) covers text, files, time, math
and collections. For the rest, Race uses crates.io and PyPI rather than rebuilding them. P8 decides which common needs,
such as JSON, regex or HTTP, get a standard module and which a recommended crate, and the registry of P11 holds Race
packages.
</details>

## Building from source

The [dev container](.devcontainer/) has every tool at the version the repository pins
([decision 0040](docs/decisions/0040-pinned-toolchains.md)): open the folder in VS Code with Dev Containers, or in
GitHub Codespaces. Without it, install the [.NET SDK](https://dotnet.microsoft.com/download) of `global.json`,
[rustup](https://rustup.rs), which installs the Rust of `rust-toolchain.toml`, [uv](https://docs.astral.sh/uv/), which
installs the Python of `.python-version` and the tools of `eng/`, and [just](https://just.systems) 1.56 or later.

```sh
just setup                          # .NET tools and packages, the tools of eng/, the git hooks
just test                           # every test, the golden examples included
just race fmt --check examples      # the race command, run from the sources
just publish win-x64                # a native race binary in artifacts/, as a release builds it
just --list                         # every command; `just ci` runs what CI runs
```

[docs/architecture.md](docs/architecture.md) explains how the compiler is built.

## Repository

| Path | Content |
|------|---------|
| [docs/](docs/README.md) | Every document, by what you want to do, and the [glossary](docs/glossary.md) of their terms |
| [docs/getting-started.md](docs/getting-started.md) | A first file formatted, and an error explained |
| [docs/spec/race-v0.md](docs/spec/race-v0.md) | Language specification v0 |
| [docs/spec/racedoc.md](docs/spec/racedoc.md) | RaceDoc, the documentation comment format |
| [docs/spec/grammar.ebnf](docs/spec/grammar.ebnf) | Formal grammar |
| [docs/cli.md](docs/cli.md) | The `race` command: commands, options, exit codes |
| [docs/diagnostics.md](docs/diagnostics.md) | Every error and warning, with its code and explanation |
| [docs/architecture.md](docs/architecture.md) | How the compiler is built, and where each phase adds to it |
| [docs/releasing.md](docs/releasing.md) | Versions, releases, and what a release contains |
| [docs/decisions/](docs/decisions/) | Decision log |
| [docs/roadmap.md](docs/roadmap.md) | Phases, versions and rules |
| [apps/Race.Cli/](apps/Race.Cli/) | The `race` command: `race fmt` today, the other commands in P4 |
| [examples/](examples/) | 35 golden examples with their expected Rust |
| [packages/Race.Syntax/](packages/Race.Syntax/) | Lexer, layout pass, syntax tree ([Syntax.xml](packages/Race.Syntax/Syntax.xml)), parser, RaceDoc reader and formatter |
| [packages/Race.Syntax.Generator/](packages/Race.Syntax.Generator/) | Source generator of the syntax tree classes |
| [packages/race-std/](packages/race-std/) | The Rust side of the Race library: errors and their traces, indexes and text |
| [tests/](tests/) | The tests, each family with its command ([tests/README.md](tests/README.md)) |
| [eng/](eng/) | Build scripts (the version of the next release, the check of commit messages, the check of a binary) and the pinned command-line tools |
| [branding/](branding/README.md) | The logos, icons and colors of RaceLang, and the rules for using them |
| [Justfile](Justfile) | Project commands: `just --list`; `just ci` runs what CI runs |
| [.devcontainer/](.devcontainer/) | The development environment, with every tool at its pinned version |
| [AGENTS.md](AGENTS.md) | How to work on the repository, for people and AI agents |
| [STATUS.md](STATUS.md), [IDEAS.md](IDEAS.md) | Weekly status, ideas parked for later phases |
| [CONTRIBUTING.md](CONTRIBUTING.md), [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) | How to contribute, from a branch to a release, and the code of conduct |
| [SUPPORT.md](SUPPORT.md), [SECURITY.md](SECURITY.md) | Where to ask a question, how to report a vulnerability |
| [CHANGELOG.md](CHANGELOG.md), [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) | What changed in each release, the licenses of the libraries in `race` |

## License

RaceLang is developed by Permasoft Co. LLC and available under either the [MIT license](LICENSE-MIT) or the
[Apache License 2.0](LICENSE-APACHE), at your option ([decision 0036](docs/decisions/0036-dual-license.md)). RaceLang™
is a trademark of Permasoft Co. LLC ([decision 0039](docs/decisions/0039-product-name-racelang.md)).
