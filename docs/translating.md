# Translating Race

Race speaks English and French; adding a language is translating its resource files, with no change to the code
(decisions [0038](decisions/0038-languages.md) and [0045](decisions/0045-message-format-and-languages.md)).
[translations.md](translations.md) shows how much each language translates.

## The files

| File | Texts |
|------|-------|
| `packages/Race.Syntax/Resources/Messages.resx` | The messages of the compiler: syntax errors and the phrases they insert |
| `packages/Race.Syntax/Resources/Explanations.resx` | What `race explain` and [diagnostics.md](diagnostics.md) say of each diagnostic, and the names of its categories |
| `apps/Race.Cli/Resources/Strings.resx` | The texts of the `race` command: help, errors, reports |

English is the `.resx` file; a translation is a file beside it named after its language, `Messages.fr.resx`, with the
same keys. Each key has a comment for translators: where the text appears and what each hole holds. A resource
editor, such as the one of Visual Studio or Rider, shows the languages side by side; Weblate reads `.resx` files and
checks ICU MessageFormat (its flag `icu-message-format`), if Race ever uses a translation platform.

## The format

Each text of `Messages.resx` and `Strings.resx` is an ICU MessageFormat template. `Explanations.resx` holds plain text.

| Write | To get |
|-------|--------|
| `{path}` | the value of the hole `path` |
| `{count, plural, one {# file} other {# files}}` | the form the language's CLDR rules choose for `count`; `#` is the count |
| `{n, selectordinal, one {#st} two {#nd} few {#rd} other {#th}}` | an ordinal |
| `{severity, select, error {...} other {...}}` | the branch of a key, such as a severity or a gender |
| `'{'`, `'}}'` | braces as text |
| `l'accès` | an apostrophe, as itself |
| `''{word}''` | an apostrophe right before a hole: doubled |

A plural lists the categories of the language, among `zero`, `one`, `two`, `few`, `many` and `other`
([CLDR plural rules](https://www.unicode.org/cldr/charts/latest/supplemental/language_plural_rules.html)): French has
`one` (0, 1 and 1.5), `many` (a million) and `other`; Arabic has all six; Chinese only `other`. `other` is required.
Each branch is a whole sentence: `{count, plural, one {# file formatted} other {# files formatted}}`, never
`# file{count, plural, ...}`.

A phrase inserted into a message, such as "the end of the line" in "Expected `in`, found the end of the line", also
comes with its gender as `{found_gender}`: the key `PhraseEndOfLine_gender` gives it (`feminine`, `masculine`...),
`other` when absent. French avoids agreement with a colon, "Attendu : `in`, trouvé : la fin de la ligne"; a language
that cannot writes `{found_gender, select, feminine {...} other {...}}`.

## Tone

Plain and direct: say what is wrong and how to fix it, in the words of Race, as the English does. Address the user as
the language usually does in software (French: `vous`). Code, options, paths, keywords and diagnostic names (`is`,
`--check`, `declare-with-is`) are never translated; keep them between backticks where the English has them.

| English | French |
|---------|--------|
| diagnostic, error, warning | diagnostic, erreur, avertissement |
| file, folder, path | fichier, dossier, chemin |
| keyword, name, value, type | mot-clé, nom, valeur, type |
| hole (of a text) | emplacement |
| indented block | bloc indenté |
| format (`race fmt`) | formater |

## Adding a message

Add the key to the English file with its comment, to `MessageId` (compiler) or `UiText` (command line), and to every
translation; then run `just update-expected` and review the new outputs with `git diff`. Tests check that every
language has every key, with the same holes, and that each template is valid.

## Adding a language

1. Add the language to `Languages.Supported` (`packages/Race.Syntax/Localization/Languages.cs`) and to
   `SatelliteResourceLanguages` in `Directory.Build.props`.
2. Translate the three files into `.<language>.resx` files beside them.
3. Run `just update-expected`, then review the new `.<language>.txt` files of `tests/errors` and the snapshots of the
   command line.

The tests read `Languages.Supported`: they check the new language with no change of their own. For a language written
from right to left, check the output in a real terminal as well: Windows Terminal, the terminals of GNOME and macOS,
and the terminal of VS Code each show bidirectional text their own way.

## Pseudo-languages

Two pseudo-languages run in the tests of the command line, `tests/Race.Cli.Tests/Expected/*.en-XA.txt` and
`*.ar-XB.txt`. `en-XA` accents every text and makes it a third longer: a text that stays plain does not come from a
resource file, and a layout that breaks is too tight for a longer language. `ar-XB` is written from right to left:
each value shows between `<FSI>` and `<PDI>`, the characters that isolate it.
