using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ResearchTrace.Foundation
{
    internal sealed partial class ReceptionEnvironment
    {
        private Transform root;
        private readonly Material template;
        private readonly Font font;
        private readonly Material signMaterial;
        private readonly Dictionary<string, Material> finishes = new();
        internal readonly List<ResearchStation> Stations = new();
        internal readonly List<CampusAction> CampusActions = new();
        private static readonly Color Linen = new(0.89f, 0.91f, 0.84f);
        private static readonly Color Pine = new(0.08f, 0.19f, 0.15f);
        private static readonly Color Slate = new(0.17f, 0.23f, 0.26f);
        private static readonly Color Mint = new(0.58f, 0.86f, 0.60f);
        private static readonly Color Timber = new(0.59f, 0.38f, 0.22f);

        internal static readonly Vector3 Spawn = new(0, 0.05f, -29f);
        internal static readonly Vector3 ReceptionSpawn = new(0, 0.05f, -9.1f);
        internal static readonly Vector3 MenuEye = new(-5.9f, 2.35f, -8.5f);
        internal static readonly Vector3 MenuTarget = new(1.7f, 2.1f, 8.5f);

        internal ReceptionEnvironment(Transform owner, Material surface)
        {
            root = new GameObject("ResearchTrace Reception").transform;
            root.SetParent(owner, false);
            template = surface;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Shader signShader = Resources.Load<Shader>("WorldSignDepth");
            if (signShader != null)
            {
                signMaterial = new Material(signShader) { mainTexture = font.material.mainTexture };
                Font.textureRebuilt += RefreshSignAtlas;
            }
        }

        internal void Build(bool includeCampus = true)
        {
            Finish("Stone", new Color(0.58f, 0.64f, 0.59f), .19f);
            Finish("Linen", Linen, .18f);
            Finish("Pine", Pine, .25f);
            Finish("Slate", Slate, .27f);
            Finish("Timber", Timber, .28f);
            Finish("Mint light", Mint, .35f, .38f);
            Finish("Panel", new Color(.035f, .09f, .105f), .46f);
            Finish("Sky glazing", new Color(.25f, .45f, .51f), .69f);
            Finish("Seat", new Color(.21f, .38f, .33f), .14f);
            Finish("Leaves", new Color(.25f, .44f, .22f), .2f);
            InitializeUmsIdentity();

            Architecture(includeCampus);
            IdentityAndDirectory();
            Furniture();
            Lighting();
            BuildResearchWing(includeCampus);
            if (includeCampus)
            {
                BuildCampus();
                FurnishReception();
            }
        }

        private void Architecture(bool includeCampus)
        {
            Box("Terrazzo floor", 0, -.18f, 0, 21, .34f, 24, "Stone", true);
            Box("Ceiling soffit", 0, 5.85f, 0, 21, .35f, 24, "Linen");
            Box("North wall center", 0, 2.85f, 11.7f, 11.5f, 5.7f, .38f, "Linen", true);
            Box("North wall west end", -9.625f, 2.85f, 11.7f, 1.75f, 5.7f, .38f, "Linen", true);
            Box("North wall east end", 9.625f, 2.85f, 11.7f, 1.75f, 5.7f, .38f, "Linen", true);
            if (includeCampus)
            {
                foreach (float side in new[] { -1f, 1f })
                    Box("Entry wing wall", side * 6.35f, 2.85f, -11.7f, 8.3f, 5.7f, .38f, "Slate", true);
                Box("Entry header", 0, 4.6f, -11.7f, 4.4f, 2.2f, .38f, "Slate", true);
                Label("CAMPUS EXIT", 0, 3.84f, -11.49f, .24f, Linen, 180);
            }
            else
                Box("Entry wall", 0, 2.85f, -11.7f, 21, 5.7f, .38f, "Slate", true);
            Box("East dividing wall", 10.35f, 2.85f, 0, .36f, 5.7f, 24, "Linen", true);
            Box("West glazing substrate", -10.35f, 2.85f, 0, .36f, 5.7f, 24, "Slate", true);

            for (int bay = 0; bay < 6; bay++)
            {
                float z = -9.3f + bay * 3.5f;
                Box("Window pane", -10.12f, 3, z, .10f, 4.1f, 3.22f, "Sky glazing");
                Box("Window transom", -10.03f, 3.65f, z, .16f, .08f, 3.22f, "Slate");
                Box("Window mullion", -10.03f, 3, z - 1.68f, .18f, 4.2f, .12f, "Slate");
                Box("Window sill", -9.96f, .98f, z, .38f, .10f, 3.35f, "Linen");
            }

            for (int row = 0; row < 5; row++)
            {
                float z = -8.3f + row * 4.15f;
                Box("Crossbeam", 0, 5.42f, z, 20.4f, .28f, .22f, "Slate");
                for (int side = -1; side <= 1; side += 2)
                    Box("Recessed luminaire", side * 4.4f, 5.22f, z, 2.6f, .07f, .32f, "Mint light");
            }

            for (int side = -1; side <= 1; side += 2)
            {
                Box("Wayfinding floor strip", side * 2.55f, .001f, -.9f, .055f, .022f, 16.7f, "Mint light");
                Box("Atrium pier", side * 9.15f, 2.7f, 4.8f, .50f, 5.4f, .55f, "Slate", true);
            }
            for (int i = 0; i < 4; i++)
                Box("Expansion joint", 0, .003f, -7 + i * 4.4f, 20.1f, .011f, .024f, "Slate");

            Passage(-7.25f, "WEST RESEARCH WING");
            Passage(7.25f, "EAST RESEARCH WING");
        }

        private void Passage(float x, string label)
        {
            Box("Portal lintel", x, 4.43f, 11.36f, 3.2f, 2.55f, .31f, "Slate", true);
            Label(label, x, 3.28f, 11.13f, .16f, Linen);
        }

        private void IdentityAndDirectory()
        {
            Box("Identity wall", 0, 2.65f, 11.18f, 8.6f, 4.9f, .24f, "Pine", true);
            Box("Identity light rail", 0, 1.37f, 11.02f, 6.7f, .045f, .035f, "Mint light");
            for (int i = 0; i < 3; i++)
            {
                float height = .23f + i * .14f;
                Box("ResearchTrace mark", -3.17f + i * .25f, 3.35f + height / 2, 11.01f, .13f, height, .07f, "Mint light");
            }
            Label("ResearchTrace", .48f, 3.63f, 11.00f, .66f, Linen);
            UmsPlaque(0, 4.46f, 11.00f, 2.34f);
            Label("RESEARCH & INNOVATION CENTER", 0, 2.88f, 11.00f, .235f, Mint);
            Label("FAKULTAS KOMUNIKASI DAN INFORMATIKA (FKI)", 0, 2.37f, 11.00f, .16f, Linen);
            Label("ACADEMIC STUDENT PROJECT", 0, 1.96f, 11.00f, .16f, Linen);

            Box("Directory frame", 6.45f, 2.03f, 5.7f, 4.8f, 2.8f, .34f, "Slate", true);
            Box("Directory display", 6.45f, 2.03f, 5.49f, 4.54f, 2.54f, .055f, "Panel");
            Label("INSTITUTE DIRECTORY", 6.45f, 3.03f, 5.43f, .23f, Mint);
            Label("YOU ARE HERE  /  RECEPTION", 6.45f, 2.68f, 5.43f, .14f, Linen);
            for (int i = 0; i < 4; i++)
            {
                float x = 4.93f + i * 1.01f;
                Box("Directory station", x, 2.25f, 5.42f, .21f, .21f, .04f, "Mint light");
                if (i < 3) Box("Directory connection", x + .5f, 2.25f, 5.43f, .82f, .024f, .016f, "Mint light");
            }
            Label("PROJECT       DATA       RUN       EVIDENCE", 6.45f, 1.90f, 5.43f, .14f, Linen);
            Label("WEST: Workspace / Data   EAST: Library / Lab / Showcase / Datacenter", 6.45f, 1.23f, 5.43f, .09f, Linen);
            Box("Directory plinth", 6.45f, .37f, 5.78f, 3.7f, .74f, .51f, "Pine", true);

            Box("Entry sign backing", 0, 3.03f, -7.25f, 4.9f, .63f, .11f, "Pine");
            Label("RECEPTION", 0, 3.02f, -7.34f, .27f, Linen);
        }

        private void Furniture()
        {
            Box("Reception desk base", -3.95f, .53f, 1.4f, 4.9f, 1.06f, 1.60f, "Pine", true);
            Box("Reception counter", -3.95f, 1.08f, 1.4f, 5.17f, .14f, 1.81f, "Linen");
            for (int strip = 0; strip < 17; strip++)
                Box("Timber desk slat", -6.24f + strip * .285f, .55f, .572f, .135f, .86f, .07f, "Timber");
            Box("Desk accent rail", -3.95f, .23f, .51f, 4.6f, .035f, .045f, "Mint light");
            Label("INFORMATION", -3.95f, .72f, .495f, .20f, Linen);
            Box("Terminal foot", -4.72f, 1.18f, 1.49f, .55f, .04f, .36f, "Slate");
            Box("Terminal upright", -4.72f, 1.32f, 1.53f, .08f, .27f, .07f, "Slate");
            Box("Reception terminal", -4.72f, 1.54f, 1.50f, .90f, .46f, .11f, "Panel");
            Box("Guest tablet", -2.76f, 1.20f, .95f, .46f, .06f, .31f, "Slate");

            for (int i = 0; i < 2; i++)
            {
                float z = -5.0f + i * 2.2f;
                Box("Visitor bench frame", 6.75f, .22f, z, 3.48f, .42f, 1.06f, "Timber", true);
                Box("Visitor bench cushion", 6.75f, .50f, z, 3.38f, .19f, 1.02f, "Seat");
                Box("Visitor bench back", 6.75f, .76f, z + .48f, 3.38f, .47f, .17f, "Seat");
            }
            Box("Visitor side table", 8.95f, .45f, -3.9f, .78f, .9f, .78f, "Linen", true);
            Planter(-8.2f, -6.2f);
            Planter(-8.2f, 2.75f);
            Planter(8.2f, 8.4f);
        }

        private void Planter(float x, float z)
        {
            Box("Planter vessel", x, .41f, z, .83f, .82f, .83f, "Slate", true);
            Box("Planter rim", x, .82f, z, .93f, .10f, .93f, "Linen");
            Box("Plant stem", x, 1.16f, z, .08f, .68f, .08f, "Timber");
            for (int i = 0; i < 7; i++)
            {
                float angle = i * Mathf.PI * .29f;
                GameObject leaf = Primitive("Plant leaf", PrimitiveType.Sphere,
                    new Vector3(x + Mathf.Sin(angle) * .23f, 1.18f + i * .075f, z + Mathf.Cos(angle) * .23f),
                    new Vector3(.46f, .10f, .22f), "Leaves", false);
                leaf.transform.rotation = Quaternion.Euler(15, i * 52, 21);
            }
        }

        private void Lighting()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.66f, .73f, .72f);
            RenderSettings.reflectionIntensity = .40f;
            Light daylight = new GameObject("Atrium daylight").AddComponent<Light>();
            daylight.transform.SetParent(root, false);
            daylight.type = LightType.Directional;
            daylight.color = new Color(.80f, .91f, 1f);
            daylight.intensity = 1.05f;
            daylight.shadows = LightShadows.None;
            daylight.transform.rotation = Quaternion.Euler(45, -37, 0);
            Lamp(-4.3f, 4.9f, -.5f, 11, 1.75f, new Color(1f, .87f, .70f));
            Lamp(0f, 4.9f, 8.8f, 9, 1.4f, new Color(.78f, 1f, .93f));
            Lamp(6.4f, 4.9f, 1.8f, 10, 1.2f, new Color(.9f, .96f, 1f));
        }

        private void Lamp(float x, float y, float z, float range, float intensity, Color color)
        {
            Light light = new GameObject("Recessed light").AddComponent<Light>();
            light.transform.SetParent(root, false);
            light.transform.localPosition = new Vector3(x, y, z);
            light.type = LightType.Point;
            light.range = range;
            light.intensity = intensity;
            light.color = color;
        }

        private void Finish(string name, Color color, float smoothness, float emission = 0)
        {
            Material material = new(template) { name = name };
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", smoothness);
            if (emission > 0)
                material.SetColor("_EmissionColor", color * emission);
            finishes.Add(name, material);
        }

        internal void ReleaseMaterials()
        {
            if (signMaterial != null)
            {
                Font.textureRebuilt -= RefreshSignAtlas;
                UnityEngine.Object.Destroy(signMaterial);
            }
            foreach (Material material in finishes.Values)
                UnityEngine.Object.Destroy(material);
            finishes.Clear();
        }

        private void RefreshSignAtlas(Font rebuilt)
        {
            if (rebuilt == font) signMaterial.mainTexture = font.material.mainTexture;
        }

        private void Box(string name, float x, float y, float z, float width, float height, float depth, string finish, bool solid = false)
            => Primitive(name, PrimitiveType.Cube, new Vector3(x, y, z), new Vector3(width, height, depth), finish, solid);

        private GameObject Primitive(string name, PrimitiveType type, Vector3 position, Vector3 size, string finish, bool solid)
        {
            GameObject item = GameObject.CreatePrimitive(type);
            item.name = name;
            item.transform.SetParent(root, false);
            item.transform.localPosition = position;
            item.transform.localScale = size;
            item.GetComponent<Renderer>().sharedMaterial = finishes[finish];
            if (!solid)
            {
                item.GetComponent<Collider>().enabled = false;
            }
            return item;
        }

        private void Label(string value, float x, float y, float z, float size, Color color, float rotation = 0)
        {
            GameObject item = new("Sign " + value);
            item.transform.SetParent(root, false);
            item.transform.localPosition = new Vector3(x, y, z);
            item.transform.localRotation = Quaternion.Euler(0, rotation, 0);
            TextMesh sign = item.AddComponent<TextMesh>();
            sign.font = font;
            sign.text = value;
            sign.fontSize = 72;
            sign.characterSize = size / 7.2f;
            sign.anchor = TextAnchor.MiddleCenter;
            sign.alignment = TextAlignment.Center;
            sign.color = color;
            item.GetComponent<MeshRenderer>().sharedMaterial = signMaterial ?? font.material;
        }
    }
}
