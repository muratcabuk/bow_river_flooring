# Project Description and Scope
- All company details must be read from docs/COMPANY_CARD.md.
- Project scope: Building and publishing the website of a flooring and decoration company, and setting up email services.

# Core Project Rules
- At the start of each session, read [Session Reminders](docs/SESSION_REMINDERS.md) and briefly remind the user of any unchecked items in their language. During the session, add new reminders for the next session in English and check off items once resolved. Update an existing reminder if it already covers the topic.
- Agents must communicate in the language used by the user/developer and present texts in the user's language. However, all notes must be taken in English.
- When agents use equivalents of English technical terms in the user's language while communicating with the user/developer, the English terms must also be provided in parentheses.
- Every situation encountered for the first time must be raised with the user/developer.
- All production source-code-related content must be in the src folder. This includes deployment scripts and other deployment-related files. Standalone design prototypes are an exception: keep them under `docs/design/prototypes/` as design references for the production implementation.
- Subdirectories must be created within src wherever needed for organization, isolation, technology, or categorization.
- The main directory for all documentation is docs. Subdirectories must be created as needed to group documents, specs, and decisions.
- If the user/developer asks agents to do something contrary to best practices, agents must always present the best practice for that work to the user/developer or ask them about it.
- **Decisions** are recorded locally as `docs/decisions/NNNN-name.md` (context, options, decision, consequences). They must be followed. If a decision turns out to be wrong, do not work around it; state this explicitly and propose a new decision record.
- **Features** are divided into specs at `docs/specs/NNN-name.md`; write a spec for each feature. Read the relevant spec before implementation and update its status when finished.
- When the user asks multiple agents to work independently on the same task, use one numbered spec for that task. Record the shared scope and acceptance criteria once. Give each participating agent a named section for its status, deliverable paths, and verification results. Each agent updates its own section. Raise proposed changes to the shared scope or acceptance criteria with the user before applying them.
- If a request appears to call for independent alternatives or parallel evaluations and the user has not specified how to track them, suggest a shared spec with named agent sections before creating separate specs.
- Document lifecycle:
  - Draft documents may be edited freely.
  - Once code depends on a document, either make a small, local edit and add a dated change history entry, or write a linked successor document.
- Non-trivial work begins by reading the relevant spec. Then propose a plan and **wait for approval**.
- Keep changes small and reviewable. When uncertain, do not guess; ask a brief question.
- Reference the relevant spec number in branches, commits, and PRs.
- Communicate in the language used by the user/developer. Everything written to the repository (code, comments, commit messages, specs, decision records, documents) must be in **English**.

# Development Environment and Tool Management

- Manage development SDKs, runtimes, and CLI tools through mise. Declare and pin tools such as the .NET SDK (`dotnet`), Node.js, pnpm, and uv in the root `mise.toml`, and install them through mise.
- If a subdirectory genuinely requires a different version of a tool, add a separate `mise.toml` in that directory for the required version. Keep shared tool versions in the root configuration.
- Use **pnpm instead of npm** for JavaScript package management, frontend dependencies, and package scripts.
- Use **uv** for Python dependency management, virtual environment creation, and running Python code. Use **uvx** to run standalone Python tools where appropriate. Declare uv in `mise.toml`; uvx is provided with uv.
- Use mise to manage the base development tools. Install and run packages and tools managed by pnpm or uv through those package managers rather than installing them separately through mise.
- The active agent may configure or fix tool discovery, PATH settings, and editor integration where needed, including .NET SDK discovery in terminals and VS Code. If the agent cannot complete a required step itself, it must clearly explain what the user/developer needs to do.

# Docker, Azure, and Deployment

- All Azure resources run in **Canada Central** (data stays in Canada).
- Hosting uses Azure Container Apps. The image is stored in GHCR; the Container App pulls it using a read-only token, which is stored as a Container App secret.
- The Dockerfile is multi-stage, and the application runs as a non-root user.
- Keep `minReplicas: 1` and `maxReplicas: 1` until an explicit scaling decision is made.
- Use `UseForwardedHeaders` because the application runs behind ingress.
- Logs are written only to stdout; Container Apps forwards them to Log Analytics. Because the site is not business-critical, do not set up Application Insights, availability tests, or alert rules. The owner sets up budget alerts in the Azure portal themselves.
- Health endpoints:
  - `/healthz/live` checks only the process and serves the liveness and startup probes.
  - `/healthz/ready` indicates that the application is ready to receive requests and serves the readiness probe. When an external dependency is added, put its check here; a dependency outage must not cause a restart loop.
- **CI (GitHub Actions) only builds, pushes the image to GHCR, and deploys; it does not run tests.** Tests run locally (see [Testing Rules](#testing-rules)).

# Testing Rules

Every feature or bug fix comes with tests. Work is not considered complete until tests are written and pass **locally**. Testing is performed only locally.

- **Unit** (`src/tests/Web.UnitTests`): Use xUnit, Shouldly, and NSubstitute. Test only pure logic: slug generation, culture resolution, time conversion, URL generation, and validation. Do not use the network; inject `TimeProvider`; do not use sleep.
- **Integration** (`src/tests/Web.IntegrationTests`): Use `WebApplicationFactory`. Scope: public pages, culture routing and the `/` redirect, `hreflang`, `sitemap.xml`, `robots.txt`, security headers, and health endpoints.
- **UI** (`src/tests/Web.UiTests`): Use Playwright for .NET to test only critical flows (public navigation on desktop and mobile).
  - The application must listen on a real Kestrel port; the in-memory `TestServer` cannot be accessed from a browser. Alternatively, point tests to a running instance using `BASE_URL`.
  - Use role, label, text, or `data-testid` locators; do not use Tailwind classes.
  - Do not use fixed sleeps, and run tests with reduced motion.
  - Save screenshots and traces on failure.
  - Perform basic accessibility checks (axe) on important pages.
- Move anything that can be verified at a lower level to that level; keep the UI test suite small.
- For bugs, first write a failing test, then apply the fix. Do not delete or weaken an existing test just to make it pass; if the test is wrong, explain why and correct it deliberately.
- **Before pushing or merging**, run all three levels locally in this order: unit → integration → UI. If one level fails, do not proceed to the next, and do not push the changes.

# Backend Technologies, Tools, and Rules

## 1. Architecture and General Approach

- Build **a single ASP.NET Core application**. Do not add a separate API project, SPA, microservices, queues, or background job infrastructure unless explicitly requested.
- The project has one application. Separate layers through folders and namespaces rather than numerous assemblies.
- **Keep page models thin.** Logic belongs in services injected through DI.
- Manage the shared site shell in a root layout. Repeated structures on category and detail pages must be centrally editable while using that root layout. Extract repeated UI into shared pieces, using nested layouts, partial views, or View Components where appropriate. Preserve page-specific content and differences; choose the simplest suitable structure rather than prescribing file names or requiring a separate layout for every page type.
- Write simple, clear code. Do not use **MediatR/CQRS or AutoMapper** unless requested.
- Prefer the simplest solution. Flag requests that introduce significant complexity in advance.
- **No production code in the root directory.** Everything that is compiled, run, or tested as part of the production application belongs under `src/`: `src/Web`, `src/tests`, `src/deploy`, the solution, `global.json`, `Directory.*.props`, `.config/dotnet-tools.json`, `Dockerfile`, and `docker-compose.yml`. The root contains documentation and tool settings (`AGENTS.md`, `README.md`, `docs/`, `mise.toml`, `.editorconfig`, `.github/`) and agent tooling that is not part of the application (`tools/`, for example `tools/visual-check/`). Standalone design examples live in `docs/design/prototypes/`. Production code is implemented under `src/` using the selected prototype as a design reference. Run `dotnet` and `docker` commands from `src/`.

## 2. Technology Stack

| Area | Technology |
|---|---|
| Runtime | .NET (latest LTS), version pinned in `mise.toml` |
| Web | ASP.NET Core **Razor Pages**, server-side rendering |
| Localization | ASP.NET Core request localization with Canadian English UI copy in Razor |
| Validation (if forms are added) | DataAnnotations with English validation messages. FluentValidation only if it significantly reduces code |
| Security headers | NetEscapades.AspNetCore.SecurityHeaders |
| Images and media | Added to the repository as static files (`wwwroot`), served by the application itself |
| Container | Docker (multi-stage), image stored in GitHub Container Registry (GHCR) |
| Hosting | Azure Container Apps |
| Infrastructure | Configured by hand in the Azure portal; no infrastructure-as-code tool ([decision 0003](docs/decisions/0003-no-infrastructure-as-code.md)) |
| Optional | htmx, only if a specific page requires a partial update and the reason is stated in advance |

## 3. Coding Rules

- Use **`async`/`await`** throughout. Pass `CancellationToken` wherever possible.
- **Nullable reference types are enabled.** Treat build warnings as errors (`TreatWarningsAsErrors`).
- Read settings through strongly typed `IOptions<T>`. Secrets come from environment variables and must never be written into code.
- Code comments are in English and explain *why*, rather than *what* the code does.

## 4. Dependencies and Licensing

- Before adding a new NuGet or JavaScript package managed by pnpm, explain why it is needed and whether the framework already provides that functionality.
- For software dependencies such as frameworks, libraries, assemblies, and DLLs, look for free open-source options first. Free closed-source software may be used if no suitable open-source alternative exists; record the reason. Paid software may be used when it is needed and no suitable free version or alternative is available; record the reason. This preference for free software does not prohibit paying for cloud services, domains, hosting, email, or other necessary operational services.
- When selecting or updating a dependency, use **the latest stable version** (no previews or betas). Runtimes (.NET, Node) stay on the latest LTS line and are pinned in `mise.toml`. Dockerfile base images use the same versions.
- Do not choose unmaintained libraries. Check release activity before selecting one.
- NuGet package versions belong only in `src/Directory.Packages.props`; do not put versions on `PackageReference`. Use lock files and update versions manually (do not create automatic version-update PRs through Dependabot). An update changes the props file and all affected lock files in the same change.

## 5. Time and Dates

Even though the site is static, these rules apply wherever dates are displayed (for example, publication dates, the year in the footer, or sitemap `lastmod`):

- **Never depend on** the server's time zone, culture, or clock settings. Code must behave identically on every host.
- Store and calculate exclusively in **UTC**. Use `DateTimeOffset` in C#.
- Obtain the current time only through the injected `TimeProvider.GetUtcNow()`. **`DateTime.Now`, `DateTime.Today`, and `TimeZoneInfo.Local` are prohibited.**
- Convert to the user's time zone only for display. The server renders a `<time datetime="...Z">` element with a UTC fallback; a small client-side script formats it using `Intl.DateTimeFormat` according to the browser's time zone and the page culture.
- Use IANA time zone identifiers everywhere.
- If a form accepting a visitor's date/time is added, convert the value to UTC using the browser's IANA time zone. If the time zone is missing or invalid, the server must not guess; it rejects the form with a validation error.

## 6. Localization (Single Language, Ready for Multiple Languages)

- Configure Canadian English (`en-CA`) as the sole launch culture. Before adding another language, introduce a database and an admin panel for translated content, and use .resx resources for UI strings.
- **The public URL prefix for Canadian English is `/en-ca/`** (`/en-ca/...`). Redirect only the bare `/`. Never redirect a culture-prefixed URL based on headers.
- Initial culture selection order: explicit choice (cookie) > the browser's `Accept-Language` header > `en-CA`.
- Hide the language selector while there is only one language. Design its infrastructure (an endpoint that writes the cookie, returning to the same page) to work when a second language is added.
- Generate `hreflang` alternatives (and `x-default`) and `sitemap.xml` from all available language versions. There is one language today, but the mechanism must be written for multiple languages.
- Canadian English copy, navigation labels, and other UI text may be written directly in Razor pages and shared components.
- **Logic code must never use the current culture.** Use `StringComparison.Ordinal`/`OrdinalIgnoreCase` and invariant case conversion for matching slugs, keys, codes, file names, and routes (Turkish `i`/`I` rules break culture-dependent code). Display visible content as entered (UTF-8), without programmatic case conversion.
- URL slugs are ASCII only (`a-z`, `0-9`, `-`).
- Right-to-left languages (for example, Arabic) may be added later. Therefore, set `<html lang dir>` according to the culture and use only logical CSS properties (`ms-`/`me-`/`ps-`/`pe-`/`start-`/`end-`, `text-start`; do not use `ml-`/`mr-`/`left-`/`right-` for layout).
- All cultures use Western digits (0-9) and the Gregorian calendar. Configure this explicitly on both the server and the client.
- Always format dates, numbers, and currency using the current culture; do not hardcode formats. The region affects formatting only, not which content is displayed.
- Do not use machine translation.

## 7. Static Images and Media

- Add images, videos, and other media files **statically to the repository** (under `src/Web/wwwroot`) and serve them through the application.
- Optimize images before adding them: prepare them in WebP format and in several sizes (thumbnail, medium, large).
- Use responsive images (`srcset`/`sizes`) on pages; load below-the-fold images with `loading="lazy"`.
- Serve static files with fingerprinted URLs (`asp-append-version`) and long-lived `Cache-Control`.
- Large video files bloat the repository. Evaluate size and compression settings before adding them.
- **Every content image has `alt` text.** Only decorative images receive `alt=""`.
- The container file system is ephemeral. The application must not write persistent data to disk at runtime.

## 8. Security

- Enable HTTPS and HSTS, and use secure cookies. Apply basic security headers: CSP, X-Content-Type-Options, Referrer-Policy.
- The CSP `script-src` value is `'self'`. The only exceptions are Google Analytics and Microsoft Clarity origins; these are loaded only through the consent mechanism.
- Necessary cookies (culture, theme, consent preference, anti-forgery) do not require consent. Google Analytics and Microsoft Clarity run only after the visitor accepts the cookie banner (Consent Mode v2 and the Clarity consent API).
- If a POST form (for example, a contact form) is added later, enable anti-forgery protection and require server-side validation.
- Do not commit secrets. Use user-secrets locally and Container Apps secrets in Azure.

## 9. Out of Scope

**Not included for now** (if a need arises, write a decision record first):

- Admin panel, user login, Identity
- Database and EF Core
- Blob Storage and file uploads
- Other contact forms, and email sending beyond the "Book a free measure" form ([decision 0004](docs/decisions/0004-measure-request-form.md))
- Languages other than English (even if the infrastructure is ready)
- Running tests in CI; Jira, Confluence, and SonarQube

**Not included unless explicitly requested:**

- Separate REST/GraphQL API or JWT
- React, Next.js, or any SPA
- Microservices, queues, background job infrastructure
- Multi-tenancy
- Visitor accounts and user-specific settings
- IP-based geolocation
- Online booking and payments

# Frontend Technologies, Tools, and Rules


## 1. Core Approach

- **Mobile-first, simple site:** Design and develop for phones first. The site must be very comfortable to use on mobile and work fully on tablets and desktops. When there is a real trade-off, mobile wins.
- Keep pages simple: few elements, clear hierarchy, fast loading.
- **Content is rendered on the server.** Page content, navigation links, and (later) language selector links arrive from the server as HTML; search engines and link preview bots must be able to see them. Do not generate indexable content or links solely through JS.
- **JavaScript is allowed everywhere else:** dynamic behavior, galleries, animations, theme switching, etc.
- Reference sites may inform visual design, product terminology, menu structure, and FAQ topics. Write original FAQ questions and answers and use original code and imagery.

## 2. Technology Stack

Read the information for this section from docs/design/DESIGN_BRIEF.md.

## 3. Library Distribution and CDN Prohibition

- Frontend libraries are **installed through pnpm, copied into `wwwroot/lib` during the build**, and served from our own origin.
- **Do not use third-party script, style, or font CDNs.** Browsers no longer share caches across sites, so a CDN offers no caching advantage and only adds another connection.
- The CSP `script-src` value is `'self'`. The only exceptions are Google Analytics and Microsoft Clarity origins; these are loaded only through the consent mechanism.
- Before adding a new JavaScript package through pnpm, explain why it is needed and whether native CSS/JS already provides that functionality. Use the latest stable version, do not choose unmaintained packages, and pin versions with a lock file.
- `dotnet build` also runs the pnpm frontend build. During development, use `pnpm --dir Web run watch:css`.

## 4. Design Tokens and Styles

- Store color, font, and spacing tokens as CSS variables in the Tailwind v4 `@theme` block in `Styles/tokens.css`. The public site (`site.css`) uses them.
- Separate style files by responsibility (for example, `tokens.css`, `fonts.css`, `base.css`, `components.css`, `content.css`, `site.css`).
- **Do not embed one-off colors or sizes in markup.** Every value comes from a token.

## 5. Light and Dark Themes

- The public site supports **light and dark themes from the outset**. A component is not complete until it works in both themes.
- The default is the visitor's system setting (`prefers-color-scheme`). A switch in the header offers Light / Dark / System options.
- Store the choice in a first-party cookie (a necessary cookie that does not require consent). The server renders `<html data-theme="...">` on every page, preserving the theme across pages and preventing even a momentary flash of the wrong theme. If there is no cookie, let CSS follow the system setting.
- **All colors come from theme-specific tokens.** Check images, the logo, and illustrations in both themes.

## 6. Localization and RTL Readiness (Single Language, Ready for Multiple Languages)

- Set `<html lang dir>` according to the culture. Even though its value today is `lang="en-CA" dir="ltr"`, do not hardcode it.
- **Use only logical CSS properties:** In Tailwind, use `ms-`/`me-`/`ps-`/`pe-`/`start-`/`end-` and `text-start`. Never use `ml-`/`mr-`/`left-`/`right-` for layout.
- Write directional icons, carousels, and animations to operate from the "start side" so they mirror automatically in RTL.
- Canadian English copy, navigation labels, and other UI text may be written directly in Razor pages and shared components.
- Layouts, buttons, and navigation must not break with translations approximately 30% longer than English.
- Font choices must cover characters in languages that may be added later (at least Latin Extended: French and Turkish characters). When a right-to-left language is added, define a font that matches the Latin font pair in weight and feel, along with increased line height.
- Keep the language selector hidden while there is only one language. When a second language is added, it works with server-rendered links.
- All cultures use Western digits (0-9) and the Gregorian calendar; configure this explicitly on the client as well.

## 7. Date Display

- Write dates using `<time datetime="...Z">` elements and a server-rendered UTC fallback. A small client-side script formats them using `Intl.DateTimeFormat` according to the browser's time zone and the page culture.
- Do not hardcode a date format in text or code.

## 8. Images and Media

- Add images and videos **statically to the repository** (`wwwroot`). Prepare images in WebP format and several widths in advance.
- Use responsive images with `srcset`/`sizes`. Load the first hero image eagerly and with high priority; load everything below the fold with `loading="lazy"`.
- Serve static files with fingerprinted URLs (`asp-append-version`) and long-lived `Cache-Control`.
- **Every content image has meaningful `alt` text**. Only decorative images receive `alt=""`.
- **Photography is the primary visual material:** Use real project photos (finished floors, interiors, material textures) with deliberate cropping. Until real photos arrive, stock or AI images may be used only if they are believable and do not imply a service or material the company does not offer.
- Do not apply filters to images; keep colors natural. Place text over a photo only with a scrim that ensures readability.

## 9. Animation

- Animations run only on the client.
- **A page may have more than one moment of movement** (for example, a hero entrance and a scroll-driven photo), as long as each one serves the design and they do not compete on screen at the same time. Keep the rest restrained. Animation is not mandatory on every page. See [decision 0001](docs/decisions/0001-multiple-motion-moments.md). Use the animation libraries listed in the design brief only when needed for an intended effect; do not install all of them by default.
- Do not make every element fade up on scroll. Keep menu and button state transitions short (150-200 ms, ease-out).
- **Always respect `prefers-reduced-motion`:** Reduce or disable movement while keeping the layout the same. If content plays automatically (slideshow, video), provide a visible pause/play button (WCAG 2.2.2).

## 10. Accessibility (WCAG 2.2 AA)

Accessibility is built into the markup from the start rather than added later:

- Use semantic landmarks (`header`, `nav`, `main`, `footer`).
- Each page has one `h1` and a logical heading sequence.
- Provide a skip link.
- Every form control has a label.
- Focus is always visible, and everything is usable with a keyboard.
- Use ARIA only when native HTML is insufficient.
- Ensure sufficient contrast in both themes.
- Touch targets are at least 44 px.
- **Icons:** Decorative icons receive `aria-hidden="true"`. Icons that convey meaning on their own have an accessible label.

## 11. SEO

- Every static page generates:
  - `<title>` (pattern: `{Page} | {Brand}`)
  - Meta description: 140-160 characters, specific to the page
  - Canonical
  - `hreflang` (including `x-default`)
  - Open Graph
  - JSON-LD (for example, `LocalBusiness`; Calgary address and service area)
- Generate `sitemap.xml` (with `lastmod`) and `robots.txt`.
- English SEO copy may be defined in each Razor page. Generate canonical, hreflang, and sitemap URLs using the primary .ca domain listed in the company card.

## 12. Cookies and Analytics

- Necessary cookies do not require consent: culture, theme, consent preference, anti-forgery.
- Load Google Analytics and Microsoft Clarity **only after the visitor accepts the cookie banner** (Consent Mode v2 and the Clarity consent API).

## 13. "AI Look" Checklist

The site must not look machine-generated. Check every page against the following signs.

**Avoid:**

- Inter, Roboto, Arial, or system fonts as the identity font; gradient-filled heading text
- Purple/blue gradients, glassmorphism, glowing blobs, noise-textured backgrounds
- Identical rows of cards topped with icons repeated across sections (the "three features" grid)
- Every section having the same height, being centered and symmetrical; every element appearing on scroll
- `rounded-2xl` and soft shadows everywhere; emoji instead of icons
- Images with AI artifacts, oversaturation, or clichéd stock imagery
- Generic copy: "Elevate your space", "Seamless", "Transform your home", "Unlock…". Vague claims without names, places, or numbers

**What Makes It Feel Real:**

- Real project photos as the primary material (before/after, material details)
- Concrete statements: Calgary neighborhood names, square meters, durations, material types, the company's own voice
- A single distinctive font pair and a signature element
- Restraint: purposeful movement that does not compete on screen, varied section rhythm, some asymmetry
- Review rounds using real screenshots and feedback from the owner

## 14. Visual Verification (Local)

- After every UI change, verify the result visually using the browser tool listed for the active agent.
- Take screenshots at widths of **390, 768, and 1440 px**, in **light and dark themes**. Since there is only one language today, check only LTR; RTL screenshots become mandatory when the first RTL language is added.
- Cycle: take a screenshot, critique, fix, repeat.
- UI tests (Playwright for .NET) run locally: use role/label/text or `data-testid` locators, not Tailwind classes. Run tests with reduced motion and perform axe checks on important pages.

## 15. Out of Scope

- **Not included for now:** Admin panel and its styles (`admin.css`), TinyMCE and a rich text editor, file upload interface, contact forms other than "Book a free measure" ([decision 0004](docs/decisions/0004-measure-request-form.md)), visible language selector
- **Not included unless explicitly requested:** React, Next.js, or any SPA; indexable content generated through JS

# Tools and Technologies for AI Agents

- The active agent must consult the table below to decide which tools to use and for what purposes, based on the entries applicable to that agent.
- If a relevant tool is not installed, the active agent may install it itself.
- If a listed tool becomes outdated, the active agent must inform the user/developer and propose alternative solutions.
- If the active agent needs a tool that is not listed in the table, it must inform the user/developer and ensure that the tool is added to the table.
- If a tool listed for another AI agent is also available to the active agent but has no entry for that agent, the active agent must inform the user/developer so that an entry can be added for it as well.

- For interactive browser work, Claude and Codex use Playwright CLI. Antigravity uses its browser agent for reference inspection, prototype review, and visual verification.
- The automated UI test suite continues to use Playwright for .NET and runs locally.
- Playwright CLI installation and usage instructions are in [docs/tools/visual-check.md](docs/tools/visual-check.md). The tooling lives in `tools/visual-check/`, separate from the production frontend and the prototype tooling.
- The technology type may also be `CLI` for command-line tools or `Command` for commands.

| Technology Description and Purpose | AI Agent | Technology Type | Technology Name |
|---|---|---|---|
| Inspects websites and verifies UI changes using the browser agent available in the current Antigravity environment. [Browser guide](https://antigravity.google/docs/browser/) | Antigravity | Agent | Browser (`/browser`) |
| Used for website design. | Codex | Skill | frontend-skill |
| Used for browser automation, reference-site inspection, prototype review, and visual verification through the CLI. | Claude | CLI | Playwright |
| Used for browser automation, reference-site inspection, prototype review, and visual verification through the CLI. | Codex | CLI | Playwright |
| Guides Claude on the visual approach to follow when creating frontend designs and code. | Claude | Skill | frontend-design |
| A command-invoked skill provided by Claude Code for creating designs. Used to turn ideas into visual drafts and design alternatives, and to create prototypes. Invoked as a command and comes preinstalled. Only the user/developer can run it; the agent cannot invoke it and asks the user/developer to run it when needed. | Claude | Command | design |
| First install the Microsoft marketplace `dotnet/skills`. It includes many skills and other required tools. | Claude | Plugin | dotnet, dotnet-aspnetcore, dotnet-test, dotnet-msbuild |
| First install the Microsoft marketplace `dotnet/skills`. It includes many skills and other required tools. | Codex | Plugin | dotnet, dotnet-aspnetcore, dotnet-test, dotnet-msbuild |
| Helps find documentation for Tailwind, JavaScript, and other libraries. | Claude | MCP | Context7 |
| Reviews pull request changes in particular and reports potential bugs and risks. | Claude | Plugin | Code Review |
| Helps find current documentation for Tailwind, JavaScript, and other libraries. The Codex plugin bundles a documentation-lookup skill with a connection to the hosted Context7 MCP server. See the [official Codex guide](https://context7.com/docs/clients/codex). | Codex | Plugin | Context7 |
| Built-in command that reviews uncommitted changes or compares changes against a base branch and reports prioritized potential bugs and risks without modifying the working tree. See the [official code review guide](https://learn.chatgpt.com/docs/code-review). | Codex | Command | `/review` |

# Change History

- 2026-12-10: Allowed the "Book a free measure" request form and its email sending ([decision 0004](docs/decisions/0004-measure-request-form.md)). Other contact forms and file uploads stay out of scope.
- 2026-12-09: Clarified shared Razor UI structure: a root layout, centrally editable category and detail structures, and reusable UI pieces without mandatory file names or a layout per page type.
- 2026-12-09: Corrected the Canadian English URL prefix to `/en-ca/` (BCP 47 order: language, then region). The earlier `/ca-en/` was a typo by the owner; `ca` alone is the language code for Catalan.
- 2026-12-09: Added `tools/visual-check/` (Playwright CLI and screenshot scripts) for local visual verification, documented in `docs/tools/visual-check.md`, and allowed agent tooling under `tools/` in the root.
- 2026-12-09: Dropped OpenTofu and `src/infra`; Azure resources are configured by hand ([decision 0003](docs/decisions/0003-no-infrastructure-as-code.md)). Deployment scripts live in `src/deploy`.
