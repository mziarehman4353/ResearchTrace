# Integration Phase 6

Use the Laravel workspace to author research. The Unity institution displays the active exhibit through its stations, and the Research Workspace assistant demonstrates a workstation interaction when the visitor opens the project brief. Room signs identify the records visitors can inspect. The Datacenter station and Study connection panel report the current source and revision.

## Reproduce the integrated journey

1. Start Laravel and sign in as a researcher. In the workspace, create a project, add a dataset with a source and license, and record an experiment that references that dataset. Save the project and generate a read-only Unity token from the dashboard.
2. Open the Unity application, choose **Enter ResearchTrace**, and use **Tab → Study connection** to enter the exhibit URL and token. Choose **Refresh exhibit**.
3. In the Research Workspace, approach the research assistant and press **E** or click to open the project brief. In Dataset Discovery, check the dataset origin and license. In the Experimental Research Laboratory, confirm the run shows its method, configuration, results, and input dataset. Use a Datacenter station to check provenance.
4. Edit the dataset source in Laravel, save, and refresh the Unity exhibit. Check that the new source and revision appear together. Choose **Use offline study** to return to the bundled Jakarta exhibit.
5. Return to the main menu and choose **Watch the ResearchTrace film**. Use **R** to replay and **Esc** to return to the menu.

## Build and checks

In Unity 6000.6.7f1, use **ResearchTrace → Build Integration Phase 6 Windows Player**. The development player is written to `unity/ResearchTraceLab/Builds/IntegrationPhase6/Windows`. Keep the executable with the data directory and companion files. To verify the source project, run **Validate Integrated Application** and **Validate Blender animation assets** from the ResearchTrace menu. The walking-route check runs in Play Mode.

## Verification

- Laravel passed 12 tests with 134 assertions. The offline workspace passed six tests.
- An HTTP smoke check created a fresh private project, registered a dataset and an experiment that referenced it, and issued a read-only token through the Laravel workspace routes. Unity Play Mode opened the project, dataset, experiment, and provenance stations. The assistant started its workstation animation. After a Laravel edit, Unity displayed the new dataset source at revision 2. A denied refresh restored the bundled study. The check used a separate SQLite database and disposable account.
- Unity validated the three FBX rigs, materials, UVs, scale, six clips, and room placements. The walking check covered all six rooms and both reception passages. The assistant, terminal, and each server rack had 6,018, 4,104, and 8,825 imported skinned vertices respectively. No frame-rate target was measured.
- The Windows development player opened and replayed the film, returned to the menu, entered the virtual institution, and opened the directory and offline study panel. The rebuilt player confirmed that **Study connection** and the location line display without overlap. The test GPU reported two unsupported URP shaders while rendering the tested screens.

Unity verification logs are in `unity/ResearchTraceLab/Logs` under `Integration-Phase6-*.log`.
