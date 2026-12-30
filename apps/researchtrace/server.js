import { createServer } from "node:http";
import { readFile } from "node:fs/promises";

const assets = new Map([
  ["/", ["index.html", "text/html"]],
  ["/index.html", ["index.html", "text/html"]],
  ["/styles.css", ["styles.css", "text/css"]],
  ["/manifest.webmanifest", ["manifest.webmanifest", "application/manifest+json"]],
  ["/sw.js", ["sw.js", "text/javascript"]],
  ["/trace-example.json", ["trace-example.json", "application/json"]],
  ["/fki-projects.json", ["fki-projects.json", "application/json"]],
  ["/icons/ums-logo.png", ["icons/ums-logo.png", "image/png"]],
  ...["app", "storage", "trace", "resources"].map(name => [`/src/${name}.js`, [`src/${name}.js`, "text/javascript"]]),
  ...["192", "512", "maskable"].map(name => [`/icons/icon-${name}.png`, [`icons/icon-${name}.png`, "image/png"]]),
]);

const port = Number(process.env.RESEARCHTRACE_PORT ?? 4173);
const server = createServer(async (req, res) => {
  const path = req.url.split("?", 1)[0];
  const asset = assets.get(path);
  if (!["GET", "HEAD"].includes(req.method)) {
    res.writeHead(405, { Allow: "GET, HEAD" }).end();
    return;
  }
  if (!asset) {
    res.writeHead(404).end("Not found");
    return;
  }
  try {
    const [file, type] = asset;
    const bytes = await readFile(new URL(file, import.meta.url));
    res.writeHead(200, {
      "Content-Type": type,
      "Cache-Control": "no-cache",
      "X-Content-Type-Options": "nosniff",
    });
    res.end(req.method === "HEAD" ? undefined : bytes);
  } catch {
    res.writeHead(500).end("Could not read app file");
  }
});

server.listen(port, "127.0.0.1", () => {
  console.log(`ResearchTrace running at http://127.0.0.1:${server.address().port}`);
});
