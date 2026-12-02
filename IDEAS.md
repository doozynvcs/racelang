# Ideas parking lot

Ideas outside the current phase wait here, with the phase where they would fit (roadmap rule 2). Read only at the end
of a phase.

| Idea | Phase |
|------|-------|
| A maximum line width enforced by `race fmt`, with rules for wrapping long conditions and calls (moved from P1: `race fmt` keeps the author's line breaks) | after the alpha |
| Raw strings for Windows paths and regexes (moved from P1: paths work with `/` or `\\` until regexes arrive) | P8 |
| Custom error messages (a `message` property used when printing an error) | P2 |
| `SyntaxNode.Span` walks the tokens of its node at each call: cache it if the analysis of P2 measures it slow | P2 |
| `race fmt --check=maybe` reads `maybe` as a path that does not exist: say that `--check` takes no value | P4 |
| Optional chaining `user?.address?.city` | P2 |
| Chained comparisons `0 <= x < 10` | P2 |
| Automatic conversion between error enums (Rust `From`) | P2 |
| Struct patterns `Point(x, 0.0)`, and `is not` with bindings | P2 |
| Character indexing for text (`content.char_at(i)`) | P2 |
| `partial` types split across files | P2 |
| Properties in interfaces (`fn` signatures only today) | P2 |
| Test syntax for `race test`, beside RaceDoc examples | P4 |
| A warning for `x is not y` at the start of a statement, which declares `x` as `not y` but reads like a test | P2 |
| The `.race/` build folder sits next to `.race` source files and may confuse globs: consider another name | P4 |
| Catching specific Python exceptions (`err PyError.KeyError(...)`) | P5 |
| Insertion-ordered `Map` (indexmap) as an option | P8 |
| JSON, regex, random numbers and HTTP: standard library or recommended crates | P8 |
| Channels (`Channel<T>`, `std.sync`) and long-lived tasks with `spawn` | P9 |
| Operator overloading for vector math (`a + b` on `Vec3`) | P10 |
| SIMD pipeline stages (`xs \|> simd_map(f)`) on top of P10's SIMD types | P10 |
| Breakpoints and variables in `.race` files: a debug adapter that maps them onto the generated Rust through the source maps (asked by an outside review) | P6 |
| A default language for the output read by AI tools (MCP server, JSON diagnostics), separate from the user's | P7 |
| `@alias` tag for search aliases in the docs (rustdoc `#[doc(alias)]`) | P11 |
| Calling code in C, C++ and assembly from a project, as `use python` and `use rust` do: `use c`, `use cpp`, `use asm`, built by the `cc` crate, typed from headers with bindgen or cxx, unsafe in Rust (decision 0052, [design/interop.md](docs/design/interop.md#c-c-and-assembly-idea)) | after P10 (layer 3) |
| Pipelines distributed over several machines, as NeuraLang planned | after the stable release |
| List comprehensions `[x * 2 for x in xs if x > 0]`, if the alpha's testers ask for them | after the alpha |
| More languages for the messages, from what users ask; a right-to-left one would check the right alignment for real | after the alpha |
