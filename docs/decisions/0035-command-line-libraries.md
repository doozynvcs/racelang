# 0035. The `race` command: System.CommandLine and Spectre.Console

Date: 2026-11-29. Status: accepted (P1).

**Context.** `race fmt` parsed its arguments by hand, and P4 adds six commands with their options. The roadmap
publishes `race` with Native AOT, so a library that relies on reflection does not fit. Errors are part of the product:
the command line must show them in color in a terminal, and as plain text, without wrapping, in files, pipes and CI.

**Decision.** System.CommandLine (Microsoft, the parser of the `dotnet` command, trim and AOT safe) parses the command
line; Spectre.Console renders the output: colors, wrapping to the window, `NO_COLOR`. Race renders its own help, so
that it looks like the rest of the output. Each command is a folder of `apps/Race.Cli/Commands/` (its command line,
the code that runs it, its report); `Output/` holds the shared terminal, theme and views. Diagnostics keep one
layout, `DiagnosticFormatter.Layout`, made of styled pieces: the command line colors them and `tests/errors` freezes
them as text. Exit codes are shared by every command: 0 success, 1 a problem found, 2 a wrong command line, 101 a bug
in race.

**Rejected.** Spectre.Console.Cli: its commands are bound by reflection and it is not AOT compatible. Parsing by
hand: every command would repeat help, errors and validation. Plain `Console.WriteLine`: no colors, and no wrapping
to the window.
