#!/usr/bin/env -S just --justfile

[windows]
set shell := ["powershell.exe", "-NoLogo", "-Command"]

alias ff := format-full
alias r := restore

# Python is `python` on Windows and `python3` elsewhere.
python := if os_family() == "windows" { "python" } else { "python3" }

[group("checks")]
[doc("Run what CI runs: restore, check formatting, then test (runs in order).")]
ci: restore format-check test

[group("checks")]
[doc("Check C# and Rust formatting (fails if any file needs formatting; Rust needs rustfmt).")]
format-check:
    dotnet csharpier check .
    cargo fmt --all --check --manifest-path examples/Cargo.toml

[group("checks")]
[doc("Run the tests, including the golden examples (needs cargo and Python 3.14).")]
test:
    {{python}} eng/next-version.py --test
    dotnet test

[group("checks")]
[doc("Rewrite the expected messages of tests/errors from the current compiler; review them with git diff.")]
update-errors $RACE_UPDATE_ERRORS="1":
    dotnet test --project tests/Race.Syntax.Tests

[group("race")]
[doc("Run the race command from the sources, for example: just race fmt --check examples")]
race *args:
    dotnet run --project apps/Race.Cli -- {{args}}

[group("release")]
[doc("Print the version the next release of a stage would get (alpha, beta, rc or stable): just next-version alpha")]
next-version stage:
    {{python}} eng/next-version.py {{stage}}

[group("release")]
[doc("Publish race with Native AOT for a platform into artifacts/, as a release does: just publish linux-x64")]
publish rid:
    dotnet publish apps/Race.Cli --configuration Release --runtime {{rid}} --output artifacts/{{rid}}

[group("release")]
[doc("Start the release workflow on GitHub for a stage (needs the gh command): just release alpha")]
release stage="alpha":
    gh workflow run release.yml --field stage={{stage}}

[group("dependencies")]
[doc("Restore .NET tools and project dependencies.")]
restore:
    dotnet tool restore
    dotnet restore

[group("formatting")]
[doc("Format C# files and the expected Rust of the golden examples (Rust needs rustfmt).")]
format:
    dotnet csharpier format .
    cargo fmt --all --manifest-path examples/Cargo.toml

[group("formatting")]
[doc("Sort files, format them, then verify formatting (runs in order).")]
format-full: sort format format-check

[group("sorting")]
[doc("Sort .NET files with dotnet-sort.")]
sort:
    dotnet dotnet-sort -a=ri -s=a
