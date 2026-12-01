## What

<!-- What changes, for users and in the code. The title follows Conventional Commits: `type(scope): subject`. -->

## Why

<!-- The issue it closes (Closes #123), or the reason. -->

## How to test

<!-- The commands that show it works: `just test`, `just race fmt --check examples`... -->

## Checklist

- [ ] Tests cover the change, and `just ci` passes.
- [ ] The expected outputs are rewritten with `just update-expected` and reviewed (`tests/errors`, snapshots).
- [ ] The documents, the spec and the grammar follow, and `STATUS.md` has its three lines if a step ends.
- [ ] Every new or changed text is in every language of the resource files.
- [ ] A new diagnostic has its entry in `DiagnosticCatalog`, with its explanation.
- [ ] A change of the language, the command line, a diagnostic or a file format has its decision record.
- [ ] An AI assistant helped with this change: say which, and what it did. <!-- or remove this line -->
