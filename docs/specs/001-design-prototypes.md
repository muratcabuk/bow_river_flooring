# 001 — Design Prototypes

## Scope and acceptance criteria

Follow the [design brief](../design/DESIGN_BRIEF.md). Each participating agent delivers two independently viewable designs, each with linked home, category and detail pages, local assets and a prototype card. Verify navigation, keyboard operation, motion preferences and both themes at 390, 768 and 1440 CSS pixels. Document temporary content and its replacement. Selection belongs to the owner.

## Outcome

On 2026-12-09, the owner chose to combine parts of Claude's Prototypes 1 and 2 into a third prototype rather than select one of the designs here. That work continued in [spec 002](002-prototype3.md), and its result, `docs/design/prototypes/claude/prototype3`, was selected ([decision 0002](../decisions/0002-selected-design-prototype.md)). The prototypes in this spec remain as references.

## Codex

Completed on 2026-12-09. Review [the room-led design](../design/prototypes/codex/prototype1/index.html) and [the sample catalogue](../design/prototypes/codex/prototype2/index.html). Each folder includes its prototype card, local assets and 18 screenshots. All six pages passed Chromium checks at the three required widths in both themes, with reduced motion enabled. Checks covered image loading, horizontal overflow, heading count, automated axe rules, keyboard menu operation, theme persistence and navigation from home to detail. Selection is pending owner review.

## Claude

Completed on 2026-12-09. Review [River Stone](../design/prototypes/claude/prototype1/index.html) and [Plank Layout](../design/prototypes/claude/prototype2/index.html).

- **River Stone** leads with the split between Flooring and Interior. Its palette is limestone and glacier. Its signature is a river line traced from the logo, and the detail page is Carpet & stair runners.
- **Plank Layout** leads with rooms. Boards are laid in a running bond, and blue chalk lines and dimension marks act as signatures. The detail page is Luxury vinyl plank.

Each folder has its own `PROTOTYPE_CARD.md`, local assets, page sources in `src/` and 18 screenshots. The card records rationale, palette, placeholder inventory and claims for the owner to confirm.

Tooling stays in `docs/design/prototypes/claude/`, with its own `package.json` and lockfile, and is pinned to:
- Tailwind CSS 4.3.5
- Playwright 1.65.2 and Playwright CLI 0.1.25
- axe-core 4.14.1
- Fontsource Outfit, Figtree, Manrope and Albert Sans
- lucide-static 1.89.0
- simple-icons 16.40.0 (added on 2026-12-09 for Prototype 3; see [spec 002](002-prototype3.md))

No animation library is used. Run `pnpm run build` and then `pnpm run verify` there.

`scripts/verify.mjs` served all six pages over HTTP. They passed every Chromium check at 390, 768 and 1440 px in both themes, with reduced motion enabled:
- no horizontal overflow
- a single `h1`
- image loading and alt text
- `lang`/`dir`
- console errors
- axe rules for WCAG 2.2 AA and best practice
- keyboard menu operation
- theme persistence through the cookie
- navigation from home to listing to detail

Placeholder photographs come from Unsplash. Company work photos were reviewed only and are not used. Selection is pending owner review.

## Antigravity

Not participating. The owner decided on 2026-12-09 that Antigravity will not produce designs for this spec.
