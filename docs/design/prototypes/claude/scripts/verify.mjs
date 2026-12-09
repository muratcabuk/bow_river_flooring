// Verifies Claude's prototypes in Chromium and writes screenshots.
// Usage (from docs/design/prototypes/claude): mise exec -- node scripts/verify.mjs [prototype1|prototype2|prototype3] [--no-shots]
// Serves the folder over local HTTP so the theme cookie behaves as it would in production.
import { createServer } from "node:http";
import { readFile, mkdir } from "node:fs/promises";
import { join, extname, dirname, normalize } from "node:path";
import { fileURLToPath } from "node:url";
import { chromium } from "playwright";

const root = join(dirname(fileURLToPath(import.meta.url)), "..");
const axeSource = await readFile(join(root, "node_modules", "axe-core", "axe.min.js"), "utf8");
const args = process.argv.slice(2);
const only = args.filter((a) => a.startsWith("prototype"));
const prototypes = only.length ? only : ["prototype1", "prototype2", "prototype3"];
const takeShots = !args.includes("--no-shots");

const types = { ".html": "text/html; charset=utf-8", ".css": "text/css", ".js": "text/javascript", ".svg": "image/svg+xml", ".webp": "image/webp", ".woff2": "font/woff2" };
const server = createServer(async (req, res) => {
  const path = normalize(decodeURIComponent(new URL(req.url, "http://x").pathname)).replace(/^([/\\])+/, "");
  try {
    const body = await readFile(join(root, path));
    res.writeHead(200, { "content-type": types[extname(path)] ?? "application/octet-stream" });
    res.end(body);
  } catch {
    res.writeHead(404); res.end("not found");
  }
});
await new Promise((r) => server.listen(0, "127.0.0.1", r));
const base = `http://127.0.0.1:${server.address().port}`;

const browser = await chromium.launch();
// Per prototype: its pages, and the listing/detail pair used for the navigation check.
const site = {
  prototype1: { pages: ["index", "listing", "detail"], listing: "listing", detail: "detail" },
  prototype2: { pages: ["index", "listing", "detail"], listing: "listing", detail: "detail" },
  prototype3: { pages: ["index", "flooring", "carpet", "interior", "wall-panelling", "about"], listing: "flooring", detail: "carpet" },
};
const widths = [390, 768, 1440];
const themes = ["light", "dark"];
const failures = [];
const fail = (msg) => { failures.push(msg); console.log(`  FAIL ${msg}`); };

for (const proto of prototypes) {
  console.log(`\n${proto}`);
  const { pages, listing, detail } = site[proto];
  const shotDir = join(root, proto, "screenshots");
  await mkdir(shotDir, { recursive: true });

  for (const theme of themes) {
    for (const width of widths) {
      const ctx = await browser.newContext({ viewport: { width, height: 900 }, reducedMotion: "reduce", colorScheme: theme });
      await ctx.addCookies([{ name: "theme", value: theme, url: base }]);
      const page = await ctx.newPage();
      const errors = [];
      page.on("pageerror", (e) => errors.push(e.message));
      page.on("console", (m) => m.type() === "error" && errors.push(m.text()));
      for (const name of pages) {
        const id = `${proto}/${name} ${width}px ${theme}`;
        await page.goto(`${base}/${proto}/${name}.html`, { waitUntil: "networkidle" });
        // Bring lazy images in, then return to the top for the screenshot.
        // Lazy images only load near the viewport, so walk the page once before measuring.
        await page.evaluate(async () => {
          for (let y = 0; y < document.documentElement.scrollHeight; y += window.innerHeight / 2) {
            window.scrollTo(0, y);
            await new Promise((r) => requestAnimationFrame(() => requestAnimationFrame(r)));
          }
          window.scrollTo(0, 0);
          await document.fonts.ready;
        });
        await page.waitForFunction(() => [...document.images].every((i) => i.complete), null, { timeout: 15000 });
        await page.evaluate(() => Promise.all([...document.images].map((i) => i.decode().catch(() => null))));
        const report = await page.evaluate(() => ({
          theme: document.documentElement.getAttribute("data-theme"),
          overflow: document.documentElement.scrollWidth - document.documentElement.clientWidth,
          h1: document.querySelectorAll("h1").length,
          broken: [...document.images].filter((i) => !i.naturalWidth).map((i) => i.getAttribute("src")),
          noAlt: [...document.images].filter((i) => !i.hasAttribute("alt")).map((i) => i.getAttribute("src")),
          lang: document.documentElement.lang, dir: document.documentElement.dir,
        }));
        if (report.theme !== theme) fail(`${id}: data-theme is ${report.theme}`);
        if (report.overflow > 0) fail(`${id}: horizontal overflow ${report.overflow}px`);
        if (report.h1 !== 1) fail(`${id}: ${report.h1} h1 elements`);
        if (report.broken.length) fail(`${id}: broken images ${report.broken.join(", ")}`);
        if (report.noAlt.length) fail(`${id}: images without alt ${report.noAlt.join(", ")}`);
        if (report.lang !== "en-CA" || report.dir !== "ltr") fail(`${id}: lang/dir ${report.lang}/${report.dir}`);
        if (width === 390 || width === 1440) {
          await page.addScriptTag({ content: axeSource });
          const axe = await page.evaluate(async () => {
            const r = await window.axe.run(document, { runOnly: ["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22aa", "best-practice"] });
            return r.violations.map((v) => `${v.id} (${v.nodes.length}): ${v.nodes.slice(0, 3).map((n) => n.target.join(" ")).join(" | ")}`);
          });
          axe.forEach((v) => fail(`${id}: axe ${v}`));
        }
        if (takeShots) await page.screenshot({ path: join(shotDir, `${name}-${width}-${theme}.jpg`), fullPage: true, type: "jpeg", quality: 78 });
        console.log(`  ok  ${id}`);
      }
      errors.forEach((e) => fail(`${proto} ${width}px ${theme}: console ${e}`));
      await ctx.close();
    }
  }

  // Keyboard: open the mobile menu, reach a link, close with Escape and get focus back.
  {
    const ctx = await browser.newContext({ viewport: { width: 390, height: 844 }, reducedMotion: "reduce" });
    const page = await ctx.newPage();
    await page.goto(`${base}/${proto}/index.html`);
    const toggle = page.getByRole("button", { name: "Open menu" });
    await toggle.focus();
    await page.keyboard.press("Enter");
    const expanded = await page.locator("[data-menu-toggle]").getAttribute("aria-expanded");
    if (expanded !== "true") fail(`${proto}: menu did not open with Enter`);
    await page.keyboard.press("Tab");
    const focusedInMenu = await page.evaluate(() => !!document.activeElement.closest("#menu-panel"));
    if (!focusedInMenu) fail(`${proto}: Tab after opening menu did not move into the menu`);
    await page.keyboard.press("Escape");
    const closed = await page.evaluate(() => document.getElementById("menu-panel").hidden && document.activeElement.hasAttribute("data-menu-toggle"));
    if (!closed) fail(`${proto}: Escape did not close the menu and restore focus`);

    // Theme persists across pages through the cookie.
    await page.goto(`${base}/${proto}/index.html`);
    await page.getByRole("button", { name: "Open menu" }).click();
    await page.locator('#menu-panel label:has-text("Dark")').click();
    await page.goto(`${base}/${proto}/${listing}.html`);
    const persisted = await page.evaluate(() => document.documentElement.getAttribute("data-theme"));
    if (persisted !== "dark") fail(`${proto}: theme did not persist across pages (${persisted})`);

    // Navigation: home -> listing -> detail through visible links.
    await ctx.clearCookies();
    await page.setViewportSize({ width: 1440, height: 900 });
    await page.goto(`${base}/${proto}/index.html`);
    await page.getByRole("navigation", { name: "Main" }).getByRole("link", { name: "Flooring" }).click();
    if (!page.url().endsWith(`${listing}.html`)) fail(`${proto}: Flooring link did not open listing`);
    await page.locator(`main a[href="${detail}.html"]`).first().click();
    if (!page.url().endsWith(`${detail}.html`)) fail(`${proto}: listing did not link to detail`);
    if (proto === "prototype3") {
      // Owner rules: hamburger menu on tablets (below 1280 px), social icons visible at every width,
      // Interior and About pages reachable from the main menu.
      for (const w of [390, 768, 1024, 1279, 1280, 1440]) {
        await page.setViewportSize({ width: w, height: 900 });
        await page.goto(`${base}/${proto}/index.html`);
        const burger = await page.locator("[data-menu-toggle]").isVisible();
        const desktopNav = await page.getByRole("navigation", { name: "Main", exact: true }).isVisible();
        const fb = await page.getByRole("link", { name: /on Facebook/ }).isVisible();
        const ig = await page.getByRole("link", { name: /on Instagram/ }).isVisible();
        const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
        if (burger !== (w < 1280) || desktopNav !== (w >= 1280)) fail(`${proto} ${w}px: hamburger ${burger}, desktop nav ${desktopNav}`);
        if (!fb || !ig) fail(`${proto} ${w}px: social icons hidden`);
        if (overflow > 0) fail(`${proto} ${w}px: horizontal overflow ${overflow}px`);
      }
      await page.goto(`${base}/${proto}/index.html`);
      await page.getByRole("navigation", { name: "Main", exact: true }).getByRole("link", { name: "Interior" }).click();
      if (!page.url().endsWith("interior.html")) fail(`${proto}: Interior link did not open interior.html`);
      await page.locator('main a[href="wall-panelling.html"]').first().click();
      if (!page.url().endsWith("wall-panelling.html")) fail(`${proto}: interior did not link to wall-panelling`);
      await page.getByRole("navigation", { name: "Main", exact: true }).getByRole("link", { name: "About us" }).click();
      if (!page.url().endsWith("about.html")) fail(`${proto}: About us link did not open about.html`);
      const maps = await page.locator('a[href="https://maps.app.goo.gl/VCXksXM88hS6SGNs5"]').count();
      if (maps < 2) fail(`${proto}: Google Maps links missing on about page (${maps})`);
      for (const text of ["877 314 1924", "info@bowriverflooringyyc.ca"]) {
        if (!(await page.locator("main").getByRole("link", { name: new RegExp(text) }).first().isVisible())) fail(`${proto}: about page is missing ${text}`);
      }

      // Slideshow: reduced motion starts paused; Next/Previous move one photo; Play/Pause toggles.
      await page.setViewportSize({ width: 390, height: 844 });
      await page.goto(`${base}/${proto}/index.html`);
      const active = () => page.evaluate(() => [...document.querySelectorAll("[data-slide]")].findIndex((s) => s.classList.contains("is-active")));
      const slideCount = await page.locator("[data-slide]").count();
      if (slideCount < 6) fail(`${proto}: only ${slideCount} slides`);
      if (!(await page.getByRole("button", { name: "Play slideshow" }).isVisible())) fail(`${proto}: slideshow not paused under reduced motion`);
      await page.getByRole("button", { name: "Next photo" }).click();
      if ((await active()) !== 1) fail(`${proto}: Next did not advance the slideshow`);
      await page.getByRole("button", { name: "Previous photo" }).click();
      await page.getByRole("button", { name: "Previous photo" }).click();
      if ((await active()) !== slideCount - 1) fail(`${proto}: Previous did not wrap to the last photo`);
      const hiddenOthers = await page.evaluate(() => [...document.querySelectorAll("[data-slide]")].filter((s) => !s.classList.contains("is-active")).every((s) => s.getAttribute("aria-hidden") === "true"));
      if (!hiddenOthers) fail(`${proto}: inactive slides are not aria-hidden`);
      // Controls float inside the photo's bottom end corner (owner request, round 3).
      for (const w of [390, 1440]) {
        await page.setViewportSize({ width: w, height: 900 });
        const placed = await page.evaluate(() => {
          const a = document.querySelector("[data-slider]").getBoundingClientRect();
          const b = document.querySelector("[data-slider-controls]").getBoundingClientRect();
          const inside = b.left >= a.left && b.right <= a.right && b.top >= a.top && b.bottom <= a.bottom;
          return inside && b.right > a.left + a.width / 2 && b.bottom > a.top + a.height / 2;
        });
        if (!placed) fail(`${proto} ${w}px: slideshow controls are not in the photo's bottom end corner`);
      }
      // Autoplay advances when motion is allowed.
      const motion = await browser.newContext({ viewport: { width: 1440, height: 900 }, reducedMotion: "no-preference" });
      const mp = await motion.newPage();
      await mp.clock.install();
      await mp.goto(`${base}/${proto}/index.html`);
      await mp.mouse.move(5, 890);
      await mp.clock.runFor(7600);
      const moved = await mp.evaluate(() => [...document.querySelectorAll("[data-slide]")].findIndex((s) => s.classList.contains("is-active")));
      if (moved !== 1) fail(`${proto}: autoplay did not advance (${moved})`);
      await mp.getByRole("button", { name: "Pause slideshow" }).click();
      await mp.mouse.move(5, 890);
      await mp.clock.runFor(15000);
      const still = await mp.evaluate(() => [...document.querySelectorAll("[data-slide]")].findIndex((s) => s.classList.contains("is-active")));
      if (still !== moved) fail(`${proto}: Pause did not stop autoplay`);
      await motion.close();
    }
    console.log(`  ok  ${proto} keyboard menu, theme persistence, navigation`);
    await ctx.close();
  }
}

await browser.close();
server.close();
console.log(failures.length ? `\n${failures.length} problem(s)` : "\nAll checks passed");
process.exitCode = failures.length ? 1 : 0;
