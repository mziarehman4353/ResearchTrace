# ResearchTrace app

An installable, device-local prototype for the author-to-reviewer workflow. Run these commands from this directory using Node.js 22.

    npm start
    npm test

Open http://127.0.0.1:4173 and choose **New trace** or **Use as template**. The sample is synthetic and can be copied without changing the example.

## Source layout

| Path | Responsibility |
| --- | --- |
| index.html and styles.css | Responsive workspace and author form |
| src/app.js | App views and form behavior |
| src/trace.js | Trace validation and sample mapping |
| src/storage.js | IndexedDB persistence and revision checks |
| manifest.webmanifest, sw.js and icons/ | Installation metadata and offline app shell |
| trace-example.json | App copy of the Phase 01 synthetic fixture |
| server.js and test/ | Local development server and model checks |

## Online deployment and offline use

Serve the browser assets over HTTPS on a production static host. Include index.html, styles.css, manifest.webmanifest, sw.js, trace-example.json, src/ and icons/. Keep the service worker at the root of the app's URL path and serve sw.js with revalidation. The Node server is for localhost development. When deploying changed shell assets, bump the cache version in sw.js and keep CSS and module version parameters in sync in index.html, sw.js, and the source imports.

Visit the URL while online and wait for **Ready offline**. Install from the browser where supported. On iPhone or iPad, open Safari's Share menu and choose **Add to Home Screen**. Android and desktop installation is available through supported browser menus. [PWA installation guidance](https://developer.mozilla.org/en-US/docs/Web/Progressive_web_apps/Guides/Making_PWAs_installable)

Traces are saved in the local browser profile for this origin. This prototype has no server account or cross-device synchronization. Clearing browser data removes those local records. Use synthetic or disposable examples at this stage.

## Verification

The three model checks exercise the fixture mapping, required fields, and evidence relationship validation. A browser smoke test with Chromium confirmed installability metadata, a 390 px viewport without overflow, online save, and offline reload, edit, and reopening after the local server stopped. Physical Android and iPhone checks and the Phase 02 reviewer walkthrough are pending.

## Profiles and research records

Use **Manage profiles** to create or rename a profile, and **Active profile** to switch workspaces. Existing projects are migrated to Local researcher. Delete a project's records via **Delete project** before deleting its profile. Local profiles partition the workspace and prevent accidental cross-profile updates in the data layer. They do not authenticate people.

Under **Project records**, create, edit, or delete datasets, publications, claims, evidence links, and runs. Evidence links connect a project claim to a dataset, publication, or run. Runs refer to an input dataset within the project. A linked source must be detached before it can be deleted. The example remains a shared read-only template.
