# 0025. Structured concurrency: `parallel`, `shared`, `atomic`, `lock`

Date: 2026-11-28. Status: accepted (P0).

**Context.** The user wants multi-core work, shared data and locks to be as easy as in C#, without Rust's `Arc`,
`Mutex<...>` and lifetimes.

**Decision.** Concurrency is structured: a `parallel` block, `parallel for`, `||>` and `|*>` finish before the
code after them runs, so tasks borrow their surroundings (`std::thread::scope`, rayon). `shared` data is read by
many tasks at once and written by one inside `lock x` (a `RwLock`); `lock a, b` locks in declaration order, so no
deadlock. `atomic` integers update without a lock. Nothing ever needs `Arc`. Async and `spawn` come in P9.

**Rejected.** C#'s `lock` on any object (no read/write distinction). Free `spawn` in v0 (needs `Arc`, leaks tasks).
Channels in v0 (no golden example yet: P9). Automatic locking on writes (hides contention).
