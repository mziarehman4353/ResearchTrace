# ResearchTrace on Vercel

The production site is https://researchtrace-fki.vercel.app. The linked project is researchtrace-fki. Keep the Vercel project key stable. The Neon integration supplies DATABASE_URL to the function and an unpooled URL for migrations. The local SQLite database, existing user accounts, and private uploads are excluded from the deployment.

From the repository root in PowerShell, with the bundled Windows PHP, Python 3, and Vercel CLI available, run the following to publish changes.

```powershell
python scripts/vercel/stage.py
cd .tools/researchtrace-vercel
vercel project inspect researchtrace-fki
vercel deploy --prod --yes
```

Check that the linked directory belongs to researchtrace-fki before publishing. For a new checkout, run `vercel link --project researchtrace-fki` from the staging directory first. Keep that directory out of Git. If a release includes new migrations, review them and run `vercel env run -e production -- python ../../scripts/vercel/migrate.py` from the linked staging directory before deploying compatible code. The script only applies outstanding migrations. It reads database credentials from the Vercel CLI process.

The staging script copies the web tour from Laravel storage, the institute film and the Windows download from the Unity builds. To regenerate the web tour from the original camera capture, run `python scripts/package-ums-walkthrough.py --web` from the repository root. Keep the videos and ZIP on the static routes in vercel.json so playback and downloads bypass PHP response limits. The Windows app remains a separate download.

For production password resets, configure MAIL_MAILER=smtp, MAIL_HOST, MAIL_PORT, MAIL_USERNAME, MAIL_PASSWORD, MAIL_SCHEME and MAIL_FROM_ADDRESS in the Vercel production settings using a verified sender. Redeploy and verify delivery to an inbox you control. If the canonical domain changes, update APP_URL in vercel.json for reset links.
