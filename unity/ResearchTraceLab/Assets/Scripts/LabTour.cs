using UnityEngine;

namespace ResearchTrace
{
    public sealed class LabTour : MonoBehaviour
    {
        public Transform viewCamera;
        public Transform[] stations;
        private StudyPresentation presentation;
        private string[] descriptions;
        private int selected;

        private void Start()
        {
            StudyFixture study = StudyFixture.Load();
            presentation = StudyPresentation.Load(study);
            descriptions = new[]
            {
                study.project.question,
                study.dataset.id + " | " + study.dataset.origin + "\nValues: " + string.Join(", ", study.dataset.observations),
                study.run.id + " | " + study.run.method + "\nThreshold: " + study.run.threshold + " | Reported count: " + study.run.reported_count,
                study.claim.id + " | " + study.claim.text + "\nRelationship: " + study.claim.evidence.relationship + "\n" + study.claim.evidence.limitation,
            };
        }

        private void Update()
        {
            Transform target = stations[selected];
            float blend = 1f - Mathf.Exp(-4f * Time.deltaTime);
            Vector3 cameraPosition = target.position + new Vector3(0f, 2.1f, 3.8f);
            viewCamera.position = Vector3.Lerp(viewCamera.position, cameraPosition, blend);
            Quaternion angle = Quaternion.LookRotation(target.position + Vector3.up * 0.5f - viewCamera.position);
            viewCamera.rotation = Quaternion.Slerp(viewCamera.rotation, angle, blend);
        }

        private void OnGUI()
        {
            if (descriptions == null) return;
            GUILayout.BeginArea(new Rect(12f, 12f, Mathf.Min(Screen.width - 24f, 510f), 210f), GUI.skin.box);
            GUILayout.Label("ResearchTrace Virtual Lab");
            GUILayout.BeginHorizontal();
            for (int index = 0; index < presentation.stations.Length; index++)
            {
                if (GUILayout.Button(presentation.stations[index].label, GUILayout.Height(36f))) selected = index;
            }
            GUILayout.EndHorizontal();
            GUILayout.Label(descriptions[selected]);
            GUILayout.EndArea();
        }
    }
}