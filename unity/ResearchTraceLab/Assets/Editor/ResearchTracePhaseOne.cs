using System;
using System.IO;
using System.Linq;
using ResearchTrace.Foundation;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class ResearchTracePhaseOne
{
    private const string Entry = "Assets/ResearchTrace/Menu/ResearchTrace.unity";

    [MenuItem("ResearchTrace/Open Phase 1")]
    public static void Open()
    {
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            EditorSceneManager.OpenScene(Entry);
    }

    [MenuItem("ResearchTrace/Validate Phase 1 Configuration")]
    public static void Validate()
    {
        if (GraphicsSettings.defaultRenderPipeline == null ||
            !GraphicsSettings.defaultRenderPipeline.GetType().Name.Contains("UniversalRenderPipeline"))
            throw new InvalidOperationException("The project must use its Universal Render Pipeline settings.");

        var entry = EditorBuildSettings.scenes.FirstOrDefault(scene => scene.enabled);
        if (entry == null || entry.path != Entry)
            throw new InvalidOperationException("The ResearchTrace menu must be the first enabled scene.");

        var material = Resources.Load<Material>("ReceptionSurface");
        if (material == null || material.shader.name != "Universal Render Pipeline/Lit")
            throw new InvalidOperationException("The shared reception surface or its URP shader is missing.");

        var scene = EditorSceneManager.GetSceneByPath(Entry);
        bool openedForCheck = !scene.isLoaded;
        if (openedForCheck) scene = EditorSceneManager.OpenScene(Entry, OpenSceneMode.Additive);
        try
        {
            var entryComponents = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<ReceptionApp>()).ToArray();
            if (entryComponents.Length != 1 || !entryComponents[0].enabled || !entryComponents[0].gameObject.activeInHierarchy)
                throw new InvalidOperationException("The scene must have one active ResearchTrace entry component.");
        }
        finally
        {
            if (openedForCheck) EditorSceneManager.CloseScene(scene, true);
        }
        Debug.Log("ResearchTrace Phase 1 entry, material, URP and scene order passed validation.");
    }

    [MenuItem("ResearchTrace/Build Phase 1 Windows Development Player")]
    public static void BuildWindows()
    {
        Validate();
        const string output = "Builds/Phase1/ResearchTrace.exe";
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { Entry },
            locationPathName = output,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.Development,
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException("The ResearchTrace development build failed: " + report.summary.result);

        Debug.Log("ResearchTrace development player created at " + output);
    }
}
