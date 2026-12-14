using UnityEngine;

namespace ResearchTrace.Foundation
{
    internal sealed partial class ReceptionEnvironment
    {
        private const float RoomWidth = 11f;
        private const float CorridorStart = 12f;
        private const float RoomEntrance = 19f;
        private static readonly string[] RoomNames =
        {
            "Research Workspace",
            "Dataset Discovery Center",
            "Scientific Evidence and Publication Library",
            "Experimental Research Laboratory",
            "Scientific Exhibition and Research Showcase"
        };

        internal static string LocationAt(Vector3 position)
        {
            if (position.z < CorridorStart)
                return "Reception and Information Center";
            if (position.z < RoomEntrance)
                return "Research concourse";
            int room = Mathf.Clamp(Mathf.RoundToInt(position.x / RoomWidth) + 2, 0, RoomNames.Length - 1);
            return RoomNames[room];
        }

        private void BuildResearchWing()
        {
            Finish("Workspace green", new Color(.21f, .45f, .36f), .25f);
            Finish("Data blue", new Color(.21f, .49f, .66f), .3f);
            Finish("Library plum", new Color(.40f, .28f, .49f), .25f);
            Finish("Laboratory amber", new Color(.73f, .44f, .16f), .25f);
            Finish("Exhibition copper", new Color(.61f, .29f, .22f), .25f);

            Transform reception = root;
            root = Section(reception, "Research concourse", 0, CorridorStart);
            Box("Concourse floor", 0, -.18f, 3.5f, 55, .34f, 7, "Stone", true);
            Box("Concourse ceiling", 0, 4.85f, 3.5f, 55, .3f, 7, "Linen");
            foreach (float side in new[] { -1f, 1f })
            {
                Box("Concourse end wall", side * 27.5f, 2.35f, 3.5f, .28f, 4.7f, 7, "Linen", true);
                Box("Concourse south wall", side * 19f, 2.35f, 0, 17, 4.7f, .28f, "Linen", true);
                Box("Reception marker", side * 7.25f, 3.5f, -.17f, 3.05f, .65f, .13f, "Pine");
                Label("RECEPTION", side * 7.25f, 3.5f, -.08f, .25f, Linen, 180);
            }
            Box("Concourse guide strip", 0, 0, 3.5f, 54, .028f, .09f, "Mint light");
            for (int index = 0; index < RoomNames.Length; index++)
            {
                float x = (index - 2) * RoomWidth;
                Box("Concourse luminaire", x, 4.64f, 3.5f, 4.4f, .06f, .32f, "Mint light");
                Lamp(x, 4.3f, 3.5f, 10, 1.25f, new Color(.85f, .95f, 1));
            }

            string[] finishesByRoom =
            {
                "Workspace green", "Data blue", "Library plum", "Laboratory amber", "Exhibition copper"
            };
            string[] entranceSigns =
            {
                "RESEARCH WORKSPACE", "DATASET DISCOVERY", "EVIDENCE & PUBLICATIONS",
                "EXPERIMENTAL LAB", "RESEARCH SHOWCASE"
            };
            for (int index = 0; index < RoomNames.Length; index++)
            {
                root = Section(reception, RoomNames[index], (index - 2) * RoomWidth, RoomEntrance);
                RoomShell(entranceSigns[index], finishesByRoom[index]);
                switch (index)
                {
                    case 0: Workspace(); break;
                    case 1: DataCenter(); break;
                    case 2: Library(); break;
                    case 3: Laboratory(); break;
                    case 4: Showcase(); break;
                }
            }
            root = reception;
        }

        private static Transform Section(Transform parent, string name, float x, float z)
        {
            Transform section = new GameObject(name).transform;
            section.SetParent(parent, false);
            section.localPosition = new Vector3(x, 0, z);
            return section;
        }

        private void RoomShell(string title, string accent)
        {
            Box("Room floor", 0, -.18f, 6.5f, RoomWidth, .34f, 13, "Stone", true);
            Box("Room ceiling", 0, 4.85f, 6.5f, RoomWidth, .3f, 13, "Linen");
            Box("Back wall", 0, 2.35f, 13, RoomWidth, 4.7f, .28f, "Linen", true);
            foreach (float side in new[] { -1f, 1f })
            {
                Box("Side wall", side * 5.46f, 2.35f, 6.5f, .28f, 4.7f, 13, "Linen", true);
                Box("Entrance wall", side * 3.63f, 2.35f, 0, 3.74f, 4.7f, .28f, "Linen", true);
                Box("Portal trim", side * 1.79f, 1.67f, -.18f, .16f, 3.34f, .22f, accent);
            }
            Box("Room header", 0, 4.03f, 0, 3.5f, 1.34f, .38f, accent, true);
            Label(title, 0, 3.92f, -.21f, .215f, Color.white);
            Label("CONCOURSE / RECEPTION", 0, 3.92f, .21f, .21f, Color.white, 180);
            Box("Room threshold", 0, 0, 0, 3.45f, .028f, .35f, accent);
            for (int row = 0; row < 3; row++)
            {
                float z = 2.3f + row * 4.1f;
                Box("Ceiling light rail", 0, 4.62f, z, 7, .06f, .18f, "Mint light");
                Lamp(0, 4.25f, z, 9, 1.55f, new Color(.94f, .97f, 1f));
            }
        }

        private void Workspace()
        {
            Display("AIR QUALITY PREDICTION", "Temporal probabilistic models", 0, 3.05f, 12.65f, 8.4f, "Workspace green");
            for (int row = 0; row < 2; row++)
            {
                Station(-3.55f, 3.1f + 3.05f * row, row == 0 ? "PROJECT BRIEF" : "RESEARCH QUESTION", "Timber", ResearchStation.Project);
                Station(3.55f, 3.1f + 3.05f * row, row == 0 ? "TEAM WORK" : "PROJECT PROGRESS", "Timber", ResearchStation.Project);
            }
            Table("Collaboration table", 0, 9.5f, 3.2f, 1.5f, "Timber");
            Seat(-1.05f, 8.36f);
            Seat(1.05f, 8.36f);
            Seat(0, 10.64f);
        }

        private void DataCenter()
        {
            Display("JAKARTA AIR QUALITY DATASET", "Source  /  License  /  Variables  /  Preprocessing", 0, 3.05f, 12.65f, 8.5f, "Data blue");
            Station(-3.55f, 3.35f, "DATASET CATALOG", "Linen", ResearchStation.Dataset);
            Station(3.55f, 3.35f, "DATA PROVENANCE", "Linen", ResearchStation.Dataset);
            Station(-3.55f, 7.9f, "VARIABLE INDEX", "Linen", ResearchStation.Dataset);
            Station(3.55f, 7.9f, "QUALITY CHECKS", "Linen", ResearchStation.Dataset);
            Box("Central visualization plinth", 0, .44f, 10.35f, 3.65f, .88f, 1.55f, "Slate", true);
            for (int i = 0; i < AirQualityStudy.MonthlyPm25.Length; i++)
            {
                float height = AirQualityStudy.MonthlyPm25[i] * .024f;
                float x = (i - (AirQualityStudy.MonthlyPm25.Length - 1) / 2f) * .27f;
                Box("Illustrative data column", x, .9f + height / 2, 10.35f, .20f, height, .24f, "Data blue");
            }
            Label("ILLUSTRATIVE AIR QUALITY SERIES", 0, .63f, 9.55f, .14f, Linen);
            AddStation(ResearchStation.Dataset, 0, 1.58f, 9.55f);
        }

        private void Library()
        {
            Display("CLAIMS AND EVIDENCE", "Supporting evidence  /  Observations  /  Qualifying evidence",
                0, 3.25f, 12.65f, 8.65f, "Library plum");
            float z = 12.49f;
            Box("Evidence connection rail", 0, 2.33f, z, 5.7f, .045f, .045f, "Mint light");
            for (int i = -1; i <= 1; i++)
                Box("Evidence relationship node", i * 2.7f, 2.33f, z - .045f, .26f, .26f, .1f, "Library plum");
            Station(-3.55f, 3.35f, "PUBLICATION SEARCH", "Timber", ResearchStation.Publication);
            Station(3.55f, 3.35f, "DOI & ABSTRACT", "Timber", ResearchStation.Publication);
            Table("Reading table", -3.4f, 8.1f, 2.15f, .95f, "Timber");
            Table("Reading table", 3.4f, 8.1f, 2.15f, .95f, "Timber");
            Seat(-3.4f, 7.25f);
            Seat(3.4f, 7.25f);
            Planter(-4.7f, 11.2f);
            Planter(4.7f, 11.2f);
        }

        private void Laboratory()
        {
            Display("AIR QUALITY PREDICTION RUN", "Hidden Markov model / Persistence baseline", 0, 3.05f, 12.65f, 8.5f, "Laboratory amber");
            Station(-3.55f, 3.25f, "METHOD & SEED", "Linen", ResearchStation.Experiment);
            Station(3.55f, 3.25f, "EXPERIMENT HISTORY", "Linen", ResearchStation.Experiment);
            Station(-3.55f, 7.25f, "CONFIGURATION", "Linen", ResearchStation.Experiment);
            Station(3.55f, 7.25f, "METRICS & LIMITS", "Linen", ResearchStation.Experiment);
            Table("Results island", 0, 9.6f, 3.5f, 1.55f, "Slate");
            Display("RESULTS COMPARISON", "HMM  /  Persistence", 0, 1.65f, 9.85f, 2.9f, "Laboratory amber");
            AddStation(ResearchStation.Experiment, 0, 1.65f, 9.71f);
            Box("Compute rack", 4.4f, 1.1f, 11.6f, 1.1f, 2.2f, 1.1f, "Slate", true);
            for (int row = 0; row < 7; row++)
                Box("Compute rack status strip", 4.4f, .37f + row * .24f, 11.03f, .74f, .045f, .035f, "Mint light");
        }

        private void Showcase()
        {
            Box("Presentation stage", 0, .075f, 11.15f, 8, .15f, 3.15f, "Timber", true);
            Display("RESEARCHTRACE SHOWCASE", "Featured study  /  Air quality prediction", 0, 3.05f, 12.65f, 8.3f, "Exhibition copper");
            foreach (float side in new[] { -1f, 1f })
            {
                float x = side * 3.65f;
                Table("Exhibition pedestal", x, 3.4f, 2.35f, 1.1f, "Exhibition copper");
                Display(side < 0 ? "PROJECT POSTER" : "EVIDENCE TRAIL",
                    side < 0 ? "Question / Method / Findings" : "Project / Data / Run / Claim",
                    x, 1.88f, 3.75f, 2.25f, "Exhibition copper");
                AddStation(ResearchStation.Showcase, x, 1.88f, 3.62f);
                for (int row = 0; row < 2; row++)
                {
                    Seat(side * 1.45f, 6.3f + row * 1.55f);
                    Seat(side * 2.65f, 6.3f + row * 1.55f);
                }
            }
        }

        private void Display(string title, string detail, float x, float y, float z, float width, string accent)
        {
            Box("Display frame", x, y, z, width, 1.3f, .16f, accent);
            Box("Display surface", x, y, z - .09f, width - .14f, 1.16f, .04f, "Panel");
            Label(title, x, y + .16f, z - .12f, width > 3f ? .25f : .16f, Mint);
            Label(detail, x, y - .22f, z - .12f, width > 3f ? .16f : .11f, Linen);
        }

        private void Station(float x, float z, string title, string counter, ResearchStation record)
        {
            Table("Research workstation", x, z, 2.2f, 1.15f, counter);
            Box("Monitor stand", x, 1.06f, z + .26f, .14f, .36f, .14f, "Slate");
            Box("Monitor", x, 1.42f, z + .27f, 1.38f, .65f, .12f, "Panel");
            Label(title, x, 1.43f, z + .20f, .117f, Mint);
            AddStation(record, x, 1.43f, z + .19f);
            Box("Keyboard", x, .9f, z - .24f, .78f, .035f, .29f, "Slate");
            Seat(x, z - .97f);
        }

        private void AddStation(ResearchStation record, float x, float y, float z)
        {
            Stations.Add(new ResearchStation(record, root.TransformPoint(new Vector3(x, y, z))));
        }

        private void Table(string name, float x, float z, float width, float depth, string finish)
        {
            Box(name, x, .81f, z, width, .14f, depth, finish, true);
            Box(name + " base", x, .37f, z, width * .67f, .74f, depth * .68f, "Slate", true);
        }

        private void Seat(float x, float z)
        {
            Box("Chair pedestal", x, .19f, z, .38f, .38f, .38f, "Slate", true);
            Box("Chair cushion", x, .44f, z, .65f, .15f, .58f, "Seat", true);
            Box("Chair back", x, .7f, z - .25f, .61f, .51f, .13f, "Seat", true);
        }
    }
}
