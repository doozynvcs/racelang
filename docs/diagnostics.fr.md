# Diagnostics

<!-- Written by tests/Race.Syntax.Tests/Diagnostics/DiagnosticReferenceTests.cs from DiagnosticCatalog and Resources/Explanations.resx: change those, then run `just update-expected`. -->

Chaque erreur et chaque avertissement de Race a un code stable, `RACECCSSEEE` : deux chiffres de catégorie, deux de
sous-catégorie et trois d'élément (décision 0042). Un code ne change jamais et n'est jamais donné à un autre diagnostic,
et `race explain <code>` affiche son explication dans votre langue. Une entrée prévue appartient à une phase suivante :
Race ne la signale pas encore. Une catégorie sans entrée garde son numéro pour sa phase.

| Catégorie | Nom | Phase | Entrées |
|---|---|---|---|
| `RACE01` | La ligne de commande | P1 | 7 |
| `RACE02` | Configuration du projet (race.toml, race.lock) | P4 | 0 |
| `RACE03` | Fichiers | P1 | 2 |
| `RACE04` | Structure lexicale | P1 | 16 |
| `RACE05` | Indentation et jonction des lignes | P1 | 6 |
| `RACE06` | Syntaxe | P1 | 31 |
| `RACE07` | RaceDoc | P2 | 17 |
| `RACE08` | Formatage | P1 | 0 |
| `RACE09` | Noms, portées, modules et visibilité | P2 | 0 |
| `RACE10` | Types et inférence | P2 | 0 |
| `RACE11` | Sémantique et flot de contrôle | P2 | 0 |
| `RACE12` | Possession et copies | P2 | 1 |
| `RACE13` | Concurrence | P2 | 0 |
| `RACE14` | Style et conventions | P2 | 0 |
| `RACE15` | Génération de Rust | P3 | 0 |
| `RACE16` | Erreurs de rustc et de cargo | P3 | 0 |
| `RACE17` | La toolchain embarquée | P3 | 0 |
| `RACE18` | Interopérabilité Python | P5 | 0 |
| `RACE19` | Interopérabilité Rust (use rust) | P8 | 0 |
| `RACE20` | Interopérabilité Lua, réservée | later | 0 |
| `RACE21` | Interopérabilité JavaScript avec Bun, réservée | later | 0 |
| `RACE22` | Paquets et dépendances | P5 | 0 |
| `RACE23` | Compilation, empaquetage et publication | P4 | 0 |
| `RACE24` | Exécution des programmes Race | P3 | 0 |
| `RACE25` | Langues et ressources | P1 | 0 |
| `RACE99` | Bugs de race | P1 | 1 |

## RACE01 La ligne de commande

### RACE0101 Commandes, options et arguments

#### RACE0101001 `unknown-command`

Gravité : erreur. Statut : implémenté (P1).

Le premier mot après race nomme une commande, et race n'a aucune commande de ce nom. `race --help` liste les commandes ;
les autres arrivent dans des phases suivantes (P4).

Faux :

```sh
race build
```

Juste :

```sh
race fmt
```

#### RACE0101002 `unknown-option`

Gravité : erreur. Statut : implémenté (P1).

Un argument qui commence par `-` est une option, et cette commande n'en a aucune de ce nom. `race <commande> --help`
liste les options d'une commande.

Faux :

```sh
race fmt --fix
```

Juste :

```sh
race fmt --check
```

#### RACE0101003 `unknown-language`

Gravité : erreur. Statut : implémenté (P1).

`--lang` choisit la langue des messages parmi celles que Race parle : `en` et `fr`. Sans elle, race parle la langue du
système, ou l'anglais.

Faux :

```sh
race --lang de --help
```

Juste :

```sh
race --lang fr --help
```

#### RACE0101004 `invalid-command-line`

Gravité : erreur. Statut : implémenté (P1).

La ligne de commande ne correspond pas à ce que la commande accepte : une option sans sa valeur, ou trop d'arguments. Le
message dit ce qui manque ; `race <commande> --help` montre la forme.

Faux :

```sh
race --lang
```

Juste :

```sh
race --lang fr --help
```

#### RACE0101005 `unknown-diagnostic`

Gravité : erreur. Statut : implémenté (P1).

`race explain` prend le code d'un diagnostic, comme `RACE0605001`, ou son nom, comme `declare-with-is`.
docs/diagnostics.md liste tous les codes.

Faux :

```sh
race explain RACE0000000
```

Juste :

```sh
race explain RACE0605001
```

### RACE0102 Chemins

#### RACE0102001 `no-such-path`

Gravité : erreur. Statut : implémenté (P1).

Un chemin de la ligne de commande ne désigne aucun fichier ni dossier. Un chemin relatif part du dossier courant.

Faux :

```sh
race fmt srcs
```

Juste :

```sh
race fmt src
```

#### RACE0102002 `not-race-file`

Gravité : erreur. Statut : implémenté (P1).

Un fichier nommé sur la ligne de commande serait lu, et peut-être réécrit, comme du Race, mais son nom ne finit pas par
`.race`. race le refuse plutôt que de modifier un fichier d'un autre langage.

Faux :

```sh
race fmt notes.txt
```

Juste :

```sh
race fmt main.race
```

## RACE03 Fichiers

### RACE0301 Lecture et écriture

#### RACE0301001 `file-access`

Gravité : erreur. Statut : implémenté (P1).

race n'a pas pu lire ou écrire un fichier : il n'en a peut-être pas le droit, ou un autre programme le tient. Le fichier
reste tel quel ; le message donne la raison du système.

#### RACE0301002 `file-not-utf8`

Gravité : erreur. Statut : implémenté (P1).

Toute source Race est du texte UTF-8. Ce fichier a des octets qui ne sont pas de l'UTF-8 : race le laisse tel quel
plutôt que de les remplacer. Enregistrez le fichier en UTF-8 dans votre éditeur.

## RACE04 Structure lexicale

### RACE0401 Noms

#### RACE0401001 `non-ascii-name`

Gravité : erreur. Statut : implémenté (P1).

Dans Race v0, un nom n'utilise que des lettres ASCII, des chiffres et `_`, parce que le Rust que Race génère doit
l'utiliser aussi. Toutes les lettres sont permises dans le texte et les commentaires.

Faux :

```race
café is 1
```

Juste :

```race
cafe is 1
```

### RACE0402 Nombres

#### RACE0402001 `invalid-number`

Gravité : erreur. Statut : implémenté (P1).

Un nombre a les chiffres de sa base, avec `_` seulement entre deux chiffres pour les grouper : `1_000_000`, `0xFF`,
`0b1010`, `0o755`.

Faux :

```race
limit is 1__000
```

Juste :

```race
limit is 1_000
```

#### RACE0402002 `float-without-fraction`

Gravité : erreur. Statut : implémenté (P1).

Un nombre à virgule a des chiffres des deux côtés de son point, pour que `1.` ne se lise jamais comme le début d'un
appel de méthode. Écrivez `1.0`.

Faux :

```race
rate is 1.
```

Juste :

```race
rate is 1.0
```

#### RACE0402003 `number-suffix`

Gravité : erreur. Statut : implémenté (P1).

Un nombre n'a pas de suffixe de type : son type vient du contexte, ou d'une conversion comme `u8(10)`.

Faux :

```race
size is 10u8
```

Juste :

```race
size is u8(10)
```

### RACE0403 Caractères et texte

#### RACE0403001 `unterminated-char`

Gravité : erreur. Statut : implémenté (P1).

Un caractère est un seul caractère entre apostrophes : `'a'`. L'apostrophe fermante manque sur sa ligne.

Faux :

```race
letter is 'a
```

Juste :

```race
letter is 'a'
```

#### RACE0403002 `invalid-char`

Gravité : erreur. Statut : implémenté (P1).

Un caractère contient exactement un caractère. Pour plusieurs caractères, ou aucun, écrivez un texte entre guillemets.

Faux :

```race
word is 'ab'
```

Juste :

```race
word is "ab"
```

#### RACE0403003 `invalid-escape`

Gravité : erreur. Statut : implémenté (P1).

Une barre oblique inverse dans un texte commence un échappement : `\n`, `\r`, `\t`, `\0`, `\\`, `\"`, `\'` ou
`\u{20AC}`. Pour écrire la barre elle-même, doublez-la.

Faux :

```race
path is "\q"
```

Juste :

```race
path is "\\q"
```

#### RACE0403004 `unterminated-text`

Gravité : erreur. Statut : implémenté (P1).

Un texte se termine par son guillemet fermant sur sa ligne. Pour un texte sur plusieurs lignes, utilisez `"""`.

Faux :

```race
print("Hello)
```

Juste :

```race
print("Hello")
```

#### RACE0403005 `multiline-text-opening`

Gravité : erreur. Statut : implémenté (P1).

Un texte sur plusieurs lignes commence à la ligne qui suit son `"""` ouvrant : rien ne peut suivre `"""` sur sa ligne.

Faux :

```race
report is """Total
    """
```

Juste :

```race
report is """
    Total
    """
```

#### RACE0403006 `multiline-text-closing`

Gravité : erreur. Statut : implémenté (P1).

Le `"""` fermant est seul sur sa ligne, parce que son indentation est retirée de chaque ligne du texte.

Faux :

```race
report is """
    Total"""
```

Juste :

```race
report is """
    Total
    """
```

#### RACE0403007 `multiline-text-indentation`

Gravité : erreur. Statut : implémenté (P1).

L'indentation du `"""` fermant est retirée de chaque ligne du texte : aucune ligne ne peut être moins indentée que lui.

Faux :

```race
report is """
  Total
    """
```

Juste :

```race
report is """
    Total
    """
```

#### RACE0403008 `lone-brace`

Gravité : erreur. Statut : implémenté (P1).

Dans un texte, `{` ouvre un emplacement et `}` le ferme. Une accolade qui appartient au texte se double : `{{` et `}}`.

Faux :

```race
print("a } b")
```

Juste :

```race
print("a }} b")
```

#### RACE0403009 `unclosed-hole`

Gravité : erreur. Statut : implémenté (P1).

Un emplacement de texte, `{expression}`, se termine par `}` sur la même ligne. Une accolade qui appartient au texte se
double : `{{`.

Faux :

```race
print("Total: {total")
```

Juste :

```race
print("Total: {total}")
```

#### RACE0403010 `invalid-format-spec`

Gravité : erreur. Statut : implémenté (P1).

Un format après le `:` d'un emplacement suit Rust : `[[remplissage]alignement][signe][#][0][largeur][.précision][type]`.
Le type vient de la valeur : les `f`, `d` et `s` de Python sont inutiles.

Faux :

```race
print("{price:.2f}")
```

Juste :

```race
print("{price:.2}")
```

### RACE0404 Caractères qui ne commencent rien

#### RACE0404001 `unexpected-character`

Gravité : erreur. Statut : implémenté (P1).

Ce caractère ne commence ni un nom, ni un nombre, ni un opérateur, ni un texte. Race n'a pas de `;`, pas de `\` pour
continuer une ligne, et ses commentaires commencent par `//`.

Faux :

```race
total is 1;
```

Juste :

```race
total is 1
```

#### RACE0404002 `text-direction`

Gravité : erreur. Statut : implémenté (P1).

Certains caractères Unicode changent le sens du texte autour d'eux (U+202A à U+202E, U+2066 à U+2069). Dans un
commentaire ou un littéral, ils peuvent faire afficher le code dans un autre ordre que celui que le compilateur lit
(Trojan Source). Supprimez-les ; un texte qui en a besoin écrit son échappement, comme `\u{202E}`.

Juste :

```race
mark is "\u{202E}"
```

## RACE05 Indentation et jonction des lignes

### RACE0501 Indentation

#### RACE0501001 `tab-indentation`

Gravité : erreur. Statut : implémenté (P1).

Race n'indente qu'avec des espaces, 4 par niveau, pour que tous les éditeurs montrent les mêmes blocs. Remplacez les
tabulations de l'indentation par des espaces ; `race fmt` les garde justes ensuite.

#### RACE0501002 `misaligned-dedent`

Gravité : erreur. Statut : implémenté (P1).

Une ligne qui termine un bloc revient à l'indentation d'un bloc qui l'entoure. Celle-ci s'arrête entre deux niveaux.

Faux :

```race
if ready
    go()
  stop()
```

Juste :

```race
if ready
    go()
stop()
```

#### RACE0501003 `unexpected-indentation`

Gravité : erreur. Statut : implémenté (P1).

Une ligne n'est plus indentée que pour ouvrir le bloc de la ligne du dessus, comme un `if` ou un `fn`. Ici, la ligne du
dessus n'ouvre aucun bloc.

Faux :

```race
total is 1
    print(total)
```

Juste :

```race
total is 1
print(total)
```

#### RACE0501004 `expected-block`

Gravité : erreur. Statut : implémenté (P1).

Une ligne comme `if`, `for` ou `fn` est suivie de son bloc, indenté d'un niveau de plus. Un bloc vide contient `pass`.

Faux :

```race
if ready
go()
```

Juste :

```race
if ready
    go()
```

### RACE0502 Jonction des lignes

#### RACE0502001 `continuation-indentation`

Gravité : erreur. Statut : implémenté (P1).

Une ligne qui commence par `.`, `|>`, `||>` ou `|*>` continue la ligne du dessus, et elle est plus indentée qu'elle pour
que le lecteur voie qu'elle en fait partie.

Faux :

```race
names is people
|> map(p => p.name)
```

Juste :

```race
names is people
    |> map(p => p.name)
```

#### RACE0502002 `unclosed-bracket`

Gravité : erreur. Statut : implémenté (P1).

Une `(`, `[` ou `{` se ferme avant que l'instruction suivante commence. Race la ferme à cet endroit pour continuer, et
désigne le crochet resté ouvert.

Faux :

```race
print(max(1, 2)
```

Juste :

```race
print(max(1, 2))
```

## RACE06 Syntaxe

### RACE0601 Jetons et séparateurs

#### RACE0601001 `expected-token`

Gravité : erreur. Statut : implémenté (P1).

La grammaire attend ici un mot ou un symbole précis, que le message nomme. Ajoutez-le, ou vérifiez la ligne du dessus.

Faux :

```race
for x
    pass
```

Juste :

```race
for x in xs
    pass
```

#### RACE0601002 `unexpected-token`

Gravité : erreur. Statut : implémenté (P1).

L'instruction est complète, et autre chose la suit sur la ligne. Race a une instruction par ligne.

Faux :

```race
total is 1 2
```

Juste :

```race
total is 1 + 2
```

#### RACE0601003 `missing-comma`

Gravité : erreur. Statut : implémenté (P1).

Deux éléments d'une liste, d'arguments ou de paramètres se suivent sans la `,` qui les sépare.

Faux :

```race
print(a b)
```

Juste :

```race
print(a, b)
```

### RACE0602 Expressions

#### RACE0602001 `expected-expression`

Gravité : erreur. Statut : implémenté (P1).

Une valeur est attendue ici : un littéral, un nom, un appel, une opération. Le message dit ce qui a été trouvé à la
place.

Faux :

```race
total is 1 +
```

Juste :

```race
total is 1 + 2
```

#### RACE0602002 `conditional-without-then`

Gravité : erreur. Statut : implémenté (P1).

Une valeur conditionnelle s'écrit `if condition then a else b`. Un `if` qui ouvre un bloc est une instruction à part
entière.

Faux :

```race
size is if big 2 else 1
```

Juste :

```race
size is if big then 2 else 1
```

#### RACE0602003 `conditional-without-else`

Gravité : erreur. Statut : implémenté (P1).

Une valeur conditionnelle a ses deux branches : une valeur pour chaque cas. Ajoutez `else` et la valeur à utiliser quand
la condition est fausse.

Faux :

```race
size is if big then 2
```

Juste :

```race
size is if big then 2 else 1
```

#### RACE0602004 `chained-comparison`

Gravité : erreur. Statut : implémenté (P1).

Race n'enchaîne pas les comparaisons : `0 <= x < 10` comparerait un `bool` à `10`. Reliez deux comparaisons par `and`.

Faux :

```race
if 0 <= x < 10
    pass
```

Juste :

```race
if 0 <= x and x < 10
    pass
```

### RACE0603 Déclarations et types

#### RACE0603001 `expected-declaration`

Gravité : erreur. Statut : implémenté (P1).

Un fichier contient des lignes `module` et `use`, puis des déclarations : fonctions, types, constantes. Les instructions
vont dans une fonction.

Faux :

```race
1 + 2
```

Juste :

```race
private const THREE = 1 + 2
```

#### RACE0603002 `missing-visibility`

Gravité : erreur. Statut : implémenté (P1).

Chaque déclaration dit qui peut l'utiliser, `private`, `internal` ou `public`, parce que Race n'a pas de visibilité par
défaut : le choix est fait, jamais supposé.

Faux :

```race
fn main
    pass
```

Juste :

```race
private fn main
    pass
```

#### RACE0603003 `code-outside-function`

Gravité : erreur. Statut : implémenté (P1).

Les instructions s'exécutent dans une fonction. Un programme commence par `private fn main`, qui contient les
instructions à exécuter.

Faux :

```race
print(1)
```

Juste :

```race
private fn main
    print(1)
```

#### RACE0603004 `expected-type`

Gravité : erreur. Statut : implémenté (P1).

Un type est attendu ici, après un `:` ou dans une signature : `int`, `text`, `Product`, `int[]`, `text?`.

Faux :

```race
private fn square(x: ) -> int
    return x * x
```

Juste :

```race
private fn square(x: int) -> int
    return x * x
```

#### RACE0603005 `reserved-word`

Gravité : erreur. Statut : implémenté (P1).

`async`, `await`, `partial`, `spawn` et `unsafe` sont réservés à des versions futures de Race, pour qu'un programme
écrit aujourd'hui fonctionne encore alors. Choisissez un autre nom.

Faux :

```race
spawn is 1
```

Juste :

```race
spawned is 1
```

### RACE0604 Instructions et motifs

#### RACE0604001 `expected-pattern`

Gravité : erreur. Statut : implémenté (P1).

Un motif est attendu ici : une valeur, un nom, `_`, une variante comme `Done(id)`, ou `some v`.

Faux :

```race
match code
    => print(code)
```

Juste :

```race
match code
    _ => print(code)
```

#### RACE0604002 `expected-arrow`

Gravité : erreur. Statut : implémenté (P1).

Un bras de `match` est un motif, puis `=>` et ce qu'il faut faire sur la même ligne, ou un bloc en dessous.

Faux :

```race
match code
    404 print("lost")
```

Juste :

```race
match code
    404 => print("lost")
```

#### RACE0604003 `else-without-if`

Gravité : erreur. Statut : implémenté (P1).

Un `else` continue le `if` juste au-dessus de lui, à la même indentation. Alignez-le sur son `if`, ou supprimez-le.

Faux :

```race
print(0)
else
    print(1)
```

Juste :

```race
if ready
    print(0)
else
    print(1)
```

### RACE0605 Habitudes d'autres langages

#### RACE0605001 `declare-with-is`

Gravité : erreur. Statut : implémenté (P1).

Race déclare un nom avec `is` et change la valeur d'un nom `mut` avec `=` : une déclaration et une modification ne se
ressemblent jamais.

Faux :

```race
total: float = 0.0
```

Juste :

```race
total: float is 0.0
```

#### RACE0605002 `let-and-var`

Gravité : erreur. Statut : implémenté (P1).

Race déclare un nom sans mot-clé : `total is 0`, ou `mut total is 0` pour un nom dont la valeur change.

Faux :

```race
let total = 0
```

Juste :

```race
total is 0
```

#### RACE0605003 `no-def`

Gravité : erreur. Statut : implémenté (P1).

Race déclare un nom avec `nom is valeur` ; le `def nom as valeur` d'anciens documents n'existe plus.

Faux :

```race
def total as 0
```

Juste :

```race
total is 0
```

#### RACE0605004 `python-def`

Gravité : erreur. Statut : implémenté (P1).

Race déclare une fonction avec `fn`, sa visibilité et le type de chaque paramètre, sans `:` en fin de ligne.

Faux :

```race
def greet(name):
    pass
```

Juste :

```race
private fn greet(name: text)
    pass
```

#### RACE0605005 `python-import`

Gravité : erreur. Statut : implémenté (P1).

Race importe avec `use` : `use python pandas as pd` pour un paquet Python, `use std:math` pour la bibliothèque standard.

Faux :

```race
import pandas as pd
```

Juste :

```race
use python pandas as pd
```

#### RACE0605006 `python-lambda`

Gravité : erreur. Statut : implémenté (P1).

Une valeur de fonction s'écrit `x => expression`, sans `lambda`, et `(a, b) => a + b` pour plusieurs paramètres.

Faux :

```race
xs |> map(lambda x: x * 2)
```

Juste :

```race
xs |> map(x => x * 2)
```

#### RACE0605007 `f-string`

Gravité : erreur. Statut : implémenté (P1).

Tout texte est interpolé en Race : `"Total: {total}"` n'a pas besoin de `f` avant son guillemet.

Faux :

```race
print(f"Total: {total}")
```

Juste :

```race
print("Total: {total}")
```

#### RACE0605008 `elif`

Gravité : erreur. Statut : implémenté (P1).

Race écrit `else if`, pas `elif`.

Faux :

```race
if x < 0
    print(1)
elif x > 0
    print(2)
```

Juste :

```race
if x < 0
    print(1)
else if x > 0
    print(2)
```

#### RACE0605009 `use-and`

Gravité : erreur. Statut : implémenté (P1).

Race écrit les opérateurs logiques en mots : `and`, pas `&&`.

Faux :

```race
if a && b
    pass
```

Juste :

```race
if a and b
    pass
```

#### RACE0605010 `use-or`

Gravité : erreur. Statut : implémenté (P1).

Race écrit les opérateurs logiques en mots : `or`, pas `||`.

Faux :

```race
if a || b
    pass
```

Juste :

```race
if a or b
    pass
```

#### RACE0605011 `use-not`

Gravité : erreur. Statut : implémenté (P1).

Race écrit les opérateurs logiques en mots : `not x`, pas `!x`.

Faux :

```race
if !done
    pass
```

Juste :

```race
if not done
    pass
```

#### RACE0605012 `named-argument-equals`

Gravité : erreur. Statut : implémenté (P1).

Un argument nommé s'écrit avec `:`, `port: 9000`, comme un champ ; `=` ne fait que changer une variable.

Faux :

```race
connect(port=9000)
```

Juste :

```race
connect(port: 9000)
```

#### RACE0605013 `header-colon`

Gravité : erreur. Statut : implémenté (P1).

Un bloc commence par son indentation : la première ligne d'un `if`, d'un `for` ou d'un `fn` n'a pas besoin de `:` à la
fin.

Faux :

```race
for n in range(3):
    print(n)
```

Juste :

```race
for n in range(3)
    print(n)
```

#### RACE0605014 `braces-block`

Gravité : erreur. Statut : implémenté (P1).

Race marque les blocs par l'indentation, pas par des accolades : supprimez `{` et `}`, et indentez les lignes du bloc de
4 espaces.

Faux :

```race
if ready {
    go()
}
```

Juste :

```race
if ready
    go()
```

#### RACE0605015 `equals-in-condition`

Gravité : erreur. Statut : implémenté (P1).

`=` change la valeur d'une variable, dans une instruction à part. Pour comparer deux valeurs, écrivez `==`.

Faux :

```race
if x = 1
    pass
```

Juste :

```race
if x == 1
    pass
```

#### RACE0605016 `inheritance`

Gravité : erreur. Statut : implémenté (P1).

Race n'a pas d'héritage : les types partagent un comportement par des interfaces, `implements`, et partagent des données
en contenant des valeurs d'autres types.

Faux :

```race
private class Circle(Shape)
    pass
```

Juste :

```race
private class Circle implements Shape
    pass
```

## RACE07 RaceDoc

### RACE0701 Place des commentaires de documentation

#### RACE0701001 `missing-doc`

Gravité : avertissement. Statut : prévu (P2).

Un élément ou un membre `public` n'a pas de commentaire de documentation (racedoc.md, section 6).

#### RACE0701002 `misplaced-doc`

Gravité : erreur. Statut : prévu (P2).

Un commentaire de documentation ne documente rien, ou `@example setup` est hors du commentaire de module.

#### RACE0701003 `empty-summary`

Gravité : avertissement. Statut : prévu (P2).

Un commentaire de documentation commence par une balise, sans sa phrase de résumé.

### RACE0702 Balises

#### RACE0702001 `missing-param-doc`

Gravité : erreur. Statut : prévu (P2).

Une fonction ou une variante documentée ne documente pas chaque paramètre ou champ.

#### RACE0702002 `unknown-param`

Gravité : erreur. Statut : prévu (P2).

`@param` nomme un paramètre ou un champ qui n'existe pas.

#### RACE0702003 `duplicate-tag`

Gravité : erreur. Statut : prévu (P2).

Le même `@param` ou `@fails` apparaît deux fois, ou `@returns` deux fois.

#### RACE0702004 `tag-order`

Gravité : avertissement. Statut : prévu (P2).

Les balises ne suivent pas l'ordre de racedoc.md, section 2, ou `@param` pas l'ordre de la signature.

#### RACE0702005 `returns-without-result`

Gravité : erreur. Statut : prévu (P2).

`@returns` documente une fonction qui n'a pas de résultat.

#### RACE0702006 `unknown-fails`

Gravité : erreur. Statut : prévu (P2).

`@fails` nomme une variante qui n'est pas dans le type d'erreur de la fonction.

#### RACE0702007 `missing-fails-doc`

Gravité : avertissement. Statut : prévu (P2).

Une fonction `public` documentée peut échouer avec une variante qui n'a pas de `@fails`.

#### RACE0702008 `deprecated-use`

Gravité : avertissement. Statut : prévu (P2).

Du code utilise un élément marqué `@deprecated`.

### RACE0703 Liens

#### RACE0703001 `broken-doc-link`

Gravité : erreur. Statut : prévu (P2).

Un lien d'un commentaire de documentation nomme un symbole qui n'existe pas.

### RACE0704 Exemples

#### RACE0704001 `example-without-code`

Gravité : erreur. Statut : prévu (P2).

`@example` n'est pas suivi d'un bloc de code, ou un bloc `output` n'a pas d'exemple.

#### RACE0704002 `example-uses-non-public`

Gravité : erreur. Statut : prévu (P2).

Un exemple utilise un élément `internal` ou `private`, qu'un doctest ne voit pas.

#### RACE0704003 `example-without-library`

Gravité : erreur. Statut : prévu (P2).

Un exemple est dans un fichier sans élément `public` : il ne peut pas devenir un doctest.

#### RACE0704004 `unknown-example-option`

Gravité : erreur. Statut : prévu (P2).

Une option de `@example` n'est pas celle de racedoc.md, section 4.2, ou nomme un diagnostic qui n'existe pas.

#### RACE0704005 `bad-without-good`

Gravité : avertissement. Statut : prévu (P2).

Un exemple `bad` n'est pas suivi d'un exemple `good`.

## RACE12 Possession et copies

### RACE1201 Déplacements

#### RACE1201001 `use-after-move`

Gravité : erreur. Statut : prévu (P2).

Un objet de classe est utilisé après être passé à un autre propriétaire (spec 12.2) ; `.copy()` en garde une copie.

## RACE99 Bugs de race

### RACE9901 Erreurs internes

#### RACE9901001 `internal-error`

Gravité : erreur. Statut : implémenté (P1).

race s'est arrêté sur une exception : c'est un bug de race, jamais de votre code. Signalez-le sur
<https://github.com/doozynvcs/racelang/issues> avec la commande et le message.
