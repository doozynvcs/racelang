# Translating Race

For translators, and for contributors who add a text to Race: where the texts are, how they are written, and how a
language is added. Race speaks English and French; adding a language is translating its resource files, with no change
to the code (decisions [0038](decisions/0038-languages.md), [0045](decisions/0045-message-format-and-languages.md) and
[0047](decisions/0047-translations-through-crowdin.md)). Translators work in Crowdin, which shows how much each language
translates; [translations.md](translations.md) shows the languages Race ships.

## The files

| File | Texts |
|------|-------|
| `packages/Race.Syntax/Resources/Messages.resx` | The messages of the compiler: syntax errors and the phrases they insert |
| `packages/Race.Syntax/Resources/Explanations.resx` | What `race explain` and [diagnostics.md](diagnostics.md) say of each diagnostic, and the names of its categories |
| `apps/Race.Cli/Resources/Strings.resx` | The texts of the `race` command: help, errors, reports |

English is the `.resx` file; a translation is a file beside it named after its language, `Messages.fr.resx`, with the
same keys. Each key has a comment for translators: where the text appears and what each hole holds; Crowdin shows it
as the context of the text, and highlights the holes and plurals of the format below.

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

## Crowdin

`crowdin.yml` maps each English file to its translations, and the workflow `.github/workflows/crowdin.yml` syncs both
ways:

- a push to `main` that changes a resource file uploads its texts to Crowdin, English and the French written with the
  change;
- every day, or on demand from the Actions tab, the translations come back as one pull request on `chore/crowdin`. A
  text not translated yet is missing from it, and the tests of the pull request name it: translate it in Crowdin, and
  the next run updates the pull request.

Write a French text in one place at a time: in the repository with the change that adds its English text, or in
Crowdin afterwards.

Setting it up, once, by a maintainer:

1. Create the Crowdin project, with English as its source language and French as a target language.
2. In the settings of the repository, add the variable `CROWDIN_PROJECT_ID` (the number of the project), the secret
   `CROWDIN_PERSONAL_TOKEN` (a personal access token of Crowdin), and the secret `CROWDIN_GITHUB_TOKEN`: a
   fine-grained token of GitHub with write access to the contents and the pull requests of this repository, so that
   CI checks the pull requests of the workflow. GitHub runs no workflow for a pull request opened with its own
   `GITHUB_TOKEN`.
3. Run the workflow once from the Actions tab: it uploads every text and its French translation.

## Adding a language

1. Add the language to the Crowdin project. Translators translate it there; Crowdin shows its progress, and the
   language stays there, unshipped, until it is complete.
2. Then add it to `Languages.Supported` (`packages/Race.Syntax/Localization/Languages.cs`), to
   `SatelliteResourceLanguages` in `Directory.Build.props` and to `export_languages` in `crowdin.yml`. A language whose
   code has a region or a script, such as `pt-BR` or `zh-Hans`, also needs a `languages_mapping` in `crowdin.yml`,
   since the files are named by `%two_letters_code%`.
3. Run the workflow: its pull request brings the `.<language>.resx` files. Run `just update-expected` on it, then
   review the new `.<language>.txt` files of `tests/errors` and the snapshots of the command line.

The tests read `Languages.Supported`: they check the new language with no change of their own. For a language written
from right to left, check the output in a real terminal as well: Windows Terminal, the terminals of GNOME and macOS,
and the terminal of VS Code each show bidirectional text their own way.

## Translated documents

Three documents are translated in the repository, beside their English: [README.fr.md](../README.fr.md),
[CONTRIBUTING.fr.md](../CONTRIBUTING.fr.md) and [cli.fr.md](cli.fr.md) (decision
[0051](decisions/0051-documentation.md)); [diagnostics.fr.md](diagnostics.fr.md) is generated from the resource files.
Near its top, a translation names the version of the English it translates, the first 12 digits of its SHA-256:

```markdown
<!-- Translates README.md at sha256 1a2b3c4d5e6f: when the English changes, translate the change, then write its new
sha256, which the test TranslatedDocumentsTests gives. -->
```

When the English changes, `TranslatedDocumentsTests` fails and names the translation left behind, with the new
version: translate the change (`git diff` shows it), then write that version in the comment. Like a resource file, a
translated document changes in every language in the same pull request.

## Pseudo-languages

Two pseudo-languages run in the tests of the command line, `tests/Race.Cli.Tests/Expected/*.en-XA.txt` and
`*.ar-XB.txt`. `en-XA` accents every text and makes it a third longer: a text that stays plain does not come from a
resource file, and a layout that breaks is too tight for a longer language. `ar-XB` is written from right to left:
each value shows between `<FSI>` and `<PDI>`, the characters that isolate it.
