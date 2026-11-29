# 0011. Eager collection methods, Map update with a default

Date: 2026-11-27. Status: accepted (P0); amended by [0024](0024-pipelines.md): collection operations are pipeline stages, and by
[0033](0033-generators.md): generators give lazy sequences.

**Decision.** `map`, `filter`, `sorted_by` and the other collection methods return new lists, like Kotlin
collections. The emitter fuses a chain into one iterator pipeline, so this costs nothing. Reading `map[k]` panics
when `k` is missing; updating through `map[k]` (`counts[w] += 1`, `groups[k].push(x)`) starts from the default value,
like Python's `defaultdict`. `Map` and `Set` are hash-based and unordered. `[v] * n` repeats a value.

**Rejected.** Lazy iterators in layer 1 (`iter()`/`collect()` jargon). List comprehensions (a second way to map and
filter; reconsider after v0.1 feedback). Insertion-ordered maps by default (needs a crate; sort explicitly instead).
