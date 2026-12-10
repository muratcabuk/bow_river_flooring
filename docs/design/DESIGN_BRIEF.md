# Core Design Rules
- You can find all company information in `docs/COMPANY_CARD.md`, inside the `docs/` directory at the project root.
- Use the [company logo](assets/company-logo.svg) in the site banner and the [favicon](assets/bow_river_favico.svg) for the browser tab in both prototypes and the production site.
- The [PNG logo](assets/company-logo.png) is also available for reference. Review photos in the assets directory and its subdirectories when designing the site.
- Use the example sites to inform original layouts. The prototype section below covers temporary use of individual texts and images.
- In the mobile design, give due care to user experience and better presentation of the content. Avoid animations that would slow the page down excessively.
- Visual appeal must also be a priority on desktop. There will already be enough space to present the content.
- Load the first hero image eagerly and with high priority. Load below-the-fold images lazily as the visitor scrolls. Include tasteful desktop animations where they serve the design, without excessive or unnecessary movement.
- Since this is a home design website, particularly focused on flooring, carpet, and interior design, font selection is very important. Therefore, use modern, simple, soft fonts without excessive protrusions.
- Consider the company logo's colors when designing. However, if those colors do not suit the industry and design we are working on, try to incorporate the logo into the design unobtrusively. What matters most is that the page delivers the required quality; we must not sacrifice that for the logo.
- Offer users a choice of dark, light, and system color modes in the design.
- Use square corners rather than rounded shapes or rounded corners in this design.
- Use user-friendly URLs for categories and subcategories in the form `/en-ca/product-category-name` and `/en-ca/main-product-category-name/sub-category-name`.
- You can find information about the reference sites in directories named reference[i] under the references directory. The README.md files in these directories explain what to pay attention to for each reference site. Each file also contains the relevant reference website's address.
- For each reference, treat the homepage as depth 0 and follow links to a maximum depth of 4 to find the information and design features described in its README.md file. This is a limit on link depth, not on the total number of pages inspected.
- During installation, check the current stable versions, licenses, and project compatibility of the libraries used.
- Do not add unnecessary packages or dependencies.

# Technologies to Use in Frontend Design
- CSS
  - Tailwind must be version 4 or higher
- Animation (optional tools, selected only when needed)
  - These libraries are options for implementing intended animation effects, not a mandatory set of dependencies. Use native CSS/JavaScript when sufficient, and add a library only when it is needed. Keep animation tasteful and purposeful; avoid excessive or unnecessary movement and respect reduced-motion preferences.
  - GSAP (GreenSock) + ScrollTrigger: The undisputed standard for web animations. After joining Webflow, all paid plugins, including SplitText (text animations), MorphSVG, DrawSVG, and ScrollTrigger, became completely free. On its own, it is sufficient for entrance effects triggered by scrolling down the page, parallax movements, and complex animation sequences.
  - Motion (motion.dev — Formerly Framer Motion):
 Previously used only in React; a standalone Vanilla JavaScript version is now available. It uses the browser's hardware-accelerated (WAAPI) engine and spring physics to make button, card, and transition animations smooth with a very small file size.
  - Lenis (lenis.dev):
 A lightweight library that smooths the feel of mouse-wheel and touch scrolling on the page.
 It works directly with GSAP ScrollTrigger and adds a high level of fluidity to promotional websites.  
- Icons
  - Lucide Icons
  - Simple Icons (CC0) for brand marks only (Facebook, Instagram), because Lucide no longer ships brand icons. Approved by the owner on 2026-12-09 ([spec 002](../specs/002-prototype3.md)).

Every library and technology that needs to be used but is not listed here must be raised with the user/developer, together with the reason for using it.

# Reviewing Example Sites and Creating Prototypes

- Review the supplied company photographs in `docs/design/assets/`, including `company_building.jpg` and the images under `works/`, only to understand the company's work. Exclude these photographs from prototype pages and assets. Exception (owner approval, 2026-12-09): Claude's Prototype 3 may use `company_building.jpg` on its About Us page ([spec 002](../specs/002-prototype3.md)). Use `company-logo.svg` for the banner and `bow_river_favico.svg` for the browser tab.
- For standalone prototypes, agents may collect sample text and photographs from sites they visit, including the design references, and may generate photographs, material textures, patterns, and backgrounds. Keep image files inside the relevant prototype directory. Follow source-specific restrictions such as the photo exclusion in the [FloorBox reference notes](references/reference4/README.md).
- Treat borrowed text and all sample photographs, including generated photographs, as placeholders for replacement before publication. Describe example imagery without attributing the depicted work to the company.
- Track prototype work in `docs/specs/001-design-prototypes.md`. Follow the shared spec convention in [AGENTS.md](../../AGENTS.md), with sections for Codex, Claude, and Antigravity. Each agent records its progress, paths to its two prototypes, and verification results in its own section. Document each design's rationale, references, palette, and technology choices in its `PROTOTYPE_CARD.md`.
- These prototypes are standalone design examples, not production application code. Keep them in the `docs/design/prototypes/` directory (`prototypes/` next to this brief). Use the selected prototype as a reference when implementing the production site under `src/`.
- For reference inspection and prototype review, use the browser tool assigned to the active agent in `AGENTS.md`.
- For references, the website address of the relevant page is also in the README.md file in each reference directory. Starting from the homepage at depth 0, agents may follow links to a maximum depth of 4 until they have obtained the requested design features, text, menu structure, and other information. The limit applies to link depth, not the total number of pages inspected.
- Each agent will save the prototypes it creates as prototype[i], namely prototype1 and prototype2, under a directory named after its own AI technology (codex, antigravity, claude) within `docs/design/prototypes/`.
- Regardless of the technology an agent uses, a sample design (prototype) must ultimately be created, and when another AI technology (claude, antigravity, codex) is used, it must be able to read these prototypes and continue from where the work left off without needing to design again.
- Prototypes must include detailed explanations for other AI technologies. These explanatory texts must not be in the actual project code. The AI agent that will use them must pay attention to this.
- For each distinct prototype, create prototype folders (prototype1 and prototype2) containing a sample homepage, a sample listing page, and a sample detail page, and add the relevant files (css, html, javascript, svg, icon, etc.) to these folders.
- Each agent creating a prototype set must produce exactly two distinct designs.
- For each prototype, create a PROTOTYPE_CARD.md file in the relevant prototype folder and add the following information.
  - Which websites were used as references
  - Inventory each borrowed or generated item. Identify its file or text passage, the page and section where it appears, its source URL or how it was generated, and what should replace it before publication. For an original decorative asset intended to carry forward, record that intent.
  - Which frontend technologies are or may be needed to design the page; or specify the technologies used and why they were used
  - Define a color palette
  - Provide information about its general characteristics. It must answer questions such as: What was given attention? What was emphasized? What is the page's design philosophy?

# Prototype to Use in the Design
After the prototype considered suitable for the design has been selected, it will be entered under `SELECTED PROTOTYPE PATH` below. Write the full directory path, for example `docs/design/prototypes/claude/prototype1`.

Production implementation under `src/` may begin once at least one agent has completed its prototype set and one completed prototype has been selected and recorded here and in the decision record.

This selection will also be recorded in the documentation as a decision. If a change to this path is requested in the future, the user/developer will be warned. Each time, compare the value here with the PROTOTYPE PATH value recorded in the decisions; if there is an inconsistency, work must not continue, and the user/developer must be warned.

- SELECTED PROTOTYPE PATH=docs/design/prototypes/claude/prototype3
  - Selected by the owner on 2026-12-09. See [decision 0002](../decisions/0002-selected-design-prototype.md) and [spec 002](../specs/002-prototype3.md).

## Change history

- 2026-12-09: Corrected the Canadian English URL prefix to `/en-ca/` (BCP 47 order: language, then region). The earlier `/ca-en/` was a typo by the owner; `ca` alone is the language code for Catalan.
