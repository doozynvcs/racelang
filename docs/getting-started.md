# Getting started

For people who try Race for the first time: what `race` does today, how to install it and use it on a first file. No
Race program runs yet: the compiler reads Race, explains its errors and formats it, and emitting Rust comes in P3
([roadmap](roadmap.md)).

## Install

Download the archive of your platform from the [Releases page](https://github.com/doozynvcs/racelang/releases),
extract it, and put the folder that holds `race` (`race.exe` on Windows) on your `PATH`. The binary needs nothing
else; [releasing.md](releasing.md) explains how to check a download. To try `main` between two releases, build `race`
from the sources ([README](../README.md#building-from-source)) and write `just race` where this page writes `race`.

```sh
race --version
```

## A first file

Save this as `hello.race`, indented by two spaces as a quick draft would be:

```text
private fn main()
  names is ["Ada","Linus"]
  for name in names
      print("Hello, {name}!")
```

A program starts at `main`, which states its visibility like every function. `is` gives a name its value, a block is
the indented lines under its header, and every text in quotes can hold `{expressions}`. The
[specification](spec/race-v0.md) describes the whole language, and the [golden examples](../examples/) show it in 35
programs.

## Format

Each file has one canonical form ([spec 3.5](spec/race-v0.md#35-canonical-form)). `race fmt --check` says which files
are not in it, and changes nothing:

```text
$ race fmt --check .
  not formatted  hello.race
error: 1 file not formatted (0.11s)
Run race fmt to format it.
```

`race fmt` rewrites them in place:

```text
$ race fmt .
  formatted      hello.race
ok: 1 file formatted (0.11s)
```

```race
private fn main()
    names is ["Ada", "Linus"]
    for name in names
        print("Hello, {name}!")
```

A folder is searched with its subfolders. The exit code says what happened: `0` when everything is fine, `1` when a
file has errors or, with `--check`, is not formatted ([cli.md](cli.md#exit-codes)).

## Errors

A file with errors is left unchanged, and each error says what is wrong and how to fix it. Write a total the way
another language would:

```text
private fn main()
    mut total: float = 0.0
    print(total)
```

```text
$ race fmt .
error[declare-with-is]: Race declares a name with `is`, not `=`: write `mut total: float is ...`. `=` gives a new value to a name declared with `mut`.
 --> total.race:2:22  4501
  |
2 |     mut total: float = 0.0
  |                      ^

error: 1 file with errors left unchanged, 1 already formatted (0.15s)
```

`declare-with-is` is the name of the error, and `4501` its code. `race explain` takes either and shows why the rule
exists, with a wrong and a right example; [diagnostics.md](diagnostics.md) lists every error.

```sh
race explain declare-with-is
```

## In French

`race` writes its messages in the language of the system when it speaks it, English or French, and in English
otherwise. `--lang` or the variable `RACE_LANG` chooses ([cli.md](cli.md#language)):

```sh
race --lang fr fmt .
```

## Next

- [cli.md](cli.md): every command, option and exit code.
- [spec/race-v0.md](spec/race-v0.md): the language; [glossary.md](glossary.md): the terms of these documents.
- [roadmap.md](roadmap.md): what comes next, and when Race programs will run.
- [SUPPORT.md](../SUPPORT.md): where to ask a question or report a problem.
