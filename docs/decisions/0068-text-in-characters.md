# 0068. A text counts in characters, and negative indexes count from the end

Date: 2026-12-03. Status: accepted (before P2). Amends [0012](0012-stdlib-naming.md), whose `length` of a text counted
bytes, and [0023](0023-python-ranges-and-length.md), which rejected negative indexes.

**Context.** [Syntax v1](../design/syntax.md) (sections 3.5 and 8, decision [0054](0054-syntax-before-p2.md)): a Python
developer reads `content[0]` as a character and `xs[-1]` as the last element. Race counted the bytes of a text, stopped
the program on a slice that cut a character, and had no negative index. Nothing said what a static field may do.

**Decision.**

- A text counts in characters (Unicode scalar values). `content[i]` is a `char`, `length` the number of characters, and
  `content[a:b]` a text. `byte_length` is the number of bytes, and `content as u8[]` the bytes. `content.char_at(i)` is
  a `char?`, `none` out of range.
- A negative index or bound counts from the end, on lists, arrays and texts, to read, to change and to slice. `insert`
  and `remove` follow. Out of range, the program stops and shows the index and the length. A bound may be the length.
- A static field that changes is `static atomic` or `static shared`. `static readonly` never changes after its first
  value.

In Rust (spec 17, rules 2, 12, 15, 17 and 47), a text stays UTF-8. A loop over the positions of a text becomes one pass,
and a walk that a loop repeats is a reported cost that suggests `content as char[]`. An index that the compiler proves
not negative stays `xs[i as usize]`. The others go through the crate `race-std`, whose first test is the same.

**The trap.** With `i` at 0, `xs[i - 1]` reads the last element, as in Python. The program does not stop.

**The cost, measured.** Nanoseconds for one index, `xs[i as usize]` then `race_std::item(&xs, i)`. Release build with
overflow checks, AMD Ryzen 5 5500H: Rust 1.100.1 on Linux (a container), Rust 1.96.1 on Windows. Noise is 2 to 4%.

| Loop | Linux | Windows |
|------|-------|---------|
| one index per turn, read at random places | 0.76, 0.76 | 0.76, 0.75 |
| a literal, `xs[xs.length - 1]` then `xs[-1]` | 0.57, 0.55 | 0.57, 0.56 |
| the loop of example 17 | 0.52, 0.51 | 0.57, 0.65 to 0.78 (+13% to +37%) |
| the same index read, then written (example 20) | 0.79, 0.86 (+9%) | 0.78, 0.90 (+16%) |
| two indexes per turn (a product of matrices) | 0.66, 0.73 (+10%) | 0.66, 0.73 (+11%) |
| a plain scan of whole numbers | 0.07, 0.24 (3.5 times) | 0.07, 0.24 (3.4 times) |

- Nine versions of the helper were tried, and none is free in every loop. Today a test that fails stops the program, so
  after it the optimizer knows that the index is good: it drops other tests, and reads several elements at once. A
  negative index must go on instead, and that knowledge is lost. In the scan, all nine take about twice the time or
  more.
- The version kept holds one `unsafe` line, a promise to the optimizer. Without it, a change at random places is 13%
  slower on Linux, example 20 23%, and the matrices 45%.
- So the proof is what keeps a loop fast: of the 35 examples, only three indexes need the helper, in 09 and 20.

**Chosen by the maintainer** (2026-12-03): a negative variable index as in Python, with the helper and its `unsafe`
line. An index that is not proven is a reported cost, which says how to avoid it.

**Rejected.** A text stored as 1, 2 or 4 bytes per character, as in Python: it would be converted at each exchange with
a Rust or Python library. Slices that shorten in silence, as in Python: they hide a wrong bound. The sign tested before
the length, or without a branch: 13% and 37% slower in the loop of example 35. Negative literals only: `xs[i]` would
then differ from `xs[-1]` when `i` is `-1`. The helper without `unsafe`: the numbers above.
