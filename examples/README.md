# Golden examples

For readers who learn Race from programs, and for the tests of the compiler: thirty-five Race programs, each with the
Rust crate the compiler must generate for it, written by hand (`expected/`), and what that crate prints
(`expected/stdout.txt`). Together with the [specification](../docs/spec/race-v0.md) they define Race v0. Layout and
checks are described in [section 19 of the spec](../docs/spec/race-v0.md#19-golden-examples).

| # | Example | Field | Shows |
|---|---------|-------|-------|
| 01 | [hello](01-hello/main.race) | basics | variables (`is`), `const`, functions, interpolation |
| 02 | [fizzbuzz](02-fizzbuzz/main.race) | basics | `range`, tuple and literal patterns, `a if c else b` |
| 03 | [primes-sieve](03-primes-sieve/main.race) | performance | tight loops over `bool[]`, `std.time`, `.last else 0` |
| 04 | [word-frequency](04-word-frequency/main.race) | text processing | files, `Map` counting, `sorted_by` on several keys, `try` |
| 05 | [invoice](05-invoice/main.race) | business apps | a class, structs with properties and default fields, `match` property |
| 06 | [loan-amortization](06-loan-amortization/main.race) | finance | `record`, `**`, named and default arguments, format specs |
| 07 | [config-parser](07-config-parser/main.race) | backend | error classes, `fail`, `try`, `else fail`, multi-line text |
| 08 | [csv-sales-report](08-csv-sales-report/main.race) | data / ETL | validation, aggregation, `is some` with `and`, `parallel` block |
| 09 | [log-analyzer](09-log-analyzer/main.race) | operations | `range` patterns, `filter_map`, percentiles, `else if` |
| 10 | [cli-todo](10-cli-todo/main.race) | command-line tools | arguments, enums with data, slices, `fail "message"` |
| 11 | [order-state-machine](11-order-state-machine/main.race) | e-commerce | a class that owns its state, guards, or-patterns, error classes, `ok`/`err` |
| 12 | [inventory](12-inventory/main.race) | retail | a library: `module`, `public`, full RaceDoc compiled to doctests, `decimal`, `else fail` |
| 13 | [sensor-fleet](13-sensor-fleet/main.race) | industrial IoT | `interface`, default methods, `\|\|>`, `parallel for`, `shared` + `lock`, `atomic` |
| 14 | [ring-buffer](14-ring-buffer/main.race) | telemetry | generic class, `readonly`, `init`, slices |
| 15 | [modbus-crc](15-modbus-crc/main.race) | industrial protocols | `u8`/`u16`, bit operations, `static lazy` table, `T[N]`, `assert` |
| 16 | [pid-controller](16-pid-controller/main.race) | control systems | classes whose methods change their state, anti-windup |
| 17 | [heat-diffusion](17-heat-diffusion/main.race) | simulation | flat grids, value copies, tuple swap, `range` with a step |
| 18 | [orbit-simulation](18-orbit-simulation/main.race) | physics | vector `record`, updating list elements in a loop |
| 19 | [linear-regression](19-linear-regression/main.race) | data science | `zip` and `sum` stages, lambdas on tuples |
| 20 | [kmeans](20-kmeans/main.race) | machine learning | tuples, `break`, sibling scopes |
| 21 | [monte-carlo-var](21-monte-carlo-var/main.race) | risk management | own random generator, a million samples spread over cores with `\|\|> flat_map` |
| 22 | [order-book](22-order-book/main.race) | trading | functions that modify their parameters, private methods |
| 23 | [dijkstra-routing](23-dijkstra-routing/main.race) | logistics | graphs, `Set`, `while ... is some`, `match` on an optional |
| 24 | [task-scheduler](24-task-scheduler/main.race) | DevOps | topological sort, cycle errors, `err e: Cycle` |
| 25 | [rate-limiter](25-rate-limiter/main.race) | APIs | token buckets, private fields, `init`, named arguments |
| 26 | [image-blur](26-image-blur/main.race) | image processing | `u8[]` buffers, binary files, nested conditionals |
| 27 | [oee-report](27-oee-report/main.race) | manufacturing | record properties, functions as values, `\|*>` fan-out, Markdown template |
| 28 | [pandas-best-trade](28-pandas-best-trade/main.race) | **Python demo** | `use python pandas`, `try`, compare with `original.py` |
| 29 | [numpy-fft](29-numpy-fft/main.race) | signal processing | `use python numpy`, submodules |
| 30 | [matplotlib-chart](30-matplotlib-chart/main.race) | reporting | `use python matplotlib.pyplot`, keyword arguments |
| 31 | [fibonacci-generator](31-fibonacci-generator/main.race) | basics | a generator: `yield`, `Iterator<int>`, an endless sequence read with `take` and `for` |
| 32 | [order-batches](32-order-batches/main.race) | logistics | a generator with parameters, yielding slices |
| 33 | [command-history](33-command-history/main.race) | command-line tools | a class that implements `Iterable`, read by `for` and pipelines |
| 34 | [signup-checks](34-signup-checks/main.race) | web forms | regular expression literals, a flag, captures, `replace` |
| 35 | [anagram](35-anagram/main.race) | algorithms | a Python function rewritten line for line: `T[N]`, bytes, `zip`, `all`, compare with `original.py` |

Run an example's expected Rust from its folder, where its data files are:

```text
cd examples/08-csv-sales-report
cargo run --manifest-path expected/Cargo.toml
```

It prints what `expected/stdout.txt` holds. A program that reads the clock prints how long it ran: there, the number of
milliseconds is `<elapsed>`.

The examples that can fail, or that need its indexes or its text, depend on [race-std](../packages/race-std/), the Rust
side of the Race library. Check every expected crate at once, then run the doc examples and the tests of `race-std`, as
the test suite does. The programs that call Python have no doc example: without them, the doc examples need no Python
library to link.

```text
cd examples
RUSTFLAGS="-D warnings" cargo check --workspace
cargo test --workspace --doc --exclude pandas-best-trade --exclude numpy-fft --exclude matplotlib-chart
cargo test --package race-std
```

The test suite then builds every program once and runs each one in a temporary folder, with a copy of the data files
that it reads, and compares what it prints with `expected/stdout.txt`; `just update-expected` rewrites those files. The
programs that call Python run only where `CARTABLE_PYTHON_EXAMPLES=1`: they need the CPython of `.python-version` as a
library, with numpy, pandas and matplotlib. Elsewhere the tests report them as skipped.
