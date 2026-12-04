# Functions and lambdas

A function writes its result after `:`, as a variable writes its type, and its error after `!`:
`fn take(name: text): Product ! StockError`. Its parameters are always in parentheses, even when there are none,
`fn main()`; without them, `fn tag: text` in an interface would read as a property.

Every lambda starts with `lambda`, so it reads as what it is: `lambda a, b => a + b`. Its parameters have no
parentheses, and its body is one expression. Inside brackets, a `=>` that ends its line opens a block instead, in which
`return` leaves the lambda only.

A function whose result is `Iterator<T>` and whose body uses `yield` is a generator: calling it runs nothing, and each
value is computed when it is read, so an endless sequence works. A generator becomes a state machine in Rust, as in C#.

**Rejected.** `->` beside `:`: two ways to write a type. `x => e`: the parser would read up to the `=>` before knowing
that a lambda has started. `lambda (a, b) => e`: it reads as one tuple parameter. A closing word or braces after a
lambda's block: a second kind of block. Computing a generator's whole list first: an endless sequence would hang, and
changing it later would change what programs do. Generators through `async` and the `genawaiter` crate: an unmaintained
dependency, and a cost per value.

Replaces: 0033, 0055, 0057, 0059.
