<div style="text-align: center;">

# RaceLang

> **The simplicity of Python. The speed and safety of Rust. Every ecosystem in one language.**

</div>

Race is a programming language that compiles to Rust. You write clean, readable code that feels like Python. Race turns it into optimized, memory-safe native code, and lets you use Python and Rust libraries directly, with no bindings to write.

```race
use python pandas as pd

private fn main ! PyError
    def prices: float[] as try pd.read_csv("trades.csv")["price"].to_list()

    def mut best as 0.0
    for i in range(prices.length)
        for j in range(i + 1, prices.length)
            best = max(best, prices[j] - prices[i])

    print("Best trade: {best}")
```

You keep the libraries you already use and the code stays readable. The result runs as native machine code, orders of magnitude faster than the same loop in Python.

---

## Why Race exists

Modern software is built across ecosystems. AI and data science live in Python. High-performance systems are written in Rust. Business applications are built in C# and TypeScript. With AI accelerating everything, new libraries and frameworks appear every week, and each one lives in its own world.

Today, developers have to choose between two kinds of language:

- **Productive but slow.** Python lets you build anything quickly, until performance becomes the bottleneck.
- **Fast but demanding.** Rust delivers top performance and memory safety, at the cost of a steep learning curve: ownership, lifetimes and the borrow checker.
  Combining the two means glue code, bindings, separate services and days lost to plumbing instead of building.

**Race removes that trade-off.** One language, one syntax, the full power of Rust underneath and direct access to the libraries of every ecosystem.

## What makes Race different

**Readable by default.**
An indentation-based syntax, clear keywords and one obvious way to write each thing. Code that reads like Python and is organized like C#.

**Rust underneath.**
Race compiles to idiomatic Rust, optimized by the Rust compiler and LLVM. You get native speed and memory safety without a garbage collector, and Rust's safety guarantees still apply to every line.

**Power on demand.**
By default, Race manages memory for you. When you need more, you say so with words you already know: `class` for objects with a single owner, `parallel` and `||>` to use every core, `shared`, `atomic` and `lock` for data that several threads work on. Explicit lifetimes, `unsafe` and SIMD come later, for experts. Beginners and Rust veterans can work in the same codebase, even in the same file.

**Every ecosystem, natively.**
`use python numpy` and `use rust tokio` work the same way. Any package from PyPI or crates.io can be used directly, with types and autocompletion, and no wrappers to write. Python code runs on the free-threaded interpreter, so it can use every CPU core without the global interpreter lock.

**No hidden costs.**
When Race simplifies something for you, such as a copy or a shared pointer, your editor shows it. You always know what your code costs.

**Errors that teach.**
Every error explains what went wrong, why, and how to fix it, in Race terms and on your line of code. Even errors from the Rust compiler are translated back to your source.

**Built for humans and AI.**
A regular grammar, a single official formatter and machine-readable diagnostics with suggested fixes make Race easy for AI assistants to write and correct, while staying pleasant for humans to read.

## Who Race is for

- **Python developers** who need real performance without leaving their libraries behind.
- **Rust developers** who want the same power with less ceremony.
- **C# and TypeScript developers** who want to build native, high-performance software in a familiar style.
- **Teams building with AI** that want a language their assistants can write reliably.

## Project status

Race is in early development. The language design (phase P0) is complete: the specification, the grammar and thirty-three example programs with the exact Rust the compiler must generate for them. The syntax (phase P1) is done too: the compiler reads every example into a lossless tree, explains syntax errors in Race terms, and `race fmt` gives every file its one canonical layout. Semantic analysis (P2) comes next. The first preview will focus on one promise: take a slow Python program, rewrite it in Race in minutes and make it run dramatically faster, while keeping its Python libraries.

Race is not ready for production yet. Watch the repository to follow its progress.

## Repository

| Path | Content |
|------|---------|
| [docs/spec/race-v0.md](docs/spec/race-v0.md) | Language specification v0 |
| [docs/spec/racedoc.md](docs/spec/racedoc.md) | RaceDoc, the documentation comment format |
| [docs/spec/grammar.ebnf](docs/spec/grammar.ebnf) | Formal grammar |
| [docs/decisions/](docs/decisions/) | Decision log |
| [docs/roadmap.md](docs/roadmap.md) | Phases, versions and rules |
| [apps/Race.Cli/](apps/Race.Cli/) | The `race` command: `race fmt` today, the other commands in P4 |
| [examples/](examples/) | 33 golden examples with their expected Rust |
| [packages/Race.Syntax/](packages/Race.Syntax/) | Lexer, layout pass, syntax tree ([Syntax.xml](packages/Race.Syntax/Syntax.xml)), parser, RaceDoc reader and formatter |
| [packages/Race.Syntax.Generator/](packages/Race.Syntax.Generator/) | Source generator of the syntax tree classes |
| [tests/](tests/) | .NET test suite (`just test`) |
| [tests/errors/](tests/errors/) | Broken files and the exact errors Race gives for them |
| [Justfile](Justfile) | Project commands: `just --list`; `just ci` runs what CI runs |
| [STATUS.md](STATUS.md), [IDEAS.md](IDEAS.md) | Weekly status, ideas parked for later phases |
