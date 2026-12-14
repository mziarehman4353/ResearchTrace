# Phase 6 integration

Start in **ResearchTrace.unity**. **Enter ResearchTrace** opens the virtual institution. **Watch the ResearchTrace film** opens the separate film scene. **Explore the introduction** opens the short reception preview.

In the world, use **Esc → Return to main menu**. In the film, use **R** to replay and **Esc** to return to the main menu. The onscreen buttons provide the same film controls. The ambience mute setting is saved across visits. Movie capture omits the playback controls.

## Build and test

Use **ResearchTrace → Validate Integrated Application** to check the two enabled scenes, the world entry, the film entry, URP, and narration assets. **ResearchTrace → Build Integrated Windows Development Player** writes the two-scene player to `Builds/Phase6/ResearchTrace.exe`.

| Acceptance check | What to observe |
| --- | --- |
| First launch | The main menu offers the world, introduction, and film. |
| World route | Enter reception and run **ResearchTrace → Verify Phase 2 walking routes** in Play Mode. |
| Research stations | Open a record with E and again by clicking. Check its visualizations, then use the directory to return to reception. |
| Film | Open the film from the menu, listen to the transition and narration, and press R during playback and after the closing shot. |
| Repeated transitions | Return from the film, enter the world, and repeat. Check cursor capture, ambience preference, and that the previous scene is silent. |
| Windows player | Repeat the menu, world, and film tests in the build. Inspect the player log for rendering and runtime errors. |

## Observed results

Unity 6000.6.7f1 passed integrated configuration validation and produced a Windows development player. In the player, the film opened from the main menu, **R** restarted the opening shot, **Esc** restored the menu, and the virtual world and its directory opened afterward.

The round trip exposed a button contrast regression. The rebuilt player kept the button backgrounds visible after returning from the film and closed normally with **Exit**. The first smoke run logged a native shutdown error after Alt+F4.

The final build still logged DirectX 11 shader compiler errors. The player rendered the tested scenes and reported unsupported URP Sampling and ComputeScreenSpaceReflection shaders on the test GPU. See `Logs/Phase6-Final-Build.log` and `Logs/Phase6-Final-Player.log`.

Complete the remaining checks for station interactions in the integrated player, end-to-end film audio, and the closing shot before preparing the final distribution.
