# 0033. Generators: `yield`, `Iterator<T>` and `Iterable<T>`

Date: 2026-11-29. Status: accepted (P1); amended by [0055](0055-result-after-colon.md) (the result is written after `:`).
Amends [0011](0011-collections.md).

**Context.** Python and C# developers write generators to produce a sequence one value at a time: endless series,
batches, walks through their own collections. 0011 kept lazy iterators out of layer 1 to avoid `iter()` and
`collect()`. Rust has no stable generators: `gen` blocks are still experimental in Rust 1.96.

**Decision.** A function whose result type is `Iterator<T>` and whose body uses `yield` is a generator: calling it runs
nothing, and each value is computed when `for` or a pipeline stage reads it; stages stop reading once they have their
result, so `take` and `find` work on endless sequences. `Iterable<T>` is a prelude interface (`fn iter ->
Iterator<T>`) that lets `for` and pipelines read any type. Stages still return lists, so Race code keeps no `iter()`
or `collect()`. The emitter lowers a generator to a state machine, as C# does: a struct with the parameters, the
locals that live across a `yield` and a state, implementing `Iterator` (spec 17, rules 29 and 30). Examples 31 to 33.

**Rejected.** Computing the whole list first: endless sequences hang, and switching later would change what programs
do. Generators through `async` and the `genawaiter` crate: an unmaintained dependency and a cost per value. Rust `gen`
blocks: not stable.
