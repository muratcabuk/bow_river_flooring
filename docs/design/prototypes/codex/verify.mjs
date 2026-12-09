import assert from 'node:assert/strict';
import { createReadStream } from 'node:fs';
import { createServer } from 'node:http';
import { extname, resolve, sep } from 'node:path';
import { fileURLToPath } from 'node:url';
import { chromium } from 'playwright';
import axe from 'axe-core';

const root = fileURLToPath(new URL('.', import.meta.url));
const mime = { '.html': 'text/html', '.css': 'text/css', '.js': 'text/javascript', '.webp': 'image/webp', '.svg': 'image/svg+xml', '.woff2': 'font/woff2' };
const server = createServer((req, res) => {
  const path = resolve(root, '.' + new URL(req.url, 'http://localhost').pathname);
  if (!path.startsWith(resolve(root) + sep)) return res.writeHead(403).end();
  const stream = createReadStream(path);
  stream.on('error', () => res.writeHead(404).end());
  stream.on('open', () => stream.pipe(res.writeHead(200, { 'Content-Type': mime[extname(path)] || 'application/octet-stream' })));
});
await new Promise(done => server.listen(0, '127.0.0.1', done));
let browser;
try {
  browser = await chromium.launch({ executablePath: process.env.CHROMIUM_PATH });
  const origin = 'http://127.0.0.1:' + server.address().port;
  for (const design of ['prototype1', 'prototype2']) {
    for (const width of [390, 768, 1440]) {
      for (const theme of ['light', 'dark']) {
        const page = await browser.newPage({ viewport: { width, height: width === 390 ? 844 : 900 }, colorScheme: theme, reducedMotion: 'reduce' });
        const errors = [];
        page.on('pageerror', error => errors.push(error.message));
        page.on('response', response => { if (response.status() >= 400) errors.push(response.url()); });
        for (const name of ['index', 'listing', 'detail']) {
          await page.goto(origin + '/' + design + '/' + name + '.html');
          await page.evaluate(async () => {
            for (const img of document.images) img.loading = 'eager';
            await Promise.all([...document.images].map(img => img.decode()));
            await document.fonts.ready;
          });
          assert.equal(await page.locator('h1').count(), 1);
          assert(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth));
          await page.addScriptTag({ content: axe.source });
          const issues = await page.evaluate(async () => (await window.axe.run()).violations.map(v => [v.id, v.nodes.map(n => n.target)]));
          assert.deepEqual(issues, [], design + '/' + name + ' ' + theme + ' ' + JSON.stringify(issues));
          await page.screenshot({ path: root + design + '/screenshots/' + name + '-' + width + '-' + theme + '.jpg', type: 'jpeg', quality: 78, fullPage: true });
        }
        await page.goto(origin + '/' + design + '/index.html');
        await page.keyboard.press('Tab');
        assert.equal(await page.locator(':focus').innerText(), 'Skip to content');
        if (width === 390) {
          const menu = page.getByRole('button', { name: 'Menu' });
          await menu.click();
          await page.keyboard.press('Escape');
          assert.equal(await menu.getAttribute('aria-expanded'), 'false');
          await menu.press('Enter');
        }
        await page.getByRole('navigation', { name: 'Main navigation' }).getByText('Flooring').click();
        await page.getByRole('link', { name: 'Explore hardwood' }).click();
        assert.equal(await page.locator('h1').innerText().then(s => s.toLowerCase()), 'hardwood');
        const override = theme === 'dark' ? 'light' : 'dark';
        await page.getByLabel('Colour theme').selectOption(override);
        await page.reload();
        assert.equal(await page.locator('html').getAttribute('data-theme'), override);
        assert.deepEqual(errors, []);
        await page.close();
        console.log(design, width, theme, 'passed');
      }
    }
  }
} finally {
  await browser?.close();
  server.close();
}
