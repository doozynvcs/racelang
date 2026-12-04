# 0037. CalVer versions, released from one workflow

Date: 2026-11-29. Status: accepted (P1). Amended by [0050](0050-github-workflow.md): a release checks each binary
alone, ships its notices, writes its notes with git-cliff and attests its archives; by
[0070](0070-author-and-name.md): the author is Killian Pierron.

**Context.** Race needed one place for its identity and versions, and a way to publish a release that cannot go
wrong by hand: compute the version, build every platform, tag the commit, write what changed. The roadmap named its
milestones v0.1 to v1.0, but releases will come more often than milestones.

**Decision.** Versions are CalVer: `YEAR.MONTH.PATCH`, then `-alpha.N`, `-beta.N` or `-rc.N` before a stable release
(`2026.11.0-alpha.2`). A month starts at patch 0, a stable release moves the next one of the month to the next patch,
and a stage never goes back. `Directory.Build.props` sets the product, the company (Permasoft Co. LLC), the copyright,
the license and every version property once; a local build is a dev build of its month (`2026.11.0-dev`), and
`race --version` adds the configuration and the commit. A release starts from Actions > Release > Run workflow, or
`just release <stage>`: `eng/next-version.py` computes the version from the tags, the checks of CI run, race is built
with Native AOT for each platform, and the commit is tagged and published with the changes since the last release
and the SHA-256 of every archive. The milestones become Alpha, Preview, Services, Ecosystem and Stable.

**Rejected.** A version computed from the date at build time: two builds of one commit would differ, so the release
workflow computes the version once and gives it to every build. SemVer from the roadmap's numbers: the author chose
CalVer. Tags pushed by hand: easy to get wrong, and the version would live in two places. Self-contained single-file
binaries instead of Native AOT: a slower start and a larger download for no gain.
