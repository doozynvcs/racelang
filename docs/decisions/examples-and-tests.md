# Examples and tests

A golden example is a folder `examples/NN-name/` with a `main.race`, the Rust crate that the compiler must generate
for it in `expected/`, and its data files. Until the emitter exists, the expected crates are written by hand. A cargo
workspace groups them and the tests compile them, since a golden that is never compiled can be wrong, and a wrong
golden is worse than none.

Expected outputs are files of the repository, such as the broken files of `tests/errors` and the exact errors they
give. `just update-expected` rewrites them and `git diff` reviews the change, so adding a case is adding a file.
[tests/README.md](../../tests/README.md) gives each family of tests.

**Rejected.** A snapshot library such as Verify: it does what one small comparison does, with a dependency and a diff
tool. A library of property tests such as CsCheck: variations from a fixed seed find the same failures, and give the
same run every time. A percentage of coverage to reach: the report points at the paths that no test reaches, which
are what matter.

Replaces: 0016, 0048.
