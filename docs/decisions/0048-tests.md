# 0048. Tests: one role and one command per family

Date: 2026-11-30. Status: accepted (P1).

**Context.** Tests grew with each step of P1: unit tests, broken files, snapshots of the command line, properties.
Nothing said which family checks what, how to accept a changed output, or what to do without cargo; the documentation
could show code the language no longer reads, and the published binary was checked by a few lines of the release
workflow that searched for a French sentence.

**Decision.** [tests/README.md](../../tests/README.md) lists each family with its role and its `just` command. Expected
outputs are files of the repository, compared by `tests/Expected.cs` and rewritten by `just update-expected`, then
reviewed with `git diff`; besides `tests/errors`, `tests/syntax` holds sources with their tokens and tree and
`tests/format` messy sources with their canonical form, so that adding a case is adding a file. The properties also
check that formatting changes only spaces, line breaks, trailing commas and the order of modifiers. A test reads every
`race` block of the documentation; a sketch or wrong code goes in a `text` block. `eng/smoke.py` checks the published
binary on every platform of a release, with the texts of the resource files. Coverage comes from
Microsoft.Testing.Extensions.CodeCoverage, the extension of Microsoft.Testing.Platform, and CI shows it per project.
The golden examples, which need cargo, are skipped with a reason where it is missing.

**Rejected.** Verify for snapshots: it does what `Expected.cs` does, with a dependency and a diff tool; one mechanism
is enough. CsCheck or FsCheck for properties: variations of the examples and broken files from a fixed seed find the
same failures and give the same run every time. Fuzzing (SharpFuzz) and BenchmarkDotNet, before the alpha: the
properties cover what fuzzing would first find, and nothing is slow yet (decided with the plan of the P1 hardening).
A percentage of coverage to reach: the report points at the paths no test reaches, which are what matter.
