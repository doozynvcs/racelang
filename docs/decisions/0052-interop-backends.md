# 0052. One interop backend per language; Lua after the stable release

Date: 2026-12-01. Status: accepted (P1).

**Context.** The roadmap reaches Python in P5 and Rust in P8, each designed alone. Race is now asked to reach Lua, for
the mods of games, and maybe code in C, C++ and assembly. Without a common shape, each language would reach the
semantic analysis, the emitter and the editor its own way.

**Decision.** Each foreign language is reached at two levels: in the compiler, a project `Race.Interop.<Language>`
resolves packages, extracts their API and documentation into one JSON model, maps types and reports diagnostics of
category `D`; in the generated Rust, code loads the runtime, calls it and converts values and errors. Every language
implements the same backend ([interop.md](../design/interop.md)): Python first (P5), then Rust (P8), which checks the
interface on a second language. Lua comes after the stable release, in a phase of its own (P13), on mlua, with Luau and
its sandbox for mods. Calling C, C++ and assembly with `use c`, `use cpp` and `use asm` is an idea for after layer 3
(P10), since such calls are unsafe in Rust. Foreign files of a project are built by a stage of their own, after the
generation of Rust, with a strategy per language set in `race.toml`: copy, bytecode or native.

**Rejected.** Lua before the stable release: Python developers come first, and what blocks the testers of the alpha
comes before any new feature (roadmap rule 8). JavaScript, through Bun or Node.js: dropped from the plan. A plugin system
loaded at run time: Native AOT compiles every backend into `race`.
