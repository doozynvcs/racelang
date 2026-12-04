# Contributing to RaceLang

Thank you for helping. RaceLang has one maintainer, Killian Pierron, who works with an AI coding assistant. Everyone
follows the [code of conduct](CODE_OF_CONDUCT.md).

## Before writing code

Open an issue for a bug, a question or an idea, unless one exists; a small fix may go straight to a pull request. A
change of the language starts as an issue too: the [specification](docs/spec/race-v0.md) is frozen until five outside
users have given feedback.

## A change

1. Set up as [AGENTS.md](AGENTS.md#commands) says: `just setup` installs the tools and the git hooks.
2. Work on a branch named `<type>/<topic>`, such as `fix/fmt-utf8`, in a fork if you cannot push to this repository.
3. Write commit messages in Conventional Commits, with the types and scopes of
   [eng/commit-message.py](eng/commit-message.py). The hooks check each commit; never skip one.
4. Open a pull request. Say what changes, why, how you tested it, and whether an AI assistant helped.
5. CI must pass. Then the maintainer reviews the pull request and merges it.

The rules of the code, for people and AI agents alike, are in [AGENTS.md](AGENTS.md), and the tests in
[tests/README.md](tests/README.md). Versions and the release workflow are in [docs/releasing.md](docs/releasing.md).
