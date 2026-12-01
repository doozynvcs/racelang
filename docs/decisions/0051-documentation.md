# 0051. Documents by reader, a glossary, three documents in French

Date: 2026-12-01. Status: accepted (P1).

**Context.** The documents grew with the project: an index in the order they were written, terms such as "layout" and
"layer" used in two senses, no page for someone who installs `race` for the first time, 50 decisions in one table, and
every document in English only. The hardening of P1 asked to merge the decisions into a few files by domain, to
translate the documentation into French and to consider a site generator.

**Decision.** [docs/README.md](../README.md) lists the documents by what the reader wants to do: use Race, learn the
language, contribute, follow the project, maintain the repository. Each document says first who it is for and what it
gives them, and uses the terms of [glossary.md](../glossary.md) in their one sense; `getting-started.md` shows what
`race` does today. The decision log keeps one file per decision, numbered and linked as before, and its index groups
them by domain. Three documents are translated into French, in the repository, beside their English: `README.fr.md`,
`CONTRIBUTING.fr.md` and `docs/cli.fr.md`; the reference of the diagnostics is already generated in both languages.
Each translation names the version of the English it translates, the start of its SHA-256, and a test fails when the
English changes after it: like a resource file, a translated document changes in both languages in the same pull
request ([translating.md](../translating.md)).

**Rejected.** Merging the decisions into a few files by domain: every link to a decision, from the specification, the
roadmap, the code and the commits, would land in a long file, and a decision could no longer be superseded by a file
of its own; the index by domain gives the same view. Translating every document: the specification and the
architecture change at each step, and their readers read English; the three documents are those a newcomer reads
first. A site generator (DocFX, mdBook, MkDocs): GitHub renders the Markdown, its links and its tables, and a site
would be one more build and one more place for a page to go stale. The documents in Crowdin: they change with the
code they describe, by the person who changes it; Crowdin can take them when a third language comes.
