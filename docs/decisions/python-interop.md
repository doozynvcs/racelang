# Python interop

Race embeds Python: `use python pandas as pd` imports a Python module into a Race program, which runs the interpreter
inside it. Race does not build a module for Python to import, though the outside audit recommended that direction
first: it is how Python usually adopts native code, and it keeps pandas out of a Race program. The cost is accepted,
and the next step of the plan measures it: a Race program that uses Python loads the interpreter and its libraries.

Every Python call can raise, so it is fallible: its error is `PyError`, a class that extends `Error`. A function that
calls Python declares `! PyError` or `! Error` and writes `try`, which covers a whole expression, so marking the calls
costs one word per line and every place where a program can fail stays visible. A `PyError` that reaches the end of
`main` prints its trace of `.race` lines, then the Python traceback. A value from Python is a `PyObject`, converted at
the boundary by a type annotation or by `as`.

**Rejected.** Python exceptions that travel up the Race calls without a word, as in Python: the only invisible way to
fail in the language.

Replaces: 0015, 0028.
