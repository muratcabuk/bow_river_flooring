# Prototype 1 — River Stone

Claude's first design for [spec 001](../../../../specs/001-design-prototypes.md). It is a standalone design reference, not production code.

## Viewing the design

Open [index.html](index.html) in a browser, or serve the `docs/design/prototypes/claude` folder over HTTP. Over HTTP the theme cookie works as it will in production.

| Page | File | Production route |
| --- | --- | --- |
| Home | [index.html](index.html) | `/ca-en/` |
| Listing: Flooring | [listing.html](listing.html) | `/ca-en/flooring` |
| Detail: Carpet & stair runners | [detail.html](detail.html) | `/ca-en/flooring/carpet` |

Navigation: header **Flooring** opens the listing. **Carpet details** on the listing opens the detail page, and so does **Stair carpet** in the header. Other categories link to anchors on the listing, because only one detail page is in scope. The header radio group switches between Light, Dark and System. On narrow screens it is inside the menu.

## Design direction

The palette and the signature element come from the company's name and its location on the Bow River in Bowness:

- **Palette:** limestone paper, river-stone greys, slate ink, and glacier, sage and sand grounds. The logo blue appears only as an accent. Nothing in the palette competes with the photographs.
- **Floor and Interior:** the two main categories are kept separate, following the NuWay notes. Each has its own soft ground colour: Flooring is glacier, Interior is sage. This follows the Flooring Canada note about a background for each category. On the home page the two blocks have deliberately unequal widths and are offset.
- **Stairs:** the company's own work photos are mostly carpeted curved staircases and patterned floors. Those photos were reviewed only and are not used. Stairs therefore get their own spread on the home page, and the sample detail page is Carpet & stair runners.
- **Tone:** concrete and plain-spoken. The copy names Calgary neighbourhoods, explains tread templating and pile types, and states what goes on the quote. It avoids "elevate / seamless / transform".
- **Asymmetry and rhythm:** the hero copy panel overlaps the photograph's lower start corner, so no text sits on the photo and no scrim is needed. Sections change width and alignment; there is no repeated three-card grid.

### Signature element: the river line

A thin wave traced from the logo mark (`assets/river-line.svg`), used as a CSS mask filled with the logo blue (`--c-river`). It appears under section headings, as a long divider in the footer, and as the hover underline in the main navigation. It is original and decorative, and it is meant to carry forward to production.

### Typography

- **Outfit** (variable) for display: geometric, soft and slightly rounded, close in spirit to the TORLYS reference.
- **Figtree** (variable) for body text: warm and very legible at small sizes.

Both are self-hosted WOFF2 files with Latin and Latin Extended subsets, so French and Turkish characters are covered. Neither is Inter, Roboto or a system font.

### Palette

| Role | Token | Light | Dark |
| --- | --- | --- | --- |
| Page | `--c-paper` | `#f3f1ec` limestone | `#13181b` |
| Secondary surface | `--c-paper-2` | `#e8e5dd` river stone | `#1c2327` |
| Text | `--c-ink` | `#1c2327` slate | `#ebe8e1` |
| Secondary text | `--c-ink-2` | `#4c575e` | `#a7b1b6` |
| Rules | `--c-line` | `#cdc8bd` | `#34404580` |
| Links, primary button | `--c-accent` | `#00679d` (logo blue darkened for AA) | `#67bfe8` |
| River line | `--c-river` | `#0089cf` (logo blue) | `#4fb3e6` |
| Flooring ground | `--c-glacier` | `#dce8ec` | `#18282f` |
| Interior ground | `--c-sage` | `#e2e5d9` | `#1f241d` |
| Stairs ground | `--c-sand` | `#ece3d4` | `#29241d` |

All tokens live in [styles.css](styles.css). They are mapped to Tailwind colours through `@theme inline`, so utilities such as `bg-glacier` follow the theme.

### Logo in dark mode

The logo's lettering is black. `assets/company-logo-dark.svg` is a copy in which only `#000000` is replaced by `#ece8df`; the blue mark is unchanged. CSS shows one logo or the other according to the theme. Production should do the same, or inline the SVG with `currentColor`.

### Motion (one moment per page)

- **Home:** the hero photo opens upward with a `clip-path` reveal, and the copy follows in a short stagger. It runs once after the image loads.
- **Detail:** the full-width bedroom photo widens from an inset frame to full bleed as it scrolls through the viewport. This is a CSS scroll-driven animation (`animation-timeline: view()`), inspired by the TORLYS large-image effect. Browsers without support show the full image.
- **Listing:** no main motion.
- Hover and state transitions last 180 ms, ease-out. `prefers-reduced-motion: reduce` turns all of it off without changing the layout.

### Mobile

The layout is designed for 390 px first. The header holds the logo and two 44 px buttons (call, menu). The menu is a disclosure panel with large rows and the theme switch. Escape closes it and returns focus. The hero photo sits above the copy. Every two-column block stacks with the photo first. The comparison table scrolls sideways inside a labelled, focusable region.

## Reference review

- [NuWay Floors](https://www.nuwayfloors.com/): Flooring and Interior split, and the FAQ topics. Questions and answers are rewritten from scratch, grouped by category and always visible (no accordion).
- [Flooring Canada](https://www.flooringcanada.ca/): the idea of a soft background per main category (glacier and sage), and borderless photography in pastel surroundings.
- [TORLYS](https://torlys.com/): font feel (modern, slightly rounded and clean) and the large-image scroll effect, reimplemented as the widening frame on the detail page.
- [The FloorBox](https://thefloorbox.ca/): category and subcategory names only, read from the supplied screenshot and README: Vinyl, Laminate, Wood (Engineered Hardwood, Hardwood, Matching Molding), Tiles. No photos or text were taken.

## Asset and content inventory

All photographs are **placeholders** to be replaced before publication. Each was downloaded from Unsplash under the Unsplash License and converted to WebP at 480, 960 and 1440 px (`scripts/make-images.sh`). Alt texts start with "Sample photo:" so nobody mistakes them for company work.

| File stem | Used on (page › section) | Source | Replace with |
| --- | --- | --- | --- |
| `living-*` | Home › hero | [GoodLifeConstruction](https://unsplash.com/photos/modern-living-room-with-minimalist-furniture-and-decor-e0oJLc5FYsg) | A finished room by the company, ideally a wide-plank job |
| `hall-oak-*` | Home › Flooring block; Listing › header | [Jurre Houtkamp](https://unsplash.com/photos/brown-wooden-floor-610ZXDQRt0Y) | Company hardwood or laminate photo |
| `slats-*` | Home › Interior block | [Maksim Shutov](https://unsplash.com/photos/a-close-up-of-a-wooden-slatted-wall-YpK65tUQipg) | Company wall-panelling job (if offered) |
| `stairs-curve-*` | Home › Stairs spread | [Clay Banks](https://unsplash.com/photos/staircase-descends-leading-to-a-bright-curved-landing-CmrZhC-ndNU) | Company curved-stair carpet job (they have several) |
| `stairs-hall-*` | Detail › header | [Clay Banks](https://unsplash.com/photos/interior-staircase-with-wooden-banister-and-carpeted-carpet-vDMo_NuzjUM) | Company stair runner photo |
| `bedroom-*` | Detail › widening photo | [Quilia](https://unsplash.com/photos/Cx188P-L_HY) | Company carpeted bedroom |
| `bedroom-twin-*` | Listing › Carpet | [Leo_Visions](https://unsplash.com/photos/-TsLaYk1DLM) | Company carpet photo |
| `living-warm-*` | Listing › Hardwood | [Clay Banks](https://unsplash.com/photos/a-living-room-filled-with-furniture-and-a-wooden-floor-mqjBCnVhFY0) | Company hardwood photo |
| `loft-*` | Listing › Laminate | [Clay Banks](https://unsplash.com/photos/open-plan-living-room-dining-kitchen-with-staircase-Gp9q9Z8kv_E) | Company laminate photo |
| `basement-*` | Listing › Vinyl | [Smart Renovations](https://unsplash.com/photos/cozy-living-room-with-fireplace-and-bookshelves-YBxrveqHAFU) | Company basement vinyl plank job |
| `tile-pattern-*` | Listing › Tile | [Tile Merchant Ireland](https://unsplash.com/photos/a-bathroom-with-a-black-and-white-checkered-floor-gAnUGqFdkX8) | Company patterned-floor job (they have one) |
| `company-logo.svg`, `bow_river_favico.svg` | Header, browser tab | Owner-supplied ([docs/design/assets](../../../assets/)) | Keep |
| `company-logo-dark.svg` | Header (dark theme) | Derived from the owner's logo, black → `#ece8df` | Keep; confirm with the owner |
| `river-line.svg` | Headings, nav underline, footer | Original, drawn for this prototype | **Keep** (signature element) |
| Pile swatches, stair profile drawings | Detail › pile types, stair wraps | Original CSS and inline SVG | **Keep** if this design is selected |
| Fonts in `assets/fonts/` | All pages | Fontsource: Outfit, Figtree (SIL OFL 1.1, licences alongside) | Keep with licences |
| All headings, body copy and FAQ | All pages | Original Canadian English prototype copy | Owner review; see the claims below |

**Claims the owner must confirm or correct.** The copy was written to sound like the company, but none of it is confirmed yet:

- Interior range: wall panelling, baseboards & mouldings, area rugs cut and bound.
- Lending samples for a few days.
- "One day" typical carpet install and "a morning" for 13 straight steps.
- Three underpad densities, and four pile types stocked.
- The neighbourhood list, including Cochrane.
- Removal and disposal included as a line item.
- `info@bowriverflooringyyc.ca`, which is planned in the company card but not created yet.

## Technologies

| Technology | Why |
| --- | --- |
| Tailwind CSS 4.3.5 (CLI) | Required by the brief; tokens in `@theme`, theme-aware colours via `@theme inline`, `dark` variant bound to `data-theme` |
| Native JS ([site.js](site.js), ~90 lines) | Theme preference (cookie, with localStorage fallback for `file://`), menu disclosure, hero reveal trigger |
| CSS scroll-driven animations | Detail-page widening frame. No GSAP, Motion or Lenis is needed for this design |
| Lucide icons (lucide-static 1.89.0) | Inlined as SVG at build time, `aria-hidden` |
| Fontsource Outfit / Figtree (variable) | Self-hosted fonts, no CDN |

**Source and build.** The HTML pages are generated from [src/](src/) by `scripts/build-pages.mjs`, which assembles partials (`_head`, `_header`, `_footer`) and inlines icons. Edit `src/`, then run from `docs/design/prototypes/claude`:

```sh
mise exec -- pnpm install --frozen-lockfile
mise exec -- pnpm run build     # pages + CSS for both prototypes
mise exec -- pnpm run verify    # Chromium checks + screenshots
```

## Verification

`scripts/verify.mjs` serves the folder over HTTP and checks every page at 390, 768 and 1440 px, in light and dark themes, with reduced motion. It checks the following:

- `data-theme` matches the cookie.
- No horizontal overflow.
- Exactly one `h1`.
- Every image loads and has `alt`.
- `lang="en-CA" dir="ltr"`.
- No console errors.
- axe-core 4.14.1 (WCAG 2.0, 2.1 and 2.2 AA, plus best practice) at 390 and 1440 px.
- At 390 px: the menu opens with Enter, Tab moves into it, and Escape closes it and returns focus.
- The theme choice persists across pages.
- Home → listing → detail navigation works.

Result on 2026-12-09: **all checks passed**. [Screenshots](screenshots/) are named `page-width-theme.jpg` (18 files).

## Production handoff notes

- Render `<html lang dir data-theme>` on the server from the culture and the theme cookie; `site.js` then only handles the switch.
- Move the hero stagger delays (`style="--i:n"`) into classes if the production CSP restricts inline style attributes.
- Category colour mapping: Flooring is `glacier`; Interior is `sage`.
- Link targets: the prototype's `listing.html#…` anchors become real routes (`/ca-en/flooring/hardwood` and so on). FAQ categories become server-rendered pages (`/ca-en/faq/choosing` and so on).
- Add SEO elements: canonical, hreflang, Open Graph and JSON-LD `LocalBusiness`. The prototype has only the title and meta description.
