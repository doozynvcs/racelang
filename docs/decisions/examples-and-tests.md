# Examples and tests

A golden example is a folder `examples/NN-name/` with a `main.race`, its data files, and in `expected/` a Rust crate
written by hand: the reference for the rules that turn Race into Rust, which a crate emitted by the compiler replaces
only after a person has reviewed the difference. A cargo workspace groups the crates, and the tests build and run each
program and compare what it prints with `expected/stdout.txt`: a golden that is never compiled can be wrong, and a wrong
golden is worse than none. The three that call Python run only when `CARTABLE_PYTHON_EXAMPLES` is `1`.

Expected outputs are files of the repository, such as the broken files of `tests/errors` and the exact errors they give.
`just update-expected` rewrites them and `git diff` reviews the change, so adding a case is adding a file.
[tests/README.md](../../tests/README.md) gives each family of tests.

**Rejected.** A snapshot library such as Verify: it does what one small comparison does, with a dependency and a diff
tool. A library of property tests such as CsCheck: variations from a fixed seed find the same failures, and give the
same run every time. A percentage of coverage to reach: the report points at the paths that no test reaches, which are
what matter.

Replaces: 0016, 0048.
