# 0050. Trunk-based work on GitHub, hardened workflows, attested releases

Date: 2026-12-01. Status: accepted (P1). Amends [0037](0037-calver-and-releases.md) (the contents and the notes of a
release).

**Context.** CI ran twice on each pull request, with actions pinned by tag, no cache, no timeout and no lint of its own
workflows. The release workflow had never run: it archived a satellite folder the binary does not need, left the symbols
of Linux and macOS in the archives, wrote its notes from `git log`, put its inputs into shell commands, and shipped no
notice of the libraries compiled into `race`. The repository had no contributing guide, no templates, no labels and no
protection of `main` written down.

**Decision.** Work is trunk-based: short branches `<type>/<topic>`, pull requests merged by squash, their Conventional
Commits title checked by `eng/commit-message.py`, `main` protected by a ruleset kept in `.github/rulesets/` (pull
request, one approval, green CI, linear history), `v*` tags created by the release workflow only
([CONTRIBUTING.md](../../CONTRIBUTING.md), [maintaining.md](../maintaining.md)). CI runs on pushes to `main`, pull
requests and the merge queue, cancels an outdated run of a pull request, caches NuGet packages, compiled crates and uv,
gives each job its least permissions and a timeout, and pins every action to the commit of a release, which Dependabot
updates. `just lint` checks the workflows with actionlint and zizmor. Pull requests also get a dependency review, CodeQL
analyzes C# (built, for the generated tree), Python and the workflows, and the dev container is built when its files
change. Dependabot groups minor versions and patches by ecosystem and waits 7 days after a release. Labels live in
`.github/labels.yml`, area labels come from paths, and issues start from six forms. A release checks each binary alone
with `eng/smoke.py`, archives it with its licenses and `THIRD-PARTY-NOTICES.md`, writes its notes with git-cliff, and
attests the provenance of each archive.

**Rejected.** `osx-x64` binaries: Apple sells no Intel Mac anymore, and the README now promises Apple silicon only.
Signing the binaries now: it needs a certificate of each platform; the attestations prove where an archive was built.
Requiring signed commits now: GitHub refuses a pull request that holds an unsigned commit, even when it squashes it, and
the commits are not signed yet. The `fr/` folder in the archives: Native AOT compiles the satellite assemblies into the
binary, and each release checks the binary alone. `amannn/action-semantic-pull-request`: the script the hooks already
run checks the title with the same types and scopes. `github/combine-prs` as a workflow: Dependabot groups make it
rarely useful; `gh-combine` does it locally when needed. NuGet lock files for `setup-dotnet` caching: decision 0040
rejected them.
