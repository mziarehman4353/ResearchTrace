# Integration Phase 1

Preserve the verified Windows build, Unity source archive, film, and demonstration stills in `unity/ResearchTraceLab/Builds/Phase7`. Use the release checksum manifest to verify any backup copy. The Git baseline covers editable project files.

| Component | Existing baseline |
| --- | --- |
| Laravel | `apps/laravel` provides accounts, private project documents, validated resource links, revision checks, public previews, and manual imports. |
| Offline workspace | `apps/researchtrace` provides device-local profiles, editing, and project transfer. Keep the RT-FX-001 test fixture. |
| Unity world | `Assets/ResearchTrace/Menu/ResearchTrace.unity` opens reception and five rooms built by `ReceptionEnvironment`. Preserve the collision routes, station controls, charts, directory, and shared URP surfaces and lighting. |
| Film | `Assets/ResearchTrace/Film/ResearchTraceFilm.unity` contains the camera tour, seven narration clips, captions, and Full HD export. |

## Jakarta exhibit mapping

Laravel UUIDs remain the storage keys. Store stable exhibit IDs separately and resolve them within **RT-JKT-001**. The older RT-FX-001 fixture also uses RT-RUN-001, so an exhibit ID alone is insufficient. Retain the existing workspace schema until the first seed and API slice can be tested.

| Record | Exhibit ID | Laravel fields and values to carry forward |
| --- | --- | --- |
| Project | RT-JKT-001 | Map `title` and `question`. Carry through objective, team, and status in the exhibit representation. Use the revision already maintained by Laravel. |
| Dataset | RT-DATA-001 | Map `source` and `license`. Carry the synthetic origin, stated 365 daily records in 2024, variables, preprocessing, and collection period. Keep the external URL absent and document any missing dates when the data is seeded. The twelve monthly PM2.5 values are illustrative. |
| Publication | RT-PUB-001 | Map `authors` and `locator`. Carry example publication year and abstract. The example has no DOI. Use its title as the locator if the editor requires a value. |
| Claim | RT-CLAIM-001 | Map `statement`. Limit it to the HMM result on the held-out synthetic days. |
| Experiment | RT-RUN-001 | Map `datasetId`, `method`, `configuration`, and `result`. Preserve seed 42, 255/39/70 chronological split, and 0.74 vs 0.67 accuracy and 0.71 vs 0.63 macro F1. |
| Evidence | RT-EV-JKT-001 through 003 | Map `claimId`, `sourceId`, `relationship`, and `limitation`. The run **Supports** the claim. The dataset and publication **Provide context**, with separate explanations for empirical observations and limits. |

Laravel will generate the approved public snapshot. Keep private projects out of the bundled Unity data and track which public snapshot the film depicts.

## Verification and handoff

- The baseline passed Laravel's 8 tests and 71 assertions, the offline workspace's 6 tests, and Unity's integrated configuration validation. PHP 8.4.28 was installed for local use under the ignored `.tools/php-8.4.28` directory. Set `PHPRC` to its `researchtrace.ini` and add that directory to the current shell's PATH to run Laravel commands.
- The local Git baseline tag is `integration-phase-1`. The Unity checks used the working project and the Laravel tests used its installed dependencies. A fresh-machine setup and a remote repository are still to be verified when a deployment or remote destination is selected.

- Open the Unity startup scene in Unity 6000.6.7f1 and run **ResearchTrace → Validate Integrated Application**. The earlier Phase 7 release rendered both experiences and reported two unsupported URP shaders on the test GPU.
- Run `npm.cmd test` from `apps/researchtrace` and `php artisan test` from `apps/laravel` with PHP 8.4 and SQLite support. Laravel's test configuration uses an in-memory database. Preserve the existing application key and local database during setup.
- Assign owners for Laravel/data, Unity, Blender/film, and release verification when the team begins implementation.
- The first Phase 2 task is to seed the Jakarta study through the existing Laravel validation rules. The first integration acceptance test creates a project and dataset, opens them in Unity, edits the dataset in Laravel, and verifies the new revision after refresh.
