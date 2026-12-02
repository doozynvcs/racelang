<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="logo/racelang-logo-dark.svg">
    <img alt="RaceLang" src="logo/racelang-logo.svg" width="360">
  </picture>
</p>

# Branding

For anyone who shows the RaceLang logo, in a document, a talk, an article or a community project: the logo files, the
colors, and the rules that keep RaceLang looking the same everywhere.

**In short:** use the files of this folder as they are. Do not redraw, recolor, stretch or decorate the logo. Leave
space around it, and pick the version that matches your background.

## Name

The product is **RaceLang**, in one word with a capital R and a capital L. The language is **Race**, its files end in
`.race` and its command is `race` ([decision 0039](../docs/decisions/0039-product-name-racelang.md)). The logo always
says RaceLang.

## Files

| Folder | Content |
|--------|---------|
| [logo/](logo/) | The logo: the icon and the name "RaceLang" |
| [icon/](icon/) | The icon: the "R" alone |
| [social/](social/) | The 1280 × 640 image of link cards |
| [guide/](guide/) | The illustrations of this page, which are not brand assets |

Each logo, icon and link card is an **SVG**, to use whenever possible, and a **PNG**, for places that do not take SVG
(social networks, some editors).

### Logo or icon?

| Asset | When to use it |
|-------|----------------|
| **Logo** | The default choice. Use it the first time RaceLang appears: top of a README, home page of the documentation, title slide, article banner. |
| **Icon** | Square or very small spaces, or where the name is already written nearby: app icon, favicon, avatar, file icon, editor extension. |

### Versions

| File | Use on |
|------|--------|
| [racelang-logo.svg](logo/racelang-logo.svg) | Light backgrounds. **This is the main logo.** |
| [racelang-logo-dark.svg](logo/racelang-logo-dark.svg) | Dark backgrounds (GitHub dark theme, dark documents, terminals). |
| [racelang-logo-white.svg](logo/racelang-logo-white.svg) | Race Blue, photos, and any colored or busy background. |
| [racelang-logo-ink.svg](logo/racelang-logo-ink.svg) | Single-color print, stamps, engraving. |
| [racelang-icon.svg](icon/racelang-icon.svg) | Light backgrounds. **This is the main icon.** |
| [racelang-icon-white.svg](icon/racelang-icon-white.svg) | Race Blue, dark, colored or photo backgrounds. |
| [racelang-icon-ink.svg](icon/racelang-icon-ink.svg) | Single-color print. |
| [racelang-social.png](social/racelang-social.png) | Link cards, and the social preview of GitHub ([maintaining.md](../docs/maintaining.md#settings)). |

An app icon has no transparent background: put the white icon on a Race Blue tile, or the main icon on a white tile.

## Rules

### Clear space

Leave empty space around the logo and the icon: on every side, at least **x = half the height of the icon**. Nothing
goes inside that area: no text, no edge, no other logo.

![Clear space: x is half the height of the icon, on every side](guide/clear-space.svg)

### Minimum size

| Asset | Screen | Print |
|-------|--------|-------|
| Logo | 120 px wide | 30 mm wide |
| Icon | 16 px high | 5 mm high |

Where the logo would be less than 120 px wide, use the icon alone.

### Backgrounds

![Correct usage on light, dark, Race Blue and single-color backgrounds](guide/usage-do.svg)

### What not to do

![Incorrect usage: stretched, rotated, recolored, with effects, with other proportions, on a low-contrast
background](guide/usage-dont.svg)

- Do not stretch, squash, rotate, skew or flip the logo.
- Do not change its colors, even to other colors of the palette, outside the versions above.
- Do not add shadows, outlines, gradients, glows or 3D effects.
- Do not change the size or the position of the icon next to the name.
- Do not rebuild the logo by typing its name in a font: it is drawn as shapes on purpose.
- Do not put the logo on a background where part of it disappears.
- Do not use the icon inside a sentence in place of the letter "R".

## Colors

![The RaceLang color palette](guide/palette.svg)

| Name | HEX | RGB | Use |
|------|-----|-----|-----|
| **Race Blue** | `#2B54FF` | 43, 84, 255 | Main brand color: icon, "Lang", links, buttons, accents. |
| **Ink** | `#0B1033` | 11, 16, 51 | "Race", text, dark backgrounds. |
| **Sky** | `#7393FF` | 115, 147, 255 | Replaces Race Blue on dark backgrounds. |
| **Mist** | `#F2F4FF` | 242, 244, 255 | Text on dark backgrounds, soft light backgrounds. |
| **White** | `#FFFFFF` | 255, 255, 255 | Light backgrounds. |

Contrast, as WCAG 2.1 measures it:

- Race Blue on White: **5.5:1** (AA for text).
- Ink on White: **18.5:1** (AAA).
- Sky on the dark theme of GitHub, `#0D1117`: **6.6:1** (AA for text).
- Race Blue on dark backgrounds: **3.4:1**, enough for the icon or large graphics but not for text, which uses Sky.

In CSS:

```css
:root {
  --race-blue: #2B54FF;
  --race-ink: #0B1033;
  --race-sky: #7393FF;
  --race-mist: #F2F4FF;
}
```

## Typography

The name in the logo uses **[Sora](https://fonts.google.com/specimen/Sora) Bold (700)**, with letters tightened by
2.5 %. Sora is free and open source ([SIL Open Font License 1.1](https://openfontlicense.org)), and also works for
titles on a website or on slides. Showing the logo does not need it: the files hold shapes, not text.

## The logo in a Markdown document

This shows the version of the light or dark theme of the reader on GitHub, with paths relative to the document, here at
the root of the repository:

```html
<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="branding/logo/racelang-logo-dark.svg">
    <img alt="RaceLang" src="branding/logo/racelang-logo.svg" width="360">
  </picture>
</p>
```

## Community use

RaceLang™ is a trademark of Permasoft Co. LLC. You are welcome to use the logo to talk about RaceLang: articles,
tutorials, talks, videos, community libraries and tools that work with Race. Please:

- use the logo only to refer to RaceLang, without suggesting that your project is official or endorsed unless it is;
- do not use the logo, or something that looks like it, as part of the logo or the name of your own product;
- follow the rules of this page.

If you are not sure that your use is fine, ask in the Discussions ([SUPPORT.md](../SUPPORT.md)).
