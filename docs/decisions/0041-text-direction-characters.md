# 0041. No character that changes the text direction in comments and text

Date: 2026-11-29. Status: accepted (P1).

**Context.** Unicode's embedding, override and isolate controls (U+202A to U+202E, U+2066 to U+2069) reorder how the
text around them shows. Inside a comment or a string they can make an editor and a code review show code in another
order than the one the compiler reads (Trojan Source, CVE-2021-42574). Race accepted them there without a word, and
its own messages printed them, so an error about the line could be reordered too.

**Decision.** Such a character in a comment, in text or in a character literal is an error, `text-direction`, reported
once per comment or literal at its first such character. Text that needs one writes it as an escape, `\u{202E}`. In
code, the error about an unexpected character names any invisible character, such as `U+202E`, rather than printing
it, and the source line under a diagnostic shows it as U+FFFD.

**Rejected.** A warning: the code that shows is not the code that runs, which is never what the author wants. A
diagnostic for every such character: one per comment or literal points at the problem without repeating it, as rustc
does with its `text_direction_codepoint_in_comment` and `text_direction_codepoint_in_literal` lints.
