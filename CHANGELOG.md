# Changelog

What changed in each release of RaceLang, newest first, written by git-cliff from the commit messages.

## 2026.12.0-alpha.1 - 2026-12-02

### Features

- **diagnostics:** give every diagnostic a stable code, and explain it (c9960c8)
- **diagnostics:** name errors by slug, file them under a hex code (3d651b2)
- **syntax:** give every name its value with is, write a if c else b (fd2c723)
- **syntax:** write regular expressions as /pattern/flags literals (c26910c)
- **i18n:** write every text as an ICU template with CLDR rules (76c8d92)
- **examples:** add example 35, a Python anagram check in Race (657f5fe)
- **syntax:** write conversions as value as Type (5de69b6)
- **syntax:** make as the one way a value becomes another type (a1aca9d)

### Fixes

- **cli:** never rewrite a file that is not UTF-8 (605cd75)
- **syntax:** refuse characters that change the text direction (1572a94)
- **syntax:** give one error per place across lexing, layout and parsing (62d0256)
- **cli:** report every exception as a bug with exit code 101 (8b73552)
- **cli:** keep links, permissions and other files when formatting (f1d35f0)

### Refactoring

- **cli:** make the types of the race command internal (df1b0ec)
- **generator:** document the syntax tree and name its slots (0cd096d)
- remove or justify each null-forgiving operator (75edf18)

### Documentation

- add AGENTS.md for the people and agents who change the repo (6db7531)
- record the status of the P1 hardening (a5cb4f0)
- record the status of the safety net (ab28a2e)
- **syntax:** document the whole public API and test its examples (7e050ce)
- record the targeted refactor in the status and the architecture (4551cd0)
- document the race command, its exit codes and the RACE codes (58223af)
- record the status of the diagnostic codes (3ad4dee)
- **decisions:** keep names ASCII for good (202eecd)
- write the contributing guide, the community files and the notices (99051db)
- correct the documents where they disagree with the code (8c7f8b8)
- index the documents by reader and translate three into French (a8e9701)
- propose the interop backends, the toolchain and the next phases (f22cd1c)
- keep Lua, drop JavaScript, park C, C++ and assembly (ade7969)
- close the P1 hardening (bf7811d)

### Tests

- keep each expected output in a file that update-expected rewrites (1142b03)
- **cli:** freeze every output of race and its exit codes (62bb302)
- **diagnostics:** freeze the layout of errors at the edges of a source (0bf4c7b)
- **syntax:** check that no variant of a source breaks read or format (43f47ce)
- **syntax:** trigger the three syntax errors that no test reached (297eb2e)
- give each family of tests a role, a command and its cases (7a288e4)

### Build and CI

- keep every package version in one Directory.Packages.props (177dc2b)
- pin the .NET SDK, Rust and free-threaded CPython 3.15 (c300466)
- check the code style and the recommended analyzers in builds (b03b01a)
- pin the repository tools with uv and check commits in hooks (52f53b4)
- **devcontainer:** develop in a container with every pinned tool (a37b7a2)
- **deps:** let Dependabot update every pinned version (d3bcc56)
- **i18n:** sync the translations with Crowdin (856aa5a)
- harden the workflows and check them with actionlint and zizmor (53a67a6)
- let dotnet-sort run on the .NET 10 runtime (e033d7e)
- keep every pull request mergeable (c3ac6e2)
- **deps:** Bump astral-sh/uv (23fa2c1)

### Other changes

- name the product RaceLang (1ef65ff)
