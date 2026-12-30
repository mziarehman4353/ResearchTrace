using UnityEngine;

namespace ResearchTrace.Foundation
{
    public sealed partial class ReceptionApp
    {
        private const float StationReach = 2.8f;
        private ReceptionEnvironment environment;
        private ResearchStation nearbyStation;
        private ResearchStation activeRecord;
        private Vector2 recordScroll;
        private GUIStyle researchHeading;

        private static readonly string[] RoomButtons =
        {
            "Research Workspace", "Dataset Discovery", "Evidence & Publications",
            "Experimental Lab", "Research Showcase", "Datacenter"
        };

        private bool UpdateResearchInterface()
        {
            if ((state == ScreenState.Navigation && Input.GetKeyDown(KeyCode.Tab)) ||
                (state == ScreenState.Record && Input.GetKeyDown(KeyCode.E)))
            {
                SetState(ScreenState.Walking);
                return true;
            }

            if (state != ScreenState.Walking) return false;
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                recordScroll = Vector2.zero;
                SetState(ScreenState.Navigation);
                return true;
            }

            return (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0)) && (TryOpenStation() || TryCampusAction());
        }

        private bool TryOpenStation()
        {
            ResearchStation selected = FindStation();
            if (selected == null) return false;
            activeRecord = selected;
            if (selected.EquipmentClip == null) selected.Motion?.Demonstrate();
            else selected.Motion?.DemonstrateEquipment(selected.EquipmentClip);
            ReachForStation(selected.Position);
            recordScroll = Vector2.zero;
            showVisualization = AirQualityStudy.HasIllustrativeCharts && selected.Subject == ResearchStation.Topic.Showcase;
            SelectVisualization(selected.Subject == ResearchStation.Topic.Showcase
                ? ResearchStation.Topic.Project : selected.Subject);
            SetState(ScreenState.Record);
            return true;
        }

        private ResearchStation FindStation()
        {
            ResearchStation best = null;
            Vector3 eye = player.transform.position + Vector3.up * 1.63f;
            float nearest = StationReach * StationReach;
            foreach (ResearchStation station in environment.Stations)
            {
                Vector3 offset = station.Position - eye;
                float distance = offset.sqrMagnitude;
                if (distance >= nearest || Vector3.Dot(view.transform.forward, offset.normalized) < .91f)
                    continue;
                if (Physics.Linecast(eye, station.Position, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                    continue;
                nearest = distance;
                best = station;
            }
            return best;
        }

        private void DrawStationPrompt(float width, float height)
        {
            if (nearbyStation == null) return;
            DrawPanel(new Rect(width / 2 - 2, height / 2 - 2, 4, 4), new Color(.85f, .97f, .85f));
            var prompt = new Rect((width - 440) / 2, height - 109, 440, 68);
            DrawPanel(prompt, new Color(.03f, .09f, .07f, .95f));
            GUI.Label(new Rect(prompt.x + 17, prompt.y + 8, 406, 24), nearbyStation.Title, text);
            GUI.Label(new Rect(prompt.x + 17, prompt.y + 34, 406, 24),
                nearbyStation.EquipmentClip == null ? "E or left-click to read" : "E or left-click to inspect equipment and record", text);
        }

        private void DrawResearchPanel(float height)
        {
            bool navigation = state == ScreenState.Navigation;
            var panel = new Rect(28, 105, 545, height - 132);
            DrawPanel(panel, new Color(.035f, .11f, .085f, .98f));
            string heading = navigation ? "Institute directory" : activeRecord.Title;
            GUI.Label(new Rect(panel.x + 24, panel.y + 18, 500, 36), heading, researchHeading);
            string context = navigation ? ReceptionEnvironment.LocationAt(player.transform.position)
                : $"{AirQualityStudy.SourceLabel} · Revision {AirQualityStudy.Revision}";
            GUI.Label(new Rect(panel.x + 24, panel.y + 57, 490, 28), context, text);

            bool hasVisualization = !navigation && AirQualityStudy.HasIllustrativeCharts && activeRecord.Subject != ResearchStation.Topic.Datacenter;
            float bodyTop = navigation || hasVisualization ? 152 : 100;
            var viewport = new Rect(panel.x + 24, panel.y + bodyTop, 497, panel.height - bodyTop - 74);
            if (navigation && DrawButton(new Rect(panel.x + 24, panel.y + 94, 240, 40), "Study connection", secondary))
                SetState(ScreenState.Connection);
            if (navigation && DrawButton(new Rect(panel.x + 272, panel.y + 94, 240, 40), "FKI sample studies", secondary))
                SetState(ScreenState.SampleCatalog);
            if (hasVisualization)
            {
                if (DrawButton(new Rect(panel.x + 24, panel.y + 94, 147, 40), "Record",
                    showVisualization ? secondary : primary))
                    showVisualization = false;
                if (DrawButton(new Rect(panel.x + 183, panel.y + 94, 180, 40), "Visualize",
                    showVisualization ? primary : secondary))
                {
                    if (!showVisualization) visualizationStarted = Time.unscaledTime;
                    showVisualization = true;
                }
            }

            if (navigation)
                DrawVisitDirectory(viewport);
            else if (hasVisualization && showVisualization)
                DrawVisualization(viewport);
            else
                DrawRecordBody(viewport, RecordBody());

            float footer = panel.yMax - 59;
            if (DrawButton(new Rect(panel.x + 24, footer, 185, 42), "Continue visit", secondary))
                SetState(ScreenState.Walking);
            if (navigation && DrawButton(new Rect(panel.x + 222, footer, 284, 42), "Return to reception", primary))
                StartVisitAt(ReceptionEnvironment.ReceptionSpawn);
        }

        private void DrawVisitDirectory(Rect viewport)
        {
            GUI.Label(new Rect(viewport.x, viewport.y, 497, 86),
                $"Current study · {AirQualityStudy.ProjectId}\n{AirQualityStudy.Record(ResearchStation.Topic.Project).fields[0].value}", text);
            GUI.Label(new Rect(viewport.x, viewport.y + 93, 497, 28), "Visit a research room", text);
            var roomStyle = new GUIStyle(secondary) { fontSize = 16, wordWrap = true };
            for (int room = 0; room < RoomButtons.Length; room++)
            {
                var button = new Rect(viewport.x + (room % 2) * 252, viewport.y + 124 + (room / 2) * 49, 240, 43);
                if (DrawButton(button, RoomButtons[room], roomStyle))
                    StartVisitAt(ReceptionEnvironment.RoomApproach(room));
            }
            if (DrawButton(new Rect(viewport.x, viewport.y + 279, 240, 41), "Return to campus", roomStyle))
                StartVisitAt(ReceptionEnvironment.Spawn);
            if (DrawButton(new Rect(viewport.x + 252, viewport.y + 279, 240, 41), "Open Laravel collection", roomStyle) &&
                TryPlatformAddress(platformUrl, out var address))
                Application.OpenURL(new System.Uri(address, "/research-examples").AbsoluteUri);
            GUI.Label(new Rect(viewport.x, viewport.y + 326, 497, 35), "Walk to a station and press E to inspect its record.", text);
        }

        private void DrawSampleCatalog(float height)
        {
            var panel = new Rect(28, 105, 545, height - 132);
            DrawPanel(panel, new Color(.035f, .11f, .085f, .98f));
            float x = panel.x + 24;
            float y = panel.y + 18;
            GUI.Label(new Rect(x, y, 497, 40), "FKI sample studies", researchHeading);
            GUI.Label(new Rect(x, y + 43, 497, 50), "Synthetic examples · Select a project to update all six research stations.", text);
            var titles = AirQualityStudy.SampleTitles;
            var sampleButton = new GUIStyle(secondary) { wordWrap = true, fontSize = 17 };
            for (int index = 0; index < titles.Length; index++)
            {
                if (DrawButton(new Rect(x, y + 98 + index * 61, 497, 54), titles[index], sampleButton))
                {
                    AirQualityStudy.SelectSample(index);
                    recordScroll = Vector2.zero;
                    SetState(ScreenState.Navigation);
                }
            }
            if (DrawButton(new Rect(x, y + 403, 497, 43), "Jakarta air-quality study", secondary))
            {
                AirQualityStudy.UseBundled();
                SetState(ScreenState.Navigation);
            }
            if (DrawButton(new Rect(x, panel.yMax - 59, 226, 42), "Back to directory", secondary))
                SetState(ScreenState.Navigation);
        }

        private string RecordBody()
        {
            if (activeRecord.Subject != ResearchStation.Topic.Experiment || !AirQualityStudy.HasIllustrativeCharts)
                return activeRecord.Details;
            return activeRecord.Details + $"\n\nIllustrative held-out metrics\nHMM: {AirQualityStudy.HmmAccuracy:P0} accuracy, " +
                $"{AirQualityStudy.HmmF1:P0} macro F1\nPersistence: {AirQualityStudy.PersistenceAccuracy:P0} accuracy, " +
                $"{AirQualityStudy.PersistenceF1:P0} macro F1";
        }

        private void DrawRecordBody(Rect viewport, string details)
        {
            const float bodyWidth = 475;
            var body = new GUIContent(details);
            float bodyHeight = text.CalcHeight(body, bodyWidth);
            recordScroll = GUI.BeginScrollView(viewport, recordScroll, new Rect(0, 0, bodyWidth, bodyHeight));
            GUI.Label(new Rect(0, 0, bodyWidth, bodyHeight), body, text);
            GUI.EndScrollView();
        }

    }
}
