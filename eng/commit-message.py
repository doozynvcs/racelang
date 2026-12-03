# /// script
# requires-python = ">=3.15"
# ///
"""Check that a commit message follows Conventional Commits, with the types and scopes of RaceLang.

The first line is `type(scope): subject` or `type: subject`, at most 72 characters, with `!` before the colon for a
breaking change; a blank line separates it from the body. Merge, revert and fixup messages written by git pass as
they are. The commit-msg hook of .githooks/ runs this script on every commit, and CI checks the title of each pull
request, which becomes the commit of main.

    uv run eng/commit-message.py .git/COMMIT_EDITMSG   check a message file; exit 1 with the problems
    uv run eng/commit-message.py --test                the self-test
"""

import re
import sys

TYPES = ("build", "chore", "ci", "docs", "feat", "fix", "perf", "refactor", "revert", "style", "test")
"""The types of Conventional Commits 1.0 and of the Angular convention it comes from."""

SCOPES = (
    "ci",
    "cli",
    "decisions",
    "deps",
    "devcontainer",
    "diagnostics",
    "docs",
    "eng",
    "examples",
    "generator",
    "i18n",
    "release",
    "spec",
    "std",
    "syntax",
    "tests",
)
"""The parts of the repository a commit may name: a project, a folder or a concern."""

MAX_HEADER = 72
HEADER = re.compile(r"^(?P<type>[a-z]+)(?:\((?P<scope>[^()]*)\))?!?: (?P<subject>\S.*)$")
WRITTEN_BY_GIT = re.compile(r'^(Merge |Revert "|fixup! |squash! |amend! )')


def problems(message: str) -> list[str]:
    """Return what is wrong with a commit message, or an empty list. Lines starting with `#` are git's comments."""
    lines = [line for line in message.splitlines() if not line.startswith("#")]
    while lines and not lines[-1].strip():
        lines.pop()
    if not lines or not lines[0].strip():
        return ["the message is empty"]
    header = lines[0]
    if WRITTEN_BY_GIT.match(header):
        return []

    found = []
    match = HEADER.match(header)
    if match is None:
        found.append(f"the first line must read `type(scope): subject` or `type: subject`, not `{header}`")
    else:
        if match["type"] not in TYPES:
            found.append(f"`{match['type']}` is not a type: {', '.join(TYPES)}")
        if match["scope"] is not None and match["scope"] not in SCOPES:
            found.append(f"`{match['scope']}` is not a scope: {', '.join(SCOPES)}")
    if len(header) > MAX_HEADER:
        found.append(f"the first line has {len(header)} characters, more than {MAX_HEADER}")
    if len(lines) > 1 and lines[1].strip():
        found.append("a blank line must separate the first line from the body")
    return found


def self_test() -> None:
    """Check `problems` on good and bad messages; raise AssertionError on the first wrong answer."""
    good = [
        "feat(syntax): read constants with is",
        "fix: keep the bytes of a file that is not UTF-8\n\nThe body explains why.",
        "refactor(cli)!: rename the fmt options",
        "chore: name the product RaceLang\n# Please enter the commit message for your changes.",
        'Revert "feat(cli): add race explain"',
        "Merge branch 'main' into chore/p1-hardening",
        "fixup! fix(syntax): one error per bad character",
    ]
    bad = [
        "",
        "# only a comment",
        "Add the lexer",
        "feature(syntax): unknown type",
        "fix(parser): unknown scope",
        "fix(syntax) missing colon",
        "fix: " + "x" * 80,
        "fix: no blank line\nbody",
    ]
    for message in good:
        assert not problems(message), f"refused: {message!r}: {problems(message)}"
    for message in bad:
        assert problems(message), f"accepted: {message!r}"
    print(f"commit-message: {len(good) + len(bad)} cases pass")


def main() -> None:
    """Check the message file given on the command line, or run the self-test."""
    if sys.argv[1:] == ["--test"]:
        self_test()
        return
    if len(sys.argv) != 2:
        sys.exit("usage: commit-message.py <message file> | --test")
    with open(sys.argv[1], encoding="utf-8") as file:
        found = problems(file.read())
    if found:
        print("The commit message does not follow Conventional Commits (eng/commit-message.py):", file=sys.stderr)
        for problem in found:
            print(f"  - {problem}", file=sys.stderr)
        sys.exit(1)


if __name__ == "__main__":
    main()
