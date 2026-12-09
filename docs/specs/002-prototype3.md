# 002 — Prototype 3

Status: Completed. Selected as the design reference on 2026-12-09 ([decision 0002](../decisions/0002-selected-design-prototype.md)).

## Context

The owner liked parts of both Claude prototypes from [spec 001](001-design-prototypes.md): [River Stone](../design/prototypes/claude/prototype1/index.html) and [Plank Layout](../design/prototypes/claude/prototype2/index.html). Claude builds a third prototype that combines the parts the owner chooses. Design iterations continue on Prototype 3 until the owner considers the design finished. The production implementation in `src/` follows after that.

Spec 001 stays unchanged. This spec does not record a prototype selection; that is written once the design is finished.

## Scope

- Location: `docs/design/prototypes/claude/prototype3/`. Reuse the existing tooling in `docs/design/prototypes/claude/` (its `package.json`, lockfile and `scripts/`).
- Follow the [design brief](../design/DESIGN_BRIEF.md) and the frontend rules in `AGENTS.md`.
- Pages: home, category (listing) and detail, linked to each other, unless the owner narrows the scope.
- Ideas may be taken from Codex prototypes, but Claude writes its own code and does not modify other agents' files.
- Include a `PROTOTYPE_CARD.md` with rationale, the origin of each element (Prototype 1, Prototype 2 or new), palette, placeholder inventory and claims for the owner to confirm.

## Owner feedback (round 1, 2026-12-09)

Prototypes 1 and 2 stay unchanged; all changes go into Prototype 3.

1. Prototype 1 is the overall base.
2. Interior gets its own listing page and a sample detail page, designed like Flooring.
3. The material jump list on the Flooring listing keeps Prototype 1's equal-width boxes, with Prototype 2's drawn material swatches on top. Boxes align to the start side, and the row grows toward the end side as materials are added. The row may run over the hero photo, with the photo behind it.
4. The short listing intro for each material stays. The detail page opens with a large photo and the material name in a bold display font over it. A long, detailed explanation follows: types, where each is used, technical details, small tables and memorable facts for customers (for example, which carpet suits which room or surface). The Interior detail page follows the same pattern.
5. The header gets Facebook and Instagram icons (links are `#` for now).
6. The Directions link opens Google Maps: `https://maps.app.goo.gl/VCXksXM88hS6SGNs5`.
7. The header gets an About Us link (no submenu). The page has a sample history text, a section about experienced staff, the company building photo from the owner and the Google Maps link, with icons.
8. Remove the Visit link from the header menu.
9. On tablets, the header becomes a hamburger menu. Facebook and Instagram icons stay visible on tablet and mobile.
10. Keep the Stair carpet menu item and the stair details on the carpet page.

## Owner feedback (round 2, 2026-12-09)

From now on, all changes go into Prototype 3 only.

1. The dark theme is too black; use a smoky charcoal.
2. Add the toll-free number to the About page.
3. Add `info@bowriverflooringyyc.ca` to the About page.
4. The home hero becomes a slideshow: at least 6–7 good photos that show different flooring materials. Slow, non-3D transitions that change continuously. Previous/next buttons and position dots sit at the bottom end, without covering the photos. Placeholder photos for now; the owner will supply real ones.
5. Show each material's descriptor (Soft, Natural, Hard-wearing…) in very small text at the bottom end of its swatch box in the Flooring tile row, in theme-aware colours.
6. Give the Flooring and Interior tile rows smooth, touch-friendly interaction animations.
7. On the Flooring and Interior pages, the tile row and the hero photo arrive with very soft animations that are light on phones.
8. On detail pages (for example Carpet), the hero background photo arrives with an animation.

## Owner feedback (round 3, 2026-12-09)

1. Drop the "one motion moment per page" rule, and bring back the widening photo on the Carpet page.
2. Restore the home hero's original look: large photos, and the big text in the bottom start corner as before. The slideshow controls must not shrink the photo or add space below it.
3. The previous and next arrows have no boxes. The controls and the position dots sit on the photo, semi-transparent.

## Owner feedback (round 4, 2026-12-09)

1. Remove the translucent backing behind the slideshow controls; keep only the buttons and the position dots.
2. Remove the slide names (caption).
3. Make the home hero photos taller than Prototype 1's.
4. Shorten the gap between the hero and the next section.
5. Make sure mobile still works.

## Plan (approved by the owner, 2026-12-09)

Pages in `docs/design/prototypes/claude/prototype3/`, built from `src/` with the shared partials:

| Page | Content |
|---|---|
| `index.html` | Prototype 1 home. Interior links point to the Interior listing. |
| `flooring.html` | Prototype 1 Flooring listing. Jump row of equal-width boxes with drawn swatches, overlapping the hero photo on wide screens. |
| `carpet.html` | Full-bleed hero photo with a scrim and "Carpet" in the display font. Then: carpet types; where each fits (room and surface table); fibre and pile technical table; underpad table; Prototype 1's pile swatches and stair wrap diagrams; quick facts; care; FAQ. |
| `interior.html` | Interior listing in the Flooring pattern: Wall panelling, Baseboards and mouldings, Area rugs and runners. Each has a drawn swatch box. |
| `wall-panelling.html` | Interior sample detail page in the same pattern as `carpet.html`. |
| `about.html` | Sample history and a section on experienced staff (no names or numbers until the owner supplies them). Company building photo. Address with the Google Maps link, phone and email, with icons. |

Header: Flooring, Interior, Stair carpet (→ `carpet.html#stairs`), FAQ and About Us, then Facebook and Instagram icons, the theme switch and phone. Visit is removed. The full menu appears only from 80rem (1280 px). Below that, a hamburger menu is used, and the social and phone icons stay visible in the bar. All Directions links use the Google Maps short link.

Supporting changes in Claude's tooling folder:
- Add Prototype 3 to `build-pages.mjs`, `build:css` and `verify.mjs`.
- Add `simple-icons` 16.40.0 (CC0-1.0) for the Facebook and Instagram marks, because Lucide no longer ships brand icons.
- New stock photos for Interior come from Unsplash, converted to WebP in three widths.

Decisions from approval (2026-12-09):
- The design brief now allows `company_building.jpg` on the Prototype 3 About page, and lists Simple Icons for brand marks.
- Facebook and Instagram links stay `#` until the company card has the addresses.

## Acceptance criteria

- Every item in "Owner feedback" is reflected in the prototype or explicitly discussed with the owner.
- Pages pass `pnpm run verify` in Chromium at 390, 768 and 1440 px in both themes, with reduced motion enabled: no horizontal overflow, a single `h1`, image loading and alt text, `lang`/`dir`, no console errors, axe WCAG 2.2 AA rules, keyboard menu operation, theme persistence and home → listing → detail navigation.
- Screenshots at the three widths in both themes are saved in the prototype folder.

## Iterations

Record each owner review round here (date, requested changes, result).

- **Round 1 (2026-12-09):** The ten feedback items above were implemented in `docs/design/prototypes/claude/prototype3/`. Interior photos reuse the existing Unsplash placeholders from Prototypes 1 and 2, so nothing new was downloaded. See the [prototype card](../design/prototypes/claude/prototype3/PROTOTYPE_CARD.md).

- **Round 2 (2026-12-09):** Round 2 items 1–8 were implemented. Notes:
  - **Dark theme:** smoky charcoal (`#26292c` ground, `#2f3337` panels) instead of near-black. Contrast was re-checked with axe.
  - **About page:** the toll-free number and the email were also added to the top of the page. Both were already listed under "Find us".
  - **Slideshow:**
    - Seven slides: wide-plank hardwood, chevron parquet, marble-look porcelain, carpet, stair runner, vinyl plank and engineered hardwood. Four photos were newly downloaded from Unsplash.
    - Transitions are a 1.6 s crossfade with a slow 2D zoom; the zoom runs on tablet and desktop only. Slides change every 7 s.
    - The controls sit below the photo: caption, position dots, Pause/Play, Previous and Next. A swipe works on touch screens.
    - WCAG 2.2.2: a Pause button is required for auto-playing content, so one was added. Autoplay also stops on hover or focus, in a hidden tab and under reduced motion.
  - **Tile descriptors:** one per tile, on Flooring and Interior.
  - **Tile interactions:** a lift, a chalk-blue bar, the swatch pattern sliding and the arrow nudging, all on hover or focus. A press-in on touch. Smooth scrolling to the section.
  - **Entrance animations:** on Flooring and Interior, the heading, tiles and photo arrive in a short stagger. On detail pages, the hero photo eases out of a slight zoom while the title rises. Only opacity and transform are animated, with shorter moves on phones.
  - **Motion rule:** at the time, AGENTS.md allowed only one main motion moment per page, so Carpet's widening frame was made static. Round 3 reversed this.
- **Round 3 (2026-12-09):**
  - **Motion rule:** replaced by [decision 0001](../decisions/0001-multiple-motion-moments.md), and `AGENTS.md` §9 and §13 were updated. Carpet has its widening frame again, alongside the hero entrance.
  - **Home hero:** the original layout is back. The hero row is `min(60vw, 54rem)` tall, the height Prototype 1's 5:4 photo produced on its own. Absolutely positioned slides had collapsed it.
  - **Slideshow controls:** they float in the photo's bottom end corner on a translucent scrim (`rgb(14 17 19 / 0.45)`, no blur). Icon-only buttons have no borders and keep 44 px targets. The dots and the caption are white; the caption is hidden below 640 px. The verify script now checks that the controls sit inside the photo's bottom end corner at 390 and 1440 px.
- **Round 4 (2026-12-09):**
  - **Controls:** the backing and the caption were removed. The white icons and dots sit directly on the photo, and a soft drop shadow (`rgb(0 0 0 / 0.7)`) keeps them legible on bright slides such as marble. The icons are 24 px with 2.25 strokes. Hover enlarges and brightens them instead of drawing a box.
  - **Hero heights**, Prototype 1 → Prototype 3:

    | Width | Prototype 1 | Prototype 3 |
    |---|---|---|
    | 390 px | 293 px (4:3) | 390 px (1:1) |
    | 768 px | 432 px (16:9) | 576 px (4:3) |
    | 1440 px | 864 px | 979 px (row `min(68vw, 62rem)`) |

  - **Gap to "What we carry":** shortened from the section spacing to 40, 48 and 56 px at 390, 768 and 1440 px.
  - **Visual check:** mobile, tablet and desktop were checked in both themes, and the controls on the marble, wood, carpet and stair slides.
- **Round 5 (2026-12-09):** at the owner's request, the slideshow controls sit about 1 cm higher on desktop only (≥ 64rem): the bottom offset changed from `1rem` to `3.375rem`, which is 16 → 54 px. Mobile and tablet are unchanged.

## Status

**Completed and selected (2026-12-09).** The owner approved the design as final after round 5. It is recorded as `SELECTED PROTOTYPE PATH` in the design brief and in [decision 0002](../decisions/0002-selected-design-prototype.md). Further design changes are made in the production implementation's spec, not here.

Rounds 1 to 5 are done. All six pages (`index`, `flooring`, `carpet`, `interior`, `wall-panelling`, `about`) passed `scripts/verify.mjs prototype3` on 2026-12-09 at 390, 768 and 1440 px in both themes, with reduced motion. They also passed the extra Prototype 3 header checks at 390, 768, 1024, 1279, 1280 and 1440 px: the hamburger menu appears only below 1280 px and the social icons are always visible. There are 36 screenshots in `prototype3/screenshots/`. The verify script also checks the slideshow: it starts paused under reduced motion, Next and Previous work, inactive slides are `aria-hidden`, the controls sit inside the photo's bottom end corner, and autoplay advances and stops with Pause. The About page check now includes the toll-free number and the email. Waiting for the owner's next review round.
