"""The version of the next release, from the release tags and today's date (decision 0037).

Versions are CalVer: YEAR.MONTH.PATCH, then -STAGE.NUMBER before a stable release, with the stages alpha, beta and
rc in that order. A month starts at PATCH 0. Once YEAR.MONTH.PATCH is released stable, the next release of the month
is PATCH + 1. Each release of a stage numbers itself after the previous one of the same stage, and a stage cannot go
back: after 2026.11.0-beta.1, the next alpha is refused.

    python eng/next-version.py alpha                    the version, from the tags of the repository
    python eng/next-version.py stable --github-output   also its parts, for the release workflow
    python eng/next-version.py --test                   the self-test
"""

import argparse
import datetime
import os
import re
import subprocess
import sys

STAGES = ["alpha", "beta", "rc", "stable"]
TAG = re.compile(r"^v(\d+)\.(\d+)\.(\d+)(?:-(alpha|beta|rc)\.(\d+))?$")


def next_version(stage, year, month, tags):
    """The parts of the next version: (year, month, patch, stage, number), number 0 for stable."""
    releases = [m.groups() for m in map(TAG.match, tags) if m]
    releases = [(int(y), int(mo), int(p), s or "stable", int(n or 0)) for y, mo, p, s, n in releases]
    month_releases = [r for r in releases if r[:2] == (year, month)]

    patch = max((r[2] for r in month_releases), default=0)
    if any(r[2] == patch and r[3] == "stable" for r in month_releases):
        patch += 1
    current = [r for r in month_releases if r[2] == patch]

    reached = max((STAGES.index(r[3]) for r in current), default=-1)
    if STAGES.index(stage) < reached:
        raise ValueError(
            f"{year}.{month}.{patch} has reached {STAGES[reached]}: release {', '.join(STAGES[reached:])}"
        )
    if stage == "stable":
        return (year, month, patch, "stable", 0)
    number = 1 + max((r[4] for r in current if r[3] == stage), default=0)
    return (year, month, patch, stage, number)


def text(parts):
    year, month, patch, stage, number = parts
    return f"{year}.{month}.{patch}" if stage == "stable" else f"{year}.{month}.{patch}-{stage}.{number}"


def self_test():
    cases = [
        ("alpha", [], "2026.11.0-alpha.1"),
        ("stable", [], "2026.11.0"),
        ("alpha", ["v2026.11.0-alpha.1"], "2026.11.0-alpha.2"),
        ("beta", ["v2026.11.0-alpha.1", "v2026.11.0-alpha.2"], "2026.11.0-beta.1"),
        ("stable", ["v2026.11.0-alpha.1", "v2026.11.0-rc.1"], "2026.11.0"),
        ("alpha", ["v2026.11.0"], "2026.11.1-alpha.1"),
        ("stable", ["v2026.11.0", "v2026.11.1"], "2026.11.2"),
        ("alpha", ["v2026.10.3", "v2026.10.4-beta.2"], "2026.11.0-alpha.1"),
        ("alpha", ["not-a-version", "v1.2"], "2026.11.0-alpha.1"),
    ]
    for stage, tags, expected in cases:
        actual = text(next_version(stage, 2026, 11, tags))
        assert actual == expected, f"{stage} after {tags}: {actual}, expected {expected}"
    try:
        next_version("alpha", 2026, 11, ["v2026.11.0-beta.1"])
        raise AssertionError("an alpha after a beta was accepted")
    except ValueError:
        pass
    print(f"next-version: {len(cases) + 1} cases pass")


def main():
    parser = argparse.ArgumentParser(description=__doc__.split("\n\n")[0])
    parser.add_argument("stage", nargs="?", choices=STAGES)
    parser.add_argument("--github-output", action="store_true", help="write the parts to $GITHUB_OUTPUT")
    parser.add_argument("--test", action="store_true", help="run the self-test")
    args = parser.parse_args()
    if args.test:
        self_test()
        return
    if args.stage is None:
        parser.error("the stage is required: " + ", ".join(STAGES))

    tags = subprocess.run(["git", "tag", "--list", "v*"], capture_output=True, text=True, check=True).stdout.split()
    today = datetime.datetime.now(datetime.timezone.utc)
    try:
        parts = next_version(args.stage, today.year, today.month, tags)
    except ValueError as error:
        sys.exit(f"next-version: {error}")

    version = text(parts)
    print(version)
    if args.github_output:
        year, month, patch, stage, number = parts
        with open(os.environ["GITHUB_OUTPUT"], "a", encoding="utf-8") as output:
            output.write(
                f"version={version}\ntag=v{version}\nyear={year}\nmonth={month}\npatch={patch}\n"
                f"stage={stage}\nnumber={number}\nprerelease={'false' if stage == 'stable' else 'true'}\n"
            )


if __name__ == "__main__":
    main()
