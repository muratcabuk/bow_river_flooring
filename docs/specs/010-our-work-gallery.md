# 010 — "Our work" project gallery

Status: Implemented (2026-12-10), with five sample projects for the owner's review.

## Context

The design brief and the "AI look" checklist in `AGENTS.md` ask for real project photos with concrete details: neighbourhood, size, duration and material. None of the competitors reviewed on 2026-12-10 shows before and after photos. The owner wants a project gallery, named **"Our work"** in the menu, and links to it from every product page.

## Owner decisions (2026-12-10)

- Menu name: "Our work".
- Structure approved as proposed:
  - a listing page with material filters;
  - one page per project, with a before and after comparison;
  - recent projects shown on the material pages and the home page.
- Every product page links to the gallery.
- **Sample projects (owner request, 2026-12-10):** 4–5 sample projects with photos from the internet, so the gallery looks full when it is shown to the company. They are deleted later. The agent added them under the same rule as the rest of the sample content: each one shows a visible "Sample project" label, the listing says the projects are samples, every alt text starts with "Sample photo:", and they carry `IsSample` so they are easy to find and remove. Deleting them before launch is a session reminder.

## Principles

- **Only real projects at launch.** No stock photos presented as company jobs. Until launch, the sample projects above are allowed because they are labelled as samples on the page.
- **Shown only when there is something to show.** While the project list is empty:
  - the page answers 404;
  - the menu item, the home strip and the product-page blocks are not rendered;
  - the sitemap leaves it out.

  Everything appears automatically with the first project. This is not an on/off switch: it follows the data.
- **Privacy:**
  - neighbourhood only, never the street address;
  - no house numbers, faces or family photos;
  - GPS and other EXIF data removed from every photo;
  - the customer's written permission before publishing. A short permission text is added to `docs/` for the company to send.

## Pages

**Listing:** `/en-ca/our-work` (`Pages/OurWork/Index.cshtml`).

- Header with title and lead, in the category-page style.
- Material filter: server-rendered links (`?material=lvp-lvt`). Only materials that have projects are offered, plus "All". It works without JavaScript.
- Project cards, newest first:
  - a photo;
  - neighbourhood and project title;
  - one summary line, for example "LVP · 700 sq ft · 2 days";
  - the month and year in a `<time>` element.
- Not a grid of identical cards: the first project is shown larger, the rest in an uneven two-column layout. Checked against the "AI look" list.

**Project page:** `/en-ca/our-work/{slug}` (`Pages/OurWork/Project.cshtml`). The slug is ASCII, for example `tuscany-basement-lvp`.

- Breadcrumb: Home / Our work / project.
- Detail hero: the main photo (`_DetailHero`, compact) with the title and neighbourhood.
- Fact strip (`_FactStrip`): neighbourhood, rooms, material, area, duration, date.
- The story: 3–4 sentences.
- **Before and after**, only if the project has a matching pair:
  - a comparison with a divider;
  - the divider is a native `<input type="range">` labelled "Before and after", so it works with keyboard and screen readers;
  - with reduced motion it still works; it only has no animated start position;
  - without JavaScript, the two photos appear side by side with captions.
- More photos: a simple grid of the extra photos, each with alt text, lazy loaded.
- Materials used, linked to their detail pages; then "Book a free measure".
- Previous and next project links.

## Links from the rest of the site

- **Header:** "Our work" between "Stair carpet" and "FAQ", on desktop and in the mobile menu.
- **Every product page:** the eight material detail pages and the Flooring and Interior pages.
  - If the material has projects: a "Recent [material] jobs" block with up to three cards and a link to the filtered listing.
  - If it has none, but other projects exist: a one-line link "See our work".
  - Both are one shared partial (`_RecentWork`) placed once per page.
- **Home page:** a strip with the latest three projects and "See all our work".
- **Footer:** "Our work" in the bottom link row.
- **Sitemap:** the listing and every project, with `lastmod` from the project's publish date.

## Data

- `Work/WorkCatalog.cs`: a static list of `WorkProject` records, like `SiteCatalog`. Each project has:
  - `Slug`, `Title`, `Neighbourhood`, `Rooms`;
  - `Materials` (catalog anchors, checked by a test);
  - `AreaSqFt`, `Duration`, `CompletedOn` (a date) and `PublishedAtUtc`;
  - `Story`: a few plain-text paragraphs (no HTML, so a project is easy to add);
  - `Hero`, an optional `Before` and `After` pair, and `More` photos, each with alt text.
- Area in square feet, the usual unit for flooring in Canada. Numbers and dates are formatted with the current culture.
- Adding a project means adding a record and its photos, then deploying. The agent does this on request.

## Photo workflow (per project)

1. The owner sends 3–6 finished photos. If there is a before photo, it is taken from the same angle.
2. Remove EXIF and GPS data, crop deliberately, keep the colours natural, convert to WebP at 480, 960 and 1440 px.
3. Write alt text and the story from the owner's notes; the owner approves the text.

## What the owner sends per project

| Item | Example |
|---|---|
| Neighbourhood | Tuscany |
| Rooms | Basement and stairs |
| Material and product (optional) | LVP |
| Area | 700 sq ft |
| Duration and month | 2 days, October 2026 |
| Notes | 3–4 sentences: what the customer wanted, what was found, what was done |
| Photos | 3–6 finished; a before photo from the same angle if available |
| Permission | The customer agreed to publication |

## Sample projects

All photos are free under the Unsplash License (checked on each photo page on 2026-12-10). EXIF data was removed when they were converted to WebP.

| Slug | Floors | Photos (in order) | Source |
|---|---|---|---|
| `silver-springs-bungalow-lvp` | LVP & LVT, baseboards | [1](https://unsplash.com/photos/dcjUj5nee2k), [2](https://unsplash.com/photos/LrKPihLKv9o), [3](https://unsplash.com/photos/2m9pz7oeEvE), [4](https://unsplash.com/photos/XidjYIIB5ZY) | Josh Lemmon |
| `montgomery-oak-main-floor` | Hardwood, baseboards | [1](https://unsplash.com/photos/xOqqO7AIH-Q), [2](https://unsplash.com/photos/6u-OwLmA510), [3](https://unsplash.com/photos/fXW5QG1Rk60), [4](https://unsplash.com/photos/aPONyh6lOhA) | Josh Lemmon |
| `tuscany-basement-vinyl` | Vinyl, baseboards | [1](https://unsplash.com/photos/TcnHgP7Nf5I), [2](https://unsplash.com/photos/vBBr-MOWhaY), [3](https://unsplash.com/photos/OaclQ1SHI1k) | Point3D Commercial Imaging |
| `varsity-stair-carpet` | Carpet | [1](https://unsplash.com/photos/Mn8j119sFd8), [2](https://unsplash.com/photos/LL-H27vpUPA) | T (@tanyabarrow) |
| `valley-ridge-wide-oak` | Hardwood | [1](https://unsplash.com/photos/sVhNKstz7xU), [2](https://unsplash.com/photos/Jl5BfxX089Q) | GoodLifeConstruction |

No free before and after pair from the same angle was found, so no sample uses the comparison. It is covered by the tests: the UI test server adds one test project with a pair.

## Implementation

- `Work/`:
  - `WorkProject` and `WorkPhoto` (records). `WorkPhoto.ToPhoto()` maps to the shared `Photo` (1440 px for landscape, 960 px for portrait).
  - `IWorkCatalog` with `WorkCatalog`, which reads `SiteWork.Projects` newest first.
  - `WorkQueries`: find a project, filter by material or category, the filter options and the sitemap entries.
- Pages:
  - `Pages/OurWork/Index.cshtml` at `/en-ca/our-work`, with `?material=` filters.
  - `Pages/OurWork/Project.cshtml` with `@page "/OurWork/{slug}"`, at `/en-ca/our-work/{slug}`.
  - Both answer 404 when there are no projects. A filter for a material without projects also answers 404.
- Partials:
  - `_WorkCard`: the whole card is clickable through the heading link, and the focus ring is drawn on the card.
  - `_RecentWork`: cards, or a single link, or nothing.
  - `_BeforeAfter`: a native range input, shown by `site.js` (`initCompare`), sets `--pos`. The `clip-path` flips for RTL.
- The catalog is injected in `_ViewImports` as `Work`. It is used by:
  - the header (desktop and mobile);
  - the footer;
  - the home page (latest three);
  - the Flooring and Interior pages (by category);
  - all nine material detail pages (by material).
- The sitemap adds the listing and every project.
- `Url.ProjectPage(slug)` and `Url.WorkListing(material)` build the links.

## Tests

- Unit:
  - every project's materials exist in the catalog;
  - slugs are ASCII and unique;
  - the summary line and the filter options;
  - the "show only when not empty" rules.
- Integration, with test projects injected (the catalog is read through a small `IWorkCatalog` service so tests can replace it):
  - listing and project pages answer 200; an unknown slug answers 404;
  - the filter narrows the list;
  - the menu, home strip, product-page block and sitemap entries appear with projects and disappear without them;
  - the before and after markup has a labelled range input and the no-JavaScript fallback.
- UI, with test projects:
  - open a project from the listing on mobile;
  - move the before and after divider with the keyboard;
  - axe on both pages.

## Verification (2026-12-10)

- Tests (local): unit 119/119, integration 94/94, UI 70/70.
  - Unit:
    - sample data integrity: slugs, descriptions of 140 to 160 characters, catalog materials, alt text, before and after pairs;
    - summary formatting in `en-CA`;
    - filters;
    - sitemap entries with and without projects;
    - the photo shapes.
  - Integration:
    - without projects, the gallery is gone everywhere: 404, no links, no recent-work block, nothing in the sitemap;
    - with projects: the menu, the home page and the matching product pages show them; a material without projects shows a gallery link;
    - filters, and 404 for an empty filter;
    - the before and after markup with a hidden, labelled slider;
    - every photo on the sample projects is served.
  - UI:
    - a phone visitor opens a project from the menu and the listing, with no horizontal overflow;
    - the slider moves to 100% with the End key and updates `--pos` and `aria-valuetext`;
    - axe runs on the listing and the test project page.
- Visual check: the listing, two project pages and the Hardwood page at 390, 768 and 1440 px in light and dark themes, with no issues reported.

## Acceptance criteria

- With no projects, nothing about the gallery is visible and its addresses answer 404.
- With projects: the listing, project pages, filters, menu item, home strip, product-page blocks and sitemap entries work, in both themes, at 390, 768 and 1440 px.
- The before and after comparison works with mouse, touch and keyboard, and degrades to side-by-side photos without JavaScript.
- No EXIF or GPS data in published photos; neighbourhood only.
- Unit, integration and UI tests pass locally.
