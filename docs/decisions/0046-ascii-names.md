# 0046. Names are ASCII, for good

Date: 2026-11-30. Status: accepted (P1).

**Context.** Spec 2.2 limited names to ASCII "in v0", which left open whether a later version would allow `café` or
`日付` as names, as Rust has since 1.53 and Python since 3.0.

**Decision.** A name of Race (a variable, function, type, field, module...) uses only `A-Z`, `a-z`, digits and `_`, in
every version; `non-ascii-name` reports any other letter. Text literals, comments and doc comments take any character
but those that change the direction of the text (decision 0041).

**Rejected.** Unicode names with NFC normalization, the identifier rules of UAX #31 and a lint for confusable
characters, as Rust has: names that look alike while being different (Latin `a`, Cyrillic `а`) are a way to hide what
code does, as direction characters are, and a name everyone cannot type on their keyboard narrows who can work on the
code. Names in a language other than English stay possible in ASCII.
