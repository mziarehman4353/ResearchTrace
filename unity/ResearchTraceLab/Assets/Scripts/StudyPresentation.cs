using System;
using UnityEngine;

namespace ResearchTrace
{
    [Serializable]
    public sealed class StudyPresentation
    {
        public string fixtureId;
        public float duration;
        public Station[] stations;
        public float markerEnd;
        public float cameraStart;
        public float cameraEnd;

        public static StudyPresentation Load(StudyFixture fixture)
        {
            TextAsset source = Resources.Load<TextAsset>("presentation");
            if (source == null)
                throw new InvalidOperationException("ResearchTrace presentation data is missing.");

            StudyPresentation scene = JsonUtility.FromJson<StudyPresentation>(source.text);
            if (scene.fixtureId != fixture.fixture_id || scene.stations == null || scene.stations.Length != 4)
                throw new InvalidOperationException("The presentation and study fixture must agree.");

            return scene;
        }

        [Serializable]
        public sealed class Station
        {
            public string label;
            public string model;
            public float x;
            public float z;
            public float time;
            public float marker;
        }
    }
}
