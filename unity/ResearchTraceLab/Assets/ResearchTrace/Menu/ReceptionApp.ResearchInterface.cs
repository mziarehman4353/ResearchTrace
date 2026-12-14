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

        private const string Directions =
            "Both passages beside the reception identity wall lead to the concourse.\n\n" +
            "From west to east\n" +
            "Research Workspace\nDataset Discovery Center\nScientific Evidence and Publication Library\n" +
            "Experimental Research Laboratory\nScientific Exhibition and Research Showcase\n\n" +
            "Look at a nearby station. Press E or left-click when its prompt appears.";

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

            if (!Input.GetKeyDown(KeyCode.E) && !Input.GetMouseButtonDown(0)) return false;
            ResearchStation selected = FindStation();
            if (selected == null) return false;
            activeRecord = selected;
            recordScroll = Vector2.zero;
            showVisualization = selected.Subject == ResearchStation.Topic.Showcase;
            SelectVisualization(selected.Subject == ResearchStation.Topic.Showcase
                ? ResearchStation.Topic.Project : selected.Subject);
            SetState(ScreenState.Record);
            return true;
        }

        private ResearchStation FindStation()
        {
            ResearchStation best = null;
            Vector3 eye = view.transform.position;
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
            GUI.Label(new Rect(prompt.x + 17, prompt.y + 34, 406, 24), "E or left-click to read", text);
        }

        private void DrawResearchPanel(float height)
        {
            bool navigation = state == ScreenState.Navigation;
            var panel = new Rect(28, 105, 545, height - 132);
            DrawPanel(panel, new Color(.035f, .11f, .085f, .98f));
            string heading = navigation ? "Institute directory" : activeRecord.Title;
            GUI.Label(new Rect(panel.x + 24, panel.y + 18, 500, 36), heading, researchHeading);
            string context = navigation ? ReceptionEnvironment.LocationAt(player.transform.position) : "Synthetic demonstration record";
            GUI.Label(new Rect(panel.x + 24, panel.y + 57, 490, 28), context, text);

            float bodyTop = navigation ? 100 : 152;
            var viewport = new Rect(panel.x + 24, panel.y + bodyTop, 497, panel.height - bodyTop - 74);
            if (!navigation)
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

            if (!navigation && showVisualization)
                DrawVisualization(viewport);
            else
                DrawRecordBody(viewport, navigation ? Directions : activeRecord.Details);

            float footer = panel.yMax - 59;
            if (DrawButton(new Rect(panel.x + 24, footer, 185, 42), "Continue visit", secondary))
                SetState(ScreenState.Walking);
            if (navigation && DrawButton(new Rect(panel.x + 222, footer, 284, 42), "Return to reception", primary))
                Enter();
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
