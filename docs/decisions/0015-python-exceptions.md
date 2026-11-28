# 0015. Python exceptions propagate like in Python

Date: 2026-11-27. Status: superseded by [0028](0028-python-calls-use-try.md) (2026-11-28).

**Context.** Every Python call can raise. The README demo calls pandas without any error handling.

**Decision.** Python calls need no `?`. An exception travels up the Race calls; if nothing handles it, the Python
traceback is printed and the exit code is 1. The emitter gives such functions a hidden `py` parameter and a
`PyResult` return type. Catching Python exceptions is designed in P5.

**Rejected.** `?` on every Python call (noise that breaks the "almost word for word" promise). Turning exceptions
into `Error` values automatically (loses the traceback).
