# 015 — Header survives extensions that hide `.hidden`

Status: Implemented and verified on the live site (2026-12-16). Plan approved by the owner.

## Context

On 2026-12-16 the owner opened the live site in Chrome and Edge (screen 2880 × 1800, 1800 CSS px wide) and saw no main menu, no phone button, no theme switch and no menu button in the header. Firefox at the same size showed everything.

Findings in the owner's Chrome 159:

- The desktop header items carry Tailwind's `hidden xl:block` / `hidden xl:inline-flex` (hidden below 1280 px, shown from 1280 px). The menu button carries `xl:hidden`, so it is correctly hidden at that width.
- With the site's own `.hidden` rule deleted from the page through the CSSOM, the items stayed hidden. An unlayered `.hidden { display: none }` came from outside the page's style sheets: the browser extension **WordUp**, installed in Chrome and Edge. The owner confirmed that the header appears once WordUp is turned off.
- Tailwind v4 puts utilities in the `utilities` cascade layer. An unlayered rule beats every layered rule, so `xl:block` can never undo the extension's `.hidden`.
- The same pattern hides the showroom note on the home page (`hidden lg:flex`).

Visitors may have WordUp or another extension with a generic `.hidden` rule. They would see no navigation and no phone number, and would not report it.

A second issue seen during the check: at exactly 1280 px, "Stair carpet", "Our work", "About us" and the phone number wrap onto two lines.

## Scope

- Replace the bare `hidden` utility with "hide below the breakpoint" utilities (`max-xl:hidden`, `max-lg:hidden`) wherever it is combined with a breakpoint that shows the element again. The look stays the same; a foreign `.hidden` rule no longer matches.
- Header at 1280 px: navigation labels and the phone button stay on one line, without horizontal overflow.
- Integration test: no public page renders an element with the bare `hidden` class.

## Out of scope

- Defending against extensions in general. An extension can hide anything; this only removes a common, generic class name from the elements that must stay visible.

## Implementation

- `_Header.cshtml`: the main navigation, the header theme switch and the phone button use `max-xl:hidden` instead of `hidden xl:block` / `hidden xl:inline-flex`. Their components (`.theme-switch`, `.btn`) already set the display value, and utilities beat components, so nothing else changes.
- `Index.cshtml`: the showroom note uses `flex max-lg:hidden` instead of `hidden lg:flex`.
- `.nav-link` gets `white-space: nowrap`, and the header phone button `whitespace-nowrap`, so both stay on one line at 1280 px. The logo gives up a little width at exactly 1280 px; there is no overflow.
- `PublicPageTests.Page_does_not_use_the_bare_hidden_class`: no public page renders an element with the `hidden` class.

## Verification

### Claude

Done on 2026-12-16.

- The new integration test failed on all 23 public pages before the fix and passed after it.
- Local Chromium, home page, light and dark, with an injected unlayered `.hidden { display: none }` (what WordUp adds): at 1440 px the menu, theme switch and phone button are visible; at 390 px the menu button is visible. Without it: 390, 768 and 1279 px show the menu button only, 1280 and 1440 px show the full header with every navigation label and the phone number on one line, no horizontal overflow.
- `tools/visual-check` on the home and flooring pages: no issues.
- Local results (full suites): unit 150/150, integration 125/125, UI 78/78.

### Owner

- 2026-12-16, after PR #27 was merged and deployed: the live site shows the main menu, phone button and theme switch in Chrome and Edge with WordUp turned on.
