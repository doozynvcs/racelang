# Members and construction

A member takes its value with `is`, as a variable does. When the initializer reads an instance member (a field, a
property, a method or `self`), the member is a property, computed at each read; otherwise it is a stored field whose
default is computed once, when the value is built. C# forbids a field initializer that reads the instance, so the two
never mix. A computation that needs statements, or a property that is written, takes `get` and `set(value)` blocks
under the field line, and `private set` lets only the type write a field. `get` and `set` stay names elsewhere, since
`map.get(key)` is Race.

`init(...)` builds a `struct`, a `record` or a `class`: `Type(...)` calls it, and a type without one is built from its
fields. An `init` may fail, `! E`; in a subclass, `base.init(...)` comes first; a `readonly` field is assigned only
there. `static init` runs once, before the first use of the type.

**Rejected.** `=>` for a property beside `is` for a default: two signs for one idea, and `=>` stays with lambdas and
`match` arms. A keyword that tells a field from a property, such as `computed`: the initializer already tells. An
implicit `value` in `set`: a name that comes from nowhere. A `set` without a `get`: a value written and never read.
`static fn new` beside `init`: two ways to build a type. `init` as a keyword: `base.init(name)` and a field named
`init` must keep working.

Replaces: 0058, 0064, 0065.
