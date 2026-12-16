# 013 — Google Analytics with a cookie banner

Status: Implemented (2026-12-15). Microsoft Clarity waits for its ID.

## Context

The owner supplied the company's Google tag snippet for the container `GTM-WBR44S8B`:

```html
<script async src="https://www.googletagmanager.com/gtm.js?id=GTM-WBR44S8B"></script>
<script>
  window.dataLayer = window.dataLayer || [];
  function gtag(){dataLayer.push(arguments);}
  gtag('js', new Date());
</script>
```

Google asks for it right after `<head>` on every page. On 2026-12-15 the container held one Google Analytics 4 destination, `G-FBMTC1D4VZ`, with the standard automatic events (page views, scrolls, outbound clicks, downloads, form interactions, site search, video) and no custom HTML tags.

`AGENTS.md` requires that the CSP `script-src` stays `'self'` apart from the Google Analytics and Clarity origins, and that analytics runs only after the visitor accepts a cookie banner (Consent Mode v2).

## Owner decisions (2026-12-15)

- Use the supplied Google tag (Tag Manager container) rather than a bare GA4 `gtag.js` id. The agent noted that Tag Manager can add scripts without a code review. That is acceptable while the container only holds the GA4 tag; custom HTML tags would also be blocked by the CSP.
- One pull request together with [spec 012](012-measure-request-email.md).

## Implementation

- `Analytics:GoogleTagId` = `GTM-WBR44S8B` in `appsettings.json`. Empty turns off the tag, the banner, the footer link and the extra CSP origins.
- `<head>`: right after the viewport meta, `js/consent.js` with `data-google-tag`. It runs Google's inline setup (`dataLayer`, `gtag`, `gtag('js', …)`) from a file, because the CSP allows no inline script, and sets the Consent Mode v2 defaults. Advertising storage, user data and personalization are always denied; analytics storage only after "Allow".
- Once the visitor has allowed it, the server renders Google's `gtm.js` script in `<head>` on every page, as Google asks. On the page where the visitor clicks "Allow", `consent.js` adds the same script.
- Cookie banner (`_ConsentBanner`): a bar at the bottom of the viewport, not a modal, labelled "Cookie choice", with "Allow" and "No thanks" in the same style. It links to the privacy notice. It is rendered hidden once answered, so it never flashes, and is hidden without JavaScript, because the tag cannot run then. While it is open, the page gets bottom padding and scroll padding equal to its height, so the footer and focused elements are never covered.
- `consent` cookie: `granted` or `denied`, 180 days, first-party, necessary (no consent needed).
- Footer "Cookie settings" reopens the banner and moves focus to it. "No thanks" after an earlier "Allow" removes the `_ga` cookies and reloads the page, so the tag that already ran is gone.
- CSP, only when a tag id is set:
  - `script-src`: `https://*.googletagmanager.com`;
  - `img-src`: `https://*.google-analytics.com https://*.googletagmanager.com`;
  - `connect-src`: `https://*.google-analytics.com https://*.analytics.google.com https://*.googletagmanager.com https://www.google.com`.

  The last host came from a check with the real container: GA4 sends a copy of each hit to `www.google.com/g/collect`, which the CSP blocked first.
- Privacy notice: a "Visitor statistics" section (what Google Analytics collects, storage partly outside Canada, cookies up to two years, how to change the answer). It is still marked as sample text for the company's review.

## Verification

### Claude

Done on 2026-12-15.

- Unit tests: consent cookie values, tag id format, the layout model's tag id and consent answer.
- Integration tests: a first visit has the banner and no tag; with `consent=granted` the tag is in `<head>` and the banner is hidden; with `denied` or any other value there is no tag; without a tag id there is no tag, no banner, no footer link and `script-src 'self'`; CSP hosts.
- UI tests, desktop and phone (Google requests are answered locally and recorded): "Allow" loads the tag now and on the next page; "No thanks" never loads it; "Cookie settings" reopens the banner, focuses it and withdraws consent; axe passes with the banner open in both themes.
- With the real container on a local run, "Allow" loaded `gtm.js`, and a `page_view` hit left for Google Analytics on two pages with no console or CSP errors. The hits were aborted after being recorded, so the GA property received no local traffic.
- Visual check: the banner and the page bottom at 390, 768 and 1440 px in light and dark themes; `tools/visual-check` on the home, measure and privacy pages reported no issues.
- Local results (full suites, together with spec 012): unit 147/147, integration 101/101, UI 78/78.
