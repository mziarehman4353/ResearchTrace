using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ResearchTrace.Foundation
{
    public sealed partial class ResearchTraceFilm
    {
        private static readonly Color Ivory = new(.87f, .96f, .90f);
        private static readonly Color Mint = new(.39f, .84f, .62f);
        private static readonly Color Sky = new(.38f, .66f, .90f);
        private static readonly Color Amber = new(.94f, .66f, .32f);
        private static readonly Color Pine = new(.09f, .22f, .18f);
        private static readonly Color Slate = new(.04f, .10f, .13f);
        private readonly GameObject[] sets = new GameObject[7];
        private readonly Transform[] fragments = new Transform[5];
        private readonly Vector3[] fragmentPositions = new Vector3[5];
        private readonly Transform[] networkNodes = new Transform[5];
        private readonly GameObject[] networkLinks = new GameObject[4];
        private readonly Transform[] bars = new Transform[4];
        private readonly Transform[] closingNodes = new Transform[5];
        private readonly Transform[] introductionNodes = new Transform[3];
        private Material filmSurface;
        private readonly Dictionary<(Color, float), Material> setMaterials = new();
        private ReceptionEnvironment institute;
        private ResearchAssetMotion campusVisitor;
        private Font filmFont;
        private Transform activeSet;
        private int visibleSet = -1;

        private void BuildSets(Material surface)
        {
            filmSurface = surface;
            filmFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            for (int i = 0; i < sets.Length; i++)
            {
                sets[i] = new GameObject(Titles[i]);
                activeSet = sets[i].transform;
                activeSet.SetParent(transform, false);
                if (i == 5)
                {
                    institute = new ReceptionEnvironment(activeSet, surface);
                    institute.Build();
                    campusVisitor = ResearchAssetMotion.Place(activeSet, "ResearchVisitor", new Vector3(0, 0, -22), 0, "Idle");
                }
                else
                    StudioStage();

                switch (i)
                {
                    case 0: FragmentedSet(); break;
                    case 1: ChallengeSet(); break;
                    case 2: IntroductionSet(); break;
                    case 3: NetworkSet(); break;
                    case 4: ResultsSet(); break;
                    case 6: ClosingSet(); break;
                }
                sets[i].SetActive(false);
            }
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.49f, .57f, .56f);
        }

        private void StudioStage()
        {
            Piece(activeSet, "Studio deck", new Vector3(0, -.13f, 0), new Vector3(21, .25f, 11), Slate);
            for (int i = -5; i <= 5; i++)
                Piece(activeSet, "Grid inlay", new Vector3(i * 1.35f, .003f, 0), new Vector3(.014f, .008f, 9), Pine, .25f);
            for (int i = -4; i <= 4; i++)
                Piece(activeSet, "Grid inlay", new Vector3(0, .004f, i), new Vector3(14, .008f, .014f), Pine, .25f);
            var light = new GameObject("Studio key light").AddComponent<Light>();
            light.transform.SetParent(activeSet, false);
            light.transform.rotation = Quaternion.Euler(39, -27, 0);
            light.type = LightType.Directional;
            light.color = new Color(.73f, .91f, 1);
            light.intensity = 1.0f;
        }

        private void FragmentedSet()
        {
            fragments[0] = Card("Publication", "Paper and abstract", new Vector3(-4.6f, 3.35f, 1.1f), Sky);
            fragments[1] = Card("Dataset", "Observation table", new Vector3(-2.36f, 1.4f, -.65f), Mint);
            fragments[2] = Card("Field notes", "Study notebook", new Vector3(.1f, 3.5f, 1.2f), Amber);
            fragments[3] = Card("Claim", "Reported finding", new Vector3(2.4f, 1.48f, -.4f), Sky);
            fragments[4] = Card("Experiment", "Results spreadsheet", new Vector3(4.5f, 3.25f, .8f), Mint);
            for (int i = 0; i < fragments.Length; i++) fragmentPositions[i] = fragments[i].localPosition;
        }

        private void ChallengeSet()
        {
            Card("DATASET", "Source unknown", new Vector3(-3.45f, 2.55f, 0), Amber);
            Card("CLAIM", "Evidence link missing", new Vector3(0, 2.55f, 0), Amber);
            Card("RESULT", "Configuration missing", new Vector3(3.45f, 2.55f, 0), Amber);
            Text(activeSet, "Where did this result come from?", new Vector3(0, 1.13f, 0), .34f, Ivory);
        }

        private void IntroductionSet()
        {
            Brand(new Vector3(0, 2.82f, .6f));
            introductionNodes[0] = Card("Project", "Research question", new Vector3(-3.24f, 1.15f, .6f), Mint);
            introductionNodes[1] = Card("Evidence", "Sources and claims", new Vector3(0, 1.15f, .6f), Sky);
            introductionNodes[2] = Card("Experiment", "Method and result", new Vector3(3.24f, 1.15f, .6f), Amber);
        }

        private void NetworkSet()
        {
            Vector3 center = new Vector3(0, 2.62f, .36f);
            Vector3[] places = { center, new(-3.65f, 3.82f, .36f), new(3.65f, 3.82f, .36f),
                new(-3.65f, 1.32f, .36f), new(3.65f, 1.32f, .36f) };
            networkNodes[0] = Card("PROJECT", "Air quality prediction", places[0], Mint);
            networkNodes[1] = Card("DATASET", "RT-DATA-001", places[1], Sky);
            networkNodes[2] = Card("PUBLICATION", "RT-PUB-001", places[2], Sky);
            networkNodes[3] = Card("CLAIM", "RT-CLAIM-001", places[3], Amber);
            networkNodes[4] = Card("EXPERIMENT", "RT-RUN-001", places[4], Mint);
            for (int i = 0; i < networkLinks.Length; i++)
                networkLinks[i] = Link(center + Vector3.forward * .18f, places[i + 1] + Vector3.forward * .18f);
        }

        private void ResultsSet()
        {
            Text(activeSet, "HMM and persistence baseline", new Vector3(0, 5.15f, .55f), .48f, Ivory);
            Text(activeSet, "Same 70 held-out synthetic days   /   Seed 42", new Vector3(0, 4.59f, .55f), .28f, Mint);
            Text(activeSet, "ACCURACY", new Vector3(-2.24f, .37f, .52f), .28f, Ivory);
            Text(activeSet, "MACRO F1", new Vector3(2.24f, .37f, .52f), .28f, Ivory);
            Text(activeSet, "Mint: HMM     Blue: persistence", new Vector3(0, .08f, .5f), .23f, Ivory);
            for (int i = 0; i < bars.Length; i++)
            {
                float x = i < 2 ? -2.76f + 1.05f * i : 1.71f + 1.05f * (i - 2);
                bars[i] = Piece(activeSet, "Metric column", new Vector3(x, .6f, 1), new Vector3(.72f, 1, .65f),
                    i % 2 == 0 ? Mint : Sky, .22f);
                float score = Score(i);
                Text(activeSet, score.ToString("P0"), new Vector3(x, .65f + score * 3.8f + .23f, .62f), .31f, Ivory);
            }
        }

        private void ClosingSet()
        {
            Brand(new Vector3(0, 3.0f, 0));
            string[] words = { "Project", "Data", "Publication", "Claim", "Experiment" };
            for (int i = 0; i < closingNodes.Length; i++)
                closingNodes[i] = Card(words[i], "", new Vector3((i - 2) * 2.6f, 1.3f, .4f), i % 2 == 0 ? Mint : Sky);
        }

        private void Brand(Vector3 center)
        {
            Piece(activeSet, "Brand panel", center, new Vector3(8.9f, 2.3f, .16f), Pine);
            Text(activeSet, "ResearchTrace", center + new Vector3(.42f, .28f, -.10f), .74f, Ivory);
            Text(activeSet, "Explore. Investigate. Reproduce.", center + new Vector3(0, -.56f, -.10f), .34f, Mint);
            for (int i = 0; i < 3; i++)
                Piece(activeSet, "ResearchTrace mark", center + new Vector3(-3.72f + i * .24f, .20f + i * .09f, -.12f),
                    new Vector3(.13f, .38f + i * .18f, .06f), Mint, .5f);
        }

        private Transform Card(string title, string detail, Vector3 at, Color accent)
        {
            var card = new GameObject(title).transform;
            card.SetParent(activeSet, false);
            card.localPosition = at;
            Piece(card, "Card backing", Vector3.zero, new Vector3(2.52f, 1.34f, .13f), Pine);
            Piece(card, "Accent strip", new Vector3(0, .60f, -.08f), new Vector3(2.35f, .04f, .04f), accent, .42f);
            Text(card, title, new Vector3(0, .18f, -.08f), .29f, Ivory);
            if (detail.Length > 0) Text(card, detail, new Vector3(0, -.25f, -.08f), .20f, accent);
            return card;
        }

        private GameObject Link(Vector3 from, Vector3 to)
        {
            Vector3 delta = to - from;
            Transform line = Piece(activeSet, "Relationship", (from + to) / 2, new Vector3(.047f, .047f, delta.magnitude),
                Mint, .64f);
            line.localRotation = Quaternion.LookRotation(delta);
            return line.gameObject;
        }

        private Transform Piece(Transform parent, string label, Vector3 at, Vector3 size, Color color, float emission = 0)
        {
            GameObject piece = GameObject.CreatePrimitive(PrimitiveType.Cube);
            piece.name = label;
            piece.transform.SetParent(parent, false);
            piece.transform.localPosition = at;
            piece.transform.localScale = size;
            piece.GetComponent<Collider>().enabled = false;
            var finish = (color, emission);
            if (!setMaterials.TryGetValue(finish, out Material material))
            {
                material = new Material(filmSurface);
                material.SetColor("_BaseColor", color);
                material.SetFloat("_Smoothness", .25f);
                material.SetColor("_EmissionColor", color * emission);
                setMaterials.Add(finish, material);
            }
            piece.GetComponent<Renderer>().sharedMaterial = material;
            return piece.transform;
        }

        private void Text(Transform parent, string value, Vector3 at, float size, Color color)
        {
            var label = new GameObject(value).AddComponent<TextMesh>();
            label.transform.SetParent(parent, false);
            label.transform.localPosition = at;
            label.font = filmFont;
            label.fontSize = 72;
            label.characterSize = size / 7.2f;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.text = value;
            label.color = color;
            label.GetComponent<MeshRenderer>().sharedMaterial = filmFont.material;
        }

        private void PresentShot()
        {
            if (walkthrough)
            {
                PresentWalkthroughShot();
                return;
            }
            if (visibleSet != chapter)
            {
                if (visibleSet >= 0) sets[visibleSet].SetActive(false);
                sets[chapter].SetActive(true);
                visibleSet = chapter;
                filmCamera.backgroundColor = chapter == 5 ? ReceptionEnvironment.CampusSky : new Color(.022f, .047f, .045f);
            }
            float local = elapsed - chapterStart[chapter];
            float length = chapterStart[chapter + 1] - chapterStart[chapter];
            float t = Mathf.SmoothStep(0, 1, Mathf.Clamp01(local / length));
            Vector3 from = new(-1f, 3.1f, -12.1f);
            Vector3 to = new(.8f, 2.9f, -11.1f);
            Vector3 target = new(0, 2.43f, 0);
            switch (chapter)
            {
                case 0:
                    from = new Vector3(-2.1f, 3.7f, -12.8f);
                    to = new Vector3(1.9f, 2.9f, -11.7f);
                    for (int i = 0; i < fragments.Length; i++)
                    {
                        fragments[i].localPosition = fragmentPositions[i] + Vector3.up * Mathf.Sin(local + i) * .17f;
                        fragments[i].localRotation = Quaternion.Euler(0, Mathf.Sin(local * .4f + i) * 13, 0);
                    }
                    break;
                case 1:
                    from = new Vector3(-1.65f, 3.0f, -11.1f);
                    to = new Vector3(1.65f, 2.75f, -9.5f);
                    break;
                case 2:
                    from = new Vector3(1.6f, 2.4f, -12.2f);
                    to = new Vector3(0, 2.68f, -9.75f);
                    float arrival = Mathf.SmoothStep(0, 1, Mathf.Clamp01(local / 2.3f));
                    for (int i = 0; i < introductionNodes.Length; i++)
                    {
                        float side = i - 1;
                        Vector3 scattered = new(side * 6.5f, i == 1 ? -1.3f : 1.65f, 2.1f);
                        Vector3 connected = new(side * 3.24f, 1.15f, .6f);
                        introductionNodes[i].localPosition = Vector3.Lerp(scattered, connected, arrival);
                        introductionNodes[i].localRotation = Quaternion.Euler(0, (1 - arrival) * side * 32, 0);
                    }
                    break;
                case 3:
                    for (int i = 0; i < networkNodes.Length; i++)
                    {
                        float reveal = Mathf.SmoothStep(0, 1, Mathf.Clamp01((local - i * length / 6) / .58f));
                        networkNodes[i].localScale = Vector3.one * reveal;
                        if (i > 0) networkLinks[i - 1].SetActive(reveal >= .98f);
                    }
                    break;
                case 4:
                    from = new Vector3(.67f, 3.6f, -12.35f);
                    to = new Vector3(-.5f, 3.1f, -10.75f);
                    target = new Vector3(0, 2.6f, 0);
                    for (int i = 0; i < bars.Length; i++)
                    {
                        float height = Mathf.Max(.01f, Score(i) * 3.8f * Mathf.SmoothStep(0, 1, Mathf.Clamp01(local / 2)));
                        Transform bar = bars[i];
                        bar.localScale = new Vector3(.72f, height, .65f);
                        bar.localPosition = new Vector3(bar.localPosition.x, .65f + height / 2, 1);
                    }
                    break;
                case 5:
                    InstitutionShot(local / length);
                    return;
                case 6:
                    from = new Vector3(0, 2.91f, -13.8f);
                    to = new Vector3(0, 2.78f, -12.3f);
                    for (int i = 0; i < closingNodes.Length; i++)
                    {
                        float reveal = Mathf.SmoothStep(0, 1, Mathf.Clamp01((local - .4f * i) / .75f));
                        closingNodes[i].localScale = Vector3.one * reveal;
                    }
                    break;
            }
            filmCamera.transform.position = Vector3.Lerp(from, to, t);
            filmCamera.transform.LookAt(target);
        }

        private void InstitutionShot(float progress)
        {
            if (progress < .15f)
            {
                float arrival = progress / .15f;
                if (campusVisitor != null)
                {
                    campusVisitor.transform.localPosition = Vector3.Lerp(new Vector3(0, 0, -24f), new Vector3(0, 0, -16.5f), arrival);
                    campusVisitor.SampleAction("Walk", Mathf.Repeat(arrival * 4, 1));
                }
                Pose(new Vector3(-5.2f, 2.6f, -29), new Vector3(-2.8f, 2.4f, -20f), ReceptionEnvironment.CampusEntrance, arrival);
            }
            else if (progress < .25f)
                Pose(ReceptionEnvironment.MenuEye, new Vector3(-3.1f, 2.2f, 1.5f), ReceptionEnvironment.MenuTarget, (progress - .15f) / .10f);
            else if (progress < .34f)
                Pose(new Vector3(-18f, 2.28f, 15.4f), new Vector3(2, 2.3f, 16.25f),
                    new Vector3(15, 2.8f, 19), (progress - .25f) / .09f);
            else
            {
                float roomProgress = Mathf.Clamp01((progress - .34f) / .66f) * 6;
                int room = Mathf.Min(5, Mathf.FloorToInt(roomProgress));
                float x = (room - 2) * 11f;
                Vector3 target = room == 0 ? new Vector3(x + 3.1f, 1.45f, 27.6f) : new Vector3(x, 2.44f, 31.7f);
                if (room == 0) institute.Assistant?.SampleWorkstation(roomProgress);
                Pose(new Vector3(x - .42f, 1.93f, 19.9f), new Vector3(x + .4f, 2.28f, 23.8f),
                    target, roomProgress - room);
            }
        }

        private void Pose(Vector3 from, Vector3 to, Vector3 target, float progress)
        {
            filmCamera.transform.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0, 1, progress));
            filmCamera.transform.LookAt(target);
        }

        private static float Score(int index) => index switch
        {
            0 => AirQualityStudy.HmmAccuracy,
            1 => AirQualityStudy.PersistenceAccuracy,
            2 => AirQualityStudy.HmmF1,
            _ => AirQualityStudy.PersistenceF1
        };
    }
}
