# Interop and foreign files

For contributors who will build the interop of Race, and for anyone who wants to know how Race will reach the libraries
of Python, Rust, Lua and JavaScript: the design proposed at the end of P1, its sources, and the decisions it leaves
open. Nothing here is implemented; Python comes in P5, Rust in P8, Lua and JavaScript after the stable release
([roadmap](../roadmap.md), decision [0052](../decisions/0052-interop-backends.md), proposed).

## Two levels

Each foreign language is reached at two levels, which live in different places:

| Level | Where | What it does |
|-------|-------|--------------|
| Compiler | C#, a project `Race.Interop.<Language>` | Resolves and installs packages, extracts their API and documentation, types each call, reports errors as diagnostics before anything runs |
| Program | The generated Rust | Loads the foreign runtime, calls it, converts values both ways, turns a foreign error at run time into a Race error |

The compiler never runs foreign code to type a program, except the API extraction of a package, which runs once per
package version and is cached in `~/.race/` ([roadmap, project layout](../roadmap.md#project-layout)).

## One backend per language (proposed)

Every language implements the same backend, so that the semantic analysis, the emitter and the editor do not know which
language they call:

| Part of the backend | Python (P5) | Rust (P8) | Lua (after Stable) | JavaScript (after Stable) |
|---------------------|-------------|-----------|--------------------|---------------------------|
| Packages | uv, `uv.lock` | cargo, `Cargo.lock` | LuaRocks | `bun install`, `bun.lock` |
| API and documentation | stubs `.pyi`, else inspection; docstrings | the JSON of rustdoc | LuaCATS annotations, or the types of Luau | `.d.ts` files, JSDoc |
| Types | a mapping table and `PyObject` for the rest | Rust types, directly | a mapping table and `LuaValue` for the rest | a mapping table and a dynamic value for the rest |
| Errors at run time | `PyError` with the traceback and the `.race` lines (decision [0032](../decisions/0032-errors-and-docs-in-race-terms.md)) | none: Rust errors are values | a Lua error with its traceback | a JavaScript exception with its stack |
| Runtime | embedded in the process (PyO3) | compiled in | embedded in the process (mlua) | a separate process |
| Foreign files of a project | copy, bytecode, native | compiled by cargo | copy, bytecode | bundle, executable |

A backend gives the compiler:

1. `resolve`: from the `use` lines and `race add`, the exact versions, written to the lockfile of its tool and to
   `race.lock`;
2. `extract`: the API of each package as one JSON model shared by every language (modules, functions, types,
   documentation), cached per package version;
3. `map`: the Race type of each foreign type, and the cost of the conversion, which the editor shows (roadmap: no hidden
   cost);
4. `diagnose`: the diagnostics of category `D` (interop, [diagnostics.md](../diagnostics.md)) for what the compiler
   finds, and the mapping of a run-time error back to the `.race` line that called;
5. `emit`: the Rust that loads the runtime and makes each call, and the build steps of the foreign files (below).

The names and the JSON model are settled when P5 starts, with Python as the first backend; Rust in P8 checks that the
interface holds for a second language before Lua and JavaScript use it.

## Python (P5)

What the specification and the golden examples fix already:

- `use python` imports a module; every call is fallible, written with `try`, and fails with `PyError` (spec 14, decision
  [0028](../decisions/0028-python-calls-use-try.md)). A `PyError` that reaches the end of `main` prints the traceback,
  and the exit code is 1.
- Examples 28 to 30 show the generated Rust: PyO3 0.30 with its feature `auto-initialize`, `Python::attach` around
  `main`, `py.import("pandas")`, `call_method1`, and `extract()` to turn a Python list into a `Vec<f64>` once, before
  the loop. CI checks them with `cargo check` against the CPython of `.python-version`.
- The interpreter is CPython 3.15 free-threaded (decision [0040](../decisions/0040-pinned-toolchains.md); the original
  plan named 3.14t).

The runtime comes from [python-build-standalone](https://github.com/astral-sh/python-build-standalone), which Astral
maintains and which uv installs as its managed Pythons ([uv](https://docs.astral.sh/uv/concepts/python-versions/)). Its
release of 2026-12-01 has a free-threaded CPython 3.15.2 for the five platforms Race ships; the stripped archive weighs
24 to 38 MB. These builds use libedit rather than readline to avoid a GPL dependency
([licensing](https://gregoryszorc.com/docs/python-build-standalone/main/running.html)).

The GIL fallback is CPython's own behavior: importing an extension module that does not declare free-threading support
turns the GIL back on, with a warning, and `PYTHON_GIL` or `-X gil` forces either mode
([free-threading HOWTO](https://docs.python.org/3/howto/free-threading-python.html)). `race add python` imports each new
package once in the managed runtime and reports the ones that turn the GIL on (roadmap P5).

To verify in P5:

- Which archives of python-build-standalone ship libpython as a shared library, which PyO3 needs to embed CPython: its
  documentation defines the field but does not say which archives have it.
- Whether the `install_only` archives carry the license texts, which only the full archives document.
- Python packages for Linux are built for glibc (`manylinux`): a program that uses Python targets `*-linux-gnu`, not
  musl.
- On Windows, PyO3 links Python with `raw-dylib` ([PyO3](https://pyo3.rs/latest/building-and-distribution.html)); on a
  MinGW target that needs `dlltool` ([python3-dll-a](https://github.com/PyO3/python3-dll-a)), which this repository's
  own Windows machine lacks. The Windows target of Race follows from it ([toolchain.md](toolchain.md#linkers)).

## Rust (P8)

`use rust` adds a crate with cargo; the generated Rust calls it directly, with no runtime and no conversion beyond the
type mapping. The API comes from the JSON output of rustdoc (`--output-format json`), which is still unstable: its
[tracking issue](https://github.com/rust-lang/rust/issues/76578) is open, and the output exists on nightly only. As the
roadmap already plans, a nightly toolchain pinned for extraction alone produces the JSON, which is cached per crate
version; the toolchain that builds programs stays stable.

## Lua (after the stable release)

The target is the modding of games: a program written in Race loads mods written in Lua, which may come from anyone.

- **Library.** [mlua](https://github.com/mlua-rs/mlua) (MIT) supports Lua 5.1 to 5.5, LuaJIT and Luau, chosen by a cargo
  feature, and builds them from source with its feature `vendored`. Lua 5.5.1 is the current release of
  [lua.org](https://www.lua.org/download.html).
- **Sandbox.** [Luau](https://luau.org/sandbox) is designed to run untrusted code: no `io`, no `package`, no `dofile` or
  `loadfile`, no loading of bytecode, read-only libraries and globals. It sets no memory limit by default, and stops
  runaway code only through an interrupt that the host installs. mlua gives `Lua::sandbox` and `set_interrupt` for Luau,
  and `set_memory_limit`; for the other variants, a hook every N instructions
  ([docs.rs](https://docs.rs/mlua/latest/mlua/struct.Lua.html)). Luau says its sandbox is not formally proven.
- **Performance.** LuaJIT compiles to machine code but keeps the language of Lua 5.1 and an `ffi` library that mlua
  marks unsafe; Lua 5.5 is the reference interpreter.
- **Hot reload.** Reloading a mod is running its chunk again in a fresh environment; what state survives is the game's
  choice. mlua says nothing more.

Proposed: Luau for mods, for its sandbox and its types, which also give the API of a mod to the editor; Lua 5.5 or
LuaJIT for a program's own trusted scripts. Open: the variant, the limits of memory and time per mod, the API that a
game exposes, and whether LuaRocks serves Luau.

## JavaScript through Bun (after the stable release)

Bun, not Node.js. What Bun offers today ([documentation](https://bun.com/docs), version 1.4.5):

- **No embedding.** Bun documents no API to host it inside another process; an issue asks for a crate like Deno's
  ([#44920](https://github.com/oven-sh/bun/issues/44920), open).
- **FFI, the other way round.** `bun:ffi` lets JavaScript call a C ABI library, such as a Rust `cdylib`, but Bun calls
  it experimental: "Do not rely on it in production" ([FFI](https://bun.com/docs/api/ffi)).
- **A process.** `bun build --compile` writes an executable that holds the bundled code and a copy of the Bun runtime,
  for a target chosen with `--target`: Linux, Windows and macOS, on x64 and Arm
  ([executables](https://bun.com/docs/compiler/executables)).

Proposed: a Race program runs its JavaScript in a separate Bun process, built with `bun build --compile`, and talks to
it through messages on standard input and output; the backend generates both sides from the `.d.ts` files. Calls cost a
message each, which the editor shows. Open: the message format, the lifetime of the process, and the license: Bun is
MIT, but it links JavaScriptCore and WebKit statically, under the LGPL 2, and asks whoever distributes it to let users
relink it ([licensing](https://bun.com/docs/project/licensing)).

## Foreign files

The roadmap plans the Python packages of a project (`.race/obj/python/`), not its own `.py` files; nor does it plan Lua
or JavaScript files. A new stage of the pipeline handles the files of a project written in another language, after the
generation of Rust and before packaging ([architecture](../architecture.md#what-later-phases-add)). Proposed, in
`race.toml`:

```toml
[foreign.python]
files = ["scripts/**/*.py"]
build = "bytecode"      # copy, bytecode or native
optimize = 0            # bytecode: 0, 1 (python -O) or 2 (python -OO)
```

| Language | `copy` | `bytecode` | `native` |
|----------|--------|------------|----------|
| Python | The `.py` files, as they are: tracebacks show their lines | `compileall` writes `.pyc` files, tied to the version of CPython, which Race pins. `-O` removes `assert` and code under `__debug__`, `-OO` docstrings too ([command line](https://docs.python.org/3/using/cmdline.html)). A `.pyc` runs without its `.py` only when it sits where the `.py` would be, not in `__pycache__` ([PEP 3147](https://peps.python.org/pep-3147/)) | Cython (free-threading "experimental" since 3.1), mypyc (supports free threading, needs code that passes mypy), Nuitka (AGPL 3.0): each builds C extensions or executables with its own constraints |
| Lua | The sources | `luac` output, which changes with each version of Lua and does not move between architectures ([luac](https://www.lua.org/manual/5.4/luac.html)); LuaJIT has its own format, portable within one version. Never for mods: crafted bytecode can crash the interpreter, and Luau refuses it | none |
| JavaScript | The sources, run by Bun | `bun build --bytecode`: Bun ignores bytecode from another Bun version and parses the source again ([bytecode](https://bun.com/docs/compiler/bytecode)) | `bun build --compile`, the executable above; `--minify` shrinks the code |

Proposed defaults: `copy` in `dev`, so that errors show the source; in `prod`, `bytecode` at level 0 for Python, since
`-O` changes what a program does, the sources for Lua, and a bundle for JavaScript. `native` is never a default.
