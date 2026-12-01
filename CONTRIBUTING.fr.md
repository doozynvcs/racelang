# Contribuer à RaceLang

[English](CONTRIBUTING.md) · Français

<!-- Translates CONTRIBUTING.md at sha256 c7f82c0b672a: when the English changes, translate the change, then write its
new sha256, which the test TranslatedDocumentsTests gives. -->

Pour toute personne qui veut modifier RaceLang : merci de votre aide. Ce guide suit un changement de l'idée à la
release ; les règles du code sont dans [AGENTS.md](AGENTS.md), qui s'applique aux personnes comme aux agents d'IA, et
les tests dans [tests/README.md](tests/README.md). Chacun suit le [code de conduite](CODE_OF_CONDUCT.md).

## Avant d'écrire du code

- Un bug, un message d'erreur peu clair, un document, une traduction ou une fonctionnalité : ouvrez une issue avec son
  formulaire, sauf s'il en existe une. Une petite correction peut aller directement dans une pull request.
- Un changement du langage, de la ligne de commande, d'un diagnostic ou d'un format de fichier demande une décision
  ([docs/decisions/](docs/decisions/)) : proposez-le d'abord avec le formulaire « Language proposal », et attendez que
  le label `status: needs decision` soit retiré.
- Les textes de Race se traduisent dans Crowdin ([docs/translating.md](docs/translating.md)), pas dans des pull
  requests, sauf le français écrit avec le changement qui ajoute un texte anglais. Les documents traduits changent
  dans la pull request qui change leur anglais.

## Installer

Ouvrez le dépôt dans son [dev container](.devcontainer/) (Dev Containers de VS Code ou GitHub Codespaces) : chaque
outil y est à sa version épinglée. Sans lui, installez le SDK .NET de `global.json`, rustup et uv, puis :

```sh
just setup    # outils et paquets .NET, outils de eng/, hooks git
just ci       # ce que lance la CI : restore, format-check, lint, test
```

## Une branche par changement

`main` est toujours vert et personne n'y pousse : chaque changement est une pull request depuis une branche courte,
nommée `<type>/<sujet>` avec un type de Conventional Commits, comme `feat/as-conversions` ou `fix/fmt-utf8`. Gardez
une branche sur un seul sujet et de courte durée : plusieurs personnes et agents travaillent en même temps, et les
petites pull requests entrent rarement en conflit.

- Partez d'un `main` à jour (`git switch main && git pull`, puis `git switch -c fix/sujet`).
- Commitez aussi souvent qu'utile : les hooks git vérifient le format, le lint et le message de chaque commit. Les
  messages suivent Conventional Commits avec les types et les portées de
  [eng/commit-message.py](eng/commit-message.py) ; ne sautez jamais un hook.
- Avant de pousser, mettez votre branche à jour : `git fetch && git rebase origin/main`. Un conflit dans une sortie
  attendue (`tests/errors/*.txt`, instantanés, `docs/diagnostics.md`) se résout en lançant `just update-expected` sur
  le code rebasé, pas à la main.
- Mettez à jour, dans la même branche, chaque endroit qu'un changement touche : code, tests, sorties attendues, spec,
  grammaire, documents, les deux langues des fichiers de ressources et des documents traduits, et `STATUS.md` quand
  une étape se termine.

## La pull request

- Son titre suit Conventional Commits, `feat(syntax): write conversions as value as Type` : il devient l'unique commit
  de `main`, puisque les pull requests sont fusionnées par squash. La CI vérifie le titre.
- Son modèle demande ce qui change, pourquoi, comment le tester, et une liste de contrôle ; dites si un assistant d'IA
  a aidé, et ce qu'il a fait.
- La CI lance `just ci` sous Windows, Linux et macOS, la couverture, la revue des dépendances et CodeQL. Les labels de
  zone viennent des chemins qu'elle modifie.
- Un mainteneur la relit (`.github/CODEOWNERS`) ; chaque discussion est résolue avant la fusion. Le mainteneur la
  fusionne par squash, et la branche est supprimée.

## Releases

Seuls les mainteneurs publient une release, depuis l'onglet Actions ou avec `just release alpha` : le workflow calcule
la version, lance la CI, construit et vérifie les binaires, les atteste, pose le tag sur `main` et publie la release
avec ses notes ([docs/releasing.md](docs/releasing.md)). Personne ne crée de tag `v*` à la main. Après une release,
`just changelog` réécrit `CHANGELOG.md` dans une pull request à part.

## Mainteneurs

[docs/maintaining.md](docs/maintaining.md) liste les réglages du dépôt, ses rulesets, ses secrets, ses labels, et la
façon de traiter les mises à jour de Dependabot.
