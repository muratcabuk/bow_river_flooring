# Start with the grain

## Viewing the design

Open [the homepage](index.html) directly in a browser. Follow Flooring to the [listing](listing.html), then Explore hardwood to the [detail](detail.html). The contact link opens the device's telephone handler. Use the header selector to preview System, Light or Dark.

## Design direction

Treat the homepage as a material sample folder. A rotated wood specimen sits on an ochre field with visible board edges. Barlow Condensed gives the headings a compact catalogue voice, with DM Sans for descriptions. Category labels precede the photographs. The detail page puts the enlarged grain alongside the reading guide.

| Role | Light | Dark |
| --- | --- | --- |
| Paper | #f4f1e7 | #1e221e |
| Text | #202920 | #f6f1e5 |
| Secondary surface | #e8e4d5 | #2d332d |
| Sample backdrop | #e5b95c | #433920 |

The narrow layout stacks the editorial sections and offers a keyboard-operable navigation menu. The page stays still under reduced motion. Enlarged photographs carry descriptions, and the main pages and links are plain HTML.

## Reference review

- [NuWay](https://www.nuwayfloors.com/) informed the flooring/interiors split and the FAQ topics.
- [Flooring Canada](https://www.flooringcanada.ca/) informed the photographic category treatment.
- [TORLYS](https://torlys.com/) informed the restrained hierarchy and generous image areas.
- [The FloorBox](https://thefloorbox.ca/) informed hardwood terminology through the supplied notes and screenshot. The live site returned a browser verification screen. No photography was sourced there.

## Asset and content inventory

Each image stem includes three local WebP sizes. Replace every example photograph or texture before publication.

| Local file or passage | Placement | Origin | Production action |
| --- | --- | --- | --- |
| lounge-*.webp | Home flooring category | [Unsplash image](https://images.unsplash.com/photo-1600210492486-724fe5c67fb0) | Replace with an approved finished-room photograph and revise the alternative text. |
| interior-*.webp | Home interior category | [Unsplash image](https://images.unsplash.com/photo-1600607687939-ce8a6c25118c) | Replace with a verified interior or project image. |
| planks-*.webp | Home sample board, flooring listing and hardwood detail | [three.js example wood texture](https://github.com/mrdoob/three.js/blob/dev/examples/textures/hardwood2_diffuse.jpg) | Replace with the company's actual material sample. |
| company-logo.svg, bow_river_favico.svg | Header and browser tab across all pages | Owner-supplied SVG files in docs/design/assets | Retain the supplied brand assets. |
| Headings, category descriptions, material notes and FAQ | All three pages | Original Canadian English prototype copy | Confirm product range and terminology and replace with the owner's final copy. |
| Brand, phone and address | Header, footer and detail contact link | docs/COMPANY_CARD.md | Recheck against the company card at launch. |
| Local WOFF2 files | Headings, navigation and body text | Fontsource distributions of DM Sans and Barlow Condensed | Keep the adjacent font licences if the typefaces are retained. |
| Sample mount, edges and label | Home material specimen | Original HTML and CSS composition | Retain the treatment if selected and update the label for the replacement sample. |


## Implementation and checks

Tailwind CSS v4 compiles styles.css into the included site.css. Native JavaScript handles the menu and theme choice. HTTP previews use a first-party preference cookie. Direct-file previews use browser storage where available. No external request is needed to view the pages.

From docs/design/prototypes/codex, use `mise exec -- pnpm install --frozen-lockfile` and `mise exec -- pnpm run build` to rebuild. Use `mise exec -- node verify.mjs` for the Chromium checks. Set CHROMIUM_PATH to a compatible local executable if needed. [Screenshots](screenshots/) are named by page, viewport width and theme.

Production handoff: map the three static pages to localized Razor routes, render the theme preference on the server and implement production SEO using the selected design. Owner selection is recorded separately in the design brief and decision record.
