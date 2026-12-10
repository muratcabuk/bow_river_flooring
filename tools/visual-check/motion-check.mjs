// Checks the motion that reduced-motion screenshots cannot show: the home hero reveal, slideshow
// autoplay, the Pause button and the listing-page entrance. Exits non-zero on failure.
import { chromium } from "playwright";
import { baseUrl } from "./lib.mjs";

const browser = await chromium.launch();
const page = await (await browser.newContext({ viewport: { width: 1440, height: 900 } })).newPage();
const errors = [];
page.on("pageerror", e => errors.push(e.message));
page.on("console", m => { if (m.type() === "error") errors.push(m.text()); });

const activeSlide = () => page.evaluate(() =>
  [...document.querySelectorAll("[data-slide]")].findIndex(s => s.classList.contains("is-active")));
const interval = async () => Number(await page.getAttribute("[data-slider]", "data-interval")) || 7000;

const home = (await (await fetch(`${baseUrl}/`, { redirect: "manual" })).headers.get("location")) || "/";
await page.goto(new URL(home, baseUrl).href);
await page.mouse.move(5, 895); // keep the pointer off the slideshow, which pauses on hover
await page.waitForTimeout(1500);

const results = {};
results.heroRevealed = await page.evaluate(() => document.querySelector(".reveal-hero")?.classList.contains("is-in") === true);
const first = await activeSlide();
await page.waitForTimeout((await interval()) + 600);
results.autoplayAdvanced = (await activeSlide()) !== first;

await page.getByRole("button", { name: "Pause slideshow" }).click();
await page.mouse.move(5, 895);
const pausedAt = await activeSlide();
await page.waitForTimeout((await interval()) + 600);
results.pauseStopsAutoplay = (await activeSlide()) === pausedAt;

const listing = await page.getAttribute("nav[aria-label=Main] a", "href");
await page.goto(new URL(listing, baseUrl).href);
await page.waitForTimeout(1500);
results.listingTilesVisible = await page.evaluate(() =>
  [...document.querySelectorAll(".mat-row li")].every(li => getComputedStyle(li).opacity === "1"));
results.noConsoleErrors = errors.length === 0;

await browser.close();
console.log(results);
if (errors.length) console.log(errors.join("\n"));
if (Object.values(results).some(v => !v)) process.exitCode = 1;
