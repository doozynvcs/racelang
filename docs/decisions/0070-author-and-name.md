# 0070. Killian Pierron holds RaceLang, which is not a trademark

Date: 2026-12-04. Status: accepted (before P2). Amends [0036](0036-dual-license.md),
[0037](0037-calver-and-releases.md) and [0039](0039-product-name-racelang.md).

**Context.** 0036 named Permasoft Co. LLC as the developer and copyright holder of Race, and 0039 made RaceLang a
trademark of that company. The project no longer belongs to the company, and its repository moved from
`doozynvcs/racelang` to `kp2rn/racelang` on GitHub.

**Decision.** RaceLang is created and developed by Killian Pierron (<contact@kp2rn.cloud>), who holds its copyright. The
licenses do not change: MIT or Apache-2.0, at the user's choice. RaceLang is not a trademark: no `™`, and no trademark
notice in the assemblies, the documents or the releases. The product stays RaceLang and the language Race, as 0039
decided. `Directory.Build.props` sets the author (`Company`, `Authors`, `Copyright`) once for every assembly and
package; `packages/race-std/Cargo.toml` names the same author.

**Rejected.** Keeping the company's name until a later release: every release would then state an owner that is no
longer true.
