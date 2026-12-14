using System;
using System.Linq;
using ResearchTrace;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ResearchTraceSceneBuilder
{
    private const string Output = "Assets/Generated";
    private static readonly Color Green = new(0.23f, 0.56f, 0.41f);
    private static readonly Color Blue = new(0.22f, 0.53f, 0.67f);
    private static readonly Color Gold = new(0.87f, 0.65f, 0.24f);

    [MenuItem("ResearchTrace/Generate starter scenes")]
    public static void Generate()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        StudyFixture study = StudyFixture.Load();
        int count = study.dataset.observations.Count(value => value > study.run.threshold);
        if (count != study.run.reported_count)
            throw new InvalidOperationException("The example result disagrees with its input observations.");

        if (!AssetDatabase.IsValidFolder(Output)) AssetDatabase.CreateFolder("Assets", "Generated");
        StudyPresentation presentation = StudyPresentation.Load(study);
        BuildLab(study, presentation);
        BuildSequence(study, presentation);
        AssetDatabase.SaveAssets();
        Debug.Log("ResearchTrace verified fixture and generated VirtualLab and EvidenceInMotion.");
    }

    private static void BuildLab(StudyFixture study, StudyPresentation presentation)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Camera camera = CreateStage();
        Block("Back wall", PrimitiveType.Cube, new Vector3(0, 2, -3), new Vector3(14, 4, 0.18f), Material("Wall", new Color(0.83f, 0.88f, 0.84f)));
        Block("Left wall", PrimitiveType.Cube, new Vector3(-7, 2, 1), new Vector3(0.18f, 4, 8), Material("Wall", Color.white));
        Block("Right wall", PrimitiveType.Cube, new Vector3(7, 2, 1), new Vector3(0.18f, 4, 8), Material("Wall", Color.white));
        string[] names = presentation.stations.Select(station => station.model).ToArray();
        Material[] colors = { Material("Green", Green), Material("Blue", Blue), Material("Gold", Gold), Material("Green", Green) };
        var stations = new Transform[names.Length];
        for (int index = 0; index < names.Length; index++)
        {
            StudyPresentation.Station station = presentation.stations[index];
            Vector3 point = new(station.x, 0f, station.z);
            GameObject desk = Block(names[index], PrimitiveType.Cube, point + Vector3.up * 0.5f, new Vector3(2.2f, 1f, 1.5f), colors[index]);
            stations[index] = desk.transform;
            Block(names[index] + " marker", PrimitiveType.Sphere, point + Vector3.up * 1.4f, Vector3.one * 0.55f, colors[index]);
        }
        StudyPresentation.Station dataset = presentation.stations[1];
        for (int index = 0; index < study.dataset.observations.Length; index++)
        {
            float height = study.dataset.observations[index] * 0.13f;
            Block("Dataset bar " + study.dataset.observations[index], PrimitiveType.Cube,
                new Vector3(dataset.x - 0.78f + index * 0.45f, 1f + height / 2f, dataset.z + 0.44f), new Vector3(0.28f, height, 0.28f), colors[2]);
        }
        LabTour tour = new GameObject("Station tour").AddComponent<LabTour>();
        tour.viewCamera = camera.transform;
        tour.stations = stations;
        Save(scene, "VirtualLab");
    }

    private static void BuildSequence(StudyFixture study, StudyPresentation presentation)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Camera camera = CreateStage();
        camera.transform.position = new Vector3(presentation.cameraStart, 4f, 8f);
        camera.transform.LookAt(Vector3.zero);
        Block("Presentation surface", PrimitiveType.Cube, new Vector3(0, 0.2f, 0), new Vector3(10, 0.4f, 3), Material("Wall", Color.white));

        GameObject rig = new("Sequence");
        camera.transform.SetParent(rig.transform, true);
        GameObject marker = Block("Evidence marker", PrimitiveType.Sphere, new Vector3(presentation.stations[0].marker, 1.6f, -0.7f), Vector3.one * 0.55f, Material("Gold", Gold));
        marker.transform.SetParent(rig.transform, true);

        for (int index = 0; index < study.dataset.observations.Length; index++)
        {
            int value = study.dataset.observations[index];
            float height = value * 0.22f;
            Material color = value > study.run.threshold ? Material("Gold", Gold) : Material("Blue", Blue);
            Block("Observation " + value, PrimitiveType.Cube,
                new Vector3(-2.4f + index * 1.6f, 0.4f + height / 2f, 0), new Vector3(0.56f, height, 0.56f), color);
        }
        var clip = new AnimationClip { name = "EvidenceSequence", legacy = true, frameRate = 30, wrapMode = WrapMode.ClampForever };
        Keyframe[] markerKeys = presentation.stations.Select(station => new Keyframe(station.time, station.marker))
            .Append(new Keyframe(presentation.duration, presentation.markerEnd)).ToArray();
        clip.SetCurve(marker.name, typeof(Transform), "localPosition.x", new AnimationCurve(markerKeys));
        clip.SetCurve(camera.name, typeof(Transform), "localPosition.x",
            AnimationCurve.EaseInOut(0f, presentation.cameraStart, presentation.duration, presentation.cameraEnd));
        string path = Output + "/EvidenceSequence.anim";
        AnimationClip saved = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (saved == null)
        {
            AssetDatabase.CreateAsset(clip, path);
            saved = clip;
        }
        else
        {
            EditorUtility.CopySerialized(clip, saved);
            EditorUtility.SetDirty(saved);
            UnityEngine.Object.DestroyImmediate(clip);
        }

        Animation player = rig.AddComponent<Animation>();
        player.AddClip(saved, saved.name);
        player.clip = saved;
        player.playAutomatically = true;
        rig.AddComponent<SequencePreview>().sequence = player;
        Save(scene, "EvidenceInMotion");
    }

    private static Camera CreateStage()
    {
        Camera camera = new GameObject("Research Camera").AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.15f, 0.23f, 0.22f);
        camera.transform.position = new Vector3(0, 4, 8);
        camera.transform.LookAt(Vector3.zero);
        Light light = new GameObject("Key light").AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.4f;
        light.transform.rotation = Quaternion.Euler(46, -30, 0);
        RenderSettings.ambientLight = new Color(0.46f, 0.51f, 0.48f);
        Block("Floor", PrimitiveType.Cube, new Vector3(0, -0.15f, 1), new Vector3(14, 0.3f, 10), Material("Floor", new Color(0.20f, 0.28f, 0.27f)));
        return camera;
    }

    private static GameObject Block(string name, PrimitiveType shape, Vector3 position, Vector3 size, Material material)
    {
        GameObject item = GameObject.CreatePrimitive(shape);
        item.name = name;
        item.transform.position = position;
        item.transform.localScale = size;
        item.GetComponent<Renderer>().sharedMaterial = material;
        return item;
    }

    private static Material Material(string name, Color color)
    {
        string path = Output + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;
        material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static void Save(Scene scene, string name)
    {
        if (!EditorSceneManager.SaveScene(scene, Output + "/" + name + ".unity"))
            throw new InvalidOperationException("Could not save " + name);
    }
}