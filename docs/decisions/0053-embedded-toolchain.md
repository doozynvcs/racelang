# 0053. Race provides its toolchain: pinned, downloaded on demand, never taken from the `PATH`

Date: 2026-12-01. Status: accepted (P1).

**Context.** `race` runs alone, but compiling a program needs rustc, cargo, a linker and, with Python, CPython. The
roadmap says Race drives cargo and uv and shares runtimes in `~/.race/`, but not who installs Rust, nor which linker
links on each platform. Tools found in the `PATH` differ from one machine to the next.

**Decision.** Each version of Race names the exact version of each tool in a manifest compiled into `race`, with the URL
and the SHA-256 of each archive, written by the release workflow from the files of decision
[0040](0040-pinned-toolchains.md). `race` downloads what a project needs on its first build, from the publishers, checks
it, installs it under `~/.race/toolchains/`, and never runs a tool from the `PATH` unless an explicit, reported override
names it. uv installs the free-threaded CPython of python-build-standalone. Linux links through Zig, if PyO3 links
through it (P3). Windows and macOS keep one prerequisite Race may not ship, the Visual Studio Build Tools and the Xcode
Command Line Tools, which `race` checks; on Windows, llvm-mingw, which Race could ship, is evaluated in P3. A flaw in a
tool is fixed by a patch release of Race. Downloads on demand come in P4, Python in P5, an offline bundle in P12
([toolchain.md](../design/toolchain.md)).

**Rejected.** One archive with every tool: 90 to 225 MB for every download, Python for those who never use it. Tools
from the `PATH`: builds would differ between machines. Shipping `link.exe`, the Windows SDK or the macOS SDK: their
licenses forbid it.
