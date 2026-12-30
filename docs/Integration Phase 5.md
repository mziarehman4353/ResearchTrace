# Integration Phase 5

Open the three `.blend` files in `unity/ResearchTraceLab/ArtSource` with Blender 4.5 LTS. Each source contains its geometry, UVs, materials, armature and authored actions. The assistant's staff badge uses an original packed texture. The Unity-ready FBX files and the badge image are under `Assets/ResearchTrace/Shared/Resources/ResearchAssets`.

| Asset | Blender actions | Place in ResearchTrace |
| --- | --- | --- |
| Research Assistant | Idle, Walk, Turn, Workstation | The Research Workspace. Approach the assistant's station and press **E** or click to open the project record and trigger the workstation action. |
| Server Rack | Cooling | Two racks in the Datacenter. The fan rotates on its own rig bone. |
| Scientific Terminal | DisplaySurvey | Beside the assistant. Its display tilts while showing an illustrative bar graphic. |

The assistant uses stylized segmented geometry and bone-weighted parts. **Walk** is an in-place cycle. Unity loops idle and equipment actions. During the film the camera visits the workspace assistant and the Datacenter. The workspace shot samples the workstation action against the film timeline.

## Rebuild and verify

Use `blender --background --factory-startup --python ArtSource/build_research_assets.py` from the Unity project root to rebuild the three source and FBX files. The script overwrites those named generated assets. Save hand-edited variants under separate names before rebuilding.

In Unity, run **ResearchTrace → Validate Blender animation assets**. It checks the imported mesh weights, UVs, scale, materials and clip names. Open the startup scene in Play Mode to check the placed models and walk the institution. Use **ResearchTrace → Open Phase 5 Film** to preview the camera tour in context.

Unity verification passed for the three imported rigs, six animation clips, runtime asset placements and six-room walking route. The revised film exported at 1920 × 1080 and 30 fps with stereo audio and passed a full decode.

The [editable Blender and Unity asset archive](../unity/ResearchTraceLab/Builds/IntegrationPhase5/ResearchTrace-Blender-Assets.zip) and [revised film](../unity/ResearchTraceLab/Builds/IntegrationPhase5/ResearchTrace-Animated-Assets.mp4) are in `Builds/IntegrationPhase5`. The playable Windows release is still the Phase 7 build.
