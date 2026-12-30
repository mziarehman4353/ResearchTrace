# Original ResearchTrace institutional walkthrough

The walkthrough is an original camera-directed tour rendered from the current Unity campus. It presents the UMS-inspired student-project environment, the Blender-rigged visitor and researcher, animated scientific equipment, and links to the Laravel research records. The separate scientific evidence animation remains available.

## Experience

- Laravel homepage: the walkthrough is embedded as the principal campus visual. Open **Explore chapters** for the full video, nine chapter controls, transcript, English captions and MP4 download.
- Unity: choose **Computer Animation · Blender**, then **Watch institution walkthrough**. The scene uses the same camera choreography and narration as the standalone video. Escape returns to the main menu.
- Standalone file: `Builds/UMSPhase6/ResearchTrace-Walkthrough.mp4` is 1280×720 at 24 fps, with H.264 video, stereo AAC audio and nine UMS-branded chapters. The English narration uses the installed Windows Microsoft David voice.

The campus is a stylized academic project inspired by the official [UMS campus directory and tour](https://www.ums.ac.id/lokasi). The video shows the campus, reception, Research Workspace, Dataset Discovery Center, Evidence and Publication Library, Experimental Research Laboratory, Scientific Exhibition and Showcase, Datacenter, and closing arrival view.

## Regeneration and deployment

Open Unity 6000.6.7f1 and use **ResearchTrace > Export UMS Institution Walkthrough** to generate the raw MP4 and exact chapter manifest. The export submits render requests to an offscreen URP camera at a fixed resolution using the [Unity render request API](https://docs.unity3d.com/ScriptReference/Rendering.RenderPipeline.SubmitRenderRequest.html). Run `python scripts/package-ums-walkthrough.py` from the workspace to render the UMS title and caption overlays, verify the complete video stream, and create the poster, WebVTT captions and JSON chapter manifest. Packaging uses Pillow and imageio-ffmpeg.

For hosted Laravel, copy `ResearchTrace-Walkthrough.mp4`, `.jpg`, `.vtt`, and `.json` into `apps/laravel/storage/app/presentation`. Local development detects the files in the Unity build directory. The Windows player is built from **ResearchTrace > Build UMS Phase 6 Preview**.
