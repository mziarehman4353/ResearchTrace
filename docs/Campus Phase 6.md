# ResearchTrace Institute demonstration

## Open the experiences

- Open the Laravel homepage at http://127.0.0.1:8000 on the demonstration machine. The **Web Programming**, **Virtual World**, and **Computer Animation** panels lead to the research workspace, Windows download, and film.
- Extract `ResearchTrace-Windows-x64.zip` and open **ResearchTrace.exe**. Keep the files in the extracted folder together. Choose **Virtual World · Unity → Enter the institution**.
- Play `ResearchTrace.mp4` or select **Computer Animation · Blender** from the Windows menu.
- Open the editable Blender files in `ResearchTrace-Blender-Assets.zip`. Open the Unity project in `ResearchTrace-Source.zip` with Unity 6000.6.7f1.

## Present one research project

1. Sign in to Laravel. Create a project or add the Jakarta example study. In the editor, show a dataset, a run that references it, and an evidence link. The Jakarta example uses synthetic demonstration data.
2. From the dashboard choose **Connect to Unity**. In Unity use **Tab → Study connection** and paste the exhibit URL and read-only token. Choose **Refresh exhibit**.
3. Walk under the entrance canopy into reception with **WASD**. Look at a bench and press **E** to sit, then **E** to stand. At the water cooler use **E** to fill a cup and drink.
4. At the air monitor in Dataset Discovery, press **E** to animate the inlet and inspect dataset provenance. In the Experimental Lab, use the sampler or analysis terminal to inspect the experiment and the dataset it references.
5. Edit the dataset source in Laravel, save, and refresh Unity to show the updated revision. Use **Use offline study** to restore the bundled Jakarta exhibit and its illustrative charts.
6. Play the film and open `ResearchVisitor.blend` to show the rig and sitting actions. Open `WaterCooler.blend`, `AirMonitor.blend`, and `ParticulateSampler.blend` to inspect the equipment rigs used in the institution.

## Run Laravel from the source archive

Extract the source archive and keep its `apps` and `unity` folders together. With PHP 8.4, SQLite support, and Composer installed, open `apps/laravel` and run `composer setup` on a fresh installation. Then run `php artisan serve --host=127.0.0.1 --port=8000`. For an existing installation, preserve its database and key and run `php artisan migrate` as needed.

To enable the film and Windows download on a hosted installation, place `ResearchTrace.mp4` and `ResearchTrace-Windows-x64.zip` in `apps/laravel/storage/app/presentation`. Use the site's HTTPS address in the Windows Laravel panel.

Use `SHA256SUMS.txt` to verify the distributed files.

## Rehearsal checks

Laravel passed 13 tests with 152 assertions. The offline workspace passed six tests. A disposable Laravel workspace supplied a private project, dataset and linked experiment to Unity. The project, dataset, experiment and Datacenter provenance stations showed the live records. Unity picked up the edited dataset at revision 2 and restored the bundled study after denied access.

The film retains its narration and captions and includes a newly rendered tour of the campus and furnished institute. Separate stills show the outdoor arrival and Experimental Lab.
