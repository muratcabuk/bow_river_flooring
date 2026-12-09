# Prototype 3 — River Stone, combined

**Status: selected design reference (2026-12-09).** See [decision 0002](../../../../decisions/0002-selected-design-prototype.md).

Claude's third prototype, built over five owner feedback rounds in [spec 002](../../../../specs/002-prototype3.md). Prototypes 1 and 2 are unchanged.

## Pages

| Page | What it shows |
| --- | --- |
| [index.html](index.html) | Prototype 1 home with a seven-photo hero slideshow. Interior links open the Interior listing. |
| [flooring.html](flooring.html) | Flooring listing. The jump row uses equal-width tiles with drawn material swatches. |
| [carpet.html](carpet.html) | Carpet detail: photo hero with a large title, then pile, fibre, room, spec-sheet, stair, underpad, tips, care and FAQ sections. |
| [interior.html](interior.html) | Interior listing in the Flooring pattern: wall panelling, baseboards and mouldings, area rugs. |
| [wall-panelling.html](wall-panelling.html) | Interior detail in the Carpet pattern, with elevation drawings of three panelling styles. |
| [about.html](about.html) | About us: showroom photo, sample history, crew, address with Google Maps, phone, email, social links. |

## Where each element comes from

| Element | Origin |
| --- | --- |
| Palette (limestone, glacier, sage, sand), fonts (Outfit + Figtree), river line, layout rhythm | Prototype 1 |
| Drawn material swatches (carpet dots, plank joints, tile grid) | Prototype 2, redrawn in Prototype 1 tokens |
| Board tones `oak`, `walnut`, `slate` (swatches only) | Prototype 2 |
| Pile swatches, waterfall/Hollywood stair drawings, stair facts | Prototype 1 (owner favourite) |
| Equal-width tile row that grows toward the end side and runs over the hero photo on wide screens | New |
| Photo hero with a bottom scrim and an extra-large title (`text-mega`) | New |
| Interior swatches (slats, moulding profile, bound rug), `trim` colour token | New |
| Data tables, "Worth remembering" tips list, panelling elevation drawings | New |
| About page, social icons in the header bar | New |

## Header

- Menu: Flooring, Interior, Stair carpet (→ `carpet.html#stairs`), FAQ and About us. Visit is removed. The footer still carries the showroom details.
- The full menu shows from 80rem (1280 px). Below that, the hamburger menu is used, so all tablets, including landscape, get it.
- The Facebook and Instagram icons sit in the bar at every width, outside the collapsible panel. Their links are `#` until the company card has the addresses.
- Every Directions or map link opens `https://maps.app.goo.gl/VCXksXM88hS6SGNs5`.

## Dark theme

The dark theme uses smoky charcoal rather than near-black (round 2): `#26292c` ground, `#2f3337` panels, `#474d52` lines. The category grounds become `#2a383e` (glacier), `#30352c` (sage) and `#3a342c` (sand).

## Motion

Motion moments per page ([decision 0001](../../../../decisions/0001-multiple-motion-moments.md) allows more than one, as long as they do not compete):

- **Home:** the hero slideshow. Slides crossfade over 1.6 s every 7 s, with a slow 2D zoom (1 → 1.07) on tablet and desktop only. The first photo opens with Prototype 1's reveal.
  - Controls float in the photo's bottom end corner with no backing: white position dots, and Pause/Play, Previous and Next as icons. A soft drop shadow keeps them legible on bright photos. Swipe works on touch screens.
  - The hero is taller than Prototype 1's: 1:1 on phones, 4:3 on tablets and a `min(68vw, 62rem)` row on desktop. The gap to the next section is 40–56 px.
  - Autoplay stops on hover or focus, in a hidden tab, with Pause, and under reduced motion. Under reduced motion it starts paused, and the buttons still work.
- **Flooring and Interior:** the heading, the tiles (in a stagger) and the photo arrive on load.
- **Carpet and Wall panelling:** the hero photo eases out of a slight zoom while the scrim and title come up. Carpet also keeps Prototype 1's widening frame further down, driven by scrolling.

Every entrance animation uses only opacity and transform, and phones get shorter moves.

Small interactions:

- Material tiles on hover or focus: they lift 3 px, a chalk-blue bar grows along the bottom, the swatch pattern slides and the arrow nudges.
- On touch, a tile presses in.
- Jump links scroll smoothly.

`prefers-reduced-motion` turns all of it off, keeping the same layout.

## Asset and content inventory

Most photos reuse the Unsplash placeholders from Prototypes 1 and 2. Their sources are listed in the [Prototype 1 card](../prototype1/PROTOTYPE_CARD.md#asset-and-content-inventory) and the [Prototype 2 card](../prototype2/PROTOTYPE_CARD.md). New uses:

| File stem | Used on | Source | Replace with |
| --- | --- | --- | --- |
| `plank-dining-*` | Home › slide 1 (wide-plank hardwood) | [Clay Banks](https://unsplash.com/photos/75UkcFlN2Xc) | Company hardwood job |
| `chevron-*` | Home › slide 2 (chevron parquet), cropped from portrait | [Sayless studios](https://unsplash.com/photos/1zfwTK7oETU) | Company parquet job |
| `marble-*` | Home › slide 3 (marble-look porcelain) | [Tile Merchant Ireland](https://unsplash.com/photos/v9oBtvRCKHk) | Company tile job |
| `open-oak-*` | Home › slide 7 (engineered hardwood) | [Salvo Media LLC](https://unsplash.com/photos/cyPTV1MY844) | Company engineered-wood job |
| `bedroom-twin-*`, `stairs-hall-*`, `basement-*` | Home › slides 4–6 | Unsplash placeholders (Prototype 1) | Company carpet, stair runner and basement jobs |
| `showroom-*` (480, 960, 1302 px) | About › header | Owner-supplied `docs/design/assets/company_building.jpg` (owner approval, 2026-12-09) | Keep |
| `living-*` | Interior › header | Unsplash placeholder (Prototype 1) | Company interior job |
| `chair-*` | Interior › Baseboards | Unsplash placeholder (Prototype 2) | Company trim photo |
| `sunlit-*` | Interior › Area rugs | Unsplash placeholder (Prototype 2) | Company rug photo |
| `slats-*` | Interior › Wall panelling; Wall panelling › hero | Unsplash placeholder (Prototype 1) | Company panelling job |
| `bedroom-*`, `bedroom-twin-*` | Carpet › hero, widening frame | Unsplash placeholders (Prototype 1) | Company carpet photos |
| Facebook and Instagram marks | Header, About | Simple Icons 16.40.0 (CC0) | Keep |

**Claims the owner must confirm or correct.** These are in addition to the claims listed on the Prototype 1 card.

- About page history and crew text. It is marked "Sample text" on the page. No years, names or staff counts were invented.
- Interior range: four panelling styles (slat, board and batten, wainscoting, beadboard); baseboards, quarter round, door casing and crown; rugs cut from broadloom with bound or serged edges.
- "One day" for a typical feature wall.
- The service area "out to Cochrane".
- The carpet fibre, pad and room tables, and the panelling heights. These are general trade guidance, not company specifications.

## Build and verification

Run the following from `docs/design/prototypes/claude`:

```sh
mise exec -- pnpm install --frozen-lockfile
mise exec -- pnpm run build
mise exec -- node scripts/verify.mjs prototype3
```

On 2026-12-09 (round 3), all six pages passed every check at 390, 768 and 1440 px in light and dark themes, with reduced motion:

- theme, overflow, a single `h1`, images and `alt`, `lang`/`dir`, console errors, axe (WCAG 2.2 AA and best practice);
- keyboard menu and theme persistence;
- home → flooring → carpet navigation.

Prototype 3 has these extra checks:

- At 390, 768, 1024, 1279, 1280 and 1440 px, the hamburger menu is visible only below 1280 px, the Facebook and Instagram icons are visible at every width, and nothing overflows horizontally.
- The Interior → Wall panelling and About us links open the right pages.
- The About page has the Google Maps link, the toll-free number and the email.
- The slideshow has at least six slides and starts paused under reduced motion. Next and Previous move one photo and wrap around. Inactive slides are `aria-hidden`. The controls sit inside the photo's bottom end corner at 390 and 1440 px. With motion allowed, autoplay advances after 7 s and Pause stops it.

There are 36 [screenshots](screenshots/), named `page-width-theme.jpg`.

One screenshot run once captured the Interior hero photo before it was painted. A rerun and a direct capture showed the photo correctly. If a blank photo appears in a screenshot, re-run the script.

## Production handoff notes

- The material tiles are a list of links. In production, generate them from the category's subcategories, so a new material adds a tile automatically.
- The photo hero needs a real, wide photo of each material, cropped so the bottom third can carry the scrim and the title.
- The social links need the addresses in `docs/COMPANY_CARD.md`.
- Slideshow: the server renders every slide (the first one eager, the rest lazy) and the controls. `site.js` only switches the classes, so the slides stay indexable and work without JavaScript as a static first photo.
