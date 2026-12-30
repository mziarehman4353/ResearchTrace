using UnityEngine;

namespace ResearchTrace.Foundation
{
    public sealed partial class ReceptionApp
    {
        private static readonly Color ChartMint = new(.55f, .85f, .63f);
        private static readonly Color ChartBlue = new(.4f, .68f, .86f);
        private static readonly Color ChartGrid = new(.27f, .43f, .39f);
        private ResearchStation.Topic visualTopic;
        private float visualizationStarted;
        private int selectedMonth;
        private int selectedNode;
        private bool showVisualization;
        private bool showMacroF1;
        private GUIStyle chartButton;

        private static readonly string[] ProjectNodes = { "Dataset", "Publication", "Experiment", "Claim" };
        private static readonly string[] ProjectRelationships =
        {
            "RT-DATA-001 provides the synthetic daily observations used by the project.",
            "RT-PUB-001 documents the evaluation of temporal air-quality models.",
            "RT-RUN-001 compares an HMM with the persistence baseline.",
            "RT-CLAIM-001 records the HMM's result on the held-out synthetic days."
        };
        private static readonly string[] EvidenceNodes = { "Supports", "Observations", "Qualifies" };
        private static readonly string[] EvidenceRelationships =
        {
            "RT-RUN-001 supports the claim with higher held-out accuracy and macro F1 for the HMM.",
            "RT-DATA-001 provides the synthetic station observations used in the comparison.",
            "RT-PUB-001 qualifies the claim. The evaluation covers one synthetic station and supplies no uncertainty intervals."
        };

        private void SelectVisualization(ResearchStation.Topic topic)
        {
            visualTopic = topic;
            selectedMonth = 0;
            selectedNode = 0;
            showMacroF1 = false;
            visualizationStarted = Time.unscaledTime;
        }

        private void DrawVisualization(Rect viewport)
        {
            chartButton ??= new GUIStyle(secondary) { fontSize = 14 };
            GUI.BeginGroup(viewport);
            float top = 0;
            if (activeRecord.Subject == ResearchStation.Topic.Showcase)
            {
                DrawExhibitTab(0, "Project", ResearchStation.Topic.Project);
                DrawExhibitTab(124, "Dataset", ResearchStation.Topic.Dataset);
                DrawExhibitTab(248, "Evidence", ResearchStation.Topic.Evidence);
                DrawExhibitTab(372, "Experiment", ResearchStation.Topic.Experiment);
                top = 48;
            }

            switch (visualTopic)
            {
                case ResearchStation.Topic.Project:
                    DrawNetwork(top, "Air Quality Prediction", ProjectNodes, ProjectRelationships);
                    break;
                case ResearchStation.Topic.Dataset:
                    DrawDatasetChart(top);
                    break;
                case ResearchStation.Topic.Evidence:
                    DrawNetwork(top, "RT-CLAIM-001", EvidenceNodes, EvidenceRelationships);
                    break;
                case ResearchStation.Topic.Experiment:
                    DrawExperimentChart(top);
                    break;
            }
            GUI.EndGroup();
        }

        private void DrawExhibitTab(float x, string caption, ResearchStation.Topic topic)
        {
            if (DrawButton(new Rect(x, 0, 114, 37), caption, visualTopic == topic ? primary : secondary)
                && visualTopic != topic)
                SelectVisualization(topic);
        }

        private void DrawDatasetChart(float top)
        {
            GUI.Label(new Rect(0, top, 480, 26), $"Monthly PM2.5 averages ({AirQualityStudy.Unit})", text);
            var plot = new Rect(43, top + 43, 440, 147);
            const float maximum = 50;
            for (int tick = 0; tick <= 5; tick++)
            {
                float y = plot.yMax - plot.height * tick / 5f;
                DrawPanel(new Rect(plot.x, y, plot.width, 1), ChartGrid);
                GUI.Label(new Rect(0, y - 11, 39, 22), (tick * 10).ToString(), text);
            }

            float step = plot.width / AirQualityStudy.Months.Length;
            float progress = Mathf.SmoothStep(0, 1, Mathf.Clamp01((Time.unscaledTime - visualizationStarted) / .45f));
            for (int i = 0; i < AirQualityStudy.Months.Length; i++)
            {
                float x = plot.x + i * step;
                float barHeight = AirQualityStudy.MonthlyPm25[i] / maximum * plot.height * progress;
                DrawPanel(new Rect(x + 7, plot.yMax - barHeight, step - 14, barHeight),
                    selectedMonth == i ? ChartMint : ChartBlue);
                if (DrawButton(new Rect(x, plot.yMax + 7, step - 2, 29), AirQualityStudy.Months[i], chartButton))
                    selectedMonth = i;
            }

            string selection = $"{AirQualityStudy.Months[selectedMonth]} {AirQualityStudy.Year}  ·  {AirQualityStudy.MonthlyPm25[selectedMonth]:0} {AirQualityStudy.Unit}";
            GUI.Label(new Rect(0, plot.yMax + 50, 486, 29), selection, text);
            GUI.Label(new Rect(0, plot.yMax + 81, 486, 34), "Illustrative monthly values for RT-DATA-001.", text);
        }

        private void DrawNetwork(float top, string centerLabel, string[] nodes, string[] relationships)
        {
            var center = new Rect(116, top + 110, 262, 43);
            float fade = Mathf.Lerp(.25f, 1f, Mathf.Clamp01((Time.unscaledTime - visualizationStarted) / .35f));
            for (int i = 0; i < nodes.Length; i++)
            {
                Rect node = NetworkNode(i, top, nodes.Length);
                Color line = i == selectedNode ? ChartMint : ChartGrid;
                line.a = fade;
                DrawLine(center.center, node.center, line);
            }
            DrawPanel(center, new Color(.12f, .27f, .22f));
            GUI.Label(new Rect(center.x + 12, center.y + 7, center.width - 24, 29), centerLabel, text);
            for (int i = 0; i < nodes.Length; i++)
            {
                if (DrawButton(NetworkNode(i, top, nodes.Length), nodes[i], i == selectedNode ? primary : secondary))
                    selectedNode = i;
            }
            GUI.Label(new Rect(0, top + 224, 485, 78), relationships[selectedNode], text);
        }

        private static Rect NetworkNode(int index, float top, int count)
        {
            float x = index % 2 == 0 ? 12 : 311;
            if (index == 2 && count == 3) x = 161;
            return new Rect(x, top + (index < 2 ? 27 : 174), 172, 39);
        }

        private void DrawLine(Vector2 start, Vector2 end, Color color)
        {
            Matrix4x4 previous = GUI.matrix;
            Vector2 delta = end - start;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg, start);
            DrawPanel(new Rect(start.x, start.y - 1, delta.magnitude, 2), color);
            GUI.matrix = previous;
        }

        private void DrawExperimentChart(float top)
        {
            if (DrawButton(new Rect(0, top, 147, 39), "Accuracy", showMacroF1 ? secondary : primary) && showMacroF1)
                SelectExperimentMetric(false);
            if (DrawButton(new Rect(161, top, 147, 39), "Macro F1", showMacroF1 ? primary : secondary) && !showMacroF1)
                SelectExperimentMetric(true);

            float hmm = showMacroF1 ? AirQualityStudy.HmmF1 : AirQualityStudy.HmmAccuracy;
            float baseline = showMacroF1 ? AirQualityStudy.PersistenceF1 : AirQualityStudy.PersistenceAccuracy;
            float progress = Mathf.SmoothStep(0, 1, Mathf.Clamp01((Time.unscaledTime - visualizationStarted) / .45f));
            DrawScore(top + 70, "Hidden Markov model", hmm, ChartMint, progress);
            DrawScore(top + 145, "Persistence baseline", baseline, ChartBlue, progress);
            GUI.Label(new Rect(0, top + 218, 486, 30), $"Difference  ·  {(hmm - baseline) * 100:0} percentage points", text);
            GUI.Label(new Rect(0, top + 253, 486, 59), "Illustrative scores from the same 70 held-out synthetic days. Scale: 0–100%.", text);
        }

        private void SelectExperimentMetric(bool macroF1)
        {
            showMacroF1 = macroF1;
            visualizationStarted = Time.unscaledTime;
        }

        private void DrawScore(float y, string method, float value, Color color, float progress)
        {
            GUI.Label(new Rect(0, y, 373, 28), method, text);
            GUI.Label(new Rect(418, y, 74, 28), value.ToString("P0"), text);
            DrawPanel(new Rect(0, y + 34, 484, 17), ChartGrid);
            DrawPanel(new Rect(0, y + 34, 484 * value * progress, 17), color);
        }
    }
}
