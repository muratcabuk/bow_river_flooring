# 007 — Move carpet to Interior, add LVP & LVT

Status: Implemented (2026-12-10). Waiting for the owner's review.

## Context

The owner asked for two changes:

1. Move carpet from Flooring to Interior. The carpet detail page keeps its design and content; only its place in the site changes.
2. Add a new Flooring material, LVP & LVT (luxury vinyl plank and luxury vinyl tile), with a detail page in the style of the other flooring pages, its own sample photos, and a place in the material tiles and lists.

## Owner decisions (2026-12-10)

- The existing Vinyl page stays as it is, and LVP & LVT gets a separate page. To avoid repeating it, the new page covers looks, formats and sizes, installation methods and stairs; the Vinyl page keeps cores, wear layers and basement slabs. The new page links to the Vinyl page for those.
- The Vinyl list name changes from "Luxury vinyl plank & tile" to "Vinyl", so the two names don't clash. The Vinyl detail page is not changed.
- Carpet moves to `/en-ca/interior/carpet`, with the breadcrumb "Home / Interior / Carpet" and the eyebrow "Interior · Soft". No redirect from `/en-ca/flooring/carpet`: the site is not indexed yet.
- "Menu" means the material tiles on the category pages and the lists on the home page; no dropdown menu is added. The header "Stair carpet" link points to the new carpet address.
- Interior order: Wall panelling · Baseboards · Carpet · Area rugs.

## Scope

| Change | Where |
|---|---|
| Carpet page moved, crumbs and eyebrow updated | `Pages/Interior/Carpet.cshtml` |
| Carpet removed from Flooring, LVP & LVT added, sections renumbered, Vinyl heading "Vinyl", comparison table updated, tile row flipped to keep the alternating layout | `Pages/Flooring/Index.cshtml` |
| Carpet section added (same photo and text), comparison table row, hero and cross-link copy; rugs row flipped to keep the alternating layout | `Pages/Interior/Index.cshtml` |
| Catalog: carpet under Interior, new `lvp-lvt` item with a `.mat--lvp` swatch, sitemap entries | `Catalog/SiteCatalog.cs`, `Styles/components.css` |
| Links to carpet | Header, home page stairs section, Area rugs page, FAQ › Choosing |
| Home page category blurbs | `Pages/Index.cshtml` |
| New detail page | `Pages/Flooring/LvpLvt.cshtml` (`/en-ca/flooring/lvp-lvt`) |

## LVP & LVT page

- Topics come from the reference sites (NuWay Floors, Flooring Canada, TORLYS): formats, plank sizes, textures, click and glue-down installs, stair accessories. FloorBox refused automated access. All text is original.
- Sections: why LVP and LVT; plank or tile (plan drawing); what makes it look real; sizes; how it goes down (click, glue-down, groutable LVT, stairs); compared with hardwood, laminate and porcelain; tips; care.

## Photos

| File stem | Used on | Source | Replace with |
|---|---|---|---|
| `grey-kitchen` | Flooring › LVP & LVT row; LVP & LVT › hero | [Brian Wangenheim](https://unsplash.com/photos/QJyLk2urg6I), Unsplash License; cropped to 3:2 | A company LVP job |
| `stone-bath` | LVP & LVT › how it goes down | [Lisa Anna](https://unsplash.com/photos/vW1JFvkjXfk), Unsplash License | A company LVT bathroom |
| `tile-kitchen` | LVP & LVT › widening frame | [Smart Renovations](https://unsplash.com/photos/GTWWwsjPFUs), Unsplash License; cropped to 3:2 | A company LVT kitchen |

## Claims to confirm

Added to [COMPANY_QUESTIONS.md](../COMPANY_QUESTIONS.md) as questions 33–35:

- LVP and LVT are offered as separate products from the vinyl range: wood-look planks, stone-look tiles, herringbone and groutable LVT.
- Both click and glue-down installs are offered, and LVP is installed on stairs with a matching stair nose.
- The size ranges in the table are what the showroom carries.

The general technical statements on the page (sizes, texture, install methods) are common trade knowledge and are not checked against a source.

## Acceptance criteria

- `/en-ca/interior/carpet` and `/en-ca/flooring/lvp-lvt` answer 200 and are in `sitemap.xml`; `/en-ca/flooring/carpet` answers 404.
- Carpet appears in the Interior tiles, section and home list, and not in Flooring.
- LVP & LVT appears in the Flooring tiles, section and home list.
- The carpet page content and design are unchanged apart from the breadcrumb and eyebrow.
- No photo is used twice across the site sections touched here.
- Pages work at 390, 768 and 1440 px in light and dark themes; axe reports no violations; unit, integration and UI tests pass locally.

## Verification (2026-12-10)

- Tests (local): unit 83/83, integration 65/65, UI 54/54.
  - New integration test: carpet is absent from Flooring, linked from the Interior section, has an Interior breadcrumb, and the old address is 404.
  - Navigation UI tests now follow Flooring › LVP & LVT and, on mobile, Interior › Carpet.
  - axe runs on both new addresses.
- Visual check: LVP & LVT, Flooring, Interior and Carpet pages at 390, 768 and 1440 px in light and dark themes, with no issues reported. The first draft reused the area-rugs photo in the widening frame; it was replaced with `tile-kitchen`.
