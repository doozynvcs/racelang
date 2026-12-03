# Syntax v1

For the maintainer and contributors who will rewrite the specification, the parser and the examples: the final syntax
of Race and the reasons behind it, settled theme by theme before P2. Status: applied on 2026-12-03, every section
settled with the maintainer (decision [0054](../decisions/0054-syntax-before-p2.md)) and written as the decisions
[0055](../decisions/0055-result-after-colon.md) to [0069](../decisions/0069-evaluation-order-and-classes.md): the
specification, the grammar, the parser, the formatter, the tests and the 35 examples follow them. This page keeps the
design as it was approved, in `text` blocks; the decisions and the specification say what Race is today.

## 1. Principles

1. **Python developers first, C# structure.** Statements and expressions read like Python: indentation, `and`, `or`,
   `not`, `for x in`, `content[0]`. Types and their members follow C#: `struct`, `record`, `class`, `interface`,
   inheritance, `sealed`, properties with `get` and `set`, `static`, `partial`. When the two disagree, Python wins for
   statements and expressions, C# for declaring types and members.
2. **One syntax, a rich library.** Each construct has one way to be written. The variety lives in the methods and
   properties of types (`text.length`, `text.char_at(i)`), and anyone can add helpers to an existing type (3.6).
   Conversions are always written with `as`.
3. **Built-in types are library types.** `int`, `text`, `u8` and lists are values with properties and methods, as
   `System.Int32` is in C#. They are not classes in the Race sense (one owner).
4. **Nothing is null.** An absence is a `T?` that must be handled; there is no `?.` that would skip it.
5. **Errors are values.** `fail`, `try` and `else` stay; there is no `throw` and no `catch` (section 5).
6. **Complexity on demand, no hidden cost.** The compiler picks the cheapest Rust. Every cost it cannot avoid (an
   allocation, an indirect call, a copy) is shown greyed in the editor and listed by `race check --costs`. It is not a
   warning, which would repeat at every use.
7. **Memory is said only when it matters.** Without a word, the compiler moves, lends or copies; three words state it
   explicitly (section 4).

## 2. Declarations and functions

The type of a function's result is written with `:`, as the type of a variable, a field or a parameter is. Parentheses
are always written, even without parameters.

```text
private fn schedule(principal: float, years: int is 20): Payment[]
public fn take(name: text, quantity: int): Product ! StockError
private fn save(tasks: Task[]) ! IoError
private fn main() ! Error
on_done: fn(int, text): bool
```

`! E` still follows the result type. Without parentheses, `fn tag: text` in an interface would read as a property
`tag: text`.

## 3. Types and members

### 3.1 Kinds

| Kind | Use it for | Inheritance |
|------|------------|-------------|
| `struct` | plain data, a value | none |
| `record` | data that never changes, a value | none |
| `class` | an object with an identity, one owner | one parent class, open unless `sealed` |
| `static class` | static members only, never built | none |
| `enum` | one of several variants | none |
| `interface` | members that several types provide | extends other interfaces |

### 3.2 Inheritance

Following C#: `extends` names one class, `implements` several interfaces. Classes are open by default and `sealed`
closes them. An `abstract` class cannot be built; an `abstract` method has no body and must be overridden. Only a
`virtual` or `abstract` method can be overridden, and `override` is required; `sealed override` stops further
overriding. `base.speak()` calls the parent's version. `protected` makes a member visible to the class and its
subclasses; `private protected` and `protected internal` are left out.

```text
public class Animal
    public name: text

    public virtual fn speak(): text
        return "..."

    public fn describe(): text
        return "{name} says {speak()}"

public sealed class Dog extends Animal implements Pet
    public override fn speak(): text
        return "Woof"

private fn main()
    rex is Dog(name: "Rex")                       // a Dog: direct call, no cost
    pets: Animal[] is [rex, Cat(name: "Tom")]     // an Animal: Box and indirect call, both reported
```

In Rust, a parent class becomes a trait and a struct that holds its fields, which each subclass embeds. A value used
through its own class costs nothing; a value used through a parent class is a `Box<dyn ...>`, and only `virtual`
methods are called indirectly. Decision 0021, which rejected inheritance and `sealed`, is superseded.

### 3.3 Construction

```text
public class Dog extends Animal
    public readonly breed: text

    public init(name: text, breed: text) ! PetError
        base.init(name)
        self.breed = breed

    static init
        registry = Registry.load()
```

- `init(...)` is the constructor; it may fail (`! E`). In a subclass, `base.init(...)` is its first statement.
- A `readonly` field is assigned only in `init`.
- `static init` runs once, before the first use of the type.
- A type without `init` is built from its fields: `Point(1.0, 2.0)`, `Point(x: 1.0, y: 2.0)`.
- A subclass with neither an `init` nor a field of its own is built like its parent, through as many levels as that
  holds for: `class ConfigError extends Error` with `pass`, then `ConfigError("bad file")`. One with fields of its own
  and no `init` is built from its fields, after those it inherits when no class above has an `init`. When one does, the
  nearest is called without arguments; if it needs one, the subclass must write an `init`.
- `static init` runs before the first use of the type or of any of its subclasses. It cannot use its class or a subclass
  in any way, even through another function or another class: the use would wait for it to end. Only its own static
  members that are not `lazy`, by their bare name, are allowed. `public static readonly instance: Registry is
  Registry(3)` is the way to write a single instance.
- `static fn new` disappears: each type has one way to be built.
- In an `init` only, a parameter may take a field's name: the bare name is the parameter, `self.breed` the field.
  Elsewhere a local or parameter still cannot take a member's name.

### 3.4 Properties

```text
public class Thermostat
    private celsius: float is 20.0

    public fahrenheit: float
        get
            return celsius * 1.8 + 32.0
        set(value)
            celsius = (value - 32.0) / 1.8

    public count: int is 0
        private set

    public kelvin: float is celsius + 273.15
    public lazy table: u16[256] is build()
```

- `is` gives a member its value, as it gives a variable its value. When the expression reads an instance member (a
  field, a property, a method or `self`), the member is a computed property, evaluated at each read and never assigned.
  Otherwise it is a stored field with a default value, evaluated once when the value is built. A C# field initializer
  cannot read the instance either (CS0236), so the two never mix. An `override` property is never a field: it is
  evaluated at each read, also when its expression reads no member. Assigning a computed property is an error that
  suggests a `set` block.
- `lazy` computes once, on the first read, then keeps the value.
- A `get` block replaces the short form when the computation needs statements. A `set(value)` block names its value
  explicitly. A property with `set` alone does not exist.
- `private set` under a field: readable wherever the field is visible, written only inside the type.
- `=>` is no longer used for properties: it is left to lambdas and `match` arms, with one meaning, "gives".

### 3.5 Static members

```text
public static class Units
    public const KM_PER_MILE is 1.609344
    public static readonly table: Map<text, float> is load_table()
    public static atomic requests: int is 0
    private static shared cache: Map<text, float> is {}

    public static fn to_km(miles: float): float
        return miles * KM_PER_MILE
```

- `static readonly` is read by everyone and set by its initializer or in `static init`. It costs nothing when the
  compiler can compute it; otherwise it is computed at its first use, and each read tests that, a reported cost.
- A static field that changes must be `static atomic` (integers of at most 64 bits, `bool`) or `static shared` (any
  type, changed under `lock`), with the rules of concurrency (spec 13). Rust refuses a global that changes without one
  or the other; the cost is visible where the field is declared.
- A `static class` becomes a Rust module.

### 3.6 Other members

```text
public partial class Order
    public id: int

public interface Named
    name: text
    fn greet(): text

public extend text
    public fn word_count(): int
        return split_whitespace().length
```

- `partial`: one class split across several files of a package, all parts of the same kind and visibility. In Rust,
  one struct and several `impl` blocks.
- An interface may declare properties: `name: text` is read only, with a `set` block it is also written. A Rust trait
  has no fields, so a property becomes an accessor method, which a class provides by a field or a `get`.
- `extend T` adds helpers to an existing type, like C# extension methods without the `static class` and the `this`.
  They are visible where their module is imported. In Rust, an extension trait.
- Generics are unchanged: `<T>` on types, functions and interfaces, bounds such as `<T: Ordered>`, and type arguments
  only in type positions, never in expressions (decision 0014).

## 4. Values and memory

| Written | Meaning | Rust | Cost |
|---------|---------|------|------|
| nothing | the compiler chooses | move, `&`, `&mut`, a copy or `clone` | a copy that allocates is reported |
| `copyof x` | a bitwise copy of a small value | `Copy` | free; on another type, an error that suggests `cloneof` |
| `cloneof x` | a full duplicate, of any type that allows it | `.clone()` | may allocate, reported |
| `original x` | `x` itself, never a copy | a move or `&mut` | none |

```text
b is a
c is copyof point
mut d is original grid
fill(original grid)
keep(cloneof items)
```

- A small value is what Rust copies without allocating: numbers, `bool`, `char`, and tuples, fixed arrays, structs,
  records and enums made only of those. A class is never a small value.
- `original x`: while the new name is in use, `x` cannot be used (Rust's borrowing rule, explained in Race terms).
  After its last use, `x` is usable again, with the changes made through it. When `x` is never used again, the object
  is moved.
- The words go in front of any value: an assignment, an argument, a `return`, a field. A parameter's declaration stays
  inferred from the function's body (spec 12.3).
- `.copy()` disappears: `cloneof` takes its role.

## 5. Errors

```text
public class StockError extends Error
    public readonly sku: text
    public init(sku: text)
        base.init("problem with {sku}")
        self.sku = sku

public class OutOfStock extends StockError
    public readonly left: int
    public init(sku: text, left: int)
        base.init(sku)
        self.left = left
    public override message: text is "only {left} left of {sku}"

public fn take(sku: text, count: int): Product ! StockError
    product is find(sku) else fail StockError(sku)
    if product.stock < count
        fail OutOfStock(sku, product.stock)
    return product

private fn main() ! Error
    match take("A-42", 3)
        ok => print("taken")
        err e: OutOfStock => print("{e.left} left")
        err e => print(e.message)
    config is try load("app.toml")
```

- An error is a class that extends `Error`, a class of the library with `message`, `source` (the cause, as C#'s
  `InnerException`) and `trace`. Its constructor is `init(message: text is "", source: Error? is none)`:
  `ConfigError("bad file", source: e)` gives the cause by hand, as Python's `raise ... from`. Enums are no longer error
  types: one way to write an error, the one Python and C# developers know. It allocates when the error happens, never
  when everything goes well.
- `fail X(...)` builds the error and leaves the function; `fail "text"` works in a function declared `! Error`;
  `x else fail E` replaces an absence or an error.
- `ok =>` takes no name when the value is not used. `err e` always names the error, typed as the declared error type;
  an unused `e` gives no warning. `err e: OutOfStock =>` matches one class, `:` meaning "of type" as everywhere. A
  `match` handles every error, so it ends with `err e =>`.
- `try` converts: a subclass passes where its parent is expected; an unrelated type converts through
  `public static fn from(error: ParseError): ConfigError`, the mechanism `as` already uses (spec 5.4), and `source`
  keeps the original, unless `from` gives a cause of its own.
- Each `try` that passes an error on adds its `.race` line to the trace: in Rust, a pointer to a constant, added only
  on the error path. An error that reaches the end of `main` prints:

```text
error: only 2 left of A-42
  at take (shop.race:14)
  at main (main.race:6)
caused by: ...
```

## 6. Lambdas and pipelines

```text
xs |> map(lambda x => x * 2)
pairs |> map(lambda a, b => a + b)
items |> sorted_by(lambda item: Item => item.sku)
content.lines() |> filter_map(parse)

totals is orders |> map(lambda order =>
    subtotal is order.lines |> map(lambda line => line.total) |> sum()
    return subtotal * (1.0 - order.discount)
)
```

- `lambda` starts every lambda, so the parser no longer guesses whether a `(` opens one (note 1 of the grammar).
- Parameters are written without parentheses, as in Python; each may take a type with `:`. A tuple argument is still
  unpacked into as many parameters.
- On one line, `=>` is followed by the expression the lambda gives. When `=>` ends the line, an indented block follows,
  even inside brackets, and `return` gives the value: an exception to the line joining of spec 3.4, which resumes after
  the block. The closing bracket goes on the line after the block.
- A lambda reads and modifies the variables around it; a function's name without parentheses is a function value.
- The pipelines `|>`, `||>` and `|*>` are unchanged.

## 7. Control flow and patterns

```text
if 0 <= x < 10 or 0 <= y < height
    draw(x, y)

config is load("app.toml") else return

match shape
    c: Circle => c.radius * c.radius * PI
    Point(x, 0.0) => x
    Order(status: Paid, total: t) => t
    _ => 0.0
```

- `if`, `while`, `for`, `match` and `a if c else b` are unchanged.
- Chained comparisons work as in Python: `a < b < c` is `a < b and b < c`, with `b` evaluated once. A chain goes one
  way: `<` and `<=` together, or `>` and `>=` together. `a < b > c` and `a == b == c` are errors that suggest the
  matching `and`.
- `else` also takes `return`, `break` and `continue`, as Rust's `let ... else`. It covers the idea of `is not` with
  bindings without flow typing, which decision 0008 rejected.
- A type pattern `name: Type` matches a value of that class or interface and binds it, in a `match` as in an `is`:
  `if animal is d: Dog`. It is the form of `err e: OutOfStock`, and replaces the conversion of an interface with `as`
  into an optional (spec 5.4).
- Field patterns follow construction: by position for a type built from its fields (no `init`), by name for any type,
  checking only the fields listed. Python (`case Point(x=0)`, `__match_args__`) and C# (records, `{ X: 0 }`) do the
  same.
- The warning for `x is not y` at the start of a statement stays planned for P2.

## 8. Text and collections

```text
first is content[0]
last is content[-1]
start is content[:3]
mut spaces is 0
for i in range(content.length)
    if content[i] == ' '
        spaces += 1
letters is content as char[]
```

- A text counts in characters (Unicode scalar values), as Python does: `content[i]` is a `char`, `length` the number
  of characters, `content[a:b]` the characters from `a` included to `b` excluded. This changes spec 15.3 (`length` in
  bytes) and 7.8 (slices by byte offsets). `byte_length` gives the size in bytes, `content as u8[]` the bytes.
- Rust stores text in UTF-8, where finding the i-th character means walking from the start. Python reads it directly
  because it stores 1, 2 or 4 bytes per character (PEP 393); Race keeps Rust's `String`, since any other
  representation would be converted at every exchange with a Rust or Python library.
- So the compiler avoids the quadratic loop, for a text that is a local variable or a parameter: a loop over indexes
  that reads `s[i]` becomes one pass, and `length` is computed once while the text does not change. An access it cannot
  rewrite, such as a random index inside a loop, is reported as a cost that suggests `content as char[]`, which then
  gives direct access.
- Negative indexes count from the end, as in Python: `xs[-1]`, `content[-1]`, `xs[-2:]`, on lists, arrays and text. A
  negative literal costs nothing, and neither does a variable index that the compiler proves not negative. Another
  variable index is a reported cost: nothing in many loops, 10 to 40% in some, and more in a few, such as a plain scan
  of whole numbers, about 3.5 times as long (decision [0068](../decisions/0068-text-in-characters.md)). With `i` at 0,
  `xs[i - 1]` reads the last element, as in Python. This replaces "negative indexes are not supported" (spec 7.8).
- Lists, arrays, `Map` and `Set` are otherwise unchanged.

## 9. Concurrency

Unchanged: `parallel`, `parallel for`, `||>`, `|*>`, `shared` with `lock`, and `atomic` (spec 13); every task ends
before its block. What the other sections bring: `lambda` in pipeline stages, `static shared` and `static atomic`
fields (3.5), and properties written with `is`. Python objects stay out of tasks until P5 settles free threading.

## 10. Modules

```text
module Shop.Inventory

use std.fs
use std.time.{now, Instant}
use std.time.Instant as Clock
use python numpy as np
use python numpy.ndarray
```

- `.` is the only separator. The last segment is what is imported, a module, a type or a function; the compiler knows
  which. This is the rule of Rust, Java and C#. `:` keeps its single meaning, "of type".
- `{a, b}` imports several names of one module; `as` renames one.
- There is no import of every name of a module, the `from x import *` that Python discourages: `use std.fs` imports
  the module `fs`, used as `fs.read_text(path)`.
- `module A.B` names the file's module; multi-file projects map it to a path (P2).

## What this changes

| Decision | Change |
|----------|--------|
| [0008](../decisions/0008-optionals.md) | amended: `else return`, `break`, `continue`; type patterns `name: Type` |
| [0012](../decisions/0012-stdlib-naming.md), [0023](../decisions/0023-python-ranges-and-length.md) | amended: text counts in characters; negative indexes, which 0023 rejected for their hidden branch, now cost nothing on a literal |
| [0021](../decisions/0021-struct-record-class-interface.md) | superseded: inheritance, `sealed`, `abstract`, `virtual`, `override`, `protected`, `init`, `static class`, `partial`, `extend`; `static fn new` and `.copy()` go |
| [0022](../decisions/0022-errors-fail-try-else.md) | amended: errors are classes that extend `Error`; `fail`, `try` and `else` stay |
| [0027](../decisions/0027-imports-with-colon.md) | superseded: `.` is the only separator of imports |
| [0043](../decisions/0043-is-gives-a-value.md) | amended: properties take their value with `is`; `=>` is left to lambdas and `match` arms |
| [0049](../decisions/0049-conversions-with-as.md) | amended: an interface or a parent class is narrowed with a type pattern, not with `as` |

New decisions: the result type after `:` with parentheses always written; `copyof`, `cloneof` and `original`;
`lambda` and its block form; chained comparisons; static fields that change are `atomic` or `shared`.

Sections of [the specification](../spec/race-v0.md) to rewrite: 2.3 (keywords), 3.4 (line joining), 4 (functions,
imports, visibility), 5.4 (conversions), 6.3, 7.3, 7.7 to 7.11, 9, 10, 11, 12, 15.3 and 17 (lowering to Rust); the
grammar, the parser, the formatter, `tests/errors`, the catalog of diagnostics in both languages, RaceDoc where it
names members, and the examples, which `samples/` replaces.

## Approaches

Three ways to apply this syntax to the repository were weighed:

- **Specification, then samples, then code**, in the order of roadmap rule 3. Each step has a reference, but for weeks
  the parser reads no example, so CI is red or tests are switched off.
- **Vertical slices, one decision at a time** (chosen). Each decision crosses the whole stack in one commit: the
  decision, the specification, the grammar, the parser, the formatter, `tests/errors`, the diagnostics in both
  languages, and the 35 current examples converted. CI stays green at every commit, and the examples act as a safety
  net: a change of syntax alone leaves their expected Rust unchanged, so the golden tests check the conversion; only a
  change of meaning (errors as classes, inheritance) changes their expected Rust, as its decision allows.
- **The parser first, in one block**, then the specification and the decisions: the fastest way to see code, but one
  huge commit, and a specification that trails the code.

After the syntax come, in order: new examples in `samples/` written in this syntax, which replace `examples/`; the
highlighting (a TextMate grammar, the files GitHub Linguist asks for, colored excerpts in the errors of `race`); then
P2.

## Calls made while writing

- `Error` is a class that can be built, like C#'s `Exception`, rather than `abstract`: `fail "text"` builds an `Error`
  with that message.
- A `match` on a result is complete when it ends with `err e =>` or with `err e: E` where `E` is the declared error
  type.
- `struct`, `record` and `class` may declare an `init`; `Type(...)` calls it, and a type without one is built from its
  fields. Generic arguments still come from the context: `window: RingBuffer<float> is RingBuffer(5)`.
- A visibility may precede `set` in the block form too: `private set(value)`.
- An interface extends others with `extends`: `public interface Pet extends Named, Fed`.
- `content.char_at(i)` gives a `char?`, `none` out of range, beside `content[i]`, which panics there: the pair
  `map.get(key)` and `map[key]` already makes.
- `return` inside a lambda's block leaves the lambda, not the enclosing function.
- Library errors (`IoError`, `PyError`) are classes that extend `Error`.

## Left to the builder

- The exact Rust of a class hierarchy (trait and embedded struct, `Box<dyn ...>` with `Send` and `Sync` in tasks), of
  `cloneof` on such a value, and of the trace of errors: written in [spec 17](../spec/race-v0.md#17-lowering-to-rust),
  rules 32 to 46, which say what was compiled and run. They change this page on these points, each an error of P2 where
  it refuses code:
  - through a parent class, a field and an inherited method cost an indirect call too, not only a `virtual` method; and
    so does a generic method or a generator that reaches a `virtual` member, on an object of its own class (3.2);
  - through a parent class, and in a method that reaches a `virtual` member, the object counts as one piece: a `for`
    over one of its fields cannot change another, and a text or an element lent from it cannot stay in use while it
    changes (3.2);
  - a `virtual` method has no type parameter of its own (3.2); a class is never more visible than its parent;
  - an `init` reaches no `virtual` member and does not pass `self` on, since the subclass is not built yet (3.3);
  - an error is one box in Rust, the same type for every class: Race knows which errors a function gives, Rust does not
    (5). It cannot be duplicated with `cloneof`, since its cause may not allow it, and it can always cross tasks, so it
    holds no Python object;
  - a `fail` starts the trace, as the example of section 5 prints, and each `try` adds to it, `! PyError` included;
  - a `static init` that uses its class or a subclass in any way is refused, since it would wait for itself (3.3); C#
    allows it. So are a static or `lazy` value that needs itself, and one that runs a `||>` or a `parallel for` when
    tasks use it;
  - an index or an argument may change the object, but not the very thing that the line reads: `tokens[advance()]` is
    accepted when `advance` does not change `tokens`, and `print("{name} rolls {roll()}")` when `roll` does not change
    `name`; `name.replace("a", rename())` and `put(title, rename(title))` are refused when `rename` changes the text
    (4);
  - a type pattern names a generic class only where the type of the value gives its arguments (7);
  - a Race library that Rust code uses needs the crate `race-std`, which holds the class `Error`, published beside it.
- Extending a class from another package (P11). What the reviews found that it must settle: which methods may change the
  object when an override elsewhere is unknown, and what such an override may do with its parameters; how a subclass
  prints and is built when its parent has `private` fields; a class without a `virtual` member, which cannot be stored
  as its parent; `cloneof` through a parent, which every subclass must then allow; a type pattern on a class that the
  parent's package does not know; whether such objects can always cross tasks; what `protected` becomes; an interface
  that another package implements, or narrows with a type pattern.
- The layout rule that reopens indentation after `=>` inside brackets, and how the formatter writes it.
- The loops over indexes that read text, the words of each cost, and the indexes that the compiler proves not negative:
  written in spec 17, rules 12 and 47.
