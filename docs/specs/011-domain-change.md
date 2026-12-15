# 011 — Move to the bowriverflooringdecor.ca domain

Status: Done (2026-12-15).

## Context

On 2026-12-15 the owner changed the company's domain from `https://bowriverflooringyyc.ca` to `https://bowriverflooringdecor.ca`. The site has been indexed on the old domain since 2026-12-10.

## Owner decisions (2026-12-15)

- The new primary domain is `bowriverflooringdecor.ca`.
- Completed specs, decisions and done reminders keep the old domain: they record what was true then. Only current settings, tests and live documents change.
- The owner handles the Azure, DNS and Search Console steps.

## Scope (agent)

| Change | Where |
|---|---|
| `Site:BaseUrl` (canonical, `hreflang`, `sitemap.xml`, `robots.txt`, Open Graph, JSON-LD) and `Company:Email` | `src/Web/appsettings.json` |
| Expected URLs and email in tests | `src/tests/Web.UnitTests`, `src/tests/Web.IntegrationTests` |
| Primary domain, previous domains, email | `docs/COMPANY_CARD.md` |
| Email in live documents | `docs/COMPANY_QUESTIONS.md`, `docs/PROJECT_PHOTO_PERMISSION.md` |
| Open reminders | `docs/SESSION_REMINDERS.md` |

Out of scope: Claude's design prototypes under `docs/design/prototypes/`, which are frozen references, and completed specs and decisions.

Assumption: the mailbox becomes `info@bowriverflooringdecor.ca`. The owner confirms it in question 6 of `COMPANY_QUESTIONS.md`.

## Owner steps

1. Bind `bowriverflooringdecor.ca` to the Container App with an Azure managed certificate (DNS in Cloudflare, DNS only).
2. Deploy this change only after the new domain serves the site.
3. ~~Keep the old domains and 301-redirect them to the new domain.~~ Dropped: see the owner decision below.
4. Google Search Console: verify the new domain and submit `https://bowriverflooringdecor.ca/sitemap.xml`. If the old domain was verified, use its Change of Address tool.
5. Confirm the secondary domain for the company card, if there is one.

## Verification

Unit, integration and UI tests run locally (see the agent's results below).

### Claude

Done on 2026-12-15. Local results: unit 119/119, integration 94/94, UI 70/70 passed. The only remaining mentions of the old domain in `src/` are in a test comment and build output (`bin/`).

Live check after the merge (2026-12-15, deploy run 49616044529 succeeded):

- `bowriverflooringdecor.ca` resolves to the Container App (`20.220.143.253`) with a valid certificate; `/` answers 302 to `/en-ca/`, `/healthz/ready` 200.
- `robots.txt` lists `https://bowriverflooringdecor.ca/sitemap.xml`; every sitemap `<loc>` uses the new domain.
- Canonical, `hreflang`, `og:url` and `og:image` use the new domain; the page shows `info@bowriverflooringdecor.ca`. No old-domain mention in the HTML or the sitemap.
- Open: `bowriverflooringyyc.ca`, `bowriverflooringyyc.com` and their `www` names are still in Cloudflare but have no A records (checked through `dns.google`), so they do not resolve and nothing redirects. `www.bowriverflooringdecor.ca` does not exist (NXDOMAIN).

Second check (2026-12-15), after the owner set up the redirects:

- The secondary domain is `bowriverflooringdecor.com`. Over https, `bowriverflooringdecor.com`, `www.bowriverflooringdecor.com` and `www.bowriverflooringdecor.ca` answer 301 to `https://bowriverflooringdecor.ca/`, keeping path and query.
- Over plain http the same three names answer 404 from Cloudflare. "Always Use HTTPS" (or a redirect rule that also matches http) is needed in both zones.
- The old `bowriverflooringyyc.ca` and `bowriverflooringyyc.com` names still have no A records, so they do not resolve.

Owner decision (2026-12-15): the old `bowriverflooringyyc.ca` and `bowriverflooringyyc.com` domains are stopped and will not be renewed. They get no redirects, and the owner does not want them in Google. Consequences:

- Old-domain results drop out of Google on their own once the domain stops resolving. The site was indexed there for only five days, so little ranking is lost.
- No Search Console Change of Address is possible without the old domain; the new domain is verified and its sitemap submitted as a fresh property.
- After the registration lapses, someone else may register the old names. Nothing on the site links to them.

Third check (2026-12-15), after the owner turned on "Always Use HTTPS" in Cloudflare: all eight http and https variants of `bowriverflooringdecor.ca`, `www.bowriverflooringdecor.ca`, `bowriverflooringdecor.com` and `www.bowriverflooringdecor.com` end on `https://bowriverflooringdecor.ca/en-ca/about?x=1` with 200, through 301s only, keeping path and query. Plain-http requests to the proxied names take two hops (http to https, then to the primary domain); the apex `.ca` is redirected to https by Azure in one hop.

Search Console (2026-12-15): the owner verified the new domain and submitted the sitemap. The `google-site-verification` TXT record is on `bowriverflooringdecor.ca`.
