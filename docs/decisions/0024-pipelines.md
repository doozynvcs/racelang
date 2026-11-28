# 0024. Pipelines `|>`, `||>`, `|*>`

Date: 2026-11-28. Status: accepted (P0). Amends [0011](0011-collections.md).

**Context.** NeuraLang (the author's previous language) and LINQ showed that left-to-right pipelines make
collection code and parallelism readable. NeuraLang's operators were too many and too dense.

**Decision.** Three operators. `x |> stage(args)` runs a stage (`map`, `filter`, `sum`, `count`, `sorted_by`,
`join`...), or calls `f(x, args)` when no stage has that name. `||>` runs stages on all cores (rayon) and keeps the
input order. `x |*> [f, g]` runs functions at the same time and returns a tuple. Pipes bind like a method call. Stage
names have their own namespace, so a variable may be called `count`. A pipeline compiles to one loop.

**Rejected.** Method chains `.map().filter()` (two ways to do one thing). NeuraLang's other pipe operators (one
per effect). LINQ query syntax (a second grammar). Implicit parallelism (unpredictable cost).
