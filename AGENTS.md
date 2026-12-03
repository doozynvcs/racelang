# Working on RaceLang

For anyone who changes this repository, people and AI agents alike: how it is built, the commands, the rules and the
traps. The same rules apply to every contribution, whoever or whatever wrote it; [CONTRIBUTING.md](CONTRIBUTING.md)
follows a change from its branch to its release.

## What this is

Race is a typed, indentation-based language that will compile to Rust. The compiler is written in C# on the Roslyn
model; today it reads, checks and formats Race (`race fmt`), and no Race program runs yet. The phases are in
[docs/roadmap.md](docs/roadmap.md), the design in [docs/spec/](docs/spec/), the reasons in
[docs/decisions/](docs/decisions/), and the code in [docs/architecture.md](docs/architecture.md).

| Path | Content |
|------|---------|
| `packages/Race.Syntax/` | Lexer, layout, parser, syntax trees (generated from `Syntax.xml`), formatter, RaceDoc reader, diagnostics |
| `packages/Race.Syntax.Generator/` | The source generator of the syntax tree |
| `packages/race-std/` | A Rust crate: the Rust side of the Race library, in the cargo workspace of `examples/` |
| `apps/Race.Cli/` | The `race` command, published with Native AOT |
| `tests/` | One test project per project; `tests/errors/` holds broken files and the exact errors they give |
| `examples/` | 35 golden examples: `main.race` and the Rust crate the compiler must generate for it |
| `branding/` | Logos, icons and colors; `branding/README.md` has the rules for using them |
| `eng/` | Scripts (Python, run with `uv run`) and the pinned command-line tools (`pyproject.toml`, `uv.lock`) |

## Commands

Every command goes through the [Justfile](Justfile) (`just --list`). The [dev container](.devcontainer/) has every
tool at its pinned version; outside it, install the .NET SDK of `global.json`, rustup, uv and just 1.56 or later.

```sh
just setup            # once per clone: .NET tools and packages, the tools of eng/, the git hooks
just ci               # what CI runs: restore, format-check, lint, test
just test             # every test, the golden examples included (they need cargo); test-syntax, test-cli,
                      # test-examples, test-scripts run one family (tests/README.md)
just format           # format C#, the expected Rust, race-std and the scripts of eng/
just update-expected  # rewrite the expected outputs (tests/errors, snapshots), then review them with git diff
just coverage         # the .NET tests with coverage, in TestResults/
just smoke artifacts/win-x64/race.exe   # check a published binary, after just publish win-x64
just race fmt --check examples
```

## Rules

- Read before writing: behavior comes from the code, not from a file name or a document that may be stale.
- A change of the language, the command line, a diagnostic or a file format is a decision: one short record in
  `docs/decisions/`, numbered in order, never renumbered or deleted. A later decision supersedes or amends an earlier
  one, which says so in its status line.
- A language feature starts with `.race` examples and their expected Rust (roadmap rule 3). The expected crates of
  `examples/*/expected/` are frozen: change them only when a decision asks for it.
- Update every place a change reaches in the same change: code, tests, `tests/errors`, spec, grammar, docs, both
  languages of the resource files and of the translated documents (`README.fr.md`, `CONTRIBUTING.fr.md`,
  `docs/cli.fr.md`: a test names the one left behind).
- A diagnostic is an entry of `DiagnosticCatalog` (decision 0042): its slug is never renamed or reused, its code comes
  from the digits of its category and subcategory, its explanation is in `Resources/Explanations.resx` in every
  language, and `just update-expected` writes `docs/diagnostics.md` and every output that shows codes.
- Ideas outside the current phase go to `IDEAS.md`; `STATUS.md` gets three lines at each step.
- Commits follow Conventional Commits, with the types and scopes of `eng/commit-message.py`; the commit-msg hook and
  CI check them. Branches are `<type>/<topic>`. Never skip the hooks (`--no-verify`).

## Code

- C#: CSharpier formats; `.editorconfig` and the analyzers of `Directory.Build.props` run in every build, and a
  warning fails it. One type per file, partial classes by topic, models as records, comments that say why.
- Nothing that Native AOT cannot compile: no reflection over types, no code generated at run time.
- Code, comments and docs are in English. Every text a user reads is a key of a `.resx` file, in English and French,
  written as one ICU MessageFormat template: never joined from translated pieces ([translating.md](docs/translating.md)).
- An invalid input gives a diagnostic, never an exception; exceptions are bugs or environment failures.
- Python scripts in `eng/`: a PEP 723 header, type annotations, PEP 257 docstrings, a `--test` self-test; ruff and
  mypy check them.

## Traps

- Every text file is LF (`.gitattributes`); the golden tests compare bytes. On Windows, write files with LF, and from
  Python pass `newline="\n"`.
- Versions are pinned in one file each (decision 0040): `global.json`, `rust-toolchain.toml`, `.python-version`,
  `.config/dotnet-tools.json`, `eng/pyproject.toml`. Never copy a version elsewhere.
- Without rustup, `rust-toolchain.toml` is ignored: a machine with another Rust checks the examples with it. CI and
  the dev container use the pinned one.
- A Native AOT publish needs the C++ tools of the platform: Visual Studio's on Windows (from Git Bash, the Visual
  Studio Installer folder must be on the `PATH` for `vswhere`), clang on Linux, Xcode's on macOS.
