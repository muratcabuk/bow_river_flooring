// Copies the frontend files installed by pnpm into wwwroot/lib so they are served from our own origin
// (no CDNs, AGENTS.md). Only the icons listed in icons.json are copied; the server inlines them.
import { copyFileSync, mkdirSync, readFileSync, rmSync, existsSync } from "node:fs";
import { join, dirname } from "node:path";
import { fileURLToPath } from "node:url";

const root = join(dirname(fileURLToPath(import.meta.url)), "..");
const modules = join(root, "node_modules");
const lib = join(root, "wwwroot", "lib");

function copy(from, to) {
  if (!existsSync(from)) throw new Error(`Missing frontend file: ${from}`);
  mkdirSync(dirname(to), { recursive: true });
  copyFileSync(from, to);
}

rmSync(lib, { recursive: true, force: true });

// Fonts: Latin and Latin Extended subsets, so French and Turkish characters are covered.
for (const family of ["outfit", "figtree"]) {
  const pkg = join(modules, "@fontsource-variable", family);
  for (const subset of ["latin", "latin-ext"]) {
    const file = `${family}-${subset}-wght-normal.woff2`;
    copy(join(pkg, "files", file), join(lib, "fonts", file));
  }
  copy(join(pkg, "LICENSE"), join(lib, "fonts", `${family}-LICENSE.txt`));
}

const icons = JSON.parse(readFileSync(join(root, "scripts", "icons.json"), "utf8"));
for (const name of icons.lucide) {
  copy(join(modules, "lucide-static", "icons", `${name}.svg`), join(lib, "icons", "lucide", `${name}.svg`));
}
copy(join(modules, "lucide-static", "LICENSE"), join(lib, "icons", "lucide", "LICENSE.txt"));
for (const name of icons.brands) {
  copy(join(modules, "simple-icons", "icons", `${name}.svg`), join(lib, "icons", "brands", `${name}.svg`));
}
copy(join(modules, "simple-icons", "LICENSE.md"), join(lib, "icons", "brands", "LICENSE.md"));

console.log(`copied fonts and ${icons.lucide.length + icons.brands.length} icons into wwwroot/lib`);
