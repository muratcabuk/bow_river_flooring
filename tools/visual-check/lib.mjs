// Shared helpers for the visual-check scripts.
export const baseUrl = (process.env.BASE_URL || "http://localhost:5180").replace(/\/$/, "");

/**
 * The pages to check: every <loc> in the running site's sitemap.xml, rewritten to BASE_URL, plus a
 * 404 page. Reading the sitemap means a new page is checked without editing this tool.
 */
export async function sitePages() {
  if (process.env.PAGES) {
    return process.env.PAGES.split(",").map(path => ({ name: nameFor(path), path }));
  }
  const response = await fetch(`${baseUrl}/sitemap.xml`);
  if (!response.ok) throw new Error(`Could not read ${baseUrl}/sitemap.xml (${response.status}). Is the site running?`);
  const xml = await response.text();
  const paths = [...xml.matchAll(/<loc>([^<]+)<\/loc>/g)].map(m => new URL(m[1]).pathname);
  const culturePrefix = paths[0]?.split("/")[1] ?? "en-ca";
  paths.push(`/${culturePrefix}/visual-check-not-found`);
  return paths.map(path => ({ name: nameFor(path), path }));
}

function nameFor(path) {
  const parts = path.split("/").filter(Boolean);
  return parts.length <= 1 ? "home" : parts.slice(1).join("-");
}
