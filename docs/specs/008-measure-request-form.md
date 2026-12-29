# 008 — "Book a free measure" request form

Status: Implemented (2026-12-10). Email sending works in production since 2026-12-16 ([spec 014](014-smtp-oauth.md)). The company still has to review the privacy text.

Decision: [0004](../decisions/0004-measure-request-form.md).

## Context

The owner wants a short request form, based on what Canadian flooring retailers offer (Flooring Canada, Nufloors, Carpet One Canada, Déco Surfaces). Email sending is set up later; until then the form shows the success message without sending. The owner decided against an on/off switch because the site is still on a temporary domain; email must work before the real domain goes live.

## Page

- Address: `/en-ca/book-a-measure` (`Pages/BookAMeasure.cshtml`), in `sitemap.xml`. Title "Book a Free Measure".
- Layout: a plain page header like the About page. Form on the start side; on the end side, what happens next, the phone numbers, the email and the showroom address. Opening hours are not known yet (question 1 in `COMPANY_QUESTIONS.md`), so they are not shown.
- Linked from:
  - the home page process step "Measure at home";
  - the site footer, which ends every page.

  The header keeps the phone button as the main call to action.

## Fields

| Field | Type | Required | Notes |
|---|---|---|---|
| Name | text, `autocomplete="name"` | Yes | Up to 100 characters |
| Phone | `type="tel"`, `autocomplete="tel"` | One of phone or email | Canadian format check, any common spacing |
| Email | `type="email"`, `autocomplete="email"` | One of phone or email | |
| Best way to reach you | radio: Phone call, Text, Email | Yes | The chosen method's field must be filled |
| Neighbourhood or postal code | text, `autocomplete="postal-code"` | Yes | Free text, up to 60 characters |
| What are you thinking about? | checkboxes from `SiteCatalog` plus "Not sure yet" | At least one | Generated from the catalog, so new materials appear automatically |
| Rooms or stairs | text | No | For example "basement and 13 stairs" |
| Best time to call | select: Morning, Afternoon, Evening, Any time | No | |
| Notes | textarea | No | Up to 1,000 characters |
| Honeypot | hidden text field | Must be empty | Not shown, not read by screen readers |

Below the form: one line of privacy notice with a link to a short privacy page (`/en-ca/privacy`).

## Behaviour

- POST to the same page; Razor Pages anti-forgery token; DataAnnotations plus a custom rule for "phone or email" and "the chosen method's field is filled".
- Errors: an error summary at the top with links to the fields, and a message under each field (`aria-describedby`); values are kept.
- Spam: honeypot filled, or the form sent less than 3 seconds after it was rendered (timestamp in a protected hidden field via `IDataProtector`), is answered with the normal success page but not sent. Rate limit: 5 posts per IP per 10 minutes (`Microsoft.AspNetCore.RateLimiting`, built in), using the forwarded client IP; GET requests are not limited. The limits are settings in `MeasureRequestOptions`.
- Success: Post/Redirect/Get to `/en-ca/book-a-measure?sent=1`, showing "Thanks, we've got your request" and what happens next. No visitor details in the URL.
- `IMeasureRequestSender.SendAsync(MeasureRequest, CancellationToken)`:
  - `NotConfiguredMeasureRequestSender` (now): returns success; logs one line without personal data ("Measure request accepted; email transport not configured").
  - An SMTP or Azure Communication Services sender is added later, with settings in `IOptions<MeasureRequestOptions>` and secrets from environment variables.
- Time: the request time comes from `TimeProvider.GetUtcNow()` (for the future email).
- No JavaScript needed; the page works fully without it. No new packages.

## Privacy page

`/en-ca/privacy`: what the form collects, why, that it is emailed to the company and not stored by the website, cookies the site uses (necessary ones and, after consent, analytics), and how to contact the company. Sample text marked for the owner's review.

## Tests

- Unit: the validation rules (phone or email, chosen method filled, phone format), spam checks with an injected `TimeProvider`.
- Integration: GET shows the form; POST without an anti-forgery token is rejected; invalid POST returns 200 with errors and kept values; valid POST redirects and the sender is called once (substituted with NSubstitute); honeypot and too-fast posts are not sent; rate limit returns 429; the page and the privacy page are in the sitemap.
- UI (Playwright): fill and send the form on mobile; axe on the form page.

## Implementation

- `Requests/`: `MeasureRequestInput` (form model and validation), `MeasureRequest` (what is sent), `MeasureInterests` (checkbox choices from the catalog), `CanadianPhone`, `FormStamp` (protected render time), `IMeasureRequestSender` with `NotConfiguredMeasureRequestSender`, `MeasureRequestOptions`, rate limit policy.
- Rules that compare fields ("phone or email", "the chosen method's field is filled") run as property validators through `CrossFieldAttribute`, because MVC skips object-level validation while any property is invalid; this way every error shows at once.
- `Pages/BookAMeasure.cshtml` (+ thin page model) and `Pages/Privacy.cshtml`. Links from the home page step "Measure at home" and the footer (also a footer link to the privacy notice).
- Styles: form classes in `components.css`; a new theme-aware `--color-error` token.
- The page title starts with "Error:" when the form has errors; the summary uses `role="alert"` and links to each field.
- Anti-forgery tokens and form stamps use ASP.NET Core Data Protection. Its keys live in the container and change with a new revision, so a form opened before a deploy and sent after it is rejected (anti-forgery) — rare, and the visitor can send again.

## Acceptance criteria

- The form works with keyboard and screen reader: labels, grouped checkboxes (`fieldset`/`legend`), error summary, 44 px targets, both themes.
- Valid requests show the success message; invalid ones show clear errors without losing input.
- Nothing is stored on disk and no personal data is logged.
- Unit, integration and UI tests pass locally; visual check at 390, 768 and 1440 px in light and dark themes.

## Verification (2026-12-10)

- Tests (local): unit 105/105, integration 77/77, UI 62/62.
  - Unit: phone formats, every validation rule (all errors at once), request building, form stamp timing and forgery.
  - Integration: the form lists every catalog material; a valid post is sent once and redirects to the thank-you message; an invalid post shows all errors in form order with kept values; no anti-forgery token gives 400; honeypot and too-fast posts look sent but are not; posts over the limit get 429 while the page still loads; home and footer links.
  - UI: a phone visitor fills and sends the form from the footer link; the error state passes axe on desktop; axe runs on both new pages in both themes and on mobile.
- Manual check against the running site: GET, an invalid post, a valid post (one log line without visitor details), a post without a token (400), and the rate limit (429 after five posts).
- Visual check: both pages at 390, 768 and 1440 px in light and dark themes, with no issues reported.

## Before the real domain goes live (owner)

- Choose the transport (company mailbox SMTP or Azure Communication Services Email) and create `info@bowriverflooringyyc.ca`.
- Add the credentials as Container App secrets; the agent adds the matching sender.
- Confirm the reply time shown on the page and the privacy text.

Update (2026-12-15): the transport is SMTP through the Microsoft 365 mailbox `info@bowriverflooringdecor.ca`; see [spec 012](012-measure-request-email.md) for the sender and the owner steps.

Update (2026-12-29): email sending is done. The form delivers to `info@bowriverflooringdecor.ca` with OAuth 2.0 sign-in ([spec 014](014-smtp-oauth.md)). The "not configured" sender described above now runs only where the client secret is missing, such as local runs and tests.
