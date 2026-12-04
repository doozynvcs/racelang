# Toolchains

Each tool of the repository has one version, written in one file that CI, the dev container and the documents read:
`global.json`, `rust-toolchain.toml`, `.python-version`, `.config/dotnet-tools.json`, and `eng/pyproject.toml` with its
`uv.lock`. Rust is a stable release unless a feature needs a nightly. NuGet lock files are not used: the exact versions
of `Directory.Packages.props` and the pinned SDK already fix every package.

When `race` builds programs, it pins its tools the same way: each version of Race names the exact version and checksum
of each tool it needs, downloads it on the first build, and never runs a tool found on the `PATH` unless an override
says so. Tools on the `PATH` differ from one machine to the next, and so would the programs built with them. None of
this is built yet.

**Rejected.** Versions copied into the workflows, the dev container and the documents: copies drift apart. Floating
versions, `stable` or `latest`: a new release can break CI with no change in the repository. One archive with every
tool: 90 to 225 MB for each download, and Python for those who never use it. Shipping `link.exe`, the Windows SDK or
the macOS SDK: their licenses forbid it.

Replaces: 0040, 0053.
