# Teaching errors

Each `.race` file here shows one kind of mistake, most of them habits from Python, C#, Rust or JavaScript. The
`.txt` file beside it is exactly what Race prints for it in English, and the `.fr.txt` file in French (decision
0038). `SyntaxErrorTests` (in `tests/Race.Syntax.Tests`) parses every file, checks that the tree still gives back
the whole source, and compares the errors with both files.

A message says what is wrong and how to fix it, in Race terms (roadmap: errors are part of the product). One mistake
gives one error: the parser reads on without reporting what follows from it.

After changing a message, in `packages/Race.Syntax/Resources/Messages.resx` and its translations, rewrite the
expected files with `just update-expected` and review them with `git diff`.
