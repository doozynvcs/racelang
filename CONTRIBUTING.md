# Contributing to RaceLang

English · [Français](CONTRIBUTING.fr.md)

For anyone who wants to change RaceLang: thank you for helping. This guide follows a change from an idea to a release;
the rules of the code are in [AGENTS.md](AGENTS.md), which applies to people and AI agents alike, and the tests in
[tests/README.md](tests/README.md). Everyone follows the [code of conduct](CODE_OF_CONDUCT.md).

## Before writing code

- A bug, an unclear error message, a document, a translation or a feature: open an issue with its form, unless one
  exists. A small fix may go straight to a pull request.
- A change of the language, the command line, a diagnostic or a file format needs a decision record
  ([docs/decisions/](docs/decisions/)): propose it with the form "Language proposal" first, and wait for the label
  `status: needs decision` to be lifted.
- The texts of Race are translated in Crowdin ([docs/translating.md](docs/translating.md)), not in pull requests,
  except the French written with the change that adds an English text. The translated documents change in the pull
  request that changes their English.

## Setting up

Open the repository in its [dev container](.devcontainer/) (VS Code Dev Containers or GitHub Codespaces): every tool
is there at its pinned version. Without it, install the .NET SDK of `global.json`, rustup and uv, then:

```sh
just setup    # .NET tools and packages, the tools of eng/, the git hooks
just ci       # what CI runs: restore, format-check, lint, test
```

## A branch per change

`main` is always green and nobody pushes to it: every change is a pull request from a short branch, named
`<type>/<topic>` with a type of Conventional Commits, such as `feat/as-conversions` or `fix/fmt-utf8`. Keep a branch
to one topic and short-lived: several people and agents work at once, and small pull requests rarely conflict.

- Start from an up-to-date `main` (`git switch main && git pull`, then `git switch -c fix/topic`).
- Commit as often as useful: the git hooks check the format, the lint and the message of each commit. Messages follow
  Conventional Commits with the types and scopes of [eng/commit-message.py](eng/commit-message.py); never skip a hook.
- Before pushing, bring your branch up to date: `git fetch && git rebase origin/main`. A conflict in an expected
  output (`tests/errors/*.txt`, snapshots, `docs/diagnostics.md`) is solved by running `just update-expected` on the
  rebased code, not by hand.
- Update every place a change reaches in the same branch: code, tests, expected outputs, spec, grammar, documents,
  both languages of the resource files and of the translated documents, and `STATUS.md` when a step ends.

## The pull request

- Its title follows Conventional Commits, `feat(syntax): write conversions as value as Type`: it becomes the one commit
  of `main`, since pull requests are merged by squash. CI checks the title.
- Its template asks what changes, why, how to test it, and a checklist; say if an AI assistant helped, and what it did.
- CI runs `just ci` on Windows, Linux and macOS, the coverage, the dependency review and CodeQL. Area labels come from
  the paths it changes.
- A maintainer reviews it (`.github/CODEOWNERS`); every thread is resolved before the merge. The maintainer merges by
  squash, and the branch is deleted.

## Releases

Only maintainers release, from the Actions tab or `just release alpha`: the workflow computes the version, runs CI,
builds and checks the binaries, attests them, tags `main` and publishes the release with its notes
([docs/releasing.md](docs/releasing.md)). Nobody creates a `v*` tag by hand. After a release, `just changelog` rewrites
`CHANGELOG.md` in a pull request of its own.

## Maintainers

[docs/maintaining.md](docs/maintaining.md) lists the settings of the repository, its rulesets, secrets, labels and how
Dependabot updates are handled.
