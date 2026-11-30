# 0038. Race speaks English and French

Date: 2026-11-29. Status: accepted (P1). Amends [0032](0032-errors-and-docs-in-race-terms.md). Amended by
[0045](0045-message-format-and-languages.md): texts are ICU MessageFormat templates with the plural rules of CLDR.

**Context.** Errors are part of the product (decision 0032), and an error a user reads in a second language teaches
less. Race's first users include French speakers. .NET and its libraries already ship translations as satellite
assemblies, chosen by the language of the system.

**Decision.** Every text Race shows exists in English and in French: the messages of the compiler
(`packages/Race.Syntax/Resources/Messages.resx`) and the texts of the command line
(`apps/Race.Cli/Resources/Strings.resx`), with a `.fr.resx` beside each. The language is the system's, or the one
`race --lang en|fr` asks for; System.CommandLine writes its own errors in the same language from its satellites. A
diagnostic keeps a message key and its arguments, not a text, so the same diagnostic can be written in any language
when it is shown: by the command line now, and by the editor and AI tools later. Codes such as `declare-with-is`,
options, keywords and code stay the same in every language. Templates have named holes (`{head}`), so that each
language orders its words; counts take the singular by each language's rule; numbers follow the formats of the
language; a language written from right to left aligns its text on the right of a terminal, while code stays on the
left. Tests check that every language has every key with the same holes, and `tests/errors` freezes the French output
beside the English one.

**Rejected.** English only: errors would teach less to a part of the first users. Messages built as text when they
are found: they could not change language afterwards. Translations in code: each new language would mean editing
every message, where a resource file can be translated on its own. Translating diagnostic codes: they are identifiers
that users search for.
