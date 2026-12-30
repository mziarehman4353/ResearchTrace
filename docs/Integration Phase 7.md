# ResearchTrace academic demonstration

ResearchTrace connects a research claim to its evidence, dataset, and experiment. Students can document how they reached a result. Reviewers can inspect its source and method. The Jakarta study and its metrics are synthetic demonstration data.

## Start here

| Experience | Open |
| --- | --- |
| Research platform | Start Laravel and open http://127.0.0.1:8000. Choose **Open research platform** on the homepage. |
| Virtual institution | Extract `ResearchTrace-Windows-x64.zip`, keep its contents together, and open **ResearchTrace.exe**. Choose **Virtual World → Enter the institution**. The bundled exhibit works offline. |
| Computer animation | Play `ResearchTrace.mp4` or choose **Computer Animation → Play the ResearchTrace film** in the Windows app. Open `ResearchTrace-Blender-Assets.zip` in Blender 4.5 LTS to inspect the editable models. |
| Source | Extract `ResearchTrace-Source.zip`. Open `unity/ResearchTraceLab` in Unity 6000.6.7f1. Keep the `apps` and `unity` directories together for the Laravel exhibit and browser preview. |

## Demonstration route

Both home screens show all three subject panels. Choose **Web Programming · Laravel → Open Laravel in browser** from the Windows menu. From Laravel, choose **Virtual World** to download the player or open the browser preview. Open **Computer Animation** to play the film on the homepage.

1. In Laravel, register as a researcher, add the Jakarta study, and open its evidence review. Show the dataset source, the run configuration, and the relationship between the run and the claim. Use **Open project editor** to change a dataset source and save.
2. Generate a read-only Unity token from the dashboard. In Unity, press **Tab**, choose **Study connection**, paste the exhibit URL and token, and select **Refresh exhibit**. The panel reports the loaded revision. Walk with **WASD** and use the mouse to look. Open a station with **E** or left-click.
3. Visit the Research Workspace assistant, Dataset Discovery, the Experimental Research Laboratory, and the Datacenter. Show the assistant's workstation action and the connection between the experiment and its input dataset. Use the Datacenter station to inspect the active revision. Choose **Use offline study** to restore the bundled exhibit and its illustrative charts.
4. Return to the main menu through **Esc** and open **Computer Animation**. Use **R** to replay and **Esc** to return. Show the assistant rig and authored actions in Blender, then the rack fan and terminal display animations. The film depicts the approved synthetic exhibit.

## Prepare Laravel

Use PHP 8.4 with SQLite support and Composer 2. In a fresh extraction, open a terminal in `apps/laravel` and run:

```powershell
composer setup
php artisan serve --host=127.0.0.1 --port=8000
```

Registration is available from the homepage. Run `php artisan researchtrace:admin` separately if the demo includes administrator provisioning. For an existing installation, preserve its application key and database, install dependencies with `composer install`, and use `php artisan migrate`.

For a hosted installation, serve `apps/laravel/public` through HTTPS, set `APP_ENV=production`, `APP_DEBUG=false`, `SESSION_SECURE_COOKIE=true`, and set `APP_URL` to the HTTPS origin. Use persistent private storage for the database and configure SMTP for email recovery. Run `composer install --no-dev --optimize-autoloader` and `php artisan migrate --force` on the host. The Unity player accepts HTTPS for remote exhibits and HTTP for local loopback. See the [Laravel workspace guide](../apps/laravel/README.md) for setup details.

The Windows player and MP4 can be demonstrated without Laravel. Check the release files with the supplied SHA-256 manifest before distribution.

On a hosted Laravel copy, place `ResearchTrace.mp4` and `ResearchTrace-Windows-x64.zip` in `apps/laravel/storage/app/presentation` to enable the inline film and download. The web previews remain available if those files are absent. Enter the hosted HTTPS address in the Unity web panel when demonstrating against that installation.

## Verification record

The Laravel suite passed 13 tests with 147 assertions, including the three subject panels and byte-range playback. The offline workspace passed six tests in Phase 7. The live project-to-station journey, revision refresh, and offline fallback are recorded in [Integration Phase 6](Integration%20Phase%206.md). The 1 minute 45 second MP4 decoded in full with 1080p video at 30 fps and stereo AAC audio.

The standalone Windows release opened the film, returned to the main menu, and entered the institution. The Intel test GPU reported two unsupported URP shaders while rendering the tested screens. The local Laravel landing page and public exhibit API responded on port 8000. Hosted deployment and SMTP require a target environment.
