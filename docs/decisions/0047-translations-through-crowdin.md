# 0047. Translations through Crowdin

Date: 2026-11-30. Status: accepted (P1). Amends [0045](0045-message-format-and-languages.md) (no translation platform).

**Context.** Translators outside the team cannot work in `.resx` files through pull requests, and a team needs to see
which texts each language lacks.

**Decision.** Translators work in Crowdin, which reads `.resx` files natively, keeps the comment of each key as its
context and highlights the arguments of ICU MessageFormat. `crowdin.yml` maps each English resource file to its
translations beside it; the workflow `.github/workflows/crowdin.yml`, with the official action pinned to a commit,
syncs both ways: a push to `main` that changes a resource file uploads its texts, English and the French written with
the change; every day the translations come back as one pull request on `chore/crowdin`, which CI checks like any
other. Untranslated texts stay missing in that pull request, so the tests name them rather than ship them in English.
Only the languages Race ships are downloaded (`export_languages`): a language in progress stays in Crowdin until it is
complete, then joins `Languages.Supported`. The workflow does nothing until the repository has the variable
`CROWDIN_PROJECT_ID`; it needs the secret `CROWDIN_PERSONAL_TOKEN`, and `CROWDIN_GITHUB_TOKEN`, a token of a user or an
app, so that CI runs on its pull requests, which GitHub does not do for one opened with `GITHUB_TOKEN`.

**Rejected.** Weblate, which also reads `.resx` and checks ICU MessageFormat: the team chose Crowdin. Downloading every
language Crowdin has: a partial translation would ship, its missing texts in English, under a language `race --lang`
refuses. Untranslated texts exported in English: the tests could not tell them from translated ones.
