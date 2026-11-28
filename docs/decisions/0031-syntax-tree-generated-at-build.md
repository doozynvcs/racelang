# 0031. The syntax tree is generated at build time from Syntax.xml

Date: 2026-11-29. Status: accepted (P1). Amends [0030](0030-roslyn-syntax-trees.md).

**Context.** 0030 chose typed classes for every node kind, green and red, generated from one schema. The grammar has
about 85 node kinds. Only the red classes are read: by the parser's callers, the formatter and later phases.

**Decision.** `packages/Race.Syntax/Syntax.xml` describes every node: its children in source order, which are
optional, lists, and the token kinds each token child accepts. An incremental source generator
(`packages/Race.Syntax.Generator`) turns it, at every build, into one red class per node with a typed property per
child, and one typed green factory per node, which asserts its token kinds. Green nodes share a single class: a kind
and its children. A list is a node of its own in the green tree, but invisible in the red one: an element's parent
is the node that holds the list. Node kinds are written by hand at the end of `SyntaxKind`; a kind missing from the
enum does not compile, and a test catches a kind without its node.

**Rejected.** Typed green classes: twice the generated code, for a layer only the red classes read. Generated files
checked into the repository: they can go stale and need a check of their own. Hand-written classes: about 2,000
lines of repetitive code to keep in sync with the grammar.
