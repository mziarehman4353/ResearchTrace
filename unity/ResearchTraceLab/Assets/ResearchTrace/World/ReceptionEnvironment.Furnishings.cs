using UnityEngine;

namespace ResearchTrace.Foundation
{
    internal sealed partial class ReceptionEnvironment
    {
        private void AddSeat(float x, float z, float heading, float lift = 0)
        {
            Vector3 seat = root.TransformPoint(new Vector3(x, lift, z));
            CampusActions.Add(new CampusAction(seat + Vector3.up * .65f, seat, heading));
        }

        private void FurnishReception()
        {
            WallClock(-4.93f, 3.52f, 11.02f);
            Poster(9.04f, 2.0f, 9.81f, 1.94f, "VISITOR GUIDE",
                "Begin with a question", "Follow the evidence trail", "Inspect a run in the lab", "Pine");
            Box("Visitor guide stand", 9.04f, .66f, 9.84f, .24f, 1.32f, .24f, "Slate", true);
            TablePlant(8.95f, .9f, -3.9f);
            var cooler = EquipmentAt("WaterCooler", 8.5f, -7.7f, .64f, 1.72f, .64f, "DRINKING WATER");
            if (cooler != null)
            {
                var cup = Primitive("Drinking cup", PrimitiveType.Cylinder, new Vector3(8.5f, .75f, -8.06f),
                    new Vector3(.105f, .052f, .105f), "Linen", false);
                var stream = Primitive("Water stream", PrimitiveType.Cylinder, new Vector3(8.5f, .881f, -8.08f),
                    new Vector3(.018f, .088f, .018f), "Sky glazing", false);
                cup.SetActive(false);
                stream.SetActive(false);
                CampusActions.Add(new CampusAction(root.TransformPoint(new Vector3(8.5f, 1.25f, -8.07f)),
                    cooler, cup, stream));
            }
            AddSeat(6.6f, -5f, 180f, .07f);
            AddSeat(6.6f, -2.8f, 180f, .07f);
        }

        private void FurnishRoom(int room, string accent)
        {
            WallClock(0, 4.17f, 12.76f);
            switch (room)
            {
                case 0:
                    Poster(-3.1f, 1.58f, 12.65f, 3.06f, "RESEARCH BRIEF",
                        "Define the research question", "Record the project and its scope",
                        "Link the claim to evidence", accent);
                    TablePlant(.72f, .88f, 9.5f);
                    break;
                case 1:
                    Poster(-3.1f, 1.58f, 12.65f, 3.06f, "FROM SENSOR TO DATASET",
                        "Record the reading and its origin", "Check variables and missing values",
                        "Document processing and license", accent);
                    var monitor = EquipmentAt("AirMonitor", 3.02f, 10.65f, .75f, 1.60f, .65f, "AIR QUALITY MONITOR");
                    if (monitor != null)
                        AddStation(ResearchStation.Topic.Dataset, 3.02f, 1.30f, 10.27f, monitor, "InletCheck");
                    break;
                case 2:
                    Poster(-3.1f, 1.48f, 12.65f, 3.06f, "READ THE EVIDENCE",
                        "Identify the claim and source", "Separate support from context",
                        "Record limitations with the link", accent);
                    TablePlant(-3.95f, .88f, 8.1f);
                    AddSeat(-3.4f, 7.25f, 0f);
                    AddSeat(3.4f, 7.25f, 0f);
                    Box("Reference volume", 3.65f, .93f, 8.12f, .32f, .10f, .43f, accent);
                    Box("Reference pages", 3.65f, .93f, 7.90f, .29f, .065f, .02f, "Linen");
                    break;
                case 3:
                    Poster(-3.1f, 1.57f, 12.65f, 3.06f, "REPRODUCE A RUN",
                        "Check the input dataset", "Record the split, method and seed",
                        "Compare results and limits", accent);
                    var sampler = EquipmentAt("ParticulateSampler", -3.62f, 10.32f, .82f, 1.41f, .80f, "PARTICULATE SAMPLER");
                    if (sampler != null)
                        AddStation(ResearchStation.Topic.Experiment, -3.62f, 1.27f, 9.88f, sampler, "OpenHatch");
                    if (EquipmentAt("ScientificTerminal", 3.38f, 10.27f, .72f, 1.64f, .68f, "RUN ANALYSIS TERMINAL", "DisplaySurvey") != null)
                        AddStation(ResearchStation.Topic.Experiment, 3.38f, 1.41f, 9.90f);
                    break;
                case 4:
                    Poster(-3.1f, 1.62f, 12.65f, 3.06f, "PRESENT THE FINDINGS",
                        "Describe the study in context", "Show the claim and its evidence",
                        "Discuss what remains uncertain", accent);
                    TablePlant(4.38f, .88f, 3.26f);
                    AddSeat(-1.45f, 6.3f, 0f);
                    AddSeat(1.45f, 6.3f, 0f);
                    break;
                default:
                    Poster(-3.1f, 1.58f, 12.65f, 3.06f, "EXHIBIT DELIVERY",
                        "Identify the source and revision", "Check access for private exhibits",
                        "Use the bundled study offline", accent);
                    break;
            }
        }

        private void Poster(float x, float y, float z, float width, string title,
            string first, string second, string third, string accent)
        {
            Box("Research poster", x, y, z, width, 1.32f, .08f, "Slate");
            Box("Poster paper", x, y, z - .046f, width - .10f, 1.22f, .018f, "Linen");
            Box("Poster header", x, y + .37f, z - .062f, width - .15f, .37f, .016f, accent);
            Label(title, x, y + .37f, z - .08f, width * .063f, Color.white);
            Label(first, x, y + .044f, z - .08f, width * .045f, Pine);
            Label(second, x, y - .177f, z - .08f, width * .045f, Pine);
            Label(third, x, y - .398f, z - .08f, width * .045f, Pine);
        }

        private ResearchAssetMotion EquipmentAt(string asset, float x, float z, float width, float height, float depth,
            string label, string idle = null)
        {
            var motion = ResearchAssetMotion.Place(root, asset, new Vector3(x, 0, z), 180, idle);
            if (motion == null) return null;

            var footprint = new GameObject(label + " footprint").AddComponent<BoxCollider>();
            footprint.transform.SetParent(root, false);
            footprint.transform.localPosition = new Vector3(x, height / 2, z);
            footprint.size = new Vector3(width, height, depth);
            Label(label, x, height + .18f, z - depth / 2, .13f, Pine);
            return motion;
        }

        private void TablePlant(float x, float y, float z)
        {
            Box("Table planter", x, y + .085f, z, .20f, .17f, .20f, "Slate");
            Box("Table plant stem", x, y + .24f, z, .025f, .19f, .025f, "Leaves");
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject leaf = Primitive("Table plant leaf", PrimitiveType.Sphere,
                    new Vector3(x + side * .077f, y + .248f, z), new Vector3(.21f, .048f, .105f), "Leaves", false);
                leaf.transform.localRotation = Quaternion.Euler(0, 0, side * 26f);
            }
            Primitive("Table flower", PrimitiveType.Sphere, new Vector3(x, y + .35f, z), new Vector3(.105f, .078f, .105f), "Linen", false);
        }

        private void WallClock(float x, float y, float z)
        {
            Transform room = root;
            root = new GameObject("Wall clock").transform;
            root.SetParent(room, false);
            root.localPosition = new Vector3(x, y, z);
            Primitive("Clock bezel", PrimitiveType.Sphere, Vector3.zero, new Vector3(.85f, .85f, .1f), "Slate", false);
            Primitive("Clock dial", PrimitiveType.Sphere, Vector3.back * .04f, new Vector3(.75f, .75f, .043f), "Linen", false);
            for (int tick = 0; tick < 12; tick++)
            {
                float angle = tick * Mathf.PI / 6;
                GameObject marker = Primitive("Clock index", PrimitiveType.Cube,
                    new Vector3(Mathf.Sin(angle) * .307f, Mathf.Cos(angle) * .307f, -.068f),
                    new Vector3(.016f, tick % 3 == 0 ? .065f : .034f, .014f), "Slate", false);
                marker.transform.localRotation = Quaternion.Euler(0, 0, -tick * 30f);
            }
            Transform hour = ClockHand(.17f, .035f, -.083f, "Slate");
            Transform minute = ClockHand(.245f, .024f, -.097f, "Slate");
            Transform second = ClockHand(.28f, .012f, -.11f, "Timber");
            root.gameObject.AddComponent<ResearchWallClock>().SetHands(hour, minute, second);
            Box("Clock pin", 0, 0, -.123f, .058f, .058f, .025f, "Slate");
            root = room;
        }

        private Transform ClockHand(float length, float width, float z, string material)
        {
            Transform pivot = new GameObject("Clock hand pivot").transform;
            pivot.SetParent(root, false);
            pivot.localPosition = new Vector3(0, 0, z);
            GameObject hand = Primitive("Clock hand", PrimitiveType.Cube, Vector3.zero,
                new Vector3(width, length, .015f), material, false);
            hand.transform.SetParent(pivot, false);
            hand.transform.localPosition = new Vector3(0, length / 2, 0);
            return pivot;
        }
    }
}
