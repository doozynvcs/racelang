# 0002. Indentation blocks, no colon

Date: 2026-11-27. Status: accepted (P0), taken from the README; amended by [0059](0059-lambda-blocks.md) (a lambda's
block inside brackets).

**Context.** The first audience is Python developers; the README already shows blocks without `:`.

**Decision.** Indentation defines blocks, as in Python, through INDENT and DEDENT tokens. Headers do not end with
`:`. Spaces only, 4 per level in canonical form. Inside brackets, lines join freely; a line starting with `.`
continues a method chain. No `\` continuation, no `;`.

**Rejected.** Braces (not Python-like). A trailing `:` (redundant: the next line's indentation already says it).
Tabs (two ways to indent).
