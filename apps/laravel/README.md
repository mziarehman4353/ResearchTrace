# ResearchTrace Laravel workspace

Laravel 13 runs the visitor introduction, signed-in researcher workspace, and role-gated administration. This workspace was verified with PHP 8.4. Composer and the PHP SQLite extension are required. The app shares the research UI and synthetic fixture with the sibling researchtrace directory, so retain both apps in the checkout.

## Local setup

From this directory, run:

    composer setup
    php artisan researchtrace:admin
    php artisan serve --host=127.0.0.1 --port=8000

Open http://127.0.0.1:8000. The administrator command asks for a name, email, and password privately. Setup generates an app key and creates the SQLite database. Keep the app key and database after setup. For later runs use the serve command directly.

## Visitor, administrator, and individual researcher

- Visitors can explore the four interactive lab stations on the landing page. The animated marker and sample use the same data as the Unity lab and animation starter. The tour includes play, pause, and reduced-motion support.
- Administrators sign in to add researcher accounts. Each new researcher uses a temporary password and must change it before entering their workspace. Provide the temporary credentials to the intended researcher through your usual private channel.
- Researchers sign in to manage their own projects and linked datasets, publications, claims, evidence, and runs. Laravel checks ownership on every project operation and validates links and revision numbers on saves.

The standalone app in the sibling researchtrace directory still provides device-local offline editing. Choose Export project on a saved local project, then Import project from your signed-in workspace. Imports create a new project under the signed-in user. Hosted projects require connectivity. The transfer does not run automatically.

Run the feature tests with php artisan test. Deploy with the public directory as the document root, HTTPS, APP_DEBUG=false, and SESSION_SECURE_COOKIE=true. Keep .env, the app key, the SQLite database, and exported projects out of Git.

## Jakarta study and project review

Run `php artisan migrate` after updating to create the reviewer access table. Sign in as a researcher and choose **Add Jakarta study** on the dashboard. The example is private and adding it again preserves any edits. Use **Open project editor** to edit the trace. The dashboard lists project revisions and links to an evidence review that resolves dataset, claim, and evidence references.

Owners can grant and revoke read-only access for active researcher accounts from the dashboard. A reviewer can read the selected project from **Shared with you**. Editing and deletion remain owner operations. The Jakarta study's records and metrics are synthetic examples.

## Public registration and recovery

Visitors can register as individual researchers. Administrator accounts still come from the private provisioning command. The sign-in screen offers password recovery using Laravel's database token broker. Set a public HTTPS APP_URL and configure MAIL_MAILER=smtp, MAIL_HOST, MAIL_PORT, MAIL_USERNAME, MAIL_PASSWORD, and MAIL_FROM_ADDRESS in the deployment environment. Use the provider's recommended scheme and authenticated sender. Run php artisan config:clear after changing local mail settings. The supplied MAIL_MAILER=log setting is for local development. With APP_ENV=local and log mail, submit Forgot password and run `php artisan researchtrace:reset-link your@email.com` in apps/laravel on the server. Open the printed URL privately. The encrypted cache entry expires with the token. Keep the server console and database private. Use real mail for shared deployments. Set MAIL_TIMEOUT in seconds to adjust the default 10-second SMTP timeout.

On this Windows checkout, run `scripts/Serve Laravel.cmd` from the repository root after setup. This runs the existing database on loopback with PHP OPcache and stores compiled Blade views in your Windows temporary folder outside OneDrive. Restart after changing .env. For a hosted deployment use the Laravel public directory as the web root, APP_DEBUG=false and persistent database and upload storage. Keep the sibling researchtrace folder and referenced Unity resources in place.

## Virtual lab and animation

The homepage links to /lab and /animation. Visitors can select a lab station and open the matching animation chapter, or follow a chapter back to the lab. The browser preview uses the existing presentation layout with the approved synthetic Jakarta study. Deploy this app with the Unity presentation and Jakarta snapshot files from the same checkout. See the [Phase 4 integration guide](../../docs/Integration%20Phase%204.md) for the API and the standalone Unity connection.
