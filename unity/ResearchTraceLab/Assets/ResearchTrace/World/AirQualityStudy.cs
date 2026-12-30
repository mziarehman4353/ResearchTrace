using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ResearchTrace.Foundation
{
    public static class AirQualityStudy
    {
        [Serializable]
        internal sealed class Field
        {
            public string label;
            public string value;
        }

        [Serializable]
        internal sealed class StationRecord
        {
            public string topic;
            public string title;
            public Field[] fields;

            internal string Details() => string.Join("\n\n", fields.Select(field => $"{field.label}  ·  {field.value}"));
        }

        [Serializable]
        private sealed class Snapshot
        {
            public int schemaVersion;
            public string projectId;
            public int revision;
            public bool hasIllustrativeCharts;
            public int year;
            public string unit;
            public string[] months;
            public float[] monthlyPm25;
            public float hmmAccuracy;
            public float persistenceAccuracy;
            public float hmmF1;
            public float persistenceF1;
            public StationRecord[] records;
        }

        private static Snapshot snapshot;
        private static Snapshot live;
        private static Snapshot selectedSample;
        private static Snapshot[] samples;
        [Serializable]
        private sealed class SampleCatalog { public Snapshot[] projects; }
        private static Snapshot Current => live ?? selectedSample ?? (snapshot ??= ReadBundled());
        internal static string ProjectId => Current.projectId;
        internal static int Revision => Current.revision;
        internal static int Year => Current.year;
        internal static string Unit => Current.unit;
        internal static string[] Months => Current.months;
        internal static float[] MonthlyPm25 => Current.monthlyPm25;
        internal static float HmmAccuracy => Current.hmmAccuracy;
        internal static float PersistenceAccuracy => Current.persistenceAccuracy;
        internal static float HmmF1 => Current.hmmF1;
        internal static float PersistenceF1 => Current.persistenceF1;
        internal static string SourceLabel => live != null ? "Live Laravel exhibit" : selectedSample != null ? "Synthetic FKI sample" : "Bundled offline study";
        internal static bool HasIllustrativeCharts => Current.hasIllustrativeCharts;

        internal static StationRecord Record(ResearchStation.Topic topic)
            => Array.Find(Current.records, record => record.topic == topic.ToString());

        public static void ValidateBundled()
        {
            ReadBundled();
            ReadSamples();
        }

        internal static void ApplyLive(string json) => live = Parse(json);

        internal static void UseBundled() { live = null; selectedSample = null; }

        private static Snapshot[] ReadSamples()
        {
            var asset = Resources.Load<TextAsset>("FkiStudies");
            var catalog = asset == null ? null : JsonUtility.FromJson<SampleCatalog>(asset.text);
            if (catalog?.projects?.Length != 5 || catalog.projects.Any(project => project == null) ||
                catalog.projects.Select(project => project.projectId).Distinct().Count() != 5)
                throw new InvalidOperationException("Five distinct bundled FKI samples are required.");
            foreach (Snapshot sample in catalog.projects)
                Validate(sample);
            return catalog.projects;
        }

        internal static string[] SampleTitles => (samples ??= ReadSamples()).Select(sample =>
            sample.records.First(record => record.topic == "Project").fields.First(field => field.label == "Title").value).ToArray();

        internal static void SelectSample(int index)
        {
            selectedSample = (samples ??= ReadSamples())[index];
            live = null;
        }

        private static Snapshot ReadBundled()
        {
            TextAsset asset = Resources.Load<TextAsset>("JakartaStudy");
            if (asset == null)
                throw new InvalidOperationException("The bundled Jakarta study is missing.");

            return Parse(asset.text);
        }

        private static Snapshot Parse(string json)
        {
            var data = JsonUtility.FromJson<Snapshot>(json);
            return Validate(data);
        }

        private static Snapshot Validate(Snapshot data)
        {
            if (data == null || data.schemaVersion != 1 || string.IsNullOrWhiteSpace(data.projectId) ||
                data.revision < 1 || data.records == null)
                throw new InvalidOperationException("The study has invalid identity, revision, or station data.");
            if (data.hasIllustrativeCharts && (data.year < 1 || string.IsNullOrWhiteSpace(data.unit) ||
                data.months?.Length != 12 || data.monthlyPm25?.Length != data.months.Length ||
                data.months.Any(string.IsNullOrWhiteSpace) || data.monthlyPm25.Any(value => !float.IsFinite(value) || value < 0) ||
                new[] { data.hmmAccuracy, data.persistenceAccuracy, data.hmmF1, data.persistenceF1 }
                    .Any(value => !float.IsFinite(value) || value < 0 || value > 1)))
                throw new InvalidOperationException("The study has invalid illustrative chart data.");

            var topics = new HashSet<ResearchStation.Topic>();
            foreach (StationRecord record in data.records)
            {
                if (record == null || !Enum.TryParse(record.topic, out ResearchStation.Topic topic) ||
                    topic.ToString() != record.topic || !topics.Add(topic) || string.IsNullOrWhiteSpace(record.title) ||
                    record.fields?.Length is null or 0 ||
                    record.fields.Any(field => field == null || string.IsNullOrWhiteSpace(field.label) || string.IsNullOrWhiteSpace(field.value)))
                    throw new InvalidOperationException("The bundled Jakarta study has invalid or duplicate station records.");
            }
            if (topics.Count != Enum.GetValues(typeof(ResearchStation.Topic)).Length)
                throw new InvalidOperationException("The bundled Jakarta study must supply every station topic.");

            return data;
        }
    }
}
