# 005 — Material detail pages

Status: Implemented (2026-12-10). Waiting for the owner's review.

## Context

The production site ([spec 003](003-production-site.md)) has two detail pages: Carpet (`/en-ca/flooring/carpet`) and Wall panelling (`/en-ca/interior/wall-panelling`). The other materials in `SiteCatalog` only have a section on their category listing page. The owner asked for a detail page for each of them, in the same design as the Carpet page.

## Scope

Six new pages:

| Category | Page | URL | Razor page |
|---|---|---|---|
| Flooring | Hardwood & engineered | `/en-ca/flooring/hardwood` | `Pages/Flooring/Hardwood.cshtml` |
| Flooring | Laminate | `/en-ca/flooring/laminate` | `Pages/Flooring/Laminate.cshtml` |
| Flooring | Luxury vinyl plank & tile | `/en-ca/flooring/vinyl` | `Pages/Flooring/Vinyl.cshtml` |
| Flooring | Porcelain & ceramic tile | `/en-ca/flooring/tile` | `Pages/Flooring/Tile.cshtml` |
| Interior | Baseboards & mouldings | `/en-ca/interior/baseboards` | `Pages/Interior/Baseboards.cshtml` |
| Interior | Area rugs & runners | `/en-ca/interior/area-rugs` | `Pages/Interior/AreaRugs.cshtml` |

Each page follows the Carpet structure and reuses its shared pieces (`_DetailHero`, `_FactStrip`, `_Tips`):

- photo hero, fact strip, introduction;
- three to five material-specific sections (comparison tables, room-by-room advice, what to read on a sample label), with their order and layout varied so the pages do not read as copies;
- one original inline SVG drawing per page, coloured from theme tokens, like the stair and elevation drawings;
- one widening photo frame (the second motion moment, [decision 0001](../decisions/0001-multiple-motion-moments.md));
- tips and care.

Wiring:

- `SiteCatalog`: set `DetailPage` for the six items, so the home page lists link to them.
- `PublicPages`: add the six paths, so they appear in `sitemap.xml`.
- The category listing pages get a "… details" link in each material's section, like Carpet and Wall panelling.

Out of scope:

- **FAQ.** The new pages have no FAQ section. The owner will handle the FAQ in a separate piece of work after this one.
- Real company photos. The owner decided not to use the photos in `docs/design/assets/works/` here.

## Content

- The topics come from the reference sites in `docs/design/references/`: FAQ topics from NuWay Floors, and subcategory and product names from FloorBox (names only, no photos). All text is original, written for Calgary homes: dry winters and chinooks, basement slabs, salt and slush at the door.
- The text is sample content, like the rest of the site. Every claim the owner must confirm is listed under [Claims to confirm](#claims-to-confirm).

## Photos

Sample photos from Unsplash under the free Unsplash License (no Unsplash+ images). They are prepared as WebP at 480, 960 and 1440 px wide; portrait photos at 480 and 960 px only. The alt text starts with "Sample photo:". Replace them with company photos before launch.

| File stem | Used on | Source | Replace with |
|---|---|---|---|
| `oak-lounge` | Hardwood › hero | [GoodLifeConstruction](https://unsplash.com/photos/e0oJLc5FYsg) | Company hardwood job |
| `grey-plank` | Laminate › hero | [Alex Tyson](https://unsplash.com/photos/1LpFJWQa8xk) | Company laminate job |
| `herringbone` | Laminate › patterns | [EZcurtain Life](https://unsplash.com/photos/srzKmNLovaQ) | Company herringbone job |
| `winter-plank` | Vinyl › hero | [Point3D Commercial Imaging](https://unsplash.com/photos/0C6noJZljY8) | Company basement vinyl job |
| `galley-kitchen` | Vinyl › widening frame | [Point3D Commercial Imaging](https://unsplash.com/photos/8t0BawSjPYE) | Company kitchen vinyl job |
| `shower-tile` | Tile › hero | [Smart Renovations](https://unsplash.com/photos/Ies-rhvusTs) | Company tile job |
| `vanity-tile` | Tile › large format | [Tile Merchant Ireland](https://unsplash.com/photos/WiUzHxy_4Nk) | Company tile job |
| `white-study` | Baseboards › hero | [TheStandingDesk](https://unsplash.com/photos/Qa_2HqSIIcw) | Company trim job |
| `trim-room` | Baseboards › widening frame | [Josh Lemmon](https://unsplash.com/photos/pI5nLjxkyoQ) | Company trim job |
| `round-rug` | Area rugs › hero | [Clay Banks](https://unsplash.com/photos/mqjBCnVhFY0) | Company rug photo |
| `hall-runner` | Area rugs › runners | [Lisa Anna](https://unsplash.com/photos/3kNmm2ghq5o) | Company runner photo |
| `loft-rug` | Area rugs › runners | [Nathan Van Egmond](https://unsplash.com/photos/CoBeRgrVw-s) | Company rug photo |

Existing photos are reused where they fit (for example `plank-dining`, `chevron`, `basement`, `tile-pattern`, `chair`). Their sources are in the Prototype 1, 2 and 3 cards.

## Claims to confirm

All six pages are sample content. The owner confirms or corrects these before launch:

- **Hardwood:** solid and engineered ranges; plank widths of 3¼ to 9½ inches; a typical main floor in two to three days; species offered (white oak, red oak, maple, hickory, walnut); finishes offered (factory lacquer, hardwax oil, wire-brushed, smooth); herringbone and chevron supplied.
- **Laminate:** AC3 to AC5 ranges; 8 to 12 mm boards; water-resistant ranges with sealed edges; herringbone laminate supplied; a typical main floor in one to two days.
- **Vinyl:** plank, tile and sheet formats; SPC, WPC and glue-down products; a typical basement in one to two days; "we grind or fill before we lay" (slab preparation is part of the service); the wear-layer advice by room.
- **Tile:** tile sizes 12×24 to 24×48 inches; electric heating mats installed; shower waterproofing membranes; urethane and epoxy grout offered; a typical bathroom in two to three days.
- **Baseboards:** the four profiles, heights of 3¼ to 7¼ inches and the four materials; samples held against the wall at the measure visit; the three options for old trim (quarter round, reinstall, replace); a typical main floor in one to two days.
- **Area rugs:** any broadloom can be made into a rug; rectangle, runner and round shapes; bound, serged and wide-border edges; a turnaround of about a week; rug pads for each floor type.

## Implementation

- Pages: `src/Web/Pages/Flooring/{Hardwood,Laminate,Vinyl,Tile}.cshtml` and `src/Web/Pages/Interior/{Baseboards,AreaRugs}.cshtml`. Each uses the shared `_DetailHero`, `_FactStrip` and `_Tips` partials, the Carpet section rhythm, and a widening photo. Section order, tinted bands and photo placement differ per page.
- Drawings (original inline SVG, coloured from theme tokens): board cross-sections (Hardwood, Laminate, Vinyl), tile layouts (Tile), baseboard profiles (Baseboards), and a rug sizing plan (Area rugs). New `.drawing`, `.tone-*`, `.key` and `.legend` styles in `Styles/content.css`. A `tone-*` class colours both an SVG shape and its legend key, so they always match in both themes.
- `DetailHeroModel` has a new `ShowFloor` option. It anchors the hero photo to its lower part (`.photo-hero--floor`), so the floor stays visible when the hero crops a wide photo. All six new pages use it; Carpet and Wall panelling are unchanged.
- `SiteCatalog` sets `DetailPage` for all six items, and `PublicPages` lists them with `lastmod` 2026-12-10. The listing pages have a "… details" link in each section.
- Photos: 12 new WebP sets in `src/Web/wwwroot/img/photos/` (1.4 MB in total).

## Verification (2026-12-10)

- **Tests (local):** unit 83/83, integration 55/55, UI 45/45 (five consecutive runs).
  - Integration: the six pages are in the page theories (title, one `h1`, 140–160 character description, canonical, `hreflang`, Open Graph, JSON-LD, landmarks, alt text, no inline styles) and in the `sitemap.xml` test. A new test checks that every catalog item has a detail page that its listing section and the home page link to.
  - UI: axe (WCAG 2.2 AA) runs on all six pages with no violations.
- **Visual check:** `tools/visual-check` screenshots of the six pages at 390, 768 and 1440 px in light and dark themes, with reduced motion. No horizontal overflow, console errors or broken images. Fixes made during review:
  - the hero cropped the floor out of the photo, so `ShowFloor` was added;
  - the last section touched the footer, because these pages have no FAQ after it, so it got bottom padding;
  - a lazily loaded photo was hidden on mobile and never loaded, so it now shows at every width;
  - the runner photos on Area rugs were too narrow, so they were widened.
- **Flaky UI test fixed:** `MobileNavigationTests.Home_to_flooring_to_carpet_through_the_menu` failed in every run after this change. The trace showed the click navigated correctly, but `WaitForURLAsync` only waited for a load-state event that had already fired, and timed out. `BrowserTest.WaitForPageAsync` now uses the web-first assertion `Expect(Page).ToHaveURLAsync`, which polls the URL. The mobile test also checks the `h1` before it measures overflow, so the measurement runs on the rendered page. This is the same intermittent failure recorded in the session reminders on 2026-12-10.

## Acceptance criteria

- The six pages answer 200 at their URLs, each with one `h1`, its own title (`{Page} | Bow River Flooring & Decor`), meta description (140–160 characters), canonical URL, `hreflang` and Open Graph image.
- The six URLs are in `sitemap.xml`.
- The home page lists and the category pages link to each detail page.
- Each page works at 390, 768 and 1440 px, in light and dark themes, with reduced motion respected.
- axe reports no violations on the new pages.
- Unit, integration and UI tests pass locally.

## Status

Implemented (2026-12-10). Next: the owner reviews the six pages and the claims above. The FAQ follows as a separate piece of work.

## Change history

- 2026-12-29: Carpet and rug photos corrected at the owner's request. The edited photos of 2026-12-11 (PR #17) showed wood floors where the originals showed carpet.
  - `bedroom`, `bedroom-twin`, `stairs-hall`, `hall-runner` and `loft-rug` are the originals again, everywhere they are used (home slides, Interior, Carpet, Area rugs).
  - Carpet: the hero is now `bedroom-twin` and the widening frame `bedroom`, because the hero cropped the carpet out of `bedroom`. `stairs-hall` is anchored so the stair runner stays in view.
  - Area rugs: the widening frame is `basement` (large rug) instead of `sunlit` (mostly bare floor). Interior › Area rugs shows `loft-rug`.
  - Open: the scrim darkens the carpet in the Carpet hero, and on phones it is barely visible. A photo where carpet fills more of the frame is needed.
  - Verified locally: unit 150/150, integration 125/125, UI 78/78; screenshots at 390, 768 and 1440 px in both themes, with no issues reported.
