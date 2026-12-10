# Visual check tooling

Agent tooling for the local visual verification required by `AGENTS.md` (Frontend §14). It lives in `tools/visual-check/`, separate from the production frontend (`src/Web`) and from the prototype tooling (`docs/design/prototypes/claude`). It is not production code: nothing in `src/` depends on it, and the Docker image does not include it.

The automated UI test suite stays in Playwright for .NET (`src/tests/Web.UiTests`). This tool is for looking at the site, not for pass/fail tests.

## Contents

| File | Purpose |
|---|---|
| `package.json`, `pnpm-lock.yaml` | `@playwright/cli` (interactive browser commands) and `playwright` (scripted screenshots), pinned |
| `screenshots.mjs` | Full-page screenshots of every page at 390, 768 and 1440 px, light and dark, with reduced motion |
| `motion-check.mjs` | Checks what reduced-motion screenshots cannot show: hero reveal, slideshow autoplay, Pause, listing entrance |
| `lib.mjs` | Reads the page list from the running site's `sitemap.xml` and adds a 404 page |
| `output/` | Screenshots (git-ignored) |

Because the page list comes from `sitemap.xml`, a new page is checked without editing the tool.

## Install

Node.js and pnpm come from the root `mise.toml`.

```sh
cd tools/visual-check
pnpm install --frozen-lockfile
pnpm run install-browsers
```

## Use

Start the site first, either `cd src && dotnet run --project Web` (http://localhost:5180) or `cd src && docker compose up --build` (http://localhost:8080). Then:

```sh
cd tools/visual-check
pnpm run shots                               # all pages, 3 widths, 2 themes -> output/
BASE_URL=http://localhost:8080 pnpm run shots
PAGES=/en-ca/,/en-ca/about WIDTHS=390 THEMES=dark pnpm run shots
pnpm run motion                              # motion checks with motion allowed
```

`shots` exits non-zero and lists the problem when a page overflows horizontally, logs a console error (including CSP violations) or has an image that did not load. It waits at most 5 s for each image, so a lazy image that is never shown (for example one hidden at that width) is reported instead of hanging the run.

### Interactive checks with the Playwright CLI

Use the CLI for a single interaction, such as opening the menu, trying a hover state or reading the accessibility snapshot:

```sh
cd tools/visual-check
npx playwright-cli open http://localhost:5180/en-ca/flooring
npx playwright-cli resize 390 844
npx playwright-cli click "getByRole('button', { name: 'Open menu' })"
npx playwright-cli screenshot --filename=output/menu.png
npx playwright-cli snapshot                  # element refs for further commands
npx playwright-cli close
```

`npx playwright-cli --help` lists every command, including colour-scheme and reduced-motion emulation. The CLI keeps session files in `.playwright-cli/`, which is git-ignored.

## Review cycle

Take screenshots, critique them against the design reference (`docs/design/prototypes/claude/prototype3/screenshots/`) and the "AI look" checklist, fix, and repeat. Check both themes at every width. RTL screenshots become mandatory once an RTL language is added.

## Updating

Keep `playwright` on the latest stable release. After an update, run `pnpm run install-browsers` again. `@playwright/cli` is pre-1.0; check its release notes before updating.
