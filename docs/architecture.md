# Architecture

How the Race compiler is built at the end of P1, and where each later phase adds to it. The reasons behind each choice
are in the [decision log](decisions/); the plan is in the [roadmap](roadmap.md).

## The pipeline

```
source text
  │  Lexer           tokens with their trivia (spaces, comments, line breaks); lexical errors
  ▼
tokens
  │  Layout          adds NEWLINE, INDENT and DEDENT (spec 3.3, 3.4); indentation errors
  ▼
tokens with layout
  │  Parser          recursive descent over grammar.ebnf; syntax errors, never stopping at the first
  ▼
green tree           immutable, without positions: shared and reused (decision 0030)
  │  SyntaxTree      wraps it in a red tree: typed nodes, parents and positions, created on demand
  ▼
red tree  ──►  Formatter (race fmt)  ·  DocComment (RaceDoc reader)  ·  semantic analysis (P2)
```

Three properties hold at every step:

- **Lossless.** Every character of the source is in exactly one token or trivia, errors included, so
  `tree.Root.ToFullString()` gives back the file. The formatter, automatic fixes and incremental reparsing rely on it.
- **Whole trees.** An error never stops the parser: a missing token is created empty, a token that fits nowhere is
  kept as trivia of the next one, and the rest of the file is read. Each mistake gives one error.
- **Errors in Race terms.** Each diagnostic has a stable code (`declare-with-is`), says what is wrong and how to fix
  it, and recognizes the habits of Python, C#, Rust and JavaScript (decision 0032). `tests/errors` freezes the exact
  output.

## Projects

| Project | Role |
|---------|------|
| [packages/Race.Syntax](../packages/Race.Syntax/) | Source text to syntax tree, and back: lexer, layout, parser, trees, formatter, RaceDoc reader |
| [packages/Race.Syntax.Generator](../packages/Race.Syntax.Generator/) | Source generator: writes the typed tree classes from [Syntax.xml](../packages/Race.Syntax/Syntax.xml) at build time (decision 0031) |
| [apps/Race.Cli](../apps/Race.Cli/) | The `race` command (decision 0035) |
| [tests/](../tests/) | One test project per project, and the golden examples |

### Race.Syntax

| Folder | Content |
|--------|---------|
| `Text/` | `TextSpan` |
| `Diagnostics/` | `Diagnostic` (code, message, span) and `DiagnosticFormatter`, the one layout of an error, as styled pieces |
| `Lexing/` | `Lexer` (partial by topic: numbers, text, punctuation) and `Layout` |
| `Parsing/` | `Parser`, partial by area of the grammar: declarations, types, statements, expressions, patterns, lists |
| `Tree/` | `SyntaxKind`, `SyntaxFacts`, the red tree (`SyntaxNode`, `SyntaxToken`, lists) and `Green/`, the green tree |
| `Formatting/` | `Formatter`, partial: nodes, tokens and trivia, spacing roles, RaceDoc tag alignment |
| `Documentation/` | `DocComment` and its parts, and the reader that fills them from comment trivia |

`SyntaxTree.Parse(text)` is the entry point: it runs the pipeline and returns the root and the diagnostics in source
order. The public API is one namespace, `Race.Syntax`, as in Roslyn: folders group the code, not the API. The green
tree is internal.

Each node of the tree is declared once in `Syntax.xml`: its fields, their types and the token kinds they accept. The
generator turns each node into a red class with one property per field (`VariableStatementSyntax.Binding`) and a
green factory that the parser calls; debug builds assert that every child has the kind the schema gives it.

### Race.Cli

| Path | Content |
|------|---------|
| `RaceApp.cs` | The command tree (System.CommandLine), usage errors and internal errors |
| `ExitCode.cs` | The codes shared by every command: 0 success, 1 a problem found, 2 a wrong command line, 101 a bug |
| `Commands/<Name>/` | One folder per command: its command line, the code that runs it, and its report |
| `Files/` | Finding the `.race` files that paths name, and showing a path |
| `Output/` | The terminal (Spectre.Console), the theme, and the views shared by commands: diagnostics, help, version |

Output goes through `Terminal`: colored and wrapped in a terminal, plain and never wrapped in a pipe, a file or a test.
A diagnostic is printed from `DiagnosticFormatter.Layout`, so the command line shows exactly what `tests/errors`
freezes.

## Conventions

- One type per file, named after it; a large class is split into partial files by topic (`Parser.Expressions.cs`).
- Models are records (`Diagnostic`, `DocComment`, `FormattedFile`); behavior lives in classes that build or read them.
- Nothing in the compiler and the command line that Native AOT cannot compile, such as discovering types or
  generating code at run time: `race` is published with Native AOT (P4), and the AOT analyzers run on every build.
- Comments say why, not what. Messages, comments and documentation are in English.
- `just format` formats C# with CSharpier; CI fails on a file that is not formatted, and on any compiler warning.

## Tests

| Test project | What it checks |
|--------------|----------------|
| `Race.Syntax.Tests` | The lexer, layout, parser, tree, formatter and RaceDoc reader, one folder each; `Parsing/SyntaxErrorTests` compares every file of [tests/errors](../tests/errors/) with its expected output |
| `Race.Cli.Tests` | The `race` command, run in the test process with plain output |
| `Race.Examples.Tests` | The 33 golden examples: each parses without errors, gives back its text, is in canonical form, and its expected Rust passes `cargo check` and its doctests |

`just update-errors` rewrites the expected outputs of `tests/errors` from the current compiler, to review with
`git diff`.

## What later phases add

| Phase | Adds |
|-------|------|
| P2 | A semantic package on top of the red tree: modules and names, symbols, types, ownership inference, the RaceDoc checks |
| P3 | The Rust emitter and its source maps, cargo driving, and rustc errors mapped back to `.race` lines |
| P4 | The other commands under `Commands/` (`new`, `build`, `run`, `check`, `test`, `clean`) and the Native AOT binary |
| P5 | The Python runtime through uv, API extraction and the PyO3 glue |
| P6 | A language server on the same packages, so the editor and the command line give the same answers |

Each phase reads the output of the one before through its public API: the semantic analysis reads red trees, the
emitter reads symbols and types, and no phase reaches into the internals of another.
