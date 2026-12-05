# Versions and releases

Versions are `0.1.0-alpha.N`, set once in `Directory.Build.props`. A date no longer numbers them, as the outside audit
advised: a date says how old a build is, not whether code still compiles, and cargo would read a year in the version of
`race-std` as a breaking change. The alpha release of December 2026 was deleted, with its tag.

No tag and no release is made yet. The release workflow, started by hand on `main`, runs the checks of CI, builds
`cartable` with Native AOT for each platform, checks each binary alone, and keeps the archives with its run. Nobody may
create a `v*` tag by hand: it is easy to get wrong, and the version would then live in two places. The release workflow
will create it, the day it publishes. Work is trunk-based: short branches, merged into `main` by squash or rebase into a
linear history ([releasing.md](../releasing.md)).

**Rejected.** Binaries for Intel Macs: Apple sells none anymore. Signed binaries, for now: they need a certificate on
each platform. Signed commits required, for now: GitHub refuses a pull request that holds an unsigned commit, even when
it squashes it.

Replaces: 0037, 0050.
