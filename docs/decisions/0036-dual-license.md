# 0036. Licensed under MIT or Apache-2.0

Date: 2026-11-29. Status: accepted (P1); amended by [0070](0070-author-and-name.md): Killian Pierron holds the
copyright.

**Context.** The repository is public but had no license, so nobody had the right to use, change or contribute to
the code. Race generates Rust and is meant to be used by Rust developers.

**Decision.** Race is developed by Permasoft Co. LLC, which holds its copyright, and is available under the MIT
license or the Apache License 2.0, at the user's choice, as Rust, serde and tokio are
([LICENSE-MIT](../../LICENSE-MIT), [LICENSE-APACHE](../../LICENSE-APACHE)). A contribution is offered under both
licenses, unless its author states otherwise. The product name, the company, the copyright and the license are set
once, in `Directory.Build.props`, for every assembly and package.

**Rejected.** MIT alone: no explicit patent grant. Apache-2.0 alone: incompatible with GPLv2 projects. A copyleft
license: a compiler and its runtime pieces would then constrain the programs built with them.
