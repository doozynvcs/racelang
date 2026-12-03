# Diagnostics

<!-- Written by tests/Race.Syntax.Tests/Diagnostics/DiagnosticReferenceTests.cs from DiagnosticCatalog and Resources/Explanations.resx: change those, then run `just update-expected`. -->

Chaque erreur et chaque avertissement de Race a un nom qui ne change jamais, comme `declare-with-is`, que la sortie
affiche, `erreur[declare-with-is]`, et un code de quatre chiffres hexadécimaux qui le range, comme `4501` : catégorie,
sous-catégorie et numéro (décision 0042). `race explain` prend l'un ou l'autre et affiche l'explication dans votre
langue ; les liens vers cette page utilisent le nom. Une entrée prévue appartient à une phase suivante : Race ne la
signale pas encore. Une catégorie sans entrée garde son chiffre pour sa phase.

| Catégorie | Nom | Phase | Entrées |
|---|---|---|---|
| `1` | La ligne de commande | P1 | 7 |
| `2` | Fichiers et projets | P1 | 2 |
| `3` | Structure lexicale et mise en page | P1 | 25 |
| `4` | Syntaxe | P1 | 41 |
| `5` | RaceDoc | P2 | 17 |
| `6` | Noms, portées, modules et visibilité | P2 | 0 |
| `7` | Types et inférence | P2 | 1 |
| `8` | Sémantique et flot de contrôle | P2 | 0 |
| `9` | Possession et copies | P2 | 1 |
| `A` | Concurrence | P2 | 0 |
| `B` | Style, conventions et formatage | P2 | 0 |
| `C` | Rust : génération, rustc et cargo, toolchain embarquée, exécution des programmes | P3 | 0 |
| `D` | Interopérabilité avec Python, Rust, Lua et d'autres langages | P5 | 0 |
| `F` | Bugs de race | P1 | 1 |

## 1 La ligne de commande

### 11 Commandes, options et arguments

#### `unknown-command`

Code : `1101`. Gravité : erreur. Statut : implémenté (P1).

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

#### `unknown-option`

Code : `1102`. Gravité : erreur. Statut : implémenté (P1).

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

#### `unknown-language`

Code : `1103`. Gravité : erreur. Statut : implémenté (P1).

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

#### `invalid-command-line`

Code : `1104`. Gravité : erreur. Statut : implémenté (P1).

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

#### `unknown-diagnostic`

Code : `1105`. Gravité : erreur. Statut : implémenté (P1).

`race explain` prend le nom d'un diagnostic, comme `declare-with-is`, ou son code, comme `4501`. docs/diagnostics.md les
liste tous.

Faux :

```sh
race explain 0000
```

Juste :

```sh
race explain declare-with-is
```

### 12 Chemins

#### `no-such-path`

Code : `1201`. Gravité : erreur. Statut : implémenté (P1).

Un chemin de la ligne de commande ne désigne aucun fichier ni dossier. Un chemin relatif part du dossier courant.

Faux :

```sh
race fmt srcs
```

Juste :

```sh
race fmt src
```

#### `not-race-file`

Code : `1202`. Gravité : erreur. Statut : implémenté (P1).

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

## 2 Fichiers et projets

### 21 Lecture et écriture

#### `file-access`

Code : `2101`. Gravité : erreur. Statut : implémenté (P1).

race n'a pas pu lire ou écrire un fichier : il n'en a peut-être pas le droit, ou un autre programme le tient. Le fichier
reste tel quel ; le message donne la raison du système.

#### `file-not-utf8`

Code : `2102`. Gravité : erreur. Statut : implémenté (P1).

Toute source Race est du texte UTF-8. Ce fichier a des octets qui ne sont pas de l'UTF-8 : race le laisse tel quel
plutôt que de les remplacer. Enregistrez le fichier en UTF-8 dans votre éditeur.

## 3 Structure lexicale et mise en page

### 31 Noms

#### `non-ascii-name`

Code : `3101`. Gravité : erreur. Statut : implémenté (P1).

Un nom en Race n'utilise que des lettres ASCII, des chiffres et `_` (décision 0046) : chacun peut le taper, deux noms
différents ne se ressemblent jamais, et le Rust et le Python qu'il atteint l'acceptent tel quel. Toutes les lettres sont
permises dans le texte et les commentaires.

Faux :

```race
café is 1
```

Juste :

```race
cafe is 1
```

### 32 Nombres

#### `invalid-number`

Code : `3201`. Gravité : erreur. Statut : implémenté (P1).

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

#### `float-without-fraction`

Code : `3202`. Gravité : erreur. Statut : implémenté (P1).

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

#### `number-suffix`

Code : `3203`. Gravité : erreur. Statut : implémenté (P1).

Un nombre n'a pas de suffixe de type : son type vient du contexte, ou d'une conversion comme `10 as u8`.

Faux :

```race
size is 10u8
```

Juste :

```race
size is 10 as u8
```

### 33 Caractères et texte

#### `unterminated-char`

Code : `3301`. Gravité : erreur. Statut : implémenté (P1).

Un caractère est un seul caractère entre apostrophes : `'a'`. L'apostrophe fermante manque sur sa ligne.

Faux :

```race
letter is 'a
```

Juste :

```race
letter is 'a'
```

#### `invalid-char`

Code : `3302`. Gravité : erreur. Statut : implémenté (P1).

Un caractère contient exactement un caractère. Pour plusieurs caractères, ou aucun, écrivez un texte entre guillemets.

Faux :

```race
word is 'ab'
```

Juste :

```race
word is "ab"
```

#### `invalid-escape`

Code : `3303`. Gravité : erreur. Statut : implémenté (P1).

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

#### `unterminated-text`

Code : `3304`. Gravité : erreur. Statut : implémenté (P1).

Un texte se termine par son guillemet fermant sur sa ligne. Pour un texte sur plusieurs lignes, utilisez `"""`.

Faux :

```race
print("Hello)
```

Juste :

```race
print("Hello")
```

#### `multiline-text-opening`

Code : `3305`. Gravité : erreur. Statut : implémenté (P1).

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

#### `multiline-text-closing`

Code : `3306`. Gravité : erreur. Statut : implémenté (P1).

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

#### `multiline-text-indentation`

Code : `3307`. Gravité : erreur. Statut : implémenté (P1).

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

#### `lone-brace`

Code : `3308`. Gravité : erreur. Statut : implémenté (P1).

Dans un texte, `{` ouvre un emplacement et `}` le ferme. Une accolade qui appartient au texte se double : `{{` et `}}`.

Faux :

```race
print("a } b")
```

Juste :

```race
print("a }} b")
```

#### `unclosed-hole`

Code : `3309`. Gravité : erreur. Statut : implémenté (P1).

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

#### `invalid-format-spec`

Code : `330A`. Gravité : erreur. Statut : implémenté (P1).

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

#### `unterminated-regex`

Code : `330B`. Gravité : erreur. Statut : implémenté (P1).

Une expression régulière littérale commence et finit par `/` sur une même ligne : `/\d+/`. À l'intérieur, `\/` est un
`/`, et un `/` dans une classe `[/]` n'a pas besoin d'échappement.

Faux :

```race
digits is /\d+
```

Juste :

```race
digits is /\d+/
```

#### `invalid-regex-flag`

Code : `330C`. Gravité : erreur. Statut : implémenté (P1).

Les lettres après le `/` fermant changent la façon dont une expression régulière reconnaît le texte : `i` ignore la
casse, `m` fait correspondre `^` et `$` à chaque ligne, `s` permet à `.` de reconnaître un saut de ligne et `x` autorise
espaces et commentaires. Le `g` de JavaScript n'a pas de sens en Race : `find` donne la première correspondance et
`find_all` toutes.

Faux :

```race
digits is /\d+/g
```

Juste :

```race
digits is /\d+/
```

#### `invalid-regex`

Code : `330D`. Gravité : erreur. Statut : prévu (P2).

Le motif d'une expression régulière littérale est vérifié à la compilation du programme, avec la syntaxe de la crate
Rust `regex`. Il n'a ni look-around ni back-reference : la recherche prend toujours un temps linéaire en la longueur du
texte, et un motif ne peut pas bloquer un programme (pas de ReDoS).

### 34 Caractères qui ne commencent rien

#### `unexpected-character`

Code : `3401`. Gravité : erreur. Statut : implémenté (P1).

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

#### `text-direction`

Code : `3402`. Gravité : erreur. Statut : implémenté (P1).

Certains caractères Unicode changent le sens du texte autour d'eux (U+202A à U+202E, U+2066 à U+2069). Dans un
commentaire ou un littéral, ils peuvent faire afficher le code dans un autre ordre que celui que le compilateur lit
(Trojan Source). Supprimez-les ; un texte qui en a besoin écrit son échappement, comme `\u{202E}`.

Juste :

```race
mark is "\u{202E}"
```

### 35 Indentation

#### `tab-indentation`

Code : `3501`. Gravité : erreur. Statut : implémenté (P1).

Race n'indente qu'avec des espaces, 4 par niveau, pour que tous les éditeurs montrent les mêmes blocs. Remplacez les
tabulations de l'indentation par des espaces ; `race fmt` les garde justes ensuite.

#### `misaligned-dedent`

Code : `3502`. Gravité : erreur. Statut : implémenté (P1).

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

#### `unexpected-indentation`

Code : `3503`. Gravité : erreur. Statut : implémenté (P1).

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

#### `expected-block`

Code : `3504`. Gravité : erreur. Statut : implémenté (P1).

Une ligne comme `if`, `for` ou `fn`, ou une ligne qui finit par le `=>` d'une lambda entre crochets, est suivie de son
bloc, indenté d'un niveau de plus. Un bloc vide contient `pass`.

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

### 36 Jonction des lignes

#### `continuation-indentation`

Code : `3601`. Gravité : erreur. Statut : implémenté (P1).

Une ligne qui commence par `.`, `|>`, `||>` ou `|*>` continue la ligne du dessus, et elle est plus indentée qu'elle pour
que le lecteur voie qu'elle en fait partie.

Faux :

```race
names is people
|> map(lambda p => p.name)
```

Juste :

```race
names is people
    |> map(lambda p => p.name)
```

#### `unclosed-bracket`

Code : `3602`. Gravité : erreur. Statut : implémenté (P1).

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

## 4 Syntaxe

### 41 Jetons et séparateurs

#### `expected-token`

Code : `4101`. Gravité : erreur. Statut : implémenté (P1).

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

#### `unexpected-token`

Code : `4102`. Gravité : erreur. Statut : implémenté (P1).

L'instruction est complète, et autre chose la suit sur la ligne. Race a une instruction par ligne.

Faux :

```race
total is 1 2
```

Juste :

```race
total is 1 + 2
```

#### `missing-comma`

Code : `4103`. Gravité : erreur. Statut : implémenté (P1).

Deux éléments d'une liste, d'arguments ou de paramètres se suivent sans la `,` qui les sépare.

Faux :

```race
print(a b)
```

Juste :

```race
print(a, b)
```

### 42 Expressions

#### `expected-expression`

Code : `4201`. Gravité : erreur. Statut : implémenté (P1).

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

#### `conditional-without-else`

Code : `4202`. Gravité : erreur. Statut : implémenté (P1).

Une valeur conditionnelle s'écrit `a if condition else b` : ce qui est déclaré a toujours une valeur, donc la valeur
pour quand la condition est fausse est obligatoire. Un `if` en début de ligne est une instruction, avec son propre bloc.

Faux :

```race
size is 2 if big
```

Juste :

```race
size is 2 if big else 1
```

#### `chained-comparison`

Code : `4203`. Gravité : erreur. Statut : retiré en 2026.12.0-alpha.2 (P1).

Plus signalé depuis la décision 0060 : `0 <= x < 10` est une chaîne, lue comme `0 <= x and x < 10`, avec `x` évalué une
seule fois. Une chaîne qui va dans les deux sens est `comparison-chain-direction`.

#### `comma-in-lambda-block`

Code : `4204`. Gravité : erreur. Statut : implémenté (P1).

Une instruction ne finit jamais par une `,` : la virgule qui suit le bloc d'une lambda commence donc la ligne d'après,
sous le bloc. Race termine le bloc à la virgule mal placée pour continuer.

Faux :

```race
steps is [
    lambda x =>
        return x,
    lambda y => y,
]
```

Juste :

```race
steps is [
    lambda x =>
        return x
    ,
    lambda y => y,
]
```

#### `comparison-chain-direction`

Code : `4205`. Gravité : erreur. Statut : implémenté (P1).

Une chaîne de comparaisons va dans un seul sens : `<` avec `<=`, ou `>` avec `>=`, comme dans `0 <= x < 10`. `low < x >
high`, `a == b == c` et `a < b in xs` n'ont pas de telle lecture, et Race n'en devine pas une. Reliez les comparaisons
par `and` : `low < x and high < x`.

Faux :

```race
if low < x > high
    pass
```

Juste :

```race
if low < x and x > high
    pass
```

### 43 Déclarations et types

#### `expected-declaration`

Code : `4301`. Gravité : erreur. Statut : implémenté (P1).

Un fichier contient des lignes `module` et `use`, puis des déclarations : fonctions, types, constantes. Les instructions
vont dans une fonction.

Faux :

```race
1 + 2
```

Juste :

```race
private const THREE is 1 + 2
```

#### `missing-visibility`

Code : `4302`. Gravité : erreur. Statut : implémenté (P1).

Chaque déclaration dit qui peut l'utiliser, `private`, `internal` ou `public`, ou `protected` pour un membre d'une
classe, parce que Race n'a pas de visibilité par défaut : le choix est fait, jamais supposé.

Faux :

```race
fn main()
    pass
```

Juste :

```race
private fn main()
    pass
```

#### `code-outside-function`

Code : `4303`. Gravité : erreur. Statut : implémenté (P1).

Les instructions s'exécutent dans une fonction. Un programme commence par `private fn main()`, qui contient les
instructions à exécuter.

Faux :

```race
print(1)
```

Juste :

```race
private fn main()
    print(1)
```

#### `expected-type`

Code : `4304`. Gravité : erreur. Statut : implémenté (P1).

Un type est attendu ici, après un `:` ou dans une signature : `int`, `text`, `Product`, `int[]`, `text?`.

Faux :

```race
private fn square(x: ): int
    return x * x
```

Juste :

```race
private fn square(x: int): int
    return x * x
```

#### `reserved-word`

Code : `4305`. Gravité : erreur. Statut : implémenté (P1).

Un mot du langage ne peut pas être un nom : un mot-clé comme `class` ou `override`, ou un mot gardé pour des versions
futures de Race, `async`, `await`, `spawn` ou `unsafe`, pour qu'un programme écrit aujourd'hui fonctionne encore alors.
Choisissez un autre nom.

Faux :

```race
spawn is 1
```

Juste :

```race
spawned is 1
```

#### `function-parentheses`

Code : `4306`. Gravité : erreur. Statut : implémenté (P1).

Une fonction liste toujours ses paramètres entre parenthèses, même quand elle n'en a aucun : `fn main()`. Sans elles,
`fn tag: text` dans une interface se lirait comme une propriété `tag: text`.

Faux :

```race
private fn main
    pass
```

Juste :

```race
private fn main()
    pass
```

#### `import-colon`

Code : `4307`. Gravité : erreur. Statut : implémenté (P1).

Race importe avec `.` et aucun autre séparateur : `use std.fs` importe le module `fs`, utilisé comme
`fs.read_text(path)`, et `use std.time.{now, Instant}` importe plusieurs noms. Le dernier segment est ce qui est
importé, un module, un type ou une fonction. `:` n'a qu'un sens en Race, « de type », et aucun import ne prend tous les
noms d'un module.

Faux :

```race
use std:fs
```

Juste :

```race
use std.fs
```

#### `property-arrow`

Code : `4308`. Gravité : erreur. Statut : implémenté (P1).

Un membre prend sa valeur avec `is`, comme une variable : `total: int is price * quantity`. La même ligne est un champ
stocké quand la valeur ne lit aucun membre du type, et une propriété calculée, évaluée à chaque lecture, quand elle en
lit un. `=>` est réservé aux lambdas et aux branches de `match`.

Faux :

```race
public total: int => price * quantity
```

Juste :

```race
public total: int is price * quantity
```

#### `set-without-get`

Code : `4309`. Gravité : erreur. Statut : implémenté (P1).

Une propriété avec un bloc `set` a aussi un bloc `get` : une valeur qu'on écrit sans jamais la lire ne rend rien.
Écrivez `public fahrenheit: float`, puis `get` avec le calcul et `set(value)` avec l'affectation. Un champ dont on veut
seulement restreindre l'écriture prend un `private set` seul, sans bloc. `get` et `set` ne se lisent que sous la ligne
d'un champ ; partout ailleurs ce sont des noms ordinaires.

Faux :

```race
public class C
    public x: int
        set(value)
            pass
```

Juste :

```race
public class C
    public x: int
        get
            return 1
        set(value)
            pass
```

### 44 Instructions et motifs

#### `expected-pattern`

Code : `4401`. Gravité : erreur. Statut : implémenté (P1).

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

#### `expected-arrow`

Code : `4402`. Gravité : erreur. Statut : implémenté (P1).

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

#### `else-without-if`

Code : `4403`. Gravité : erreur. Statut : implémenté (P1).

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

#### `error-needs-name`

Code : `4404`. Gravité : erreur. Statut : implémenté (P1).

L'erreur d'un `T ! E` a toujours un nom, comme la valeur de `ok` ou de `some` peut en avoir un : `err e =>
print(e.message)`. `err` seul et `err _` la perdraient, et un `match` doit traiter toutes les erreurs. Donnez-lui un
nom, et sa classe après un `:` pour ne retenir qu'une classe : `err e: OutOfStock =>`. `ok =>` seul convient quand la
valeur ne sert pas.

Faux :

```race
match take()
    ok => pass
    err => pass
```

Juste :

```race
match take()
    ok => pass
    err e => pass
```

### 45 Habitudes d'autres langages

#### `declare-with-is`

Code : `4501`. Gravité : erreur. Statut : implémenté (P1).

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

#### `let-and-var`

Code : `4502`. Gravité : erreur. Statut : implémenté (P1).

Race déclare un nom sans mot-clé : `total is 0`, ou `mut total is 0` pour un nom dont la valeur change.

Faux :

```race
let total = 0
```

Juste :

```race
total is 0
```

#### `python-def`

Code : `4503`. Gravité : erreur. Statut : implémenté (P1).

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

#### `python-import`

Code : `4504`. Gravité : erreur. Statut : implémenté (P1).

Race importe avec `use` : `use python pandas as pd` pour un paquet Python, `use std.math` pour la bibliothèque standard.

Faux :

```race
import pandas as pd
```

Juste :

```race
use python pandas as pd
```

#### `python-lambda`

Code : `4505`. Gravité : erreur. Statut : implémenté (P1).

Une valeur de fonction s'écrit `lambda x => expression`, et `lambda a, b => a + b` pour plusieurs paramètres. La valeur
suit `=>`, pas `:`, et un paramètre typé s'écrit `lambda item: Item => item.sku`.

Faux :

```race
xs |> map(lambda x: x * 2)
```

Juste :

```race
xs |> map(lambda x => x * 2)
```

#### `f-string`

Code : `4506`. Gravité : erreur. Statut : implémenté (P1).

Tout texte est interpolé en Race : `"Total: {total}"` n'a pas besoin de `f` avant son guillemet.

Faux :

```race
print(f"Total: {total}")
```

Juste :

```race
print("Total: {total}")
```

#### `elif`

Code : `4507`. Gravité : erreur. Statut : implémenté (P1).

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

#### `use-and`

Code : `4508`. Gravité : erreur. Statut : implémenté (P1).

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

#### `use-or`

Code : `4509`. Gravité : erreur. Statut : implémenté (P1).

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

#### `use-not`

Code : `450A`. Gravité : erreur. Statut : implémenté (P1).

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

#### `named-argument-equals`

Code : `450B`. Gravité : erreur. Statut : implémenté (P1).

Un argument nommé s'écrit avec `:`, `port: 9000`, comme un champ ; `=` ne fait que changer une variable.

Faux :

```race
connect(port=9000)
```

Juste :

```race
connect(port: 9000)
```

#### `header-colon`

Code : `450C`. Gravité : erreur. Statut : implémenté (P1).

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

#### `braces-block`

Code : `450D`. Gravité : erreur. Statut : implémenté (P1).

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

#### `equals-in-condition`

Code : `450E`. Gravité : erreur. Statut : implémenté (P1).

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

#### `inheritance`

Code : `450F`. Gravité : erreur. Statut : implémenté (P1).

Une classe reçoit les membres d'une classe parente avec `extends`, et une interface ceux d'autres interfaces. Une
structure, un record ou une énumération n'a pas de parent : le type partage un comportement par des interfaces,
`implements`.

Faux :

```race
private class Circle(Shape)
    pass
```

Juste :

```race
private class Circle extends Shape
    pass
```

#### `convert-with-as`

Code : `4510`. Gravité : erreur. Statut : implémenté (P1).

Race écrit une conversion `valeur as Type` : `n as float`, `byte as u16`, `price as text` (décision 0049). Entre
nombres, elle n'échoue jamais : un entier garde ses bits bas et un flottant est tronqué vers zéro. Lire un nombre dans
un texte peut échouer, et a donc sa propre fonction : `int.parse(text)`.

Faux :

```race
ratio is float(done) / 2.0
```

Juste :

```race
ratio is done as float / 2.0
```

#### `result-arrow`

Code : `4511`. Gravité : erreur. Statut : implémenté (P1).

Le type du résultat d'une fonction suit un `:`, comme le type d'une variable, d'un champ ou d'un paramètre : `fn
total(): int`. Le `->` de Rust n'a pas de sens en Race, et un type de fonction s'écrit de la même façon : `fn(int):
bool`.

Faux :

```race
private fn total() -> int
    return 3
```

Juste :

```race
private fn total(): int
    return 3
```

#### `lambda-keyword`

Code : `4512`. Gravité : erreur. Statut : implémenté (P1).

Toute lambda commence par `lambda`, si bien qu'une `(` n'est jamais une devinette : `lambda x => x * 2`, `lambda a, b =>
a + b`. Les paramètres n'ont pas de parenthèses, chacun prend un type facultatif, `lambda item: Item => item.sku`, et
`=>` termine la liste et commence la valeur.

Faux :

```race
xs |> map(x => x * 2)
```

Juste :

```race
xs |> map(lambda x => x * 2)
```

#### `throw`

Code : `4513`. Gravité : erreur. Statut : implémenté (P1).

Race n'a pas d'exceptions : une fonction dit dans sa signature qu'elle peut échouer, `fn find(sku: text): Product !
NotFound`, et sort sur une erreur avec `fail`, aussi après `else` : `products.get(sku) else fail NotFound(sku)`. Une
erreur est un objet d'une classe qui hérite de `Error` (décision 0067). La cause est un argument, `fail ConfigError("bad
file", source: e)`, et `fail e` échoue de nouveau avec une erreur déjà reçue.

Faux :

```race
throw NotFound(sku)
```

Juste :

```race
fail NotFound(sku)
```

#### `try-catch`

Code : `4514`. Gravité : erreur. Statut : implémenté (P1).

Race n'a pas d'exceptions, donc pas de bloc qui les attrape : un appel qui peut échouer donne un résultat (décision
0067). `match` traite chaque cas, `err e: NotFound =>` une classe d'erreurs et `err e =>` les autres ; `find(sku) else
none` remplace un échec par une valeur ; `try find(sku)`, devant une expression, le passe à l'appelant. Ce que fait
`finally` s'écrit après le `match`.

Faux :

```race
try:
    take(sku)
except NotFound as e:
    print(e)
```

Juste :

```race
match take(sku)
    ok => pass
    err e: NotFound => print(e)
    err e => fail e
```

## 5 RaceDoc

### 51 Place des commentaires de documentation

#### `missing-doc`

Code : `5101`. Gravité : avertissement. Statut : prévu (P2).

Un élément ou un membre `public` n'a pas de commentaire de documentation (racedoc.md, section 6). Un `override` n'en a
pas besoin : il garde celui du membre qu'il remplace.

#### `misplaced-doc`

Code : `5102`. Gravité : erreur. Statut : prévu (P2).

Un commentaire de documentation ne documente rien, ou `@example setup` est hors du commentaire de module.

#### `empty-summary`

Code : `5103`. Gravité : avertissement. Statut : prévu (P2).

Un commentaire de documentation commence par une balise, sans sa phrase de résumé.

### 52 Balises

#### `missing-param-doc`

Code : `5201`. Gravité : erreur. Statut : prévu (P2).

Une fonction ou une variante documentée ne documente pas chaque paramètre ou champ.

#### `unknown-param`

Code : `5202`. Gravité : erreur. Statut : prévu (P2).

`@param` nomme un paramètre ou un champ qui n'existe pas.

#### `duplicate-tag`

Code : `5203`. Gravité : erreur. Statut : prévu (P2).

Le même `@param` ou `@fails` apparaît deux fois, ou `@returns` deux fois.

#### `tag-order`

Code : `5204`. Gravité : avertissement. Statut : prévu (P2).

Les balises ne suivent pas l'ordre de racedoc.md, section 2, ou `@param` pas l'ordre de la signature.

#### `returns-without-result`

Code : `5205`. Gravité : erreur. Statut : prévu (P2).

`@returns` documente une fonction qui n'a pas de résultat.

#### `unknown-fails`

Code : `5206`. Gravité : erreur. Statut : prévu (P2).

`@fails` nomme une classe qui n'est ni le type d'erreur de la fonction, ni une de ses sous-classes.

#### `missing-fails-doc`

Code : `5207`. Gravité : avertissement. Statut : prévu (P2).

Une fonction `public` documentée peut échouer avec une classe d'erreur qui n'a pas de `@fails`, ni elle ni aucun de ses
parents.

#### `deprecated-use`

Code : `5208`. Gravité : avertissement. Statut : prévu (P2).

Du code utilise un élément marqué `@deprecated`.

### 53 Liens

#### `broken-doc-link`

Code : `5301`. Gravité : erreur. Statut : prévu (P2).

Un lien d'un commentaire de documentation nomme un symbole qui n'existe pas.

### 54 Exemples

#### `example-without-code`

Code : `5401`. Gravité : erreur. Statut : prévu (P2).

`@example` n'est pas suivi d'un bloc de code, ou un bloc `output` n'a pas d'exemple.

#### `example-uses-non-public`

Code : `5402`. Gravité : erreur. Statut : prévu (P2).

Un exemple utilise un élément `internal` ou `private`, qu'un doctest ne voit pas.

#### `example-without-library`

Code : `5403`. Gravité : erreur. Statut : prévu (P2).

Un exemple est dans un fichier sans élément `public` : il ne peut pas devenir un doctest.

#### `unknown-example-option`

Code : `5404`. Gravité : erreur. Statut : prévu (P2).

Une option de `@example` n'est pas celle de racedoc.md, section 4.2, ou nomme un diagnostic qui n'existe pas.

#### `bad-without-good`

Code : `5405`. Gravité : avertissement. Statut : prévu (P2).

Un exemple `bad` n'est pas suivi d'un exemple `good`.

## 7 Types et inférence

### 71 Conversions

#### `invalid-cast`

Code : `7101`. Gravité : erreur. Statut : prévu (P2).

`as` convertit entre nombres, d'un caractère vers un entier et d'un `u8` vers un caractère, d'un texte vers ses octets
(`u8[]`) ou ses caractères (`char[]`), de toute valeur vers `text`, et vers un type qui déclare `from` pour le type de
la valeur. Pour savoir si une valeur d'interface est d'une classe, utilisez un motif de type : `if animal is d: Dog`.
Aucune autre paire n'a de conversion, car `as` n'échoue jamais : `"42" as int` lirait un nombre dans un texte, ce qui
peut échouer ; écrivez `int.parse("42")`.

## 9 Possession et copies

### 91 Déplacements

#### `use-after-move`

Code : `9101`. Gravité : erreur. Statut : prévu (P2).

Un objet de classe est utilisé après être passé à un autre propriétaire (spec 12.2) ; faites un `cloneof` de l'objet
avant son passage pour en garder une copie.

## F Bugs de race

### F1 Erreurs internes

#### `internal-error`

Code : `F101`. Gravité : erreur. Statut : implémenté (P1).

race s'est arrêté sur une exception : c'est un bug de race, jamais de votre code. Signalez-le sur
<https://github.com/doozynvcs/racelang/issues> avec la commande et le message.
