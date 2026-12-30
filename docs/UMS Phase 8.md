# ResearchTrace · UMS/FKI academic submission

Universitas Muhammadiyah Surakarta — Fakultas Komunikasi dan Informatika (FKI)

Academic student project integrating Framework-Based Web Programming, Virtual World, and Computer Animation. ResearchTrace provides a research evidence workspace, a conceptual UMS Campus 2 institution, and original Blender character and equipment animations. The five FKI studies use synthetic demonstration data.

## Start the presentation on Windows

1. Extract `ResearchTrace-Portable-Web.zip` into a writable folder. Open `Start ResearchTrace.cmd`; wait until the local server reports its address. Open `http://127.0.0.1:8000/` in a browser. The portable package includes the PHP 8.4 runtime, Laravel dependencies, sample fixtures, videos and Unity download. First launch creates its own local database, application key and two sample accounts. Later launches preserve saved data.
2. If port 8000 is occupied, stop the previous local server or run `Start ResearchTrace.cmd 8001` from a command prompt. Navigate to the printed URL and use the same address in Unity's Laravel connection panel. The PHP and Unity applications require a compatible 64-bit Windows environment and Microsoft Visual C++ runtime.
3. Extract `ResearchTrace-Windows-x64.zip` into a separate folder and run `ResearchTrace.exe`. Keep the entire extracted Windows player together. The Unity app also works offline with its bundled studies.

### Local demonstration accounts

| Account | Email | Password |
| --- | --- | --- |
| Researcher | researcher@researchtrace.example | ResearchTrace-Demo-2026! |
| Reviewer | reviewer@researchtrace.example | ResearchTrace-Demo-2026! |

These accounts belong to the isolated local academic demonstration. The package does not include the developer's existing accounts or database. On first launch, the researcher owns five sample projects, one pending evaluation and one approved example evaluation.

## Suggested presentation sequence

| Subject | Demonstration |
| --- | --- |
| Framework-Based Web Programming | Sign in as the researcher. Show the project dashboard, search and stage filters, sample project, linked records, supporting files and pending evaluation. Sign in as the reviewer in a separate browser session and open Review center. Inspect the submitted snapshot, submit a rubric and feedback, and show the resulting decision in the researcher account. |
| Virtual World | Select Virtual World in Unity, enter the campus, and press Tab. Open FKI sample studies and select the same topic. Visit all six rooms using the directory and interact with a station. From the Laravel dashboard select Connect to Unity, paste the URL and token in Study connection, and refresh after saving an updated research revision. |
| Computer Animation | Play the institutional walkthrough and the scientific evidence animation. Open the editable ResearchVisitor and ResearchAssistant Blender files, show their rigs and actions, and inspect the air monitor, sampler, terminal, server rack or water cooler model. |

Use the original walkthrough directly on the homepage or at `/walkthrough` for the nine-chapter video and transcript. The 3D campus is a stylized student-project environment, informed by the official [UMS campus directory](https://www.ums.ac.id/lokasi) and [UMS brand guidelines](https://www.ums.ac.id/en/brand-guidelines).

## Submission contents

| File | Contents |
| --- | --- |
| ResearchTrace-Portable-Web.zip | Runnable isolated Windows web demonstration, PHP runtime, installed Laravel dependencies, application source, launch script, sample initializer and presentation media |
| ResearchTrace-Windows-x64.zip | Standalone Unity research institution with offline studies, room shortcuts and both in-app films |
| ResearchTrace-Source.zip | Laravel, offline workspace and Unity source projects, Blender source, original fixture and implementation documentation |
| ResearchTrace-Blender-Assets.zip | Seven editable .blend files, seven FBX imports, generator and UMS identity assets |
| ResearchTrace-Walkthrough.mp4 | Original narrated institutional tour, 1280×720 at 24 fps |
| ResearchTrace-Walkthrough.jpg / .vtt / .json | Poster, English captions and exact chapter timing |
| ResearchTrace.mp4 | UMS-branded scientific evidence film |
| ResearchTrace-Stills.zip | Eight still images from the Unity campus and research rooms |
| Verification.md / SHA256SUMS.txt | Final validation record and artifact checksums |

## Develop from source

Extract `ResearchTrace-Source.zip`, keeping the apps and Unity folders together. For the Laravel source, use PHP 8.4 with SQLite support and Composer: run `composer setup` from `apps/laravel` for a new installation, then `php artisan serve --host=127.0.0.1 --port=8000`. Existing installations should retain their `.env` and database and apply `php artisan migrate` instead. For a fresh local academic demonstration, optionally run `php artisan db:seed --class=AcademicDemoSeeder`; it skips a database that already contains accounts.

For media-enabled Laravel, place the two MP4 files, walkthrough JPEG/VTT/JSON and Windows ZIP in `apps/laravel/storage/app/presentation`. Open `unity/ResearchTraceLab` in Unity 6000.6.7f1. Build via ResearchTrace > Build UMS Phase 7 Preview. Open `ArtSource` models using Blender 4.5 or later. The offline workspace can be run separately with Node.js (`node apps/researchtrace/server.js`).

The delivery is a local academic demonstration. Production deployment requires separately configured authentication, mail, HTTPS and hosting. No real research participant data, university endorsement or live UMS information system is represented by the sample studies.
