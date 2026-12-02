# Maintaining the repository

What a maintainer of RaceLang sets up once on GitHub, and does from time to time (decision
[0050](decisions/0050-github-workflow.md)). The settings below live on GitHub, not in a file: each comes with the
[GitHub CLI](https://cli.github.com) command that applies it, to run from a clone with `gh auth login` done.
[CONTRIBUTING.md](../CONTRIBUTING.md) describes the work of every contributor; [releasing.md](releasing.md) the
releases.

## Settings

```sh
# Squash merges only, titled after the pull request; branches deleted once merged; Discussions for questions.
gh repo edit doozynvcs/racelang --enable-squash-merge --enable-merge-commit=false --enable-rebase-merge=false \
  --delete-branch-on-merge --enable-discussions
gh api -X PATCH repos/doozynvcs/racelang -f squash_merge_commit_title=PR_TITLE -f squash_merge_commit_message=PR_BODY

# Private reports of vulnerabilities (SECURITY.md), Dependabot alerts and security updates.
gh api -X PUT repos/doozynvcs/racelang/private-vulnerability-reporting
gh api -X PUT repos/doozynvcs/racelang/vulnerability-alerts
gh api -X PUT repos/doozynvcs/racelang/automated-security-fixes

# Workflows read the repository by default, and may open pull requests (Crowdin without its own token).
gh api -X PUT repos/doozynvcs/racelang/actions/permissions/workflow \
  -f default_workflow_permissions=read -F can_approve_pull_request_reviews=true

# The labels of .github/labels.yml.
gh workflow run labels.yml
```

The image of the link cards has no command: in Settings > General > Social preview, upload
[racelang-social.png](../branding/social/racelang-social.png) (GitHub does not take the SVG).

## Rulesets

Two rulesets, kept as files in [.github/rulesets/](../.github/rulesets/) and applied with the API:

```sh
gh api -X POST repos/doozynvcs/racelang/rulesets --input .github/rulesets/main.json
gh api -X POST repos/doozynvcs/racelang/rulesets --input .github/rulesets/release-tags.json
```

- **main**: no deletion and no force push; a pull request with one approval, its threads resolved, merged by squash into
  a linear history; CI green on Windows, Linux and macOS, and a Conventional Commits title. An administrator may merge
  their own pull request without the approval, but never push to `main` directly. Signed commits are not required yet:
  GitHub refuses to merge a pull request that holds an unsigned commit, even by squash, and the commits of the
  repository are not signed. Once every contributor signs, add `{ "type": "required_signatures" }` to `main.json`.
- **release tags**: `v*` tags are created, moved or deleted only by GitHub Actions (the app 15368), so only the release
  workflow tags a release. If the first release cannot create its tag, check in Settings > Rules that the bypass names
  GitHub Actions.

To change a ruleset, edit its file, then update it: `gh api repos/doozynvcs/racelang/rulesets` lists their ids, and
`gh api -X PUT repos/doozynvcs/racelang/rulesets/ID --input .github/rulesets/main.json` replaces one. A merge queue can
be added to `main.json` later: CI already runs on `merge_group`.

## Secrets and variables

| Name | Kind | For |
|------|------|-----|
| `CROWDIN_PROJECT_ID` | variable | the Crowdin workflow; it does nothing without it ([translating.md](translating.md)) |
| `CROWDIN_PERSONAL_TOKEN` | secret | a personal access token of Crowdin |
| `CROWDIN_GITHUB_TOKEN` | secret | a fine-grained token with write access to the contents and the pull requests of this repository, so that CI runs on the pull requests of Crowdin |

```sh
gh variable set CROWDIN_PROJECT_ID --body 123456
gh secret set CROWDIN_PERSONAL_TOKEN
gh secret set CROWDIN_GITHUB_TOKEN
```

## Dependencies

Dependabot ([dependabot.yml](../.github/dependabot.yml)) opens its pull requests every week, each ecosystem apart:
GitHub Actions, NuGet, the .NET SDK, the Rust toolchain, the tools of `eng/` (uv), the image and the features of the dev
container. In an ecosystem, minor versions and patches come together in one pull request, a major version alone, and a
version waits 7 days after its release. Its titles follow Conventional Commits through the prefix of each ecosystem,
such as `build(deps): bump ...`; CI does not check them, since the title of a group passes 72 characters. A change of a
pinned version reaches CI, the dev container and the documents at once, since they all read the same files (decision
0040).

Groups cover most cases. To merge several pull requests that are not in one group, for example the updates of two
ecosystems, combine them locally with [gh-combine](https://github.com/github/gh-combine), an extension of the GitHub
CLI, rather than one by one; `github/combine-prs`, its workflow form, is not set up, since groups make it rarely useful.
`bobvanderlinden/combine-pull-requests` is not used: its last change is from 2023. Multi-ecosystem groups of Dependabot
are not used either: an update of the .NET SDK and one of the Rust toolchain are reviewed apart.

## Labels

[.github/labels.yml](../.github/labels.yml) lists every label: its workflow applies a change of the file on `main`, and
deletes a label the file does not list. Pull requests get their area labels from the paths they change
([.github/labeler.yml](../.github/labeler.yml)); a maintainer sets the type, phase, priority and status of issues when
triaging them.
