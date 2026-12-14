using UnityEngine;

namespace ResearchTrace.Foundation
{
    internal sealed class ResearchStation
    {
        internal enum Topic { Project, Dataset, Evidence, Experiment, Showcase }

        internal readonly string Title;
        internal readonly string Details;
        internal readonly Vector3 Position;
        internal readonly Topic Subject;

        internal ResearchStation(ResearchStation record, Vector3 position)
            : this(record.Subject, record.Title, record.Details)
        {
            Position = position;
        }

        private ResearchStation(Topic subject, string title, string details)
        {
            Subject = subject;
            Title = title;
            Details = details;
        }

        internal static readonly ResearchStation Project = new(
            Topic.Project,
            "Air Quality Prediction",
            "Air Quality Prediction Using Temporal Probabilistic Models\n\n" +
            "Research question  •  Can a hidden Markov model predict next-day PM2.5 categories better than persistence?\n\n" +
            "Objective  •  Compare both methods on the same chronological test period and document the evidence trail.\n\n" +
            "Team  •  ResearchTrace student demonstration team\nStatus  •  Example study, evaluation complete\n\n" +
            "Linked records  •  RT-DATA-001, RT-PUB-001, RT-RUN-001 and RT-CLAIM-001");

        internal static readonly ResearchStation Dataset = new(
            Topic.Dataset,
            "Jakarta Air Quality Dataset",
            "RT-DATA-001  •  Synthetic Jakarta air-quality observations\n\n" +
            "Source  •  Generated for the ResearchTrace demonstration. No external source URL.\n" +
            "License  •  No public license assigned to this example record.\n" +
            "Observations  •  365 daily records, Jan–Dec 2024\n" +
            "Variables  •  Date, PM2.5, temperature, humidity and station ID\n\n" +
            "Preprocessing  •  Deduplicate by date and station. Fit imputation on training days only. Derive next-day categories from PM2.5.\n\n" +
            "Linked project  •  Air Quality Prediction Using Temporal Probabilistic Models");

        internal static readonly ResearchStation Publication = new(
            Topic.Evidence,
            "Scientific Evidence",
            "RT-PUB-001  •  Evaluating Temporal Air Quality Models\nResearchTrace student demonstration team, 2024\nDOI  •  None assigned to this example publication.\n\n" +
            "Abstract  •  A chronological evaluation compares next-day PM2.5 category forecasts with a persistence baseline.\n\n" +
            "RT-CLAIM-001  •  The HMM performed better on the held-out synthetic days. RT-RUN-001 supports the claim. RT-DATA-001 supplies the observations.\n\n" +
            "Qualification  •  The example covers one synthetic station and cannot establish performance on real monitoring data.\n" +
            "Linked project  •  Air Quality Prediction Using Temporal Probabilistic Models");

        internal static readonly ResearchStation Experiment = new(
            Topic.Experiment,
            "HMM Air Quality Run",
            "RT-RUN-001  •  Dataset RT-DATA-001\n\n" +
            "Method  •  Three-state hidden Markov model\nBaseline  •  Predict tomorrow's category as today's category\n" +
            "Configuration  •  First 255 days for training, 39 for validation, and 70 for testing after next-day alignment. Seed 42.\n\n" +
            $"Illustrative held-out metrics\nHMM  •  Accuracy {AirQualityStudy.HmmAccuracy:0.00}, macro F1 {AirQualityStudy.HmmF1:0.00}\n" +
            $"Persistence  •  Accuracy {AirQualityStudy.PersistenceAccuracy:0.00}, macro F1 {AirQualityStudy.PersistenceF1:0.00}\n\n" +
            "Limitations  •  One synthetic station, one split, and no uncertainty intervals. The metrics are sample records for the interface.");

        internal static readonly ResearchStation Showcase = new(
            Topic.Showcase,
            "Featured Research",
            "Air Quality Prediction Using Temporal Probabilistic Models\n\n" +
            "Follow the featured study from its question to its supporting evidence.\n\n" +
            "Workspace  •  Research question and evaluation plan\nData Center  •  RT-DATA-001 provenance and variables\n" +
            "Library  •  RT-PUB-001 and RT-CLAIM-001 evidence\nLaboratory  •  RT-RUN-001 model and baseline\n\n" +
            "The records in this exhibit are synthetic examples.");
    }
}
