# Toolchains

Each tool of the repository has one version, written in one file that CI, the dev container and the documents read:
`global.json`, `rust-toolchain.toml`, `.python-version`, `.config/dotnet-tools.json`, and `eng/pyproject.toml` with its
`uv.lock`, where uv itself has only a minimum version. Rust is a stable release unless a feature needs a nightly. NuGet
lock files are not used: the exact versions of `Directory.Packages.props` and the pinned SDK already fix every package.

A toolchain that `cartable` would download and pin for the programs it builds is not planned.

**Rejected.** Versions copied into the workflows, the dev container and the documents: copies drift apart. Floating
versions, `stable` or `latest`: a new release can break CI with no change in the repository. Shipping `link.exe`, the
Windows SDK or the macOS SDK with `cartable`: their licenses forbid it.

Replaces: 0040, 0053.
