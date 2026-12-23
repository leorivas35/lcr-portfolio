---
name: web-design-rules
description: Visual design rules for the LCR Portfolio front end (fonts, sizes, line length, orange color palette, Heroicons). Use before creating, styling or reviewing any page or component in LCR_Web, or any Figma design for this project.
---

# Web design rules

Leo's rules for how LCR Portfolio looks. They apply to Angular code in `LCR_Web/` and to Figma
designs. If a request conflicts with a rule, follow the request and say which rule it breaks.

## Fonts

1. Body text, labels, buttons and links: font size between **15 and 25 px**. Never smaller.
2. Headlines: **really big** font sizes, clearly larger than the 25 px body limit.
3. Line spacing: between **120% and 150%** of the font size.
4. Line length: **45 to 90 characters** per line for running text. Short labels and headlines
   are exempt.
5. Default font: a **sans-serif from Google Fonts**. This project uses **Inter**, self-hosted
   from an npm package, not loaded from Google's servers.

## Colors

6. **Orange is the base color.**
7. Choose colors wisely:
   - Keep the palette small: orange, black, white and neutral grays.
   - Use orange for the main action and for accents, not for everything.
   - Text contrast must meet WCAG AA: 4.5:1, or 3:1 for large text. White text on mid-orange
     fails, so put near-black text on orange buttons.
   - Never use color as the only way to show a state or an error.

## Icons

1. Get icons from <https://heroicons.com>.
   - Copy only the SVGs in use. Do not add an icon package.
   - Let icons take their color from the text (`currentColor`).
   - Hide decorative icons from screen readers (`aria-hidden="true"`). A button with only an
     icon needs an accessible name.

## Checklist

- [ ] Body text is 15 to 25 px, and headlines are much bigger
- [ ] Line spacing is 120% to 150%
- [ ] Paragraphs hold 45 to 90 characters per line on desktop
- [ ] The font is Inter
- [ ] Orange is the base color, and all text passes AA contrast
- [ ] Every icon comes from Heroicons
