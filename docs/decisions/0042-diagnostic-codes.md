# 0042. Diagnostics have a name and a code: `error[declare-with-is]`, `4501`

Date: 2026-11-29. Status: accepted (P1). Amends [0001](0001-name-race.md) (codes `RACE0001` and up) and
[0032](0032-errors-and-docs-in-race-terms.md) (a diagnostic had a slug, with no list of them all).

**Context.** Each diagnostic had a slug, such as `declare-with-is`, written as a string where the lexer, the layout
and the parser reported it, with no list of them all; the command line reported its own errors without any name. The
roadmap planned a catalog `RACE0001…` with slugs in P3. With hundreds of diagnostics to come, several close in name,
they need to be filed, sorted and found quickly, and a category must be able to move without breaking what users
wrote.

**Decision.** Every diagnostic, of the compiler and of the command line, has an entry in one catalog,
`DiagnosticCatalog` in `Race.Syntax`, with:

- **a slug**, such as `declare-with-is`: what the output shows, `error[declare-with-is]: message`, so that an error
  reads at a glance. It is the identity of the entry: `race explain`, the links of the reference and, later, settings
  that silence a warning use it. A slug is kebab-case, never translated, never given to another diagnostic; an entry
  Race stops reporting stays, `removed`, so its slug stays taken.
- **a code** of four hexadecimal digits, such as `4501`: category (`4`, syntax), subcategory (`5`, habits of other
  languages) and number (`01`). It files the entry: the reference is sorted by it, and close slugs differ by it. It
  is shown muted after the place of the error, ` --> main.race:3:18  4501`, or at the end of an error without a place.
  `0` is never a category nor a subcategory, `00` never a number: 15 categories of 15 subcategories of 255 entries.
- its default severity, its phase and its status (`implemented`, `planned`, `removed`).

The digit of each category and subcategory is written once in the catalog, and a code is computed from them: moving
a category is one digit to change, then `just update-expected` rewrites the outputs that show codes; slugs, links
and explanations do not change, since they are keyed by slug. `race explain` takes a slug or a code, in any case,
`0x4501` included, and shows the explanation of the entry with a wrong and a right example, in the language of the
user (`Resources/Explanations.resx`). Several messages can share an entry when they propose different fixes. A test
writes the reference, [diagnostics.md](../diagnostics.md), from the catalog; other tests check that slugs, codes and
digits are unique and well formed, that every entry and category is named in every language, that each wrong example
gives its entry while its right one gives no error, and that a test reaches every implemented entry. The catalog
lists what is reported today and what the specification already names for later phases (RaceDoc,
`use-after-move`); the categories of later phases keep their digits without entries.

**Rejected.** The code in the brackets, `error[RACE0605001]`: a number says nothing to the reader, the name does.
`RACECCSSEEE` with decimal digits: eleven characters, and 99 categories where 15 suffice. A code that never changes:
it ties the filing of the catalog to its first draft, while nothing a user writes needs it once the slug is the
identity. The slug alone: close slugs are hard to tell apart and to sort without a filing. A catalog in XML read by
the source generator, as `Syntax.xml` is: a C# catalog is checked by the compiler, so a misspelled entry does not
build, and needs no generator. Every error that later phases might report, listed now: their entries would freeze
designs that do not exist yet.
