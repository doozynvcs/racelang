# Releasing RaceLang

For the maintainer: how versions are numbered, what the release workflow does today, and how the rules of `main` and
of the release tags are applied on GitHub.

## Versions

The version is `0.1.0-alpha.N`, set once in [Directory.Build.props](../Directory.Build.props): N counts the releases,
and the commit that prepares a release raises it. `cartable --version` adds the configuration and the commit of the
build: `cartable 0.1.0-alpha.1 (release, 1a2b3c4)`.
[CHANGELOG.md](../CHANGELOG.md) is written by hand, in the commit that prepares the release.

## The release workflow

Nothing is published yet: the workflow creates no tag and no GitHub release, until the maintainer decides to publish
one. It builds and checks what a release would ship, and keeps it with the run.

1. On GitHub, open Actions > Release > Run workflow, with `main` selected. On another branch, every job is skipped.
2. [release.yml](../.github/workflows/release.yml) runs the jobs of [ci.yml](../.github/workflows/ci.yml), then builds
   `cartable` with Native AOT for `win-x64`, `win-arm64`, `linux-x64`, `linux-arm64` and `osx-arm64`, each on a machine
   of its platform.
3. It checks each binary alone, as it ships: [eng/smoke.py](../eng/smoke.py) runs it in English and French, formats,
   explains and checks its exit codes, then `cartable fmt --check examples` reads every example.
4. It uploads one archive per platform as an artifact of the run: `race-PLATFORM.zip` on Windows, `.tar.gz` elsewhere.
   Each holds `cartable` (or `cartable.exe`), `LICENSE-MIT`, `LICENSE-APACHE`, `README.md`, and
   `THIRD-PARTY-NOTICES.md`, the licenses of the .NET runtime and of the libraries compiled into `cartable`.

The binary needs no .NET installed: Native AOT compiles the French texts into it. On Linux, it needs glibc 2.35 or
later, the version of the Ubuntu 22.04 it is built on, and the system's ICU library (`libicu`) for languages and number
formats. GitHub retires its Ubuntu 22.04 runners on 2027-04-17: after that, an `ubuntu:22.04` container on a newer
runner keeps glibc 2.35, or Ubuntu 24.04 raises the floor to 2.39. The binary is not signed: Windows SmartScreen and
macOS Gatekeeper warn on first run.

CI also builds the Native AOT binary of Linux and runs `eng/smoke.py` on it, for every pull request.

## Building a release binary locally

```sh
just publish linux-x64                   # or win-x64, osx-arm64...: into artifacts/<platform>/
just smoke artifacts/linux-x64/cartable  # the checks of eng/smoke.py
```

Native AOT cannot build for another operating system: each needs its own linker (Visual Studio's C++ tools on Windows,
`clang` on Linux, Xcode's command line tools on macOS).

## Rulesets

The rules of `main` and of the release tags are kept as files in [.github/rulesets/](../.github/rulesets/). To apply
one, open Settings > Rules > Rulesets on GitHub, choose New ruleset > Import a ruleset, and pick the file. To change
one, edit its file, then delete the ruleset on GitHub and import the file again.

- [main.json](../.github/rulesets/main.json): changes reach `main` only through a pull request, merged by squash or by
  rebase into a linear history, once the checks `just ci (windows-latest)` and `just ci (ubuntu-latest)` pass and every
  review thread is resolved. No approval is required, nobody bypasses these rules, and `main` cannot be deleted or
  force-pushed.
- [release-tags.json](../.github/rulesets/release-tags.json): nobody creates, moves or deletes a `v*` tag, since no
  release is made yet. GitHub does not let its Actions app bypass a ruleset of a personal repository: the day the
  workflow publishes, it will need its own way in, such as a deploy key named in this ruleset.

A required check is named after its job: when a job of `ci.yml` is renamed, update `main.json` and the ruleset on
GitHub in the same change.

## Settings

Files of the repository rely on settings that only GitHub holds: private vulnerability reporting on, where
[SECURITY.md](../SECURITY.md) and [config.yml](../.github/ISSUE_TEMPLATE/config.yml) send reporters; merging by squash
and by rebase allowed, since a ruleset only restricts what the repository allows; Dependabot alerts and security updates
on; the wiki and the projects off; and the social preview image named in [branding/README.md](../branding/README.md).
