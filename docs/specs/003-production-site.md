# 003 — Production site from Prototype 3

Status: Implemented (2026-12-09). Waiting for the owner's review of the running site.

## Context

[Decision 0002](../decisions/0002-selected-design-prototype.md) selected `docs/design/prototypes/claude/prototype3` as the design reference. The brief's `SELECTED PROTOTYPE PATH` holds the same value, so the two agree. This spec covers the first production implementation under `src/`. It is an ASP.NET Core Razor Pages application that reproduces all six prototype pages, with their sample text and placeholder photos, and follows `AGENTS.md`.

Real content (photos, history text, confirmed claims) replaces the samples later, in small follow-up changes.

## Scope

In scope:

- Root `mise.toml`: pin the .NET SDK (latest 10.0.x LTS patch) next to Node, pnpm and uv.
- `src/`: solution, `global.json`, `Directory.Build.props`, `Directory.Packages.props` (central versions and lock files), `src/Web`, `src/tests/Web.UnitTests`, `src/tests/Web.IntegrationTests`, `src/tests/Web.UiTests`.
- Pages, all under `/en-ca/`, in the routes from the design brief:

  | Route | Prototype page |
  |---|---|
  | `/en-ca/` | `index.html` (hero slideshow, worlds, stairs, process, area, FAQ) |
  | `/en-ca/flooring` | `flooring.html` |
  | `/en-ca/flooring/carpet` | `carpet.html` |
  | `/en-ca/interior` | `interior.html` |
  | `/en-ca/interior/wall-panelling` | `wall-panelling.html` |
  | `/en-ca/about` | `about.html` |

  Plus a styled 404 and error page, `/sitemap.xml`, `/robots.txt`, `/healthz/live` and `/healthz/ready`.
- Shared Razor structure, following the shared-UI rule in `AGENTS.md`: a root layout for the shell (head, header, footer), and shared partials or tag helpers for the repeated pieces. These cover the category header with the material tile row, the photo hero of detail pages, the fact strip, the "Worth remembering" list, FAQ lists, the cross-category band, responsive images and icons.
- A small in-memory site catalog (categories and their items: slug, name, descriptor, swatch, anchor, optional detail page). It drives the material tiles, the home category lists and the sitemap, so a new material appears everywhere at once. Company details (address, phones, email, map link, social links) come from `appsettings.json` through `IOptions<CompanyOptions>`.
- Frontend: Tailwind v4 input split by responsibility under `src/Web/Styles/` (`tokens.css`, `fonts.css`, `base.css`, `components.css`, `content.css`, `site.css`), ported from the prototype's `styles.css`. A single `wwwroot/js/site.js` ports the prototype behaviour: theme switch, mobile menu, slideshow and hero reveal. `pnpm` builds the CSS and copies fonts and icons into `wwwroot/lib`, and `dotnet build` runs that build.
- Theme: the server renders `<html data-theme>` and the checked radio from the `theme` cookie. With no cookie, CSS follows the system setting.
- Culture: `en-CA` only, with the `/en-ca/` prefix from the route. `/` redirects using cookie > `Accept-Language` > `en-CA`. A culture endpoint writes the cookie and returns to the same page, and the language selector stays hidden while there is one language. Western digits and the Gregorian calendar are set explicitly.
- SEO on every page: title `{Page} | Bow River Flooring & Decor`, a meta description of 140–160 characters, canonical, `hreflang` with `x-default`, Open Graph and `LocalBusiness` JSON-LD. URLs use the primary domain `https://bowriverflooringyyc.ca`.
- Security: HTTPS and HSTS, `UseForwardedHeaders`, and NetEscapades security headers with a strict CSP (`script-src 'self'`, `style-src 'self'`, no inline scripts or styles). The prototype's inline `style="--i:n"` stagger moves into CSS.
- Static files: images copied from the prototype into `wwwroot/img` (WebP, three widths), fingerprinted URLs (`asp-append-version`, and versioned `srcset` entries through a tag helper) and long-lived `Cache-Control` for versioned URLs.
- Tests at all three levels (see Acceptance criteria).
- `src/Dockerfile` (multi-stage, non-root), `src/docker-compose.yml` and `.dockerignore` for local runs.

Out of scope here (later specs):

- OpenTofu (`src/infra`), Azure Container Apps and the GitHub Actions build-push-deploy workflow.
- Cookie banner, Google Analytics and Microsoft Clarity. There are no IDs yet, and with no non-essential cookies a banner would have nothing to ask for.
- Replacing sample content and photos.

## Plan

1. Tooling: pin .NET in `mise.toml`, add `global.json`, `Directory.Build.props` (nullable, `TreatWarningsAsErrors`, lock files) and `Directory.Packages.props`.
2. Web skeleton: `Program.cs` with forwarded headers, HSTS and HTTPS, security headers, request localization, the culture route convention, static files with caching, health checks and status code pages.
3. Services: site catalog, company options, culture catalog and redirect logic, theme preference, SEO metadata (canonical, `hreflang`, JSON-LD), sitemap and robots, responsive image and icon tag helpers.
4. Frontend build: `package.json` and lock file in `src/Web`, the Tailwind input split into the files above, and an MSBuild target that runs the pnpm build before compile.
5. Layout and shared pieces, then the six pages ported from the prototype, with prototype-only explanatory comments removed.
6. Tests: unit, then integration, then UI with axe.
7. Docker files, then a local `docker build` and run.
8. Visual check with the Playwright CLI at 390, 768 and 1440 px in both themes, compared with the prototype screenshots, and fixes.
9. Update this spec, the session reminders and `README.md` (how to build, run and test).

## Dependencies to add

Each package is checked for its latest stable version, licence and release activity when it is installed.

| Package | Where | Why | Framework alternative |
|---|---|---|---|
| NetEscapades.AspNetCore.SecurityHeaders | Web | CSP and security headers; listed in `AGENTS.md` | None built in for CSP |
| tailwindcss, @tailwindcss/cli | Web (pnpm) | CSS build; required by the brief | — |
| @fontsource-variable/outfit, @fontsource-variable/figtree | Web (pnpm) | Self-hosted fonts of the prototype (OFL) | — |
| lucide-static | Web (pnpm) | Icons from the brief, inlined on the server | — |
| simple-icons | Web (pnpm) | Facebook and Instagram marks (CC0), approved in spec 002 | — |
| xunit.v3, Shouldly, NSubstitute | tests | Required by `AGENTS.md` | — |
| Microsoft.AspNetCore.Mvc.Testing | integration, UI tests | `WebApplicationFactory`; required by `AGENTS.md` | — |
| AngleSharp | integration tests | Parses HTML to check head tags reliably instead of with regular expressions | String matching (brittle) |
| Microsoft.Playwright | UI tests | Required by `AGENTS.md` | — |
| Deque.AxeCore.Playwright | UI tests | The axe checks required by `AGENTS.md`, maintained by Deque | Injecting `axe-core` by hand |

No animation library is added. The prototype's motion uses native CSS and JavaScript only.

## Open points for the owner

- Indexing before launch: `robots.txt` and the pages carry `noindex` while `Seo:AllowIndexing` is `false`, the default. Sample photos and unconfirmed claims must not be indexed. It is switched on at launch. Update (2026-12-29): indexing has been on since 2026-12-10; the setting is `Site:AllowIndexing`.
- Placeholder content stays visible as in the prototype: "Sample photo:" in alt text and the "Sample text" notes on the About page.
- Facebook and Instagram links stay `#`, as approved in spec 002, until the company card has the addresses.
- The About meta description in the prototype is 163 characters; it is shortened to fit 140–160.

## Acceptance criteria

- `dotnet build` from `src/` builds the frontend and the app with no warnings.
- The six pages match the prototype's layout, content, motion and both themes at 390, 768 and 1440 px.
- Unit tests cover culture resolution and URL mapping, the redirect choice, return-URL validation, theme cookie parsing, `srcset` and canonical/`hreflang` URL generation, sitemap output, catalog slugs (ASCII `a-z0-9-` only) and icon SVG normalisation.
- Integration tests cover every public page (200, single `h1`, title pattern, description length, canonical, `hreflang`, Open Graph, JSON-LD), the `/` redirect, 404 for unprefixed and unknown-culture URLs, `sitemap.xml`, `robots.txt`, security headers including the CSP, health endpoints, the theme cookie and the culture endpoint.
- UI tests (Playwright for .NET, real Kestrel port, reduced motion) cover desktop and mobile navigation home → Flooring → Carpet and Interior → Wall panelling, the mobile menu, theme persistence, the slideshow controls and axe checks (WCAG 2.2 AA) on every page. Screenshots and traces are saved on failure.
- All three levels pass locally in order: unit → integration → UI.
- The Docker image builds and runs as a non-root user, and `/healthz/live` responds.

## Implementation notes

Decisions made while building, for the next agent:

- **Approval:** the owner approved the plan on 2026-12-09, including AngleSharp, Deque.AxeCore.Playwright and `noindex` by default.
- **Test runner:** the .NET 10 SDK no longer runs `dotnet test` through VSTest with xUnit v3, so `src/global.json` opts into Microsoft.Testing.Platform. `Microsoft.NET.Test.Sdk` and `xunit.runner.visualstudio` are therefore not used. Run tests with `dotnet test --project <path>`.
- **Links:** endpoint routing does not carry the ambient `culture` route value to a different page, so `asp-page` produced empty links. Views use `Url.SitePage("/Page", fragment)` (`Infrastructure/SiteUrlHelperExtensions.cs`), which passes the culture explicitly.
- **Routes:** `CultureRouteConvention` prefixes every page except `Pages/Errors` with `{culture:siteculture}`, turns file names into kebab-case slugs (`WallPanelling` → `wall-panelling`) and removes the duplicate `.../Index` routes.
- **Theme attribute:** Razor never drops `data-*` attributes with a null value, so the layout writes `data-theme` only when the visitor chose Light or Dark.
- **JSON-LD:** the `<script type="application/ld+json">` uses Razor's `<!script>` opt-out, so the URL tag helper does not encode the `+` in its type.
- **No inline styles:** the prototype's `style="--i:n"` hero stagger became `:nth-child` delays in `Styles/motion.css`. Integration tests assert that no element has a `style` attribute and that there are no inline scripts.
- **Shared structure:** the root layout (`_Layout`) holds the shell. Category listing pages share `_CategoryHero` (with the generated material tiles) and `_CrossCategory`. Detail pages share `_DetailHero`, `_FactStrip`, `_Tips` and `_DetailFaq`. `_StairFacts` and `_CategoryLinks` hold content that repeats across pages.
- **Icons:** `scripts/icons.json` lists the Lucide and Simple Icons files that the build copies; `<icon name="..." />` and `<icon brand="..." />` inline them. A missing icon fails loudly.
- **Images:** `<responsive-img>` renders fingerprinted `src` and `srcset` from `wwwroot/img/photos/{name}-{width}.webp`. It is lazy by default; `priority="true"` marks the first hero photo.
- **HSTS:** NetEscapades never sends HSTS for `localhost`, so integration tests use the host `site.test`.
- **Container:** the image logs two expected warnings: an ephemeral Data Protection key ring (no feature uses Data Protection yet) and no HTTPS port for redirection (the ingress terminates TLS and forwards `X-Forwarded-Proto`). Health probes are exempt from the HTTPS redirect.
- **Favicons:** `favicon.ico` (16 and 32 px) and `apple-touch-icon.png` (180 px) were generated from `favicon.svg`, because the repository had only the SVG.

- **URL prefix (2026-12-09, owner correction):** the prefix changed from `/ca-en/` to `/en-ca/`; only `CultureCatalog.CanadianEnglish` had to change in code. The old prefix now returns 404, and a test checks it. No redirect was added because the site was never published.

## Verification (2026-12-09)

- `dotnet build BowRiver.slnx`: 0 warnings, 0 errors.
- Unit tests: 83 passed. Integration tests: 41 passed. UI tests: 27 passed (desktop and mobile navigation, the menu, theme persistence, the slideshow, and axe WCAG 2.2 AA on all six pages and the 404 page, in both themes and on a phone).
- Docker: the image builds, runs as uid 1654 with a read-only file system, and every page, asset and health endpoint responds.
- Visual check: screenshots of the six pages at 390, 768 and 1440 px in both themes, taken from the Docker image, match the prototype's screenshots. There was no horizontal overflow and there were no console errors (CSP included). With motion allowed, the hero reveal runs, the slideshow advances after 7 s and Pause stops it.

## Status

Implemented (2026-12-09). Next: the owner reviews the running site. Real photos and confirmed content replace the samples in follow-up changes.
