#!/usr/bin/env -S just --justfile
# The commands of the repository: `just --list` shows them, `just ci` runs what CI runs. Needs just 1.56.0 or later
# (`[windows]` on a setting); eng/pyproject.toml pins the version that CI and the dev container run.

[windows]
set shell := ["powershell.exe", "-NoLogo", "-Command"]

alias ff := format-full
alias r := restore

# A tool of eng/pyproject.toml, at its version of eng/uv.lock (decision 0040), installed on first use.
tool := "uv run --project eng --locked --quiet"

[group("setup")]
[doc("Prepare a clone: .NET tools and packages, the pinned tools of eng/, and the git hooks of .githooks/.")]
setup: restore
    uv sync --project eng --locked
    git config core.hooksPath .githooks

[group("setup")]
[doc("Restore the .NET tools and the packages of the projects.")]
restore:
    dotnet tool restore
    dotnet restore

[group("checks")]
[doc("Run what CI runs: restore, check formatting, lint, then test (in order).")]
ci: restore format-check lint test

[group("checks")]
[doc("Check the formatting of C#, of the expected Rust and of the scripts of eng/ (fails if a file needs formatting).")]
format-check:
    dotnet csharpier check .
    cargo fmt --all --check --manifest-path examples/Cargo.toml
    {{ tool }} ruff format --check eng

[group("checks")]
[doc("Lint the scripts of eng/ (ruff, mypy), the spelling of every file (typos) and the Markdown documents (rumdl).")]
lint:
    {{ tool }} ruff check eng
    {{ tool }} mypy --config-file eng/pyproject.toml eng/next-version.py eng/commit-message.py
    {{ tool }} typos
    {{ tool }} rumdl check .

[group("checks")]
[doc("Run every test: the self-tests of eng/, then .NET, the golden examples included (they need cargo).")]
test:
    uv run --quiet eng/next-version.py --test
    uv run --quiet eng/commit-message.py --test
    dotnet test

[group("checks")]
[doc("Rewrite the expected messages of tests/errors from the current compiler; review them with git diff.")]
update-errors $RACE_UPDATE_ERRORS="1":
    dotnet test --project tests/Race.Syntax.Tests

[group("hooks")]
[doc("The checks of the pre-commit hook: formatting, lint and spelling, without cargo.")]
pre-commit: lint
    dotnet csharpier check .
    {{ tool }} ruff format --check eng

[group("hooks")]
[doc("The tests of the pre-push hook: the .NET tests, without the golden examples that need cargo.")]
pre-push:
    dotnet test --project tests/Race.Syntax.Tests
    dotnet test --project tests/Race.Cli.Tests

[group("formatting")]
[doc("Format C#, the expected Rust of the golden examples and the scripts of eng/.")]
format:
    dotnet csharpier format .
    cargo fmt --all --manifest-path examples/Cargo.toml
    {{ tool }} ruff format eng

[group("formatting")]
[doc("Sort .NET files with dotnet-sort, format every file, then check the formatting (in order).")]
format-full: sort format format-check

[group("formatting")]
[doc("Sort .NET files with dotnet-sort.")]
sort:
    dotnet dotnet-sort -a=ri -s=a

[group("race")]
[doc("Run the race command from the sources, for example: just race fmt --check examples")]
race *args:
    dotnet run --project apps/Race.Cli -- {{ args }}

[group("release")]
[doc("Print the version the next release of a stage would get (alpha, beta, rc or stable): just next-version alpha")]
next-version stage:
    uv run --quiet eng/next-version.py {{ stage }}

[group("release")]
[doc("Write CHANGELOG.md from the commit messages, with git-cliff and cliff.toml.")]
changelog:
    {{ tool }} git-cliff --output CHANGELOG.md

[group("release")]
[doc("Publish race with Native AOT for a platform into artifacts/, as a release does: just publish linux-x64")]
publish rid:
    dotnet publish apps/Race.Cli --configuration Release --runtime {{ rid }} --output artifacts/{{ rid }}

[group("release")]
[doc("Start the release workflow on GitHub for a stage (needs the gh command): just release alpha")]
release stage="alpha":
    gh workflow run release.yml --field stage={{ stage }}
