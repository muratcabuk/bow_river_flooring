# 0001 — Allow more than one motion moment per page

Date: 2026-12-09 · Status: Accepted (owner)

## Context

`AGENTS.md` (Frontend §9 and the "AI look" checklist) allowed at most one main moment of movement per page. In round 2 of [spec 002](../specs/002-prototype3.md), the Carpet detail page got a hero entrance. To follow the rule, Claude turned Prototype 1's widening photo frame on that page into a static photo. The owner liked the widening frame and asked for both.

## Options

1. Keep the rule and choose one moment per page.
2. Allow several moments per page, as long as each serves the design and they do not play at the same time.

## Decision

Option 2. A page may have more than one moment of movement, as long as each is purposeful and they do not compete on screen at the same time. All other motion rules stay:

- state transitions of 150–200 ms;
- no fade-up on every element;
- `prefers-reduced-motion` always respected;
- a visible pause control for auto-playing content.

## Consequences

- Prototype 3's Carpet page has both the hero entrance and the scroll-driven widening frame.
- Restraint still matters to avoid the "AI look". Reviews should still ask whether each animation earns its place.
- `AGENTS.md` §9 and §13 were updated to match.
