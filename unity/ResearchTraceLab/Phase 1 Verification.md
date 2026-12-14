# Phase 1 verification

**Status:** Editor access restored through Unity Hub. Configuration validation passed. Phase 2 awaits resolution of the Windows shader compilation errors and completion of the walkthrough.

On December 11, 2026, Unity 6000.6.7f1 exited with code 198 and reported “No valid Unity Editor license found” before the validation or build command ran. See Logs/Phase1-Recheck.log. Source inspection confirmed that the legacy input handler and the four movement and look axes are configured. The malformed separators in the movement hint were corrected.

## What the build should show

This describes the original Phase 1 layout. The shared source scene and the latest development player now include the open Phase 2 concourse and research rooms. The existing build command still writes to Builds/Phase1/ResearchTrace.exe.

Launch into the ResearchTrace menu over the reception view. Choose **Enter ResearchTrace** to arrive inside the lobby or **Explore the introduction** for the short camera preview. Walk to the reception desk and directory, follow the main aisle to the identity wall, and identify where the future research areas will connect. The two displayed future doors are closed during this phase.

Use **WASD** or the **arrow keys** to walk, the **mouse** to look, and **Esc** to pause. The pause menu offers resume, return to main menu, and ambience controls.

## Verification checklist

| Check | Evidence or status |
| --- | --- |
| Runtime and Editor C# compile separately | Passed against the installed Unity 6000.6.7f1 assemblies. |
| URP and startup references | Checked serialized references from the enabled entry scene to its component and material, and from Graphics and Quality settings to the URP assets. |
| Editor import and launch | Passed. Opened the startup scene and reached the menu in Play Mode. The Editor validated the entry component, material, URP and scene order. |
| Reception walkthrough | Lobby entry, mouse look and Escape pause observed. Adjusted the atrium fill light for better visibility and removed the PC renderer's ambient occlusion feature after DirectX 11 shader errors. Verify lighting, walking and collisions in the updated player. |
| Controls and menu | Pending. Enter, pause, resume, return to the menu, and re-enter twice. Check mouse capture, loss of focus, mute, and the short introduction. |
| Windows development player | The first licensed build produced an executable, but shader compilation hit DirectX 11 out-of-memory errors and the player logged unsupported shaders. Switched the PC renderer to Forward and removed its unused post-processing data. Configuration validation passed again, but the rebuild reproduced out-of-memory errors in URP shaders, including Lit. See Logs/Editor.log and Logs/Phase1-Player.log. |

Choose **ResearchTrace → Open Phase 1**, then Play. Use **ResearchTrace → Validate Phase 1 Configuration** to check the imported scene and rendering configuration. Use **ResearchTrace → Build Phase 1 Windows Development Player** to create Builds/Phase1/ResearchTrace.exe. Confirm the build and player logs are clean, repeat the walkthrough in the player, and capture a screenshot and short clip before proceeding.
