using System;
using System.IO;
using System.Linq;
using ResearchTrace.Foundation;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ResearchTracePhaseSix
{
    private static readonly string[] Scenes = { ResearchTraceScenes.World, ResearchTraceScenes.Film };

    [MenuItem("ResearchTrace/Validate Integrated Application")]
    public static void Validate()
    {
        ResearchTracePhaseOne.Validate();
        AirQualityStudy.ValidateBundled();
        if (!EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).SequenceEqual(Scenes))
            throw new InvalidOperationException("Enable the world and film scenes in that order.");

        var narration = Resources.Load<TextAsset>("Film/Narration");
        if (narration == null || narration.text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length != 7)
            throw new InvalidOperationException("The film requires seven narration lines.");
        for (int chapter = 1; chapter <= 7; chapter++)
        {
            var clip = Resources.Load<AudioClip>($"Film/Voice{chapter}");
            if (clip == null || clip.samples <= 0 || clip.loadType != AudioClipLoadType.DecompressOnLoad)
                throw new InvalidOperationException($"Chapter {chapter} needs a nonempty, decompressed narration clip.");
        }
        var walkthrough = Resources.Load<TextAsset>("Film/Walkthrough/Narration");
        if (walkthrough == null || walkthrough.text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length != 9)
            throw new InvalidOperationException("The institutional walkthrough requires nine narration chapters.");
        for (int chapter = 1; chapter <= 9; chapter++)
        {
            var clip = Resources.Load<AudioClip>($"Film/Walkthrough/Voice{chapter}");
            if (clip == null || clip.samples <= 0 || clip.loadType != AudioClipLoadType.DecompressOnLoad)
                throw new InvalidOperationException($"Walkthrough chapter {chapter} needs a nonempty narration clip.");
        }

        var scene = EditorSceneManager.GetSceneByPath(ResearchTraceScenes.Film);
        bool openedForCheck = !scene.isLoaded;
        if (openedForCheck) scene = EditorSceneManager.OpenScene(ResearchTraceScenes.Film, OpenSceneMode.Additive);
        try
        {
            var films = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<ResearchTraceFilm>()).ToArray();
            if (films.Length != 1 || !films[0].isActiveAndEnabled)
                throw new InvalidOperationException("The film scene needs exactly one active film component.");
        }
        finally
        {
            if (openedForCheck) EditorSceneManager.CloseScene(scene, true);
        }
        Debug.Log("ResearchTrace Phase 6 integrated configuration passed.");
    }

    [MenuItem("ResearchTrace/Build Integrated Windows Development Player")]
    public static void BuildWindows() => Build("Builds/Phase6/ResearchTrace.exe", BuildOptions.Development);

    [MenuItem("ResearchTrace/Build Integration Phase 6 Windows Player")]
    public static void BuildIntegrationWindows()
    {
        ResearchTraceAnimationAssets.Validate();
        Build("Builds/IntegrationPhase6/Windows/ResearchTrace.exe", BuildOptions.Development);
    }

    [MenuItem("ResearchTrace/Build Phase 7 Windows Release")]
    public static void BuildRelease() => Build("Builds/Phase7/Windows/ResearchTrace.exe", BuildOptions.None);

    [MenuItem("ResearchTrace/Build Integration Phase 7 Windows Release")]
    public static void BuildIntegrationRelease()
    {
        ResearchTraceAnimationAssets.Validate();
        Build("Builds/IntegrationPhase7/Windows/ResearchTrace.exe", BuildOptions.None);
    }

    [MenuItem("ResearchTrace/Build Presentation Windows Release")]
    public static void BuildPresentationRelease()
    {
        ResearchTraceAnimationAssets.Validate();
        Build("Builds/Presentation/Windows/ResearchTrace.exe", BuildOptions.None);
    }

    [MenuItem("ResearchTrace/Build Campus Phase 1 Preview")]
    public static void BuildCampusPreview()
    {
        ResearchTraceAnimationAssets.Validate();
        Build("Builds/CampusPhase1/Windows/ResearchTrace.exe", BuildOptions.None);
    }

    [MenuItem("ResearchTrace/Build Campus Phase 2 Preview")]
    public static void BuildVisitorPreview()
    {
        ResearchTraceAnimationAssets.Validate();
        Build("Builds/CampusPhase2/Windows/ResearchTrace.exe", BuildOptions.None);
    }

    [MenuItem("ResearchTrace/Build Campus Phase 3 Preview")]
    public static void BuildFurnishedPreview()
    {
        ResearchTraceAnimationAssets.Validate();
        Build("Builds/CampusPhase3/Preview/ResearchTrace.exe", BuildOptions.None);
    }

    [MenuItem("ResearchTrace/Build Campus Phase 4 Preview")]
    public static void BuildInteractivePreview()
    {
        ResearchTraceAnimationAssets.Validate();
        Build("Builds/CampusPhase4/Preview/ResearchTrace.exe", BuildOptions.None);
    }

    [MenuItem("ResearchTrace/Build Campus Phase 6 Release")]
    public static void BuildCampusRelease()
    {
        ResearchTraceAnimationAssets.Validate();
        Build("Builds/CampusPhase6/Windows/ResearchTrace.exe", BuildOptions.None);
    }

    [MenuItem("ResearchTrace/Build UMS Phase 1 Preview")]
    public static void BuildUmsPreview()
    {
        ResearchTraceAnimationAssets.Validate();
        Build("Builds/UMSPhase1/Windows/ResearchTrace.exe", BuildOptions.None);
    }

    [MenuItem("ResearchTrace/Build UMS Phase 2 Preview")]
    public static void BuildUmsCampusPreview()
    {
        ResearchTraceAnimationAssets.Validate();
        Build("Builds/UMSPhase2/Windows/ResearchTrace.exe", BuildOptions.None);
    }

    [MenuItem("ResearchTrace/Build UMS Phase 3 Preview")]
    public static void BuildUmsSamplesPreview()
    {
        ResearchTraceAnimationAssets.Validate();
        Build("Builds/UMSPhase3/Windows/ResearchTrace.exe", BuildOptions.None);
    }

    [MenuItem("ResearchTrace/Build UMS Phase 6 Preview")]
    public static void BuildUmsWalkthroughPreview()
    {
        ResearchTraceAnimationAssets.Validate();
        Build("Builds/UMSPhase6/Windows/ResearchTrace.exe", BuildOptions.None);
    }

    [MenuItem("ResearchTrace/Build UMS Phase 7 Preview")]
    public static void BuildUmsPresentationPreview()
    {
        ResearchTraceAnimationAssets.Validate();
        Build("Builds/UMSPhase7/Windows/ResearchTrace.exe", BuildOptions.None);
    }

    private static void Build(string output, BuildOptions options)
    {
        Validate();
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = Scenes,
            locationPathName = output,
            target = BuildTarget.StandaloneWindows64,
            options = options
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException($"Integrated Windows build {report.summary.result}.");
        Debug.Log($"ResearchTrace player created at {output}");
    }
}
