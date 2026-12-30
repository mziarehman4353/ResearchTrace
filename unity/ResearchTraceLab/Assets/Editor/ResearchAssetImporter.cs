using UnityEditor;
using UnityEngine;

public sealed class ResearchAssetImporter : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/ResearchTrace/Shared/Resources/UMS/") || !assetPath.EndsWith(".png")) return;
        var importer = (TextureImporter)assetImporter;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
    }
    private bool IsResearchAsset => assetPath.StartsWith("Assets/ResearchTrace/Shared/Resources/ResearchAssets/")
        && assetPath.EndsWith(".fbx");

    private void OnPreprocessModel()
    {
        if (!IsResearchAsset) return;
        var importer = (ModelImporter)assetImporter;
        importer.animationType = ModelImporterAnimationType.Legacy;
        importer.importAnimation = true;
        importer.importCameras = false;
        importer.importLights = false;
        var clips = importer.defaultClipAnimations;
        foreach (var clip in clips)
        {
            string take = clip.takeName;
            clip.name = take.Substring(take.LastIndexOf('|') + 1);
            clip.loopTime = clip.name is "Idle" or "Walk" or "Cooling" or "DisplaySurvey";
        }
        if (clips.Length > 0)
            importer.clipAnimations = clips;
    }

    private void OnPostprocessMaterial(Material material)
    {
        if (!IsResearchAsset) return;
        Color tint = material.color;
        Texture texture = material.mainTexture;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) return;
        material.shader = shader;
        material.SetColor("_BaseColor", tint);
        if (texture != null) material.SetTexture("_BaseMap", texture);
        if (material.name == "UMSEmblem")
        {
            var emblem = Resources.Load<Texture2D>("UMS/ums-emblem");
            if (emblem != null) material.SetTexture("_BaseMap", emblem);
            material.SetColor("_BaseColor", Color.white);
            material.SetFloat("_AlphaClip", 1);
            material.SetFloat("_Cutoff", .4f);
            material.EnableKeyword("_ALPHATEST_ON");
            material.renderQueue = 2450;
        }
        material.SetFloat("_Smoothness", .38f);
    }
}
