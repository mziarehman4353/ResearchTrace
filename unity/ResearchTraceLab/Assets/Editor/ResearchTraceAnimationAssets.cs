using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class ResearchTraceAnimationAssets
{
    internal const string VerifyDeploymentKey = "ResearchTrace.VerifyAssetDeployment";

    public static void VerifyInPlayMode()
    {
        Validate();
        SessionState.SetBool(VerifyDeploymentKey, true);
        ResearchTracePhaseTwo.VerifyInPlayMode();
    }

    internal static void CheckWorldPlacement()
    {
        foreach (string name in new[] { "ResearchAssistant", "ServerRack", "ScientificTerminal",
            "AirMonitor", "ParticulateSampler", "WaterCooler" })
        {
            GameObject instance = GameObject.Find(name);
            if (instance == null || instance.GetComponentInChildren<Animation>() == null)
                throw new InvalidOperationException($"{name} was not placed with its animation in the institution.");
        }
        Debug.Log("ResearchTrace Blender deployment passed: the six room asset types are present in the running institution.");
    }

    [MenuItem("ResearchTrace/Validate Blender animation assets")]
    public static void Validate()
    {
        Check("ResearchAssistant", "Idle", "Walk", "Turn", "Workstation");
        Check("ServerRack", "Cooling");
        Check("ScientificTerminal", "DisplaySurvey");
        Check("ResearchVisitor", "Idle", "Walk", "Turn", "Reach", "Sit", "Seated", "Stand", "Drink");
        Check("AirMonitor", "InletCheck");
        Check("ParticulateSampler", "OpenHatch");
        Check("WaterCooler", "PressTap");
        Debug.Log("ResearchTrace Blender assets passed: skinned meshes, URP materials, scale, and seventeen animation clips.");
    }

    private static void Check(string name, params string[] expected)
    {
        const string root = "Assets/ResearchTrace/Shared/Resources/ResearchAssets/";
        string path = root + name + ".fbx";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null)
            throw new InvalidOperationException($"Missing {name}.fbx.");

        var meshes = prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        if (meshes.Length == 0 || meshes.Any(mesh => mesh.bones.Length == 0 || mesh.sharedMesh.uv.Length == 0))
            throw new InvalidOperationException($"{name} needs skinned meshes with UVs and bones.");
        if (meshes.SelectMany(mesh => mesh.sharedMaterials).Any(material => material == null ||
            !material.shader.name.StartsWith("Universal Render Pipeline/", StringComparison.Ordinal)))
            throw new InvalidOperationException($"{name} has an incompatible material.");
        var bounds = meshes[0].bounds;
        foreach (var mesh in meshes) bounds.Encapsulate(mesh.bounds);
        if (bounds.size.y is < 1f or > 2.5f)
            throw new InvalidOperationException($"{name} imported at an unexpected height of {bounds.size.y:F2} m.");

        var clips = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Where(clip => !clip.name.StartsWith("__preview__")).ToArray();
        foreach (string take in expected)
        {
            var clip = clips.FirstOrDefault(clip => clip.name == take || clip.name.EndsWith("|" + take, StringComparison.Ordinal));
            if (clip == null || !clip.legacy || clip.length <= 0)
                throw new InvalidOperationException($"{name} is missing animation {take}. Imported clips: {string.Join(", ", clips.Select(c => c.name))}");
        }
    }
}
