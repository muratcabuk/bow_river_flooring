// Assembles static prototype pages from prototypeN/src into prototypeN/*.html.
// Why: header, footer and icons repeat across pages; partials keep the six pages consistent
// and let another agent change one place instead of six. Output is plain HTML with no runtime.
//
// Template syntax (inside prototypeN/src/*.html):
//   <!-- @include _header.html current=flooring -->  inserts src/_header.html
//   {{icon:phone}}                                   inlines a Lucide icon (aria-hidden, class="icon")
//   {{brand:facebook}}                               inlines a Simple Icons brand mark (aria-hidden, class="icon icon-brand")
//   {{current:flooring}}                             becomes aria-current="page" when it matches `current`
import { readFileSync, writeFileSync, readdirSync, existsSync } from "node:fs";
import { join, dirname } from "node:path";
import { fileURLToPath } from "node:url";

const root = join(dirname(fileURLToPath(import.meta.url)), "..");
const iconDir = join(root, "node_modules", "lucide-static", "icons");
const brandDir = join(root, "node_modules", "simple-icons", "icons");
const iconCache = new Map();

// Lucide dropped brand marks, so social icons come from Simple Icons (CC0). They are filled
// shapes, not strokes; the link around them carries the accessible name.
function brand(name) {
  const key = `brand:${name}`;
  if (!iconCache.has(key)) {
    const raw = readFileSync(join(brandDir, `${name}.svg`), "utf8");
    const svg = raw
      .replace(/<title>[\s\S]*?<\/title>/, "")
      .replace(/ role="img"/, "")
      .replace(/ xmlns="http:\/\/www.w3.org\/2000\/svg"/, "")
      .replace("<svg ", '<svg aria-hidden="true" focusable="false" class="icon icon-brand" fill="currentColor" ')
      .trim();
    iconCache.set(key, svg);
  }
  return iconCache.get(key);
}

function icon(name) {
  if (!iconCache.has(name)) {
    const raw = readFileSync(join(iconDir, `${name}.svg`), "utf8");
    const svg = raw
      .replace(/<!--[\s\S]*?-->/g, "")
      .replace(/\s+/g, " ")
      .replace(/ class="[^"]*"/, "")
      .replace(/ width="24" height="24"/, "")
      .replace(/ xmlns="http:\/\/www.w3.org\/2000\/svg"/, "")
      .replace(/> </g, "><")
      .replace("<svg ", '<svg aria-hidden="true" focusable="false" class="icon" ')
      .trim();
    iconCache.set(name, svg);
  }
  return iconCache.get(name);
}

function render(srcDir, file, vars = {}) {
  let html = readFileSync(join(srcDir, file), "utf8");
  html = html.replace(/<!-- @include (\S+)((?: \w+=\S+)*) -->/g, (_, inc, args) => {
    const incVars = { ...vars };
    for (const pair of args.trim().split(/\s+/).filter(Boolean)) {
      const [k, v] = pair.split("=");
      incVars[k] = v;
    }
    return render(srcDir, inc, incVars);
  });
  html = html.replace(/\{\{icon:([a-z0-9-]+)\}\}/g, (_, n) => icon(n));
  html = html.replace(/\{\{brand:([a-z0-9-]+)\}\}/g, (_, n) => brand(n));
  html = html.replace(/\{\{current:([a-z0-9-]+)\}\}/g, (_, n) => (vars.current === n ? 'aria-current="page"' : ""));
  return html;
}

for (const proto of ["prototype1", "prototype2", "prototype3"]) {
  const srcDir = join(root, proto, "src");
  if (!existsSync(srcDir)) continue;
  for (const file of readdirSync(srcDir)) {
    if (!file.endsWith(".html") || file.startsWith("_")) continue;
    const out = render(srcDir, file).replace(/[ \t]+\n/g, "\n");
    writeFileSync(join(root, proto, file), out);
    console.log(`built ${proto}/${file}`);
  }
}
