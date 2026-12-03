# La commande race

[English](cli.md) · Français

<!-- Translates cli.md at sha256 04239226aa36: when the English changes, translate the change, then write its new
sha256, which the test TranslatedDocumentsTests gives. -->

Pour les personnes qui lancent `race` : ses commandes, ses options, la langue de ses messages et ses codes de sortie.
Le `race --help` de chaque commande affiche la même chose, dans votre langue. Les programmes Race ne s'exécutent pas
encore ; la dernière section dit comment leurs codes de sortie sont prévus.

## Commandes

| Commande | Ce qu'elle fait |
|----------|-----------------|
| `race fmt [--check] [<chemins>...]` | Formate les fichiers `.race` dans leur forme canonique (spec 3.5), sur place. Les dossiers sont parcourus récursivement à la recherche des fichiers `.race`, en majuscules ou en minuscules, sauf ceux dont le nom commence par un point ; le chemin par défaut est le dossier courant. Un fichier qui a des erreurs, ou qui n'est pas en UTF-8, est laissé tel quel et signalé. Un lien symbolique est formaté à travers, et un fichier garde ses droits. Avec `--check`, rien ne change et la commande échoue si un fichier n'est pas dans sa forme canonique. |
| `race explain <diagnostic>` | Explique un diagnostic : ce qui s'est passé, pourquoi, et comment le corriger, avec un exemple. Prend son nom, `declare-with-is`, ou son code, `4501` ou `0x4501`, en majuscules ou en minuscules. [diagnostics.fr.md](diagnostics.fr.md) les liste tous. |

`new`, `build`, `run`, `check`, `test` et `clean` arrivent avec P4 ([roadmap](roadmap.md)).

## Options

| Option | Sens |
|--------|------|
| `-h`, `--help` | Affiche l'utilisation, les commandes, les options et les codes de sortie. |
| `--version` | Affiche la version de `race`, la configuration et le commit de sa compilation : `race 2026.11.0-dev (release, 1a2b3c4)`. |
| `--lang <en\|fr>` | La langue des messages ; elle vaut pour toutes les commandes. Elle prend une étiquette BCP 47, ramenée à sa langue : `fr-CA` donne le français. |

## Messages

Chaque erreur a un nom et un code (décision 0042) : `erreur[declare-with-is] : message`, puis, pour une erreur dans
un source, son emplacement, son code, en sourdine, et sa ligne : ` --> main.race:3:18  4501` ; une erreur de la ligne
de commande se termine par son code. Le nom et le code sont les mêmes dans toutes les langues ;
[diagnostics.fr.md](diagnostics.fr.md) explique chacun. Dans un terminal, la sortie est en couleurs ; dans un fichier,
un tube ou la CI, c'est du texte brut, jamais coupé. `NO_COLOR` retire aussi les couleurs dans un terminal.

## Langue

La langue des messages est, dans l'ordre (décision 0045) :

1. `--lang`, qui refuse une langue que Race ne parle pas ;
2. la variable d'environnement `RACE_LANG`, comme `RACE_LANG=fr`, ignorée quand Race ne parle pas sa langue ;
3. la langue du système : sous Linux et macOS, `LC_ALL`, puis `LC_MESSAGES`, puis `LANG` ; sous Windows, la langue
   d'affichage ;
4. l'anglais.

Les nombres suivent les formats de la langue demandée, avec sa région : `fr-CA` écrit le français avec les formats
canadiens. [translating.md](translating.md) explique comment ajouter une langue.

## Codes de sortie

| Code | Sens | Diagnostics |
|------|------|-------------|
| `0` | Succès. | aucun |
| `1` | Un problème a été trouvé : une erreur dans un fichier, un fichier impossible à lire ou à écrire, ou, avec `--check`, un fichier à formater. | catégories `2` à `D` |
| `2` | La ligne de commande est incorrecte : une commande ou une option inconnue, un chemin qui n'existe pas, un code inconnu pour `race explain`. | catégorie `1` |
| `101` | Un bug de `race` : signalez-le sur <https://github.com/doozynvcs/racelang/issues>. | catégorie `F` |

Les codes sont définis une seule fois, dans `apps/Race.Cli/ExitCode.cs` (décision 0035), et restent entre 0 et 255,
pour que chaque shell les reçoive entiers. `race` n'utilise pas les codes de `sysexits.h` (64 à 78) : cargo et rustc,
que les utilisateurs de Race rencontrent aussi, utilisent 0, 1 et 101.

## Codes de sortie des programmes Race (P3)

Un programme Race s'exécute sous la forme du Rust que Race génère. Les [exemples de référence](../examples/) fixent
ce qu'il fait :

- `private fn main()` se termine : code `0`.
- `private fn main() ! Error` échoue : la sortie d'erreur reçoit `error: ` et le message, les lignes `.race` par où
  l'erreur est passée, puis chaque cause de la même façon, et le code est `1` (spec 4.5 et 11, règle 7 de la spec 17).
- Un appel Python échoue et son `PyError` atteint la fin de `main` : de même, avec la trace Python après les lignes
  `.race`, et le code est `1` (spec 14, règle 8 de la spec 17).
- Le programme panique : Rust affiche le message de la panique et le code est `101`. Avec `panic = "abort"`, que le
  profil `prod` prévoit (roadmap, organisation d'un projet), le processus est arrêté par `SIGABRT` à la place : un
  shell POSIX indique `134`.
