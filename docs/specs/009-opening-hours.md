# 009 — Opening hours

Status: Implemented (2026-12-10). Plan approved by the owner.

## Context

The site shows no opening hours. On 2026-12-10 the owner gave them: **Monday to Saturday 9:00 to 17:00, closed on Sunday.** This answers question 1 in [COMPANY_QUESTIONS.md](../COMPANY_QUESTIONS.md).

## Scope

- `docs/COMPANY_CARD.md`: add the hours (the card is the source for company details).
- `CompanyOptions` and `appsettings.json`: hours as structured data: days, opening time and closing time, in the showroom's IANA time zone `America/Edmonton`. Not a preformatted string.
- Display, formatted with the current culture (no hardcoded format), for example "Mon to Sat 9:00 a.m. to 5:00 p.m., Sunday closed" in `en-CA`:
  - footer, under the address;
  - About page, "Find us" section;
  - "Book a free measure" page, next to the showroom address.
- JSON-LD `LocalBusiness`: `openingHoursSpecification` for Monday to Saturday.
- The FAQ answer that says "during opening hours" stays as is; the hours are now on every page.

## Implementation

- `Company/OpeningHours.cs`: `OpeningHoursOptions` (days, `Opens`, `Closes` as `TimeOnly`) and `OpeningHoursText`, which groups consecutive days ("Monday to Saturday") and lists the missing days as "Closed". Day names and times come from the page culture.
- `CompanyOptions.OpeningHours` and `TimeZone` (`America/Edmonton`), set in `appsettings.json`.
- `_OpeningHours` partial (a `dl`), used in the footer, on the About page ("Showroom hours" with a new `clock` icon) and on the "Book a free measure" page.
- JSON-LD `openingHoursSpecification` with English day names and 24-hour times, as schema.org expects.

## Out of scope

- Holiday hours and an "open now" badge. An "open now" badge needs the visitor's clock and holiday rules; it can come later.

## Tests

- Unit: the hours text for `en-CA`; the JSON-LD hours specification.
- Integration: the footer shows the hours on every public page; JSON-LD contains `openingHoursSpecification` with Monday to Saturday, 09:00 to 17:00.

## Verification (2026-12-10)

- Tests (local): unit 108/108, integration 77/77, UI 62/62.
  - Unit: grouping of days, separate periods, gaps, and no hours. Expected times are built with the `en-CA` culture, because ICU puts a narrow no-break space before "a.m.".
  - Integration: every public page has the hours in the footer and the `openingHoursSpecification` in its JSON-LD.
- Visual check: About and "Book a free measure" at 390, 768 and 1440 px in light and dark themes, with no issues reported.

## Acceptance criteria

- The hours appear in the footer, on the About and "Book a free measure" pages, and in the JSON-LD.
- No hardcoded date or time format.
- Unit, integration and UI tests pass locally; visual check at 390, 768 and 1440 px in light and dark themes.
