# Teaching errors

Each `.race` file here shows one kind of mistake, most of them habits from Python, C#, Rust or JavaScript. The
`.txt` file beside it is exactly what Race prints for it. `SyntaxErrorTests` (in `tests/Race.Syntax.Tests`) parses
every file, checks that the tree still gives back the whole source, and compares the errors with the `.txt` file.

A message says what is wrong and how to fix it, in Race terms (roadmap: errors are part of the product). One mistake
gives one error: the parser reads on without reporting what follows from it.

After changing a message, rewrite the `.txt` files with `just update-errors` and review them with `git diff`.
