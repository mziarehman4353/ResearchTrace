# ResearchTrace Unity lab

## Phase 7 academic demonstration

See the [demonstration guide](Phase%207%20Demonstration.md) for launch instructions and the separate Virtual World and Computer Animation presentation sequences.

## Phase 6 integrated application

Open the startup scene to choose between the virtual institution and the narrated film. Use **ResearchTrace → Build Integrated Windows Development Player** for the two-scene build. See the [Phase 6 verification guide](Phase%206%20Verification.md).

## Phase 5 film

Choose **ResearchTrace → Open Phase 5 Film** and press Play to watch the narrated film. The Unity Editor can export a synchronized MP4 from the same scene. See the [Phase 5 film guide](Phase%205%20Film.md).

## Phase 4 visualizations

Open a research station and choose **Visualize**. The showcase stations open directly to the visualizations. See the [Phase 4 walkthrough](Phase%204%20Walkthrough.md).

## Phase 3 research stations

Look at a nearby research screen and press **E** or left-click when the prompt appears. Press **Tab** for directions and a return to reception. The records follow the synthetic air-quality study through the institute. See the [Phase 3 walkthrough](Phase%203%20Walkthrough.md).

## Phase 2 institution

Open **ResearchTrace → Open Phase 1** to load the shared startup scene, then press Play and choose **Enter ResearchTrace**. Follow either wing entrance behind the reception identity wall into the concourse. From west to east, the concourse connects the Research Workspace, Dataset Discovery Center, Scientific Evidence and Publication Library, Experimental Research Laboratory, and Scientific Exhibition and Research Showcase. The signs inside the rooms point back toward the concourse and reception.

Use **WASD** or the arrow keys to walk, the mouse to look, and **Esc** to pause. The location indicator changes as you enter each area. See the [Phase 2 walkthrough](Phase%202%20Walkthrough.md) for the room itinerary and verification status.

## Phase 1 reception

Open this project with Unity 6000.6.7f1, choose **ResearchTrace → Open Phase 1**, and press Play. ResearchTrace opens at its menu. Enter the foyer to walk around the information desk, signage and visitor seating. Choose the introduction for a short tour of reception. The reception is assembled from reusable materials, fixtures and original geometry when the scene runs.

The startup scene is Assets/ResearchTrace/Menu/ResearchTrace.unity. Shared rendering settings are under Assets/ResearchTrace/Shared/Rendering. The project uses the Universal Render Pipeline version supplied in the installed Unity template. For the Windows build command and status, see the [Phase 1 verification checklist](Phase%201%20Verification.md).

## Earlier academic starter

This project shares the synthetic RT-FX-001 study with the web app. The runtime reads the bundled JSON and needs no web server. Original Unity primitives, colored materials, lighting, and a camera are generated in the Editor.

1. Add this directory as a project in Unity Hub and open it with the version in ProjectSettings/ProjectVersion.txt.
2. Run **ResearchTrace → Generate starter scenes**. The generator verifies the reported count and creates both scenes and the animation asset in Assets/Generated. Regeneration updates the generated scene files, so move hand-edited variants elsewhere first.
3. Open VirtualLab.unity or EvidenceInMotion.unity and press Play.

- [Virtual World scene and acceptance checks](Virtual%20World.md)
- [Computer Animation storyboard and acceptance checks](Computer%20Animation.md)

The four C# sources compiled against the installed Unity assemblies. The Editor stopped before scene generation because it found no valid Editor license. Neither scene has been played or built. See [Unity's AnimationClip API](https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/animationclip).

## Laravel presentation link

The Laravel /lab and /animation pages consume the same presentation.json and fixture. The manifest supplies the scene generator with its station layout, animation keyframes, and chapter start times. Changes to exhibit IDs or timing should be made here and reviewed on both platforms.
