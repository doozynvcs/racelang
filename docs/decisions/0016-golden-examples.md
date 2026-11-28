# 0016. Golden examples are full crates checked by cargo

Date: 2026-11-27. Status: accepted (P0).

**Decision.** Each example is a folder `examples/NN-name/` with `main.race`, the expected crate in `expected/`
(`Cargo.toml` and `src/main.rs`, as the emitter will write them to `.race/obj/gen/`) and its data files. A cargo
workspace groups the expected crates; the .NET test project runs `cargo fmt --check` and `cargo check` on them. The
30 P0 examples use layer 1 and `use python` only.

**Rejected.** Expected Rust that is never compiled (a wrong golden is worse than none). Examples for later phases
(async, `use rust`, SIMD, layers 2 and 3): each gets its own examples in its phase (roadmap rule 3). A `race.toml`
per example: its format belongs to P4.
