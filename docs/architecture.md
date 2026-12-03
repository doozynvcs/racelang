# Architecture

For contributors to the compiler: how it is built at the end of P1, and where each later phase adds to it. The
reasons behind each choice are in the [decision log](decisions/); the plan is in the [roadmap](roadmap.md).

## The pipeline

```text
.race file
  │  Reading         strict UTF-8, by the command (race fmt); a file that is not UTF-8 is an error (file-not-utf8)
  ▼
source text
  │  Lexer           tokens with their trivia (spaces, comments, line breaks); lexical errors
  ▼
tokens
  │  Layout          adds NEWLINE, INDENT and DEDENT (spec 3.3, 3.4), the blocks of lambdas included; indentation errors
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
| [packages/race-std](../packages/race-std/) | A Rust crate, not used by the compiler: the Rust side of the Race library, on which a generated crate with errors depends (decision 0067, [spec 17](spec/race-v0.md#17-lowering-to-rust), rule 41) |
| [apps/Race.Cli](../apps/Race.Cli/) | The `race` command (decision 0035) |
| [tests/](../tests/) | One test project per .NET project, and the golden examples |

### Race.Syntax

| Folder | Content |
|--------|---------|
| `Text/` | `TextSpan`, and `DisplayWidth`, the columns a text takes on screen |
| `Diagnostics/` | `DiagnosticCatalog`, every diagnostic with its slug, its code from the digits of its category and subcategory, its severity, phase and status (decision 0042), each one explained in `Resources/Explanations.resx`; `Diagnostic` (an entry of the catalog, a message key and its arguments, a span); the messages (`MessageId`, `Messages`); and `DiagnosticFormatter`, the one layout of an error, as styled pieces |
| `Localization/` | `Languages`: the languages Race speaks and how a template is written in each (ICU MessageFormat, CLDR) |
| `Resources/` | `Messages.resx`, the English text of every message, and `Explanations.resx`, the explanation of every diagnostic, each with its French translation beside it (`.fr.resx`) |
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
debug builds assert that every child has the kind the schema gives it. Syntax v1 added the nodes `InitDeclaration`,
`ExtendDeclaration`, `ExtendsClause`, `AccessorBlock`, `AccessorDeclaration`, `JumpExpression`, `FieldPattern` and
`TypedPattern`, and a block body for `LambdaExpression`.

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

Race speaks English and French (decisions 0038, 0045). The language is `race --lang`, else `RACE_LANG`, else the
system's: `RaceApp.Run` sets it before anything is parsed or written, so System.CommandLine writes its own errors in it
too, and gives the previous one back at the end.

- Every text is a key of a resource file: `MessageId` in `Race.Syntax` for the messages of the compiler, `UiText` in
  `Race.Cli` for the command line. The English text is in the `.resx` file, each translation in a `.<language>.resx`
  file beside it, compiled into a satellite assembly; Native AOT compiles every satellite into the binary.
- Each text is an ICU MessageFormat template, written by `Languages.Format` with the MessageFormat package: named
  holes, and plurals, ordinals and choices by the CLDR rules of the language. A line is one template, never pieces
  joined in code; `Languages.FormatParts` gives the pieces of the result so that `Theme.Template` styles each value.
- A diagnostic stores its message key and arguments, not its text: `GetMessage(culture)` writes it in any language,
  translating phrases such as "the end of the line" (`MessageArgument.Of`) with their gender (`{name}_gender`). Codes,
  slugs, options, keywords and code are the same in every language.
- A language written from right to left isolates each value with FSI and PDI, aligns text on the right of a terminal
  (`Theme.WriteParts`) and writes code from left to right (`Theme.WriteCode`).
- Widths on screen come from `DisplayWidth`: the marks under a diagnostic and the columns of the command line.

[translating.md](translating.md) explains the format and how to add a language; the tests read `Languages.Supported`,
so they check a new language with no change of their own, and run the pseudo-languages `en-XA` and `ar-XB`.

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
| `Race.Syntax.Tests` | The lexer, layout, parser, tree, formatter, RaceDoc reader, diagnostics and languages, one folder each; the file cases of [tests/errors](../tests/errors/), `tests/syntax` and `tests/format`; properties of every source; the `race` blocks of the documentation |
| `Race.Cli.Tests` | The `race` command, run in the test process with plain output, in English, French and two pseudo-languages |
| `Race.Examples.Tests` | The 35 golden examples: each parses without errors, gives back its text, is in canonical form, and its expected Rust passes `cargo check` and its doctests, with the places of the source in its traces. It also runs the tests of `race-std`, a member of the cargo workspace of the examples |

[tests/README.md](../tests/README.md) gives the role and the command of each family, how to accept a changed expected
output, and the tools some tests need. Every test project runs in English with invariant number formats, whatever the
language of the machine ([tests/TestCulture.cs](../tests/TestCulture.cs)). `eng/smoke.py` checks the published binary,
and each script of `eng/` has a self-test, run by `just test`.

## What later phases add

The pipeline grows by one stage per phase, each in a project of its own. The names of the projects are proposals,
settled when their phase starts; [design/interop.md](design/interop.md) and [design/toolchain.md](design/toolchain.md)
describe the interop backends, the foreign files and the toolchain.

| Phase | Stage | Project | Adds |
|-------|-------|---------|------|
| P2 | Analysis | `Race.Semantics` | Modules and names, symbols, types, ownership inference, the RaceDoc checks, on top of the red tree |
| P3 | Generation | `Race.Emit.Rust` | The Rust emitter and its source maps, which lead rustc errors back to `.race` lines |
| P3, P4 | Toolchain | `Race.Toolchain` | Downloading, checking and running the pinned cargo, rustc, linker and uv, never from the `PATH` (decision 0053); it knows nothing of Race |
| P4 | Commands | `Race.Cli` | The other commands under `Commands/`: `new`, `build`, `run`, `check`, `test`, `clean` |
| P5 | Interop, foreign files | `Race.Interop.Python` | The Python runtime through uv, API extraction, the PyO3 glue, the Python files of a project |
| P6 | Editor | `Race.LanguageServer` | A language server on the same packages, so the editor and the command line give the same answers |
| P8 | Interop | `Race.Interop.Rust` | `use rust`: crates, and their API from the JSON of rustdoc |
| P12 | Packaging | `Race.Cli` | Cross-compilation, the embedded Python runtime, installers, the offline bundle of the toolchain |
| P13 | Interop | `Race.Interop.Lua` | `use lua` on mlua, with Luau and its sandbox for mods (decision 0052) |

Dependencies go one way, from the command line down to `Race.Syntax`: the semantic analysis reads red trees, the
emitter reads symbols and types, and no phase reaches into the internals of another. Diagnostics and languages stay in
`Race.Syntax`, which every later project depends on; they move to a project of their own the day one must report
diagnostics without a syntax tree.
