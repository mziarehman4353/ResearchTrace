using System;
using UnityEngine;

namespace ResearchTrace
{
    [Serializable]
    public sealed class StudyFixture
    {
        public string fixture_id;
        public Project project;
        public Dataset dataset;
        public Run run;
        public Claim claim;

        public static StudyFixture Load()
        {
            TextAsset text = Resources.Load<TextAsset>("trace-example");
            if (text == null)
                throw new InvalidOperationException("The ResearchTrace example is missing.");

            return JsonUtility.FromJson<StudyFixture>(text.text);
        }

        [Serializable] public sealed class Project { public string id; public string question; }
        [Serializable] public sealed class Dataset { public string id; public string origin; public int[] observations; }
        [Serializable] public sealed class Run { public string id; public string method; public int threshold; public int reported_count; }
        [Serializable] public sealed class Claim { public string id; public string text; public Evidence evidence; }
        [Serializable] public sealed class Evidence { public string relationship; public string limitation; }
    }
}