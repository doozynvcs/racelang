# Releasing RaceLang

How versions are numbered and how a release is published (decision 0037). Releases are listed on the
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
   3. builds `race` with Native AOT for `win-x64`, `win-arm64`, `linux-x64`, `linux-arm64` and `osx-arm64`, and runs
      each binary on the examples, in English and in French;
   4. tags the commit `vVERSION` and publishes the release, marked as a pre-release before stable, with the commits
      since the last release, a link to the full comparison, the archives and their `SHA256SUMS`.

Nothing is changed in the repository: the version lives in the tag only. Only one release runs at a time.

## What a release contains

One archive per platform, `race-VERSION-PLATFORM.zip` on Windows and `.tar.gz` elsewhere, with:

- `race` (or `race.exe`), a native binary that needs no .NET installed;
- `fr/`, the French texts of Race and of its libraries, which must stay beside the binary;
- `LICENSE-MIT`, `LICENSE-APACHE` and `README.md`.

On Linux, `race` uses the system's ICU library for languages and number formats (`libicu`, installed on most
distributions; decision 0045 explains why it is not shipped with the binary). Check a download before using it:

```sh
sha256sum --check --ignore-missing SHA256SUMS
```

## Building a release binary locally

```sh
just publish linux-x64      # or win-x64, osx-arm64...: into artifacts/<platform>/
```

Native AOT cannot build for another operating system: each system needs its own linker (Visual Studio's C++ tools on
Windows, `clang` on Linux, Xcode's command line tools on macOS). This is why the release workflow builds each
platform on a machine of that platform.
