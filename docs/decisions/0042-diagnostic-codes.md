# 0042. Diagnostics have stable codes: `RACECCSSEEE`

Date: 2026-11-29. Status: accepted (P1). Amends [0001](0001-name-race.md) (codes `RACE0001` and up) and
[0032](0032-errors-and-docs-in-race-terms.md) (a diagnostic was a slug).

**Context.** Each diagnostic had a slug, such as `declare-with-is`, written as a string where the lexer, the layout
and the parser reported it, with no list of them all; the command line reported its own errors without any code. The
roadmap planned a catalog `RACE0001…` with slugs in P3.

**Decision.** Every diagnostic, of the compiler and of the command line, has an entry in one catalog,
`DiagnosticCatalog` in `Race.Syntax`: a code `RACECCSSEEE` (two digits of category, two of subcategory, three of
element; `00` and `000` are never used), its slug, its default severity, its phase and its status (`implemented`,
`planned`, `removed`). A code is never renumbered, translated or given to another diagnostic; an entry Race stops
reporting stays, `removed`. Several messages can share an entry when they propose different fixes. The output shows the
code, `error[RACE0605001]: message`; the slug appears in the reference, in `race explain` and, from P3, in the JSON
output. `race explain <code or slug>` shows the explanation of an entry with a wrong and a right example, in the
language of the user (`Resources/Explanations.resx`). A test writes the reference, [diagnostics.md](../diagnostics.md),
from the catalog; other tests check that codes and slugs are unique and well formed, that every entry is explained in
every language, that each wrong example gives its code while its right one gives no error, and that a test reaches
every implemented code. The catalog lists what is reported today and what the specification already names for later
phases (RaceDoc, `use-after-move`); the categories of later phases keep their numbers without entries.

**Rejected.** `RACE0001…` with four digits: one sequence with no room per category. The slug as the only code: names
change when wording improves, numbers do not. A catalog in XML read by the source generator, as `Syntax.xml` is: a C#
catalog is checked by the compiler, so a misspelled code does not build, and needs no generator. Every error that later
phases might report, listed now: their codes would freeze designs that do not exist yet.
