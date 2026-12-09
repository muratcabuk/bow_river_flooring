# Core Design Rules
- You can find all company information in `docs/COMPANY_CARD.md`, inside the `docs/` directory at the project root.
- Use `docs/design/assets/company-logo.png` as the source logo when implementing the site. You can also find other photos in this assets directory that may give you an idea about the company. You must check the subdirectories as well.
- The example domains provided must never be copied exactly; they must be used only for inspiration.
- In the mobile design, give due care to user experience and better presentation of the content. Avoid animations that would slow the page down excessively.
- Visual appeal must also be a priority on desktop. There will already be enough space to present the content.
- Load the first hero image eagerly and with high priority. Load below-the-fold images lazily as the visitor scrolls. Include tasteful desktop animations where they serve the design, without excessive or unnecessary movement.
- Since this is a home design website, particularly focused on flooring, carpet, and interior design, font selection is very important. Therefore, use modern, simple, soft fonts without excessive protrusions.
- Consider the company logo's colors when designing. However, if those colors do not suit the industry and design we are working on, try to incorporate the logo into the design unobtrusively. What matters most is that the page delivers the required quality; we must not sacrifice that for the logo.
- Offer users a choice of dark, light, and system color modes in the design.
- Use square corners rather than rounded shapes or rounded corners in this design.
- Use user-friendly URLs for categories and subcategories in the form `/ca-en/product-category-name` and `/ca-en/main-product-category-name/sub-category-name`.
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

Every library and technology that needs to be used but is not listed here must be raised with the user/developer, together with the reason for using it.

# Reviewing Example Sites and Creating Prototypes

- These prototypes are standalone design examples, not production application code. Keep them in the root-level `prototypes/` directory. Use the selected prototype as a reference when implementing the production site under `src/`.
- For reference inspection and prototype review, use the browser tool assigned to the active agent in `AGENTS.md`.
- For references, the website address of the relevant page is also in the README.md file in each reference directory. Starting from the homepage at depth 0, agents may follow links to a maximum depth of 4 until they have obtained the requested design features, text, menu structure, and other information. The limit applies to link depth, not the total number of pages inspected.
- Each agent will save the prototypes it creates as prototype[i], namely prototype1, prototype2, prototype3, under a directory named after its own AI technology (codex, antigravity, claude) within the prototypes directory.
- Regardless of the technology an agent uses, a sample design (prototype) must ultimately be created, and when another AI technology (claude, antigravity, codex) is used, it must be able to read these prototypes and continue from where the work left off without needing to design again.
- Prototypes must include detailed explanations for other AI technologies. These explanatory texts must not be in the actual project code. The AI agent that will use them must pay attention to this.
- For each distinct prototype, create prototype folders (prototype1, prototype2, prototype3) containing a sample homepage, a sample listing page, and a sample detail page, and add the relevant files (css, html, javascript, svg, icon, etc.) to these folders.
- At least one agent must complete a set of at least three distinct prototypes. Other agents may contribute additional designs.
- For each prototype, create a PROTOTYPE_CARD.md file in the relevant prototype folder and add the following information.
  - Which websites were used as references
  - Which frontend technologies are or may be needed to design the page; or specify the technologies used and why they were used
  - Define a color palette
  - Provide information about its general characteristics. It must answer questions such as: What was given attention? What was emphasized? What is the page's design philosophy?

# Prototype to Use in the Design
After the prototype considered suitable for the design has been selected, it will be entered under `SELECTED PROTOTYPE PATH` below. Write the full directory path, for example `prototypes/claude/prototype1`.

Production implementation under `src/` may begin once at least one agent has completed its prototype set and one completed prototype has been selected and recorded here and in the decision record.

This selection will also be recorded in the documentation as a decision. If a change to this path is requested in the future, the user/developer will be warned. Each time, compare the value here with the PROTOTYPE PATH value recorded in the decisions; if there is an inconsistency, work must not continue, and the user/developer must be warned.

- SELECTED PROTOTYPE PATH=
