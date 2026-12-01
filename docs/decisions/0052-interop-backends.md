# 0052. One interop backend per language; Lua and JavaScript through Bun after the stable release

Date: 2026-12-01. Status: proposed (P1).

**Context.** The roadmap reaches Python in P5 and Rust in P8, each designed alone. Race is now asked to reach Lua, for
the mods of games, and JavaScript, through Bun rather than Node.js, last. Without a common shape, each language would
reach the semantic analysis, the emitter and the editor its own way.

**Decision.** Each foreign language is reached at two levels: in the compiler, a project `Race.Interop.<Language>`
resolves packages, extracts their API and documentation into one JSON model, maps types and reports diagnostics of
category `D`; in the generated Rust, code loads the runtime, calls it and converts values and errors. Every language
implements the same backend ([interop.md](../design/interop.md)): Python first (P5), then Rust (P8), which checks the
interface on a second language. Lua and JavaScript come after the stable release, in two phases of their own (P13, P14),
Lua first. Foreign files of a project are built by a stage of their own, after the generation of Rust, with a strategy
per language set in `race.toml`: copy, bytecode or native.

**Rejected.** Lua or JavaScript before the stable release: Python developers come first, and what blocks the testers of
the alpha comes before any new feature (roadmap rule 8). Node.js: Bun was asked for. Embedding Bun in the process: Bun
documents no embedding API; its `bun:ffi` goes the other way and is experimental. A plugin system loaded at run time:
Native AOT compiles every backend into `race`.
