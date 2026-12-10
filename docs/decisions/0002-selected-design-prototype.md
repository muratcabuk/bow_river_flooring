# 0002 — Selected design prototype

Date: 2026-12-09 · Status: Accepted (owner)

## Context

[Spec 001](../specs/001-design-prototypes.md) produced independent prototypes from Codex and Claude. The owner liked parts of Claude's Prototype 1 (River Stone) and Prototype 2 (Plank Layout). [Spec 002](../specs/002-prototype3.md) combined them into Claude's Prototype 3. Five owner review rounds refined it, and on 2026-12-09 the owner approved its design as final.

The [design brief](../design/DESIGN_BRIEF.md#prototype-to-use-in-the-design) requires the selected prototype path to be recorded both in the brief and in a decision record, and the two values to match.

## Options

1. Codex prototype 1 or 2.
2. Claude Prototype 1 or 2.
3. Claude Prototype 3, the combination refined with the owner.

## Decision

Option 3.

- PROTOTYPE PATH=docs/design/prototypes/claude/prototype3

The production site under `src/` uses this prototype as its design reference. That covers:

- layout, tokens (palette, fonts, spacing), light and smoky-charcoal dark themes;
- header behaviour (full menu from 1280 px, social icons always visible);
- the home hero slideshow, the drawn material tiles, the photo-hero detail pages and the motion set;
- the page set: home, Flooring and Interior listings, detail pages, About us.

## Consequences

- Production work may begin under `src/`. It needs its own spec and plan, approved by the owner before implementation.
- The prototype's placeholders do not carry over as content. That covers Unsplash photos, sample About text and unconfirmed claims; the list is in its [prototype card](../design/prototypes/claude/prototype3/PROTOTYPE_CARD.md). They are replaced or confirmed before publication.
- The prototype's static HTML, `site.js` and Tailwind input are design references, not code to copy as-is. Production follows `AGENTS.md`: Razor Pages, server-rendered theme and culture, `/en-ca/` routes, the CSP without inline styles, and so on.
- Changing the selected path later requires a new decision record and a matching update to the brief. If the two disagree, work stops and the owner is warned.

## Change history

- 2026-12-09: Corrected the Canadian English URL prefix to `/en-ca/` (BCP 47 order: language, then region). The earlier `/ca-en/` was a typo by the owner; `ca` alone is the language code for Catalan.
