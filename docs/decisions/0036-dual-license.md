# 0036. Licensed under MIT or Apache-2.0

Date: 2026-11-29. Status: accepted (P1).

**Context.** The repository is public but had no license, so nobody had the right to use, change or contribute to
the code. Race generates Rust and is meant to be used by Rust developers.

**Decision.** Race is available under the MIT license or the Apache License 2.0, at the user's choice, as Rust, serde
and tokio are ([LICENSE-MIT](../../LICENSE-MIT), [LICENSE-APACHE](../../LICENSE-APACHE)). A contribution is offered
under both licenses, unless its author states otherwise.

**Rejected.** MIT alone: no explicit patent grant. Apache-2.0 alone: incompatible with GPLv2 projects. A copyleft
license: a compiler and its runtime pieces would then constrain the programs built with them.
