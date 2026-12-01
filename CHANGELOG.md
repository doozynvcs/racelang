# Changelog

What changed in each release of RaceLang, newest first, written by git-cliff from the commit messages.

## Unreleased

### Features

- **diagnostics:** give every diagnostic a stable code, and explain it (efa6fa2)
- **diagnostics:** name errors by slug, file them under a hex code (61d6e31)
- **syntax:** give every name its value with is, write a if c else b (283af6a)
- **syntax:** write regular expressions as /pattern/flags literals (a427f1c)
- **i18n:** write every text as an ICU template with CLDR rules (87583dd)
- **examples:** add example 35, a Python anagram check in Race (a156c0a)
- **syntax:** write conversions as value as Type (5405bb5)
- **syntax:** make as the one way a value becomes another type (1372cd3)

### Fixes

- **cli:** never rewrite a file that is not UTF-8 (f62dec4)
- **syntax:** refuse characters that change the text direction (c94e776)
- **syntax:** give one error per place across lexing, layout and parsing (42b3a43)
- **cli:** report every exception as a bug with exit code 101 (4cb6116)

### Refactoring

- **cli:** make the types of the race command internal (677f9de)
- **generator:** document the syntax tree and name its slots (8c439ff)
- remove or justify each null-forgiving operator (31ee9c4)

### Documentation

- add AGENTS.md for the people and agents who change the repo (6e82a90)
- record the status of the P1 hardening (a7a1a1d)
- record the status of the safety net (71cb852)
- **syntax:** document the whole public API and test its examples (ef946a7)
- record the targeted refactor in the status and the architecture (6e2caa9)
- document the race command, its exit codes and the RACE codes (ed3108f)
- record the status of the diagnostic codes (b3b6614)
- **decisions:** keep names ASCII for good (57a7d3b)

### Tests

- keep each expected output in a file that update-expected rewrites (b92097b)
- **cli:** freeze every output of race and its exit codes (f03f82a)
- **diagnostics:** freeze the layout of errors at the edges of a source (da9ba65)
- **syntax:** check that no variant of a source breaks read or format (5239cdd)
- **syntax:** trigger the three syntax errors that no test reached (d55acef)
- give each family of tests a role, a command and its cases (25818c8)

### Build and CI

- keep every package version in one Directory.Packages.props (737369a)
- pin the .NET SDK, Rust and free-threaded CPython 3.15 (a04c1e4)
- check the code style and the recommended analyzers in builds (dba8f58)
- pin the repository tools with uv and check commits in hooks (4726986)
- **devcontainer:** develop in a container with every pinned tool (3666d22)
- **deps:** let Dependabot update every pinned version (be2986c)
- **i18n:** sync the translations with Crowdin (a929166)

### Other changes

- name the product RaceLang (fe3ff77)
