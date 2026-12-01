# Releasing RaceLang

For maintainers who publish a release, and for users who check what they downloaded: how versions are numbered and
how a release is published (decision 0037). Releases are listed on the
[Releases page](https://github.com/doozynvcs/racelang/releases).

## Versions

Race uses CalVer: `YEAR.MONTH.PATCH`, then `-STAGE.NUMBER` before a stable release.

| Stage | Meaning | Example |
|-------|---------|---------|
| `alpha` | For testers: anything can change | `2026.11.0-alpha.1` |
| `beta` | Features complete for the milestone; fixes and polish | `2026.11.0-beta.1` |
| `rc` | A release candidate: only blocking fixes before the stable release | `2026.11.0-rc.1` |
| stable | The release itself | `2026.11.0` |

- A month starts at patch 0. Each release of a stage takes the next number of that stage: `alpha.1`, `alpha.2`...
- Once `YEAR.MONTH.PATCH` is released stable, the next release of the same month is `PATCH + 1`.
- A stage never goes back: after `2026.11.0-beta.1`, an alpha of `2026.11.0` is refused.
- A local build is a dev build of its month: `2026.11.0-dev`. `race --version` shows the version, the configuration
  and the commit: `race 2026.11.0-dev (debug, 1a2b3c4)`.

`just next-version <stage>` prints the version a release of that stage would get, from the tags of the repository.

The product name, the company, the copyright, the license and the version properties are set in one place,
[Directory.Build.props](../Directory.Build.props), for every assembly and package.

## Publishing a release

1. Make sure `main` holds what the release should contain and that CI passes on it.
2. On GitHub, open Actions > Release > Run workflow, choose the stage and run it. From a terminal with the
   [GitHub CLI](https://cli.github.com): `just release alpha` (or `beta`, `rc`, `stable`).
3. The workflow ([release.yml](../.github/workflows/release.yml)):
   1. computes the next version from the tags (`eng/next-version.py`), after its self-test;
   2. runs every check of CI on Windows, Linux and macOS;
   3. builds `race` with Native AOT for `win-x64`, `win-arm64`, `linux-x64`, `linux-arm64` and `osx-arm64`, and checks
      each binary alone, as it ships, with `eng/smoke.py`: it starts, speaks English and French, formats, explains and
      gives its exit codes;
   4. attests where each archive was built (`actions/attest-build-provenance`), then tags the commit `vVERSION` and
      publishes the release, marked as a pre-release before stable, with the archives, their `SHA256SUMS`, and notes
      that git-cliff writes from the commit messages since the last release, grouped as in `CHANGELOG.md`.

Nothing is changed in the repository: the version lives in the tag only, and only this workflow creates `v*` tags
(the ruleset of [maintaining.md](maintaining.md)). Only one release runs at a time. `CHANGELOG.md` is rewritten from
the same commits by `just changelog`, in a pull request of its own after a release.

When to release: an `alpha` when `main` holds a change users can try, a `beta` when a phase of the roadmap is complete
and its features no longer change, an `rc` when nothing is left but fixes, then `stable`. A `stable` release before
1.0 does not exist yet: P1 to P6 publish pre-releases.

macOS on Intel (`osx-x64`) is not built: Apple stopped selling Intel Macs, and its last macOS supports them for a few
more years. Binaries are not signed yet: Windows SmartScreen and macOS Gatekeeper warn on first run until the release
signs them, which needs a certificate of each platform. The toolchains a later phase embeds (Rust, CPython, section 15
of the roadmap) will be downloaded and checked on first use rather than packed in the archives.

## What a release contains

One archive per platform, `race-VERSION-PLATFORM.zip` on Windows and `.tar.gz` elsewhere, with:

- `race` (or `race.exe`), one native binary that needs no .NET installed: Native AOT compiles the French texts into
  it, and the release checks it alone;
- `LICENSE-MIT`, `LICENSE-APACHE`, `README.md`, and `THIRD-PARTY-NOTICES.md`, the licenses of the .NET runtime and of
  the libraries compiled into `race`.

On Linux, `race` uses the system's ICU library for languages and number formats (`libicu`, installed on most
distributions; decision 0045 explains why it is not shipped with the binary). Check a download before using it:

```sh
sha256sum --check --ignore-missing SHA256SUMS
gh attestation verify race-VERSION-linux-x64.tar.gz --repo doozynvcs/racelang
```

The second command checks with GitHub that the archive was built by the release workflow of this repository.

## Building a release binary locally

```sh
just publish linux-x64      # or win-x64, osx-arm64...: into artifacts/<platform>/
```

Native AOT cannot build for another operating system: each system needs its own linker (Visual Studio's C++ tools on
Windows, `clang` on Linux, Xcode's command line tools on macOS). This is why the release workflow builds each
platform on a machine of that platform.
