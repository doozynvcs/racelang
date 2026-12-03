<div align="center">

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="branding/logo/racelang-logo-dark.svg">
    <img alt="RaceLang" src="branding/logo/racelang-logo.svg" width="360">
  </picture>
</p>

> **La simplicité de Python. La vitesse et la sûreté de Rust. Leurs bibliothèques dans un seul langage.**

[English](README.md) · Français

</div>

<!-- Translates README.md at sha256 9c41cf2bd6c4: when the English changes, translate the change, then write its new
sha256, which the test TranslatedDocumentsTests gives. -->

Race est un langage de programmation qui se compile en Rust. Vous écrivez un code propre et lisible, qui ressemble à du
Python. Race le transforme en code natif optimisé et sûr pour la mémoire, et vous laisse utiliser directement les
bibliothèques Python et Rust, sans binding à écrire.

```race
use python pandas as pd

private fn main() ! PyError
    prices: float[] is try pd.read_csv("trades.csv")["price"].to_list()

    mut best is 0.0
    for i in range(prices.length)
        for j in range(i + 1, prices.length)
            best = max(best, prices[j] - prices[i])

    print("Best trade: {best}")
```

Vous gardez les bibliothèques que vous utilisez déjà et le code reste lisible : pandas lit le fichier, puis la boucle
s'exécute en code machine natif au lieu de bytecode Python.

---

## Pourquoi Race existe

Les logiciels d'aujourd'hui s'étendent sur plusieurs écosystèmes. L'IA et la science des données vivent en Python. Les
systèmes à hautes performances s'écrivent en Rust. Avec l'IA qui accélère tout, de nouvelles bibliothèques et de
nouveaux frameworks paraissent chaque semaine, et chacun vit dans son propre monde.

Aujourd'hui, les développeurs doivent choisir entre deux sortes de langages :

- **Productif mais lent.** Python permet de tout construire rapidement, jusqu'à ce que la performance devienne le goulot
  d'étranglement.
- **Rapide mais exigeant.** Rust offre des performances de premier plan et la sûreté de la mémoire, au prix d'une courbe
  d'apprentissage raide : possession, durées de vie et vérificateur d'emprunts.

Combiner les deux, c'est du code de liaison, des bindings, des services séparés et des journées perdues en plomberie au
lieu de construire.

**Race supprime ce compromis.** Un langage, une syntaxe, toute la puissance de Rust en dessous et un accès direct aux
bibliothèques de Python et de Rust.

## Ce qui rend Race différent

**Lisible par défaut.**
Une syntaxe fondée sur l'indentation, des mots-clés clairs et une seule façon évidente d'écrire chaque chose :
`rate is 0.035` déclare, `mut total is 0` déclare une valeur qui change. Du code qui se lit comme du Python et
s'organise comme du C#.

**Rust en dessous.**
Race se compile en Rust idiomatique, optimisé par le compilateur Rust et LLVM. Vous obtenez la vitesse native et la
sûreté de la mémoire sans ramasse-miettes, et les garanties de sûreté de Rust s'appliquent toujours à chaque ligne : le
code généré est vérifié par rustc.

**La puissance à la demande.**
Par défaut, Race gère la mémoire pour vous. Quand il vous en faut plus, vous le dites avec des mots que vous connaissez
déjà : `class` pour des objets à propriétaire unique, `parallel` et `||>` pour utiliser chaque cœur, `shared`, `atomic`
et `lock` pour des données que plusieurs threads partagent. Les durées de vie explicites, `unsafe` et SIMD viennent plus
tard, pour les experts. Débutants et vétérans de Rust peuvent travailler dans le même code, et même dans le même
fichier.

**Les bibliothèques Python et Rust, nativement.**
`use python numpy` et `use rust tokio` fonctionnent de la même façon. N'importe quel paquet de PyPI ou de crates.io
s'utilise directement, avec ses types, sa documentation et l'autocomplétion, sans wrapper à écrire. Le code Python
s'exécute sur l'interpréteur free-threaded, et peut donc utiliser chaque cœur du processeur quand ses paquets le
permettent. C# et TypeScript prêtent à Race leurs mots-clés et leur structure, pas leurs bibliothèques. Lua, pour les
mods de jeux, arrive après la release stable.

**Aucun coût caché.**
Quand Race simplifie quelque chose pour vous, comme une copie, un pointeur partagé ou la conversion d'une valeur Python,
votre éditeur le montre. Vous savez toujours ce que coûte votre code.

**Des erreurs qui enseignent.**
Chaque erreur explique ce qui ne va pas et comment le corriger, dans les termes de Race, sur votre ligne de code et dans
votre langue (anglais ou français), y compris les habitudes que vous apportez d'autres langages :

```text
erreur[declare-with-is] : Race déclare un nom avec `is`, pas `=` : écrivez `total: float is ...`. `=` donne une nouvelle valeur à un nom déclaré avec `mut`.
 --> main.race:3:18  4501
  |
3 |     total: float = 0.0
  |                  ^
```

Les erreurs du compilateur Rust et les exceptions de Python sont ramenées à votre source de la même façon, même quand
elles viennent d'un code que vous n'avez pas écrit.

**Fait pour les humains et pour l'IA.**
Une grammaire régulière, un seul formateur officiel et des diagnostics lisibles par les machines, avec leurs
corrections, rendent Race facile à écrire et à corriger pour les assistants d'IA, tout en restant agréable à lire pour
les humains.

## Pour qui est Race

- **Les développeurs Python** qui ont besoin de vraies performances sans abandonner leurs bibliothèques. Ils passent en
  premier.
- **Les développeurs Rust** qui veulent la même puissance avec moins de cérémonie.
- **Les développeurs C# et TypeScript** qui veulent construire des logiciels natifs et performants dans un style
  familier.
- **Les équipes qui construisent avec l'IA** et veulent un langage que leurs assistants écrivent de façon fiable.

## État du projet

Race en est au début de son développement, et aucun programme Race ne s'exécute encore : le compilateur lit et formate
Race, et la génération de Rust arrive en phase P3.

- **Conception du langage (P0), terminée.** La [spécification](docs/spec/race-v0.md), la
  [grammaire](docs/spec/grammar.ebnf) et 35 [programmes d'exemple](examples/) avec le Rust exact que le compilateur doit
  générer pour eux, vérifié par `cargo check` sans avertissement.
- **Syntaxe (P1), terminée.** Le compilateur lit chaque exemple en un arbre syntaxique sans perte, explique les erreurs
  de syntaxe dans les termes de Race, et `race fmt` donne à chaque fichier son unique forme canonique.
- **Analyse sémantique (P2), la suivante.** Les noms, les types, la possession et les vérifications qui précèdent Rust.

La première release pour les testeurs, l'alpha, tiendra une seule promesse : prendre un programme Python lent, le
réécrire en Race en quelques minutes et le rendre bien plus rapide, en gardant ses bibliothèques Python. La
[roadmap](docs/roadmap.md) donne chaque phase et sa ligne d'arrivée ; [STATUS.md](STATUS.md) dit où en est le travail.

Race n'est pas encore prêt pour la production. Suivez le dépôt pour voir ses progrès.

## Installer

Les releases sont publiées sur la [page des releases](https://github.com/doozynvcs/racelang/releases), avec une archive
par plateforme : Windows et Linux sur x64 et Arm, et macOS sur Apple silicon. Chacune contient `race`, un seul binaire
natif qui n'a besoin de rien d'autre, avec ses licences et les notices des bibliothèques compilées dedans. Les versions
suivent CalVer, comme `2026.11.0-alpha.1` ; [docs/releasing.md](docs/releasing.md) les explique, ainsi que la
vérification d'un téléchargement.

```sh
race fmt --check src          # vérifie que chaque fichier .race est dans sa forme canonique
race fmt src                  # les formate
race explain declare-with-is  # ce que signifie une erreur et comment la corriger
race --lang fr --help         # anglais ou français ; par défaut, la langue du système
```

[docs/getting-started.md](docs/getting-started.md) emmène un premier fichier à travers `race fmt` et `race explain`, et
[docs/cli.fr.md](docs/cli.fr.md) décrit chaque commande.

## FAQ

Les questions que l'on pose sur Race, dont beaucoup viennent de deux [revues](docs/background/README.md) extérieures du
projet.

### Positionnement

<details>
<summary><b>Pourquoi un nouveau langage plutôt que Mojo, Codon, Cython, Numba ou PyO3 ?</b></summary>

Chacun résout une partie du problème. Cython et Numba accélèrent des parties d'un programme Python, qui reste l'hôte :
vous gardez un second langage, ou un sous-ensemble décoré de Python. PyO3 permet d'écrire ces parties en Rust, avec la
courbe d'apprentissage de Rust. Codon compile un sous-ensemble de Python typé statiquement. Mojo est construit sur MLIR
pour l'IA et le matériel accéléré, et atteint les bibliothèques Python à travers CPython.

Race est un langage généraliste qui compile un programme entier en Rust lisible. Il utilise les bibliothèques Python et
Rust comme dépendances, fait vérifier sa sûreté de la mémoire par rustc, et a un compilateur conçu dès le départ pour
les éditeurs et les assistants d'IA. Ce pari doit être prouvé par des programmes qui fonctionnent, et c'est le rôle de
l'alpha.
</details>

<details>
<summary><b>Qui est le premier utilisateur, et qu'est-ce qui attend plus tard ?</b></summary>

Les développeurs Python dont les programmes sont trop lents, typiquement du traitement de données avec des boucles que
pandas ou NumPy ne savent pas vectoriser. L'alpha est construite pour eux seuls : un programme Python réécrit presque
mot pour mot, qui garde ses bibliothèques et s'exécute nativement. Les crates Rust, l'async, l'extension d'éditeur et le
registre de paquets viennent après. C# et TypeScript ne prêtent que leurs mots-clés (`class`, `interface`, `public`).
Lua, pour les mods de jeux, arrive après la release stable ([roadmap](docs/roadmap.md#phases)), et appeler du code en C,
C++ et assembleur est une idée pour plus tard.
</details>

<details>
<summary><b>Faudra-t-il connaître Rust ?</b></summary>

Non, c'est le but. Race signale ses propres erreurs avant que Rust ne voie le code, traduit celles de rustc sur vos
lignes `.race` (P3), et pilote cargo pour vous (P4). Vous ne voyez Rust que si vous ouvrez la crate générée, qui reste
lisible. Les durées de vie et `unsafe` n'existent que dans la couche 3 (P10), pour qui les demande.
</details>

### Performance et Python

<details>
<summary><b>« 100 fois plus rapide », est-ce mesuré ?</b></summary>

Pas encore : aucun programme Race ne s'exécute avant P3. Le chiffre vient du genre de code de la
[démo pandas](examples/28-pandas-best-trade/main.race), une double boucle sur des flottants, où CPython exécute chaque
itération dans son interpréteur. pandas ne fait que lire le fichier ; la colonne est convertie une fois en liste Race,
puis la boucle s'exécute nativement. Un code qui appelle Python dans sa boucle critique gagne peu, et l'éditeur montre
chaque passage comme un coût.

P5 publie un benchmark reproductible : le même programme en CPython 3.15t, en Race et en Rust écrit à la main, avec le
temps d'exécution, le temps de compilation et la mémoire, et la machine sur laquelle ils ont tourné.
</details>

<details>
<summary><b>Et les paquets Python qui ne supportent pas le free-threading ?</b></summary>

Dans CPython free-threaded, importer une extension native qui ne déclare pas le support du free-threading réactive le
GIL. Race le détecte quand le paquet est ajouté, dit de quel paquet il s'agit et ce que cela change, et exécute le
programme avec le GIL : il reste correct, seul le code Python cesse de s'exécuter en parallèle. Le code parallèle de
Race lui-même (`parallel`, `||>`) n'a jamais besoin du GIL.
</details>

<details>
<summary><b>Jusqu'où va l'interop avec Python ?</b></summary>

Race type les API Python à partir de leurs stubs (`.pyi`), ou en inspectant le module, et chaque appel Python peut
échouer : il s'écrit avec `try` ([décision 0028](docs/decisions/0028-python-calls-use-try.md)). Ce qu'un stub ne décrit
pas, comme des attributs créés à l'exécution, s'atteint comme un `PyObject` et se vérifie à l'exécution du programme.
Les paquets entièrement typés, partiellement typés ou hors de portée seront listés avec l'alpha, d'après ce qu'utilisent
ses testeurs.
</details>

### Sûreté et erreurs

<details>
<summary><b>Comment Race garde-t-il les garanties de Rust s'il cache la possession ?</b></summary>

Race n'émet jamais `unsafe` hors de la couche 3 : la sûreté de la mémoire est vérifiée par rustc sur le code généré, pas
promise par Race. Race choisit entre un déplacement, un emprunt et une copie. Il ne copie que si aucun des deux autres
ne convient, et l'éditeur montre la copie, qui peut ensuite être retirée au cas par cas. Dans une même ligne, il n'ajoute
aucune copie : une ligne qui change ce qu'elle lit encore est une erreur, qui dit comment la couper
([spec, 6.3](docs/spec/race-v0.md#63-assignment)). `class` donne une possession unique explicite là où l'identité compte.
</details>

<details>
<summary><b>Et si l'inférence de la possession s'avère plus difficile que prévu ?</b></summary>

Alors Race ajoute davantage de copies, et les montre, ou refuse davantage de lignes, et dit comment les écrire, plutôt
que de produire des programmes faux. La version prudente est le plan dès le départ
([roadmap, risques](docs/roadmap.md#risks)) : P2 n'est pas terminée tant que chaque copie qu'elle ajoute aux exemples
n'est pas listée, et les versions suivantes les retirent au cas par cas.
</details>

<details>
<summary><b>Que se passe-t-il quand une erreur vient de rustc ou de Python, dans un code que je n'ai pas écrit ?</b></summary>

Elle vous parvient dans le même format, sur la ligne `.race` qui l'a causée
([décision 0032](docs/decisions/0032-errors-and-docs-in-race-terms.md)) : les source maps mènent du Rust généré jusqu'à
Race, et une trace Python montre les lignes `.race` qui ont mené à l'appel. Quand Race ne sait pas reformuler une
erreur, il l'affiche quand même sur la bonne ligne, avec le message d'origine : rien n'est caché.
</details>

<details>
<summary><b>Comment déboguerai-je un programme Race ?</b></summary>

Dans l'alpha, par des erreurs et des paniques qui pointent vers des lignes `.race`. Les points d'arrêt et les variables
dans les fichiers `.race` demandent un adaptateur de débogage qui les projette sur le Rust généré à travers les source
maps ; il est prévu avec l'extension VS Code (P6) et n'est pas encore conçu.
</details>

<details>
<summary><b>Les téléchargements sont-ils sûrs ?</b></summary>

Rien n'est téléchargé sans une version épinglée et une somme de contrôle : les lockfiles de cargo et de uv les
enregistrent pour les crates et les paquets Python, et `race.lock` pour le runtime Python et les paquets Race. Le
registre de paquets de P11 signe ce qu'il sert.
</details>

### IA

<details>
<summary><b>Pourquoi quelqu'un qui code avec un assistant d'IA aurait-il besoin de Race ?</b></summary>

Les assistants écrivent facilement du Python, mais il s'exécute lentement ; ils écrivent du Rust rapide au prix de plus
d'allers-retours avec le vérificateur d'emprunts. Race leur demande moins : une grammaire régulière, un formateur, et
des erreurs qui portent leur correction, en JSON (P3) et à travers un serveur MCP (P7). Ses vérifications trouvent avant
l'exécution ce que Python ne trouve que pendant : les mauvais types, les erreurs non traitées, les cas de `match`
manquants.
</details>

### Le projet

<details>
<summary><b>La roadmap est-elle réaliste pour une seule personne ?</b></summary>

La roadmap est une estimation, environ 70 semaines à plein temps, et elle est faite pour survivre à ses erreurs. Chaque
phase se termine par une démo, une tâche qui prend le double de son estimation est réduite, les idées hors de la phase
attendent dans [IDEAS.md](IDEAS.md), et l'alpha est le seul objectif jusqu'à sa sortie. Les phases suivantes seront
replanifiées avec ce que rapportent ses testeurs.
</details>

<details>
<summary><b>Le langage est-il stable ? Comment puis-je aider ?</b></summary>

La syntaxe est définitive depuis décembre 2026 (décisions 0055 à 0069). Le reste, comme la bibliothèque standard, peut
changer jusqu'à la release stable, chaque fois avec une [décision](docs/decisions/). Aujourd'hui, la meilleure aide est
une issue : une question, un programme que vous aimeriez écrire en Race, ou un point de la conception avec lequel vous
n'êtes pas d'accord. Le code est open source, sous MIT ou Apache-2.0, et [CONTRIBUTING.fr.md](CONTRIBUTING.fr.md)
explique comment contribuer.
</details>

<details>
<summary><b>Race aura-t-il ses propres bibliothèques ?</b></summary>

Une bibliothèque standard v0 ([spec, section 15](docs/spec/race-v0.md#15-standard-library-v0)) couvre le texte, les
fichiers, le temps, les mathématiques et les collections. Pour le reste, Race utilise crates.io et PyPI plutôt que de
les reconstruire. P8 décide quels besoins courants, comme JSON, les regex ou HTTP, ont un module standard et lesquels
une crate recommandée, et le registre de P11 accueille les paquets Race.
</details>

## Compiler depuis les sources

Le [dev container](.devcontainer/) a chaque outil à la version que le dépôt épingle
([décision 0040](docs/decisions/0040-pinned-toolchains.md)) : ouvrez le dossier dans VS Code avec Dev Containers, ou
dans GitHub Codespaces. Sans lui, installez le [SDK .NET](https://dotnet.microsoft.com/download) de `global.json`,
[rustup](https://rustup.rs), qui installe le Rust de `rust-toolchain.toml`, [uv](https://docs.astral.sh/uv/), qui
installe le Python de `.python-version` et les outils de `eng/`, et [just](https://just.systems) 1.56 ou plus récent.

```sh
just setup                          # outils et paquets .NET, outils de eng/, hooks git
just test                           # tous les tests, exemples de référence compris
just race fmt --check examples      # la commande race, lancée depuis les sources
just publish win-x64                # un binaire race natif dans artifacts/, comme le construit une release
just --list                         # toutes les commandes ; `just ci` lance ce que lance la CI
```

[docs/architecture.md](docs/architecture.md) explique comment le compilateur est construit.

## Dépôt

| Chemin | Contenu |
|--------|---------|
| [docs/](docs/README.md) | Chaque document, selon ce que vous voulez faire, et le [glossaire](docs/glossary.md) de leurs termes |
| [docs/getting-started.md](docs/getting-started.md) | Un premier fichier formaté, et une erreur expliquée |
| [docs/spec/race-v0.md](docs/spec/race-v0.md) | Spécification du langage v0 |
| [docs/spec/racedoc.md](docs/spec/racedoc.md) | RaceDoc, le format des commentaires de documentation |
| [docs/spec/grammar.ebnf](docs/spec/grammar.ebnf) | Grammaire formelle |
| [docs/cli.fr.md](docs/cli.fr.md) | La commande `race` : commandes, options, codes de sortie |
| [docs/diagnostics.fr.md](docs/diagnostics.fr.md) | Chaque erreur et chaque avertissement, avec son code et son explication |
| [docs/architecture.md](docs/architecture.md) | Comment le compilateur est construit, et où chaque phase s'y ajoute |
| [docs/releasing.md](docs/releasing.md) | Versions, releases, et ce que contient une release |
| [docs/decisions/](docs/decisions/) | Journal des décisions |
| [docs/roadmap.md](docs/roadmap.md) | Phases, versions et règles |
| [apps/Race.Cli/](apps/Race.Cli/) | La commande `race` : `race fmt` aujourd'hui, les autres commandes en P4 |
| [examples/](examples/) | 35 exemples de référence avec leur Rust attendu |
| [packages/Race.Syntax/](packages/Race.Syntax/) | Lexer, passe de layout, arbre syntaxique ([Syntax.xml](packages/Race.Syntax/Syntax.xml)), parser, lecteur RaceDoc et formateur |
| [packages/Race.Syntax.Generator/](packages/Race.Syntax.Generator/) | Générateur de source des classes de l'arbre syntaxique |
| [packages/race-std/](packages/race-std/) | Le côté Rust de la bibliothèque de Race : les erreurs et leurs traces, les indices et le texte |
| [tests/](tests/) | Les tests, chaque famille avec sa commande ([tests/README.md](tests/README.md)) |
| [eng/](eng/) | Scripts de build (la version de la prochaine release, la vérification des messages de commit, la vérification d'un binaire) et les outils en ligne de commande épinglés |
| [branding/](branding/README.md) | Les logos, icônes et couleurs de RaceLang, et leurs règles d'utilisation |
| [Justfile](Justfile) | Commandes du projet : `just --list` ; `just ci` lance ce que lance la CI |
| [.devcontainer/](.devcontainer/) | L'environnement de développement, avec chaque outil à sa version épinglée |
| [AGENTS.md](AGENTS.md) | Comment travailler sur le dépôt, pour les personnes et les agents d'IA |
| [STATUS.md](STATUS.md), [IDEAS.md](IDEAS.md) | État hebdomadaire, idées mises de côté pour des phases suivantes |
| [CONTRIBUTING.fr.md](CONTRIBUTING.fr.md), [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) | Comment contribuer, d'une branche à une release, et le code de conduite |
| [SUPPORT.md](SUPPORT.md), [SECURITY.md](SECURITY.md) | Où poser une question, comment signaler une vulnérabilité |
| [CHANGELOG.md](CHANGELOG.md), [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) | Ce qui a changé à chaque release, les licences des bibliothèques de `race` |

## Licence

RaceLang est développé par Permasoft Co. LLC et disponible sous la [licence MIT](LICENSE-MIT) ou la
[licence Apache 2.0](LICENSE-APACHE), au choix ([décision 0036](docs/decisions/0036-dual-license.md)). RaceLang™ est une
marque de Permasoft Co. LLC ([décision 0039](docs/decisions/0039-product-name-racelang.md)).
