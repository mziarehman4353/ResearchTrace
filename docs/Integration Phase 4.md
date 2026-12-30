# Integration Phase 4

Laravel is the authoring application. Unity reads a selected project and its current revision. The browser lab and animation preview use the same approved synthetic Jakarta study as the public endpoint.

## Demonstrate a live project

1. Start Laravel on `http://127.0.0.1:8000` and sign in as a researcher. On the dashboard, create a project in the editor or choose **Add Jakarta study**.
2. Expand **Unity access** for that project and choose **Generate read-only token**. Copy the displayed exhibit URL and token. The token is shown after creation, expires after two hours, and replaces any previous token for that project.
3. Enter ResearchTrace in Unity. Press **Tab**, open **Study connection**, enter the URL and token, and choose **Refresh exhibit**. Look at a station and press **E** to read the latest records. The connection panel reports the loaded revision and refresh time.
4. Edit the dataset source in Laravel and save. Refresh in Unity, then visit Dataset Discovery again. The revision and source text should change together.
5. Revoke the token, stop the server, or select **Use offline study** to demonstrate the bundled fallback. Unity keeps credentials in memory during the visit.

For the public demo use the default Jakarta URL with an empty token. HTTPS is required for non-local URLs. The player permits HTTP for loopback testing and refuses redirects to keep credentials scoped to the selected URL. Private records are displayed as saved in Laravel. The numeric charts remain part of the illustrative Jakarta exhibit.

## Read-only API

| Method and path | Access | Response |
| --- | --- | --- |
| GET `/api/v1/exhibits` | Public | Approved exhibit IDs and paths |
| GET `/api/v1/exhibits/jakarta` | Public | Approved synthetic station records and illustrative charts |
| GET `/api/v1/exhibits/projects/{uuid}` | Project token in the Authorization bearer header | Current project revision, station records, and no-store response |

Version 1 uses `schemaVersion`, `projectId`, `revision`, `hasIllustrativeCharts`, and `records`. Each station has a topic, title, and labeled text fields. References are resolved within the project. Only the public example includes the fixed chart series and comparison values. Unknown projects and invalid project tokens return 404, and missing bearer credentials return 401.

Use `php artisan migrate` with the existing Laravel database after making a backup. It adds token metadata to research projects. The application stores a hash of the access token and the expiry time. Editing and deleting projects still use Laravel's signed-in workspace.

## Verification

The Laravel suite passed 12 tests with 134 assertions. A disposable Laravel database and Unity Play Mode verified the public exhibit, private revision 1, an edit saved through the Laravel project endpoint, the refreshed revision 2 with the edited dataset, and offline fallback after denied access. The integration log is `unity/ResearchTraceLab/Logs/Integration-Phase4-RoundTrip.log`. The production workspace's local database was backed up before its migration. The connected player has been verified in Unity Play Mode. A new standalone Windows build remains release work.
