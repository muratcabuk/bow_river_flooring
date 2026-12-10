// Full-page screenshots of every page at 390, 768 and 1440 px in the light and dark themes, with
// reduced motion (AGENTS.md, Frontend §14). Also reports horizontal overflow, console errors (CSP
// violations included) and images that did not load. Output: output/<page>-<width>-<theme>.jpg
//
// Environment: BASE_URL (default http://localhost:5180), PAGES (comma-separated paths),
// WIDTHS (default 390,768,1440), THEMES (default light,dark).
import { mkdirSync, rmSync } from "node:fs";
import { join, dirname } from "node:path";
import { fileURLToPath } from "node:url";
import { chromium } from "playwright";
import { baseUrl, sitePages } from "./lib.mjs";

const out = join(dirname(fileURLToPath(import.meta.url)), "output");
const widths = (process.env.WIDTHS || "390,768,1440").split(",").map(Number);
const themes = (process.env.THEMES || "light,dark").split(",");

rmSync(out, { recursive: true, force: true });
mkdirSync(out, { recursive: true });

const pages = await sitePages();
const browser = await chromium.launch();
const issues = [];

for (const theme of themes) {
  for (const width of widths) {
    const context = await browser.newContext({ viewport: { width, height: 900 }, reducedMotion: "reduce" });
    // The site reads the theme cookie on the server, exactly as after a visitor's choice.
    await context.addCookies([{ name: "theme", value: theme, url: baseUrl }]);
    const page = await context.newPage();
    let current = "";
    page.on("console", m => {
      if (m.type() !== "error") return;
      // The 404 check page reports its own document's 404 status; that one is expected.
      if (current.endsWith("not-found") && m.location().url === page.url()) return;
      issues.push(`${current} ${width} ${theme} console: ${m.text()}`);
    });
    page.on("pageerror", e => issues.push(`${current} ${width} ${theme} page error: ${e.message}`));

    for (const { name, path } of pages) {
      current = name;
      await page.goto(baseUrl + path, { waitUntil: "networkidle" });

      // Scroll through the page so lazy images load, then wait until every image is decoded.
      // Each wait is capped: a lazy image that is never shown (for example hidden at this width)
      // never decodes, and an uncapped wait hung the whole run. Such an image is reported below.
      await page.evaluate(async () => {
        for (let y = 0; y < document.body.scrollHeight; y += 600) {
          window.scrollTo(0, y);
          await new Promise(r => setTimeout(r, 60));
        }
        window.scrollTo(0, 0);
        const capped = img => Promise.race([img.decode().catch(() => {}), new Promise(r => setTimeout(r, 5000))]);
        await Promise.all([...document.images].map(capped));
      });

      const overflow = await page.evaluate(() => document.documentElement.scrollWidth - window.innerWidth);
      if (overflow > 0) issues.push(`${name} ${width} ${theme} horizontal overflow: ${overflow}px`);
      const broken = await page.evaluate(() => [...document.images].filter(i => !i.naturalWidth).map(i => i.currentSrc || i.src));
      if (broken.length) issues.push(`${name} ${width} ${theme} images not loaded: ${broken.join(" ")}`);

      await page.screenshot({ path: join(out, `${name}-${width}-${theme}.jpg`), fullPage: true, quality: 70 });
    }
    await context.close();
  }
}

await browser.close();
console.log(`${pages.length * widths.length * themes.length} screenshots in ${out}`);
if (issues.length) {
  console.log(issues.join("\n"));
  process.exitCode = 1;
} else {
  console.log("no issues");
}
