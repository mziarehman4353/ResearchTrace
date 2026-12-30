using UnityEngine;

namespace ResearchTrace.Foundation
{
    internal sealed partial class ReceptionEnvironment
    {
        internal static readonly Vector3 CampusMenuEye = new(-5.8f, 2.8f, -26f);
        internal static readonly Vector3 CampusEntrance = new(0, 2.6f, -12f);
        internal static readonly Color CampusSky = new(.66f, .77f, .83f);

        internal static bool IsOutside(Vector3 position)
        {
            if (position.z < -11.7f || position.z > 32f) return true;
            if (position.z < 12f) return Mathf.Abs(position.x) > 10.5f;
            return position.x < -27.5f || position.x > 38.5f;
        }

        private void BuildCampus()
        {
            Finish("Campus lawn", new Color(.32f, .43f, .30f), .14f);
            Finish("Campus paving", new Color(.64f, .65f, .59f), .22f);
            Finish("Campus brick", new Color(.60f, .43f, .35f), .2f);
            Finish("Campus metal", new Color(.09f, .17f, .18f), .31f);
            Finish("Campus canopy", new Color(.35f, .51f, .26f), .18f);
            Finish("Campus plaster", new Color(.85f, .82f, .71f), .24f);
            Finish("Campus tile", new Color(.31f, .19f, .13f), .28f);
            Finish("Campus blue", new Color(.08f, .30f, .54f), .26f);
            Finish("Campus yellow", new Color(.95f, .74f, .12f), .22f);
            Finish("Campus asphalt", new Color(.22f, .25f, .25f), .15f);
            Finish("Campus water", new Color(.15f, .43f, .47f), .85f);

            Transform reception = root;
            root = Section(reception, "ResearchTrace campus", 0, 0);
            Box("Campus ground", 2.5f, -.27f, -3.5f, 105, .46f, 105, "Campus lawn", true);
            Box("Entry approach paving", 0, -.045f, -23f, 8.7f, .05f, 25, "Campus paving", true);
            Box("Campus promenade", 2.5f, -.046f, -37f, 103, .045f, 6, "Campus paving", true);
            Box("West campus path", -32f, -.046f, 0, 4, .045f, 70, "Campus paving", true);
            Box("East campus path", 43f, -.046f, 0, 4, .045f, 70, "Campus paving", true);
            Box("Rear campus path", 5.5f, -.046f, 37, 79, .045f, 4, "Campus paving", true);
            for (int joint = 0; joint < 11; joint++)
                Box("Approach paving joint", 0, -.018f, -13.5f - joint * 2, 8.5f, .004f, .024f, "Stone");

            EntranceFacade();
            CampusBlock("GEDUNG J - FKI", -22, -23, 13, 11.4f, 12, 180, 3);
            CampusBlock("PERPUSTAKAAN UMS", 24, -22, 16, 9.2f, 13, 180, 3);
            WalidahLandmark(-20, -50);
            CampusMosque(-43, -50);
            CampusBlock("SEKOLAH PASCASARJANA", 19, -52, 18, 7.2f, 7, 180, 2);
            CampusBlock("FAKULTAS TEKNIK", -43, 19, 10, 8.6f, 18, 0, 3);
            CampusBlock("KANTIN KAMPUS", 50, 23, 8, 5.4f, 15, 0, 2);
            CampusBlock("LABORATORIUM RISET", 8, 46, 25, 6.4f, 5, 0, 2);
            CampusStreetscape();

            foreach (float side in new[] { -1f, 1f })
            {
                float x = side * 6.7f;
                Box("Plaza garden bed", x, .11f, -23.2f, 3.6f, .28f, 11f, "Stone", true);
                Box("Plaza garden planting", x, .23f, -23.2f, 3.35f, .12f, 10.75f, "Campus lawn");
                CampusTree(x, -26.8f);
                CampusTree(x, -20.8f);
                Box("Plaza bench plinth", side * 6.5f, .22f, -15.9f, 2.8f, .44f, .77f, "Campus metal", true);
                Box("Plaza bench seat", side * 6.5f, .48f, -15.9f, 2.9f, .10f, .9f, "Timber");
                for (int lamp = 0; lamp < 3; lamp++)
                {
                    float z = -14.8f - lamp * 7.6f;
                    Box("Path bollard", side * 4.55f, .48f, z, .18f, .96f, .18f, "Campus metal", true);
                    Box("Bollard lens", side * 4.55f, .83f, z, .20f, .11f, .20f, "Mint light");
                }
            }

            for (int tree = 0; tree < 6; tree++)
            {
                CampusTree(-16f + 8.4f * tree, 42f);
                CampusTree(-17f + 7.1f * tree, -42f);
            }
            Box("Campus directory", 6f, 1.42f, -33.2f, 2.8f, 1.8f, .28f, "Pine", true);
            Label("UMS  /  KAMPUS 2", 6, 2.03f, -33.36f, .20f, Mint);
            Label("RESEARCHTRACE  |  STRAIGHT AHEAD", 6, 1.64f, -33.36f, .105f, Linen);
            Label("GEDUNG J - FKI  <     >  LIBRARY", 6, 1.34f, -33.36f, .12f, Linen);
            Label("STUDENT CAMPUS CONCEPT", 6, .99f, -33.36f, .105f, Linen);
            Label("RECEPTION AHEAD", 6, 1.46f, -33.04f, .16f, Linen, 180);

            foreach (float x in new[] { -49.8f, 54.8f })
                Box("Campus side boundary", x, .58f, -3.5f, .42f, 1.2f, 105, "Stone", true);
            foreach (float z in new[] { -55.8f, 48.8f })
                Box("Campus end boundary", 2.5f, .58f, z, 105, 1.2f, .42f, "Stone", true);
            root = reception;
        }

        private void EntranceFacade()
        {
            Box("Institute main parapet", 0, 6.17f, -11.72f, 21.5f, .68f, .54f, "Linen");
            Box("Institute entrance canopy", 0, 4.99f, -13.63f, 13.5f, .48f, 4.2f, "Campus metal");
            Box("Canopy entrance fascia", 0, 5.03f, -15.77f, 13.56f, .6f, .15f, "Pine");
            Label("RESEARCHTRACE INSTITUTE", 0, 5.03f, -15.86f, .37f, Linen);
            Box("UMS blue fascia", 0, 6.40f, -12.04f, 21.5f, .18f, .12f, "Campus blue");
            Box("UMS yellow fascia", 0, 6.23f, -12.04f, 21.5f, .10f, .12f, "Campus yellow");
            Label("FAKULTAS KOMUNIKASI DAN INFORMATIKA", 0, 5.77f, -12.04f, .26f, Slate);
            UmsPlaque(-6.25f, 3.15f, -12.24f, 3.1f);
            Label("FKI · STUDENT PROJECT", -6.25f, 2.29f, -12.27f, .15f, Linen);
            Label("RECEPTION & INFORMATION", 0, 3.84f, -11.93f, .25f, Mint);
            Box("Entrance soffit light", 0, 4.72f, -13.48f, 4.4f, .08f, .13f, "Mint light");
            Box("Research wing roof", 5.5f, 4.88f, 22f, 66.3f, .2f, 20.2f, "Campus metal");
            foreach (float side in new[] { -1f, 1f })
            {
                Box("Canopy column", side * 6.1f, 2.43f, -15.2f, .34f, 4.86f, .34f, "Campus metal", true);
                Box("Portal reveal", side * 2.23f, 1.7f, -11.98f, .14f, 3.43f, .34f, "Linen", true);
                Box("Portal light", side * 2.14f, 1.65f, -12.17f, .052f, 2.85f, .055f, "Mint light");
                Box("Reception facade glass", side * 6.31f, 2.68f, -11.93f, 7.85f, 3.82f, .08f, "Sky glazing");
                Box("Facade window sill", side * 6.31f, .72f, -12f, 7.95f, .16f, .22f, "Linen");
                for (int bay = 0; bay < 5; bay++)
                    Box("Facade sunshade", side * (2.45f + bay * 1.94f), 2.68f, -12.06f, .13f, 3.93f, .27f, "Linen");
            }
        }

        private void CampusBlock(string name, float x, float z, float width, float height, float depth, float facing, int floors)
        {
            Box(name, x, height / 2f, z, width, height, depth, "Campus plaster", true);
            Box("Tile roof coping", x, height, z, width + .65f, .35f, depth + .65f, "Campus tile");
            Box("Building skirting", x, .36f, z, width + .06f, .72f, depth + .06f, "Campus brick");
            float storey = height / floors;
            for (int floor = 0; floor < floors; floor++)
            {
                float y = floor * storey + storey * .52f;
                foreach (float side in new[] { -1f, 1f })
                {
                    float facade = z + side * (depth / 2 + .06f);
                    Box("Horizontal sunshade", x, y + .96f, facade, width + .22f, .16f, .58f, "Linen");
                    Box("Floor band", x, floor * storey + .39f, facade, width, .19f, .10f, "Campus blue");
                    for (int bay = 0; bay < 5; bay++)
                    {
                        float bx = x + (bay - 2) * width / 5.5f;
                        Box("Glazing recess", bx, y, facade, width / 6.4f, storey * .53f, .12f, "Campus metal");
                        Box("Window glass", bx, y, facade + side * .07f, width / 6.9f, storey * .46f, .08f, "Sky glazing");
                        Box("Window central mullion", bx, y, facade + side * .13f, .07f, storey * .47f, .07f, "Linen");
                    }
                    float wall = x + side * (width / 2 + .06f);
                    Box("Side sunshade", wall, y + .96f, z, .48f, .16f, depth + .16f, "Linen");
                    for (int bay = 0; bay < 3; bay++)
                        Box("Side window", wall, y, z + (bay - 1) * depth / 3.4f, .10f, storey * .48f, depth / 4.3f, "Sky glazing");
                }
            }
            float front = z + (facing == 0 ? -1f : 1f) * (depth / 2f + .12f);
            float direction = facing == 0 ? -1f : 1f;
            Box("Academic entry glazing", x, 1.55f, front + direction * .12f, 2.7f, 2.65f, .12f, "Campus metal");
            Box("Academic doorway mullion", x, 1.55f, front + direction * .20f, .09f, 2.65f, .08f, "Linen");
            Box("Entrance awning", x, 3.05f, front + direction * .45f, 3.8f, .20f, 1.1f, "Campus blue");
            Box("Faculty nameplate", x, height - .55f, front + direction * .19f, width * .86f, .63f, .18f, "Campus blue");
            Label(name, x, height - .55f, front + direction * .30f, .25f, Linen, facing);
        }

        private void WalidahLandmark(float x, float z)
        {
            Primitive("Gedung Induk Siti Walidah", PrimitiveType.Cylinder,
                new Vector3(x, 6.4f, z), new Vector3(10.2f, 6.4f, 10.2f), "Sky glazing", true);
            for (int floor = 0; floor < 5; floor++)
                Primitive("Walidah circular floor band", PrimitiveType.Cylinder,
                    new Vector3(x, 1.2f + floor * 2.5f, z), new Vector3(10.5f, .16f, 10.5f), "Campus plaster", false);
            for (int bay = 0; bay < 12; bay++)
            {
                float angle = bay * Mathf.PI / 6;
                float bx = x + Mathf.Sin(angle) * 5.14f;
                float bz = z + Mathf.Cos(angle) * 5.14f;
                GameObject pier = Primitive("Walidah facade pier", PrimitiveType.Cube,
                    new Vector3(bx, 6.4f, bz), new Vector3(.42f, 12.8f, .55f), "Campus plaster", false);
                pier.transform.localRotation = Quaternion.Euler(0, bay * 30, 0);
                Primitive("Walidah rounded crown", PrimitiveType.Sphere,
                    new Vector3(bx, 12.65f, bz), new Vector3(.54f, .85f, .54f), "Campus plaster", false);
            }
            Primitive("Walidah roof ring", PrimitiveType.Cylinder,
                new Vector3(x, 12.8f, z), new Vector3(10.6f, .25f, 10.6f), "Campus plaster", false);
            Box("Walidah entrance name", x, 3.5f, z + 5.2f, 5.6f, .68f, .20f, "Campus blue");
            Label("GEDUNG INDUK SITI WALIDAH", x, 3.5f, z + 5.33f, .23f, Linen, 180);
        }

        private void CampusStreetscape()
        {
            Box("Campus access street", 2.5f, -.043f, -46.3f, 100, .04f, 3.4f, "Campus asphalt");
            for (int i = 0; i < 24; i++)
            {
                float x = -46 + i * 4.2f;
                Box("Street center dash", x, -.019f, -46.3f, 1.7f, .012f, .08f, "Linen");
                foreach (float side in new[] { -1f, 1f })
                    Box("Alternating roadside curb", x, .045f, -46.3f + side * 1.8f, 4.18f, .12f, .16f,
                        i % 2 == 0 ? "Campus metal" : "Linen");
            }
            for (int stripe = 0; stripe < 6; stripe++)
                Box("Pedestrian crossing", 0, -.015f, -47.65f + stripe * .53f, 3.8f, .012f, .24f, "Linen");

            // The lake garden is outside the continuous walking loop and approach.
            Box("Danau Salsabila garden edging", 36, .07f, -22, 7.5f, .17f, 10.2f, "Campus paving", true);
            Box("Danau Salsabila water", 36, .18f, -22, 6.9f, .06f, 9.6f, "Campus water");
            Box("Lake garden sign", 36, .98f, -27.4f, 3.2f, .58f, .14f, "Campus blue", true);
            Label("DANAU SALSABILA", 36, .98f, -27.48f, .20f, Linen);
            CampusTree(39, -25);
            CampusTree(39, -19);

            foreach (float x in new[] { -13f, 13f })
            {
                Box("Campus flag base", x, .14f, -33, .65f, .29f, .65f, "Campus paving", true);
                Box("Campus flag pole", x, 3.1f, -33, .075f, 6.2f, .075f, "Campus metal");
                Box("Faculty banner blue", x + .60f, 5.15f, -33, 1.15f, 1.55f, .035f, "Campus blue");
                Box("Faculty banner yellow trim", x + .60f, 4.47f, -33.03f, 1.15f, .15f, .035f, "Campus yellow");
                Label("UMS", x + .60f, 5.35f, -33.04f, .31f, Linen);
                Label("FKI", x + .60f, 4.91f, -33.04f, .24f, Linen);
            }
            // Low landscaping and lamps add depth without blocking the main paths.
            for (int i = 0; i < 5; i++)
            {
                float x = -30 + 15 * i;
                if (Mathf.Abs(x) < 5) continue;
                Box("Street lamp pole", x, 2.05f, -40.8f, .15f, 4.1f, .15f, "Campus metal", true);
                Box("Street lamp arm", x, 4.07f, -40.3f, .13f, .13f, 1f, "Campus metal");
                Box("Street lamp lens", x, 3.96f, -39.8f, .31f, .10f, .51f, "Mint light");
            }
        }

        private void CampusMosque(float x, float z)
        {
            Box("Masjid Sudalmiyah Rais", x, 3.1f, z, 10, 6.2f, 8, "Campus plaster", true);
            Box("Mosque roof", x, 6.25f, z, 10.4f, .29f, 8.4f, "Campus tile");
            float front = z + 4.07f;
            for (int bay = -1; bay <= 1; bay++)
            {
                float bx = x + bay * 3.1f;
                Box("Mosque arched glazing", bx, 2.75f, front, 1.85f, 3.5f, .11f, "Sky glazing");
                foreach (float side in new[] { -1f, 1f })
                {
                    Box("Mosque arch jamb", bx + side * 1.02f, 2.5f, front + .10f, .22f, 3.25f, .24f, "Linen");
                    GameObject arch = Primitive("Mosque pointed arch", PrimitiveType.Cube,
                        new Vector3(bx + side * .50f, 4.67f, front + .10f), new Vector3(.22f, 1.48f, .24f), "Linen", false);
                    arch.transform.localRotation = Quaternion.Euler(0, 0, side * 43f);
                }
            }
            Box("Mosque identity board", x, 5.69f, front + .13f, 8.5f, .55f, .16f, "Campus blue");
            Label("MASJID HJ. SUDALMIYAH RAIS", x, 5.69f, front + .23f, .23f, Linen, 180);
        }

        private void CampusTree(float x, float z)
        {
            Box("Tree trunk", x, 1.25f, z, .27f, 2.5f, .27f, "Timber", true);
            Primitive("Tree crown", PrimitiveType.Sphere,
                new Vector3(x, 3.18f, z), new Vector3(2.8f, 2.5f, 2.6f), "Leaves", false);
            Primitive("Tree crown highlight", PrimitiveType.Sphere,
                new Vector3(x + .52f, 3.42f, z - .32f), new Vector3(2, 1.8f, 1.9f), "Campus canopy", false);
        }
    }
}
