# Diagnostics

<!-- Written by tests/Race.Syntax.Tests/Diagnostics/DiagnosticReferenceTests.cs from DiagnosticCatalog and Resources/Explanations.resx: change those, then run `just update-expected`. -->

Every error and warning of Race has a stable code, `RACECCSSEEE`: two digits of category, two of subcategory and three
of element (decision 0042). A code never changes and is never given to another diagnostic, and `race explain <code>`
shows its explanation in your language. A planned entry belongs to a later phase: Race does not report it yet. A
category without entries keeps its number for its phase.

| Category | Name | Phase | Entries |
|---|---|---|---|
| `RACE01` | The command line | P1 | 7 |
| `RACE02` | Project configuration (race.toml, race.lock) | P4 | 0 |
| `RACE03` | Files | P1 | 2 |
| `RACE04` | Lexical structure | P1 | 16 |
| `RACE05` | Indentation and line joining | P1 | 6 |
| `RACE06` | Syntax | P1 | 31 |
| `RACE07` | RaceDoc | P2 | 17 |
| `RACE08` | Formatting | P1 | 0 |
| `RACE09` | Names, scopes, modules and visibility | P2 | 0 |
| `RACE10` | Types and inference | P2 | 0 |
| `RACE11` | Semantics and control flow | P2 | 0 |
| `RACE12` | Ownership and copies | P2 | 1 |
| `RACE13` | Concurrency | P2 | 0 |
| `RACE14` | Style and conventions | P2 | 0 |
| `RACE15` | Rust generation | P3 | 0 |
| `RACE16` | Errors of rustc and cargo | P3 | 0 |
| `RACE17` | The embedded toolchain | P3 | 0 |
| `RACE18` | Python interop | P5 | 0 |
| `RACE19` | Rust interop (use rust) | P8 | 0 |
| `RACE20` | Lua interop, reserved | later | 0 |
| `RACE21` | JavaScript interop with Bun, reserved | later | 0 |
| `RACE22` | Packages and dependencies | P5 | 0 |
| `RACE23` | Build, packaging and release | P4 | 0 |
| `RACE24` | Running Race programs | P3 | 0 |
| `RACE25` | Languages and resources | P1 | 0 |
| `RACE99` | Bugs in race | P1 | 1 |

## RACE01 The command line

### RACE0101 Commands, options and arguments

#### RACE0101001 `unknown-command`

Severity: error. Status: implemented (P1).

The first word after race names a command, and race has no command by that name. `race --help` lists the commands; the
others arrive in later phases (P4).

Wrong:

```sh
race build
```

Right:

```sh
race fmt
```

#### RACE0101002 `unknown-option`

Severity: error. Status: implemented (P1).

An argument that starts with `-` is an option, and this command has none by that name. `race <command> --help` lists the
options of a command.

Wrong:

```sh
race fmt --fix
```

Right:

```sh
race fmt --check
```

#### RACE0101003 `unknown-language`

Severity: error. Status: implemented (P1).

`--lang` chooses the language of the messages among those Race speaks: `en` and `fr`. Without it, race speaks the
language of the system, or English.

Wrong:

```sh
race --lang de --help
```

Right:

```sh
race --lang fr --help
```

#### RACE0101004 `invalid-command-line`

Severity: error. Status: implemented (P1).

The command line does not fit what the command accepts: an option without its value, or too many arguments. The message
says what is missing; `race <command> --help` shows the form.

Wrong:

```sh
race --lang
```

Right:

```sh
race --lang fr --help
```

#### RACE0101005 `unknown-diagnostic`

Severity: error. Status: implemented (P1).

`race explain` takes the code of a diagnostic, such as `RACE0605001`, or its name, such as `declare-with-is`.
docs/diagnostics.md lists every code.

Wrong:

```sh
race explain RACE0000000
```

Right:

```sh
race explain RACE0605001
```

### RACE0102 Paths

#### RACE0102001 `no-such-path`

Severity: error. Status: implemented (P1).

A path on the command line names no file and no folder. A relative path starts from the current folder.

Wrong:

```sh
race fmt srcs
```

Right:

```sh
race fmt src
```

#### RACE0102002 `not-race-file`

Severity: error. Status: implemented (P1).

A file named on the command line would be read, and maybe rewritten, as Race, but it does not end with `.race`. race
refuses it rather than change a file of another language.

Wrong:

```sh
race fmt notes.txt
```

Right:

```sh
race fmt main.race
```

## RACE03 Files

### RACE0301 Reading and writing

#### RACE0301001 `file-access`

Severity: error. Status: implemented (P1).

race could not read or write a file: it may lack the permission, or another program may hold the file. The file is left
as it was; the message gives the reason of the system.

#### RACE0301002 `file-not-utf8`

Severity: error. Status: implemented (P1).

Every Race source is UTF-8 text. This file has bytes that are not UTF-8, so race leaves it alone rather than replace
them. Save the file as UTF-8 in your editor.

## RACE04 Lexical structure

### RACE0401 Names

#### RACE0401001 `non-ascii-name`

Severity: error. Status: implemented (P1).

In Race v0, a name uses only ASCII letters, digits and `_`, because the Rust that Race generates must use it too. Any
letter is fine inside text and comments.

Wrong:

```race
café is 1
```

Right:

```race
cafe is 1
```

### RACE0402 Numbers

#### RACE0402001 `invalid-number`

Severity: error. Status: implemented (P1).

A number has digits of its base, with `_` only between two digits to group them: `1_000_000`, `0xFF`, `0b1010`, `0o755`.

Wrong:

```race
limit is 1__000
```

Right:

```race
limit is 1_000
```

#### RACE0402002 `float-without-fraction`

Severity: error. Status: implemented (P1).

A floating-point number has digits on both sides of its point, so that `1.` never reads like the start of a method call.
Write `1.0`.

Wrong:

```race
rate is 1.
```

Right:

```race
rate is 1.0
```

#### RACE0402003 `number-suffix`

Severity: error. Status: implemented (P1).

A number has no type suffix: its type comes from the context, or from a conversion such as `u8(10)`.

Wrong:

```race
size is 10u8
```

Right:

```race
size is u8(10)
```

### RACE0403 Characters and text

#### RACE0403001 `unterminated-char`

Severity: error. Status: implemented (P1).

A character literal is one character between single quotes: `'a'`. The closing quote is missing on its line.

Wrong:

```race
letter is 'a
```

Right:

```race
letter is 'a'
```

#### RACE0403002 `invalid-char`

Severity: error. Status: implemented (P1).

A character literal holds exactly one character. For several characters, or none, write text between double quotes.

Wrong:

```race
word is 'ab'
```

Right:

```race
word is "ab"
```

#### RACE0403003 `invalid-escape`

Severity: error. Status: implemented (P1).

A backslash in text starts an escape: `\n`, `\r`, `\t`, `\0`, `\\`, `\"`, `\'` or `\u{20AC}`. To write a backslash
itself, double it.

Wrong:

```race
path is "\q"
```

Right:

```race
path is "\\q"
```

#### RACE0403004 `unterminated-text`

Severity: error. Status: implemented (P1).

Text ends with its closing quote on its own line. For text over several lines, use `"""`.

Wrong:

```race
print("Hello)
```

Right:

```race
print("Hello")
```

#### RACE0403005 `multiline-text-opening`

Severity: error. Status: implemented (P1).

Multi-line text starts on the line after its opening `"""`: nothing may follow `"""` on its line.

Wrong:

```race
report is """Total
    """
```

Right:

```race
report is """
    Total
    """
```

#### RACE0403006 `multiline-text-closing`

Severity: error. Status: implemented (P1).

The closing `"""` stands alone on its line, because its indentation is removed from every line of the text.

Wrong:

```race
report is """
    Total"""
```

Right:

```race
report is """
    Total
    """
```

#### RACE0403007 `multiline-text-indentation`

Severity: error. Status: implemented (P1).

The indentation of the closing `"""` is removed from every line of the text, so no line may be indented less than it.

Wrong:

```race
report is """
  Total
    """
```

Right:

```race
report is """
    Total
    """
```

#### RACE0403008 `lone-brace`

Severity: error. Status: implemented (P1).

In text, `{` opens a hole and `}` closes it. A brace that belongs to the text is doubled: `{{` and `}}`.

Wrong:

```race
print("a } b")
```

Right:

```race
print("a }} b")
```

#### RACE0403009 `unclosed-hole`

Severity: error. Status: implemented (P1).

A hole of text, `{expression}`, ends with `}` on the same line. A brace that belongs to the text is doubled: `{{`.

Wrong:

```race
print("Total: {total")
```

Right:

```race
print("Total: {total}")
```

#### RACE0403010 `invalid-format-spec`

Severity: error. Status: implemented (P1).

A format after the `:` of a hole follows Rust: `[[fill]align][sign][#][0][width][.precision][type]`. The type comes from
the value, so Python's `f`, `d` and `s` are not needed.

Wrong:

```race
print("{price:.2f}")
```

Right:

```race
print("{price:.2}")
```

### RACE0404 Characters that start nothing

#### RACE0404001 `unexpected-character`

Severity: error. Status: implemented (P1).

This character starts no name, number, operator or text. Race has no `;`, no `\` to continue a line, and its comments
start with `//`.

Wrong:

```race
total is 1;
```

Right:

```race
total is 1
```

#### RACE0404002 `text-direction`

Severity: error. Status: implemented (P1).

Some Unicode characters change the direction of the text around them (U+202A to U+202E, U+2066 to U+2069). In a comment
or a literal, they can make an editor show code in another order than the one the compiler reads (Trojan Source). Remove
them; text that needs one writes its escape, such as `\u{202E}`.

Right:

```race
mark is "\u{202E}"
```

## RACE05 Indentation and line joining

### RACE0501 Indentation

#### RACE0501001 `tab-indentation`

Severity: error. Status: implemented (P1).

Race indents with spaces only, 4 per level, so that every editor shows the same blocks. Replace the tabs of the
indentation with spaces; `race fmt` keeps them right afterwards.

#### RACE0501002 `misaligned-dedent`

Severity: error. Status: implemented (P1).

A line that ends a block goes back to the indentation of a block around it. This one stops between two levels.

Wrong:

```race
if ready
    go()
  stop()
```

Right:

```race
if ready
    go()
stop()
```

#### RACE0501003 `unexpected-indentation`

Severity: error. Status: implemented (P1).

A line is indented deeper only to start the block of the line above, such as an `if` or a `fn`. Here the line above
starts no block.

Wrong:

```race
total is 1
    print(total)
```

Right:

```race
total is 1
print(total)
```

#### RACE0501004 `expected-block`

Severity: error. Status: implemented (P1).

A line such as `if`, `for` or `fn` is followed by its block, indented one level deeper. An empty block holds `pass`.

Wrong:

```race
if ready
go()
```

Right:

```race
if ready
    go()
```

### RACE0502 Line joining

#### RACE0502001 `continuation-indentation`

Severity: error. Status: implemented (P1).

A line that starts with `.`, `|>`, `||>` or `|*>` continues the line above, and is indented deeper than it so that the
reader sees it belongs there.

Wrong:

```race
names is people
|> map(p => p.name)
```

Right:

```race
names is people
    |> map(p => p.name)
```

#### RACE0502002 `unclosed-bracket`

Severity: error. Status: implemented (P1).

A `(`, `[` or `{` is closed before the next statement starts. Race closes it there to read on, and points at the bracket
that was left open.

Wrong:

```race
print(max(1, 2)
```

Right:

```race
print(max(1, 2))
```

## RACE06 Syntax

### RACE0601 Tokens and separators

#### RACE0601001 `expected-token`

Severity: error. Status: implemented (P1).

The grammar needs a precise word or symbol here, which the message names. Add it, or check the line above.

Wrong:

```race
for x
    pass
```

Right:

```race
for x in xs
    pass
```

#### RACE0601002 `unexpected-token`

Severity: error. Status: implemented (P1).

The statement is complete, and something else follows it on the line. Race has one statement per line.

Wrong:

```race
total is 1 2
```

Right:

```race
total is 1 + 2
```

#### RACE0601003 `missing-comma`

Severity: error. Status: implemented (P1).

Two elements of a list, of arguments or of parameters follow each other without the `,` between them.

Wrong:

```race
print(a b)
```

Right:

```race
print(a, b)
```

### RACE0602 Expressions

#### RACE0602001 `expected-expression`

Severity: error. Status: implemented (P1).

A value is needed here: a literal, a name, a call, an operation. The message says what was found instead.

Wrong:

```race
total is 1 +
```

Right:

```race
total is 1 + 2
```

#### RACE0602002 `conditional-without-then`

Severity: error. Status: implemented (P1).

A conditional value reads `if condition then a else b`. An `if` that starts a block is a statement of its own.

Wrong:

```race
size is if big 2 else 1
```

Right:

```race
size is if big then 2 else 1
```

#### RACE0602003 `conditional-without-else`

Severity: error. Status: implemented (P1).

A conditional value has both branches: a value for each case. Add `else` and the value to use when the condition is
false.

Wrong:

```race
size is if big then 2
```

Right:

```race
size is if big then 2 else 1
```

#### RACE0602004 `chained-comparison`

Severity: error. Status: implemented (P1).

Race does not chain comparisons: `0 <= x < 10` would compare a `bool` with `10`. Join two comparisons with `and`.

Wrong:

```race
if 0 <= x < 10
    pass
```

Right:

```race
if 0 <= x and x < 10
    pass
```

### RACE0603 Declarations and types

#### RACE0603001 `expected-declaration`

Severity: error. Status: implemented (P1).

A file holds `module` and `use` lines, then declarations: functions, types, constants. Statements belong inside a
function.

Wrong:

```race
1 + 2
```

Right:

```race
private const THREE = 1 + 2
```

#### RACE0603002 `missing-visibility`

Severity: error. Status: implemented (P1).

Every declaration states who may use it, `private`, `internal` or `public`, because Race has no default visibility: the
choice is made, never assumed.

Wrong:

```race
fn main
    pass
```

Right:

```race
private fn main
    pass
```

#### RACE0603003 `code-outside-function`

Severity: error. Status: implemented (P1).

Statements run inside a function. A program starts with `private fn main`, which holds the statements to run.

Wrong:

```race
print(1)
```

Right:

```race
private fn main
    print(1)
```

#### RACE0603004 `expected-type`

Severity: error. Status: implemented (P1).

A type is needed here, after a `:` or in a signature: `int`, `text`, `Product`, `int[]`, `text?`.

Wrong:

```race
private fn square(x: ) -> int
    return x * x
```

Right:

```race
private fn square(x: int) -> int
    return x * x
```

#### RACE0603005 `reserved-word`

Severity: error. Status: implemented (P1).

`async`, `await`, `partial`, `spawn` and `unsafe` are reserved for later versions of Race, so a program written today
keeps working then. Choose another name.

Wrong:

```race
spawn is 1
```

Right:

```race
spawned is 1
```

### RACE0604 Statements and patterns

#### RACE0604001 `expected-pattern`

Severity: error. Status: implemented (P1).

A pattern is needed here: a value, a name, `_`, a variant such as `Done(id)`, or `some v`.

Wrong:

```race
match code
    => print(code)
```

Right:

```race
match code
    _ => print(code)
```

#### RACE0604002 `expected-arrow`

Severity: error. Status: implemented (P1).

A `match` arm is a pattern, then `=>` and what to do on the same line, or a block below it.

Wrong:

```race
match code
    404 print("lost")
```

Right:

```race
match code
    404 => print("lost")
```

#### RACE0604003 `else-without-if`

Severity: error. Status: implemented (P1).

An `else` continues the `if` just above it, at the same indentation. Line it up with its `if`, or remove it.

Wrong:

```race
print(0)
else
    print(1)
```

Right:

```race
if ready
    print(0)
else
    print(1)
```

### RACE0605 Habits of other languages

#### RACE0605001 `declare-with-is`

Severity: error. Status: implemented (P1).

Race declares a name with `is` and changes the value of a `mut` name with `=`, so a declaration and a change never look
alike.

Wrong:

```race
total: float = 0.0
```

Right:

```race
total: float is 0.0
```

#### RACE0605002 `let-and-var`

Severity: error. Status: implemented (P1).

Race declares a name without a keyword: `total is 0`, or `mut total is 0` for a name whose value changes.

Wrong:

```race
let total = 0
```

Right:

```race
total is 0
```

#### RACE0605003 `no-def`

Severity: error. Status: implemented (P1).

Race declares a name with `name is value`; the `def name as value` of earlier documents is gone.

Wrong:

```race
def total as 0
```

Right:

```race
total is 0
```

#### RACE0605004 `python-def`

Severity: error. Status: implemented (P1).

Race declares a function with `fn`, its visibility, and the type of each parameter, without a `:` at the end of the
line.

Wrong:

```race
def greet(name):
    pass
```

Right:

```race
private fn greet(name: text)
    pass
```

#### RACE0605005 `python-import`

Severity: error. Status: implemented (P1).

Race imports with `use`: `use python pandas as pd` for a Python package, `use std:math` for the standard library.

Wrong:

```race
import pandas as pd
```

Right:

```race
use python pandas as pd
```

#### RACE0605006 `python-lambda`

Severity: error. Status: implemented (P1).

A function value is written `x => expression`, without `lambda`, and `(a, b) => a + b` for several parameters.

Wrong:

```race
xs |> map(lambda x: x * 2)
```

Right:

```race
xs |> map(x => x * 2)
```

#### RACE0605007 `f-string`

Severity: error. Status: implemented (P1).

Every text is interpolated in Race: `"Total: {total}"` needs no `f` before its quote.

Wrong:

```race
print(f"Total: {total}")
```

Right:

```race
print("Total: {total}")
```

#### RACE0605008 `elif`

Severity: error. Status: implemented (P1).

Race writes `else if`, not `elif`.

Wrong:

```race
if x < 0
    print(1)
elif x > 0
    print(2)
```

Right:

```race
if x < 0
    print(1)
else if x > 0
    print(2)
```

#### RACE0605009 `use-and`

Severity: error. Status: implemented (P1).

Race writes the logical operators as words: `and`, not `&&`.

Wrong:

```race
if a && b
    pass
```

Right:

```race
if a and b
    pass
```

#### RACE0605010 `use-or`

Severity: error. Status: implemented (P1).

Race writes the logical operators as words: `or`, not `||`.

Wrong:

```race
if a || b
    pass
```

Right:

```race
if a or b
    pass
```

#### RACE0605011 `use-not`

Severity: error. Status: implemented (P1).

Race writes the logical operators as words: `not x`, not `!x`.

Wrong:

```race
if !done
    pass
```

Right:

```race
if not done
    pass
```

#### RACE0605012 `named-argument-equals`

Severity: error. Status: implemented (P1).

A named argument is written with `:`, `port: 9000`, as a field is; `=` only changes a variable.

Wrong:

```race
connect(port=9000)
```

Right:

```race
connect(port: 9000)
```

#### RACE0605013 `header-colon`

Severity: error. Status: implemented (P1).

A block starts with its indentation: the first line of an `if`, a `for` or a `fn` needs no `:` at its end.

Wrong:

```race
for n in range(3):
    print(n)
```

Right:

```race
for n in range(3)
    print(n)
```

#### RACE0605014 `braces-block`

Severity: error. Status: implemented (P1).

Race marks blocks by indentation, not braces: remove `{` and `}`, and indent the lines of the block by 4 spaces.

Wrong:

```race
if ready {
    go()
}
```

Right:

```race
if ready
    go()
```

#### RACE0605015 `equals-in-condition`

Severity: error. Status: implemented (P1).

`=` changes the value of a variable, in a statement of its own. To compare two values, write `==`.

Wrong:

```race
if x = 1
    pass
```

Right:

```race
if x == 1
    pass
```

#### RACE0605016 `inheritance`

Severity: error. Status: implemented (P1).

Race has no inheritance: types share behavior through interfaces, `implements`, and share data by holding values of
other types.

Wrong:

```race
private class Circle(Shape)
    pass
```

Right:

```race
private class Circle implements Shape
    pass
```

## RACE07 RaceDoc

### RACE0701 Where doc comments go

#### RACE0701001 `missing-doc`

Severity: warning. Status: planned (P2).

A `public` item or member has no doc comment (racedoc.md, section 6).

#### RACE0701002 `misplaced-doc`

Severity: error. Status: planned (P2).

A doc comment documents nothing, or `@example setup` is outside the module comment.

#### RACE0701003 `empty-summary`

Severity: warning. Status: planned (P2).

A doc comment starts with a tag, without its summary sentence.

### RACE0702 Tags

#### RACE0702001 `missing-param-doc`

Severity: error. Status: planned (P2).

A documented function or variant does not document every parameter or field.

#### RACE0702002 `unknown-param`

Severity: error. Status: planned (P2).

`@param` names a parameter or a field that does not exist.

#### RACE0702003 `duplicate-tag`

Severity: error. Status: planned (P2).

The same `@param` or `@fails` appears twice, or `@returns` twice.

#### RACE0702004 `tag-order`

Severity: warning. Status: planned (P2).

The tags are out of the order of racedoc.md, section 2, or `@param` out of the order of the signature.

#### RACE0702005 `returns-without-result`

Severity: error. Status: planned (P2).

`@returns` documents a function that has no result.

#### RACE0702006 `unknown-fails`

Severity: error. Status: planned (P2).

`@fails` names a variant that is not in the error type of the function.

#### RACE0702007 `missing-fails-doc`

Severity: warning. Status: planned (P2).

A documented `public` function can fail with a variant that has no `@fails`.

#### RACE0702008 `deprecated-use`

Severity: warning. Status: planned (P2).

Code uses an item marked `@deprecated`.

### RACE0703 Links

#### RACE0703001 `broken-doc-link`

Severity: error. Status: planned (P2).

A link of a doc comment names a symbol that does not exist.

### RACE0704 Examples

#### RACE0704001 `example-without-code`

Severity: error. Status: planned (P2).

`@example` is not followed by a code fence, or an `output` fence has no example.

#### RACE0704002 `example-uses-non-public`

Severity: error. Status: planned (P2).

An example uses an `internal` or `private` item, which a doctest cannot see.

#### RACE0704003 `example-without-library`

Severity: error. Status: planned (P2).

An example is in a file that has no `public` item, so it cannot become a doctest.

#### RACE0704004 `unknown-example-option`

Severity: error. Status: planned (P2).

An option of `@example` is not one of racedoc.md, section 4.2, or names a diagnostic that does not exist.

#### RACE0704005 `bad-without-good`

Severity: warning. Status: planned (P2).

A `bad` example is not followed by a `good` one.

## RACE12 Ownership and copies

### RACE1201 Moves

#### RACE1201001 `use-after-move`

Severity: error. Status: planned (P2).

A class object is used after it moved to another owner (spec 12.2); `.copy()` keeps a copy.

## RACE99 Bugs in race

### RACE9901 Internal errors

#### RACE9901001 `internal-error`

Severity: error. Status: implemented (P1).

race stopped on an exception: it is a bug in race, never in your code. Please report it at
<https://github.com/doozynvcs/racelang/issues> with the command and the message.
