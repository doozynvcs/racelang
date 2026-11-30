# Architecture

How the Race compiler is built at the end of P1, and where each later phase adds to it. The reasons behind each choice
are in the [decision log](decisions/); the plan is in the [roadmap](roadmap.md).

## The pipeline

```text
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
- **Errors in Race terms.** Each diagnostic has a name and a code (`declare-with-is`, `4501`, decision 0042), says
  what is wrong and how to fix it, and recognizes the habits of Python, C#, Rust and JavaScript (decision 0032).
  `tests/errors` freezes the exact output.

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
| `Diagnostics/` | `DiagnosticCatalog`, every diagnostic with its slug, its code from the digits of its category and subcategory, its severity, phase and status (decision 0042), each one explained in `Resources/Explanations.resx`; `Diagnostic` (an entry of the catalog, a message key and its arguments, a span); the messages (`MessageId`, `Messages`); and `DiagnosticFormatter`, the one layout of an error, as styled pieces |
| `Localization/` | `Languages`: the languages Race speaks, how a template is filled, when a count takes the singular |
| `Resources/` | `Messages.resx`, the English text of every message, and `Messages.fr.resx`, its French translation |
| `Lexing/` | `Lexer` (partial by topic: numbers, text, punctuation) and `Layout` |
| `Parsing/` | `Parser`, partial by area of the grammar: declarations, types, statements, expressions, patterns, lists |
| `Tree/` | `SyntaxKind`, `SyntaxFacts`, the red tree (`SyntaxNode`, `SyntaxToken`, lists) and `Green/`, the green tree |
| `Formatting/` | `Formatter`, partial: nodes, tokens and trivia, spacing roles, RaceDoc tag alignment |
| `Documentation/` | `DocComment` and its parts, and the reader that fills them from comment trivia |

`SyntaxTree.Parse(text)` is the entry point: it runs the pipeline and returns the root and the diagnostics in source
order. The public API is one namespace, `Race.Syntax`, as in Roslyn: folders group the code, not the API. The green
tree is internal.

Each node of the tree is declared once in `Syntax.xml`: its fields, their types and the token kinds they accept. The
generator turns each node into a red class with one documented property per field (`VariableStatementSyntax.Binding`)
and the constant of its slot (`BindingSlot`, which the formatter reads), and a green factory that the parser calls;
debug builds assert that every child has the kind the schema gives it.

### Race.Cli

| Path | Content |
|------|---------|
| `RaceApp.cs` | The command tree (System.CommandLine), usage errors and internal errors |
| `ExitCode.cs` | The codes shared by every command: 0 success, 1 a problem found, 2 a wrong command line, 101 a bug ([cli.md](cli.md)) |
| `Commands/<Name>/` | One folder per command, `Fmt/` and `Explain/`: its command line, the code that runs it, and its report |
| `Files/` | Finding the `.race` files that paths name, and showing a path |
| `Output/` | The terminal (Spectre.Console), the theme, and the views shared by commands: diagnostics, help, version |
| `Localization/` | `UiText`, the keys of the texts of the command line, and `Ui`, which writes them in the current language |
| `Resources/` | `Strings.resx` in English and `Strings.fr.resx` in French |

Output goes through `Terminal`: colored and wrapped in a terminal, plain and never wrapped in a pipe, a file or a test.
A diagnostic is printed from `DiagnosticFormatter.Layout`, so the command line shows exactly what `tests/errors`
freezes.

## Languages

Race speaks English and French (decision 0038). The language is the system's, or the one `race --lang en|fr` asks
for: `RaceApp.Run` sets it before anything is parsed or written, so System.CommandLine writes its own errors in it
too, and gives the previous one back at the end.

- Every text is a key of a resource file: `MessageId` in `Race.Syntax` for the messages of the compiler, `UiText` in
  `Race.Cli` for the command line. The English text is in the `.resx` file, each translation in a `.<language>.resx`
  file beside it, compiled into a satellite assembly (`fr/Race.Syntax.resources.dll`) that ships beside the binary.
- A template has named holes, `{head}`, filled by `Languages.Fill`; any other brace is text, so templates quote code
  such as `{x}` freely. Each language orders its words around the holes; `Theme.WriteTemplate` styles what fills them.
- A diagnostic stores its message key and arguments, not its text: `GetMessage(culture)` writes it in any language,
  translating phrases such as "the end of the line" (`MessageArgument.Of`). Codes, options, keywords and code are the
  same in every language.
- Counts take the singular by the rule of each language (`Languages.IsSingular`), with one key per form
  (`SummaryFormattedOne`, `SummaryFormattedOther`); numbers use the formats of the language.
- A language written from right to left aligns text on the right of a terminal (`Theme.WriteParts`); code is always
  written from left to right (`Theme.WriteCode`).

To add a language: add it to `Languages.Supported` and to `SatelliteResourceLanguages` in `Directory.Build.props`,
translate `Messages.resx` and `Strings.resx` into `.<language>.resx` files, then run `just update-expected` and review
the new `.<language>.txt` files of `tests/errors`. The tests read `Languages.Supported`: they check the new language
with no change of their own.

## Conventions

- One type per file, named after it; a large class is split into partial files by topic (`Parser.Expressions.cs`).
- Models are records (`Diagnostic`, `DocComment`, `FormattedFile`); behavior lives in classes that build or read them.
- Nothing in the compiler and the command line that Native AOT cannot compile, such as discovering types or
  generating code at run time: `race` is published with Native AOT (decision 0037), and the AOT analyzers run on
  every build.
- Comments say why, not what. Code, comments and documentation are in English; what a user reads comes from the
  resource files, in every language Race speaks.
- `just format` formats C# with CSharpier; CI fails on a file that is not formatted, and on any compiler warning.

## Tests

| Test project | What it checks |
|--------------|----------------|
| `Race.Syntax.Tests` | The lexer, layout, parser, tree, formatter, RaceDoc reader and message catalog, one folder each; `Parsing/SyntaxErrorTests` compares every file of [tests/errors](../tests/errors/) with its expected output in English and in French |
| `Race.Cli.Tests` | The `race` command, run in the test process with plain output, in English and in French |
| `Race.Examples.Tests` | The 34 golden examples: each parses without errors, gives back its text, is in canonical form, and its expected Rust passes `cargo check` and its doctests |

Every test project runs in English with invariant number formats, whatever the language of the machine
([tests/TestCulture.cs](../tests/TestCulture.cs)); a test that checks another language asks for it. An
expected output lives in a file of the repository ([tests/Expected.cs](../tests/Expected.cs)): `just update-expected`
rewrites each one from the current code, `tests/errors` included, to review with `git diff`.
`eng/next-version.py --test`, run by `just test`, checks how the next version is computed (decision 0037).

## What later phases add

| Phase | Adds |
|-------|------|
| P2 | A semantic package on top of the red tree: modules and names, symbols, types, ownership inference, the RaceDoc checks |
| P3 | The Rust emitter and its source maps, cargo driving, and rustc errors mapped back to `.race` lines |
| P4 | The other commands under `Commands/` (`new`, `build`, `run`, `check`, `test`, `clean`) |
| P5 | The Python runtime through uv, API extraction and the PyO3 glue |
| P6 | A language server on the same packages, so the editor and the command line give the same answers |

Each phase reads the output of the one before through its public API: the semantic analysis reads red trees, the
emitter reads symbols and types, and no phase reaches into the internals of another.
