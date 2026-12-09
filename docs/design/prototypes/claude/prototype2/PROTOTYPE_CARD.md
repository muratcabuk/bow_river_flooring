# Prototype 2 — Plank Layout

Claude's second design for [spec 001](../../../../specs/001-design-prototypes.md). It is a standalone design reference, not production code.

## Viewing the design

Open [index.html](index.html) in a browser, or serve the `docs/design/prototypes/claude` folder over HTTP. Over HTTP the theme cookie works as it will in production.

| Page | File | Production route |
| --- | --- | --- |
| Home | [index.html](index.html) | `/ca-en/` |
| Listing: Flooring by material | [listing.html](listing.html) | `/ca-en/flooring` |
| Detail: Luxury vinyl plank | [detail.html](detail.html) | `/ca-en/flooring/vinyl/luxury-vinyl-plank` |

Navigation: header **Flooring** opens the listing. On the listing, the **Luxury vinyl plank** board opens the detail page; on the home page, the **Vinyl plank** row of the material index does the same. Room boards and the other index rows link to anchors on the listing. The header radio group switches between Light, Dark and System. On narrow screens it is inside the menu.

## Design direction

The design borrows the visual language of an installer's plan: snapped chalk lines, dimension marks and boards laid in a running bond. It speaks to someone who already has a room in mind, such as a basement, a kitchen or the stairs, and wants facts quickly.

- **Start with the room:** the home page leads with rooms, then offers a material index for people who already know the floor they want. Room-led entry is the main difference from Prototype 1, which leads with the Flooring and Interior split.
- **Spec-sheet honesty:** thicknesses, board sizes, wear layers and install tolerances are shown as data (`dl` lists and dimension marks), not as marketing badges.
- **Running bond:** the room boards have unequal lengths, separated by a 6 px seam (`--spacing-seam`), like a floor laid with staggered joints. Grouped content on the listing and detail pages uses the same seam.
- **Warm neutrals, one dark band:** sawdust-coloured paper, charcoal ink, and board tones (oak, walnut, slate) used only in drawings and swatches. The footer is the single dark band. The logo blue is the chalk line, so the brand colour has a job instead of being decoration.
- **Tone:** practical and short. Sentences like "Every floor starts with a tape measure", "Asked at the sample wall" and "What we check at the measure".

### Signature elements

1. **Chalk line:** a 2 px dashed rule in the logo blue with a short tick at the start (`.chalk`, `.chalk-start`). It separates section headings from content and caps the room-board labels.
2. **Dimension marks:** `|—— 7–9″ wide ——|` (`.dim`). CSS draws them with end ticks, and they label sizes and photo captions.
3. **Cross-section drawing** (detail page): the five layers of a vinyl plank as proportional bars with labels in an ordered list, so the diagram is real text.

All three are original and meant to carry forward if this design is selected.

### Typography

- **Manrope** (variable, weights 700–800) for display: geometric and compact with even proportions, and tight tracking for a technical feel.
- **Albert Sans** (variable) for body text: friendly and slightly rounded, with good tabular figures (`font-variant-numeric: tabular-nums` is on the body, so the numbers line up).

Both are self-hosted WOFF2 files with Latin and Latin Extended subsets.

### Palette

| Role | Token | Light | Dark |
| --- | --- | --- | --- |
| Page | `--c-paper` | `#f5f2ec` | `#181613` |
| Secondary surface | `--c-paper-2` | `#ebe5da` | `#211e1a` |
| Board / card surface | `--c-raised` | `#fffdf9` | `#26221d` |
| Text | `--c-ink` | `#23201c` charcoal | `#f0ebe3` |
| Secondary text | `--c-ink-2` | `#5b544b` | `#b5ab9e` |
| Rules and seams | `--c-line` | `#d2c9bb` | `#3e3831` |
| Links, primary button | `--c-accent` | `#00679d` | `#70c2ec` |
| Chalk line | `--c-chalk` | `#0089cf` (logo blue) | `#4fb3e6` |
| Board tones (drawings only) | `--c-oak`, `--c-walnut`, `--c-slate` | `#c49a68`, `#6b4b33`, `#8c8f8c` | `#9a7853`, `#57402c`, `#6d706d` |
| Footer band | `--c-band` | `#2a2622` | `#0f0e0c` |

All tokens live in [styles.css](styles.css) and are mapped to Tailwind colours through `@theme inline`.

### Logo in dark mode

Same approach as Prototype 1: `assets/company-logo-dark.svg` recolours only the black lettering to `#ece8df`, and CSS swaps the two files by theme.

### Motion (one moment per page)

- **Home:** five oak-coloured boards cover the hero photo and slide off toward the end side one after another (110 ms stagger), as if the floor were being laid row by row. In RTL they slide the other way.
- **Detail:** when the cross-section scrolls into view, the layers part slightly (IntersectionObserver adds a class; the bars move apart through a CSS transition on `margin`).
- **Listing:** no main motion. On the home page, hovering a room board scales its photo by 3 %. Other state transitions last 170 ms.
- `prefers-reduced-motion: reduce` removes the board covers entirely and disables all transitions.

### Mobile

- The address strip at the top scrolls away. The sticky header uses `top: -2.5rem`, so only the 72 px bar with call and menu buttons stays on screen.
- Room boards stack at full width with a fixed photo height.
- The material index turns into stacked rows; its column headings are hidden.
- The jump strip on the listing becomes a 2-column grid of drawn swatches.
- Spec tables keep a two-column `dt`/`dd` layout, which reads well at 390 px.

## Reference review

- [NuWay Floors](https://www.nuwayfloors.com/): the Flooring and Interior split, kept as the Flooring listing plus an Interior section. FAQ topics were rewritten originally, grouped into three categories and always visible.
- [Flooring Canada](https://www.flooringcanada.ca/): strong emphasis in the hero headline with a short supporting text below it, and borderless photography.
- [TORLYS](https://torlys.com/): clean modern typography and generous image areas. The large-image effect became the board-laying reveal instead.
- [The FloorBox](https://thefloorbox.ca/): category names and the idea of exposing specifications (width, thickness, species) from the supplied screenshot. No photos or text were taken.

## Asset and content inventory

All photographs are **placeholders** to be replaced before publication. Each was downloaded from Unsplash under the Unsplash License and converted to WebP at 480, 960 and 1440 px (`scripts/make-images.sh`). Alt texts start with "Sample photo:".

| File stem | Used on (page › section) | Source | Replace with |
| --- | --- | --- | --- |
| `sunlit-*` | Home › hero | [Artem](https://unsplash.com/photos/a-wooden-floor-with-a-rug-on-it-wOJRzQ4Kx1g) | Close, raking-light photo of a company plank floor |
| `basement-*` | Home › Basements board; Listing › Vinyl; Detail › header | [Smart Renovations](https://unsplash.com/photos/cozy-living-room-with-fireplace-and-bookshelves-YBxrveqHAFU) | Company basement vinyl plank job |
| `bath-*` | Home › Kitchens & baths board | [Tile Merchant Ireland](https://unsplash.com/photos/WiUzHxy_4Nk) | Company tile job |
| `bedroom-*` | Home › Bedrooms board | [Quilia](https://unsplash.com/photos/Cx188P-L_HY) | Company carpeted bedroom |
| `stairs-curve-*` | Home › Stairs board | [Clay Banks](https://unsplash.com/photos/staircase-descends-leading-to-a-bright-curved-landing-CmrZhC-ndNU) | Company curved-stair carpet job |
| `living-*` | Home › Living board; Detail › photo pair | [GoodLifeConstruction](https://unsplash.com/photos/modern-living-room-with-minimalist-furniture-and-decor-e0oJLc5FYsg) | Company living-room floor |
| `slats-*` | Home › Interior | [Maksim Shutov](https://unsplash.com/photos/a-close-up-of-a-wooden-slatted-wall-YpK65tUQipg) | Company wall-panelling job (if offered) |
| `stairs-hall-*` | Listing › Carpet | [Clay Banks](https://unsplash.com/photos/interior-staircase-with-wooden-banister-and-carpeted-carpet-vDMo_NuzjUM) | Company stair runner photo |
| `living-warm-*` | Listing › Hardwood | [Clay Banks](https://unsplash.com/photos/a-living-room-filled-with-furniture-and-a-wooden-floor-mqjBCnVhFY0) | Company hardwood photo |
| `hall-oak-*` | Listing › Laminate | [Jurre Houtkamp](https://unsplash.com/photos/brown-wooden-floor-610ZXDQRt0Y) | Company laminate photo |
| `tile-pattern-*` | Listing › Tile | [Tile Merchant Ireland](https://unsplash.com/photos/a-bathroom-with-a-black-and-white-checkered-floor-gAnUGqFdkX8) | Company patterned-floor job |
| `chair-*` | Detail › photo pair | [Zhang liven](https://unsplash.com/photos/a-living-room-with-a-chair-and-a-floor-lamp-bnOk0PHDm0s) | Company room photo |
| `company-logo.svg`, `bow_river_favico.svg` | Header, browser tab | Owner-supplied ([docs/design/assets](../../../assets/)) | Keep |
| `company-logo-dark.svg` | Header (dark theme) | Derived from the owner's logo, black → `#ece8df` | Keep; confirm with the owner |
| Chalk line, dimension marks, board swatches, cross-section, hero board covers | Throughout | Original CSS and HTML | **Keep** (signature elements) |
| Fonts in `assets/fonts/` | All pages | Fontsource: Manrope, Albert Sans (SIL OFL 1.1, licences alongside) | Keep with licences |
| All headings, body copy and FAQ | All pages | Original Canadian English prototype copy | Owner review; see below |

**Specifications and claims the owner must confirm.** The sizes are typical industry ranges, not the company's stock:

- Vinyl: 5–8 mm, 12–22 mil, 7–9″ × 48–60″, SPC core.
- Carpet: pile heights, runner widths 27–36″.
- Hardwood: ⅜–¾″.
- Laminate: 8 mm AC4 and 12 mm AC5.
- Tile sizes.
- Install checks: 3/16″ over 10 ft, 48 h acclimation, ¼″ gap.

Service claims that also need confirmation:

- In-home measuring.
- Itemised quotes.
- Curved stairs as a speciality.
- Sample lending.
- The interior range (panelling, mouldings, rugs).
- Old-floor removal.
- `info@bowriverflooringyyc.ca`, which is planned but not yet created.

## Technologies

| Technology | Why |
| --- | --- |
| Tailwind CSS 4.3.5 (CLI) | Required by the brief; tokens in `@theme`, theme-aware colours via `@theme inline` |
| Native JS ([site.js](site.js), ~100 lines) | Theme preference (cookie, with localStorage fallback for `file://`), menu disclosure, hero board reveal, cross-section trigger |
| IntersectionObserver | One-time trigger for the detail-page diagram. No animation library is needed for this design |
| Lucide icons (lucide-static 1.89.0) | Inlined as SVG at build time, `aria-hidden` |
| Fontsource Manrope / Albert Sans (variable) | Self-hosted fonts, no CDN |

**Source and build.** As in Prototype 1, the pages are generated from [src/](src/) by `scripts/build-pages.mjs`. Edit `src/`, then run from `docs/design/prototypes/claude`:

```sh
mise exec -- pnpm install --frozen-lockfile
mise exec -- pnpm run build
mise exec -- pnpm run verify
```

## Verification

The same `scripts/verify.mjs` suite as Prototype 1 runs at 390, 768 and 1440 px, in light and dark themes, with reduced motion. It checks the following:

- Theme attribute.
- Horizontal overflow.
- Single `h1`.
- Image loading and `alt`.
- `lang` and `dir`.
- Console errors.
- axe-core 4.14.1 (WCAG 2.0, 2.1 and 2.2 AA, plus best practice).
- Keyboard menu operation.
- Theme persistence.
- Home → listing → detail navigation.

Result on 2026-12-09: **all checks passed**. [Screenshots](screenshots/) are named `page-width-theme.jpg` (18 files).

## Production handoff notes

- Render `<html lang dir data-theme>` on the server from the culture and the theme cookie.
- Inline `style="--i:n"`, `--h` and `--bg` custom properties drive the board stagger and the cross-section bars. If the production CSP restricts inline styles, move them into classes.
- The room boards need a room taxonomy in production, for example `/ca-en/rooms/basements`, or links to filtered material pages. This is a content-model decision for the owner.
- The material index on the home page is a list of links, not a table. In production it can become a real `<table>` if the columns stay.
- Add SEO elements: canonical, hreflang, Open Graph and JSON-LD `LocalBusiness`.
