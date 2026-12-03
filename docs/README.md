<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="../branding/logo/racelang-logo-dark.svg">
    <img alt="RaceLang" src="../branding/logo/racelang-logo.svg" width="360">
  </picture>
</p>

# Documentation

For every reader of RaceLang: where each document is, by what you want to do. The terms they share are defined in
the [glossary](glossary.md). Documents marked (fr) also exist in French, beside the English.

## Use Race

| Document | Content |
|----------|---------|
| [getting-started.md](getting-started.md) | What `race` does today, how to install it, a first file formatted and an error explained |
| [cli.md](cli.md) (fr) | The `race` command: commands, options, the language of messages, exit codes |
| [diagnostics.md](diagnostics.md) (fr) | Every error and warning with its name, its code, its explanation and an example, generated from the catalog |
| [glossary.md](glossary.md) | The terms of these documents, each with one meaning |

## Learn the language

| Document | Content |
|----------|---------|
| [spec/race-v0.md](spec/race-v0.md) | The specification of Race v0: syntax, types, semantics, standard library, lowering to Rust |
| [spec/grammar.ebnf](spec/grammar.ebnf) | The formal grammar |
| [spec/racedoc.md](spec/racedoc.md) | RaceDoc: documentation comments, tags, runnable examples, checks |
| [examples/](../examples/) | The 35 golden examples, each with the Rust the compiler must generate for it |

## Contribute

| Document | Content |
|----------|---------|
| [CONTRIBUTING.md](../CONTRIBUTING.md) (fr) | A change from its issue to its release: branches, commits, pull requests |
| [AGENTS.md](../AGENTS.md) | The commands, rules and traps of the repository, for people and AI agents alike |
| [architecture.md](architecture.md) | How the compiler is built: the pipeline, the projects and their folders, conventions, tests |
| [packages/race-std/](../packages/race-std/) | The Rust crate that a generated program depends on for its errors, its indexes and its text, documented by its comments (`cargo doc`) |
| [tests/README.md](../tests/README.md) | Each family of tests, its command, and how to accept a changed output |
| [translating.md](translating.md) | How to translate Race: the resource files, the message format, the translated documents, adding a language |
| [translations.md](translations.md) | How much each language translates, generated from the resource files |

## Follow the project

| Document | Content |
|----------|---------|
| [roadmap.md](roadmap.md) | Vision, technical approach, phases P0 to P13, milestones, rules, risks |
| [design/interop.md](design/interop.md) | One interop backend per language (Python, Rust, Lua; C, C++ and assembly as an idea), and the foreign files of a project |
| [design/toolchain.md](design/toolchain.md) | The tools Race provides to compile a program, pinned and checked; linkers, licenses, security fixes |
| [design/syntax.md](design/syntax.md) | The final syntax, settled theme by theme before P2, and how it is applied |
| [decisions/](decisions/) | Why each choice was made and what was rejected, by domain |
| [STATUS.md](../STATUS.md), [IDEAS.md](../IDEAS.md) | Where the work is, and the ideas parked for later phases |
| [CHANGELOG.md](../CHANGELOG.md) | What changed in each release |
| [branding/](../branding/README.md) | The logos, icons and colors of RaceLang, and the rules for using them |
| [background/](background/) | Source documents the design started from, and outside reviews (not maintained) |

## Maintain the repository

| Document | Content |
|----------|---------|
| [maintaining.md](maintaining.md) | The settings, rulesets, secrets, labels and dependency updates of the GitHub repository |
| [releasing.md](releasing.md) | CalVer versions, the release workflow, what a release contains and how to check it |
