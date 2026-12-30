# Campus Phase 2

Open the Windows preview and choose **Virtual World · Unity → Enter the institution**. The uniformed researcher starts on the campus approach. Use **WASD** or the arrow keys to walk, the mouse to orbit the third-person camera, and **E** or left-click to open a station. The researcher reaches toward a station as its record opens. The assistant at the workspace still demonstrates its own workstation action.

The camera retracts to keep the view on the visitor's side of a wall. In tight spaces the camera hides the visitor model to keep it from blocking the view. The campus directory and **Return to reception** remain available from **Tab**.

Open `ArtSource/ResearchVisitor.blend` in Blender 4.5 LTS to inspect the uniform, armature, weighted meshes, and **Idle**, **Walk**, **Turn**, and **Reach** actions. The visitor uses the same base rig and segmented modeling style as the assistant, with a separate outfit and reach action. To regenerate the visitor only, run the following command from the Unity project root:

```text
blender --background --factory-startup --python ArtSource/build_research_assets.py -- --visitor
```

In Unity, **ResearchTrace → Validate Blender animation assets** checks the imported rig and clips. **ResearchTrace → Build Campus Phase 2 Preview** writes the standalone build to `Builds/CampusPhase2/Windows`.

Play Mode verified that the camera shows the researcher at the outdoor spawn, the station reach action starts, and the camera retracts with the researcher hidden near a reception wall. The outdoor loop and all six indoor room routes passed. See `Logs/Campus-Phase2-Checks.log` in the Unity project.
