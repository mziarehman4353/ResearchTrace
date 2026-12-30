const prefix = `researchtrace:${self.registration.scope}:`;
const cacheName = `${prefix}7`;
const shell = [
  "./", "./index.html", "./styles.css?v=4", "./manifest.webmanifest", "./trace-example.json", "./fki-projects.json",
  "./src/app.js?v=4", "./src/storage.js?v=4", "./src/trace.js?v=4", "./src/resources.js?v=4",
  "./icons/icon-192.png", "./icons/icon-512.png", "./icons/icon-maskable.png", "./icons/ums-logo.png",
];
const assets = new Set(shell.map(path => new URL(path, self.registration.scope).href));

self.addEventListener("install", event => {
  event.waitUntil((async () => {
    const cache = await caches.open(cacheName);
    await cache.addAll(shell.map(path => new Request(new URL(path, self.registration.scope), { cache: "reload" })));
    await self.skipWaiting();
  })());
});

self.addEventListener("activate", event => {
  event.waitUntil((async () => {
    await self.clients.claim();
    const names = await caches.keys();
    await Promise.all(names.filter(name => name.startsWith(prefix) && name !== cacheName)
      .map(name => caches.delete(name)));
  })());
});

self.addEventListener("fetch", event => {
  const request = event.request;
  if (request.method !== "GET") return;
  const url = new URL(request.url);
  const entry = new URL(self.registration.scope);
  const workspace = request.mode === "navigate" && url.origin === entry.origin
    && (url.pathname === entry.pathname || url.pathname === new URL("index.html", entry).pathname);
  if (!workspace && !assets.has(url.href)) return;
  event.respondWith((async () => {
    const cache = await caches.open(cacheName);
    return (await cache.match(workspace ? entry.href : request)) ?? fetch(request);
  })());
});
