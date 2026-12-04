# 0039. The product is RaceLang, the language is Race

Date: 2026-11-29. Status: accepted (P1). Amends [0001](0001-name-race.md). Amended by
[0070](0070-author-and-name.md): RaceLang is not a trademark.

**Context.** 0001 named the language Race and the repository RaceLang, but not the product: the name that the
assemblies, the trademark notice and the releases carry. `Directory.Build.props` set it to `Race`.

**Decision.** The product is RaceLang: the `Product` property of every assembly, the trademark notice (RaceLang™ is a
trademark of Permasoft Co. LLC) and the title of each release. The language stays Race, with its `.race` files and the
`race` command, as 0001 decided.

**Rejected.** Race for the product too: the author chose RaceLang, the name of the repository, for the product.
