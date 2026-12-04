# Collections and pipelines

Collection operations are pipeline stages: `orders |> filter(lambda o => o.paid) |> map(lambda o => o.total)`. A
pipeline reads from left to right, like LINQ and Unix pipes, and compiles to one loop. Stages return lists, so no
program needs `collect()`, and their names have their own namespace, so a variable may be called `count`. `||>` runs a
stage on all cores and keeps the order of its input.

`Map` and `Set` are hash-based and unordered. Reading `map[k]` stops the program when `k` is missing, and an update
through it, `counts[word] += 1`, starts from the default value, like Python's `defaultdict`.

The library keeps the names of Rust's standard library (`push`, `trim`, `starts_with`) without its jargon (`collect`,
`unwrap`, `as_str`), so that Rust's documentation and its crates read the same.

**Rejected.** Methods, `.map().filter()`, beside stages: two ways to do one thing. LINQ's query syntax: a second
grammar. Parallelism added by the compiler: its cost cannot be predicted. List comprehensions: a second way to map and
filter. Python names such as `append` and `startswith`: Rust crates expose Rust names, and a program would mix two
vocabularies. Maps that keep the order of insertion: they need a crate, and a program sorts when it needs an order.

Replaces: 0011, 0012, 0024.
