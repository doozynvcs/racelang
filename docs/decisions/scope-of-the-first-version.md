# Scope of the first version

The first version of Race is a core of about 37 words: the 35 reserved words below, and the words, not settled yet,
that may say how a function treats a parameter it changes or keeps.

```text
and        as         assert     break      class      cloneof    const      continue   else
enum       fail       false      fn         for        if         implements in         interface
is         lambda     match      mut        none       not        or         parallel   pass
public     return     self       struct     true       try        use        while
```

Every other feature of the specification is deferred: the reader keeps it, but it is neither analyzed nor emitted
until five outside users have given feedback. The specification is frozen until then. The core is what the examples
use and what porting a slow Python program needs, while no example uses a third of the 58 keywords of the
specification.

The work goes in steps, each with a stop criterion written before it starts: a table of measured benchmarks; a first
slice of the compiler that runs programs, judged on 30 programs written outside the project; five outside users.
These steps replace the phases P2 to P12, and the [roadmap](../roadmap.md) gives their criteria.

**Rejected.** Analyzing the whole specification before anyone outside the project has used Race: each feature would be
checked, lowered to Rust and documented with no sign that it is needed.

Replaces: 0054.
