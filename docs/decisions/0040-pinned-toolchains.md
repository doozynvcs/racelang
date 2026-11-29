# 0040. One pinned version for each tool

Date: 2026-11-29. Status: accepted (P1).

**Context.** The SDK, Rust, Python and the command-line tools came from wherever each machine got them: CI asked for
the latest stable Rust and Python 3.14, the developer's machine had others, and nothing said which versions the
golden examples were checked with. The interop of the specification targeted CPython 3.14 free-threaded.

**Decision.** Each tool has one version, written in one file that CI, the dev container and the documentation read:
the .NET SDK in `global.json` (10.0.404, the newest of .NET 10 LTS; a newer patch of the same feature band is
accepted locally), with the newest C# of that SDK (`LangVersion` `latest`, C# 14); Rust in `rust-toolchain.toml`
(1.100.1 stable, with rustfmt and Clippy; a nightly only when a feature needs one); CPython in `.python-version`
(`3.15t`, the newest stable free-threaded release, which becomes the runtime of the Python interop in place of 3.14t);
the .NET tools in `.config/dotnet-tools.json`; the other command-line tools of the repository in `eng/pyproject.toml`
and its `uv.lock`. Dependabot proposes the updates, except those of `.python-version`, which none of its ecosystems
reads; moving to another .NET major version is a decision of its own.
NuGet lock files are not used: the exact versions of `Directory.Packages.props` and the pinned SDK already fix every
package, while a lock file of the `race` command must list its five release platforms, which makes every restore
download their runtimes.

**Rejected.** Versions written in the workflows, the dev container and the documentation: three copies that drift.
Floating versions (`stable`, `latest`): a new release can break CI without any change in the repository. A nightly
Rust by default: unstable for no present need.
