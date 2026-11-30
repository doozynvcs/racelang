# 0045. Texts are ICU MessageFormat templates, with the rules of CLDR

Date: 2026-11-30. Status: accepted (P1). Amends [0038](0038-languages.md) (a hand-written rule for the singular,
`{name}` holes filled by Race). Amended by [0047](0047-translations-through-crowdin.md): translators work in Crowdin.

**Context.** Race spoke English and French with a rule written in the code for the singular (1 in English, 0 and 1 in
French), which is wrong for French millions and for most other languages (Arabic has six forms, Chinese one), and with
pairs of keys `...One` and `...Other`. Some lines joined translated pieces (`error` + `: ` + message, a summary joined
by `", "` and capitalized in code), and a value inside a text written from right to left could take the direction of
the text around it. .NET has no plural rules of CLDR, and `.resx` has no plural or choice syntax.

**Decision.**

- **Format.** Resource files stay `.resx`, compiled into satellite assemblies that Native AOT handles. Each text is an
  ICU MessageFormat template, formatted by the MessageFormat package (8.0.0, MIT, no dependency on .NET 10): holes
  `{name}`, `{count, plural, one {...} other {...}}`, `{n, selectordinal, ...}` and `{key, select, ...}`, with the
  cardinal and ordinal rules of CLDR 48.1 for every locale, generated into the package. `#` writes the count. A brace
  is written as text between single quotes, `'{'`; a lone apostrophe is text, `l'accès`, and one before a hole is
  doubled, `''{word}''`. Plural rules are those of the language a text is written in: a system in Russian, shown the
  English texts, gets English plurals. `Languages.IsSingular` and the `...One`/`...Other` keys are gone.
- **One text, one template.** A line is one template with named holes, in the order each language needs:
  `error[{slug}]` and `{label}: {message}` (French `{label} : {message}`), `{mark} {summary} {elapsed}`, `Usage:`.
  The parts of the summary of `race fmt` are complete texts joined by a separator of the language, each starting with
  its count: `1 file formatted`, no longer `Formatted 1 file` capitalized in code. A value that a language must agree
  with is a key, not a word: `race explain` gives `{severity, select, error {...} other {...}}`, so French writes
  `erreur, signalée` and `avertissement, signalé`. A phrase inserted in a message, such as "the end of the line", also
  passes `{name}_gender`, from an optional `Phrase..._gender` key, for languages that agree with it.
- **Languages.** The language is, in order: `--lang`, then the environment variable `RACE_LANG`, then the system's,
  then English. A BCP 47 tag falls back through its parents (`fr-CA` gives French, keeping Canadian number formats);
  `--lang` refuses a language Race does not speak, `RACE_LANG` ignores it. On Linux, .NET reads the system's language
  from `LC_ALL`, then `LC_MESSAGES`, then `LANG`, for texts and numbers alike, and `LANG=C` gives English (measured in
  the dev container). System.CommandLine translates its own errors into the languages it ships; a language Race adds
  goes into `SatelliteResourceLanguages` so that they ship too.
- **Right to left.** In a language written from right to left, each value is isolated by FSI and PDI (UAX #9), so a
  path or code keeps its own direction; text aligns on the right of a terminal and code stays on the left, as before.
  How a terminal shows bidirectional text is the terminal's: many do not implement UAX #9 in full.
- **Columns.** The marks under a diagnostic follow the columns characters take on screen: two for a wide character,
  none for a combining mark (B4). The column of `file:line:column` counts UTF-16 code units, as `TextSpan` and the
  default position encoding of the Language Server Protocol do.
- **ICU on Linux.** `race` keeps using the system's `libicu`. `InvariantGlobalization` would drop the number formats of
  every language, and an ICU shipped with the binary (`AppLocalIcu`) adds tens of megabytes to a binary of 5.
- **Translators.** `docs/translating.md` explains the format, adding a text and adding a language; a test writes
  `docs/translations.md`, how much each language translates. Two pseudo-languages run in the tests: `en-XA` accents
  and lengthens every text, so a text that is not a resource shows plain, and `ar-XB` checks the right-to-left
  layout. An error reading or writing a file names its cause in the user's language, not .NET's English message (B8).

**Rejected.** Project Fluent (Linguini): a new file format, `.ftl`, for the same plurals and choices, and its support
of Native AOT is not stated. Rh.MessageFormat: states Native AOT support, but less used than MessageFormat. CLDR rules
and a template parser written in Race: code to maintain where a maintained package exists. Messages built from
translated pieces: the order of words changes between languages.
