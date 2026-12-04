# Versions and releases

Versions are `0.1.0-alpha.N` until 1.0. A date no longer numbers a version: it says how old a build is, not whether
code still compiles; its stages started again each month; and `race-std`, a Rust crate, is versioned the way cargo
reads versions, where a year would be a breaking change. The alpha release of December 2026 was deleted, with its tag.

Only the release workflow creates a `v*` tag: it runs the checks of CI, builds `race` with Native AOT for each
platform, and checks each binary alone. A tag pushed by hand is easy to get wrong, and the version would then live in
two places. Work is trunk-based: short branches, merged into `main` by squash under a Conventional Commits title
([CONTRIBUTING.md](../../CONTRIBUTING.md)).

**Rejected.** Binaries for Intel Macs: Apple sells none anymore. Signed binaries, for now: they need a certificate on
each platform. Signed commits required, for now: GitHub refuses a pull request that holds an unsigned commit, even when
it squashes it.

Replaces: 0037, 0050.
