# 0004 — Add a "Book a free measure" request form

Date: 2026-12-10 · Status: Accepted (owner, 2026-12-10)

## Context

`AGENTS.md` lists "Contact form and email sending" as out of scope for now and asks for a decision record before adding one.

On 2026-12-10 the owner asked how Canadian flooring retailers handle enquiries. Flooring Canada, Nufloors, Carpet One Canada and Déco Surfaces all have a free estimate or free measure form. NuWay Floors, the closest Calgary competitor, has none. The site's pages already end with "call us" or "book a measure"; visitors outside opening hours, or who prefer not to call, can only send an email.

The owner decided to add a short request form now and to set up email sending later.

## Options

1. **No form.** Keep phone, email and the showroom address. Nothing to build or run, but no way to leave a request in a few taps.
2. **Third-party form service** (for example Formspree). Little server code, but it loads another origin (conflicts with `script-src 'self'`), sends personal data outside Canada and adds a paid service.
3. **Server-rendered Razor form that sends an email.** A POST to the application, with anti-forgery and server-side validation, and an email to the company. No database: the request is not stored.

## Decision

Option 3, with these limits:

- One form: "Book a free measure", on its own page, linked from the header call-to-action areas and the end of each page. The phone number stays the main call to action.
- Short and mobile-first: name; phone or email (at least one); preferred contact method; neighbourhood or postal code; what the visitor is thinking about (materials from the catalog, plus "Not sure yet"); rooms or stairs (optional); best time to call; notes (optional).
- Not in the first version: file or photo upload, budget, "how did you hear about us", a date picker, marketing consent, SMS.
- No database and no file storage: the request is only sent on by email. Nothing is written to disk.
- Spam is handled without third-party scripts: a hidden honeypot field, a minimum fill time, and rate limiting per client IP. No reCAPTCHA.
- Email sending goes through an `IMeasureRequestSender` service. The transport (SMTP of the company's mailbox, or Azure Communication Services Email) is chosen and configured later, with credentials as Container App secrets.
- **Until a transport is configured,** a "not configured" sender accepts the request and the page shows the success message, as the owner asked, so the form can be reviewed end to end. It does not log the visitor's details: logs go to Log Analytics, and personal data must not end up there.
- No on/off switch. The agent proposed keeping the form off in production until email works, so real visitors never see "sent" for a request that goes nowhere. The owner declined: the site runs on a temporary Azure domain that nobody knows yet. **Email sending must therefore work before the real domain goes live**; a session reminder tracks this together with the launch steps.
- A short privacy notice is added (what is collected, why, that it is only emailed to the company and not stored by the website), as PIPEDA and Alberta's PIPA expect.

## Consequences

- `AGENTS.md` changes: "Contact form and email sending" moves out of the "Not included for now" list, with a link to this record. Photo upload stays out of scope.
- The site gains its first POST endpoint: anti-forgery, validation messages in English, rate limiting and tests for each.
- Before the real domain goes live, the owner must: choose the email transport, create the mailbox (`info@bowriverflooringyyc.ca` is not created yet), add the credentials as Container App secrets, and confirm the reply time shown on the page. A session reminder tracks this.
- If requests later need to be kept, answered or tracked, a database or CRM is a new decision.

## Change history

- 2026-12-15: Transport chosen: SMTP through the company's Microsoft 365 mailbox `info@bowriverflooringdecor.ca`, with the password as a Container App secret ([spec 012](../specs/012-measure-request-email.md)). A request that cannot be sent now shows an error asking the visitor to call, instead of the success message.
- 2026-12-29: Noted that email sending works in production since 2026-12-16. The sign-in uses OAuth 2.0 with a client secret instead of the mailbox password ([spec 014](../specs/014-smtp-oauth.md)).
