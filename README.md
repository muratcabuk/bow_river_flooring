# Bow River Flooring & Decor website

The public website of Bow River Flooring & Decor, Calgary. It is a single ASP.NET Core Razor Pages application, rendered on the server and styled with Tailwind CSS v4.

- Project rules: [AGENTS.md](AGENTS.md)
- Company details: [docs/COMPANY_CARD.md](docs/COMPANY_CARD.md)
- Design reference: [Prototype 3](docs/design/prototypes/claude/prototype3/PROTOTYPE_CARD.md) ([decision 0002](docs/decisions/0002-selected-design-prototype.md))
- Current implementation spec: [003 — Production site](docs/specs/003-production-site.md)

## Tools

[mise](https://mise.jdx.dev/) installs the pinned .NET SDK, Node.js, pnpm and uv from `mise.toml`:

```sh
mise install
```

Run `dotnet` and `docker` commands from `src/`.

## Build and run

```sh
cd src
dotnet build BowRiver.slnx        # also runs the pnpm frontend build in src/Web
dotnet run --project Web          # http://localhost:5180/ redirects to /en-ca/
```

While changing styles, rebuild the CSS on every save:

```sh
pnpm --dir Web run watch:css
```

## Test

Tests run locally only, in this order. Do not continue to the next level when one fails.

```sh
cd src
dotnet test --project tests/Web.UnitTests
dotnet test --project tests/Web.IntegrationTests
dotnet test --project tests/Web.UiTests
```

- The UI tests start the app on a free Kestrel port and install the matching Chromium build on the first run.
- To test a running instance instead, set `BASE_URL`, for example `BASE_URL=http://localhost:8080`.
- A failing UI test saves a screenshot and a Playwright trace in `src/tests/Web.UiTests/TestResults/ui-artifacts/`.

## Visual check

Screenshots of every page at 390, 768 and 1440 px in both themes, for local review: see [docs/tools/visual-check.md](docs/tools/visual-check.md).

## Docker

```sh
cd src
docker compose up --build         # production image on http://localhost:8080/
```

The image runs as a non-root user and listens on port 8080. Health endpoints are `/healthz/live` and `/healthz/ready`.

## Deployment

[`.github/workflows/deploy.yml`](.github/workflows/deploy.yml) builds the image on every pull request to `main`. When the pull request is merged, the workflow pushes `ghcr.io/muratcabuk/bow-river-flooring-web` and deploys it to Azure Container Apps. It logs in to Azure with OIDC and the managed identity, and checks `/healthz/ready` after the deploy. CI does not run tests; run them locally before pushing. Details: [spec 004](docs/specs/004-build-and-deploy.md). The Azure resources are configured by hand ([decision 0003](docs/decisions/0003-no-infrastructure-as-code.md)).

## Where things live

| Path | Contents |
|---|---|
| `src/deploy` | Deployment script used by the GitHub workflow |
| `src/Web/Pages` | Razor pages; `Shared/` holds the root layout and the shared partials |
| `src/Web/Catalog` | Categories and materials: they generate the tiles, the home page lists and the sitemap |
| `src/Web/appsettings.json` | Company details (`Company`), the primary domain and the indexing switch (`Site`) |
| `src/Web/Styles` | Tailwind input: tokens, fonts, base, components, content and motion |
| `src/Web/wwwroot` | Photos, logos, favicons and `js/site.js`; `css/` and `lib/` are build output |
| `tools/visual-check` | Agent tooling for screenshots (not part of the application) |

`Site:AllowIndexing` is `true` since 2026-12-10: search engines may index the site, and `robots.txt` allows crawling and lists the sitemap. Setting it to `false` adds `noindex` to every page and disallows crawling.

The "Book a free measure" form emails requests to `info@bowriverflooringdecor.ca` through Microsoft 365 (SMTP with OAuth 2.0, [spec 014](docs/specs/014-smtp-oauth.md)). Without the `Smtp__ClientSecret` environment variable, for example in local runs, the form accepts requests but sends nothing.
