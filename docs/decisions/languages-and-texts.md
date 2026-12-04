# Languages and texts

`race` speaks English and French, because an error read in a second language teaches less. Every text it shows is a
key of a `.resx` file, in both languages, written as one ICU MessageFormat template with named holes and the plural
rules of CLDR. A line is never joined from translated pieces, since the order of words changes between languages. A
diagnostic keeps its key and its arguments rather than a text, so it can be shown in any language. Slugs, options and
keywords are the same in every language: people search for them.

The documents are in English only: the French pages were deleted, since each was a second copy to keep true. Crowdin,
a platform for translators, is dropped: no translator outside the project needs it.

**Rejected.** A rule for the singular written in the code: wrong for French millions and for most other languages.
Project Fluent: a new file format for the same plurals, with no stated support of Native AOT. CLDR rules written by
hand: code to maintain where a maintained package exists.

Replaces: 0038, 0045, 0047.
