# The toolchain of Race

For contributors who will build `race build`, and for anyone who wants to know what a machine needs to compile a Race
program: how a release of Race will provide its tools, pin them and keep them safe. A proposal of the end of P1,
decision [0053](../decisions/0053-embedded-toolchain.md), proposed; nothing here is implemented.

## Today and tomorrow

`race` itself needs nothing: one Native AOT binary, about 5 MB, with its French texts compiled in; on Linux it uses the
ICU library of the system ([THIRD-PARTY-NOTICES.md](../../THIRD-PARTY-NOTICES.md)). Compiling a program will need more:

| Tool | For | Phase |
|------|-----|-------|
| rustc, cargo and the standard library of the target | building the generated crate | P3, P4 |
| A linker, and the C runtime of the platform | linking it | P3, P4 |
| uv and CPython 3.15t | `use python` | P5 |
| A nightly rustdoc | the API of crates (`use rust`) | P8 |
| A C compiler | the Lua that mlua builds from source, Python packages without wheels | after Stable |

## The rule: never the `PATH` (proposed)

`race` runs only the tools its manifest names, installed under `~/.race/toolchains/`; it never takes `cargo`, `rustc` or
`python` from the `PATH`, so a program builds the same on every machine. An override is explicit: an environment
variable or a key of `race.toml` names a folder, and `race` says in its output that it uses a tool it did not install.
The names are settled in P4. During P3, before the manifest exists, the tests use the rustup toolchain of the
repository, as the golden examples do today.

## Locking (proposed)

- **One manifest per version of Race**, compiled into `race`: each tool, its version, and for each platform the URL of
  its archive and its SHA-256. The release workflow writes it from the files that already pin the versions (decision
  [0040](../decisions/0040-pinned-toolchains.md): `rust-toolchain.toml`, `.python-version`), and from one new file for
  what nothing pins yet: the release of python-build-standalone and the versions of uv and Zig.
- **The checksums come from the publishers**: `static.rust-lang.org` serves a `.sha256` beside each archive, and each
  release of python-build-standalone has a `SHA256SUMS` file. `race` checks every download against its manifest, and the
  attestation of the `race` archive (decision [0050](../decisions/0050-github-workflow.md)) proves where the manifest
  comes from.
- **`race.lock`** records the version of Race, hence its toolchain; the lockfiles of cargo and uv record the crates and
  the Python packages, as the roadmap plans.

## Everything in one archive, or downloads on demand

Sizes of the compressed archives, measured on 2026-12-01 (Rust 1.100.1, CPython 3.15.2 free-threaded, Zig 0.17.1), in
MB:

| Platform | rustc | cargo | rust-std | CPython 3.15t | Zig |
|----------|------:|------:|---------:|--------------:|----:|
| Linux x64 | 84.9 | 10.9 | 31.4 | 38.3 | 57.4 |
| Windows x64 | 77.8 | 9.8 | 23.4 | 25.0 | 100.3 |
| macOS Arm | 51.4 | 8.9 | 30.5 | 27.5 | 54.0 |

- **Everything in one archive**: Rust alone weighs 90 to 130 MB per platform, 120 to 225 MB with CPython and, on Linux,
  Zig; every download of `race` would carry it, Python included for those who never use it, and every release would ship
  the same Rust again. It works offline at once.
- **Downloads on demand**, as rustup and uv do: `race` stays about 5 MB; the first `race build` downloads what the
  project needs, checks it, and installs it under `~/.race/toolchains/`, shared by every project and every version of
  Race that pins the same tools. Python comes only for a project that uses it. Afterwards, everything works offline.

Proposed: downloads on demand, from P4, and in P12 an offline bundle, the same archives and the manifest in one file,
for machines without a network.

## Reproducible builds

The same version of Race and the same `race.lock` give the same tools and the same packages. `race build` passes
`--locked` to cargo and uv, so that a lockfile never changes silently; `--offline` works once everything is downloaded,
and `cargo vendor` copies the crates into the project for builds that must never reach the network (to expose as a
command in P11 or P12).

## Linkers

rustc does not link alone. Since Rust 1.90, `x86_64-unknown-linux-gnu` links with LLD by default
([announcement](https://blog.rust-lang.org/2025/09/18/Rust-1.90.0/)), but on Unix the C compiler stays "the linker" that
rustc calls, as a driver ([codegen options](https://doc.rust-lang.org/rustc/codegen-options/index.html)).

| Platform | What linking needs | Can Race ship it? | Proposed |
|----------|--------------------|-------------------|----------|
| Linux x64 and Arm (`*-linux-gnu`) | A C compiler as driver, and the C runtime of glibc | Yes: Zig (MIT) compiles and links C for a chosen target, and [cargo-zigbuild](https://github.com/rust-cross/cargo-zigbuild) (MIT) drives cargo with it, for a glibc version chosen per target, or musl | Zig, downloaded with the toolchain, targeting an old glibc so that a program runs on older distributions. `*-linux-musl` gives static binaries, but Python packages are built for glibc. To check in P3: PyO3 and the libpython of python-build-standalone linked through Zig |
| Windows x64 and Arm (`*-windows-msvc`) | `link.exe` or `lld-link`, the MSVC C runtime and the import libraries of the Windows SDK | No: none of them is on Microsoft's list of [distributable code](https://learn.microsoft.com/visualstudio/releases/2022/redistribution), and the Build Tools require a license to a Visual Studio edition ([rustup](https://rust-lang.github.io/rustup/installation/windows-msvc.html)) | The MSVC targets, Tier 1 and those of python-build-standalone; the user installs the Build Tools once, and `race` finds them and says how when they are missing. To evaluate in P3: `*-windows-gnullvm` (Tier 2 with host tools) with [llvm-mingw](https://github.com/mstorsjo/llvm-mingw), whose parts are open source (ISC, LLVM's Apache 2.0 with exceptions, mingw-w64 under the ZPL 2.1), and which Race could ship; Zig does not help here, since cargo-zigbuild supports Linux and macOS targets only |
| macOS Arm (`aarch64-apple-darwin`) | clang as driver, Apple's linker and the macOS SDK, from the Xcode Command Line Tools | No: the Xcode and Apple SDKs Agreement forbids to "sell, redistribute, or sublicense the Apple Software" ([agreement](https://www.apple.com/legal/sla/docs/xcode.pdf)) | The user runs `xcode-select --install` once; `race` checks for the tools and says how when they are missing. Zig would need the SDK too, to link the frameworks |

Windows and macOS thus keep one prerequisite that Race cannot ship, installed once, free, and checked by `race` with a
diagnostic of category `C` ([diagnostics.md](../diagnostics.md)).

## Python

[python-build-standalone](https://github.com/astral-sh/python-build-standalone) provides CPython for uv, which Race
already drives for Python packages (roadmap). Its release of 2026-12-01 has free-threaded CPython 3.15.2 for the five
platforms of Race, 24 to 38 MB each when stripped. Installing it through uv, rather than unpacking it, matters: uv fixes
the absolute paths written into the build
([quirks](https://gregoryszorc.com/docs/python-build-standalone/main/quirks.html)). So the toolchain carries uv, and uv
installs the pinned CPython. What P5 must check before relying on it is in [interop.md](interop.md#python-p5): the
shared libpython that PyO3 embeds, and the license texts of the stripped archives.

## Licenses

| Component | License | Source |
|-----------|---------|--------|
| Rust: rustc, cargo, std | Apache-2.0 or MIT, at the user's option; some parts have their own, listed with the toolchain | [COPYRIGHT](https://github.com/rust-lang/rust/blob/master/COPYRIGHT) |
| CPython | PSF License Version 2; bundled parts, such as OpenSSL, under their own | [Python license](https://docs.python.org/3/license.html) |
| python-build-standalone | The libraries it adds (OpenSSL, libffi, SQLite, zlib, libedit and others) each with its license; no GPL since it uses libedit, not readline | [licensing](https://gregoryszorc.com/docs/python-build-standalone/main/running.html) |
| uv | Apache-2.0 or MIT | [uv](https://github.com/astral-sh/uv) |
| Zig | MIT (Expat) | [LICENSE](https://github.com/ziglang/zig/blob/master/LICENSE) |
| llvm-mingw | ISC for its scripts; its toolchain under LLVM's Apache 2.0 with exceptions, mingw-w64 under the ZPL 2.1 | [LICENSE.txt](https://github.com/mstorsjo/llvm-mingw/blob/master/LICENSE.txt) |
| Lua, Luau, LuaJIT, mlua | MIT | [Lua](https://www.lua.org/license.html), [Luau](https://github.com/luau-lang/luau), [LuaJIT](https://github.com/LuaJIT/LuaJIT/blob/v2.1/COPYRIGHT), [mlua](https://github.com/mlua-rs/mlua) |
| Bun | MIT, with JavaScriptCore and WebKit linked statically under the LGPL 2 | [Bun licensing](https://bun.com/docs/project/licensing) |

Downloaded from their publishers, these tools are not redistributed by Race; the offline bundle of P12 redistributes
them, and ships their notices, written from the manifest like [THIRD-PARTY-NOTICES.md](../../THIRD-PARTY-NOTICES.md) for
`race` today. Not verified yet: the licenses of the parts of rustc that its `COPYRIGHT` does not name, such as LLVM, and
the text of the Build Tools license, which Microsoft's site did not serve to a script.

## Security fixes

A flaw in a tool of the manifest is fixed by a patch release of Race, such as `2027.3.1`, whose manifest names the fixed
version: a release can be made at any time ([releasing.md](../releasing.md)), and nothing else changes for the user, who
updates `race`. Dependabot already proposes each new Rust and each new version of the tools of `eng/`; a scheduled check
of the new file of pins covers python-build-standalone, uv and Zig. A program built before the fix keeps the flaw if it
is in the Rust standard library, which is compiled in, and must be rebuilt; a flaw in CPython is fixed by the new
runtime alone, since programs load libpython. Advisories follow [SECURITY.md](../../SECURITY.md).

## Open decisions

1. The Windows linker: the Build Tools of the user, or `windows-gnullvm` with llvm-mingw shipped by Race (P3).
2. The names of the overrides, and of the file that pins python-build-standalone, uv and Zig (P4).
3. Whether `race.lock` holds the lockfiles of cargo and uv or sits beside them (P4).
4. Zig on Linux, once PyO3 links through it; otherwise the C compiler of the system, checked like the Build Tools (P3).
