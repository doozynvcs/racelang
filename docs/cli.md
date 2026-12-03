# The race command

English · [Français](cli.fr.md)

For people who run `race`: its commands, its options, the language of its messages and its exit codes. The `race
--help` of each command shows the same, in your language. Race programs do not run yet; the last section says how
their exit codes are planned.

## Commands

| Command | What it does |
|---------|--------------|
| `race fmt [--check] [<paths>...]` | Formats `.race` files in their canonical layout (spec 3.5), in place. Folders are searched recursively for `.race` files, in any case, skipping those whose name starts with a dot; the default path is the current folder. A file with errors, or one that is not UTF-8, is left unchanged and reported. A symbolic link is formatted through, and a file keeps its permissions. With `--check`, nothing changes and the command fails if a file is not in canonical form. |
| `race explain <diagnostic>` | Explains a diagnostic: what happened, why, and how to fix it, with an example. Takes its name, `declare-with-is`, or its code, `4501` or `0x4501`, in any case. [diagnostics.md](diagnostics.md) lists them all. |

`new`, `build`, `run`, `check`, `test` and `clean` come with P4 ([roadmap](roadmap.md)).

## Options

| Option | Meaning |
|--------|---------|
| `-h`, `--help` | Shows the usage, the commands, the options and the exit codes. |
| `--version` | Shows the version of `race`, the configuration and the commit it was built from: `race 2026.11.0-dev (release, 1a2b3c4)`. |
| `--lang <en\|fr>` | The language of the messages; it works with every command. It takes a BCP 47 tag, which falls back to its language: `fr-CA` gives French. |

## Messages

Every error has a name and a code (decision 0042): `error[declare-with-is]: message`, then, for an error in a source, its
place, its code, muted, and its line: ` --> main.race:3:18  4501`; an error of the command line ends with its code.
Both are the same in every language; [diagnostics.md](diagnostics.md) explains each one. In a terminal, the
output has colors; in a file, a pipe or CI it is plain text, never wrapped. `NO_COLOR` turns colors off in a terminal
too.

## Language

The language of the messages is, in order (decision 0045):

1. `--lang`, which refuses a language Race does not speak;
2. the environment variable `RACE_LANG`, such as `RACE_LANG=fr`, ignored when Race does not speak it;
3. the language of the system: on Linux and macOS, `LC_ALL`, then `LC_MESSAGES`, then `LANG`; on Windows, the display
   language;
4. English.

Numbers follow the formats of the language asked for, with its region: `fr-CA` writes French with Canadian formats.
[translating.md](translating.md) explains how to add a language.

## Exit codes

| Code | Meaning | Diagnostics |
|------|---------|-------------|
| `0` | Success. | none |
| `1` | A problem was found: an error in a file, a file that could not be read or written, or, with `--check`, a file to format. | categories `2` to `D` |
| `2` | The command line is wrong: an unknown command or option, a path that does not exist, an unknown code for `race explain`. | category `1` |
| `101` | A bug in `race`: please report it at <https://github.com/doozynvcs/racelang/issues>. | category `F` |

The codes are defined once, in `apps/Race.Cli/ExitCode.cs` (decision 0035), and kept within 0 to 255, so that every
shell receives them whole. `race` does not use the codes of `sysexits.h` (64 to 78): cargo and rustc, which Race users
meet too, use 0, 1 and 101.

## Exit codes of Race programs (P3)

A Race program runs as the Rust that Race generates. The [golden examples](../examples/) fix what it does:

- `private fn main()` ends: code `0`.
- `private fn main() ! Error` fails: standard error gets `error: ` and the message, the `.race` lines the error left,
  then each cause in the same way, and the code is `1` (spec 4.5 and 11, rule 7 of spec 17).
- A Python call fails and its `PyError` reaches the end of `main`: the same, with the Python traceback after the `.race`
  lines, and the code is `1` (spec 14, rule 8 of spec 17).
- The program panics: Rust prints the panic message and the code is `101`. With `panic = "abort"`, which the `prod`
  profile plans (roadmap, project layout), the process is stopped by `SIGABRT` instead: a POSIX shell reports `134`.
