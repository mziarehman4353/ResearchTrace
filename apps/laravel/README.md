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

## Public registration and recovery

Visitors can register as individual researchers. Administrator accounts still come from the private provisioning command. The sign-in screen offers password recovery using Laravel's database token broker. Set a public HTTPS APP_URL and configure MAIL_MAILER=smtp, MAIL_HOST, MAIL_PORT, MAIL_USERNAME, MAIL_PASSWORD, and MAIL_FROM_ADDRESS in the deployment environment. Use the provider's recommended scheme and authenticated sender. Run php artisan config:clear after changing local mail settings. The supplied MAIL_MAILER=log setting is for local development. It logs messages rather than delivering them. Keep local mail logs private.

## Virtual lab and animation

The homepage links to /lab and /animation. Visitors can select a lab station and open the matching animation chapter, or follow a chapter back to the lab. The browser scenes and Unity generators share **unity/ResearchTraceLab/Assets/Resources/presentation.json** for station identities and sequence timing. Deploy both this app and the Unity presentation file from the same checkout. The browser presentation uses its own renderer. A native Unity web player build remains a separate deliverable.
