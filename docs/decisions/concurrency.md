# Concurrency

Concurrency is structured: a `parallel` block, `parallel for`, `||>` and `|*>` finish before the code after them
runs. So a task borrows the variables around it, with no copy, no reference count and no task left running. A task
writes only `shared` and `atomic` values. A `shared` value is read by many tasks at once and written by one, inside
`lock x`, and `lock a, b` takes its locks in the order of their declaration. An `atomic` integer or `bool` changes
without a lock. Python objects stay out of tasks. Async work and long-lived tasks come later.

**Rejected.** C#'s `lock` on any object: it does not tell reading from writing. A free `spawn`: it needs an `Arc`, and
can leak tasks. A lock taken on every write without a word: it hides contention.

Replaces: 0025.
