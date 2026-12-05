# The compiler and the command line

The compiler stays in C#. It is published with Native AOT: one native binary per platform, which starts at once and
needs no .NET runtime; so nothing in it may rely on reflection over types or on code generated at run time.

Its syntax trees follow the model of Roslyn, the C# compiler, and are lossless: they give back the source exactly,
spaces and comments included, as a formatter and automatic fixes need. `Syntax.xml` describes every node, and a source
generator turns it into one typed class per node at each build. The `cartable` command parses its arguments with
System.CommandLine and writes with Spectre.Console, which colors and wraps text in a terminal and writes plain text
elsewhere. Every command shares the exit codes 0 (success), 1 (a problem found), 2 (a wrong command line) and 101 (a bug
in `cartable`: the code of a Rust panic, which Race users also meet in cargo).

**Rejected.** A port to Rust, which the compiler review of an outside audit recommended: Rust is the target, and has
libraries for syntax trees, incremental analysis and language servers. The same review estimated two to three weeks to
get back to today's behavior, and found that the slowness of the reader comes from how its code is written, not from C#.
Self-contained single-file binaries: a slower start and a larger download. Untyped trees with typed views added later:
every consumer would walk raw children until the views exist. Generated files kept in the repository: they can go stale.
Spectre.Console.Cli: it binds commands by reflection.

Replaces: 0030, 0031, 0035.
