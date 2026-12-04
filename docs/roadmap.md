# Roadmap

No Race program runs yet. The next lots answer three questions, in order: is the promised speed real, can the compiler
manage memory alone, and do people outside the project use Race. Each lot has a stop criterion written in advance, and
lots 3 and 4 also get a firm deadline. Lot 1 cleans up the repository.

## Lot 2. The number: 2 to 3 days

No work on the compiler.

- First, the specification, the examples and `race-std` drop negative indexes computed at run time and integer
  indexes into a text, as decided.
- A `benchmarks/` folder and a `just bench` command.
- Five workloads: the pandas demo, kept as an honest negative result, and four from outside where objects, text and
  dictionaries dominate, such as `richards`, `raytrace`, `go` and `nbody` from pyperformance.
- For each: the original Python; the best version that stays in Python (NumPy, Polars, Numba, PyPy); idiomatic Rust
  written by hand; and the Rust that the specification asks for.
- Measured in the dev container, on a named machine: the loop, the whole program, the build time and the memory.

Done when the README holds the table, reproducible by one command, losing rows included.

**K1.** If the best version that stays in Python is within three times of hand-written Rust on four workloads of five,
Python developers who want speed have no reason to switch: change the first audience, or stop. If the Rust that the
specification asks for is over 1.5 times slower than idiomatic Rust on two workloads, fix its section 17 before
writing an emitter.

## Lot 3. The slice: 4 to 8 weeks

The smallest compiler that runs a `.race` file: `race run file.race`. Its C# code may be thrown away.

- The subset: functions, numbers, `bool`, `text`, lists, maps, `struct`, `enum` with `match`, `if`, `for`, `while`,
  optional values, `! E` with `try` and `fail`, text with inserted values, `print`, and reading a file.
- Memory follows three local rules: a last use moves, a parameter only read is borrowed, and a parameter changed is
  borrowed mutably; anything else is copied and counted. When rustc refuses, its message shows on the `.race` line,
  and the case is written down.
- Both ways to pass a parameter are measured: the mode inferred from the body, and the mode written in the signature.
- Tests compare what a program prints, not the bytes of its Rust.
- Thirty outside programs, from pyperformance, the Benchmarks Game and Rosetta Code, are ported line by line.

Done when at least ten golden examples run from their `.race` file and print their `stdout.txt`; at least 21 of the
30 outside programs give the right result without a change of algorithm, each refusal written down; the median time
is within 1.5 times of hand-written Rust, and at least 20 times better than Python on programs that compute; and at
least 24 of the 30 have no copy in a hot loop.

**K2.** If, at the deadline, fewer than 15 of the 30 programs compile without being restructured, or the median time
is over three times that of hand-written Rust, the memory model does not hold as designed. The ways out: reference
counting by default, with the honest promise of the speed of Go; mode words written in the signature; or stop.

## Lot 4. Outside users: about 3 months

- `use python`: Race embeds the Python that the user already has, with an untyped Python object and explicit
  conversions. A module that Python imports is not built. The accepted risk: a program loads the interpreter and its
  libraries; lot 2 measures that cost.
- A page that states the bet, shows the table of lot 2, and asks for slow Python programs.

Done when five outside Python developers each bring a slow program of their own; at least three finish a port in less
than a day with the documents alone; the ports run at least ten times faster end to end than before, tries with NumPy
or Numba included; two weeks later, at least two still use Race or ask for more; and one outside bug report or
contribution has been handled.

**K3.** If fewer than three finish, or if the common answer is "I would use Numba, Polars or PyO3": stop building, and
publish the measurements and what was learned.

## After lot 4

The public launch comes after lot 4. Everything else, from a language server to `use rust` and the features that the
specification defers, is planned again from what those five people ask for.

Other documents and the catalog of diagnostics name the phases of an earlier plan: P0 and P1, the design and the
syntax, are done, and the lots above replace P2 to P13.
