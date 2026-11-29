# Background material

Source documents the design started from, and outside views of it. They are kept for reference and are not
maintained: where they disagree with the [specification](../spec/race-v0.md), the [decision log](../decisions/) or the
[roadmap](../roadmap.md), those win. For example, they still write variables as `def x as 1`, which became `x is 1`
(decision [0034](../decisions/0034-variables-with-is.md)). Most of them are in French.

| File | Content | Original name |
|------|---------|---------------|
| [oxy-discussion.txt](oxy-discussion.txt) | The first design discussion, when the language was called Oxy: early syntax ideas and the Rust it should compile to | `Discussion RaceLang (Oxy).txt` |
| [racedoc-discussion.txt](racedoc-discussion.txt) | The discussion that led to RaceDoc ([racedoc.md](../spec/racedoc.md), decision [0026](../decisions/0026-racedoc.md)) | `Discussion RaceDoc.txt` |
| [roadmap-2026-11-27.pdf](roadmap-2026-11-27.pdf) | The original roadmap and construction plan, replaced by [roadmap.md](../roadmap.md) | `Roadmap et plan de construction.pdf` |
| [neuralang-v3.pdf](neuralang-v3.pdf) | Documentation of NeuraLang, the author's previous language, source of the pipeline operators (decision [0024](../decisions/0024-pipelines.md)) | `Ancien language.pdf` |
| [review-ambition-and-open-questions.txt](review-ambition-and-open-questions.txt) | An AI-generated review of the project on 2026-11-29: positioning against Mojo, Codon, Cython and PyO3, free-threaded Python, scope, and 18 questions to the author | `articles/1.txt` |
| [review-python-first-compiler.txt](review-python-first-compiler.txt) | A shorter AI-generated review of the same day, with 6 questions on the Python boundary, memory inference and the solo schedule | `articles/2.txt` |

The two reviews were written by AI assistants from the repository, to see the project as a newcomer would. The
[FAQ of the README](../../README.md#faq) answers their questions.
